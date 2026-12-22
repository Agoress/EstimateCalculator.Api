namespace EstimateCalculator.Api.Models;

public class WorkPlanRequest
{
    public WorkPlanSurface Floor { get; set; } = new();
}

public class WorkPlanSurface
{
    public double Area { get; set; }
    public string WorkType { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
}