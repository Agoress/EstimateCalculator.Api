using EstimateCalculator.Api.Models;

namespace EstimateCalculator.Api.Services;

public interface IEstimateService
{
    Task<EstimateResponse> CalculateAsync(EstimateRequest request);
}