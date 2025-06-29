using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SugarStatistic.Core.Profiles;
using SugarStatistic.Data;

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
    /// Настройка контекста базы данных.
    /// </summary>
    public static void AddDb(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SugarStatisticContext>(
            options => options.UseNpgsql(configuration.GetConnectionString("Postgres"),
                optionsBuilder => optionsBuilder.MigrationsAssembly("SugarStatistic.Migration")));
    }

    private static void AddProfile(this IMapperConfigurationExpression config)
    {
        config.AddProfile<SugarMeasurementProfile>();
        config.AddProfile<PressureMeasurementProfile>();
    }
}