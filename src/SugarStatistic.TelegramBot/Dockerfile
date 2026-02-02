# Базовый образ для запуска
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app

# Образ для сборки
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Копируем csproj и восстанавливаем зависимости
COPY ["SugarStatistic.TelegramBot/SugarStatistic.TelegramBot.csproj", "SugarStatistic.TelegramBot/"]
RUN dotnet restore "SugarStatistic.TelegramBot/SugarStatistic.TelegramBot.csproj"

# Копируем все файлы проекта
COPY . .

# Собираем проект
WORKDIR "/src/SugarStatistic.TelegramBot"
RUN dotnet build "SugarStatistic.TelegramBot.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Публикуем проект
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "SugarStatistic.TelegramBot.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Финальный образ
FROM base AS final
WORKDIR /app

# Создаём директорию для данных SQLite
RUN mkdir -p /app/Data

# Копируем опубликованные файлы
COPY --from=publish /app/publish .

# Настраиваем переменные окружения по умолчанию
ENV ASPNETCORE_ENVIRONMENT=Production
ENV Bot__Mode=Polling

# Точка входа
ENTRYPOINT ["dotnet", "SugarStatistic.TelegramBot.dll"]
