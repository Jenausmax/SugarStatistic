using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;
using SugarStatistic.Models.DTO;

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

        var stats = await query
            .GroupBy(m => 1)
            .Select(g => new
            {
                AverageSystolic = g.Average(m => m.UpperPressure),
                MinSystolic = g.Min(m => m.UpperPressure),
                MaxSystolic = g.Max(m => m.UpperPressure),
                AverageDiastolic = g.Average(m => m.LowerPressure),
                MinDiastolic = g.Min(m => m.LowerPressure),
                MaxDiastolic = g.Max(m => m.LowerPressure),
                Count = g.Count()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (stats == null || stats.Count == 0)
        {
            return new PressureStatisticsOverallDto(0, 0, 0, 0, 0, 0, 0);
        }

        var (roundedAvgSys, _, _) = RoundStats(stats.AverageSystolic, stats.MinSystolic, stats.MaxSystolic);
        var (roundedAvgDia, _, _) = RoundStats(stats.AverageDiastolic, stats.MinDiastolic, stats.MaxDiastolic);

        return new PressureStatisticsOverallDto(
            roundedAvgSys, stats.MinSystolic, stats.MaxSystolic,
            roundedAvgDia, stats.MinDiastolic, stats.MaxDiastolic,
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

        var stats = await query
            .GroupBy(m => 1)
            .Select(g => new
            {
                AverageSystolic = g.Average(m => m.UpperPressure),
                MinSystolic = g.Min(m => m.UpperPressure),
                MaxSystolic = g.Max(m => m.UpperPressure),
                AverageDiastolic = g.Average(m => m.LowerPressure),
                MinDiastolic = g.Min(m => m.LowerPressure),
                MaxDiastolic = g.Max(m => m.LowerPressure),
                Count = g.Count()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (stats == null || stats.Count == 0)
        {
            return new PressureStatisticsPeriodDto(0, 0, 0, 0, 0, 0, 0, null);
        }

        var (roundedAvgSys, _, _) = RoundStats(stats.AverageSystolic, stats.MinSystolic, stats.MaxSystolic);
        var (roundedAvgDia, _, _) = RoundStats(stats.AverageDiastolic, stats.MinDiastolic, stats.MaxDiastolic);

        DateRangeDto? period = null;
        if (startDate.HasValue || endDate.HasValue)
        {
            var actualStart = startDate ?? await query.MinAsync(m => m.DateTime, cancellationToken);
            var actualEnd = endDate ?? await query.MaxAsync(m => m.DateTime, cancellationToken);
            period = new DateRangeDto(actualStart, actualEnd);
        }

        return new PressureStatisticsPeriodDto(
            roundedAvgSys, stats.MinSystolic, stats.MaxSystolic,
            roundedAvgDia, stats.MinDiastolic, stats.MaxDiastolic,
            stats.Count,
            period
        );
    }
}
