namespace FitnessClub.Api.Models;

public class Trainer : IEntity
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public decimal HourlyRate { get; set; }
    public bool IsActive { get; set; } = true;
    /// <summary>Нараховані тренеру винагороди/компенсації.</summary>
    public decimal Balance { get; set; }
}
