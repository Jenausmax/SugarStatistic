using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Interfaces;
using SugarStatistic.Models.Models;
using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Core.Services;

/// <summary>
/// Сервис для получения статистических данных по измерениям сахара.
/// </summary>
public class SugarStatisticsService(SugarStatisticContextBase dbContext) : StatisticsServiceBase, ISugarStatisticsService
{
    /// <inheritdoc />
    public async Task<SugarStatisticsOverallDto> GetOverallStatisticsAsync(
        string userEmail,
        CancellationToken cancellationToken)
    {
        var query = dbContext.SugarMeasurements
            .Where(m => !m.IsDeleted && m.UserEmail == userEmail);

        var stats = await GetSingleStatsAsync(query, m => m.Value, cancellationToken);

        if (stats == null)
        {
            return new SugarStatisticsOverallDto(0, 0, 0, 0, new List<SugarTimeAfterEatingStatDto>());
        }

        var byTimeAfterEating = await query
            .GroupBy(m => m.TimesAfterEating ?? SugarTimesMeasurementAfterEating.None)
            .Select(g => new SugarTimeAfterEatingStatDto(
                g.Key,
                Math.Round(g.Average(m => m.Value), 2),
                g.Count()
            ))
            .ToListAsync(cancellationToken);

        return new SugarStatisticsOverallDto(stats.Average, stats.Min, stats.Max, stats.Count, byTimeAfterEating);
    }

    /// <inheritdoc />
    public async Task<SugarStatisticsAverageDto> GetPeriodStatisticsAsync(
        string userEmail,
        DateTime? startDate,
        DateTime? endDate,
        int? timesAfterEating,
        CancellationToken cancellationToken)
    {
        var query = dbContext.SugarMeasurements
            .Where(m => !m.IsDeleted && m.UserEmail == userEmail);

        query = ApplyDateFilter(query, startDate, endDate);

        if (timesAfterEating.HasValue && Enum.IsDefined(typeof(SugarTimesMeasurementAfterEating), timesAfterEating.Value))
        {
            query = query.Where(m => m.TimesAfterEating == (SugarTimesMeasurementAfterEating)timesAfterEating.Value);
        }

        var stats = await GetSingleStatsAsync(query, m => m.Value, cancellationToken);

        if (stats == null)
        {
            return new SugarStatisticsAverageDto(0, 0, 0, 0, null);
        }

        DateRangeDto? period = null;
        if (startDate.HasValue || endDate.HasValue)
        {
            var actualStart = startDate ?? await query.MinAsync(m => m.DateTime, cancellationToken);
            var actualEnd = endDate ?? await query.MaxAsync(m => m.DateTime, cancellationToken);
            period = new DateRangeDto(actualStart, actualEnd);
        }

        return new SugarStatisticsAverageDto(stats.Average, stats.Min, stats.Max, stats.Count, period);
    }

    /// <inheritdoc />
    public async Task<SugarTrendDto> GetTrendsAsync(
        string userEmail,
        TrendPeriod groupBy,
        DateTime? startDate,
        DateTime? endDate,
        int? timesAfterEating,
        CancellationToken cancellationToken)
    {
        var query = dbContext.SugarMeasurements
            .Where(m => !m.IsDeleted && m.UserEmail == userEmail);

        query = ApplyDateFilter(query, startDate, endDate);

        if (timesAfterEating.HasValue && Enum.IsDefined(typeof(SugarTimesMeasurementAfterEating), timesAfterEating.Value))
        {
            query = query.Where(m => m.TimesAfterEating == (SugarTimesMeasurementAfterEating)timesAfterEating.Value);
        }

        var measurements = await query
            .OrderBy(m => m.DateTime)
            .ToListAsync(cancellationToken);

        if (measurements.Count == 0)
        {
            return new SugarTrendDto(groupBy, null, []);
        }

        var points = measurements
            .GroupBy(m => GetPeriodStart(m.DateTime, groupBy))
            .OrderBy(g => g.Key)
            .Select(g => new SugarTrendPointDto(
                g.Key,
                Math.Round(g.Average(m => m.Value), 2),
                g.Min(m => m.Value),
                g.Max(m => m.Value),
                g.Count()
            ))
            .ToList();

        var period = BuildDateRange(startDate, endDate,
            measurements[0].DateTime, measurements[^1].DateTime);

        return new SugarTrendDto(groupBy, period, points);
    }
}
