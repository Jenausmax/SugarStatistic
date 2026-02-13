using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SugarStatistic.TelegramBot.Configuration;

namespace SugarStatistic.TelegramBot.Services.Llm;

/// <summary>
/// Клиент для работы со сторонними LLM API с OpenAI-совместимым интерфейсом.
/// Поддерживает OpenAI, OpenRouter, polza.ai и другие провайдеры.
/// </summary>
public class OpenAiLikeApiClient : ILlmClient
{
    private readonly HttpClient _httpClient;
    private readonly LlmApiOptions _options;
    private readonly ILogger<OpenAiLikeApiClient> _logger;

    public OpenAiLikeApiClient(
        HttpClient httpClient,
        IOptions<LlmApiOptions> options,
        ILogger<OpenAiLikeApiClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;

        _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);

        // Добавляем API ключ в заголовок
        if (!string.IsNullOrEmpty(_options.ApiKey))
        {
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_options.ApiKey}");
        }
    }

    /// <inheritdoc/>
    public async Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken = default)
    {
        var requestBody = new
        {
            model = _options.Model,
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = prompt
                }
            },
            temperature = _options.Temperature,
            max_tokens = _options.MaxTokens
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _logger.LogDebug("Отправка запроса к LLM API: {BaseUrl}, Model: {Model}",
            _options.BaseUrl, _options.Model);

        try
        {
            var response = await _httpClient.PostAsync("/chat/completions", content, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("LLM API вернул ошибку: {StatusCode}, Content: {Content}",
                    response.StatusCode, errorContent);
                throw new HttpRequestException($"LLM API error: {response.StatusCode}");
            }

            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
            var apiResponse = JsonSerializer.Deserialize<OpenAiChatResponse>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (apiResponse == null || apiResponse.Choices == null || apiResponse.Choices.Count == 0)
            {
                _logger.LogWarning("LLM API вернул пустой ответ");
                return string.Empty;
            }

            var generatedText = apiResponse.Choices[0].Message.Content;
            _logger.LogDebug("LLM API ответ: {Response}", generatedText);

            return generatedText;
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Таймаут при обращении к LLM API");
            throw new TimeoutException("Таймаут при обращении к LLM API", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<bool> HealthCheckAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Для OpenAI-like API используем /models endpoint
            var response = await _httpClient.GetAsync("/models", cancellationToken);
            var isHealthy = response.IsSuccessStatusCode;

            if (isHealthy)
            {
                _logger.LogInformation("LLM API доступен по адресу: {BaseUrl}", _options.BaseUrl);
            }
            else
            {
                _logger.LogWarning("LLM API недоступен. StatusCode: {StatusCode}", response.StatusCode);
            }

            return isHealthy;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при проверке доступности LLM API");
            return false;
        }
    }

    #region DTOs для OpenAI-like API

    private class OpenAiChatResponse
    {
        public List<OpenAiChoice> Choices { get; set; } = new();
    }

    private class OpenAiChoice
    {
        public OpenAiMessage Message { get; set; } = new();
    }

    private class OpenAiMessage
    {
        public string Content { get; set; } = string.Empty;
    }

    #endregion
}
