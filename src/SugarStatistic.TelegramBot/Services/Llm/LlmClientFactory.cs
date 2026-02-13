using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SugarStatistic.TelegramBot.Configuration;

namespace SugarStatistic.TelegramBot.Services.Llm;

/// <summary>
/// Фабрика для создания клиентов LLM на основе настроек провайдера.
/// </summary>
public static class LlmClientFactory
{
    /// <summary>
    /// Создать экземпляр ILlmClient на основе настроек провайдера.
    /// </summary>
    /// <param name="serviceProvider">DI контейнер.</param>
    /// <param name="options">Настройки провайдера.</param>
    /// <returns>Экземпляр ILlmClient (OllamaClient или OpenAiLikeApiClient).</returns>
    public static ILlmClient CreateClient(
        IServiceProvider serviceProvider,
        LlmProviderOptions options)
    {
        return options.Type switch
        {
            LlmProviderType.Ollama => CreateOllamaClient(serviceProvider, options.Ollama),
            LlmProviderType.Api => CreateApiClient(serviceProvider, options.Api),
            _ => throw new ArgumentException($"Неизвестный тип провайдера: {options.Type}")
        };
    }

    /// <summary>
    /// Создать клиент для Ollama.
    /// </summary>
    private static ILlmClient CreateOllamaClient(
        IServiceProvider serviceProvider,
        OllamaOptions options)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<OllamaClient>>();
        logger.LogInformation("Используется локальная Ollama модель: {Model}", options.Model);

        // Создаём HttpClient через DI
        var httpClient = serviceProvider.GetRequiredService<HttpClient>();
        var optionsWrapper = Options.Create(options);

        return new OllamaClient(httpClient, optionsWrapper, logger);
    }

    /// <summary>
    /// Создать клиент для стороннего API.
    /// </summary>
    private static ILlmClient CreateApiClient(
        IServiceProvider serviceProvider,
        LlmApiOptions options)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<OpenAiLikeApiClient>>();
        logger.LogInformation("Используется сторонний LLM API: {BaseUrl}, Модель: {Model}",
            options.BaseUrl, options.Model);

        // Создаём отдельный HttpClient для API
        var httpClient = new HttpClient();
        var optionsWrapper = Options.Create(options);

        return new OpenAiLikeApiClient(httpClient, optionsWrapper, logger);
    }
}
