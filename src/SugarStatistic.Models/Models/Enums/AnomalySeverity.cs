namespace SugarStatistic.Models.Models.Enums;

/// <summary>
/// Степень серьёзности аномалии.
/// </summary>
public enum AnomalySeverity
{
    /// <summary>
    /// Пограничное значение, требует внимания.
    /// </summary>
    Warning = 0,

    /// <summary>
    /// Критическое значение, требует немедленного внимания.
    /// </summary>
    Critical = 1
}
