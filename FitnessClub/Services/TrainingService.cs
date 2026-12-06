namespace FitnessClub.Api.Services;

public class TrainingService(
    ITrainingSessionRepository sessions,
    ITrainerRepository trainers,
    IMembershipRepository memberships,
    IMapper mapper,
    TimeProvider time) : ITrainingService
{
    private const decimal LoyaltyDiscount = 0.20m;   // Gold / Platinum
    private const decimal LateCompensation = 0.60m;  // 60% ставки
    private static readonly TimeSpan FreeCancelWindow = TimeSpan.FromHours(6);

    public async Task<List<SessionResponseDto>> GetAllAsync() =>
        mapper.Map<List<SessionResponseDto>>(await sessions.GetAllAsync());

    public async Task<SessionResponseDto> GetByIdAsync(string id) =>
        mapper.Map<SessionResponseDto>(await LoadSession(id));

    public async Task DeleteAsync(string id)
    {
        if (!await sessions.DeleteAsync(id)) throw new NotFoundException($"Сесію {id} не знайдено.");
    }

    // ---------------- Задача 1 ----------------
    public async Task<SessionResponseDto> BookSessionAsync(BookSessionRequestDto dto)
    {
        var start = TimeHelper.ToUtc(dto.StartTime);
        var end = start.AddMinutes(dto.DurationMinutes);

        if (start <= Now) throw new BadRequestException("Час початку тренування має бути в майбутньому.");

        var membership = await memberships.GetByIdAsync(dto.MembershipId)
            ?? throw new NotFoundException($"Абонемент {dto.MembershipId} не знайдено.");
        var trainer = await trainers.GetByIdAsync(dto.TrainerId)
            ?? throw new NotFoundException($"Тренера {dto.TrainerId} не знайдено.");

        if (!membership.IsActive)
            throw new ConflictException("Абонемент неактивний.");
        if (membership.ValidFrom > start || membership.ValidTo < end)
            throw new ConflictException("Абонемент прострочений або не діє на обраний час тренування.");

        bool freeEntry = membership.Category == MembershipCategory.Platinum;
        if (!freeEntry && membership.RemainingVisits < 1)
            throw new ConflictException("На абонементі немає доступних відвідувань (RemainingVisits < 1).");

        if (!trainer.IsActive)
            throw new ConflictException("Тренер не є активним співробітником.");
        if (await sessions.HasOverlapAsync(trainer.Id, start, end))
            throw new ConflictException("У розкладі тренера вже є тренування в цей час.");

        var session = new TrainingSession
        {
            TrainerId = trainer.Id,
            MembershipId = membership.Id,
            StartTime = start,
            EndTime = end,
            DurationMinutes = dto.DurationMinutes,
            Status = SessionStatus.Booked,      // слот у тренера блокується (Booked враховується в HasOverlap)
            VisitReserved = !freeEntry,
            Price = CalcPrice(trainer, membership, dto.DurationMinutes).Final
        };
        await sessions.CreateAsync(session);

        if (!freeEntry)                          // тимчасова резервація візиту
        {
            membership.RemainingVisits--;
            await memberships.UpdateAsync(membership);
        }
        return mapper.Map<SessionResponseDto>(session);
    }

    // ---------------- Задача 2 ----------------
    public async Task<CostResponseDto> CalculateSessionCostAsync(string sessionId)
    {
        var session = await LoadSession(sessionId);
        if (session.Status != SessionStatus.Booked)
            throw new ConflictException("Вартість можна розрахувати лише для сесії у статусі Booked.");

        var (trainer, membership) = await LoadParties(session);
        var (basePrice, discount, final) = CalcPrice(trainer, membership, session.DurationMinutes);

        session.Price = final;                   // фіксуємо у сесії
        await sessions.UpdateAsync(session);

        return new CostResponseDto
        {
            SessionId = session.Id,
            BasePrice = basePrice,
            DiscountPercent = discount * 100,
            FinalPrice = final,
            FreeEntry = membership.Category == MembershipCategory.Platinum
        };
    }

    // ---------------- Задача 3 ----------------
    public async Task<FinishSessionResponseDto> FinishSessionAsync(string sessionId, FinishSessionRequestDto dto)
    {
        var session = await LoadSession(sessionId);
        if (session.Status != SessionStatus.Booked)
            throw new ConflictException($"Сесія вже має статус {session.Status} і не може бути змінена.");

        var (trainer, membership) = await LoadParties(session);
        decimal baseRate = Math.Round(trainer.HourlyRate * session.DurationMinutes / 60m, 2);
        bool visitReturned = false;
        string message;

        switch (dto.Action)
        {
            case SessionAction.Complete:
                if (Now < session.StartTime)
                    throw new ConflictException("Неможливо завершити заняття, яке ще не почалося.");
                session.Status = SessionStatus.Completed;
                session.VisitReserved = false;           // резерв остаточно списано
                session.TrainerPayout = baseRate;        // винагорода тренеру
                message = "Заняття проведено, візит списано, тренеру нараховано винагороду.";
                break;

            case SessionAction.Cancel when session.StartTime - Now > FreeCancelWindow:
                session.Status = SessionStatus.Cancelled;   // слот звільняється (вже не Booked)
                if (session.VisitReserved)
                {
                    membership.RemainingVisits++;
                    session.VisitReserved = false;
                    visitReturned = true;
                    await memberships.UpdateAsync(membership);
                }
                message = "Запис скасовано вчасно: слот звільнено, візит повернуто на картку.";
                break;

            case SessionAction.Cancel:                       // < 6 годин
                BurnVisit(session, SessionStatus.LateCancelled, baseRate);
                message = "Пізнє скасування: заняття згоріло, тренеру виплачено компенсацію 60% ставки.";
                break;

            case SessionAction.NoShow:
                if (Now < session.StartTime)
                    throw new ConflictException("Неявку можна зафіксувати лише після початку заняття.");
                BurnVisit(session, SessionStatus.NoShow, baseRate);
                message = "Неявка: заняття згоріло, тренеру виплачено компенсацію 60% ставки.";
                break;

            default:
                throw new BadRequestException("Невідома дія.");
        }

        trainer.Balance += session.TrainerPayout;
        await trainers.UpdateAsync(trainer);
        await sessions.UpdateAsync(session);

        return new FinishSessionResponseDto
        {
            SessionId = session.Id,
            Status = session.Status,
            TrainerPayout = session.TrainerPayout,
            VisitReturned = visitReturned,
            Message = message
        };
    }

    // ---------------- helpers ----------------
    private DateTime Now => time.GetUtcNow().UtcDateTime;

    private static void BurnVisit(TrainingSession s, SessionStatus status, decimal baseRate)
    {
        s.Status = status;
        s.VisitReserved = false;                              // візит безповоротно втрачено
        s.TrainerPayout = Math.Round(baseRate * LateCompensation, 2);
    }

    private static (decimal Base, decimal Discount, decimal Final) CalcPrice(
        Trainer trainer, ClientMembership membership, int minutes)
    {
        decimal basePrice = Math.Round(trainer.HourlyRate * minutes / 60m, 2);
        decimal discount = membership.Category is MembershipCategory.Gold or MembershipCategory.Platinum
            ? LoyaltyDiscount : 0m;
        return (basePrice, discount, Math.Round(basePrice * (1 - discount), 2));
    }

    private async Task<TrainingSession> LoadSession(string id) =>
        await sessions.GetByIdAsync(id) ?? throw new NotFoundException($"Сесію {id} не знайдено.");

    private async Task<(Trainer, ClientMembership)> LoadParties(TrainingSession s)
    {
        var t = await trainers.GetByIdAsync(s.TrainerId)
            ?? throw new NotFoundException($"Тренера {s.TrainerId} не знайдено.");
        var m = await memberships.GetByIdAsync(s.MembershipId)
            ?? throw new NotFoundException($"Абонемент {s.MembershipId} не знайдено.");
        return (t, m);
    }
}
