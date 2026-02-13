using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SugarStatistic.TelegramBot.Configuration;

namespace SugarStatistic.TelegramBot.Services.Llm;

/// <summary>
/// Сервис для извлечения измерений из естественного языка с помощью LLM.
/// Поддерживает как локальную Ollama, так и сторонние API (OpenAI, OpenRouter, polza.ai).
/// </summary>
public class LlmParserService : ILlmParserService
{
    private readonly ILlmClient _llmClient;
    private readonly LlmParserOptions _options;
    private readonly ILogger<LlmParserService> _logger;
    private readonly FallbackMeasurementParser _fallbackParser;

    public LlmParserService(
        ILlmClient llmClient,
        IOptions<LlmParserOptions> options,
        ILogger<LlmParserService> logger,
        FallbackMeasurementParser fallbackParser)
    {
        _llmClient = llmClient;
        _options = options.Value;
        _logger = logger;
        _fallbackParser = fallbackParser;
    }

    /// <summary>
    /// Извлечь измерение из текста сообщения
    /// </summary>
    public async Task<MeasurementExtraction> ExtractMeasurementAsync(string text, CancellationToken cancellationToken = default)
    {
        var prompt = BuildPrompt(text);

        for (int attempt = 0; attempt <= _options.MaxRetries; attempt++)
        {
            try
            {
                _logger.LogDebug("Попытка {Attempt} извлечь измерение из текста: {Text}", attempt + 1, text);

                var response = await _llmClient.GenerateAsync(prompt, cancellationToken);
                var extraction = ParseLlmResponse(response, text);

                if (extraction.IsSuccessful)
                {
                    _logger.LogInformation("Успешно извлечено измерение через LLM: {Type}, Данные: {Data}",
                        extraction.MeasurementType,
                        JsonSerializer.Serialize(extraction));
                    return extraction;
                }

                if (attempt == _options.MaxRetries)
                {
                    _logger.LogWarning("Не удалось извлечь измерение через LLM после {Attempts} попыток", _options.MaxRetries + 1);

                    // Пробуем fallback на regex парсер
                    if (_options.UseFallbackOnFailure)
                    {
                        _logger.LogInformation("Попытка использовать fallback regex парсер");
                        var fallbackResult = _fallbackParser.TryParse(text);

                        if (fallbackResult != null && fallbackResult.IsSuccessful)
                        {
                            _logger.LogInformation("Fallback парсер успешно извлек измерение: {Type}",
                                fallbackResult.MeasurementType);
                            return fallbackResult;
                        }
                    }

                    return extraction;
                }
            }
            catch (Exception ex) when (attempt < _options.MaxRetries)
            {
                _logger.LogWarning(ex, "Ошибка при извлечении измерения (попытка {Attempt})", attempt + 1);
                await Task.Delay(1000 * (attempt + 1), cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Критическая ошибка при извлечении измерения");

                // Пробуем fallback при критической ошибке
                if (_options.UseFallbackOnFailure)
                {
                    _logger.LogInformation("Критическая ошибка LLM, попытка использовать fallback regex парсер");
                    var fallbackResult = _fallbackParser.TryParse(text);

                    if (fallbackResult != null && fallbackResult.IsSuccessful)
                    {
                        return fallbackResult;
                    }
                }

                return new MeasurementExtraction
                {
                    IsSuccessful = false,
                    ErrorMessage = "Ошибка при обработке запроса"
                };
            }
        }

        // Если все попытки LLM провалились, пробуем fallback
        if (_options.UseFallbackOnFailure)
        {
            var fallbackResult = _fallbackParser.TryParse(text);
            if (fallbackResult != null && fallbackResult.IsSuccessful)
            {
                return fallbackResult;
            }
        }

        return new MeasurementExtraction
        {
            IsSuccessful = false,
            ErrorMessage = "Не удалось извлечь измерение"
        };
    }

    /// <summary>
    /// Проверить доступность LLM парсера
    /// </summary>
    public async Task<bool> HealthCheckAsync(CancellationToken cancellationToken = default)
    {
        return await _llmClient.HealthCheckAsync(cancellationToken);
    }

    /// <summary>
    /// Построить промпт для LLM
    /// </summary>
    private string BuildPrompt(string userText)
    {
        return $@"You are a health data extraction assistant. Your task is to extract structured medical measurements from natural language text.

IMPORTANT: You must respond ONLY with valid JSON. No additional text, explanations, or formatting.

Extract the following types of measurements from the user's message:
1. Blood sugar level (mmol/L) - examples: ""5.6"", ""сахар 7.2"", ""glucose 8.1""
2. Blood pressure (systolic/diastolic in mmHg) - examples: ""120/80"", ""давление 130/85"", ""pressure 140/90""
3. Pulse (optional, beats per minute) - examples: ""пульс 72"", ""pulse 75""

Return JSON in this exact format:
{{
  ""measurementType"": ""Sugar"" or ""Pressure"" or ""Unknown"",
  ""sugarLevel"": 5.6 (decimal, null if not sugar),
  ""systolic"": 120 (integer, null if not pressure),
  ""diastolic"": 80 (integer, null if not pressure),
  ""pulse"": 72 (integer, null not provided),
  ""notes"": ""additional context"" (string, empty string if none)
}}

User message: ""{userText}""

Response (JSON only):";
    }

    /// <summary>
    /// Парсинг ответа от LLM
    /// </summary>
    private MeasurementExtraction ParseLlmResponse(string response, string originalText)
    {
        try
        {
            // Извлекаем JSON из ответа (может быть окружен текстом)
            var jsonStart = response.IndexOf('{');
            var jsonEnd = response.LastIndexOf('}');

            if (jsonStart == -1 || jsonEnd == -1)
            {
                return new MeasurementExtraction
                {
                    IsSuccessful = false,
                    ErrorMessage = "JSON не найден в ответе"
                };
            }

            var json = response.Substring(jsonStart, jsonEnd - jsonStart + 1);
            var data = JsonSerializer.Deserialize<JsonElement>(json);

            var measurement = new MeasurementExtraction { IsSuccessful = true };

            // Определяем тип измерения
            var typeStr = data.GetProperty("measurementType").GetString();
            measurement.MeasurementType = typeStr switch
            {
                "Sugar" => MeasurementType.Sugar,
                "Pressure" => MeasurementType.Pressure,
                _ => MeasurementType.Unknown
            };

            // Извлекаем уровень сахара
            if (data.TryGetProperty("sugarLevel", out var sugar) && sugar.ValueKind != JsonValueKind.Null)
            {
                measurement.SugarLevel = sugar.GetDecimal();
            }

            // Извлекаем давление
            if (data.TryGetProperty("systolic", out var sys) && sys.ValueKind != JsonValueKind.Null)
            {
                measurement.Systolic = sys.GetInt32();
            }

            if (data.TryGetProperty("diastolic", out var dia) && dia.ValueKind != JsonValueKind.Null)
            {
                measurement.Diastolic = dia.GetInt32();
            }

            // Извлекаем пульс
            if (data.TryGetProperty("pulse", out var pulse) && pulse.ValueKind != JsonValueKind.Null)
            {
                measurement.Pulse = pulse.GetInt32();
            }

            // Извлекаем заметки
            if (data.TryGetProperty("notes", out var notes) && notes.ValueKind != JsonValueKind.Null)
            {
                measurement.Notes = notes.GetString();
            }

            // Извлекаем время из текста, если LLM не предоставил его
            if (measurement.MeasurementDateTime == null)
            {
                measurement.MeasurementDateTime = ExtractTimeOfDay(originalText);
            }

            // Валидация
            if (measurement.MeasurementType == MeasurementType.Sugar && measurement.SugarLevel == null)
            {
                measurement.IsSuccessful = false;
                measurement.ErrorMessage = "Указан тип Sugar, но не указан уровень сахара";
            }

            if (measurement.MeasurementType == MeasurementType.Pressure &&
                (measurement.Systolic == null || measurement.Diastolic == null))
            {
                measurement.IsSuccessful = false;
                measurement.ErrorMessage = "Указан тип Pressure, но не указано полное давление";
            }

            return measurement;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при парсинге JSON от LLM: {Response}", response);
            return new MeasurementExtraction
            {
                IsSuccessful = false,
                ErrorMessage = "Ошибка при разборе ответа"
            };
        }
    }

    /// <summary>
    /// Извлечь время суток из текста
    /// </summary>
    private DateTime? ExtractTimeOfDay(string text)
    {
        if (string.IsNullOrEmpty(text))
            return null;

        var lowerText = text.ToLowerInvariant();
        var today = DateTime.UtcNow;

        // Паттерны для времени суток
        var timePatterns = new Dictionary<string, int>
        {
            ["ночью"] = 23,
            ["утром"] = 8,
            ["в обед"] = 13,
            ["днем"] = 13,
            ["днём"] = 13,
            ["вечером"] = 19
        };

        foreach (var pattern in timePatterns)
        {
            if (lowerText.Contains(pattern.Key))
            {
                // Если время уже прошло сегодня, используем вчерашний день для ночи
                var hour = pattern.Value;
                if (hour == 23 && today.Hour < 23)
                {
                    // Ночь - если сейчас раньше 23, считаем что это была прошлая ночь
                    return new DateTime(today.Year, today.Month, today.Day, hour, 0, 0, DateTimeKind.Utc);
                }
                return new DateTime(today.Year, today.Month, today.Day, hour, 0, 0, DateTimeKind.Utc);
            }
        }

        return null;
    }
}
