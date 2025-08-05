namespace SugarStatistic.Models.Models;

/// <summary>
/// Пользователь.
/// </summary>
public class User : Entity
{
    public string? Email { get; set; } = string.Empty;
    
    public string? Password { get; set; } = string.Empty;
    
    public string? Salt { get; set; } = string.Empty;
    
    /// <summary>
    /// Идентификатор телеграмма.
    /// </summary>
    public long? TelegramId { get; set; }
    
    public IEnumerable<SugarMeasurement>? SugarMeasurements { get; set; }
    public IEnumerable<PressureMeasurement>? PressureMeasurements { get; set; }
}