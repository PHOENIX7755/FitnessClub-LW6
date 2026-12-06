namespace FitnessClub.Api.Models;

public class ClientMembership : IEntity
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    [BsonRepresentation(BsonType.String)]
    public MembershipCategory Category { get; set; }
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime ValidFrom { get; set; }
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime ValidTo { get; set; }
    public int RemainingVisits { get; set; }
    public bool IsActive { get; set; } = true;
}
