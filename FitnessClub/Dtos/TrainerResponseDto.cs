namespace FitnessClub.Api.Dtos;

public class TrainerResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public decimal HourlyRate { get; set; }
    public bool IsActive { get; set; }
    public decimal Balance { get; set; }
}
