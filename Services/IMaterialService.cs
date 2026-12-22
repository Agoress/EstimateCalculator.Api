using EstimateCalculator.Api.Models;

namespace EstimateCalculator.Api.Services;

public interface IMaterialService
{
    IEnumerable<Material> GetAll(string? category = null);
    Material? GetById(int id);
}
