# Plans.md

Планы развития проекта SugarStatistic.

## Текущий статус (Февраль 2026)

- ✅ REST API для отслеживания сахара и давления
- ✅ JWT Bearer аутентификация
- ✅ Clean Architecture (4 слоя)
- ✅ Поддержка PostgreSQL и SQLite
- ✅ Docker деплоймент
- ✅ OpenTelemetry телеметрия
- ✅ Health checks
- ⚠️ Отсутствуют тесты
- ⚠️ Нет CI/CD пайплайнов

---

## Краткосрочные планы (Q1-Q2 2026)

### Приоритет: Критический

1. **Тестирование**
   - [ ] Создать тестовый проект `SugarStatistic.Tests`
   - [ ] Unit тесты для сервисов (Business layer)
   - [ ] Integration тесты для API endpoints
   - [ ] Тестовое покрытие min 70%
   - [ ] Добавить TestServer для integration тестов

2. **Валидация данных**
   - [ ] FluentValidation для DTO
   - [ ] Проверка диапазонов значений (сахар, давление)
   - [ ] Валидация email адресов
   - [ ] Кастомные error responses

3. **API документация**
   - [ ] Улучшить Swagger XML комментарии
   - [ ] Добавить примеры запросов/ответов
   - [ ] OpenAPI спецификация для клиентов

3.1 **MCP Server**
  - [ ] Создание MCP Server

3.2 **Telegram Bot**
  - [x] Создан проект SugarStatistic.TelegramBot
  - [x] DbContext (SQLite в Infrastructure/) для пользователей и чатов
  - [x] Поддержка режимов Polling и Webhook
  - [x] Базовые команды: /start, /help, /register
  - [x] Интеграция с SugarStatistic API (Refit + Polly)
  - [x] **LLM Parser для NLP (Ollama + qwen2.5:3b-instruct)**
  - [x] **Fallback Regex Parser для простых форматов**
  - [x] **Извлечение времени суток (утро/обед/вечер/ночь)**
  - [x] **Добавление измерений через бота (сахар, давление, пульс)**
  - [x] **Dockerfile для деплоя**
  - [x] **docker-compose настройка с Ollama сервисом**
  - [x] **Поддержка сторонних LLM API (OpenAI, OpenRouter, polza.ai)**
  - [x] **Unified ILlmClient интерфейс с фабрикой**
  - [x] **Переключение провайдеров через конфигурацию**
  - [ ] Команда /stats для статистики
  - [ ] Команда /export для экспорта
  - [ ] CI/CD для бота

### Приоритет: Высокий

4. **Экспорт данных**
   - [ ] Эндпоинт `/api/export/csv` для выгрузки в CSV
   - [ ] Эндпоинт `/api/export/json` для выгрузки в JSON
   - [ ] Фильтрация по датам и пользователю
   - [ ] Поддержка разных форматов дат

5. **Статистика и аналитика**
   - [x] `/api/SugarMeasurement/statistics/overall` — среднее за всё время (SUG-1)
   - [x] `/api/SugarMeasurement/statistics/average` — среднее за период (SUG-1)
   - [ ] `/api/statistics/trends` - тренды по времени
   - [ ] `/api/statistics/anomalies` - аномальные измерения
   - [ ] Графики и диаграммы (опционально)

6. **Уведомления**
   - [ ] Email уведомления при аномальных значениях
   - [ ] Интеграция с Telegram (через бот)
   - [ ] Настройка пороговых значений для каждого пользователя

---

## Среднесрочные планы (Q3-Q4 2026)

7. **CI/CD**
   - [ ] GitHub Actions workflows
   - [ ] Автоматические тесты при PR
   - [ ] Автоматический деплой на staging/production
   - [ ] Semantic Release для версионирования

8. **Мониторинг и алерты**
   - [ ] Prometheus + Grafana
   - [ ] Алерты в Telegram/Slack
   - [ ] Dashboard с метриками API
   - [ ] Логирование через Serilog + Seq

9. **Производительность**
   - [ ] Кэширование (Redis)
   - [ ] Оптимизация запросов в БД
   - [ ] Пагинация для больших выборок
   - [ ] Rate limiting

10. **Новые типы измерений**
    - [ ] Вес (WeightMeasurement)
    - [ ] Пульс (HeartRateMeasurement)
    - [ ] Шаги (StepsMeasurement)
    - [ ] Medication (Приём лекарств)

11. **Пользовательские настройки**
    - [ ] Профиль пользователя (цели, нормы)
    - [ ] Персональные пороговые значения
    - [ ] Настройки уведомлений
    - [ ] Экспорт настроек

---

## Долгосрочные планы (2027+)

12. **Мобильные приложения**
    - [ ] iOS приложение (SwiftUI)
    - [ ] Android приложение (Kotlin)
    - [ ] Кроссплатформенное решение (Flutter/React Native)
    - [ ] Оффлайн режим с синхронизацией

13. **Веб-интерфейс**
    - [ ] Blazor Server / WASM дашборд
    - [ ] Графики и диаграммы (Chart.js / Blazorise)
    - [ ] Управление данными
    - [ ] Настройки профиля

14. **Интеграции**


15. **ML и предсказания**
    - [ ] Прогнозирование трендов сахара
    - [ ] Рекомендации на основе истории
    - [ ] Обнаружение паттернов

---

## Backlog (без конкретных сроков)

- [ ] WebSocket для real-time обновлений
- [ ] GraphQL API (альтернатива REST)
- [ ] API Versioning (v1, v2)
- [ ] Backup/restore функциональность
- [ ] Data retention policy (автоудаление старых записей)
- [ ] Dark mode для веб-интерфейса
- [ ] Публичный API documentation сайт

---

## Командные задачи

- [ ] Настроить Dependabot для зависимостей
- [ ] Создать CONTRIBUTING.md
- [ ] Добавить LICENSE
- [ ] Настроить issue templates

---

## Метрики успеха

- **Качество кода:** 70%+ покрытие тестами, 0 критических SonarQube issues
- **Производительность:** p95 latency < 200ms для API endpoints
- **Надёжность:** 99.9% uptime
- **Безопасность:** A+ рейтинг в security headers
- **Документация:** 100% endpoints описаны в Swagger

---

*Последнее обновление: Февраль 2026*
