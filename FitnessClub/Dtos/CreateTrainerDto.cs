namespace FitnessClub.Api.Dtos;

public class CreateTrainerDto
{
    [Required, StringLength(100)] public string FullName { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    [Range(0.01, 100000)] public decimal HourlyRate { get; set; }
    public bool IsActive { get; set; } = true;
}
