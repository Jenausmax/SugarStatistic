using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using SugarStatistic.TelegramBot.Configuration;
using SugarStatistic.TelegramBot.Infrastructure;
using Telegram.Bot.Polling;

namespace SugarStatistic.TelegramBot.Services;

/// <summary>
/// Реализация сервиса Telegram бота.
/// </summary>
public class BotService : IBotService
{
    private readonly ITelegramBotClient _botClient;
    private readonly ILogger<BotService> _logger;
    private readonly BotSettings _settings;
    private readonly IServiceProvider _serviceProvider;
    private readonly TelegramBotContext _context;

    public BotService(
        ITelegramBotClient botClient,
        ILogger<BotService> logger,
        IOptions<BotSettings> settings,
        IServiceProvider serviceProvider,
        TelegramBotContext context)
    {
        _botClient = botClient;
        _logger = logger;
        _settings = settings.Value;
        _serviceProvider = serviceProvider;
        _context = context;
    }

    /// <inheritdoc/>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Запуск Telegram бота в режиме: {Mode}", _settings.Mode);

        // Получаем информацию о боте
        var me = await _botClient.GetMe();
        _logger.LogInformation("Бот запущен: @{Username} ({Id})", me.Username, me.Id);

        if (_settings.Mode == Configuration.BotMode.Polling)
        {
            // В режиме polling запускаем ReceiveAsync
            _ = StartPollingAsync(cancellationToken);
        }
        else
        {
            await StartWebhookAsync(cancellationToken);
        }
    }

    /// <inheritdoc/>
    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Остановка Telegram бота...");

        if (_settings.Mode == Configuration.BotMode.Webhook)
        {
            await _botClient.DeleteWebhook();
            _logger.LogInformation("Вебхук удалён");
        }
    }

    private async Task StartPollingAsync(CancellationToken cancellationToken)
    {
        var receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = Array.Empty<UpdateType>(),
            Limit = 100,
        };

        _logger.LogInformation("Запущен режим Polling");

        await _botClient.ReceiveAsync(
            updateHandler: async (botClient, update, token) => await HandleUpdateAsync(update, token),
            errorHandler: async (botClient, exception, token) => await HandleErrorAsync(exception, token),
            receiverOptions: receiverOptions,
            cancellationToken: cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task HandleUpdateAsync(Update update, CancellationToken cancellationToken)
    {
        try
        {
            switch (update.Type)
            {
                case UpdateType.Message:
                    await HandleMessageAsync(update.Message!, cancellationToken);
                    break;

                case UpdateType.CallbackQuery:
                    await HandleCallbackQueryAsync(update.CallbackQuery!, cancellationToken);
                    break;

                default:
                    _logger.LogDebug("Получено обновление типа: {Type}", update.Type);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обработке обновления: {UpdateId}", update.Id);
        }
    }

    /// <inheritdoc/>
    public Task HandleErrorAsync(Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Ошибка в Telegram боте");
        return Task.CompletedTask;
    }

    private async Task StartWebhookAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(_settings.WebhookUrl))
        {
            throw new InvalidOperationException("URL вебхука не указан в настройках");
        }

        await _botClient.SetWebhook(
            url: _settings.WebhookUrl
        );

        _logger.LogInformation("Вебхук установлен: {Url}", _settings.WebhookUrl);
    }

    private async Task HandleMessageAsync(Message message, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Получено сообщение от {UserId}: {Text}",
            message.From!.Id,
            message.Text ?? "[без текста]"
        );

        // Проверяем/создаём пользователя в БД
        await EnsureUserExistsAsync(message.From, message.Chat, cancellationToken);

        // Обрабатываем команды
        if (message.Type == MessageType.Text)
        {
            await HandleTextMessageAsync(message, cancellationToken);
        }
        else
        {
            _logger.LogDebug("Получено сообщение типа: {Type}", message.Type);
        }
    }

    private async Task HandleCallbackQueryAsync(CallbackQuery callbackQuery, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Получен callback от {UserId}: {Data}",
            callbackQuery.From.Id,
            callbackQuery.Data
        );

        // TODO: Обработка callback кнопок

        // Отправляем уведомление об обработке
        await _botClient.AnswerCallbackQuery(
            callbackQueryId: callbackQuery.Id
        );
    }

    private async Task HandleTextMessageAsync(Message message, CancellationToken cancellationToken)
    {
        var text = message.Text!.Trim();

        if (text.StartsWith('/'))
        {
            await HandleCommandAsync(message, cancellationToken);
        }
        else
        {
            await HandleRegularMessageAsync(message, cancellationToken);
        }
    }

    private async Task HandleCommandAsync(Message message, CancellationToken cancellationToken)
    {
        var command = message.Text!.Split(' ')[0].ToLower();

        _logger.LogInformation("Обработка команды: {Command} от {UserId}", command, message.From!.Id);

        switch (command)
        {
            case "/start":
                await HandleStartCommandAsync(message, cancellationToken);
                break;

            case "/help":
                await HandleHelpCommandAsync(message, cancellationToken);
                break;

            case "/register":
                await HandleRegisterCommandAsync(message, cancellationToken);
                break;

            default:
                await _botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: $"Неизвестная команда: {command}\n\nИспользуйте /help для списка команд."
                );
                break;
        }
    }

    private async Task HandleStartCommandAsync(Message message, CancellationToken cancellationToken)
    {
        var response = new StringBuilder();
        response.AppendLine("👋 Привет! Я бот для отслеживания показателей здоровья.");
        response.AppendLine();
        response.AppendLine("Доступные команды:");
        response.AppendLine("/start - Показать приветственное сообщение");
        response.AppendLine("/help - Показать справку");
        response.AppendLine("/register <email> - Зарегистрироваться в системе");

        await _botClient.SendMessage(
            chatId: message.Chat.Id,
            text: response.ToString()
        );
    }

    private async Task HandleHelpCommandAsync(Message message, CancellationToken cancellationToken)
    {
        var response = new StringBuilder();
        response.AppendLine("📖 Справка по командам:");
        response.AppendLine();
        response.AppendLine("/start - Начать работу с ботом");
        response.AppendLine("/help - Показать эту справку");
        response.AppendLine("/register <email> - Привязать email к аккаунту");
        response.AppendLine();
        response.AppendLine("Для измерения сахара просто отправьте значение, например:");
        response.AppendLine("5.6");
        response.AppendLine();
        response.AppendLine("Для давления используйте формат:");
        response.AppendLine("120/80");

        await _botClient.SendMessage(
            chatId: message.Chat.Id,
            text: response.ToString()
        );
    }

    private async Task HandleRegisterCommandAsync(Message message, CancellationToken cancellationToken)
    {
        var fromUser = message.From;
        if (fromUser == null)
        {
            await _botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "❌ Ошибка: не удалось определить отправителя."
            );
            return;
        }

        var parts = message.Text!.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 2)
        {
            await _botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "❌ Неверный формат команды.\n\nИспользование: /register <email>\nПример: /register user@example.com"
            );
            return;
        }

        var email = parts[1].Trim();

        // Валидация email
        if (!IsValidEmail(email))
        {
            await _botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "❌ Неверный формат email адреса.\n\nПожалуйста, введите корректный email.\nПример: /register user@example.com"
            );
            return;
        }

        // Проверяем, не занят ли email другим пользователем
        var existingUser = await _context.TelegramUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (existingUser != null && existingUser.TelegramId != fromUser.Id)
        {
            await _botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "❌ Этот email уже зарегистрирован другим пользователем.\n\nИспользуйте другой email или обратитесь к поддержке."
            );
            _logger.LogWarning(
                "Попытка регистрации занятого email {Email} пользователем {TelegramId}",
                email,
                fromUser.Id
            );
            return;
        }

        // Находим текущего пользователя по Telegram ID
        var currentUser = await _context.TelegramUsers
            .FirstOrDefaultAsync(u => u.TelegramId == fromUser.Id, cancellationToken);

        if (currentUser == null)
        {
            await _botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "❌ Ошибка: пользователь не найден.\n\nПопробуйте отправить любое сообщение боту и повторите попытку."
            );
            _logger.LogError("Пользователь с TelegramId {TelegramId} не найден при регистрации", fromUser.Id);
            return;
        }

        // Обновляем email
        var oldEmail = currentUser.Email;
        currentUser.Email = email;
        currentUser.LastUpdate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Находим чат для информации
        var chat = await _context.TelegramChats
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.TelegramUserId == currentUser.Id && c.ChatId == message.Chat.Id, cancellationToken);

        _logger.LogInformation(
            "Пользователь {TelegramId} зарегистрировал email {Email} (был: {OldEmail})",
            currentUser.TelegramId,
            email,
            oldEmail
        );

        // Формируем сообщение с деталями
        var response = new StringBuilder();
        response.AppendLine("✅ Регистрация успешна!");
        response.AppendLine();
        response.AppendLine($"📧 Email: {email}");
        response.AppendLine($"👤 Telegram ID: {currentUser.TelegramId}");
        response.AppendLine($"💬 Chat ID: {message.Chat.Id}");
        response.AppendLine($"🔗 Username: @{currentUser.Username ?? "не указан"}");

        if (!string.IsNullOrEmpty(oldEmail))
        {
            response.AppendLine($"📝 Предыдущий email: {oldEmail}");
        }

        response.AppendLine();
        response.AppendLine("Теперь вы можете:");
        response.AppendLine("• Отправлять измерения сахара (например: 5.6)");
        response.AppendLine("• Отправлять измерения давления (например: 120/80)");

        await _botClient.SendMessage(
            chatId: message.Chat.Id,
            text: response.ToString()
        );
    }

    /// <summary>
    /// Проверяет валидность email адреса.
    /// </summary>
    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        // Простая регулярка для email
        var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return System.Text.RegularExpressions.Regex.IsMatch(email, emailPattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    }

    private async Task HandleRegularMessageAsync(Message message, CancellationToken cancellationToken)
    {
        // TODO: Обработка обычных сообщений (измерения сахара, давления и т.д.)

        await _botClient.SendMessage(
            chatId: message.Chat.Id,
            text: $"💬 Получено сообщение: {message.Text}\n\nФункционал в разработке..."
        );
    }

    private async Task EnsureUserExistsAsync(Telegram.Bot.Types.User fromUser, Chat chat, CancellationToken cancellationToken)
    {
        var telegramUser = await _context.TelegramUsers
            .FirstOrDefaultAsync(u => u.TelegramId == fromUser.Id, cancellationToken);

        if (telegramUser == null)
        {
            // Создаём нового пользователя
            telegramUser = new Models.TelegramUser
            {
                TelegramId = fromUser.Id,
                Username = fromUser.Username,
                FirstName = fromUser.FirstName,
                LastName = fromUser.LastName,
                LanguageCode = fromUser.LanguageCode,
                Email = string.Empty, // Будет заполнен при регистрации
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                LastUpdate = DateTime.UtcNow
            };

            _context.TelegramUsers.Add(telegramUser);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Создан новый пользователь: {TelegramId} (@{Username})", fromUser.Id, fromUser.Username);
        }

        // Проверяем/создаём чат
        var telegramChat = await _context.TelegramChats
            .FirstOrDefaultAsync(c => c.ChatId == chat.Id, cancellationToken);

        if (telegramChat == null)
        {
            telegramChat = new Models.TelegramChat
            {
                ChatId = chat.Id,
                ChatType = chat.Type.ToString(),
                Title = chat.Title,
                TelegramUserId = telegramUser.Id,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                LastUpdate = DateTime.UtcNow
            };

            _context.TelegramChats.Add(telegramChat);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Создан новый чат: {ChatId} типа {Type}", chat.Id, chat.Type);
        }
    }
}
