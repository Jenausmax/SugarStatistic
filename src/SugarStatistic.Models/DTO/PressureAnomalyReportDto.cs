namespace SugarStatistic.Models.DTO;

/// <summary>
/// Отчёт об аномалиях измерений давления.
/// </summary>
public record PressureAnomalyReportDto(
    int TotalMeasurements,
    int TotalAnomalies,
    int WarningCount,
    int CriticalCount,
    DualIqrBoundsDto? PersonalBounds,
    DateRangeDto? Period,
    List<PressureAnomalyDto> Anomalies);
