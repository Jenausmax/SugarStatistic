namespace SugarStatistic.Models.DTO;

/// <summary>
/// Рассчитанные границы IQR для одного показателя.
/// </summary>
public record IqrBoundsDto(
    double Q1,
    double Q3,
    double Iqr,
    double WarningLow,
    double WarningHigh,
    double CriticalLow,
    double CriticalHigh);
