using SugarStatistic.Models.Interfaces;

namespace SugarStatistic.Models.Models;

/// <summary>
/// Сущность.
/// </summary>
public class Entity : IEntity<Entity>, IDeleted, ILastUpdate
{
    /// <inheritdoc/>
    public int Id { get; set; }
    
    /// <inheritdoc/>   
    public bool IsDeleted { get; set; }
    
    /// <inheritdoc/>   
    public DateTime LastUpdate { get; set; }
}