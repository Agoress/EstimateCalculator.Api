using EstimateCalculator.Api.Models;

namespace EstimateCalculator.Api.Services;

public interface IWorkPlannerClient
{
    Task<WorkPlanResponse?> GetWorkPlanAsync(WorkPlanRequest request, CancellationToken ct = default);
}