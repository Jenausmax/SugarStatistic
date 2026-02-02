# SugarStatistic API Client

Refit-based клиент для работы с SugarStatistic API.

## Структура

```
Infrastructure/Api/
├── ISugarStatisticApi.cs        # Refit интерфейс API
├── SugarMeasurementDto.cs       # DTO для измерений сахара
├── PressureMeasurementDto.cs    # DTO для измерений давления
├── SugarStatisticApiOptions.cs  # Настройки API
└── README.md                     # Этот файл
```

## Возможности

- ✅ Создание измерений сахара
- ✅ Создание измерений давления
- ✅ Получение измерений по email пользователя
- ✅ Автоматический Bearer токен авторизации
- ✅ Retry политика при временных ошибках (Polly)
- ✅ Настраиваемый таймаут
- ✅ Логирование retry попыток

## API Endpoints

### SugarMeasurement

| Метод | Endpoint | Описание |
|-------|----------|----------|
| POST | `/api/SugarMeasurement/Create` | Создать измерение сахара |
| GET | `/api/SugarMeasurement/ByUser/{userEmail}` | Получить все измерения пользователя |

### PressureMeasurement

| Метод | Endpoint | Описание |
|-------|----------|----------|
| POST | `/api/PressureMeasurement/Create` | Создать измерение давления |
| GET | `/api/PressureMeasurement/ByUser/{userEmail}` | Получить все измерения пользователя |

## Использование

### Регистрация в DI (Program.cs)

```csharp
builder.Services.Configure<SugarStatisticApiOptions>(
    builder.Configuration.GetSection(SugarStatisticApiOptions.SectionName)
);

builder.Services.AddRefitClient<ISugarStatisticApi>()
    .ConfigureHttpClient(client =>
    {
        client.BaseAddress = new Uri(apiSettings.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(apiSettings.TimeoutSeconds);
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiSettings.ApiToken}");
    })
    .AddPolicyHandler(GetRetryPolicy(apiSettings));
```

### Инъекция зависимости

```csharp
public class MyService
{
    private readonly ISugarStatisticApi _api;

    public MyService(ISugarStatisticApi api)
    {
        _api = api;
    }
}
```

### Примеры использования

#### Создание измерения сахара

```csharp
var measurement = new SugarMeasurementDto
{
    DateTime = DateTime.UtcNow,
    UserEmail = "user@example.com",
    Value = 5.6,
    TimesAfterEating = null // или 1 (After1Hour), 2 (After2Hours)
};

var result = await _api.CreateSugarMeasurementAsync(measurement);
// result.Id - ID созданного измерения
```

#### Создание измерения давления

```csharp
var measurement = new PressureMeasurementDto
{
    DateTime = DateTime.UtcNow,
    UserEmail = "user@example.com",
    UpperPressure = 120,
    LowerPressure = 80
};

var result = await _api.CreatePressureMeasurementAsync(measurement);
```

#### Получение измерений пользователя

```csharp
var sugarMeasurements = await _api.GetSugarMeasurementsByUserAsync("user@example.com");
var pressureMeasurements = await _api.GetPressureMeasurementsByUserAsync("user@example.com");
```

## Конфигурация

### appsettings.json

```json
{
  "SugarStatisticApi": {
    "BaseUrl": "http://localhost:5000",
    "ApiToken": "your-api-token-here",
    "TimeoutSeconds": 30,
    "RetryCount": 3,
    "RetryDelaySeconds": 2
  }
}
```

### Параметры

| Параметр | Описание | По умолчанию |
|----------|----------|---------------|
| `BaseUrl` | Базовый URL API | Обязательно |
| `ApiToken` | Токен авторизации | Обязательно |
| `TimeoutSeconds` | Таймаут запросов | 30 |
| `RetryCount` | Количество retry попыток | 3 |
| `RetryDelaySeconds` | Задержка между retry | 2 |

## Retry политика

Клиент автоматически повторяет запросы при:
- Временных сетевых ошибках
- 5xx статусах сервера
- 429 (Too Many Requests)

Стратегия: exponential backoff с фиксированной задержкой.

## Обработка ошибок

```csharp
try
{
    var result = await _api.CreateSugarMeasurementAsync(measurement);
}
catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
{
    // Неверный токен
}
catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.BadRequest)
{
    // Неверные данные
}
catch (HttpRequestException ex)
{
    // Ошибка сети (после всех retry попыток)
}
```

## DTO Модели

### SugarMeasurementDto

```csharp
public record SugarMeasurementDto
{
    DateTime DateTime { get; init; }        // Дата/время измерения
    string? Description { get; init; }      // Описание
    string UserEmail { get; init; }         // Email (обязательно)
    double Value { get; init; }             // Значение (ммоль/л)
    int? TimesAfterEating { get; init; }    // null, 1, 2
}
```

### PressureMeasurementDto

```csharp
public record PressureMeasurementDto
{
    DateTime DateTime { get; init; }         // Дата/время измерения
    string? Description { get; init; }       // Описание
    string UserEmail { get; init; }          // Email (обязательно)
    int UpperPressure { get; init; }         // Систолическое (верхнее)
    int LowerPressure { get; init; }         // Диастолическое (нижнее)
}
```

## Технологии

- **Refit 8.0.0** — Автоматическая генерация HTTP клиентов
- **Polly 8.5.0** — Retry политики
- **Microsoft.Extensions.Http.Polly 9.0.11** — Интеграция Polly с HttpClient

## TODO

- [ ] Добавить кэширование (IMemoryCache)
- [ ] Добавить Circuit Breaker (Polly)
- [ ] Логирование всех запросов/ответов
- [ ] Метрики (телеметрия)
