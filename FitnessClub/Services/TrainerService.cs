namespace FitnessClub.Api.Services;

public class TrainerService(ITrainerRepository repo, IMapper mapper) : ITrainerService
{
    public async Task<List<TrainerResponseDto>> GetAllAsync() =>
        mapper.Map<List<TrainerResponseDto>>(await repo.GetAllAsync());

    public async Task<TrainerResponseDto> GetByIdAsync(string id) =>
        mapper.Map<TrainerResponseDto>(await Load(id));

    public async Task<TrainerResponseDto> CreateAsync(CreateTrainerDto dto)
    {
        Validate(dto);
        var entity = mapper.Map<Trainer>(dto);
        entity.FullName = entity.FullName.Trim();
        await repo.CreateAsync(entity);
        return mapper.Map<TrainerResponseDto>(entity);
    }

    public async Task<TrainerResponseDto> UpdateAsync(string id, UpdateTrainerDto dto)
    {
        Validate(dto);
        var entity = await Load(id);
        mapper.Map(dto, entity);
        entity.FullName = entity.FullName.Trim();
        await repo.UpdateAsync(entity);
        return mapper.Map<TrainerResponseDto>(entity);
    }

    public async Task DeleteAsync(string id)
    {
        if (!await repo.DeleteAsync(id)) throw new NotFoundException($"Тренера {id} не знайдено.");
    }

    // ===================== ЛР5: бізнес-логіка з LINQ =====================

    /// <summary>Середня погодинна ставка активних тренерів (0, якщо активних немає).</summary>
    public async Task<decimal> GetAverageHourlyRateAsync()
    {
        var active = (await repo.GetAllAsync()).Where(t => t.IsActive).ToList();
        return active.Count == 0 ? 0m : Math.Round(active.Average(t => t.HourlyRate), 2);
    }

    /// <summary>Кількість активних тренерів.</summary>
    public async Task<int> GetActiveCountAsync() =>
        (await repo.GetAllAsync()).Count(t => t.IsActive);

    /// <summary>
    /// Активний тренер з найвищою ставкою (опційно — у межах спеціалізації).
    /// NotFoundException, якщо таких тренерів немає.
    /// </summary>
    public async Task<TrainerResponseDto> GetTopPaidAsync(string? specialization = null)
    {
        var query = (await repo.GetAllAsync()).Where(t => t.IsActive);
        if (!string.IsNullOrWhiteSpace(specialization))
            query = query.Where(t => SameSpecialization(t, specialization));

        var top = query.OrderByDescending(t => t.HourlyRate).ThenBy(t => t.FullName).FirstOrDefault()
                  ?? throw new NotFoundException("Активних тренерів за заданою умовою не знайдено.");
        return mapper.Map<TrainerResponseDto>(top);
    }

    /// <summary>Тренери заданої спеціалізації (без урахування регістру), від найдорожчого.</summary>
    public async Task<List<TrainerResponseDto>> GetBySpecializationAsync(string specialization)
    {
        if (string.IsNullOrWhiteSpace(specialization))
            throw new BadRequestException("Спеціалізація не може бути порожньою.");

        var result = (await repo.GetAllAsync())
            .Where(t => SameSpecialization(t, specialization))
            .OrderByDescending(t => t.HourlyRate)
            .ToList();
        return mapper.Map<List<TrainerResponseDto>>(result);
    }

    /// <summary>Зведена статистика по всіх тренерах.</summary>
    public async Task<TrainerStatsDto> GetStatsAsync()
    {
        var all = await repo.GetAllAsync();
        var active = all.Where(t => t.IsActive).ToList();
        return new TrainerStatsDto
        {
            TotalCount = all.Count,
            ActiveCount = active.Count,
            AverageHourlyRate = active.Count == 0 ? 0m : Math.Round(active.Average(t => t.HourlyRate), 2),
            MaxHourlyRate = active.Count == 0 ? 0m : active.Max(t => t.HourlyRate),
            TotalBalance = all.Sum(t => t.Balance)
        };
    }

    // ===================== допоміжні методи =====================

    private static bool SameSpecialization(Trainer t, string specialization) =>
        string.Equals(t.Specialization?.Trim(), specialization.Trim(), StringComparison.OrdinalIgnoreCase);

    private static void Validate(CreateTrainerDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.FullName))
            throw new BadRequestException("Ім'я тренера є обов'язковим.");
        if (dto.HourlyRate <= 0)
            throw new BadRequestException("Погодинна ставка має бути більшою за нуль.");
    }

    private async Task<Trainer> Load(string id) =>
        await repo.GetByIdAsync(id) ?? throw new NotFoundException($"Тренера {id} не знайдено.");
}
