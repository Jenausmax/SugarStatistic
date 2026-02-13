# Версия сборки в заголовках ответов (Build Version Header)

**Номер фичи:** SUG-4
**Дата создания:** 12 февраля 2026
**Статус:** Реализовано
**Ветка:** `feature/SUG-4-build-version-header`

## Описание фичи

Добавить HTTP-заголовок `X-Build-Version` с версией сборки бэкенда в каждый ответ API. Реализовано через отдельный middleware.

## Зачем это нужно

- Быстрая диагностика — какая версия работает на продакшене/стейджинге
- Отладка — клиент видит версию API в ответе
- Мониторинг — проверка что деплой прошёл успешно

## Техническое решение

### Middleware `BuildVersionMiddleware`

**Файл:** `src/SugarStatistic.Api/Middlewares/BuildVersionMiddleware.cs`

- Версия читается один раз из assembly metadata (`AssemblyInformationalVersionAttribute`) в static readonly поле
- Используется `OnStarting` callback для добавления заголовка до отправки ответа
- Регистрируется в pipeline до `UseAuthentication` — работает для всех запросов

### Версия в csproj

В `SugarStatistic.Api.csproj` добавлен `<Version>2.1.0</Version>`. При сборке .NET автоматически генерирует `InformationalVersion` = `2.1.0+{commit-hash}`.

В CI/CD можно переопределять: `dotnet build /p:Version=x.y.z`.

## План реализации

- [x] Добавить `<Version>` в csproj
- [x] Создать `BuildVersionMiddleware` в папке `Middlewares/`
- [x] Зарегистрировать middleware в `Program.cs`
- [x] Проверить заголовок на health check, API и swagger

## Результаты тестирования

| Запрос | Заголовок |
|--------|-----------|
| `GET /health` (без авторизации) | `X-Build-Version: 2.1.0+...` |
| `GET /api/SugarMeasurement/All` (с токеном) | `X-Build-Version: 2.1.0+...` |
| `GET /swagger/v1/swagger.json` | `X-Build-Version: 2.1.0+...` |

## Затронутые файлы

| Файл | Действие |
|------|----------|
| `SugarStatistic.Api/Middlewares/BuildVersionMiddleware.cs` | Создан |
| `SugarStatistic.Api/SugarStatistic.Api.csproj` | Добавлен Version |
| `SugarStatistic.Api/Program.cs` | Регистрация middleware |

## Стоимость

- **Новые файлы:** 1
- **Изменённые файлы:** 2
- **Сложность:** Низкая

---

*Последнее обновление: 12 февраля 2026*
