namespace SugarStatistic.Models.Interfaces;

/// <summary>
/// Когда изменена сущность.
/// </summary>
public interface ILastUpdate
{
    /// <summary>
    /// Дата изменения сущности.
    /// </summary>
    DateTime LastUpdate { get; set; }
}