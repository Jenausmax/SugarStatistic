# Статистика давления (Pressure Statistics)

**Номер фичи:** SUG-2
**Дата создания:** 7 февраля 2026
**Статус:** В планe

## Описание фичи

Добавить эндпоинты статистики для измерений артериального давления, аналогично существующей статистике для уровня сахара. Это позволит пользователям получать аналитическую информацию о своих показателях давления: средние значения, минимумы/максимумы, статистику за период.

## Зачем это нужно

**Проблема:**
- В настоящее время для давления доступны только базовые CRUD операции (создание, чтение)
- Пользователи не могут получить агрегированную информацию о своих измерениях
- Отсутствует возможность анализа трендов давления

**Преимущества:**
- Быстрая оценка общего состояния здоровья по давлению
- Выявление паттернов (например, утренние повышения давления)
- Возможность отслеживания эффективности лечения
- Единообразие API между сахаром и давлением

## Техническое решение

Фича реализует статистические эндпоинты для давления по аналогии с сахаром:

### 1. Новые DTO (`PressureStatisticsDto.cs`)

```csharp
// Average/Min/Max/Count для давления
public record PressureStatisticsOverallDto(
    double AverageSystolic,
    double MinSystolic,
    double MaxSystolic,
    double AverageDiastolic,
    double MinDiastolic,
    double MaxDiastolic,
    int Count
);

// Статистика за период с фильтрацией
public record PressureStatisticsPeriodDto(
    double AverageSystolic,
    double MinSystolic,
    double MaxSystolic,
    double AverageDiastolic,
    double MinDiastolic,
    double MaxDiastolic,
    int Count,
    DateRangeDto? Period
);
```

### 2. Интерфейс сервиса (`IPressureStatisticsService.cs`)

```csharp
public interface IPressureStatisticsService
{
    Task<PressureStatisticsOverallDto> GetOverallStatisticsAsync(
        string userEmail,
        CancellationToken cancellationToken);

    Task<PressureStatisticsPeriodDto> GetPeriodStatisticsAsync(
        string userEmail,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken cancellationToken);
}
```

### 3. Реализация сервиса (`PressureStatisticsService.cs`)

- Вычисление средних значений systolic/diastolic
- Поиск минимумов и максимумов
- Фильтрация по периоду дат
- Подсчёт количества измерений

### 4. Новые эндпоинты в `PressureMeasurementController`

```
GET /api/PressureMeasurement/statistics/overall?userEmail={email}
GET /api/PressureMeasurement/statistics/average?userEmail={email}&startDate={}&endDate={}
```

### 5. Регистрация в DI

Добавить в `ServiceExtensions.AddServices()`:
```csharp
services.AddScoped<IPressureStatisticsService, PressureStatisticsService>();
```

## План реализации

### Этап 1: DTO слой
- [ ] Создать `PressureStatisticsDto.cs` в `SugarStatistic.Models/DTO/`
- [ ] Добавить record `PressureStatisticsOverallDto`
- [ ] Добавить record `PressureStatisticsPeriodDto`
- [ ] Переиспользовать существующий `DateRangeDto`

### Этап 2: Сервисный слой
- [ ] Создать интерфейс `IPressureStatisticsService.cs` в `SugarStatistic.Core/Services/`
- [ ] Создать реализацию `PressureStatisticsService.cs`
- [ ] Реализовать `GetOverallStatisticsAsync`
- [ ] Реализовать `GetPeriodStatisticsAsync` с фильтрацией по датам

### Этап 3: API слой
- [ ] Добавить эндпоинт `statistics/overall` в `PressureMeasurementController`
- [ ] Добавить эндпоинт `statistics/average` в `PressureMeasurementController`
- [ ] Добавить XML документацию для Swagger

### Этап 4: DI конфигурация
- [ ] Зарегистрировать сервис в `ServiceExtensions.AddServices()`

### Этап 5: Тестирование
- [ ] Проверить через Swagger UI
- [ ] Проверить с различными наборами данных
- [ ] Проверить фильтрацию по датам

## Примеры запросов/ответов

### Overall Statistics

**Request:**
```http
GET /api/PressureMeasurement/statistics/overall?userEmail=test@example.com
Authorization: Bearer {token}
```

**Response:**
```json
{
  "averageSystolic": 125.5,
  "minSystolic": 110,
  "maxSystolic": 140,
  "averageDiastolic": 82.3,
  "minDiastolic": 70,
  "maxDiastolic": 95,
  "count": 42
}
```

### Period Statistics

**Request:**
```http
GET /api/PressureMeasurement/statistics/average?userEmail=test@example.com&startDate=2026-01-01&endDate=2026-01-31
Authorization: Bearer {token}
```

**Response:**
```json
{
  "averageSystolic": 123.0,
  "minSystolic": 115,
  "maxSystolic": 135,
  "averageDiastolic": 80.5,
  "minDiastolic": 75,
  "maxDiastolic": 88,
  "count": 15,
  "period": {
    "start": "2026-01-01T00:00:00",
    "end": "2026-01-31T23:59:59"
  }
}
```

## Затронутые файлы

| Файл | Действие | Описание |
|------|----------|----------|
| `SugarStatistic.Models/DTO/PressureStatisticsDto.cs` | Создать | DTO для статистики |
| `SugarStatistic.Core/Services/IPressureStatisticsService.cs` | Создать | Интерфейс сервиса |
| `SugarStatistic.Core/Services/PressureStatisticsService.cs` | Создать | Реализация сервиса |
| `SugarStatistic.Api/Controllers/PressureMeasurementController.cs` | Изменить | Добавить эндпоинты |
| `SugarStatistic.Api/Extensions/ServiceExtensions.cs` | Изменить | Регистрация сервиса |

## Риски и митигация

| Риск | Вероятность | Митигация |
|------|-------------|-----------|
| Отсутствие данных для тестирования | Низкая | Использовать существующие записи |
| Несоответствие формата с сахаром | Низкая | Следовать паттерну сахара |
| Ошибки в расчётах среднего | Средняя | Тестовый набор данных |

## Зависимости

- Существующая entity `PressureMeasurement` ✅
- Существующий DbContext ✅
- JWT аутентификация ✅

## Стоимость

- **Время разработки:** ~2-3 часа
- **Количество новых файлов:** 3
- **Количество изменяемых файлов:** 2
- **Сложность:** Низкая (следует существующему паттерну)

---

*Последнее обновление: 7 февраля 2026*
