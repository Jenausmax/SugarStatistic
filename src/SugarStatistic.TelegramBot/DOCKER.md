# Docker Deployment Guide

Руководство по деплою Telegram бота в Docker.

## Сборка образа

### Локальная сборка

```bash
# Из корня решения
cd /Users/maxm/RiderProjects/SugarStatistic

# Собрать образ
docker build -t jenausmax/sugarstat-telegram-bot:0.0.1 \
  -f src/SugarStatistic.TelegramBot/Dockerfile \
  src/SugarStatistic.TelegramBot/

# Проверить образ
docker images | grep sugarstat-telegram-bot
```

### Сборка через docker-compose

```bash
cd deploy

# Собрать все образы
docker-compose build telegram-bot

# Или собрать конкретный сервис
docker-compose build --no-cache telegram-bot
```

## Публикация в Docker Registry

### Docker Hub

```bash
# Логин
docker login

# Пуш образа
docker push jenausmax/sugarstat-telegram-bot:0.0.1

# Тегнуть как latest
docker tag jenausmax/sugarstat-telegram-bot:0.0.1 jenausmax/sugarstat-telegram-bot:latest
docker push jenausmax/sugarstat-telegram-bot:latest
```

## Запуск через docker-compose

### 1. Подготовка окружения

```bash
cd deploy
```

### 2. Настройка токенов

Отредактируйте `docker-compose.yml`:

```yaml
telegram-bot:
  environment:
    # ВАЖНО: Замените на реальные значения
    Bot__Token: "123456789:ABCdefGHIjklMNOpqrsTUVwxyz"  # Токен от @BotFather
    SugarStatisticApi__ApiToken: "your-api-token-here"    # Токен из ValidTokens API
```

### 3. Запуск всех сервисов

```bash
# Запустить все сервисы
docker-compose up -d

# Посмотреть логи бота
docker-compose logs -f telegram-bot

# Проверить статус
docker-compose ps
```

### 4. Управление сервисами

```bash
# Остановить все сервисы
docker-compose down

# Остановить и удалить volumes (⚠️ данные БД будут удалены!)
docker-compose down -v

# Перезапустить бота
docker-compose restart telegram-bot

# Обновить и перезапустить
docker-compose up -d --build telegram-bot
```

## Структура сети

Все сервисы в docker-compose находятся в одной сети `sugarnet` (172.18.0.0/16):

| Сервис | IP адрес | Порт | Описание |
|--------|----------|------|----------|
| postgres | 172.18.0.2 | 5432 | База данных PostgreSQL |
| sugarstat-app | 172.18.0.3 | 8080→8085 | SugarStatistic API |
| otel-collector | 172.18.0.5 | 4317, 4318, 9464 | OpenTelemetry Collector |
| **telegram-bot** | **172.18.0.6** | - | **Telegram Bot** |

## Подключение к API

Бот подключается к API по внутренней сети:

```yaml
SugarStatisticApi__BaseUrl: "http://172.18.0.3:8080"
```

Преимущества внутренней сети:
- ✅ Без SSL сертификатов
- ✅ Быстрее (нет выхода в интернет)
- ✅ Безопаснее (не экспозится наружу)

## Volume для данных

SQLite база бота хранится в volume:

```yaml
volumes:
  - ~/docker-volumes/telegram-bot-data:/app/Data
```

Путь на хосте: `~/docker-volumes/telegram-bot-data/`

**Резервное копирование:**
```bash
# Бэкап БД бота
cp ~/docker-volumes/telegram-bot-data/sugarstatistic-telegrambot.db \
   ~/backups/telegram-bot-$(date +%Y%m%d).db
```

## Health Check

Бот имеет health check для мониторинга:

```yaml
healthcheck:
  test: ["CMD-SHELL", "pgrep -f SugarStatistic.TelegramBot.dll || exit 1"]
  interval: 30s
  timeout: 10s
  retries: 3
  start_period: 40s
```

Проверка здоровья:
```bash
docker inspect sugarstat-telegram-bot | jq '.[0].State.Health'
```

## Переменные окружения

### Обязательные

| Переменная | Описание | Пример |
|------------|----------|--------|
| `Bot__Token` | Токен бота от @BotFather | `123456789:ABC...` |
| `SugarStatisticApi__ApiToken` | Токен API | `dev-token` |

### Опциональные

| Переменная | По умолчанию | Описание |
|------------|---------------|----------|
| `Bot__Mode` | `Polling` | Polling или Webhook |
| `Bot__PollingTimeout` | `30` | Таймаут polling (сек) |
| `SugarStatisticApi__BaseUrl` | — | URL API |
| `SugarStatisticApi__TimeoutSeconds` | `30` | Таймаут запросов |
| `ASPNETCORE_ENVIRONMENT` | `Production` | Окружение |

## Логирование

### Просмотр логов

```bash
# Все логи бота
docker-compose logs -f telegram-bot

# Последние 100 строк
docker-compose logs --tail=100 telegram-bot

# Логи всех сервисов
docker-compose logs -f
```

### Уровни логирования

В docker-compose настроены уровни:
- `Default`: Information
- `Microsoft`: Warning
- `Microsoft.Hosting.Lifetime`: Information

Для отладки измените на `Debug`:
```yaml
Logging__LogLevel__Default: "Debug"
Logging__LogLevel__Microsoft: "Debug"
```

## Обновление бота

### 1. Обновить код

```bash
git pull
```

### 2. Пересобрать образ

```bash
cd deploy
docker-compose build telegram-bot
```

### 3. Перезапустить

```bash
docker-compose up -d telegram-bot
```

### 4. Очистка старых образов

```bash
docker image prune -a
```

## Мониторинг

### Статистика контейнера

```bash
# Ресурсы (CPU, RAM)
docker stats sugarstat-telegram-bot

# Процессы в контейнере
docker top sugarstat-telegram-bot
```

### Телефония API

Проверьте, что бот может достучаться до API:

```bash
# Изнутри контейнера бота
docker exec -it sugarstat-telegram-bot \
  wget -qO- http://172.18.0.3:8080/health

# Должен вернуть статус 200
```

## Troubleshooting

### Бот не отвечает на команды

1. **Проверьте логи:**
   ```bash
   docker-compose logs -f telegram-bot
   ```

2. **Проверьте токен бота:**
   ```bash
   docker exec -it sugarstat-telegram-bot \
     cat /app/appsettings.json | grep Token
   ```

3. **Проверьте подключение к API:**
   ```bash
   docker exec -it sugarstat-telegram-bot \
     wget -qO- http://172.18.0.3:8080/health
   ```

### База данных бота не сохраняется

1. **Проверьте volume:**
   ```bash
   docker inspect sugarstat-telegram-bot | jq '.[0].Mounts'
   ```

2. **Проверьте файл БД:**
   ```bash
   ls -lh ~/docker-volumes/telegram-bot-data/
   ```

### Бот не может подключиться к API

1. **Проверьте сеть:**
   ```bash
   docker network inspect deploy_sugarnet
   ```

2. **Проверьте, что API запущен:**
   ```bash
   docker-compose ps sugarstat
   ```

3. **Пинг с контейнера бота:**
   ```bash
   docker exec -it sugarstat-telegram-bot \
     ping -c 3 172.18.0.3
   ```

## Безопасность

### 🔐 Защита секретов

**НИКОГДА не коммитьте:**
- Реальные токены в docker-compose.yml
- appsettings.Production.json в Git

**Используйте:**
- Environment Variables для продакшена
- Docker Secrets (Swarm mode)
- External secret managers (Azure Key Vault, HashiCorp Vault)

### Пример с .env

```bash
# Создать .env файл
cat > deploy/.env << EOF
BOT_TOKEN=123456789:ABCdefGHIjklMNOpqrsTUVwxyz
API_TOKEN=your-api-token-here
EOF
```

```yaml
# В docker-compose.yml
telegram-bot:
  environment:
    Bot__Token: ${BOT_TOKEN}
    SugarStatisticApi__ApiToken: ${API_TOKEN}
```

```bash
# Запустить с .env
docker-compose --env-file .env up -d
```

## Производительность

### Оптимизация образа

Текущий размер образа (примерно):
- Base: ~200 MB (aspnet:9.0)
- SDK: ~700 MB (только для сборки)
- Final: ~100 MB (только runtime)

**Оптимизация:**
- ✅ Использован multi-stage build
- ✅ Копируются только необходимые файлы
- ✅ SQLite не требует дополнительных зависимостей

### Ресурсы

Минимальные требования:
- CPU: 0.1 core
- RAM: 128 MB
- Disk: 500 MB (включая БД)

Рекомендуемые:
- CPU: 0.5 core
- RAM: 256 MB
- Disk: 1 GB

## CI/CD

### GitHub Actions (пример)

```yaml
name: Build and Push Telegram Bot

on:
  push:
    paths:
      - 'src/SugarStatistic.TelegramBot/**'
    branches: [main]

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3

      - name: Build Docker image
        run: |
          docker build -t jenausmax/sugarstat-telegram-bot:${{ github.sha }} \
            -f src/SugarStatistic.TelegramBot/Dockerfile \
            src/SugarStatistic.TelegramBot/

      - name: Login to Docker Hub
        uses: docker/login-action@v2
        with:
          username: ${{ secrets.DOCKER_USERNAME }}
          password: ${{ secrets.DOCKER_PASSWORD }}

      - name: Push to Docker Hub
        run: |
          docker push jenausmax/sugarstat-telegram-bot:${{ github.sha }}
          docker tag jenausmax/sugarstat-telegram-bot:${{ github.sha }} \
                    jenausmax/sugarstat-telegram-bot:latest
          docker push jenausmax/sugarstat-telegram-bot:latest
```

## Ссылки

- [Dockerfile Reference](https://docs.docker.com/engine/reference/builder/)
- [Docker Compose Documentation](https://docs.docker.com/compose/)
- [.NET Docker Images](https://hub.docker.com/_/microsoft-dotnet)
- [Telegram.Bot Documentation](https://docs.telegram.bot/)
