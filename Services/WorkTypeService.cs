using EstimateCalculator.Api.Models;

namespace EstimateCalculator.Api.Services;

public class WorkTypeService : IWorkTypeService
{
    private static readonly List<WorkType> WorkTypes = new()
    {
        new WorkType { Id = 1, Name = "tiling", PricePerUnit = 600m, ComplexityFactor = 1.2m },
        new WorkType { Id = 2, Name = "painting", PricePerUnit = 350m, ComplexityFactor = 1.0m },
        new WorkType { Id = 3, Name = "flooring", PricePerUnit = 500m, ComplexityFactor = 1.1m }
    };

    public IEnumerable<WorkType> GetAll() => WorkTypes;

    public WorkType? GetByName(string name) =>
        WorkTypes.FirstOrDefault(w => w.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
}