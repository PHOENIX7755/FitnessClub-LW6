namespace FitnessClub.Api.Models;

public class TrainingSession : IEntity
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;
    [BsonRepresentation(BsonType.ObjectId)]
    public string TrainerId { get; set; } = string.Empty;
    [BsonRepresentation(BsonType.ObjectId)]
    public string MembershipId { get; set; } = string.Empty;
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime StartTime { get; set; }
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime EndTime { get; set; }
    public int DurationMinutes { get; set; }
    [BsonRepresentation(BsonType.String)]
    public SessionStatus Status { get; set; } = SessionStatus.Booked;
    public decimal Price { get; set; }
    /// <summary>true — візит тимчасово зарезервовано на балансі абонемента.</summary>
    public bool VisitReserved { get; set; }
    public decimal TrainerPayout { get; set; }
}
