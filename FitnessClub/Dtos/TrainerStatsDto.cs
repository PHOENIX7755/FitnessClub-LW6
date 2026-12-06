namespace FitnessClub.Api.Dtos;

/// <summary>Агрегована статистика по тренерах (ЛР5, завдання 2).</summary>
public class TrainerStatsDto
{
    public int TotalCount { get; set; }
    public int ActiveCount { get; set; }
    public decimal AverageHourlyRate { get; set; }
    public decimal MaxHourlyRate { get; set; }
    public decimal TotalBalance { get; set; }
}
