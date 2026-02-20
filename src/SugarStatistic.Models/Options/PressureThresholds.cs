namespace SugarStatistic.Models.Options;

/// <summary>
/// Пороги для давления (мм рт. ст.).
/// </summary>
public class PressureThresholds
{
    public PressureComponentThresholds Systolic { get; set; } = new()
    {
        CriticalLow = 80,
        WarningLow = 90,
        WarningHigh = 140,
        CriticalHigh = 180
    };

    public PressureComponentThresholds Diastolic { get; set; } = new()
    {
        CriticalLow = 50,
        WarningLow = 60,
        WarningHigh = 90,
        CriticalHigh = 120
    };
}
