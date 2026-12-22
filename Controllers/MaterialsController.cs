using Microsoft.AspNetCore.Mvc;
using EstimateCalculator.Api.Models;
using EstimateCalculator.Api.Services;

namespace EstimateCalculator.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class MaterialsController : ControllerBase
{
    private readonly IMaterialService _materialService;

    public MaterialsController(IMaterialService materialService)
    {
        _materialService = materialService;
    }

    /// <summary>Справочник материалов (опционально — фильтр по категории).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Material>), StatusCodes.Status200OK)]
    public IActionResult Get([FromQuery] string? category = null)
    {
        return Ok(_materialService.GetAll(category));
    }

    /// <summary>Материал по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Material), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var material = _materialService.GetById(id);
        if (material is null)
            return NotFound(new { message = $"Материал с id={id} не найден" });
        return Ok(material);
    }
}