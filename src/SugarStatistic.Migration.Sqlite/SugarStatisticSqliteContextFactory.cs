using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SugarStatistic.Data;

namespace SugarStatistic.Migration.Sqlite;

/// <summary>
/// Фабрика для создания SugarStatisticSqliteContext во время проектирования (для миграций).
/// </summary>
public class SugarStatisticSqliteContextFactory : IDesignTimeDbContextFactory<SugarStatisticSqliteContext>
{
    public SugarStatisticSqliteContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SugarStatisticSqliteContext>();
        optionsBuilder.UseSqlite("Data Source=db/app.db",
            sqliteDbContextOptionsBuilder => 
                sqliteDbContextOptionsBuilder.MigrationsAssembly("SugarStatistic.Migration.Sqlite"));

        return new SugarStatisticSqliteContext(optionsBuilder.Options);
    }
}
