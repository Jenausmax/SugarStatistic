using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace SugarStatistic.Data;

/// <summary>
/// Интерфейс для инициализации базы данных при старте приложения.
/// </summary>
public interface IDatabaseInitializer
{
    /// <summary>
    /// Инициализирует базу данных (создает и применяет миграции).
    /// </summary>
    Task InitializeDatabaseAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Сервис для инициализации базы данных при старте приложения.
/// </summary>
public class DatabaseInitializer : IDatabaseInitializer
{
    private readonly ISugarStatisticContext _context;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(
        ISugarStatisticContext context,
        ILogger<DatabaseInitializer> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task InitializeDatabaseAsync(CancellationToken cancellationToken = default)
    {
        var contextType = _context.GetType().Name;
        var databaseType = contextType switch
        {
            nameof(SugarStatisticContext) => "PostgreSQL",
            nameof(SugarStatisticSqliteContext) => "SQLite",
            _ => "Unknown"
        };

        try
        {
            _logger.LogInformation("Initializing {DatabaseType} database...", databaseType);

            // Получаем DbContext для выполнения миграций
            var dbContext = (DbContext)_context;
            await dbContext.Database.MigrateAsync(cancellationToken);

            _logger.LogInformation("{DatabaseType} database initialized successfully.", databaseType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize {DatabaseType} database.", databaseType);
            throw;
        }
    }
}
