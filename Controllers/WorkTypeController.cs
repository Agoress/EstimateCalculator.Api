using Microsoft.AspNetCore.Mvc;
using EstimateCalculator.Api.Models;
using EstimateCalculator.Api.Services;

namespace EstimateCalculator.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class WorkTypesController : ControllerBase
{
    private readonly IWorkTypeService _workTypeService;

    public WorkTypesController(IWorkTypeService workTypeService)
    {
        _workTypeService = workTypeService;
    }

    /// <summary>Справочник типов работ.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<WorkType>), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(_workTypeService.GetAll());
    }
}