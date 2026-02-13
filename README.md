# SugarStatistic API

ASP.NET Core 9.0 Web API для отслеживания показателей здоровья: уровня сахара в крови и артериального давления.

## Содержание

- [О приложении](#о-приложении)
- [История изменений](#история-изменений)
- [Telegram Bot](#telegram-bot)
- [Архитектура](#архитектура)
- [Технологический стек](#технологический-стек)
- [Структура проекта](#структура-проекта)
- [Локальная разработка](#локальная-разработка)
- [Работа с базами данных](#работа-с-базами-данных)
- [Docker деплоймент](#docker-деплоймент)
- [API Эндпоинты](#api-эндпоинты)
- [Мониторинг и телеметрия](#мониторинг-и-телеметрия)
- [Health Checks](#health-checks)
- [Рекомендации для продакшена](#рекомендации-для-продакшена)

---

## О приложении

SugarStatistic — это REST API для персонального отслеживания медицинских показателей:

- **Уровень сахара в крови** с возможностью указания времени измерения (до/после еды)
- **Артериальное давление** (систолическое и диастолическое)
- **JWT Bearer авторизация** для защищенного доступа к API

### Основные возможности

- JWT Bearer токен авторизация для защиты API
- Гибкая система токенов с возможностью добавления неограниченного количества клиентов
- Разграничение записей по пользователям через UserEmail
- Двойная поддержка баз данных: PostgreSQL (продакшн) и SQLite (разработка)
- Автоматические миграции базы данных при запуске
- OpenTelemetry телеметрия для мониторинга
- Health checks для проверки работоспособности
- Swagger документация API с интегрированной авторизацией

---

## История изменений

### Версия 2.0 (Февраль 2026) — Миграция на JWT Bearer и Multi-user архитектура

**Критические изменения в архитектуре:**

#### 1. Удалена система пользователей

**Что было удалено:**
- Таблица `User` в базе данных
- Модель `User.cs` и DTO `UserDto.cs`
- Сервисы `UserService.cs` и интерфейс `IUserService.cs`
- Контроллер `UserController.cs`
- Конфигурация `UserConfiguration.cs`
- Все связи между пользователями и измерениями

**Причина:** Упрощение архитектуры и переход к более гибкой системе токенов

#### 2. Внедрена JWT Bearer авторизация

**До (Cookie Authentication):**
```bash
# Регистрация
curl -X POST "/api/user/register?telegramId=123456&username=user@ex.com&password=pass"

# Вход с cookies
curl -X POST "/api/user/login?username=user@ex.com&password=pass" -c cookies.txt
curl -X GET "/api/sugarmeasurement/getbyuser" -b cookies.txt
```

**После (JWT Bearer Tokens):**
```bash
# Прямой доступ с токеном
curl -X GET "/api/SugarMeasurement/All" \
  -H "Authorization: Bearer your-token-here"
```

**Технические изменения:**
- Добавлен пакет `Microsoft.AspNetCore.Authentication.JwtBearer 9.0.11`
- Обновлен `Program.cs` для использования JWT Bearer схемы
- Настроен кастомный валидатор токенов
- Swagger UI включает кнопку авторизации

#### 3. Введена гибкая система токенов (Февраль 2026, обновлено)

**Проблема:** Жестко закодированные токены в коде требовали перекомпиляции при добавлении новых клиентов.

**Решение:** Динамическая система токенов через конфигурацию.

**appsettings.json:**
```json
{
  "ValidTokens": {
    "mobile-app": "token-for-mobile",
    "web-client": "token-for-web",
    "telegram-bot": "token-for-telegram",
    "user1": "token-for-user1",
    "user2": "token-for-user2"
    // Можно добавить любое количество токенов!
  }
}
```

**Преимущества:**
- ✅ Добавляйте токены без изменения кода
- ✅ Используйте переменные окружения в продакшене
- ✅ Логирование всех попыток авторизации
- ✅ Каждая запись имеет уникальный идентификатор

#### 4. Добавлено разграничение записей по пользователям

**Проблема:** После удаления таблицы User все записи были общими для всех.

**Решение:** Добавлено поле `UserEmail` в базовый класс `Measurement`.

**Изменения в моделях:**
```csharp
// Базовый класс Measurement
public class Measurement : Entity
{
    public DateTime DateTime { get; set; }
    public string? Description { get; set; }
    public string UserEmail { get; set; } = null!;  // ← НОВОЕ
}
```

**Новые endpoints:**
```bash
# Получить все измерения пользователя
GET /api/SugarMeasurement/ByUser/{userEmail}
GET /api/PressureMeasurement/ByUser/{userEmail}
```

**Миграции базы данных:**
- PostgreSQL: `20260201175913_AddUserEmail.cs`
- SQLite: `20260201180036_AddUserEmail.cs`

#### 5. Исправлен OpenTelemetry Collector

**Проблема:** Контейнер `otel-collector` перезапускался в цикле с ошибками:
```
Error: invalid configuration: service::pipelines::traces: references exporter "logging"
```

**Решение:** Обновлен `otel-collector-config.yaml`:
```yaml
exporters:
  debug:  # Заменили "logging" на "debug"
    verbosity: detailed

service:
  pipelines:
    traces:
      exporters: [debug]  # Только debug exporter
```

**Результат:** Контейнер работает стабильно, телеметрия корректно собирается.

---

### Сравнение версий

| Аспект | Версия 1.x | Версия 2.0 |
|--------|-----------|-----------|
| **Аутентификация** | Cookie + Password | JWT Bearer Tokens |
| **Управление пользователями** | Таблица User | Токены в конфигурации |
| **Разграничение данных** | FK UserId | Поле UserEmail |
| **Добавление клиента** | Регистрация | Добавить токен в config |
| **Мульти-тенантность** | Через userId | Через UserEmail |
| **Миграции** | RemoveUserAndUserId | + AddUserEmail |

### Миграция с версии 1.x на 2.0

**Шаг 1: Обновите конфигурацию**
```json
{
  "ValidTokens": {
    "mobile-app": "сгенерируйте-новый-токен",
    "web-client": "сгенерируйте-новый-токен"
  }
}
```

**Шаг 2: Примените миграции**
```bash
# PostgreSQL
dotnet ef database update --project ../SugarStatistic.Migration

# SQLite
dotnet ef database update --project ../SugarStatistic.Migration.Sqlite
```

**Шаг 3: Обновите клиенты**
- Замените login/password на Bearer токен
- Добавляйте `UserEmail` при создании измерений
- Используйте `/ByUser/{email}` для фильтрации

**Шаг 4: Пересоберите Docker образы**
```bash
cd src
docker build -t sugarstat:0.0.1 -f SugarStatistic.Api/Dockerfile .
docker build -t sugarstat-migrator:0.0.1 -f SugarStatistic.Migrator/Dockerfile .
```

---

## Telegram Bot

### Обзор

SugarStatistic Telegram Bot — это интеллектуальный бот для отслеживания медицинских показателей через Telegram с использованием **LLM (Large Language Model)** для понимания естественного языка.

### Основные возможности

- ✅ **NLP парсинг** через Ollama + Qwen2.5 (3B параметра)
- ✅ **Поддержка естественного языка** — "сахар 5.6 утром", "давление 120/80 в обед"
- ✅ **Извлечение времени суток** — утро (8:00), обед (13:00), вечер (19:00), ночь (23:00)
- ✅ **Fallback regex парсер** для простых форматов
- ✅ **Регистрация пользователей** через email
- ✅ **Интеграция с SugarStatistic API** — автоматическое сохранение измерений

### Поддерживаемые форматы

| Тип | Примеры |
|-----|---------|
| Сахар | `5.6`, `сахар 7.2`, `glucose 8.1`, `утром сахар был 5.6` |
| Давление | `120/80`, `давление 130/85`, `pressure 140/90` |
| С пульсом | `120/80 пульс 72`, `давление 130/85 с пульсом 75` |
| С временем | `сахар ночью`, `вечером давление 120/80` |

### Команды бота

| Команда | Описание |
|---------|----------|
| `/start` | Приветствие и список команд |
| `/help` | Справка по форматам |
| `/register <email>` | Регистрация (связка Telegram с email) |

### Архитектура бота

```
┌─────────────────────────────────────────────────────────────┐
│                    Telegram Bot                             │
│                  (172.18.0.6:Polling)                       │
└─────────────────────────────────────────────────────────────┘
                              │
        ┌─────────────────┴────────────────────┐
        │                                        │
        ▼                                        ▼
┌──────────────────┐                  ┌──────────────────────┐
│  LLM Parser       │                  │  Fallback Parser    │
│  (Ollama)         │                  │  (Regex)            │
│  qwen2.5:3b       │                  │                      │
└──────────────────┘                  └──────────────────────┘
        │                                        │
        └─────────────────┬────────────────────┘
                          ▼
                ┌─────────────────────┐
                │  SugarStatistic API │
                │  (172.18.0.3:8080)   │
                └─────────────────────┘
```

### Ollama LLM сервис

- **Контейнер**: `sugarstat-ollama` (172.18.0.7:11434)
- **Модель**: qwen2.5:3b-instruct-q4_K_M (1.9 GB)
- **Локальная инференция** — данные не покидают сервер
- **JSON mode** — структурированный вывод данных

### Выбор LLM провайдера

Бот поддерживает два режима работы LLM парсера:

| Режим | Тип | Описание | Преимущества |
|-------|-----|----------|--------------|
| **Ollama** | Локальный (Type=0) | Локальная модель на CPU | Бесплатно, приватно |
| **API** | Внешний (Type=1) | OpenAI-совместимые API | Быстро, GPU ускорение |

#### Настройка через docker-compose.yml

```yaml
telegram-bot:
  environment:
    # 0 = Ollama (локальная), 1 = API (стороннее)
    LlmProvider__Type: "0"

    # Для Ollama (Type = 0):
    LlmProvider__Ollama__Url: "http://172.18.0.7:11434"
    LlmProvider__Ollama__Model: "qwen2.5:3b-instruct-q4_K_M"

    # Для сторонних API (Type = 1) — раскомментируйте:
    # LlmProvider__Type: "1"
    # LlmProvider__Api__BaseUrl: "https://api.polza.ai/v1"
    # LlmProvider__Api__ApiKey: "${POLZA_API_KEY}"
    # LlmProvider__Api__Model: "openai/gpt-4o-mini"
```

#### Поддерживаемые API провайдеры

**1. Polza.ai (агрегатор)**
```json
{
  "LlmProvider": {
    "Type": 1,
    "Api": {
      "BaseUrl": "https://api.polza.ai/v1",
      "Model": "openai/gpt-4o-mini"
    }
  }
}
```

**2. OpenRouter**
```json
{
  "LlmProvider": {
    "Type": 1,
    "Api": {
      "BaseUrl": "https://openrouter.ai/api/v1",
      "Model": "anthropic/claude-3.5-haiku"
    }
  }
}
```

**3. OpenAI**
```json
{
  "LlmProvider": {
    "Type": 1,
    "Api": {
      "BaseUrl": "https://api.openai.com/v1",
      "Model": "gpt-4o-mini"
    }
  }
}
```

#### Переключение между провайдерами

无需 изменения кода — просто измените `LlmProvider__Type` и перезапустите контейнер:

```bash
# Переключиться на внешний API
# Измените LlmProvider__Type: "1" в docker-compose.yml
docker-compose restart telegram-bot
```

### Запуск бота

```bash
cd deploy
docker-compose up -d telegram-bot ollama

# Логи бота
docker-compose logs -f telegram-bot

# Логи Ollama
docker-compose logs -f ollama
```

### Структура проекта бота

```
SugarStatistic.TelegramBot/
├── Configuration/          # BotSettings, OllamaOptions, LlmParserOptions
├── Infrastructure/         # TelegramBotContext (SQLite)
│   └── Api/               # Refit API клиент, DTO
├── Models/                 # TelegramUser, TelegramChat
├── Services/               # BotService, BotBackgroundService
│   └── Llm/               # LlmParserService, OllamaClient, FallbackMeasurementParser
├── Program.cs
├── Dockerfile
├── MEMORY.md              # Детальная документация бота
└── README.md
```

### Документация

Подробная документация бота:
- `src/SugarStatistic.TelegramBot/README.md` — основной README бота
- `src/SugarStatistic.TelegramBot/MEMORY.md` — детальное описание и план развития
- `src/SugarStatistic.TelegramBot/DOCKER.md` — руководство по Docker деплою

---

## Архитектура

Проект следует принципам **Clean Architecture** с чётким разделением слоёв:

```
┌─────────────────────────────────────────────────────────────┐
│                      Presentation Layer                     │
│                   (SugarStatistic.Api)                       │
│                Controllers, DTO mapping, DI                 │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                       Business Layer                        │
│                   (SugarStatistic.Core)                     │
│              Services, Business Logic, Profiles             │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                      Data Access Layer                      │
│                   (SugarStatistic.Data)                     │
│              DbContext, Entities, Repositories             │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                       Domain Layer                          │
│                  (SugarStatistic.Models)                    │
│            Entities, DTOs, Interfaces, Enums               │
└─────────────────────────────────────────────────────────────┘
```

### Поток данных

```
HTTP Request → Controller → Service → DbContext → Database
                  │           │
                  ▼           ▼
               AutoMapper  Business Logic
                  │           │
                  └─────┬─────┘
                        ▼
                   HTTP Response
```

---

## Технологический стек

### Core Framework
- **.NET 9.0** — последняя версия платформы Microsoft
- **ASP.NET Core Web API** — REST API фреймворк
- **Entity Framework Core 9.0.11** — ORM для работы с БД

### Базы данных
- **PostgreSQL** (Npgsql 9.0.11) — основная БД для продакшена
- **SQLite** (Microsoft.EntityFrameworkCore.Sqlite 9.0.11) — для локальной разработки

### Безопасность и аутентификация
- **JWT Bearer Authentication** — авторизация на основе Bearer токенов (Microsoft.AspNetCore.Authentication.JwtBearer 9.0.11)
- **ASP.NET Core Authorization** — управление доступом с атрибутами [Authorize]

### API Documentation
- **Swashbuckle.AspNetCore 8.1.4** — генерация Swagger/OpenAPI документации

### Объектное отображение
- **AutoMapper 14.0.0** — маппинг сущностей на DTO

### Observability (Мониторинг и телеметрия)
- **OpenTelemetry 1.11.1** — стандарт телеметрии
  - `OpenTelemetry.Extensions.Hosting` — хостинг для .NET
  - `OpenTelemetry.Instrumentation.AspNetCore` — instrumentation для ASP.NET Core
  - `OpenTelemetry.Instrumentation.Http` — instrumentation для HTTP клиентов
  - `OpenTelemetry.Instrumentation.Runtime` — instrumentation для .NET runtime
  - `OpenTelemetry.Exporter.OpenTelemetryProtocol` — OTLP экспортёр
  - `OpenTelemetry.Exporter.Console` — консольный экспортёр (для отладки)

### Health Checks
- **Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore 9.0.11** — проверки здоровья БД

### Containerization
- **Docker** — контейнеризация приложения
- **docker-compose** — оркестрация контейнеров

---

## Структура проекта

```
SugarStatistic/
├── src/
│   ├── SugarStatistic.Models/          # Domain Layer
│   │   ├── Models/                      # Сущности (Entity, User, SugarMeasurement, etc.)
│   │   ├── DTOs/                        # Data Transfer Objects
│   │   ├── Interfaces/                  # Интерфейсы сервисов и сущностей
│   │   └── Enums/                       # Перечисления
│   │
│   ├── SugarStatistic.Data/             # Data Access Layer
│   │   ├── SugarStatisticContext.cs     # PostgreSQL DbContext
│   │   ├── SugarStatisticSqliteContext.cs # SQLite DbContext
│   │   ├── SugarStatisticContextBase.cs # Базовый класс для контекстов
│   │   ├── ISugarStatisticContext.cs    # Интерфейс контекста
│   │   ├── Configurations/              # EF Core конфигурации сущностей
│   │   └── DatabaseInitializer.cs       # Инициализация БД при старте
│   │
│   ├── SugarStatistic.Core/             # Business Layer
│   │   ├── Services/                    # Бизнес-логика
│   │   │   ├── SugarMeasurementService.cs
│   │   │   └── PressureMeasurementService.cs
│   │   └── Profiles/                    # AutoMapper профили
│   │
│   ├── SugarStatistic.Migration/        # Миграции PostgreSQL
│   │   └── Migrations/                  # EF Core миграции для PostgreSQL
│   │
│   ├── SugarStatistic.Migration.Sqlite/ # Миграции SQLite
│   │   └── Migrations/                  # EF Core миграции для SQLite
│   │
│   ├── SugarStatistic.Migrator/         # Console мигратор для Docker
│   │   └── Program.cs                   # Отдельное приложение для миграций
│   │
│   └── SugarStatistic.Api/               # Presentation Layer (Web API)
│       ├── Controllers/                 # API контроллеры
│       │   ├── SugarMeasurementController.cs
│       │   └── PressureMeasurementController.cs
│       ├── Extensions/                  # Расширения для DI
│       │   └── ServiceExtensions.cs
│       ├── Program.cs                   # Точка входа
│       ├── appsettings.json             # Конфигурация
│       ├── appsettings.Development.json # Dev-конфигурация
│       └── Dockerfile                   # Docker образ для API
│
├── deploy/
│   ├── docker-compose.yml               # Оркестрация сервисов
│   └── otel-collector-config.yaml       # Конфигурация OpenTelemetry Collector
│
└── SugarStatistic.sln                   # Solution файл
```

### Зависимости между проектами

```
SugarStatistic.Api
    ├─→ SugarStatistic.Core
    │       ├─→ SugarStatistic.Data
    │       │       ├─→ SugarStatistic.Models
    │       │       └─→ SugarStatistic.Migration (PostgreSQL)
    │       │       └─→ SugarStatistic.Migration.Sqlite (SQLite)
    │       └─→ SugarStatistic.Models
    └─→ SugarStatistic.Data
    └─→ SugarStatistic.Models
```

---

## Локальная разработка

### Требования

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (опционально)
- PostgreSQL 14+ (для продакшн режима)
- IDE: Visual Studio 2022 / Rider / VS Code

### Установка

1. **Клонирование репозитория**
   ```bash
   git clone <repository-url>
   cd SugarStatistic
   ```

2. **Восстановление зависимостей**
   ```bash
   cd src
   dotnet restore
   ```

3. **Настройка подключения к базе данных и API токенов**

   Отредактируйте `src/SugarStatistic.Api/appsettings.Development.json`:

   ```json
   {
     "UseSqlite": false,
     "ConnectionStrings": {
       "Postgres": "Server=localhost;Port=5432;User Id=postgres;Password=postgres;Database=sugarstatistic;"
     },
     "Sqlite": {
       "DbPath": "db/app.db"
     },
     "ValidTokens": {
       "mobile-app": "your-mobile-app-token-here",
       "web-client": "your-web-client-token-here",
       "telegram-bot": "your-telegram-bot-token-here",
       "user1": "token-for-user1",
       "user2": "token-for-user2"
     }
   }
   ```

   - **ValidTokens** - словарь валидных API токенов
     - Ключ (слева) - описание/имя токена (для удобства)
     - Значение (справа) - сам токен
   - Вы можете добавить **любое количество токенов** без изменения кода
   - Для продакшена используйте длинные случайные токены (минимум 32 символа)

4. **Создание миграций** (при изменении моделей)

   Для PostgreSQL:
   ```bash
   cd src/SugarStatistic.Api
   dotnet ef migrations add MigrationName --context SugarStatisticContext --project ../SugarStatistic.Migration --startup-project .
   ```

   Для SQLite:
   ```bash
   dotnet ef migrations add MigrationName --context SugarStatisticSqliteContext --project ../SugarStatistic.Migration.Sqlite --startup-project . --output-dir Migrations
   ```

### Запуск приложения

#### Вариант 1: SQLite (для разработки)

1. Убедитесь, что в `appsettings.Development.json` установлено `"UseSqlite": true`
2. Запустите приложение:
   ```bash
   cd src/SugarStatistic.Api
   dotnet run
   ```
3. API будет доступен на `http://localhost:5000`
4. Swagger UI: `http://localhost:5000` (корневой URL)

#### Вариант 2: PostgreSQL (как в продакшене)

1. Запустите PostgreSQL локально или через Docker:
   ```bash
   docker run -d --name sugarstat-dev-db \
     -e POSTGRES_DB=sugarstatistic \
     -e POSTGRES_USER=postgres \
     -e POSTGRES_PASSWORD=postgres \
     -p 5432:5432 \
     postgres:latest
   ```

2. Убедитесь, что в `appsettings.Development.json` установлено `"UseSqlite": false`

3. Запустите приложение:
   ```bash
   cd src/SugarStatistic.Api
   dotnet run
   ```

### Отладка

#### Использование Rider / Visual Studio

1. Откройте `SugarStatistic.sln`
2. Установите `SugarStatistic.Api` как Startup Project
3. Нажмите F5 или "Debug → Start Debugging"

#### Точки останова

- Устанавливайте breakpoints в:
  - `Controllers/` — для отладки HTTP запросов
  - `Services/` — для отладки бизнес-логики
  - `Program.cs` — для отладки startup логики

#### Логирование

Приложение использует встроенный ILogger. Для вывода логов в консоль в Development режиме:

```csharp
// В коде
_logger.LogInformation("Database initialized successfully");
```

Логи автоматически появляются в Output консоли IDE.

### Тестирование API

#### Через Swagger UI

Откройте `http://localhost:5000` в браузере и используйте Swagger UI с кнопкой "Authorize".

#### Через curl

**Проверка здоровья API:**
```bash
curl http://localhost:5000/health
```

**Получение всех измерений сахара (с JWT токеном):**
```bash
curl -X GET "http://localhost:5000/api/SugarMeasurement/All" \
  -H "Authorization: Bearer your-mobile-app-token-here"
```

**Получение измерений конкретного пользователя:**
```bash
curl -X GET "http://localhost:5000/api/SugarMeasurement/ByUser/user@example.com" \
  -H "Authorization: Bearer your-mobile-app-token-here"
```

**Создание измерения сахара:**
```bash
curl -X POST "http://localhost:5000/api/SugarMeasurement/Create" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer your-mobile-app-token-here" \
  -d '{
    "value": 5.5,
    "dateTime": "2024-01-31T12:00:00Z",
    "userEmail": "user@example.com",
    "timesAfterEating": 2
  }'
```

**Создание измерения давления:**
```bash
curl -X POST "http://localhost:5000/api/PressureMeasurement/Create" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer your-mobile-app-token-here" \
  -d '{
    "upperPressure": 120,
    "lowerPressure": 80,
    "dateTime": "2024-01-31T12:00:00Z",
    "userEmail": "user@example.com"
  }'
```

---

## Работа с базами данных

### Переключение между PostgreSQL и SQLite

Переключение осуществляется через настройку `UseSqlite` в конфигурации:

```json
{
  "UseSqlite": false  // false = PostgreSQL, true = SQLite
}
```

### Инициализация базы данных

База данных инициализируется автоматически при запуске приложения в `Program.cs`:

```csharp
await context.Database.MigrateAsync();
```

Это применяет все незанесённые миграции.

### Структура базы данных

**Таблицы:**
- `SugarMeasurements` — измерения уровня сахара
- `PressureMeasurements` — измерения артериального давления
- `__EFMigrationsHistory` — история применённых миграций

**SugarMeasurement:**
```sql
Column          | Type                        | Nullable | Default
----------------|----------------------------|----------|------------------
Id              | integer (auto-increment)    | NO       |
Value           | double precision            | NO       |
TimesAfterEating| integer                     | YES      |
DateTime        | timestamp with time zone     | NO       |
Description     | text                        | YES      |
UserEmail       | character varying(256)      | NO       | ''::character varying
IsDeleted       | boolean                     | NO       | false
LastUpdate      | timestamp with time zone     | NO       |
```

**PressureMeasurement:**
```sql
Column          | Type                        | Nullable | Default
----------------|----------------------------|----------|------------------
Id              | integer (auto-increment)    | NO       |
UpperPressure   | integer                     | NO       |
LowerPressure   | integer                     | NO       |
DateTime        | timestamp with time zone     | NO       |
Description     | text                        | YES      |
UserEmail       | character varying(256)      | NO       | ''::character varying
IsDeleted       | boolean                     | NO       | false
LastUpdate      | timestamp with time zone     | NO       |
```

**Примечания:**
- `UserEmail` используется для разграничения записей между пользователями (версия 2.0+)
- Индексы: первичные ключи на `Id` для обеих таблиц
- Поддержка мягкого удаления через `IsDeleted` флаг

### Использование токенов

**Добавление нового токена:**

Просто добавьте запись в `appsettings.json`:

```json
{
  "ValidTokens": {
    "existing-token": "keep-existing",
    "new-user": "new-secure-token-here"  // ← Новый токен
  }
}
```

После перезапуска приложения новый токен сразу начнет работать!

**Примеры использования разных токенов:**

```bash
# Токен мобильного приложения
export MOBILE_TOKEN="mobile-app-token-abc123"
curl -H "Authorization: Bearer $MOBILE_TOKEN" \
  http://localhost:8085/api/SugarMeasurement/All

# Токен web клиента
export WEB_TOKEN="web-client-token-xyz789"
curl -H "Authorization: Bearer $WEB_TOKEN" \
  http://localhost:8085/api/PressureMeasurement/All

# Токен Telegram бота
export BOT_TOKEN="telegram-bot-token-def456"
curl -H "Authorization: Bearer $BOT_TOKEN" \
  http://localhost:8085/api/SugarMeasurement/Create \
  -d '{"value":6.0,"dateTime":"2024-02-01T12:00:00Z","userEmail":"bot-user@example.com"}'
```

**Генерация безопасных токенов:**

```bash
# Используя OpenSSL
openssl rand -base64 32

# Используя Python
python3 -c "import secrets; print(secrets.token_urlsafe(32))"

# Используя /dev/urandom (Linux/Mac)
cat /dev/urandom | tr -dc 'a-zA-Z0-9' | fold -w 32 | head -n 1
```

### Создание новых миграций

При изменении моделей:

1. Добавьте/измените сущность в `SugarStatistic.Models/Models/`
2. Обновите конфигурацию в `SugarStatistic.Data/Configurations/` (если нужно)
3. Создайте миграцию:

```bash
# PostgreSQL
dotnet ef migrations add AddNewField --context SugarStatisticContext \
  --project ../SugarStatistic.Migration --startup-project .

# SQLite
dotnet ef migrations add AddNewField --context SugarStatisticSqliteContext \
  --project ../SugarStatistic.Migration.Sqlite --startup-project . --output-dir Migrations
```

---

## Docker деплоймент

### Структура docker-compose

Проект включает 4 сервиса:

1. **postgres** — база данных PostgreSQL
2. **otel-collector** — сбор телеметрии
3. **migrator** — применение миграций (одноразовый контейнер)
4. **sugarstat** — основное API приложение

### Сборка образов

```bash
# Сборка API
cd src
docker build -t jenausmax/sugarstat:0.0.1 -f SugarStatistic.Api/Dockerfile .

# Сборка мигратора
docker build -t jenausmax/sugarstat-migrator:0.0.1 -f SugarStatistic.Migrator/Dockerfile .
```

### Запуск через docker-compose

```bash
cd deploy
docker-compose up -d
```

### Проверка статуса

```bash
docker-compose ps
docker-compose logs sugarstat-app
```

### Остановка

```bash
docker-compose down
```

### Полная очистка (включая volumes)

```bash
docker-compose down -v
rm -rf ~/docker-volumes/postgres
```

---

## История изменений

### Версия 2.0 (Февраль 2026) — Миграция на JWT Bearer авторизацию

**Критические изменения:**

1. **Удалена система пользователей**
   - Удалены таблица `User` и все связанные сущности
   - Удалены контроллеры, сервисы и DTO для работы с пользователями
   - Удалена колонка `UserId` из таблиц измерений

2. **Внедрена JWT Bearer авторизация**
   - Все API endpoints теперь требуют JWT Bearer токен
   - Токены настраиваются в `appsettings.json` в секциях `ApiKeys` и `JwtSettings`
   - Каждый клиент (Mobile, Web, Telegram) использует свой уникальный токен

3. **Изменения в структуре проекта**
   - Добавлен пакет `Microsoft.AspNetCore.Authentication.JwtBearer`
   - Обновлен `Program.cs` для использования JWT вместо Cookie authentication
   - Swagger UI теперь включает кнопку авторизации

**Миграция с версии 1.x:**

Если вы обновляетесь с предыдущей версии:
1. Создайте и примените миграцию `RemoveUserAndUserId`
2. Обновите `appsettings.json` с секциями `ApiKeys` и `JwtSettings`
3. Обновите клиенты для использования JWT Bearer токенов вместо cookie
4. Пересоберите Docker образы

**Пример конфигурации токенов:**

```json
{
  "ApiKeys": {
    "MobileApp": "your-secure-mobile-token-here",
    "WebClient": "your-secure-web-token-here",
    "TelegramBot": "your-secure-telegram-token-here"
  },
  "JwtSettings": {
    "SecretKey": "your-256-bit-secret-key-for-jwt-validation-minimum-length",
    "Issuer": "SugarStatisticAPI",
    "Audience": "SugarStatisticClients"
  }
}
```

**Использование API:**

```bash
# Раньше (Cookie):
curl -X POST "http://localhost:5000/api/user/login?username=user@ex.com&password=pass" -c cookies.txt
curl -X GET "http://localhost:5000/api/sugarmeasurement/getbyuser" -b cookies.txt

# Теперь (JWT):
curl -X GET "http://localhost:5000/api/SugarMeasurement/All" \
  -H "Authorization: Bearer your-secure-mobile-token-here"
```

---

## API Эндпоинты

### Базовый URL: `http://localhost:8085` (Docker) или `http://localhost:5000` (локально)

### Аутентификация

Все эндпоинты требуют JWT Bearer токен в заголовке `Authorization`:

```http
Authorization: Bearer your-token-here
```

**Health Check эндпоинты не требуют авторизации:**
- `/health` — общий статус
- `/health/ready` — готовность
- `/health/live` — жизнеспособность

### Sugar Measurements

#### Получить все измерения сахара
```http
GET /api/SugarMeasurement/All
Authorization: Bearer {token}
```

#### Создать измерение сахара
```http
POST /api/SugarMeasurement/Create
Content-Type: application/json
Authorization: Bearer {token}

{
  "value": 5.5,
  "dateTime": "2024-01-31T12:00:00Z",
  "description": "После обеда",
  "timesAfterEating": 2
}
```

**Параметры:**
- `value` — уровень сахара в ммоль/л (обязательный)
- `dateTime` — дата и время измерения в ISO 8601 (обязательный)
- `description` — текстовое описание (опциональный)
- `timesAfterEating` — время после еды: `0` (не указано), `1` (до еды), `2` (через 1 час), `3` (через 2 часа) (опциональный)

#### Статистика сахара

**Получить общую статистику за всё время:**
```http
GET /api/SugarMeasurement/statistics/overall?userEmail=user@example.com
Authorization: Bearer {token}
```

**Response:**
```json
{
  "average": 6.27,
  "min": 5.5,
  "max": 7.1,
  "count": 3,
  "byTimeAfterEating": [
    { "time": 0, "average": 5.5, "count": 1 },
    { "time": 1, "average": 6.2, "count": 1 },
    { "time": 2, "average": 7.1, "count": 1 }
  ]
}
```

**Получить статистику за период:**
```http
GET /api/SugarMeasurement/statistics/average?userEmail=user@example.com&startDate=2026-01-01T00:00:00Z&endDate=2026-01-31T23:59:59Z
Authorization: Bearer {token}
```

**Query параметры:**
- `userEmail` (обязательный) — email пользователя
- `startDate` (опциональный) — начало периода
- `endDate` (опциональный) — конец периода
- `timesAfterEating` (опциональный) — фильтр по времени после еды (0, 1, 2, 3)

**Response:**
```json
{
  "average": 5.85,
  "min": 5.5,
  "max": 6.2,
  "count": 2,
  "period": {
    "start": "2026-01-01T00:00:00Z",
    "end": "2026-01-31T23:59:59Z"
  }
}
```

### Pressure Measurements

#### Получить все измерения давления
```http
GET /api/PressureMeasurement/All
Authorization: Bearer {token}
```

#### Создать измерение давления
```http
POST /api/PressureMeasurement/Create
Content-Type: application/json
Authorization: Bearer {token}

{
  "upperPressure": 120,
  "lowerPressure": 80,
  "dateTime": "2024-01-31T12:00:00Z",
  "description": "Утреннее измерение"
}
```

**Параметры:**
- `upperPressure` — систолическое давление (обязательный)
- `lowerPressure` — диастолическое давление (обязательный)
- `dateTime` — дата и время измерения в ISO 8601 (обязательный)
- `description` — текстовое описание (опциональный)

### Использование Swagger UI

1. Откройте Swagger UI: `http://localhost:8085` (Docker) или `http://localhost:5000` (локально)
2. Нажмите кнопку **"Authorize"** (замок 🔒)
3. Введите токен в формате: `Bearer your-token-here`
4. Нажмите **"Authorize"** и затем **"Close"**
5. Теперь все запросы будут содержать заголовок авторизации

---

## Мониторинг и телеметрия

### OpenTelemetry

Приложение автоматически отправляет телеметрию в OpenTelemetry Collector:

**Телеметрические данные:**
- **Traces** — распределённые трассировки запросов
- **Metrics** — метрики производительности
- **Logs** — логи приложения

### Конфигурация телеметрии

В `appsettings.json`:

```json
{
  "Telemetry": {
    "Enabled": true,
    "ServiceName": "sugar-statistic-api",
    "ServiceVersion": "1.0.0",
    "OtlpEndpoint": "http://localhost:4317",
    "ConsoleExporterEnabled": true
  }
}
```

- `Enabled` — включить/выключить телеметрию
- `ServiceName` — имя сервиса для отображения в APM
- `OtlpEndpoint` — endpoint OpenTelemetry Collector
- `ConsoleExporterEnabled` — выводить трассировки в консоль (для отладки)

### Инструментированные компоненты

- ASP.NET Core HTTP requests/responses
- HTTP Client (исходящие запросы)
- Entity Framework Core запросы к БД
- .NET Runtime метрики

### Просмотр телеметрии

Для визуализации используйте:
- **Jaeger** — для трассировок
- **Prometheus + Grafana** — для метрик
- **Grafana Tempo** — альтернатива Jaeger

---

## Health Checks

### Эндпоинты здоровья

Приложение предоставляет три health check эндпоинта:

#### `/health` — Общий статус здоровья
```bash
curl http://localhost:8085/health
# Response: Healthy
```

#### `/health/ready` — Готовность к работе
```bash
curl http://localhost:8085/health/ready
# Response: Healthy
```

#### `/health/live` — Жизнеспособность (Liveness)
```bash
curl http://localhost:8085/health/live
# Response: Healthy
```

### Что проверяется

Health checks проверяют:
- Подключение к базе данных (DbContext)
- Наличие применённых миграций
- Отсутствие pending миграций

### Возможные статусы

- **Healthy** — все системы работают нормально
- **Degraded** — система работает, но есть проблемы (например, есть pending миграции)
- **Unhealthy** — критические ошибки (например, нет подключения к БД)

---

## Рекомендации для продакшена

### Безопасность

1. **API Токены**
   - Никогда не коммитьте реальные токены в репозиторий
   - Используйте сильные случайные токены (минимум 32 символа)
   - Храните токены в Secrets (Docker Swarm, Kubernetes, Azure Key Vault, etc.)
   - Вы можете добавить **любое количество токенов** в секцию `ValidTokens`
   - Пример docker-compose с secrets:
     ```yaml
     services:
       sugarstat:
         environment:
           ConnectionStrings__Postgres: ${POSTGRES_CONNECTION_STRING}
           ValidTokens__mobile-app: ${MOBILE_APP_TOKEN}
           ValidTokens__web-client: ${WEB_CLIENT_TOKEN}
           ValidTokens__telegram-bot: ${TELEGRAM_BOT_TOKEN}
           ValidTokens__user1: ${USER1_TOKEN}
           ValidTokens__user2: ${USER2_TOKEN}
     ```

2. **Генерация токенов**
   - Используйте криптографически надежный генератор случайных чисел
   - Пример генерации токена в bash:
     ```bash
     openssl rand -base64 32
     ```
   - Или используя Python:
     ```python
     import secrets
     token = secrets.token_urlsafe(32)
     print(token)
     ```

3. **Переменные окружения**
   - Используйте переменные окружения для конфигурации
   - Каждому пользователю/клиенту можно назначить свой токен
   - Регулярно ротируйте токены в продакшене

2. **HTTPS**
   - В продакшене обязательно используйте HTTPS
   - Настройте reverse proxy (nginx/traefik) с SSL:
     ```nginx
     server {
         listen 443 ssl;
         server_name api.example.com;
         ssl_certificate /path/to/cert.pem;
         ssl_certificate_key /path/to/key.pem;

         location / {
             proxy_pass http://sugarstat:8080;
         }
     }
     ```

3. **CORS**
   - Настройте CORS для ограничения доменов:
     ```csharp
     builder.Services.AddCors(options =>
     {
         options.AddPolicy("AllowSpecific",
             policy => policy.WithOrigins("https://yourdomain.com")
                            .AllowAnyMethod()
                            .AllowAnyHeader());
     });
     ```

4. **Rate Limiting**
   - Добавьте rate limiting для защиты от DDoS:
     ```bash
     dotnet add package Microsoft.AspNetCore.RateLimiting
     ```

### Производительность

1. **Connection Pooling**
   - Настройте пул соединений с БД:
     ```json
     "ConnectionStrings": {
       "Postgres": "Server=...;Pooling=true;Minimum Pool Size=5;Maximum Pool Size=100;"
     }
     ```

2. **Response Caching**
   - Кэшируйте редко изменяемые данные:
     ```csharp
     [ResponseCache(Duration = 60)]
     public IActionResult GetMeasurements()
     ```

3. **Async/Await**
   - Все I/O операции должны быть асинхронными
   - Используйте `await` для всех запросов к БД

4. **Database Indexing**
   - Добавьте индексы на часто запрашиваемые поля:
     ```csharp
     builder.Entity<User>()
         .HasIndex(u => u.TelegramId)
         .IsUnique();
     ```

### Логирование и мониторинг

1. **Structured Logging**
   - Используйте Serilog для структурированного логирования:
     ```bash
     dotnet add package Serilog.AspNetCore
     ```

2. **Centralized Logging**
   - Отправляйте логи в ELK Stack или Loki:
     ```json
     {
       "Serilog": {
         "WriteTo": [
           {
             "Name": "Elasticsearch",
             "Args": { "nodeUris": "http://elasticsearch:9200" }
           }
         ]
       }
     }
     ```

3. **APM**
   - Подключите Application Performance Monitoring:
     - Jaeger / Grafana Tempo (traces)
     - Prometheus + Grafana (metrics)
     - Sentry / Rollbar (errors)

### Деплоймент

1. **CI/CD Pipeline**
   - Настройте автоматическую сборку и тестирование:
     ```yaml
     # .github/workflows/build.yml
     name: Build
     on: [push]
     jobs:
       build:
         runs-on: ubuntu-latest
         steps:
           - uses: actions/checkout@v3
           - uses: actions/setup-dotnet@v3
           - run: dotnet test
           - run: docker build -t myapp:${{ github.sha }} .
     ```

2. **Kubernetes Deployment**
   - Пример deployment:
     ```yaml
     apiVersion: apps/v1
     kind: Deployment
     metadata:
       name: sugarstat
     spec:
       replicas: 3
       selector:
         matchLabels:
           app: sugarstat
       template:
         metadata:
           labels:
             app: sugarstat
         spec:
           containers:
           - name: sugarstat
             image: jenausmax/sugarstat:0.0.1
             ports:
             - containerPort: 8080
             livenessProbe:
               httpGet:
                 path: /health/live
                 port: 8080
             readinessProbe:
               httpGet:
                 path: /health/ready
                 port: 8080
     ```

3. **Blue-Green Deployment**
   - Используйте стратегию blue-green для бесшовного обновления
   - Kubernetes поддерживает это нативно

### Резервное копирование

1. **База данных**
   - Настройте регулярные бэкапы PostgreSQL:
     ```bash
     # Cron job для бэкапа
     0 2 * * * pg_dump -U postgres sugarstatistic > /backup/sugarstatistic_$(date +\%Y\%m\%d).sql
     ```

2. **Восстановление**
   - Тестируйте восстановление из бэкапов регулярно

### Health Checks и Autoscaling

1. **Kubernetes Probes**
   ```yaml
   livenessProbe:
     httpGet:
       path: /health/live
       port: 8080
     initialDelaySeconds: 30
     periodSeconds: 10

   readinessProbe:
     httpGet:
       path: /health/ready
       port: 8080
     initialDelaySeconds: 5
     periodSeconds: 5
   ```

2. **Horizontal Pod Autoscaler**
   ```yaml
   apiVersion: autoscaling/v2
   kind: HorizontalPodAutoscaler
   metadata:
     name: sugarstat-hpa
   spec:
     scaleTargetRef:
       apiVersion: apps/v1
       kind: Deployment
       name: sugarstat
     minReplicas: 2
     maxReplicas: 10
     metrics:
     - type: Resource
       resource:
         name: cpu
         target:
           type: Utilization
           averageUtilization: 70
   ```

### Конфигурация окружений

Разделяйте конфигурацию для разных окружений:

```
appsettings.json              # Базовая конфигурация
appsettings.Development.json  # Локальная разработка
appsettings.Staging.json      # Тестовое окружение
appsettings.Production.json   # Продакшн
```

Пример Production конфигурации:

```json
{
  "UseSqlite": false,
  "ConnectionStrings": {
    "Postgres": "${POSTGRES_CONNECTION_STRING}"
  },
  "ValidTokens": {
    "mobile-app": "${MOBILE_APP_TOKEN}",
    "web-client": "${WEB_CLIENT_TOKEN}",
    "telegram-bot": "${TELEGRAM_BOT_TOKEN}",
    "admin": "${ADMIN_TOKEN}",
    "user1": "${USER1_TOKEN}",
    "user2": "${USER2_TOKEN}"
  },
  "Telemetry": {
    "Enabled": true,
    "OtlpEndpoint": "http://otel-collector:4317",
    "ConsoleExporterEnabled": false
  },
  "AllowedHosts": "*",
  "Kestrel": {
    "Limits": {
      "MaxConcurrentConnections": 100,
      "MaxConcurrentUpgradedConnections": 100,
      "MaxRequestBodySize": 10485760
    }
  }
}
```

---

## Лицензия

[Добавьте информацию о лицензии]

## Контакты

Для вопросов и предложений: [Ваши контактные данные]
