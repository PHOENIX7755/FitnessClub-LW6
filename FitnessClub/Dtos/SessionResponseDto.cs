namespace FitnessClub.Api.Dtos;

public class SessionResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string TrainerId { get; set; } = string.Empty;
    public string MembershipId { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int DurationMinutes { get; set; }
    public SessionStatus Status { get; set; }
    public decimal Price { get; set; }
    public bool VisitReserved { get; set; }
    public decimal TrainerPayout { get; set; }
}
