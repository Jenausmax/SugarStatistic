using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// Аномалия измерения сахара.
/// </summary>
public record SugarAnomalyDto(
    int MeasurementId,
    DateTime DateTime,
    double Value,
    SugarTimesMeasurementAfterEating? TimesAfterEating,
    AnomalySeverity Severity,
    AnomalyDetectionMethod DetectionMethod,
    AnomalyDirection Direction,
    string Message);
