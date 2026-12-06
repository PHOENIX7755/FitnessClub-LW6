namespace FitnessClub.Api.Dtos;

public class MembershipResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public MembershipCategory Category { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public int RemainingVisits { get; set; }
    public bool IsActive { get; set; }
}
