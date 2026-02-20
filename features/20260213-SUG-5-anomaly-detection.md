# Детекция аномалий в измерениях (Anomaly Detection)

**Номер фичи:** SUG-5
**Дата создания:** 13 февраля 2026
**Статус:** Реализовано
**Ветка:** `feature/SUG-5-anomaly-detection`

## Описание фичи

Добавить эндпоинты для обнаружения аномальных измерений сахара и давления. Два метода детекции: медицинские пороги и статистические отклонения от личной нормы (IQR). Каждая аномалия категоризируется по серьёзности (Warning/Critical).

## Зачем это нужно

- Автоматическое выявление опасных значений сахара и давления
- Персонализированная детекция на основе истории измерений пользователя
- Категоризация по серьёзности для приоритизации внимания
- Конфигурируемые пороги без изменения кода

## Техническое решение

### Методы детекции

**1. Медицинские пороги (Medical)**
Стандартные клинические диапазоны из конфигурации:

| Показатель | Critical Low | Warning Low | Normal | Warning High | Critical High |
|-----------|-------------|------------|--------|-------------|--------------|
| Сахар (ммоль/л) | < 3.0 | 3.0–3.8 | 3.8–7.9 | 7.9–11.0 | >= 11.0 |
| Систолическое (мм рт.ст.) | < 80 | 80–90 | 90–140 | 140–180 | >= 180 |
| Диастолическое (мм рт.ст.) | < 50 | 50–60 | 60–90 | 90–120 | >= 120 |

**2. Статистические отклонения (IQR)**
На основе персональных данных пользователя:
- Q1 (25-й перцентиль), Q3 (75-й перцентиль)
- IQR = Q3 - Q1
- Warning: < Q1 - 1.5×IQR или > Q3 + 1.5×IQR
- Critical: < Q1 - 3×IQR или > Q3 + 3×IQR
- Минимум 10 записей для расчёта (настраивается)

### Эндпоинты

- `GET /api/SugarMeasurement/statistics/anomalies?userEmail=...&startDate=...&endDate=...&timesAfterEating=...`
- `GET /api/PressureMeasurement/statistics/anomalies?userEmail=...&startDate=...&endDate=...`

### Конфигурация

Секция `AnomalyThresholds` в `appsettings.json`:
```json
{
  "AnomalyThresholds": {
    "Sugar": { "CriticalLow": 3.0, "WarningLow": 3.8, "WarningHigh": 7.9, "CriticalHigh": 11.0 },
    "Pressure": {
      "Systolic": { "CriticalLow": 80, "WarningLow": 90, "WarningHigh": 140, "CriticalHigh": 180 },
      "Diastolic": { "CriticalLow": 50, "WarningLow": 60, "WarningHigh": 90, "CriticalHigh": 120 }
    },
    "Iqr": { "WarningMultiplier": 1.5, "CriticalMultiplier": 3.0, "MinDataPoints": 10 }
  }
}
```

### Архитектура

- `AnomalyDetectionBase` — базовый класс с IQR-логикой (наследует `StatisticsServiceBase`)
- `SugarAnomalyService` / `PressureAnomalyService` — реализации детекции
- Отдельные интерфейсы `ISugarAnomalyService` / `IPressureAnomalyService`
- Options-паттерн через `IOptions<AnomalyThresholdsOptions>`

## Затронутые файлы

### Создано (20 файлов)

| Слой | Файлы |
|------|-------|
| Models/Enums | `AnomalySeverity.cs`, `AnomalyDetectionMethod.cs`, `AnomalyDirection.cs` |
| Models/DTO | `SugarAnomalyDto.cs`, `PressureAnomalyDto.cs`, `SugarAnomalyReportDto.cs`, `PressureAnomalyReportDto.cs`, `IqrBoundsDto.cs`, `DualIqrBoundsDto.cs` |
| Models/Options | `AnomalyThresholdsOptions.cs`, `SugarThresholds.cs`, `PressureThresholds.cs`, `PressureComponentThresholds.cs`, `IqrSettings.cs` |
| Models/Interfaces | `ISugarAnomalyService.cs`, `IPressureAnomalyService.cs` |
| Core/Services | `AnomalyDetectionBase.cs`, `SugarAnomalyService.cs`, `PressureAnomalyService.cs` |

### Изменено (5 файлов)

| Файл | Изменение |
|------|-----------|
| `SugarMeasurementController.cs` | +ISugarAnomalyService, +эндпоинт anomalies |
| `PressureMeasurementController.cs` | +IPressureAnomalyService, +эндпоинт anomalies |
| `ServiceExtensions.cs` | +DI регистрация двух сервисов |
| `Program.cs` | +Configure<AnomalyThresholdsOptions> |
| `appsettings.json` | +секция AnomalyThresholds |

## Стоимость

- **Новые файлы:** 20
- **Изменённые файлы:** 5
- **Сложность:** Средняя

---

*Последнее обновление: 13 февраля 2026*
