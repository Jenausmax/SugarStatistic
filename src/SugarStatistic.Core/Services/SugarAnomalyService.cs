using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SugarStatistic.Data;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Interfaces;
using SugarStatistic.Models.Models.Enums;
using SugarStatistic.Models.Options;

namespace SugarStatistic.Core.Services;

/// <summary>
/// Сервис для обнаружения аномалий в измерениях сахара.
/// </summary>
public class SugarAnomalyService(
    SugarStatisticContextBase dbContext,
    IOptions<AnomalyThresholdsOptions> thresholdsOptions)
    : AnomalyDetectionBase, ISugarAnomalyService
{
    private readonly AnomalyThresholdsOptions _thresholds = thresholdsOptions.Value;

    /// <inheritdoc />
    public async Task<SugarAnomalyReportDto> GetAnomaliesAsync(
        string userEmail,
        DateTime? startDate,
        DateTime? endDate,
        int? timesAfterEating,
        CancellationToken cancellationToken)
    {
        var query = dbContext.SugarMeasurements
            .Where(m => !m.IsDeleted && m.UserEmail == userEmail);

        query = ApplyDateFilter(query, startDate, endDate);

        if (timesAfterEating.HasValue &&
            Enum.IsDefined(typeof(SugarTimesMeasurementAfterEating), timesAfterEating.Value))
        {
            var timeFilter = (SugarTimesMeasurementAfterEating)timesAfterEating.Value;
            query = query.Where(m => m.TimesAfterEating == timeFilter);
        }

        var measurements = await query
            .OrderBy(m => m.DateTime)
            .ToListAsync(cancellationToken);

        if (measurements.Count == 0)
            return new SugarAnomalyReportDto(0, 0, 0, 0, null, null, []);

        // Расчёт IQR-границ
        var sortedValues = measurements
            .Select(m => m.Value)
            .Order()
            .ToList();

        var iqrBounds = BuildIqrBounds(
            sortedValues,
            _thresholds.Iqr.WarningMultiplier,
            _thresholds.Iqr.CriticalMultiplier,
            _thresholds.Iqr.MinDataPoints);

        // Детекция аномалий
        var anomalies = new List<SugarAnomalyDto>();
        var sugar = _thresholds.Sugar;

        foreach (var m in measurements)
        {
            // Медицинские пороги
            if (m.Value < sugar.CriticalLow)
            {
                anomalies.Add(new SugarAnomalyDto(
                    m.Id, m.DateTime, m.Value, m.TimesAfterEating,
                    AnomalySeverity.Critical, AnomalyDetectionMethod.Medical,
                    AnomalyDirection.Low,
                    $"Критически низкий сахар: {m.Value} ммоль/л (порог < {sugar.CriticalLow})"));
            }
            else if (m.Value < sugar.WarningLow)
            {
                anomalies.Add(new SugarAnomalyDto(
                    m.Id, m.DateTime, m.Value, m.TimesAfterEating,
                    AnomalySeverity.Warning, AnomalyDetectionMethod.Medical,
                    AnomalyDirection.Low,
                    $"Пониженный сахар: {m.Value} ммоль/л (порог < {sugar.WarningLow})"));
            }
            else if (m.Value >= sugar.CriticalHigh)
            {
                anomalies.Add(new SugarAnomalyDto(
                    m.Id, m.DateTime, m.Value, m.TimesAfterEating,
                    AnomalySeverity.Critical, AnomalyDetectionMethod.Medical,
                    AnomalyDirection.High,
                    $"Критически высокий сахар: {m.Value} ммоль/л (порог >= {sugar.CriticalHigh})"));
            }
            else if (m.Value >= sugar.WarningHigh)
            {
                anomalies.Add(new SugarAnomalyDto(
                    m.Id, m.DateTime, m.Value, m.TimesAfterEating,
                    AnomalySeverity.Warning, AnomalyDetectionMethod.Medical,
                    AnomalyDirection.High,
                    $"Повышенный сахар: {m.Value} ммоль/л (порог >= {sugar.WarningHigh})"));
            }

            // Статистические пороги (IQR)
            if (iqrBounds != null)
            {
                if (m.Value < iqrBounds.CriticalLow)
                {
                    anomalies.Add(new SugarAnomalyDto(
                        m.Id, m.DateTime, m.Value, m.TimesAfterEating,
                        AnomalySeverity.Critical, AnomalyDetectionMethod.Statistical,
                        AnomalyDirection.Low,
                        $"Критическое отклонение от личной нормы: {m.Value} ммоль/л (граница IQR: {iqrBounds.CriticalLow})"));
                }
                else if (m.Value < iqrBounds.WarningLow)
                {
                    anomalies.Add(new SugarAnomalyDto(
                        m.Id, m.DateTime, m.Value, m.TimesAfterEating,
                        AnomalySeverity.Warning, AnomalyDetectionMethod.Statistical,
                        AnomalyDirection.Low,
                        $"Отклонение от личной нормы вниз: {m.Value} ммоль/л (граница IQR: {iqrBounds.WarningLow})"));
                }
                else if (m.Value > iqrBounds.CriticalHigh)
                {
                    anomalies.Add(new SugarAnomalyDto(
                        m.Id, m.DateTime, m.Value, m.TimesAfterEating,
                        AnomalySeverity.Critical, AnomalyDetectionMethod.Statistical,
                        AnomalyDirection.High,
                        $"Критическое отклонение от личной нормы: {m.Value} ммоль/л (граница IQR: {iqrBounds.CriticalHigh})"));
                }
                else if (m.Value > iqrBounds.WarningHigh)
                {
                    anomalies.Add(new SugarAnomalyDto(
                        m.Id, m.DateTime, m.Value, m.TimesAfterEating,
                        AnomalySeverity.Warning, AnomalyDetectionMethod.Statistical,
                        AnomalyDirection.High,
                        $"Отклонение от личной нормы вверх: {m.Value} ммоль/л (граница IQR: {iqrBounds.WarningHigh})"));
                }
            }
        }

        var period = BuildDateRange(startDate, endDate,
            measurements[0].DateTime, measurements[^1].DateTime);

        return new SugarAnomalyReportDto(
            TotalMeasurements: measurements.Count,
            TotalAnomalies: anomalies.Count,
            WarningCount: anomalies.Count(a => a.Severity == AnomalySeverity.Warning),
            CriticalCount: anomalies.Count(a => a.Severity == AnomalySeverity.Critical),
            PersonalBounds: iqrBounds,
            Period: period,
            Anomalies: anomalies);
    }
}
