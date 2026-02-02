# SugarStatistic Telegram Bot - Memory

Файл для отслеживания текущего состояния проекта и быстрого восстановления контекста.

**Последнее обновление:** 2 февраля 2026 (вечер)

---

## 📊 Текущий статус

**Версия:** 0.2.0-alpha
**Стадия:** Активная разработка
**Статус сборки:** ✅ Успешно (0 warnings, 0 errors)

---

## ✅ Что уже реализовано

### Архитектура и инфраструктура

- ✅ Создан проект `SugarStatistic.TelegramBot` (.NET 9.0)
- ✅ Добавлен в решение (solution)
- ✅ Настроен DI через Microsoft.Extensions.Hosting
- ✅ Реализован BackgroundService для жизненного цикла бота
- ✅ DbContext (SQLite) в папке `Infrastructure/` (раньше была `Data/`)
- ✅ Автоматическое создание БД при первом запуске
- ✅ Конфигурация через `appsettings.json`
- ✅ Поддержка двух режимов: Polling и Webhook
- ✅ Логирование с настраиваемыми уровнями

### API Клиент (Refit)

- ✅ **Refit 8.0.0** — Автоматическая генерация HTTP клиентов
- ✅ **ISugarStatisticApi** — Интерфейс для работы с SugarStatistic API
- ✅ **DTO модели** — `SugarMeasurementDto`, `PressureMeasurementDto`
- ✅ **Polly 8.5.0** — Retry политика при временных ошибках
- ✅ **Bearer токен авторизация** — Автоматически добавляется в заголовки
- ✅ **SugarStatisticApiOptions** — Настройки API в `appsettings.json`
- ✅ **Логирование retry попыток** — В консоль при отладке

**Endpoints API:**
- POST `/api/SugarMeasurement/Create` — создать измерение сахара
- GET `/api/SugarMeasurement/ByUser/{userEmail}` — получить сахар пользователя
- POST `/api/PressureMeasurement/Create` — создать измерение давления
- GET `/api/PressureMeasurement/ByUser/{userEmail}` — получить давление пользователя

### Модели данных

- ✅ `TelegramUser` — пользователь бота (TelegramId, Username, Email, etc.)
- ✅ `TelegramChat` — чат бота (ChatId, Type, Title)
- ✅ Автоматическое создание пользователя и чата при первом сообщении
- ✅ Мягкое удаление через `IsDeleted`
- ✅ Автоматическое обновление `LastUpdate` timestamp

### Команды бота

| Команда | Статус | Описание |
|---------|--------|----------|
| `/start` | ✅ 100% | Приветствие + список команд |
| `/help` | ✅ 100% | Справка по командам и форматам |
| `/register <email>` | ✅ 100% | Регистрация с сохранением email в БД |

### Обработка сообщений

- ✅ Обработка текстовых команд
- ✅ Обработка callback query (заглушка)
- ✅ Автоматическое логирование всех операций
- ⚠️ Обычные сообщения (измерения) — заглушка "Функционал в разработке"

---

## 🚧 Текущие задачи (TODO)

### Приоритет: Критический

1. **Обработка измерений сахара**
   - [ ] Распознавание чисел (например, "5.6", "7.2")
   - [ ] Валидация диапазона (обычно 2-20 ммоль/л)
   - [ ] Отправка в SugarStatistic API через Refit клиент
   - [ ] Обработка ошибок API

2. **Обработка измерений давления**
   - [ ] Распознавание формата "120/80"
   - [ ] Валидация диапазонов (систола 60-250, диастола 40-150)
   - [ ] Отправка в SugarStatistic API через Refit клиент
   - [ ] Обработка ошибок API

### Приоритет: Высокий

3. **Дополнительные команды**
   - [ ] `/stats` — получение статистики через API
   - [ ] `/last` — последние n измерений
   - [ ] `/profile` — информация о пользователе

4. **Улучшения API клиента**
   - [ ] Кэширование (IMemoryCache)
   - [ ] Circuit Breaker (Polly)
   - [ ] Логирование всех запросов/ответов
   - [ ] Методы для добавления измерений давления
   - [ ] Обработка HTTP ошибок и retry политика

5. **Дополнительные команды**
   - [ ] `/stats` — получение статистики
   - [ ] `/last` — последние n измерений
   - [ ] `/export` — экспорт данных (CSV/JSON)

---

## 🏗️ Архитектурные решения

### Структура папок

```
SugarStatistic.TelegramBot/
├── Configuration/        # BotMode enum, BotSettings
├── Infrastructure/       # TelegramBotContext (EF Core SQLite)
├── Models/              # TelegramUser, TelegramChat
├── Services/            # IBotService, BotService, BotBackgroundService
├── appsettings.json
├── Program.cs
├── README.md
└── MEMORY.md (этот файл)
```

### Важные моменты

- **EF Core**: Используется SQLite для простоты деплоя
- **Telegram.Bot**: версия 22.0.2 (без Async суффиксов в методах)
- **BackgroundService**: Бот работает как фоновый сервис
- **Режимы**:
  - `Polling` — для локальной разработки
  - `Webhook` — для продакшена (требует HTTPS)

---

## 📝 Конфигурация

### appsettings.Development.json

```json
{
  "Bot": {
    "Token": "YOUR_BOT_TOKEN_HERE",  // Получить у @BotFather
    "Mode": "Polling",                // Polling или Webhook
    "WebhookUrl": null,
    "PollingTimeout": 10,
    "ApiUrl": "http://localhost:5000",
    "ApiToken": "dev-token"
  },
  "Sqlite": {
    "DbPath": "Data/sugarstatistic-telegrambot.db"
  }
}
```

### Важные настройки

- `Bot:Token` — токен бота от @BotFather
- `Bot:Mode` — режим работы (Polling/Webhook)
- `Bot:ApiUrl` — URL SugarStatistic API
- `Bot:ApiToken` — токен из секции `ValidTokens` API

---

## 🔗 Интеграция с SugarStatistic API

### Текущее состояние
✅ **Полностью реализовано через Refit**

### Реализовано

**1. Refit интерфейс `ISugarStatisticApi`:**
```csharp
public interface ISugarStatisticApi
{
    Task<SugarMeasurementResponseDto> CreateSugarMeasurementAsync(
        [Body] SugarMeasurementDto measurement);

    Task<List<SugarMeasurementResponseDto>> GetSugarMeasurementsByUserAsync(
        string userEmail);

    Task<PressureMeasurementResponseDto> CreatePressureMeasurementAsync(
        [Body] PressureMeasurementDto measurement);

    Task<List<PressureMeasurementResponseDto>> GetPressureMeasurementsByUserAsync(
        string userEmail);
}
```

**2. Настройка HttpClient с Polly:**
```csharp
builder.Services.AddRefitClient<ISugarStatisticApi>()
    .ConfigureHttpClient(client =>
    {
        client.BaseAddress = new Uri(apiSettings.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(apiSettings.TimeoutSeconds);
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiSettings.ApiToken}");
    })
    .AddPolicyHandler(GetRetryPolicy(apiSettings));
```

**3. Retry политика (Polly):**
- 3 попытки при временных ошибках
- Задержка 2 секунды между попытками
- Логирование в консоль

**4. Конфигурация:**
```json
{
  "SugarStatisticApi": {
    "BaseUrl": "http://localhost:5000",
    "ApiToken": "dev-token",
    "TimeoutSeconds": 30,
    "RetryCount": 3,
    "RetryDelaySeconds": 2
  }
}
```

### API Endpoints (используются)

- ✅ POST `/api/SugarMeasurement/Create` — добавить сахар
- ✅ GET `/api/SugarMeasurement/ByUser/{userEmail}` — получить сахар пользователя
- ✅ POST `/api/PressureMeasurement/Create` — добавить давление
- ✅ GET `/api/PressureMeasurement/ByUser/{userEmail}` — получить давление пользователя

### TODO: Интеграция в боте

- [ ] Использовать `ISugarStatisticApi` в `BotService`
- [ ] Обработка измерений сахара через API
- [ ] Обработка измерений давления через API
- [ ] Команда `/stats` с данными из API

---

## 📦 Зависимости

### NuGet пакеты

```xml
<!-- Основные -->
<PackageReference Include="Telegram.Bot" Version="22.0.2" />
<PackageReference Include="Microsoft.Extensions.Hosting" Version="9.0.11" />
<PackageReference Include="Microsoft.Extensions.Configuration.Json" Version="9.0.11" />
<PackageReference Include="Microsoft.Extensions.Configuration.Binder" Version="9.0.11" />

<!-- База данных -->
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="9.0.11" />
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.11" />

<!-- API клиент -->
<PackageReference Include="Refit" Version="8.0.0" />
<PackageReference Include="Refit.HttpClientFactory" Version="8.0.0" />
<PackageReference Include="Polly" Version="8.5.0" />
<PackageReference Include="Microsoft.Extensions.Http.Polly" Version="9.0.11" />
```

### Особенности

- **Telegram.Bot 22.x** — методы без Async суффикса:
  - `GetMe()` вместо `GetMeAsync()`
  - `SendMessage()` вместо `SendTextMessageAsync()`
  - `SetWebhook()` вместо `SetWebhookAsync()`

---

## 🐛 Известные проблемы

### Критические

Отсутствуют ✅

### Некритические

1. **Нет обработки ошибок API**
   - API ещё не интегрирован
   - Нужно добавить retry политику (Polly)

2. **Нет undo команд**
   - Невозможно отменить неверное измерение
   - Планируется: `/delete last`

3. **Нет команды `/profile`**
   - Пользователь не может посмотреть свой профиль
   - Планируется: отображение email, Telegram ID, статистика

---

## 🎯 Следующие шаги (приоритеты)

### 1. Создать `SugarStatisticApiClient` (1 час)
- [ ] Интерфейс и реализация
- [ ] Настроить HttpClient
- [ ] Добавить в DI

### 2. Обработка измерений (2 часа)
- [ ] Распознавание сахара (числа)
- [ ] Распознавание давления (120/80)
- [ ] Отправка в API
- [ ] Обработка ошибок

### 3. Команда `/profile` (30 минут)
- [ ] Отображение информации о пользователе
- [ ] Email, Telegram ID, Chat ID
- [ ] Количество измерений

### 4. Тестирование (1 час)
- [ ] Ручное тестирование через Telegram
- [ ] Проверка ошибок
- [ ] Проверка API интеграции

---

## 📝 Заметки для разработки

### Запуск бота

```bash
cd /Users/maxm/RiderProjects/SugarStatistic/src/SugarStatistic.TelegramBot
dotnet run
```

### Проверка форматирования

```bash
dotnet format --verify-no-changes
```

### Сборка

```bash
dotnet build
```

### Тестирование

```bash
# Ручное тестирование через Telegram
# Нужен токен бота от @BotFather
```

---

## 🐳 Docker

### Docker Deployment

- ✅ **Dockerfile** создан (multi-stage build)
- ✅ **.dockerignore** настроен
- ✅ **docker-compose.yml** обновлён с сервисом `telegram-bot`
- ✅ **Health check** настроен
- ✅ **Volume для SQLite** БД настроен

### Сборка образа

```bash
docker build -t jenausmax/sugarstat-telegram-bot:0.0.1 \
  -f src/SugarStatistic.TelegramBot/Dockerfile \
  src/SugarStatistic.TelegramBot/
```

### Запуск через docker-compose

```bash
cd deploy

# Настроить токены в docker-compose.yml:
# - Bot__Token (токен от @BotFather)
# - SugarStatisticApi__ApiToken

# Запустить
docker-compose up -d telegram-bot

# Логи
docker-compose logs -f telegram-bot
```

### Сеть в docker-compose

| Сервис | IP адрес | Описание |
|--------|----------|----------|
| postgres | 172.18.0.2 | База PostgreSQL |
| sugarstat-app | 172.18.0.3 | SugarStatistic API |
| otel-collector | 172.18.0.5 | OpenTelemetry |
| **telegram-bot** | **172.18.0.6** | **Telegram Bot** |

Бот подключается к API по внутренней сети: `http://172.18.0.3:8080`

### Volume для данных

```yaml
volumes:
  - ~/docker-volumes/telegram-bot-data:/app/Data
```

БД бота: `~/docker-volumes/telegram-bot-data/sugarstatistic-telegrambot.db`

### Dockerfiles

- `/src/SugarStatistic.TelegramBot/Dockerfile` — бот
- `/src/SugarStatistic.Api/Dockerfile` — API
- `/src/SugarStatistic.Migrator/Dockerfile` — мигратор

### Документация

- `DOCKER.md` — подробное руководство по Docker деплою

---

## 🔐 Безопасность

⚠️ **Важно:** Никогда не коммитить:
- `appsettings.Production.json` с реальными токенами
- Файлы БД (`*.db`, `*.db-shm`, `*.db-wal`)
- Логи с персональными данными

### Рекомендации

- Использовать User Secrets для локальной разработки
- Environment Variables для продакшена
- Azure Key Vault или HashiCorp Vault для секретов

---

## 📚 Полезные ресурсы

- [Telegram.Bot Documentation](https://docs.telegram.bot/)
- [Telegram Bot API](https://core.telegram.org/bots/api)
- [SugarStatistic API Swagger](http://localhost:5000) (когда API запущен)
- [.editorconfig](../.editorconfig) — правила форматирования

---

## 📜 История изменений

### 2026-02-02 (вечер, часть 3)
- ✅ **Docker деплой полностью настроен**
  - Создан `Dockerfile` (multi-stage build, оптимизированный образ)
  - Создан `.dockerignore` (исключение лишних файлов)
  - Обновлён `docker-compose.yml` — добавлен сервис `telegram-bot`
  - Бот подключается к API по внутренней сети (172.18.0.3:8080)
  - Настроен volume для SQLite БД бота
  - Добавлен health check для мониторинга
  - IP адрес бота в сети: 172.18.0.6
  - Создана подробная документация `DOCKER.md`
  - Обновлён `README.md` с секцией про Docker
  - Настроены переменные окружения для Production

### 2026-02-02 (вечер, часть 2)
- ✅ **Создан Refit API клиент для SugarStatistic API**
  - Установлены пакеты: Refit 8.0.0, Polly 8.5.0, Microsoft.Extensions.Http.Polly 9.0.11
  - Создан интерфейс `ISugarStatisticApi` с 4 методами
  - Созданы DTO модели: `SugarMeasurementDto`, `PressureMeasurementDto`
  - Создан класс `SugarStatisticApiOptions` для настроек
  - Настроена DI регистрация с Polly retry политикой
  - Автоматическая Bearer токен авторизация
  - Retry при временных ошибках (3 попытки с задержкой 2 сек.)
  - Логирование retry попыток в консоль
  - Обновлён `appsettings.json` с секцией `SugarStatisticApi`
  - Создана документация `Infrastructure/Api/README.md`

### 2026-02-02 (вечер)
- ✅ **Полностью реализована команда `/register`**
  - Валидация email (регулярное выражение)
  - Проверка на уникальность email
  - Сохранение в `TelegramUser.Email`
  - Обновление `LastUpdate` timestamp
  - Детальное сообщение с информацией о пользователе
  - Обработка null-ссылок
  - Логирование операций

### 2026-02-02 (день)
- ✅ Создан проект Telegram бота
- ✅ Реализованы базовые команды `/start`, `/help`
- ✅ Создан DbContext и модели
- ✅ Настроен DI и BackgroundService
- ✅ Обновлена документация (README.md, plans.md)
- ✅ Добавлен глобальный .editorconfig
- ✅ Переименована папка Data → Infrastructure
- ⚠️ `/register` частично реализован (UI без сохранения)

---

## 💬 Вопросы и решения

### Q: Почему SQLite вместо PostgreSQL?
**A:** Для бота SQLite достаточно — мало данных, простой деплой, нет необходимости в отдельной БД.

### Q: Почему Polling по умолчанию?
**A:** Проще для локальной разработки. Webhook требует публичный HTTPS endpoint.

### Q: Какой email использовать в `/register`?
**A:** Email должен соответствовать `UserEmail` в измерениях SugarStatistic API. Это связка между пользователем бота и данными в API.

---

**Дата создания:** 2 февраля 2026
**Версия документа:** 1.0
**Автор:** Мартин (AI-assistant)
