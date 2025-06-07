namespace SugarStatistic.Models.Interfaces;

public interface IEntity<TEntity> where TEntity : class
{
    int Id { get; set; }
}