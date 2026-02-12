using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Interfaces;
using SugarStatistic.Models.Models;
using SugarStatistic.Models.Models.Enums;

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

        query = ApplyDateFilter(query, startDate, endDate);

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

    /// <inheritdoc />
    public async Task<PressureTrendDto> GetTrendsAsync(
        string userEmail,
        TrendPeriod groupBy,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken cancellationToken)
    {
        var query = dbContext.PressureMeasurements
            .Where(m => !m.IsDeleted && m.UserEmail == userEmail);

        query = ApplyDateFilter(query, startDate, endDate);

        var measurements = await query
            .OrderBy(m => m.DateTime)
            .ToListAsync(cancellationToken);

        if (measurements.Count == 0)
        {
            return new PressureTrendDto(groupBy, null, []);
        }

        var points = measurements
            .GroupBy(m => GetPeriodStart(m.DateTime, groupBy))
            .OrderBy(g => g.Key)
            .Select(g => new PressureTrendPointDto(
                g.Key,
                Math.Round(g.Average(m => m.UpperPressure), 2),
                g.Min(m => m.UpperPressure),
                g.Max(m => m.UpperPressure),
                Math.Round(g.Average(m => m.LowerPressure), 2),
                g.Min(m => m.LowerPressure),
                g.Max(m => m.LowerPressure),
                g.Count()
            ))
            .ToList();

        var period = BuildDateRange(startDate, endDate,
            measurements[0].DateTime, measurements[^1].DateTime);

        return new PressureTrendDto(groupBy, period, points);
    }
}
