# SugarStatistic API

ASP.NET Core 9.0 Web API для отслеживания показателей здоровья: уровня сахара в крови и артериального давления.

## Содержание

- [О приложении](#о-приложении)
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
- **Пользовательские аккаунты** с авторизацией через Telegram ID

### Основные возможности

- Многопользовательская система с привязкой к Telegram
- Двойная поддержка баз данных: PostgreSQL (продакшн) и SQLite (разработка)
- Автоматические миграции базы данных при запуске
- OpenTelemetry телеметрия для мониторинга
- Health checks для проверки работоспособности
- Swagger документация API

---

## Архитектура

Проект следует принципам **Clean Architecture** с чётким разделением слоёв:

```
┌─────────────────────────────────────────────────────────────┐
│                      Presentation Layer                     │
│                   (SugarStatisticWeb)                       │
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
- **Cookie Authentication** — авторизация на основе cookies
- **ASP.NET Core Authorization** — управление доступом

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
│   │   │   ├── UserService.cs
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
│   └── SugarStatisticWeb/               # Presentation Layer (Web API)
│       ├── Controllers/                 # API контроллеры
│       │   ├── UserController.cs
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
SugarStatisticWeb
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

3. **Настройка подключения к базе данных**

   Отредактируйте `src/SugarStatisticWeb/appsettings.Development.json`:

   ```json
   {
     "UseSqlite": false,
     "ConnectionStrings": {
       "Postgres": "Server=localhost;Port=5432;User Id=postgres;Password=postgres;Database=sugarstatistic;"
     },
     "Sqlite": {
       "DbPath": "db/app.db"
     }
   }
   ```

   - Для разработки установите `"UseSqlite": true` — база будет создана в файле
   - Для продакшн-тестирования установите `"UseSqlite": false` и используйте PostgreSQL

4. **Создание миграций** (при изменении моделей)

   Для PostgreSQL:
   ```bash
   cd src/SugarStatisticWeb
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
   cd src/SugarStatisticWeb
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
   cd src/SugarStatisticWeb
   dotnet run
   ```

### Отладка

#### Использование Rider / Visual Studio

1. Откройте `SugarStatistic.sln`
2. Установите `SugarStatisticWeb` как Startup Project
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

Откройте `http://localhost:5000` в браузере и используйте Swagger UI.

#### Через curl

**Регистрация пользователя:**
```bash
curl -X POST "http://localhost:5000/api/user/register?telegramId=123456&username=test@example.com&password=password123"
```

**Вход:**
```bash
curl -X POST "http://localhost:5000/api/user/login?username=test@example.com&password=password123" \
  -c cookies.txt
```

**Создание измерения сахара:**
```bash
curl -X POST "http://localhost:5000/api/sugarmeasurement/create" \
  -H "Content-Type: application/json" \
  -b cookies.txt \
  -d '{
    "sugarLevel": 5.5,
    "measurementTime": "2024-01-31T12:00:00Z",
    "afterEating": "AfterTwoHours"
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
- `Users` — пользователи системы
- `SugarMeasurements` — измерения уровня сахара
- `PressureMeasurements` — измерения артериального давления
- `__EFMigrationsHistory` — история применённых миграций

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
docker build -t jenausmax/sugarstat:0.0.1 -f SugarStatisticWeb/Dockerfile .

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

## API Эндпоинты

### Базовый URL: `http://localhost:8085` (Docker) или `http://localhost:5000` (локально)

### Authentication

Все эндпоинты (кроме регистрации) требуют аутентификации.

#### Регистрация пользователя
```http
POST /api/user/register?telegramId={telegramId}&username={email}&password={password}
```

#### Вход
```http
POST /api/user/login?username={email}&password={password}
```

### Users

#### Получить текущего пользователя
```http
GET /api/user/current
Authorization: Cookie (получается при логине)
```

### Sugar Measurements

#### Создать измерение сахара
```http
POST /api/sugarmeasurement/create
Content-Type: application/json
Authorization: Cookie

{
  "sugarLevel": 5.5,
  "measurementTime": "2024-01-31T12:00:00Z",
  "afterEating": "AfterTwoHours"
}
```

`afterEating` может быть: `Empty`, `BeforeMeal`, `AfterOneHour`, `AfterTwoHours`

#### Получить измерения пользователя
```http
GET /api/sugarmeasurement/getbyuser
Authorization: Cookie
```

#### Обновить измерение
```http
PUT /api/sugarmeasurement/update/{id}
Content-Type: application/json
Authorization: Cookie

{
  "sugarLevel": 6.0,
  "measurementTime": "2024-01-31T13:00:00Z",
  "afterEating": "AfterOneHour"
}
```

#### Удалить измерение
```http
DELETE /api/sugarmeasurement/delete/{id}
Authorization: Cookie
```

### Pressure Measurements

#### Создать измерение давления
```http
POST /api/pressuremeasurement/create
Content-Type: application/json
Authorization: Cookie

{
  "systolic": 120,
  "diastolic": 80,
  "measurementTime": "2024-01-31T12:00:00Z",
  "pulse": 72
}
```

#### Получить измерения пользователя
```http
GET /api/pressuremeasurement/getbyuser
Authorization: Cookie
```

#### Обновить измерение
```http
PUT /api/pressuremeasurement/update/{id}
Content-Type: application/json
Authorization: Cookie

{
  "systolic": 125,
  "diastolic": 85,
  "measurementTime": "2024-01-31T13:00:00Z",
  "pulse": 75
}
```

#### Удалить измерение
```http
DELETE /api/pressuremeasurement/delete/{id}
Authorization: Cookie
```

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

1. **Переменные окружения**
   - Никогда не коммитьте пароли в репозиторий
   - Используйте Secrets (Docker Swarm, Kubernetes) или Vault
   - Пример docker-compose с secrets:
     ```yaml
     services:
       sugarstat:
         environment:
           ConnectionStrings__Postgres: ${POSTGRES_CONNECTION_STRING}
     ```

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
