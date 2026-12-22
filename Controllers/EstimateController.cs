using Microsoft.AspNetCore.Mvc;
using EstimateCalculator.Api.Models;
using EstimateCalculator.Api.Services;

namespace EstimateCalculator.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class EstimateController : ControllerBase
{
    private readonly IEstimateService _estimateService;

    public EstimateController(IEstimateService estimateService)
    {
        _estimateService = estimateService;
    }

    /// <summary>Расчёт сметы по параметрам работ.</summary>
    [HttpPost("calculate")]
    [ProducesResponseType(typeof(EstimateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Calculate([FromBody] EstimateRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = _estimateService.Calculate(request);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}