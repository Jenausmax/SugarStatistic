using Microsoft.EntityFrameworkCore;

namespace SugarStatistic.Data;

/// <summary>
/// Контекст базы данных SQLite для SugarStatistic.
/// </summary>
public class SugarStatisticSqliteContext : SugarStatisticContextBase, ISugarStatisticContext
{
    public SugarStatisticSqliteContext(DbContextOptions<SugarStatisticSqliteContext> options)
        : base(options)
    {
        // Инициализация базы данных вынесена в DatabaseInitializer
    }
}
