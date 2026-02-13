using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SugarStatistic.TelegramBot.Configuration;

namespace SugarStatistic.TelegramBot.Services.Llm;

/// <summary>
/// Клиент для работы с Ollama API
/// </summary>
public class OllamaClient : ILlmClient
{
    private readonly HttpClient _httpClient;
    private readonly OllamaOptions _options;
    private readonly ILogger<OllamaClient> _logger;

    public OllamaClient(
        HttpClient httpClient,
        IOptions<OllamaOptions> options,
        ILogger<OllamaClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;

        _httpClient.BaseAddress = new Uri(_options.Url);
        _httpClient.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);
    }

    /// <summary>
    /// Сгенерировать ответ от модели
    /// </summary>
    /// <param name="prompt">Промпт для генерации</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Сгенерированный текст</returns>
    public async Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken = default)
    {
        var requestBody = new
        {
            model = _options.Model,
            prompt = prompt,
            stream = false,
            options = new
            {
                temperature = 0.0, // Детерминированный вывод
                num_predict = 256  // Максимальное количество токенов
            }
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _logger.LogDebug("Отправка запроса к Ollama: {Prompt}", prompt.Substring(0, Math.Min(100, prompt.Length)));

        try
        {
            var response = await _httpClient.PostAsync("/api/generate", content, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Ollama вернул ошибку: {StatusCode}, Content: {Content}",
                    response.StatusCode, errorContent);
                throw new HttpRequestException($"Ollama API error: {response.StatusCode}");
            }

            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
            var ollamaResponse = JsonSerializer.Deserialize<OllamaResponse>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (ollamaResponse == null || string.IsNullOrEmpty(ollamaResponse.Response))
            {
                _logger.LogWarning("Ollama вернул пустой ответ");
                return string.Empty;
            }

            _logger.LogDebug("Ollama ответ: {Response}", ollamaResponse.Response);
            return ollamaResponse.Response;
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Таймаут при обращении к Ollama");
            throw new TimeoutException("Таймаут при обращении к Ollama", ex);
        }
    }

    /// <summary>
    /// Проверить доступность Ollama
    /// </summary>
    public async Task<bool> HealthCheckAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/tags", cancellationToken);
            var isHealthy = response.IsSuccessStatusCode;

            if (isHealthy)
            {
                _logger.LogInformation("Ollama доступен по адресу: {Url}", _options.Url);
            }
            else
            {
                _logger.LogWarning("Ollama недоступен. StatusCode: {StatusCode}", response.StatusCode);
            }

            return isHealthy;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при проверке доступности Ollama");
            return false;
        }
    }

    /// <summary>
    /// Получить список доступных моделей
    /// </summary>
    public async Task<List<string>> GetModelsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/tags", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return new List<string>();
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var modelsResponse = JsonSerializer.Deserialize<OllamaModelsResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return modelsResponse?.Models?.Select(m => m.Name).ToList() ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }

    #region DTOs для Ollama API

    private class OllamaResponse
    {
        public string Response { get; set; } = string.Empty;
        public bool Done { get; set; }
    }

    private class OllamaModelsResponse
    {
        public List<OllamaModel> Models { get; set; } = new();
    }

    private class OllamaModel
    {
        public string Name { get; set; } = string.Empty;
    }

    #endregion
}
