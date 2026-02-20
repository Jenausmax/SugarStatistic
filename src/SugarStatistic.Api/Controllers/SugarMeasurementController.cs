using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Interfaces;
using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SugarMeasurementController(
    ISugarMeasurementService sugarMeasurementService,
    ISugarStatisticsService statisticsService,
    ISugarAnomalyService anomalyService) : ControllerBase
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

    [HttpGet]
    [Route("ByUser/{userEmail}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByUserAsync(string userEmail)
    {
        var allMeasurements = await sugarMeasurementService.GetAsync(CancellationToken.None);
        var userMeasurements = allMeasurements.Where(m => m.UserEmail == userEmail).ToList();
        return Ok(userMeasurements);
    }

    [HttpPost]
    [Route("Create")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAsync(SugarMeasurementDto sugarMeasurementDto)
    {
        // UserEmail обязательно должен быть заполнен
        if (string.IsNullOrWhiteSpace(sugarMeasurementDto.UserEmail))
        {
            return BadRequest(new { error = "UserEmail is required" });
        }

        return Ok(await sugarMeasurementService.CreateAsync(sugarMeasurementDto, CancellationToken.None));
    }

    /// <summary>
    /// Получить общую статистику сахара за всё время.
    /// </summary>
    /// <param name="userEmail">Email пользователя.</param>
    /// <returns>Статистика за всё время.</returns>
    [HttpGet]
    [Route("statistics/overall")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SugarStatisticsOverallDto>> GetOverallStatistics(
        [FromQuery] string userEmail)
    {
        if (string.IsNullOrWhiteSpace(userEmail))
        {
            return BadRequest(new { error = "UserEmail is required" });
        }

        var result = await statisticsService.GetOverallStatisticsAsync(userEmail, CancellationToken.None);
        return Ok(result);
    }

    /// <summary>
    /// Получить средние значения сахара за период.
    /// </summary>
    /// <param name="userEmail">Email пользователя.</param>
    /// <param name="startDate">Начало периода (опционально).</param>
    /// <param name="endDate">Конец периода (опционально).</param>
    /// <param name="timesAfterEating">Фильтр по времени после еды: 0=до еды, 1=1ч, 2=2ч (опционально).</param>
    /// <returns>Статистика за период.</returns>
    [HttpGet]
    [Route("statistics/average")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SugarStatisticsAverageDto>> GetAverageStatistics(
        [FromQuery] string userEmail,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? timesAfterEating = null)
    {
        if (string.IsNullOrWhiteSpace(userEmail))
        {
            return BadRequest(new { error = "UserEmail is required" });
        }

        var result = await statisticsService.GetPeriodStatisticsAsync(
            userEmail, startDate, endDate, timesAfterEating, CancellationToken.None);
        return Ok(result);
    }

    /// <summary>
    /// Получить тренды сахара с группировкой по периодам.
    /// </summary>
    /// <param name="userEmail">Email пользователя.</param>
    /// <param name="groupBy">Период группировки: 0=день, 1=неделя, 2=месяц.</param>
    /// <param name="startDate">Начало периода (опционально).</param>
    /// <param name="endDate">Конец периода (опционально).</param>
    /// <param name="timesAfterEating">Фильтр по времени после еды (опционально).</param>
    /// <returns>Тренды сахара.</returns>
    [HttpGet]
    [Route("statistics/trends")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SugarTrendDto>> GetTrends(
        [FromQuery] string userEmail,
        [FromQuery] TrendPeriod groupBy = TrendPeriod.Day,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? timesAfterEating = null)
    {
        if (string.IsNullOrWhiteSpace(userEmail))
        {
            return BadRequest(new { error = "UserEmail is required" });
        }

        var result = await statisticsService.GetTrendsAsync(
            userEmail, groupBy, startDate, endDate, timesAfterEating, CancellationToken.None);
        return Ok(result);
    }

    /// <summary>
    /// Получить отчёт об аномалиях сахара для пользователя.
    /// </summary>
    /// <param name="userEmail">Email пользователя.</param>
    /// <param name="startDate">Начало периода (опционально).</param>
    /// <param name="endDate">Конец периода (опционально).</param>
    /// <param name="timesAfterEating">Фильтр по времени после еды (опционально).</param>
    /// <returns>Отчёт об аномалиях.</returns>
    [HttpGet]
    [Route("statistics/anomalies")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SugarAnomalyReportDto>> GetAnomalies(
        [FromQuery] string userEmail,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? timesAfterEating = null)
    {
        if (string.IsNullOrWhiteSpace(userEmail))
        {
            return BadRequest(new { error = "UserEmail is required" });
        }

        var result = await anomalyService.GetAnomaliesAsync(
            userEmail, startDate, endDate, timesAfterEating, CancellationToken.None);
        return Ok(result);
    }
}