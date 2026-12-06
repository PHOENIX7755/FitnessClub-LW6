namespace FitnessClub.Api.Dtos;

public class CostResponseDto
{
    public string SessionId { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal FinalPrice { get; set; }
    public bool FreeEntry { get; set; }
}
