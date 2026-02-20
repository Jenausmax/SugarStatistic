namespace SugarStatistic.Models.Options;

/// <summary>
/// Настройки порогов для детекции аномалий.
/// </summary>
public class AnomalyThresholdsOptions
{
    /// <summary>
    /// Имя секции в конфигурации.
    /// </summary>
    public const string SectionName = "AnomalyThresholds";

    /// <summary>
    /// Пороги для сахара.
    /// </summary>
    public SugarThresholds Sugar { get; set; } = new();

    /// <summary>
    /// Пороги для давления.
    /// </summary>
    public PressureThresholds Pressure { get; set; } = new();

    /// <summary>
    /// Настройки IQR-метода.
    /// </summary>
    public IqrSettings Iqr { get; set; } = new();
}
