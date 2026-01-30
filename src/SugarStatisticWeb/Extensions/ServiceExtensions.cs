using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SugarStatistic.Core.Profiles;
using SugarStatistic.Core.Services;
using SugarStatistic.Data;
using SugarStatistic.Models.Interfaces;

namespace SugarStatisticWeb.Extensions;

/// <summary>
/// Расширения для подключения и настройки сервисов.
/// </summary>
public static class ServiceExtensions
{
    /// <summary>
    /// Подключение и настройка AutoMapper.
    /// </summary>
    public static void AddMapper(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile();
        });
    }

    /// <summary>
    /// Настройка контекста базы данных с выбором провайдера (PostgreSQL или SQLite).
    /// </summary>
    public static void AddDb(this IServiceCollection services, IConfiguration configuration)
    {
        var useSqlite = configuration.GetValue<bool>("UseSqlite");

        if (useSqlite)
        {
            // Регистрация SQLite
            var sqlitePath = configuration.GetValue<string>("Sqlite:DbPath") ?? "db/app.db";

            // Создаем директорию для базы данных, если она не существует
            var directory = Path.GetDirectoryName(sqlitePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Регистрируем базовый класс с SQLite реализацией для использования в сервисах
            services.AddDbContext<SugarStatisticContextBase, SugarStatisticSqliteContext>(options =>
                options.UseSqlite(
                    $"Data Source={sqlitePath}",
                    optionsBuilder => optionsBuilder.MigrationsAssembly("SugarStatistic.Migration.Sqlite")));
        }
        else
        {
            // Регистрация PostgreSQL
            // Регистрируем базовый класс с PostgreSQL реализацией для использования в сервисах
            services.AddDbContext<SugarStatisticContextBase, SugarStatisticContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("Postgres"),
                    optionsBuilder => optionsBuilder.MigrationsAssembly("SugarStatistic.Migration")));
        }
    }

    public static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<IPressureMeasurementService, PressureMeasurementService>();
        services.AddScoped<ISugarMeasurementService, SugarMeasurementService>();
        services.AddScoped<IUserService, UserService>();
    }

    private static void AddProfile(this IMapperConfigurationExpression config)
    {
        config.AddProfile<SugarMeasurementProfile>();
        config.AddProfile<PressureMeasurementProfile>();
    }
}
