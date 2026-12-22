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

    public bool IncludeDelivery { get; set; }

    public string? DeliveryAddress { get; set; }

    public string TargetCurrency { get; set; } = "RUB";
}
