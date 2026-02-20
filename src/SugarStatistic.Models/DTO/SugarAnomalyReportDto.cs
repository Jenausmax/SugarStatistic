namespace SugarStatistic.Models.DTO;

/// <summary>
/// Отчёт об аномалиях измерений сахара.
/// </summary>
public record SugarAnomalyReportDto(
    int TotalMeasurements,
    int TotalAnomalies,
    int WarningCount,
    int CriticalCount,
    IqrBoundsDto? PersonalBounds,
    DateRangeDto? Period,
    List<SugarAnomalyDto> Anomalies);
