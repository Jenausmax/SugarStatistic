namespace SugarStatistic.Models.Models;

/// <summary>
/// Измерение давления.
/// </summary>
public class PressureMeasurement : Measurement
{
    /// <summary>
    /// Верхнее давление (Систолическое).
    /// </summary>
    public int UpperPressure { get; set; }
    
    /// <summary>
    /// Нижнее давление (Диастолическое).
    /// </summary>
    public int LowerPressure { get; set; }
}