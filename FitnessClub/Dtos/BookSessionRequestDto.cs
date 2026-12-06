namespace FitnessClub.Api.Dtos;

public class BookSessionRequestDto
{
    [Required] public string TrainerId { get; set; } = string.Empty;
    [Required] public string MembershipId { get; set; } = string.Empty;
    [Required] public DateTime StartTime { get; set; }
    [Range(15, 240)] public int DurationMinutes { get; set; } = 60;
}
