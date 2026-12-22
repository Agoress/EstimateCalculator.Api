using EstimateCalculator.Api.Models;

namespace EstimateCalculator.Api.Services;

public class EstimateService : IEstimateService
{
    private readonly IMaterialService _materialService;
    private readonly IWorkTypeService _workTypeService;
    private readonly IWorkPlannerClient _workPlanner;

    public EstimateService(
        IMaterialService materialService,
        IWorkTypeService workTypeService,
        IWorkPlannerClient workPlanner)
    {
        _materialService = materialService;
        _workTypeService = workTypeService;
        _workPlanner = workPlanner;
    }

    private static readonly Dictionary<string, decimal> UrgencyCoefficients = new()
    {
        { "low", 1.0m },
        { "normal", 1.1m },
        { "high", 1.25m }
    };

    public async Task<EstimateResponse> CalculateAsync(EstimateRequest request)
    {
        var workType = _workTypeService.GetByName(request.WorkType)
            ?? throw new ArgumentException($"Неизвестный тип работ: {request.WorkType}");

        if (!UrgencyCoefficients.TryGetValue(request.Urgency, out var urgencyCoefficient))
            throw new ArgumentException($"Неизвестная срочность: {request.Urgency}");

        var material = _materialService.GetById(request.MaterialId)
            ?? throw new ArgumentException($"Материал с id={request.MaterialId} не найден");

        var materialsCost = (decimal)request.Quantity * material.BasePrice;
        var workCost = (decimal)request.RoomArea * workType.PricePerUnit;

        int? estimatedMinutes = null;
        decimal? laborCost = null;
        var planSource = "not_requested";

        if (request.IncludePlan)
        {
            var plan = await _workPlanner.GetWorkPlanAsync(new WorkPlanRequest
            {
                Floor = new WorkPlanSurface
                {
                    Area = request.RoomArea,
                    WorkType = request.WorkType,
                    Material = material.Category
                }
            });

            if (plan is not null)
            {
                estimatedMinutes = plan.TotalMinutes;
                planSource = "W";
                if (request.HourlyRate.HasValue)
                    laborCost = Math.Round(plan.TotalMinutes / 60m * request.HourlyRate.Value, 2);
            }
            else
            {
                planSource = "fallback";
            }
        }

        var total = (materialsCost + workCost) * urgencyCoefficient;
        if (laborCost.HasValue)
            total += laborCost.Value;

        return new EstimateResponse
        {
            MaterialsCost = materialsCost,
            WorkCost = workCost,
            UrgencyCoefficient = urgencyCoefficient,
            EstimatedMinutes = estimatedMinutes,
            LaborCost = laborCost,
            PlanSource = planSource,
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