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
    /// Настройка контекста базы данных.
    /// </summary>
    public static void AddDb(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SugarStatisticContext>(
            options => options.UseNpgsql(configuration.GetConnectionString("Postgres"),
                optionsBuilder => optionsBuilder.MigrationsAssembly("SugarStatistic.Migration")));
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