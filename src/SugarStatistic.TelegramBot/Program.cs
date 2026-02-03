using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Polly;
using Polly.Extensions.Http;
using Refit;
using SugarStatistic.TelegramBot.Configuration;
using SugarStatistic.TelegramBot.Infrastructure;
using SugarStatistic.TelegramBot.Infrastructure.Api;
using SugarStatistic.TelegramBot.Services;
using SugarStatistic.TelegramBot.Services.Llm;

namespace SugarStatistic.TelegramBot;

/// <summary>
/// Точка входа в приложение Telegram бота.
/// </summary>
public class Program
{
    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var builder = Host.CreateApplicationBuilder(args);

        // Загрузка конфигурации
        builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        builder.Configuration.AddJsonFile(
            $"appsettings.{builder.Environment.EnvironmentName}.json",
            optional: true,
            reloadOnChange: true
        );
        builder.Configuration.AddEnvironmentVariables();

        // Регистрация настроек
        builder.Services.Configure<BotSettings>(
            builder.Configuration.GetSection(BotSettings.SectionName)
        );

        // Регистрация настроек API
        builder.Services.Configure<SugarStatisticApiOptions>(
            builder.Configuration.GetSection(SugarStatisticApiOptions.SectionName)
        );

        // Регистрация настроек LLM провайдера
        builder.Services.Configure<LlmProviderOptions>(
            builder.Configuration.GetSection("LlmProvider")
        );

        // Регистрация настроек LLM парсера
        builder.Services.Configure<LlmParserOptions>(
            builder.Configuration.GetSection("LlmParser")
        );

        var botSettings = builder.Configuration.GetSection(BotSettings.SectionName).Get<BotSettings>();
        if (botSettings == null)
        {
            throw new InvalidOperationException("Секция Bot не найдена в конфигурации");
        }

        var apiSettings = builder.Configuration.GetSection(SugarStatisticApiOptions.SectionName).Get<SugarStatisticApiOptions>();
        if (apiSettings == null)
        {
            throw new InvalidOperationException("Секция SugarStatisticApi не найдена в конфигурации");
        }

        // Регистрация Refit API клиента с Polly политикой retry
        builder.Services.AddRefitClient<ISugarStatisticApi>()
            .ConfigureHttpClient(client =>
            {
                client.BaseAddress = new Uri(apiSettings.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(apiSettings.TimeoutSeconds);
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiSettings.ApiToken}");
            })
            .AddPolicyHandler(GetRetryPolicy(apiSettings));

        // Регистрация Telegram Bot Client
        builder.Services.AddSingleton<ITelegramBotClient>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<BotSettings>>().Value;
            return new TelegramBotClient(settings.Token);
        });

        // Регистрация HttpClient для Ollama (используется через фабрику)
        builder.Services.AddHttpClient();

        // Регистрация fallback regex парсера
        builder.Services.AddSingleton<FallbackMeasurementParser>();

        // Регистрация ILlmClient через фабрику
        builder.Services.AddSingleton<ILlmClient>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<LlmProviderOptions>>().Value;
            return LlmClientFactory.CreateClient(sp, options);
        });

        // Регистрация сервисов LLM
        builder.Services.AddSingleton<ILlmParserService, LlmParserService>();

        // Регистрация DbContext
        var sqlitePath = builder.Configuration.GetValue<string>("Sqlite:DbPath") ?? "Data/sugarstatistic-telegrambot.db";
        var dbPath = Path.Combine(builder.Environment.ContentRootPath, sqlitePath);

        // Убедимся, что директория существует
        var dbDirectory = Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrEmpty(dbDirectory) && !Directory.Exists(dbDirectory))
        {
            Directory.CreateDirectory(dbDirectory);
        }

        builder.Services.AddDbContext<TelegramBotContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        // Регистрация сервисов
        builder.Services.AddSingleton<IBotService, BotService>();

        // Регистрация фонового сервиса для бота
        builder.Services.AddHostedService<BotBackgroundService>();

        // Логирование
        builder.Services.AddLogging();

        var host = builder.Build();

        // Инициализация базы данных
        using (var scope = host.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<TelegramBotContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            logger.LogInformation("Инициализация базы данных Telegram бота...");
            logger.LogInformation("Путь к БД: {DbPath}", dbPath);

            await context.Database.EnsureCreatedAsync();
            logger.LogInformation("База данных Telegram бота готова к работе");

            // Проверка настроек бота
            var settings = scope.ServiceProvider.GetRequiredService<IOptions<BotSettings>>().Value;
            if (string.IsNullOrEmpty(settings.Token) || settings.Token == "YOUR_BOT_TOKEN_HERE")
            {
                logger.LogWarning("⚠️  ВНИМАНИЕ: Токен бота не настроен в appsettings.json");
                logger.LogWarning("Получите токен у @BotFather и укажите его в секции Bot:Token");
            }

            logger.LogInformation("Режим работы бота: {Mode}", settings.Mode);
            if (settings.Mode == BotMode.Webhook)
            {
                logger.LogInformation("URL вебхука: {Url}", settings.WebhookUrl ?? "НЕ УКАЗАН");
            }
        }

        Console.WriteLine();
        Console.WriteLine("╔════════════════════════════════════════════╗");
        Console.WriteLine("║   SugarStatistic Telegram Bot Started      ║");
        Console.WriteLine("╚════════════════════════════════════════════╝");
        Console.WriteLine();

        await host.RunAsync();
    }

    /// <summary>
    /// Создаёт Polly политику для retry запросов к API.
    /// </summary>
    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(SugarStatisticApiOptions options)
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            .WaitAndRetryAsync(
                retryCount: options.RetryCount,
                sleepDurationProvider: retryAttempt =>
                    TimeSpan.FromSeconds(options.RetryDelaySeconds),
                onRetry: (outcome, timespan, retryAttempt, context) =>
                {
                    // Можно добавить логирование retry попыток здесь
                    Console.WriteLine($"Retry attempt {retryAttempt} after {timespan.TotalSeconds}s delay due to: {outcome.Exception?.Message}");
                });
    }
}
