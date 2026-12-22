namespace EstimateCalculator.Api.Models;

public class DeliveryRequest
{
    public string Address { get; set; } = string.Empty;
    public double Weight { get; set; }
}
