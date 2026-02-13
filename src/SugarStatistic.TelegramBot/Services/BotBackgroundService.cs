using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SugarStatistic.TelegramBot.Services;

/// <summary>
/// Фоновый сервис для управления жизненным циклом Telegram бота.
/// </summary>
public class BotBackgroundService : BackgroundService
{
    private readonly IBotService _botService;
    private readonly ILogger<BotBackgroundService> _logger;

    public BotBackgroundService(
        IBotService botService,
        ILogger<BotBackgroundService> logger)
    {
        _botService = botService;
        _logger = logger;
    }

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Telegram Bot Background Service запускается");

        try
        {
            await _botService.StartAsync(stoppingToken);

            // Ожидаем токен отмены
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Получен сигнал остановки");
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Критическая ошибка в Telegram Bot Background Service");
            throw;
        }
        finally
        {
            await _botService.StopAsync(stoppingToken);
            _logger.LogInformation("Telegram Bot Background Service остановлен");
        }
    }
}
