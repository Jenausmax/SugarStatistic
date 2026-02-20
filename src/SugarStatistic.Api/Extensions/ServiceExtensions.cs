using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using SugarStatistic.Core.Profiles;
using SugarStatistic.Core.Services;
using SugarStatistic.Data;
using SugarStatistic.Models.Interfaces;

namespace SugarStatistic.Api.Extensions;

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
            // Регистрация PostgresSQL
            // Регистрируем базовый класс с PostgresSQL реализацией для использования в сервисах
            services.AddDbContext<SugarStatisticContextBase, SugarStatisticContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("Postgres"),
                    optionsBuilder => optionsBuilder.MigrationsAssembly("SugarStatistic.Migration")));
        }
    }

    public static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<IPressureMeasurementService, PressureMeasurementService>();
        services.AddScoped<IPressureStatisticsService, PressureStatisticsService>();
        services.AddScoped<ISugarMeasurementService, SugarMeasurementService>();
        services.AddScoped<ISugarStatisticsService, SugarStatisticsService>();
        services.AddScoped<ISugarAnomalyService, SugarAnomalyService>();
        services.AddScoped<IPressureAnomalyService, PressureAnomalyService>();
    }
    
    public static void AddOpenTelemetry(WebApplicationBuilder builder)
    {
        var telemetryConfig = builder.Configuration.GetSection("Telemetry");
        var enabled = telemetryConfig.GetValue<bool>("Enabled");

        if (!enabled)
            return;

        var serviceName = telemetryConfig.GetValue<string>("ServiceName") ?? "sugar-statistic-api";
        var serviceVersion = telemetryConfig.GetValue<string>("ServiceVersion") ?? "1.0.0";
        var otlpEndpoint = telemetryConfig.GetValue<string>("OtlpEndpoint");
        var consoleExporterEnabled = telemetryConfig.GetValue<bool>("ConsoleExporterEnabled");

        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resourceBuilder =>
            {
                resourceBuilder.AddService(serviceName, serviceVersion: serviceVersion);
            })
            .WithTracing(traceBuilder =>
            {
                traceBuilder
                    .AddAspNetCoreInstrumentation(options =>
                    {
                        options.RecordException = true;
                        options.EnrichWithHttpRequest = (activity, request) =>
                        {
                            activity.SetTag("user.agent", request.Headers.UserAgent.ToString());
                        };
                        options.EnrichWithHttpResponse = (activity, response) =>
                        {
                            activity.SetTag("response.status_code", response.StatusCode);
                        };
                    })
                    .AddHttpClientInstrumentation(options =>
                    {
                        options.RecordException = true;
                        options.EnrichWithHttpWebRequest = (activity, request) =>
                        {
                            activity.SetTag("http.request.method", request.Method);
                        };
                    })
                    .AddSource("Microsoft.EntityFrameworkCore")
                    .AddSource("SugarStatistic");

                if (!string.IsNullOrEmpty(otlpEndpoint))
                {
                    traceBuilder.AddOtlpExporter(otlpOptions =>
                    {
                        otlpOptions.Endpoint = new Uri(otlpEndpoint);
                    });
                }

                if (consoleExporterEnabled)
                {
                    traceBuilder.AddConsoleExporter();
                }
            });
    }
    
    private static void AddProfile(this IMapperConfigurationExpression config)
    {
        config.AddProfile<SugarMeasurementProfile>();
        config.AddProfile<PressureMeasurementProfile>();
    }
}
