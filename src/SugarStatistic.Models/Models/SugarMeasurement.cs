using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Models.Models;

/// <summary>
/// Измерение сахара.
/// </summary>
public class SugarMeasurement : Measurement
{
    /// <summary>
    /// Значение измерения сахара.
    /// </summary>
    public double Value { get; set; }
    
    /// <summary>
    /// Когда было измерение сахара после еды.
    /// </summary>
    public SugarTimesMeasurementAfterEating? TimesAfterEating { get; set; }
}