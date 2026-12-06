namespace FitnessClub.Api.Dtos;

public class CreateMembershipDto
{
    [Required, StringLength(100)] public string ClientName { get; set; } = string.Empty;
    public MembershipCategory Category { get; set; }
    [Required] public DateTime ValidFrom { get; set; }
    [Required] public DateTime ValidTo { get; set; }
    [Range(0, 10000)] public int RemainingVisits { get; set; }
    public bool IsActive { get; set; } = true;
}
