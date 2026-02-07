using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;
using SugarStatistic.Models.DTO;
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

        var overallStats = await query
            .GroupBy(m => 1)
            .Select(g => new
            {
                Average = g.Average(m => m.Value),
                Min = g.Min(m => m.Value),
                Max = g.Max(m => m.Value),
                Count = g.Count()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (overallStats == null || overallStats.Count == 0)
        {
            return new SugarStatisticsOverallDto(0, 0, 0, 0, new List<SugarTimeAfterEatingStatDto>());
        }

        var (roundedAvg, _, _) = RoundStats(overallStats.Average, overallStats.Min, overallStats.Max);

        var byTimeAfterEating = await query
            .GroupBy(m => m.TimesAfterEating ?? SugarTimesMeasurementAfterEating.None)
            .Select(g => new SugarTimeAfterEatingStatDto(
                g.Key,
                Math.Round(g.Average(m => m.Value), 2),
                g.Count()
            ))
            .ToListAsync(cancellationToken);

        return new SugarStatisticsOverallDto(roundedAvg, overallStats.Min, overallStats.Max, overallStats.Count, byTimeAfterEating);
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

        if (startDate.HasValue)
        {
            query = query.Where(m => m.DateTime >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(m => m.DateTime <= endDate.Value);
        }

        if (timesAfterEating.HasValue && Enum.IsDefined(typeof(SugarTimesMeasurementAfterEating), timesAfterEating.Value))
        {
            query = query.Where(m => m.TimesAfterEating == (SugarTimesMeasurementAfterEating)timesAfterEating.Value);
        }

        var stats = await query
            .GroupBy(m => 1)
            .Select(g => new
            {
                Average = g.Average(m => m.Value),
                Min = g.Min(m => m.Value),
                Max = g.Max(m => m.Value),
                Count = g.Count()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (stats == null || stats.Count == 0)
        {
            return new SugarStatisticsAverageDto(0, 0, 0, 0, null);
        }

        var (roundedAvg, _, _) = RoundStats(stats.Average, stats.Min, stats.Max);

        DateRangeDto? period = null;
        if (startDate.HasValue || endDate.HasValue)
        {
            var actualStart = startDate ?? await query.MinAsync(m => m.DateTime, cancellationToken);
            var actualEnd = endDate ?? await query.MaxAsync(m => m.DateTime, cancellationToken);
            period = new DateRangeDto(actualStart, actualEnd);
        }

        return new SugarStatisticsAverageDto(roundedAvg, stats.Min, stats.Max, stats.Count, period);
    }
}
