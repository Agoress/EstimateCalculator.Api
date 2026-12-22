using EstimateCalculator.Api.Models;

namespace EstimateCalculator.Api.Services;

public class EstimateService : IEstimateService
{
    private readonly IMaterialService _materialService;
    private readonly IWorkTypeService _workTypeService;

    public EstimateService(IMaterialService materialService, IWorkTypeService workTypeService)
    {
        _materialService = materialService;
        _workTypeService = workTypeService;
    }

    private static readonly Dictionary<string, decimal> UrgencyCoefficients = new()
    {
        { "low", 1.0m },
        { "normal", 1.1m },
        { "high", 1.25m }
    };

    public EstimateResponse Calculate(EstimateRequest request)
    {
        var workType = _workTypeService.GetByName(request.WorkType)
            ?? throw new ArgumentException($"Неизвестный тип работ: {request.WorkType}");

        if (!UrgencyCoefficients.TryGetValue(request.Urgency, out var urgencyCoefficient))
            throw new ArgumentException($"Неизвестная срочность: {request.Urgency}");

        var material = _materialService.GetById(request.MaterialId)
            ?? throw new ArgumentException($"Материал с id={request.MaterialId} не найден");

        var materialsCost = (decimal)request.Quantity * material.BasePrice;
        var workCost = (decimal)request.RoomArea * workType.PricePerUnit;

        // Заглушка внешнего API доставки (в Практике 6 заменим на HTTP-вызов)
        var deliveryCost = 0m;
        var deliveryAvailable = true;
        if (request.IncludeDelivery)
        {
            deliveryCost = 1500m + (decimal)Math.Ceiling(request.Quantity / 100) * 300m;
        }

        // Заглушка внешнего API курса валют
        var currency = request.TargetCurrency;
        var rate = currency == "USD" ? 0.011m : currency == "EUR" ? 0.010m : 1m;

        var total = (materialsCost + workCost + deliveryCost) * urgencyCoefficient * rate;

        return new EstimateResponse
        {
            MaterialsCost = materialsCost,
            WorkCost = workCost,
            UrgencyCoefficient = urgencyCoefficient,
            DeliveryCost = deliveryCost,
            DeliveryAvailable = deliveryAvailable,
            Currency = currency,
            Total = Math.Round(total, 2),
            Details = new EstimateDetails
            {
                WorkType = workType.Name,
                PricePerUnit = workType.PricePerUnit,
                MaterialQuantity = request.Quantity,
                MaterialUnitPrice = material.BasePrice
            }
        };
    }
}