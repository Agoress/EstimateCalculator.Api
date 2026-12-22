using System.ComponentModel.DataAnnotations;

namespace EstimateCalculator.Api.Models;

public class EstimateRequest
{
    [Range(0.1, 10000, ErrorMessage = "Площадь должна быть больше 0")]
    public double RoomArea { get; set; }

    [Required(ErrorMessage = "Тип работ обязателен")]
    public string WorkType { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Некорректный идентификатор материала")]
    public int MaterialId { get; set; }

    [Range(0.1, 100000, ErrorMessage = "Количество должно быть больше 0")]
    public double Quantity { get; set; }

    public string Urgency { get; set; } = "normal";

    /// <summary>Запросить план работ у Work Planner Room (W).</summary>
    public bool IncludePlan { get; set; }

    /// <summary>Ставка за час работ для расчёта LaborCost (опционально).</summary>
    public decimal? HourlyRate { get; set; }
}