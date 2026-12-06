namespace FitnessClub.Api.Dtos;

public class FinishSessionResponseDto
{
    public string SessionId { get; set; } = string.Empty;
    public SessionStatus Status { get; set; }
    public decimal TrainerPayout { get; set; }
    public bool VisitReturned { get; set; }
    public string Message { get; set; } = string.Empty;
}
