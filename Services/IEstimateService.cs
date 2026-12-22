using EstimateCalculator.Api.Models;

namespace EstimateCalculator.Api.Services;

public interface IEstimateService
{
    EstimateResponse Calculate(EstimateRequest request);
}