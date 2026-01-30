using Microsoft.EntityFrameworkCore;

namespace SugarStatistic.Data;

/// <summary>
/// Контекст базы данных PostgreSQL для SugarStatistic.
/// </summary>
public class SugarStatisticContext : SugarStatisticContextBase, ISugarStatisticContext
{
    public SugarStatisticContext(DbContextOptions<SugarStatisticContext> options)
        : base(options)
    {
        // Инициализация базы данных вынесена в DatabaseInitializer
    }
}
