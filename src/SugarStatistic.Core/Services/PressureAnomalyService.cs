using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SugarStatistic.Data;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Interfaces;
using SugarStatistic.Models.Models.Enums;
using SugarStatistic.Models.Models;
using SugarStatistic.Models.Options;

namespace SugarStatistic.Core.Services;

/// <summary>
/// Сервис для обнаружения аномалий в измерениях давления.
/// </summary>
public class PressureAnomalyService(
    SugarStatisticContextBase dbContext,
    IOptions<AnomalyThresholdsOptions> thresholdsOptions)
    : AnomalyDetectionBase, IPressureAnomalyService
{
    private readonly AnomalyThresholdsOptions _thresholds = thresholdsOptions.Value;

    /// <inheritdoc />
    public async Task<PressureAnomalyReportDto> GetAnomaliesAsync(
        string userEmail,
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
            return new PressureAnomalyReportDto(0, 0, 0, 0, null, null, []);

        // Расчёт IQR-границ для обоих показателей
        var sortedSystolic = measurements
            .Select(m => (double)m.UpperPressure)
            .Order()
            .ToList();

        var sortedDiastolic = measurements
            .Select(m => (double)m.LowerPressure)
            .Order()
            .ToList();

        var systolicBounds = BuildIqrBounds(
            sortedSystolic,
            _thresholds.Iqr.WarningMultiplier,
            _thresholds.Iqr.CriticalMultiplier,
            _thresholds.Iqr.MinDataPoints);

        var diastolicBounds = BuildIqrBounds(
            sortedDiastolic,
            _thresholds.Iqr.WarningMultiplier,
            _thresholds.Iqr.CriticalMultiplier,
            _thresholds.Iqr.MinDataPoints);

        DualIqrBoundsDto? personalBounds = systolicBounds != null && diastolicBounds != null
            ? new DualIqrBoundsDto(systolicBounds, diastolicBounds)
            : null;

        // Детекция аномалий
        var anomalies = new List<PressureAnomalyDto>();
        var sys = _thresholds.Pressure.Systolic;
        var dia = _thresholds.Pressure.Diastolic;

        foreach (var m in measurements)
        {
            // Систолическое давление — медицинские пороги
            CheckPressureComponent(anomalies, m, m.UpperPressure, sys, systolicBounds, "Systolic",
                "систолическое давление");

            // Диастолическое давление — медицинские пороги
            CheckPressureComponent(anomalies, m, m.LowerPressure, dia, diastolicBounds, "Diastolic",
                "диастолическое давление");
        }

        var period = BuildDateRange(startDate, endDate,
            measurements[0].DateTime, measurements[^1].DateTime);

        return new PressureAnomalyReportDto(
            TotalMeasurements: measurements.Count,
            TotalAnomalies: anomalies.Count,
            WarningCount: anomalies.Count(a => a.Severity == AnomalySeverity.Warning),
            CriticalCount: anomalies.Count(a => a.Severity == AnomalySeverity.Critical),
            PersonalBounds: personalBounds,
            Period: period,
            Anomalies: anomalies);
    }

    private static void CheckPressureComponent(
        List<PressureAnomalyDto> anomalies,
        PressureMeasurement m,
        int value,
        PressureComponentThresholds thresholds,
        IqrBoundsDto? iqrBounds,
        string parameterName,
        string parameterDisplayName)
    {
        // Медицинские пороги
        if (value < thresholds.CriticalLow)
        {
            anomalies.Add(new PressureAnomalyDto(
                m.Id, m.DateTime, m.UpperPressure, m.LowerPressure,
                AnomalySeverity.Critical, AnomalyDetectionMethod.Medical,
                AnomalyDirection.Low, parameterName,
                $"Критически низкое {parameterDisplayName}: {value} мм рт.ст. (порог < {thresholds.CriticalLow})"));
        }
        else if (value < thresholds.WarningLow)
        {
            anomalies.Add(new PressureAnomalyDto(
                m.Id, m.DateTime, m.UpperPressure, m.LowerPressure,
                AnomalySeverity.Warning, AnomalyDetectionMethod.Medical,
                AnomalyDirection.Low, parameterName,
                $"Пониженное {parameterDisplayName}: {value} мм рт.ст. (порог < {thresholds.WarningLow})"));
        }
        else if (value >= thresholds.CriticalHigh)
        {
            anomalies.Add(new PressureAnomalyDto(
                m.Id, m.DateTime, m.UpperPressure, m.LowerPressure,
                AnomalySeverity.Critical, AnomalyDetectionMethod.Medical,
                AnomalyDirection.High, parameterName,
                $"Критически высокое {parameterDisplayName}: {value} мм рт.ст. (порог >= {thresholds.CriticalHigh})"));
        }
        else if (value >= thresholds.WarningHigh)
        {
            anomalies.Add(new PressureAnomalyDto(
                m.Id, m.DateTime, m.UpperPressure, m.LowerPressure,
                AnomalySeverity.Warning, AnomalyDetectionMethod.Medical,
                AnomalyDirection.High, parameterName,
                $"Повышенное {parameterDisplayName}: {value} мм рт.ст. (порог >= {thresholds.WarningHigh})"));
        }

        // Статистические пороги (IQR)
        if (iqrBounds == null)
            return;

        double doubleValue = value;

        if (doubleValue < iqrBounds.CriticalLow)
        {
            anomalies.Add(new PressureAnomalyDto(
                m.Id, m.DateTime, m.UpperPressure, m.LowerPressure,
                AnomalySeverity.Critical, AnomalyDetectionMethod.Statistical,
                AnomalyDirection.Low, parameterName,
                $"Критическое отклонение {parameterDisplayName} от личной нормы: {value} мм рт.ст. (граница IQR: {iqrBounds.CriticalLow})"));
        }
        else if (doubleValue < iqrBounds.WarningLow)
        {
            anomalies.Add(new PressureAnomalyDto(
                m.Id, m.DateTime, m.UpperPressure, m.LowerPressure,
                AnomalySeverity.Warning, AnomalyDetectionMethod.Statistical,
                AnomalyDirection.Low, parameterName,
                $"Отклонение {parameterDisplayName} от личной нормы вниз: {value} мм рт.ст. (граница IQR: {iqrBounds.WarningLow})"));
        }
        else if (doubleValue > iqrBounds.CriticalHigh)
        {
            anomalies.Add(new PressureAnomalyDto(
                m.Id, m.DateTime, m.UpperPressure, m.LowerPressure,
                AnomalySeverity.Critical, AnomalyDetectionMethod.Statistical,
                AnomalyDirection.High, parameterName,
                $"Критическое отклонение {parameterDisplayName} от личной нормы: {value} мм рт.ст. (граница IQR: {iqrBounds.CriticalHigh})"));
        }
        else if (doubleValue > iqrBounds.WarningHigh)
        {
            anomalies.Add(new PressureAnomalyDto(
                m.Id, m.DateTime, m.UpperPressure, m.LowerPressure,
                AnomalySeverity.Warning, AnomalyDetectionMethod.Statistical,
                AnomalyDirection.High, parameterName,
                $"Отклонение {parameterDisplayName} от личной нормы вверх: {value} мм рт.ст. (граница IQR: {iqrBounds.WarningHigh})"));
        }
    }
}
