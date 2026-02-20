using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// Аномалия измерения давления.
/// </summary>
public record PressureAnomalyDto(
    int MeasurementId,
    DateTime DateTime,
    int UpperPressure,
    int LowerPressure,
    AnomalySeverity Severity,
    AnomalyDetectionMethod DetectionMethod,
    AnomalyDirection Direction,
    string AffectedParameter,
    string Message);
