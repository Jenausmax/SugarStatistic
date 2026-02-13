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

### 💡 LLM Parser (IDEA — НОВАЯ АРХИТЕКТУРА)

**Идея:** Добавить под капотом бота маленькую LLM модельку для NLP парсинга ответов пользователя.

**Проблема:** Регулярные выражения недостаточно гибкие:
```csharp
// Проблемы regex подхода:
"5.6" → сахар ✅
"5.6 ммоль/л" → нужно парсить единицы измерения
"У меня сахар 5.6 натощак" → regex не справится
"Давление 120 на 80" → regex сложный
"Сегодня утром 120/80, пульс 72" → очень сложно
```

**Решение:** LLM моделька извлекает structured data из любого текста:
```
INPUT:  "Сегодня утром сахар был 5.6, а давление 120/80"

OUTPUT (LLM):
{
  "sugar": { "value": 5.6, "after_eating": null },
  "pressure": { "systolic": 120, "diastolic": 80, "pulse": null },
  "context": "Сегодня утром"
}
```

**Преимущества LLM подхода:**
- ✅ Понимает естественный язык
- ✅ Извлекает данные из любого формата
- ✅ Определяет контекст (утро/вечер, до/после еды)
- ✅ Гибкость к разным стилям ввода
- ✅ Меньше кода (промпты вместо regex)

**Минусы:**
- ⚠️ Требует ресурсы (CPU/RAM)
- ⚠️ Задержка ответа (1-3 секунды)
- ⚠️ Стоимость API (если облачный LLM)

---

## 🚧 Текущие задачи (TODO)

### Приоритет: Критический

1. **🤖 LLM Parser для NLP (НОВАЯ ФИЧА)**
   - [ ] Выбор и интеграция LLM модели (локальная или API)
   - [ ] Создание `ILlmParserService` интерфейса
   - [ ] Промпты для извлечения данных из текста
   - [ ] Парсинг сахара и давления через LLM
   - [ ] Fallback на regex для простых случаев
   - [ ] Отправка данных в API
   - [ ] Обработка ошибок парсера

2. **Обработка измерений сахара** (через LLM)
   - [ ] Распознавание чисел (например, "5.6", "7.2")
   - [ ] Валидация диапазона (обычно 2-20 ммоль/л)
   - [ ] Отправка в SugarStatistic API через Refit клиент
   - [ ] Обработка ошибок API

3. **Обработка измерений давления** (через LLM)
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

## 🤖 LLM Parser Integration Plan

Детальный план интеграции LLM моделики для NLP парсинга сообщений пользователя.

## 🎯 Цель

**Задача:** Извлекать структурированные данные (сахар, давление) из любого текста пользователя.

**Проблема regex:**
```csharp
// Жёсткий парсинг не работает:
"5.6" ✅
"Сахар 5.6" ❌
"Утром было 5.6" ❌
"Давление 120 на 80" ❌
"Сегодня утром сахар 5.6 натощак, а давление 120/80" ❌
```

**Решение LLM:**
```
"Утром сахар был 5.6 натощак" → { sugar: 5.6, context: "утром натощак" }
"Давление 120/80" → { pressure: { systolic: 120, diastolic: 80 } }
"5.6" → { sugar: 5.6 }
```

---

## 📋 Выбор модели LLM

### Варианты:

| Модель | Тип | Размер | Стоимость | Latency | Рекомендация |
|--------|------|-------|-----------|---------|---------------|
| **Ollama + Qwen2.5-3B** | Локальная | ~2GB | Бесплатно | ~500ms | ⭐⭐⭐⭐⭐ |
| **Ollama + Phi-3-mini** | Локальная | ~2GB | Бесплатно | ~400ms | ⭐⭐⭐⭐ |
| **Claude Haiku** | API | - | $0.25/1M tokens | ~1s | ⭐⭐⭐⭐ |
| **GPT-4o-mini** | API | - | $0.15/1M tokens | ~800ms | ⭐⭐⭐⭐ |
| **Groq (Llama-3-8B)** | API | - | Бесплатно | ~500ms | ⭐⭐⭐⭐ |

### Рекомендация: **Ollama + Qwen2.5-3B-Instruct**

**Преимущества:**
- ✅ Бесплатно
- ✅ Быстро (local)
- ✅ Приватно (данные не покидают контейнер)
- ✅ Стабильно работает
- ✅ JSON output mode

**Системные требования:**
- CPU: 4+ cores
- RAM: 8 GB+ (рекомендуется 16 GB)
- Docker container (отдельный сервис)

---

## 🏗️ Архитектура

### Компоненты

```
┌─────────────────────────────────────────────────────────────┐
│                    Telegram Bot                              │
│                     (SugarStatistic.TelegramBot)              │
└─────────────────────────────────────────────────────────────┘
                              │
        ┌─────────────────┴────────────────────┐
        │                                        │
        ▼                                        ▼
┌──────────────────┐                  ┌──────────────────────┐
│  LLM Parser       │                  │  Fallback Parser    │
│  (Ollama/Qwen2.5) │                  │  (Regex)            │
└──────────────────┘                  └──────────────────────┘
        │                                        │
        └─────────────────┬────────────────────┘
                          ▼
                ┌─────────────────────┐
                │  SugarStatistic API │
                │  (Refit Client)      │
                └─────────────────────┘
```

### Поток данных

```
User Input → BotService → LlmParserService → Structured Data
                                              │
                                              ▼
                                    Validate → Send to API → Response
```

---

## 🔧 Техническая реализация

### Этап 1: Создание LLM сервиса

```csharp
// Services/ILlmParserService.cs
public interface ILlmParserService
{
    Task<MeasurementExtraction?> ExtractMeasurementsAsync(
        string text,
        CancellationToken ct);
}

// Services/LlmParserService.cs
public record MeasurementExtraction(
    double? SugarValue,
    int? SugarAfterEating, // null, 1, 2
    int? PressureSystolic,
    int? PressureDiastolic,
    int? Pulse,
    DateTime? MeasuredAt,
    string Context);
```

### Этап 2: Интеграция Ollama

```bash
# Отдельный сервис для Ollama
ollama run qwen2.5:3b-instruct-q4_K_M
```

```csharp
// Services/OllamaClient.cs
public class OllamaClient
{
    private readonly HttpClient _httpClient;
    private const string OllamaUrl = "http://localhost:11434";

    public async Task<string> GenerateAsync(string prompt, CancellationToken ct)
    {
        var request = new
        {
            model = "qwen2.5:3b-instruct-q4_K_M",
            prompt = prompt,
            stream = false,
            format = "json"
        };

        // POST /api/generate
        var response = await _httpClient.PostAsJsonAsync(
            $"{OllamaUrl}/api/generate",
            request,
            ct);

        var result = await response.Content.ReadFromJsonAsync<OllamaResponse>(ct);
        return result.Response;
    }
}
```

### Этап 3: Промпты

```json
{
  "system": "Ты медицинский NLP парсер. Извлеки данные о сахаре и давлении из текста. Верни ТОЛЬКО JSON.",
  "prompt": "Извлеки данные из текста: '{text}'

Верни JSON в формате:
{
  \"sugar\": {\"value\": 5.6, \"after_eating\": null} или null,
  \"pressure\": {\"systolic\": 120, \"diastolic\": 80, \"pulse\": null} или null,
  \"measured_at\": \"2025-02-03T08:00\" или null,
  \"context\": \"описание ситуации\"
}"
}
```

### Этап 4: Интеграция в BotService

```csharp
private async Task HandleRegularMessageAsync(Message message, CancellationToken ct)
{
    var userEmail = await GetUserEmailAsync(message.From!.Id, ct);

    // 1. Попытка LLM парсинга
    var extraction = await _llmParser.ExtractMeasurementsAsync(
        message.Text!, ct);

    if (extraction == null)
    {
        // 2. Fallback на regex
        extraction = _fallbackParser.Parse(message.Text!);
    }

    if (extraction == null)
    {
        await _botClient.SendMessage(
            chatId: message.Chat.Id,
            text: "😕 Не удалось распознать данные. Попробуйте формат:\n" +
                  "• Сахар: 5.6\n" +
                  "• Давление: 120/80"
        );
        return;
    }

    // 3. Валидация и отправка в API
    await SendToApiAsync(userEmail, extraction, ct);
}
```

### Этап 5: Docker Compose

```yaml
# Новый сервис для Ollama
ollama:
  image: ollama/ollama:latest
  container_name: sugarstat-ollama
  restart: unless-stopped
  networks:
    sugarnet:
      ipv4_address: 172.18.0.7
  volumes:
    - ollama_data:/root/.ollama
  ports:
    - "11434:11434"  # API
  environment:
    - OLLAMA_MODELS=phi-3;qwen2.5:3b
    - OLLAMA_HOST=0.0.0.0

telegram-bot:
  environment:
    - Ollama__Url=http://172.18.0.7:11434
    - LlmParser__Model=qwen2.5:3b-instruct-q4_K_M
```

---

## 📝 Детальный план разработки

### Фаза 1: Подготовка (2 часа)

1. **Изучение моделей**
   - [ ] Тестировать Qwen2.5-3B через Ollama локально
   - [ ] Написать тестовые промпты
   - [ ] Замерить latency и качество извлечения

2. **Проектирование интерфейсов**
   - [ ] `ILlmParserService` интерфейс
   - [ ] `OllamaClient` сервис
   - [ ] `MeasurementExtraction` DTO
   - [ ] `IFallbackParser` (regex)

### Фаза 2: Реализация Ollama клиента (2 часа)

3. **OllamaClient**
   - [ ] Класс для работы с Ollama API
   - [ ] Метод `GenerateAsync(prompt, ct)`
   - [ ] JSON mode support
   - [ ] Error handling и retry

4. **LlmParserService**
   - [ ] Реализация интерфейса `ILlmParserService`
   - [ ] Промпт engineering
   - [ ] Парсинг JSON ответа LLM
   - [ ] Валидация извлечённых данных

### Фаза 3: Fallback парсер (1 час)

5. **RegexFallbackParser**
   - [ ] Парсинг простых форматов ("5.6", "120/80")
   - [ ] Валидация диапазонов
   - [ ] Возврат `MeasurementExtraction?`

### Фаза 4: Интеграция (2 часа)

6. **BotService обновление**
   - [ ] DI регистрация `ILlmParserService`
   - [ ] Обновление `HandleRegularMessageAsync`
   - [ ] Отправка данных в API через `ISugarStatisticApi`
   - [ ] Обработка ошибок API

7. **Конфигурация**
   - [ ] Секция `LlmParser` в `appsettings.json`
   - [ ] Environment variables для Ollama URL
   - [ ] Выбор модели через конфиг

### Фаза 5: Docker (1 час)

8. **Ollama контейнер**
   - [ ] Добавить сервис в `docker-compose.yml`
   - [ ] Volume для моделей (2-4 GB)
   - [ ] Network `sugarnet` (IP: 172.18.0.7)

9. **Telegram Bot контейнер**
   - [ ] Обновить `Dockerfile` (если нужно)
   - [ ] Переменные окружения для Ollama

### Фаза 6: Тестирование (2 часа)

10. **Unit тесты**
    - [ ] Тесты `OllamaClient`
    - [ ] Тесты `LlmParserService` (моки)
    - [ ] Тесты `FallbackParser`

11. **Integration тесты**
    - [ ] Тесты с реальным Ollama (если доступен)
    - [ ] Тесты end-to-end (Bot → LLM → API)

12. **Ручное тестирование**
    - [ ] Разные форматы ввода
    - [ ] Крайние случаи
    - [ ] Неверный ввод
    - [ ] Производительность

### Фаза 7: Оптимизация (1 час)

13. **Производительность**
    - [ ] Кэширование промптов
    - [ ] Connection pooling для Ollama
    - [ ] Batch обработка (если несколько измерений)

14. **Fallback стратегия**
    - [ ] Timeout LLM → fallback на regex
    - [ ] LLM недоступен → fallback на regex
    - [ ] LLM вернул null → fallback на regex

---

## 🚀 Quick Start (MVP)

### Минимальная реализация (4 часа)

```csharp
// 1. Установить Ollama локально
brew install ollama
ollama pull qwen2.5:3b-instruct

// 2. Создать OllamaClient (100 строк)
public class OllamaClient
{
    public async Task<string> GenerateAsync(string prompt) =>
        await httpClient.GetStringAsync($"http://localhost:11434/api/generate?model=qwen2.5:3b-instruct&prompt={Uri.EscapeDataString(prompt)}");
}

// 3. Промпт (тестовый)
string prompt = $@"
Извлеки данные из текста: '{userInput}'

Верни JSON:
{{
  ""sugar"": {{""value"": 5.6}} или null,
  ""pressure"": {{""systolic"": 120, ""diastolic"": 80}} или null
}}";

// 4. Использовать в боте
var extraction = await ollama.GenerateAsync(prompt);
var data = JsonSerializer.Deserialize<MeasurementExtraction>(extraction);
```

---

## 📦 Пакеты

```xml
<!-- Ollama integration (опционально) -->
<PackageReference Include="Microsoft.Extensions.AI" Version="9.0.0-preview" />

<!-- Если используем Microsoft Semantic Kernel -->
<PackageReference Include="Microsoft.SemanticKernel.Connectors.Ollama" Version="1.0.0-preview" />
```

---

## 🔮 Примеры работы

### Пример 1: Простое число
```
Input: "5.6"

LLM Output:
{
  "sugar": {"value": 5.6, "after_eating": null},
  "pressure": null
}
```

### Пример 2: Естественный язык
```
Input: "Утром сахар был 5.6 натощак"

LLM Output:
{
  "sugar": {"value": 5.6, "after_eating": null},
  "pressure": null,
  "measured_at": "2025-02-03T08:00:00",
  "context": "Утром натощак"
}
```

### Пример 3: Сложный текст
```
Input: "Сегодня утром давление 120/80, пульс 72"

LLM Output:
{
  "sugar": null,
  "pressure": {"systolic": 120, "diastolic": 80, "pulse": 72},
  "context": "Сегодня утром"
}
```

### Пример 4: Неверный ввод
```
Input: "Привет, как дела?"

LLM Output:
{
  "sugar": null,
  "pressure": null
}
```
→ Бот отвечает: "Не удалось распознать данные..."

---

## 🎯 Успех Criteria

✅ **LLM правильно извлекает данные в 95%+ случаев**
✅ **Latency < 2 секунд для парсинга**
✅ **Fallback работает при недоступности LLM**
✅ **Не ломается при неверном вводе**
✅ **Проходит Unit + Integration тесты**

---

## 📊 Риски и митигация

| Риск | Вероятность | Влияние | Митигация |
|------|------------|----------|-----------|
| LLM недостаточно точен | Средняя | Высокое | Fallback на regex |
| LLM медленный ответ | Средняя | Среднее | Timeout + fallback |
| LLM недоступен | Низкая | Среднее | Fallback на regex |
| Высокое потребление RAM | Высокая | Среднее | Отдельный контейнер |
| Секреты в логах | Низкая | Высокое | Не логировать персональные данные |

---

## 💰 Стоимость

**Вариант 1: Ollama (локальный)**
- ₽0 (бесплатно)
- Нужен сервер с 16 GB RAM
- ~2 GB дискового пространства

**Вариант 2: API (Claude Haiku)**
- ~$0.25 за 1M токенов
- Пример: 100 запросов/день × 30 дней = ~$7.50/месяц

**Вариант 3: API (Groq - бесплатный)**
- ₽0 (бесплатно для Llama-3-8B)
- Очень быстро
- Лимит запросов

**Рекомендация:** Начать с **Ollama + Qwen2.5-3B** (бесплатно)

---

## 📚 Ссылки

- [Ollama Documentation](https://ollama.com/)
- [Qwen2.5 Models](https://huggingface.co/Qwen)
- [Phi-3 Models](https://huggingface.co/microsoft/phi-3)
- [Ollama Docker Hub](https://hub.docker.com/r/ollama/ollama)

---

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

### 2026-02-03 (вечер, часть 2) — LLM Parser Integration Complete! 🎉
- ✅ **Полностью интегрирован LLM Parser с Ollama**
  - **Ollama сервис** добавлен в docker-compose (IP: 172.18.0.7)
  - **Модель**: qwen2.5:3b-instruct-q4_K_M (1.9 GB)
  - **OllamaClient** — HTTP клиент для Ollama API
  - **LlmParserService** — сервис с prompt engineering для извлечения измерений
  - **FallbackMeasurementParser** — regex парсер для простых форматов
  - **MeasurementExtraction** — DTO для извлечённых данных

- ✅ **Поддержка естественного языка**
  - "сахар 5.6" → {SugarLevel: 5.6}
  - "давление 120/80" → {Systolic: 120, Diastolic: 80}
  - "утром сахар был 5.6" → {SugarLevel: 5.6, DateTime: 08:00}
  - "в обед давление 130/85" → {Pressure: 130/85, DateTime: 13:00}

- ✅ **Извлечение времени суток**
  - "ночью" → 23:00
  - "утром" → 08:00
  - "в обед" / "днём" → 13:00
  - "вечером" → 19:00

- ✅ **Интеграция с API**
  - Создание измерений сахара через Refit клиент
  - Создание измерений давления через Refit клиент
  - Обработка ошибок с retry политикой (Polly)
  - API возвращает ID (int) вместо полного DTO

- ✅ **Исправления**
  - Убран ID из ответа пользователю
  - Исправлен healthcheck Ollama (curl → ollama list)
  - Исправлена переменная окружения (LlmParser__Model → Ollama__Model)
  - ISugarStatisticApi теперь возвращает int вместо ResponseDto

- ✅ **Docker инфраструктура**
  - docker-compose настроен с 5 сервисами
  - Ollama volume: ~/docker-volumes/ollama-models
  - Сеть: sugarnet (172.18.0.0/16)
  - Telegram Bot IP: 172.18.0.6

### 2026-02-03 (вечер)
- ✅ **Telegram Bot протестирован и работает**
  - Все команды работают (/start, /help, /register)
  - Пользователь @JenausMax зарегистрирован (email: mmindfd@mail.ru)
  - Бот запущен в Docker (IP: 172.18.0.6)
  - Логи чистые (0 ошибок, 0 предупреждений)
  - Создан план интеграции LLM для NLP парсинга

- 💡 **Новая архитектура: LLM Parser (IDEA)**
  - Идея: использовать LLM для извлечения данных из естественного языка
  - Разработан детальный план интеграции Ollama + Qwen2.5-3B
  - 7 фаз разработки (14-16 часов)
  - Промпты, fallback стратегия, примеры использования
  - Добавлена секция "🤖 LLM Parser Integration Plan" в MEMORY.md

### 2026-02-03 (ночь) — Внешние LLM API реализованы! 🎉
- ✅ **Поддержка сторонних LLM API (OpenAI-совместимых)**
  - **LlmProviderType** — enum для выбора провайдера (Ollama=0, Api=1)
  - **ILlmClient** — unified интерфейс для Ollama и внешних API
  - **OpenAiLikeApiClient** — клиент для OpenAI-compatible APIs
  - **LlmClientFactory** — фабрика для создания клиентов по конфигурации

- ✅ **Новые файлы конфигурации**
  - `LlmProviderType.cs` — enum выбора провайдера
  - `LlmProviderOptions.cs` — основные настройки провайдера
  - `LlmApiOptions.cs` — настройки для внешних API
  - `ILlmClient.cs` — unified интерфейс
  - `OpenAiLikeApiClient.cs` — OpenAI-compatible API клиент
  - `LlmClientFactory.cs` — фабрика клиентов

- ✅ **Обновлённые файлы**
  - `OllamaClient.cs` — теперь реализует ILlmClient
  - `LlmParserService.cs` — использует ILlmClient вместо OllamaClient
  - `Program.cs` — DI регистрация через фабрику
  - `appsettings.json` — добавлена секция LlmProvider
  - `docker-compose.yml` — добавлена конфигурация провайдера

- ✅ **Поддерживаемые API провайдеры**
  - OpenAI (https://api.openai.com/v1)
  - OpenRouter (https://openrouter.ai/api/v1)
  - Polza.ai (https://api.polza.ai/v1)
  - Любой OpenAI-совместимый API

- ✅ **Переключение между провайдерами**
  - Через `LlmProvider__Type`: 0 = Ollama (локальная), 1 = API (стороннее)
  -无需 изменения кода — только конфигурация
  - Fallback на regex при недоступности LLM

- 📝 **Документация**
  - Создан файл фичи: `features/20260203-сторонние-llm-в-боте.md`
  - Обновлён CLAUDE.md с структурой документации
  - Создан коммит: db0e65c (планирование), 777a37d (реализация)
