using Microsoft.AspNetCore.Mvc;
using SugarStatistic.Core.Services;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Interfaces;

namespace SugarStatisticWeb.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SugarMeasurementController(
    ISugarMeasurementService sugarMeasurementService) : ControllerBase
{
    [HttpGet]
    [Route("All")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllAsync()
    {
        return Ok(await sugarMeasurementService.GetAsync(CancellationToken.None));
    }
    
    [HttpPost]
    [Route("Create")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAsync(SugarMeasurementDto sugarMeasurementDto)
    {
        return Ok(await sugarMeasurementService.CreateAsync(sugarMeasurementDto, CancellationToken.None));
    }
}