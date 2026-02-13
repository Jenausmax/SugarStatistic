namespace SugarStatistic.Models.Models;

/// <summary>
/// Измерение.
/// </summary>
public class Measurement : Entity
{
    /// <summary>
    /// Дата и время измерения.
    /// </summary>
    public DateTime DateTime { get; set; }
    
    /// <summary>
    /// Описание.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Email пользователя, создавшего измерение.
    /// </summary>
    public string UserEmail { get; set; } = null!;
}