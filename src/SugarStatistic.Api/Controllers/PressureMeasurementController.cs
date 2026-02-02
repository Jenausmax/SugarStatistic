using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Interfaces;

namespace SugarStatistic.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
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

    [HttpGet]
    [Route("ByUser/{userEmail}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByUserAsync(string userEmail)
    {
        var allMeasurements = await pressureMeasurementService.GetAsync(CancellationToken.None);
        var userMeasurements = allMeasurements.Where(m => m.UserEmail == userEmail).ToList();
        return Ok(userMeasurements);
    }

    [HttpPost]
    [Route("Create")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAsync(PressureMeasurementDto pressureMeasurementDto)
    {
        // UserEmail обязательно должен быть заполнен
        if (string.IsNullOrWhiteSpace(pressureMeasurementDto.UserEmail))
        {
            return BadRequest(new { error = "UserEmail is required" });
        }

        return Ok(await pressureMeasurementService.CreateAsync(pressureMeasurementDto, CancellationToken.None));
    }
}