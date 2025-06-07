namespace SugarStatistic.Models.Interfaces;

/// <summary>
/// Интерфейс софт-удаления.
/// </summary>
public interface IDeleted
{
    /// <summary>
    /// Удалена ли сущность?
    /// </summary>
    /// <returns>True - deleted, False - not deleted.</returns>
    bool IsDeleted { get; set; }
}