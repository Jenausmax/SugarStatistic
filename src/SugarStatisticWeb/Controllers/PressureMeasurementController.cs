using Microsoft.AspNetCore.Mvc;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Interfaces;

namespace SugarStatisticWeb.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PressureMeasurementController(
    IPressureMeasurementService pressureMeasurementService) : ControllerBase
{
    [HttpGet]
    [Route("All")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllAsync()
    {
        return Ok(await pressureMeasurementService.GetAsync(CancellationToken.None));
    }
    
    [HttpPost]
    [Route("Create")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAsync(PressureMeasurementDto pressureMeasurementDto)
    {
        return Ok(await pressureMeasurementService.CreateAsync(pressureMeasurementDto, CancellationToken.None));
    }
}