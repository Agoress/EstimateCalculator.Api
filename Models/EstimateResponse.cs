namespace EstimateCalculator.Api.Models;

public class EstimateResponse
{
    public decimal MaterialsCost { get; set; }
    public decimal WorkCost { get; set; }
    public decimal UrgencyCoefficient { get; set; }
    public decimal DeliveryCost { get; set; }
    public bool DeliveryAvailable { get; set; }
    public string Currency { get; set; } = "RUB";
    public decimal Total { get; set; }
    public EstimateDetails Details { get; set; } = new();
}

public class EstimateDetails
{
    public string WorkType { get; set; } = string.Empty;
    public decimal PricePerUnit { get; set; }
    public double MaterialQuantity { get; set; }
    public decimal MaterialUnitPrice { get; set; }
}