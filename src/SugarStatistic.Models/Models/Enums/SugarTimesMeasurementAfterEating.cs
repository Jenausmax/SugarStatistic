namespace SugarStatistic.Models.Models.Enums;

/// <summary>
/// Когда было измерение сахара после еды.
/// </summary>
public enum SugarTimesMeasurementAfterEating
{
    /// <summary>
    /// Дефолтное значение.
    /// </summary>
    None = 0,
    
    /// <summary>
    /// Один час после еды.
    /// </summary>
    OneHour = 1,
    
    /// <summary>
    /// Два часа после еды.
    /// </summary>
    TwoHour = 2,
    
    /// <summary>
    /// Три часа после еды.
    /// </summary>
    ThreeHour = 3,
    
    /// <summary>
    /// В рандомное время.
    /// </summary>
    RandomTimes = 4,
    
    /// <summary>
    /// Пятнадцать минут после еды.
    /// </summary>
    FifteenMinutes = 5
}