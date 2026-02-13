# SugarStatistic Telegram Bot

Telegram бот для отслеживания показателей здоровья (уровень сахара в крови и артериальное давление).

## Архитектура

### Структура проекта

```
SugarStatistic.TelegramBot/
├── Configuration/        # Конфигурация и настройки
│   ├── BotMode.cs       # Enum: Polling/Webhook
│   └── BotSettings.cs   # Настройки бота
├── Infrastructure/       # Инфраструктура (база данных)
│   └── TelegramBotContext.cs  # EF Core SQLite DbContext
├── Models/              # Модели данных
│   ├── TelegramUser.cs  # Пользователь бота
│   └── TelegramChat.cs  # Чат бота
├── Services/            # Сервисы
│   ├── IBotService.cs   # Интерфейс сервиса бота
│   ├── BotService.cs    # Реализация сервиса бота
│   └── BotBackgroundService.cs  # Фоновый сервис
├── appsettings.json     # Базовая конфигурация
└── Program.cs           # Точка входа
```

### Модели данных

#### TelegramUser
Хранит информацию о пользователях бота:
- `TelegramId` — уникальный ID в Telegram
- `Username` — @username
- `FirstName`, `LastName` — имя и фамилия
- `Email` — email для связи с SugarStatistic API
- `LanguageCode` — язык пользователя

#### TelegramChat
Хранит информацию о чатах:
- `ChatId` — уникальный ID чата в Telegram
- `ChatType` — тип (private, group, supergroup, channel)
- `Title` — название (для групп/каналов)
- `TelegramUserId` — связь с пользователем

## Конфигурация

### appsettings.json

```json
{
  "Bot": {
    "Token": "YOUR_BOT_TOKEN_HERE",
    "Mode": "Polling",
    "WebhookUrl": null,
    "PollingTimeout": 30,
    "ApiUrl": "http://localhost:5000",
    "ApiToken": "your-api-token-here"
  },
  "Sqlite": {
    "DbPath": "Data/sugarstatistic-telegrambot.db"
  }
}
```

### Параметры конфигурации

#### Bot:Token
Токен бота, полученный от [@BotFather](https://t.me/BotFather).

#### Bot:Mode
Режим работы бота:
- `Polling` — бот периодически опрашивает Telegram API (для локальной разработки)
- `Webhook` — Telegram отправляет обновления на указанный URL (для продакшена)

#### Bot:WebhookUrl
URL для вебхука (только если `Mode = Webhook`).
Пример: `https://yourdomain.com/api/telegram/webhook`

#### Bot:ApiUrl
URL SugarStatistic API.

#### Bot:ApiToken
Токен для доступа к SugarStatistic API (из секции `ValidTokens` в API).

#### Sqlite:DbPath
Путь к файлу базы данных SQLite (относительный или абсолютный).

## Запуск

### Локально (режим Polling)

1. Настройте `appsettings.Development.json`:
   ```json
   {
     "Bot": {
       "Token": "your-bot-token",
       "Mode": "Polling"
     }
   }
   ```

2. Запустите бота:
   ```bash
   cd SugarStatistic.TelegramBot
   dotnet run
   ```

### В продакшене (режим Webhook)

1. Настройте反向代理 (nginx/apache) и публичный домен с HTTPS

2. В `appsettings.Production.json`:
   ```json
   {
     "Bot": {
       "Token": "your-bot-token",
       "Mode": "Webhook",
       "WebhookUrl": "https://yourdomain.com/api/telegram/webhook"
     }
   }
   ```

3. Запустите бота:
   ```bash
   dotnet run --environment Production
   ```

## Команды бота

| Команда | Описание |
|---------|----------|
| `/start` | Показать приветственное сообщение |
| `/help` | Показать справку |
| `/register <email>` | Зарегистрироваться в системе |

## Интеграция с SugarStatistic API

Бот планирует интегрироваться с SugarStatistic API для:
- Добавления измерений сахара
- Добавления измерений давления
- Получения статистики
- Экспорта данных

## Технологии

- .NET 9.0
- Telegram.Bot 22.0.2
- Entity Framework Core 9.0 (SQLite)
- Microsoft.Extensions.Hosting (BackgroundService)

## Разработка

### Сборка

```bash
dotnet build
```

### Публикация

```bash
dotnet publish -c Release -o ./publish
```

## Docker

### Сборка образа

```bash
# Из корня решения
docker build -t jenausmax/sugarstat-telegram-bot:0.0.1 \
  -f src/SugarStatistic.TelegramBot/Dockerfile \
  src/SugarStatistic.TelegramBot/
```

### Запуск через docker-compose

```bash
cd deploy

# Настроить токены в docker-compose.yml
# Bot__Token и SugarStatisticApi__ApiToken

# Запустить все сервисы
docker-compose up -d

# Логи бота
docker-compose logs -f telegram-bot
```

### Запуск отдельно

```bash
docker run -d \
  --name sugarstat-telegram-bot \
  -e Bot__Token="YOUR_BOT_TOKEN" \
  -e SugarStatisticApi__BaseUrl="http://localhost:5000" \
  -e SugarStatisticApi__ApiToken="your-api-token" \
  -v ~/telegram-bot-data:/app/Data \
  jenausmax/sugarstat-telegram-bot:0.0.1
```

### Docker Networks

В docker-compose бот находится в сети `sugarnet` с IP `172.18.0.6` и подключается к API по внутренней сети.

Подробнее: [DOCKER.md](DOCKER.md)

## TODO

- [ ] Обработка измерений сахара (числа)
- [ ] Обработка измерений давления (120/80)
- [ ] Команда `/stats` для статистики
- [ ] Команда `/export` для экспорта данных
- [ ] Inline кнопки
- [ ] Мультиязычность (русский, английский)
- [ ] Напоминания об измерениях
- [ ] Добавить обработку измерений давления (например, "120/80")
- [ ] Интеграция с SugarStatistic API
- [ ] Команда `/stats` для получения статистики
- [ ] Команда `/export` для экспорта данных
- [ ] Поддержка inline кнопок
- [ ] Мультиязычность (русский, английский)
- [ ] Напоминания об измерениях
- [ ] Dockerfile и docker-compose

## Логирование

Бот использует стандартное логирование .NET:
- В консоль (Development)
- В файл (Production, можно добавить Serilog)

Уровни логирования настраиваются в `appsettings.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
}
```

## Безопасность

⚠️ **Важно:** Никогда не коммитьте `appsettings.Production.json` с реальными токенами!

Используйте:
- User Secrets для локальной разработки
- Environment Variables для продакшена
- Azure Key Vault / HashiCorp Vault для хранения секретов

## Лицензия

© 2026 SugarStatistic Project
