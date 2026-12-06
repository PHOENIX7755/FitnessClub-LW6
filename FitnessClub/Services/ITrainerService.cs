namespace FitnessClub.Api.Services;

public interface ITrainerService
{
    Task<List<TrainerResponseDto>> GetAllAsync();
    Task<TrainerResponseDto> GetByIdAsync(string id);
    Task<TrainerResponseDto> CreateAsync(CreateTrainerDto dto);
    Task<TrainerResponseDto> UpdateAsync(string id, UpdateTrainerDto dto);
    Task DeleteAsync(string id);

    // ---- ЛР5: бізнес-обчислення над колекцією (LINQ) ----
    Task<decimal> GetAverageHourlyRateAsync();
    Task<int> GetActiveCountAsync();
    Task<TrainerResponseDto> GetTopPaidAsync(string? specialization = null);
    Task<List<TrainerResponseDto>> GetBySpecializationAsync(string specialization);
    Task<TrainerStatsDto> GetStatsAsync();
}
