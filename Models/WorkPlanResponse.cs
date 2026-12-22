using System.Text.Json.Serialization;

namespace EstimateCalculator.Api.Models;

public class WorkPlanResponse
{
    [JsonPropertyName("totalMinutes")]
    public int TotalMinutes { get; set; }
}