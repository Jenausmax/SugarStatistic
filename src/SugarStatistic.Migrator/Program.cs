using Microsoft.EntityFrameworkCore;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using SugarStatistic.Data;

namespace SugarStatistic.Migrator;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Starting SugarStatistic Migrator...");

        var builder = WebApplication.CreateBuilder(args);

        // Настройка OpenTelemetry
        AddOpenTelemetry(builder);

        // Получаем строку подключения из конфигурации
        var connectionString = builder.Configuration.GetConnectionString("Postgres");
        if (string.IsNullOrEmpty(connectionString))
        {
            Console.Error.WriteLine("ERROR: Connection string 'Postgres' not found in configuration.");
            Environment.Exit(1);
            return;
        }

        Console.WriteLine($"Connecting to PostgresSQL: {MaskPassword(connectionString)}");

        try
        {
            // Создаем options для контекста
            var optionsBuilder = new DbContextOptionsBuilder<SugarStatisticContext>();
            optionsBuilder.UseNpgsql(connectionString,
                options => options.MigrationsAssembly("SugarStatistic.Migration"));

            // Создаем контекст и применяем миграции
            await using var context = new SugarStatisticContext(optionsBuilder.Options);

            Console.WriteLine("Applying migrations...");
            await context.Database.MigrateAsync();

            Console.WriteLine("Migrations applied successfully!");
            Environment.Exit(0);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"ERROR: Failed to apply migrations.");
            Console.Error.WriteLine($"{ex.GetType().Name}: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }

    private static void AddOpenTelemetry(WebApplicationBuilder builder)
    {
        var telemetryConfig = builder.Configuration.GetSection("Telemetry");
        var enabled = telemetryConfig.GetValue<bool>("Enabled");

        if (!enabled)
            return;

        var serviceName = telemetryConfig.GetValue<string>("ServiceName") ?? "sugar-statistic-migrator";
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
                traceBuilder.AddSource("Microsoft.EntityFrameworkCore");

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

    /// <summary>
    /// Маскирует пароль в строке подключения для логирования.
    /// </summary>
    private static string MaskPassword(string connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
            return string.Empty;

        // Маскируем пароль в строке подключения
        var masked = connectionString;
        var passwordIndex = connectionString.IndexOf("Password=", StringComparison.OrdinalIgnoreCase);

        if (passwordIndex >= 0)
        {
            var passwordStart = passwordIndex + "Password=".Length;
            var passwordEnd = connectionString.IndexOf(';', passwordStart);

            if (passwordEnd < 0)
                passwordEnd = connectionString.Length;

            var passwordLength = passwordEnd - passwordStart;
            masked = connectionString.Substring(0, passwordStart) +
                     new string('*', passwordLength) +
                     connectionString.Substring(passwordEnd);
        }

        return masked;
    }
}
