namespace SugarStatistic.Models.Options;

/// <summary>
/// Пороги для сахара (ммоль/л).
/// </summary>
public class SugarThresholds
{
    public double CriticalLow { get; set; } = 3.0;
    public double WarningLow { get; set; } = 3.8;
    public double WarningHigh { get; set; } = 7.9;
    public double CriticalHigh { get; set; } = 11.0;
}
