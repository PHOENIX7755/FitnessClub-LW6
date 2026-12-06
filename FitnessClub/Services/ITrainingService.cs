namespace FitnessClub.Api.Services;

public interface ITrainingService
{
    Task<List<SessionResponseDto>> GetAllAsync();
    Task<SessionResponseDto> GetByIdAsync(string id);
    Task DeleteAsync(string id);

    /// <summary>Задача 1: запис клієнта на індивідуальне тренування.</summary>
    Task<SessionResponseDto> BookSessionAsync(BookSessionRequestDto dto);
    /// <summary>Задача 2: розрахунок вартості заняття за категорією абонемента.</summary>
    Task<CostResponseDto> CalculateSessionCostAsync(string sessionId);
    /// <summary>Задача 3: завершення заняття / скасування / неявка.</summary>
    Task<FinishSessionResponseDto> FinishSessionAsync(string sessionId, FinishSessionRequestDto dto);
}
