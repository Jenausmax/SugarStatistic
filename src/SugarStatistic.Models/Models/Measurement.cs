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
    
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}