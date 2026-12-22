namespace EstimateCalculator.Api.Models;

public class EstimateResponse
{
    public decimal MaterialsCost { get; set; }
    public decimal WorkCost { get; set; }
    public decimal UrgencyCoefficient { get; set; }

    /// <summary>Время работ в минутах (из W), если IncludePlan = true и W доступен.</summary>
    public int? EstimatedMinutes { get; set; }

    /// <summary>Стоимость работ с учётом времени (если задан HourlyRate).</summary>
    public decimal? LaborCost { get; set; }

    /// <summary>Источник данных о времени: "W" или "fallback".</summary>
    public string PlanSource { get; set; } = "not_requested";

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