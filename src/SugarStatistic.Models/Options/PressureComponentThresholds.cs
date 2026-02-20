namespace SugarStatistic.Models.Options;

/// <summary>
/// Пороги для одного компонента давления.
/// </summary>
public class PressureComponentThresholds
{
    public int CriticalLow { get; set; }
    public int WarningLow { get; set; }
    public int WarningHigh { get; set; }
    public int CriticalHigh { get; set; }
}
