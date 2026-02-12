# CLAUDE.md

Этот файл содержит руководство для Claude Code (claude.ai/code) при работе с кодом этого репозитория.

## Персональная настройка AI-ассистента

**Имя:** Мартин

**Язык общения:** Русский

При работе с этим проектом AI-ассистент должен:
- Обращаться к пользователю на русском языке
- Писать все комментарии и объяснения на русском
- Использовать имя "Мартин" при представлении
- Сохранять дружелюбный и профессиональный тон общения

## Обзор проекта

SugarStatistic — это REST API для отслеживания персональных показателей здоровья (уровень сахара в крови и артериальное давление). Проект построен на ASP.NET Core 9.0 с соблюдением принципов Clean Architecture с четырьмя слоями: Presentation, Business, Data Access и Domain.

**Ключевая архитектурная особенность:** Версия 2.0 (февраль 2026) мигрировала от пользовательской аутентификации к JWT Bearer токенам с изоляцией данных на основе UserEmail. Таблицы User не существует — пользователи идентифицируются по адресу электронной почты в записях измерений.

## Основные команды разработки

### Сборка и запуск

```bash
# Собрать решение
cd src
dotnet build

# Запустить API локально (порт по умолчанию: 5000)
cd SugarStatistic.Api
dotnet run

# Запуск с PostgreSQL
# Сначала установите "UseSqlite": false в appsettings.Development.json
dotnet run

# Запуск с SQLite (для разработки)
# Установите "UseSqlite": true в appsettings.Development.json
dotnet run
```

### Миграции базы данных

```bash
cd src/SugarStatistic.Api

# Создать миграцию для PostgreSQL
dotnet ef migrations add MigrationName \
  --context SugarStatisticContext \
  --project ../SugarStatistic.Migration \
  --startup-project .

# Создать миграцию для SQLite
dotnet ef migrations add MigrationName \
  --context SugarStatisticSqliteContext \
  --project ../SugarStatistic.Migration.Sqlite \
  --startup-project . \
  --output-dir Migrations

# Применить миграции вручную (также происходит автоматически при запуске)
dotnet ef database update --project ../SugarStatistic.Migration
```

### Docker-деплоймент

```bash
# Собрать образы
cd src
docker build -t jenausmax/sugarstat:0.0.1 -f SugarStatistic.Api/Dockerfile .
docker build -t jenausmax/sugarstat-migrator:0.0.1 -f SugarStatistic.Migrator/Dockerfile .

# Запустить через docker-compose
cd deploy
docker-compose up -d

# Проверить логи
docker-compose logs -f sugarstat-app

# Остановить
docker-compose down

# Полностью очистить включая volumes
docker-compose down -v
```

### Тестирование

Тестовые проекты отсутствуют. Ручное тестирование через Swagger UI по адресу `http://localhost:5000` (локально) или `http://localhost:8085` (Docker).

## Архитектура

### Слои Clean Architecture

```
Presentation (SugarStatistic.Api)     → Контроллеры, аутентификация, Swagger
           ↓
Business (SugarStatistic.Core)       → Сервисы, профили AutoMapper
           ↓
Data Access (SugarStatistic.Data)     → DbContexts, конфигурации EF Core
           ↓
Domain (SugarStatistic.Models)        → Сущности, DTO, интерфейсы, перечисления
```

### Зависимости проектов

```
SugarStatistic.Api
    ├─→ SugarStatistic.Core
    │       ├─→ SugarStatistic.Data
    │       │       ├─→ SugarStatistic.Models
    │       │       ├─→ SugarStatistic.Migration (PostgreSQL)
    │       │       └─→ SugarStatistic.Migration.Sqlite (SQLite)
    │       └─→ SugarStatistic.Models
    └─→ SugarStatistic.Data
    └─→ SugarStatistic.Models
```

### Ключевые паттерны проектирования

1. **Базовый класс Entity** — Все сущности наследуются от `Entity` с полями `Id`, `IsDeleted`, `LastUpdate`
2. **Иерархия Measurement** — `Entity → Measurement → (SugarMeasurement | PressureMeasurement)`
3. **Поддержка двух баз данных** — PostgreSQL для продакшена, SQLite для разработки (переключение через конфиг `UseSqlite`)
4. **Паттерн Repository** — Через EF Core DbSets
5. **Паттерн DTO** — Отдельный слой DTO (C# records) с маппингом через AutoMapper
6. **Паттерн Service Layer** — Сервисы на основе интерфейсов с бизнес-логикой
7. **Интерфейсы в доменном слое** — Все сервисные интерфейсы хранятся в `SugarStatistic.Models/Interfaces/`, а реализации — в `SugarStatistic.Core/Services/`. Это луковая архитектура: доменный слой не зависит от бизнес-слоя.

## JWT Bearer аутентификация

**ВАЖНО:** Этот проект использует кастомную валидацию токенов, а НЕ стандартную JWT валидацию.

### Система токенов

- Токены хранятся в `appsettings.json` в секции `ValidTokens`
- Ключи — описательные имена (например, "mobile-app", "web-client")
- Значения — сами токены
- Можно добавить неограниченное количество токенов без изменения кода

```json
{
  "ValidTokens": {
    "mobile-app": "token-for-mobile",
    "web-client": "token-for-web",
    "telegram-bot": "token-for-telegram"
  }
}
```

### Как работает аутентификация

1. Клиент отправляет заголовок `Authorization: Bearer {token}`
2. Событие `OnMessageReceived` в `Program.cs` проверяет наличие токена в словаре `ValidTokens`
3. Если валиден, создаётся ClaimsPrincipal с claims: `token_name`, `token`
4. Попытки с невалидным токеном логируются (первые 10 символов)

### Добавление новых токенов

Просто добавьте в `appsettings.json` и перезапустите. Изменение кода не требуется.

## Изоляция данных пользователей

**КРИТИЧЕСКИ:** Таблицы User НЕ существует. Пользователи идентифицируются по полю `UserEmail` в измерениях.

- `Measurement.UserEmail` обязательно (not nullable, по умолчанию пустая строка)
- Используйте эндпоинты `/ByUser/{userEmail}` для фильтрации измерений по пользователю
- Нет внешних ключей — это сделано намеренно для гибкости

## Соглашения по коду

- **Язык:** Комментарии кода и XML-документация на русском
- **Именование:** PascalCase для всех публичных членов
- **Асинхронность:** Все I/O операции асинхронны с поддержкой `CancellationToken`
- **DTO:** C# `record` типы (неизменяемые), строго один record на файл
- **Сущности:** Мягкое удаление через флаг `IsDeleted`, автоматическое обновление `LastUpdate`
- **Using директивы:** Удаляйте неиспользуемые using директивы (настраивается через .editorconfig как error)
- **Форматирование:** Используйте `dotnet format` или `dotnet format --verify-no-changes` для проверки форматирования

### Организация моделей и DTO

**Правило:** Один файл — один record/class. Каждая модель, DTO или record хранится в отдельном файле. Имя файла совпадает с именем типа.

| Слой | Папка | Пример |
|------|-------|--------|
| Domain (DTO) | `SugarStatistic.Models/DTO/` | `DateRangeDto.cs`, `SugarTrendDto.cs` |
| Business (модели) | `SugarStatistic.Core/Models/` | `DualStatsResult.cs` |

**Исключение:** Если модель используется только внутри одного класса и не нужна снаружи, допустимо определить её внутри этого класса как `private record`.

## Паттерн Database Context

- Абстрактный базовый класс `SugarStatisticContextBase` содержит общую логику
- Две реализации: `SugarStatisticContext` (PostgreSQL) и `SugarStatisticSqliteContext` (SQLite)
- `SaveChangesAsync` автоматически обновляет timestamp `LastUpdate`
- Автоматическая миграция при запуске приложения через `context.Database.MigrateAsync()`

## Файлы конфигурации

- `appsettings.json` — Базовая конфигурация
- `appsettings.Development.json` — Переопределения для локальной разработки
- `"UseSqlite": true/false` — Переключение между SQLite (dev) и PostgreSQL (prod)
- Строки подключения: `ConnectionStrings:Postgres` и `Sqlite:DbPath`

## Health Checks

Три публичных эндпоинта (аутентификация не требуется):
- `/health` — Общее состояние
- `/health/ready` — Проверка готовности
- `/health/live` — Проверка жизнеспособности

## Телеметрия OpenTelemetry

Встроенная observability с OpenTelemetry:
- Автоматическое instrumentation для ASP.NET Core, HttpClient, EF Core
- OTLP экспортёр в OpenTelemetry Collector (по умолчанию: `http://otel-collector:4317`)
- Консольный экспортёр для отладки (`Telemetry__ConsoleExporterEnabled: true`)
- Конфигурация через секцию `Telemetry` в appsettings

См. `deploy/TELEMETRY.md` для детальной настройки телеметрии.

## Документация проекта

### Файловая структура документации

```
SugarStatistic/
├── features/              # 📋 Планируемые фичи (описания реализации)
│   └── YYYYMMDD-фича.md   #    Формат: YYYYMMDD-название-фичи.md
├── plans.md               # 📅 Планы развития проекта (roadmap)
├── README.md              # 📖 Основная документация API
├── CLAUDE.md              # 🤖 Этот файл (гайд для Claude Code)
└── src/SugarStatistic.TelegramBot/
    ├── MEMORY.md          # 🧠 Память бота (история, статус, TODO)
    ├── README.md          # 📖 Документация бота
    └── DOCKER.md          # 🐳 Docker гайд для бота
```

### Файлы документации

#### features/ — Планируемые фичи
Папка для хранения описаний будущих функций и возможностей.

- **Формат имени:** `YYYYMMDD-ключ-фичи-название-фичи.md` (строчные буквы, через дефис)
- **Содержимое:**
  - Описание фичи
  - Зачем это нужно (проблемы, преимущества)
  - Техническое решение
  - План реализации с этапами
  - Примеры конфигураций
  - Стоимости (если применимо)
  - Риски и митигация
- **Пример:** `20260203-SUG-1-сторонние-llm-в-боте.md`

#### plans.md — Планы развития
Roadmap проекта с краткосрочными, среднесрочными и долгосрочными планами.

- Разделён по приоритетам (Критический, Высокий, Средний)
- Формат: чеклисты с `[ ]` и `[x]`
- Обновляется при реализации новых фич

#### MEMORY.md — Память бота
Детальный файл для быстрого восстановления контекста разработки Telegram бота.

- Текущий статус и версия
- Что реализовано (✅)
- Текущие задачи (TODO)
- Архитектурные решения
- Конфигурация
- История изменений по датам

#### README.md — Основная документация
Полная документация API и проекта.

- Обзор приложения
- История изменений (версии)
- Архитектура
- Технологический стек
- Инструкции по разработке и деплою

### Работа с документацией

При добавлении новой фичи:
1. Создать файл `features/YYYYMMDD-название-фичи.md`
2. Описать фичу по шаблону
3. Обновить `plans.md` (добавить в соответствующий раздел)
4. После реализации — обновить `README.md` и `MEMORY.md`
5. Удалить или архивировать файл из `features/`

## Workflow разработки фич

**ПРАВИЛО:** Перед реализацией любой фичи обязательно создавай новую git ветку.

### Формат названия ветки

```
feature/SUG-[номер]-короткое-название
```

- **префикс:** `feature/SUG-`
- **номер:** номер фичи, начинается с 0, инкрементируется
- **название:** 2 слова через дефис, кратко описывающие суть

### Примеры веток

```
feature/SUG-0-external-llm
feature/SUG-1-user-auth
feature/SUG-2-metrics-export
feature/SUG-3-health-checks
```

### Процесс работы с фичей

```bash
# 1. Убедиться, что на develop ветке
git checkout develop
git pull

# 2. Создать новую ветку для фичи
git checkout -b feature/SUG-[номер]-краткое-название

# 3. Реализовать фичу (код, тесты, документация)
# ...

# 4. Закоммитить изменения
git add .
git commit -m "feat: Описание фичи"

# 5. Запушить ветку в remote
git push -u origin feature/SUG-[номер]-краткое-название

# 6. Создать Pull Request в GitHub/GitLab
#    Ветка: feature/SUG-[номер]-краткое-название → develop
#    После ревью — мерж через ПР
```

**ВАЖНО:** Фича-ветки мержатся в develop **только через Pull Request**!

### Текущий номер фичи

Последний использованный номер: **4** (версия сборки в заголовках)

Следующая фича будет иметь номер: **5**

## Важные замечания

1. **Нет тестов** — В кодовой базе нет тестовых проектов. Всё тестирование вручную через Swagger UI.
2. **Русская документация** — Комментарии кода, XML-доки и коммиты часто на русском.
3. **Смешанные версии .NET** — Models на .NET 8.0, остальное на .NET 9.0.
4. **Мягкое удаление** — Записи помечаются удалёнными через флаг `IsDeleted`, не удаляются физически.
5. **Автоматические миграции** — Миграции применяются при запуске приложения автоматически.
