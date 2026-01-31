# Настройка телеметрии OpenTelemetry

## Обзор

Проект настроен для сбора телеметрии с использованием OpenTelemetry. Телеметрия включает:
- **Трассировки (Traces)** - отслеживание запросов через распределённую систему
- **Метрики (Metrics)** - численные показатели производительности
- **Логи (Logs)** - структурированные логи с корреляцией

## Архитектура

```
┌─────────────────┐     ┌──────────────────┐     ┌─────────────────┐
│  SugarStat API  │────▶│ OTEL Collector   │────▶│  Tempo/Jaeger   │
│  (sugarstat)    │     │  (otel-collector)│     │  (Traces)       │
└─────────────────┘     └──────────────────┘     └─────────────────┘
┌─────────────────┐              │                      ┌─────────────────┐
│   Migrator      │──────────────┘                      │  Prometheus     │
│  (migrator)     │────────────────────────────────────▶│  (Metrics)      │
└─────────────────┘                                     └─────────────────┘
```

## Сервисы

### Сеть

| Сервис          | IP Address    | Описание                  |
|-----------------|---------------|---------------------------|
| postgres        | 172.18.0.2    | База данных PostgreSQL    |
| sugarstat       | 172.18.0.3    | Основное приложение API    |
| migrator        | 172.18.0.4    | Мигратор базы данных       |
| otel-collector  | 172.18.0.5    | OpenTelemetry Collector    |

### Порты OTEL Collector

- `4317` - OTLP gRPC receiver (основной)
- `4318` - OTLP HTTP receiver
- `9464` - Prometheus metrics exporter
- `8888` - Internal metrics
- `8889` - Extensions metrics

## Конфигурация

### Переменные окружения

Для **sugarstat**:
```yaml
Telemetry__Enabled: "true"
Telemetry__ServiceName: "sugar-statistic-api"
Telemetry__ServiceVersion: "1.0.0"
Telemetry__OtlpEndpoint: "http://172.18.0.5:4317"
Telemetry__ConsoleExporterEnabled: "false"
```

Для **migrator**:
```yaml
Telemetry__Enabled: "true"
Telemetry__ServiceName: "sugar-statistic-migrator"
Telemetry__ServiceVersion: "1.0.0"
Telemetry__OtlpEndpoint: "http://172.18.0.5:4317"
Telemetry__ConsoleExporterEnabled: "false"
```

### Отключение телеметрии

Установите `Telemetry__Enabled: "false"` или не передавайте переменные.

### Консольный вывод (для отладки)

Установите `Telemetry__ConsoleExporterEnabled: "true"` для вывода телеметрии в консоль контейнера.

## Конфигурация OTEL Collector

### Продакшн (`otel-collector-config.yaml`)

Конфигурация для отправки данных в backend системы:
- **Traces**: Grafana Tempo (или Jaeger)
- **Metrics**: Prometheus
- **Logs**: Elasticsearch (опционально)

Измените `exporters` секцию для вашей инфраструктуры.

### Разработка (`otel-collector-config.dev.yaml`)

Упрощённая конфигурация для локальной разработки - выводит все данные в консоль.

Использование:
```bash
# В docker-compose.yml измените:
command: --config=/etc/otel-collector-config.dev.yaml
```

## Запуск

### С телеметрией (по умолчанию)

```bash
cd deploy
docker-compose up -d
```

### Проверка логов OTEL Collector

```bash
docker logs -f sugarstat-otel-collector
```

### Просмотр трассировок

Если используете Grafana Tempo:
1. Откройте http://localhost:3000
2. Перейдите в раздел "Explore"
3. Выберите datasource "Tempo"
4. Ищите трассы по `service.name` = "sugar-statistic-api"

## Инструментирование

### Автоматический сбор

**ASP.NET Core** (Web API):
- HTTP запросы/ответы
- Время обработки
- Коды статуса ответов
- User-Agent

**HttpClient** (исходящие запросы):
- HTTP запросы к внешним сервисам
- Время ответа
- Статус коды

**Entity Framework Core**:
- SQL запросы
- Время выполнения
- Имя команды

### Добавление кастомных трассировок

```csharp
using System.Diagnostics;

public class MyService
{
    private readonly ActivitySource _activitySource =
        new ActivitySource("SugarStatistic");

    public async Task DoSomethingAsync()
    {
        using var activity = _activitySource.StartActivity("DoSomething");
        activity?.SetTag("operation.name", "custom");

        // Ваш код здесь
    }
}
```

## Мониторинг

### Метрики

Доступные метрики (через Prometheus exporter):
- `http_server_duration` - время обработки HTTP запросов
- `http_client_duration` - время исходящих HTTP запросов
- `db_client_operation_duration` - время выполнения DB операций

### Просмотр метрик Prometheus

```bash
curl http://localhost:9464/metrics
```

## Troubleshooting

### Телеметрия не отправляется

1. Проверьте, что OTEL Collector запущен:
   ```bash
   docker ps | grep otel-collector
   ```

2. Проверьте логи коллектора:
   ```bash
   docker logs sugarstat-otel-collector
   ```

3. Проверьте сетевое подключение:
   ```bash
   docker exec sugarstat-app ping -c 3 172.18.0.5
   ```

4. Включите консольный экспортёр для отладки:
   ```yaml
   Telemetry__ConsoleExporterEnabled: "true"
   ```

### OTEL Collector не стартует

Проверьте конфигурацию:
```bash
docker run --rm -v $(pwd)/otel-collector-config.yaml:/etc/otel-collector-config.yaml \
  otel/opentelemetry-collector-contrib:latest \
  --config=/etc/otel-collector-config.yaml
```

## Полезные ссылки

- [OpenTelemetry .NET](https://opentelemetry.io/docs/instrumentation/net/)
- [OTEL Collector](https://opentelemetry.io/docs/collector/)
- [Grafana Tempo](https://grafana.com/docs/tempo/latest/)
- [Prometheus](https://prometheus.io/docs/)
