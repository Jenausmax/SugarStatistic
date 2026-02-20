namespace SugarStatistic.Models.Options;

/// <summary>
/// Настройки IQR-метода детекции аномалий.
/// </summary>
public class IqrSettings
{
    public double WarningMultiplier { get; set; } = 1.5;
    public double CriticalMultiplier { get; set; } = 3.0;
    public int MinDataPoints { get; set; } = 10;
}
