using EstimateCalculator.Api.Models;

namespace EstimateCalculator.Api.Services;

public interface IWorkTypeService
{
    IEnumerable<WorkType> GetAll();
    WorkType? GetByName(string name);
}