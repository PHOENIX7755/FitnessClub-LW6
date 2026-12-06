namespace FitnessClub.Api.Dtos;

public class FinishSessionRequestDto
{
    [Required] public SessionAction Action { get; set; }
}
