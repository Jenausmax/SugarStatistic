using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Core.Services;

/// <summary>
/// Сервис для получения статистических данных по измерениям давления.
/// </summary>
public class PressureStatisticsService(SugarStatisticContextBase dbContext) : StatisticsServiceBase, IPressureStatisticsService
{
    /// <inheritdoc />
    public async Task<PressureStatisticsOverallDto> GetOverallStatisticsAsync(
        string userEmail,
        CancellationToken cancellationToken)
    {
        var query = dbContext.PressureMeasurements
            .Where(m => !m.IsDeleted && m.UserEmail == userEmail);

        var stats = await GetDualStatsAsync(query, m => m.UpperPressure, m => m.LowerPressure, cancellationToken);

        if (stats == null)
        {
            return new PressureStatisticsOverallDto(0, 0, 0, 0, 0, 0, 0);
        }

        return new PressureStatisticsOverallDto(
            stats.PrimaryAvg, stats.PrimaryMin, stats.PrimaryMax,
            stats.SecondaryAvg, stats.SecondaryMin, stats.SecondaryMax,
            stats.Count
        );
    }

    /// <inheritdoc />
    public async Task<PressureStatisticsPeriodDto> GetPeriodStatisticsAsync(
        string userEmail,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken cancellationToken)
    {
        var query = dbContext.PressureMeasurements
            .Where(m => !m.IsDeleted && m.UserEmail == userEmail);

        if (startDate.HasValue)
        {
            query = query.Where(m => m.DateTime >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(m => m.DateTime <= endDate.Value);
        }

        var stats = await GetDualStatsAsync(query, m => m.UpperPressure, m => m.LowerPressure, cancellationToken);

        if (stats == null)
        {
            return new PressureStatisticsPeriodDto(0, 0, 0, 0, 0, 0, 0, null);
        }

        DateRangeDto? period = null;
        if (startDate.HasValue || endDate.HasValue)
        {
            var actualStart = startDate ?? await query.MinAsync(m => m.DateTime, cancellationToken);
            var actualEnd = endDate ?? await query.MaxAsync(m => m.DateTime, cancellationToken);
            period = new DateRangeDto(actualStart, actualEnd);
        }

        return new PressureStatisticsPeriodDto(
            stats.PrimaryAvg, stats.PrimaryMin, stats.PrimaryMax,
            stats.SecondaryAvg, stats.SecondaryMin, stats.SecondaryMax,
            stats.Count,
            period
        );
    }
}
