using Microsoft.EntityFrameworkCore;
using SugarStatistic.Core.Models;
using SugarStatistic.Data;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Models;
using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Core.Services;

/// <summary>
/// Базовый класс для статистических сервисов. Содержит общие вспомогательные методы.
/// </summary>
public abstract class StatisticsServiceBase
{
    /// <summary>
    /// Округлить значения статистики.
    /// </summary>
    protected static (double Average, double Min, double Max) RoundStats(
        double average, double min, double max, int decimals = 2)
    {
        return (Math.Round(average, decimals), min, max);
    }

    /// <summary>
    /// Применить фильтр по диапазону дат к запросу.
    /// </summary>
    protected static IQueryable<T> ApplyDateFilter<T>(
        IQueryable<T> query, DateTime? startDate, DateTime? endDate)
        where T : Measurement
    {
        if (startDate.HasValue)
        {
            query = query.Where(m => m.DateTime >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(m => m.DateTime <= endDate.Value);
        }

        return query;
    }

    /// <summary>
    /// Получить начало периода для группировки тренда.
    /// </summary>
    protected static DateTime GetPeriodStart(DateTime dateTime, TrendPeriod period)
    {
        return period switch
        {
            TrendPeriod.Day => dateTime.Date,
            TrendPeriod.Week => dateTime.Date.AddDays(-(int)dateTime.DayOfWeek + (int)DayOfWeek.Monday),
            TrendPeriod.Month => new DateTime(dateTime.Year, dateTime.Month, 1),
            _ => dateTime.Date
        };
    }

    /// <summary>
    /// Построить DateRangeDto по фактическим данным.
    /// </summary>
    protected static DateRangeDto? BuildDateRange(
        DateTime? startDate, DateTime? endDate, DateTime? actualMin, DateTime? actualMax)
    {
        if (!startDate.HasValue && !endDate.HasValue)
        {
            return null;
        }

        return new DateRangeDto(
            startDate ?? actualMin ?? DateTime.MinValue,
            endDate ?? actualMax ?? DateTime.MaxValue);
    }

    /// <summary>
    /// Получить базовую статистику для двух показателей (например, систолического и диастолического давления).
    /// </summary>
    protected static async Task<DualStatsResult?> GetDualStatsAsync<T>(
        IQueryable<T> query,
        Func<T, int> primarySelector,
        Func<T, int> secondarySelector,
        CancellationToken cancellationToken)
        where T : Measurement
    {
        var stats = await query
            .GroupBy(m => 1)
            .Select(g => new
            {
                PrimaryAvg = g.Average(primarySelector),
                PrimaryMin = g.Min(primarySelector),
                PrimaryMax = g.Max(primarySelector),
                SecondaryAvg = g.Average(secondarySelector),
                SecondaryMin = g.Min(secondarySelector),
                SecondaryMax = g.Max(secondarySelector),
                Count = g.Count()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (stats == null || stats.Count == 0)
        {
            return null;
        }

        return new DualStatsResult(
            Math.Round(stats.PrimaryAvg, 2), stats.PrimaryMin, stats.PrimaryMax,
            Math.Round(stats.SecondaryAvg, 2), stats.SecondaryMin, stats.SecondaryMax,
            stats.Count
        );
    }

    /// <summary>
    /// Получить базовую статистику для одного показателя.
    /// </summary>
    protected static async Task<SingleStatsResult?> GetSingleStatsAsync<T>(
        IQueryable<T> query,
        Func<T, double> valueSelector,
        CancellationToken cancellationToken)
        where T : Measurement
    {
        var stats = await query
            .GroupBy(m => 1)
            .Select(g => new
            {
                Average = g.Average(valueSelector),
                Min = g.Min(valueSelector),
                Max = g.Max(valueSelector),
                Count = g.Count()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (stats == null || stats.Count == 0)
        {
            return null;
        }

        return new SingleStatsResult(
            Math.Round(stats.Average, 2), stats.Min, stats.Max, stats.Count
        );
    }
}
