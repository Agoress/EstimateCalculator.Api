namespace EstimateCalculator.Api.Models;

public class WorkType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal PricePerUnit { get; set; }
    public decimal ComplexityFactor { get; set; }
}
