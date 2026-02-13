using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;

namespace SugarStatistic.TelegramBot.Services.Llm;

/// <summary>
/// Fallback парсер на основе regex для простых случаев.
/// Используется когда LLM недоступен или для быстрых ответов.
/// </summary>
public class FallbackMeasurementParser
{
    private readonly ILogger<FallbackMeasurementParser> _logger;

    // Паттерны для сахара (ммоль/л)
    private static readonly string[] SugarKeywords = { "сахар", "sugar", "глюкоза", "glucose" };
    private static readonly Regex SugarPattern = new(@"\b(\d+[\.,]?\d*)\s*(?:ммоль|mmol)?\b", RegexOptions.IgnoreCase);

    // Паттерн для давления (систолическое/диастолическое)
    private static readonly string[] PressureKeywords = { "давление", "pressure", "ад", "bp" };
    private static readonly Regex PressurePattern = new(@"\b(\d{2,3})[\/\s-]+(\d{2,3})\b", RegexOptions.IgnoreCase);

    // Паттерн для пульса
    private static readonly Regex PulsePattern = new(@"\b(?:пульс|pulse|п?)\s*:?\s*(\d{2,3})\b", RegexOptions.IgnoreCase);

    public FallbackMeasurementParser(ILogger<FallbackMeasurementParser> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Попытаться извлечь измерение с помощью regex.
    /// </summary>
    /// <returns>Измерение или null если не удалось распознать</returns>
    public MeasurementExtraction? TryParse(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        text = text.Trim();

        _logger.LogDebug("Попытка regex парсинга текста: {Text}", text);

        // Проверяем давление (приоритет, так как формат более специфичный)
        var pressure = TryParsePressure(text);
        if (pressure != null)
        {
            pressure.MeasurementDateTime = ExtractTimeOfDay(text);
            return pressure;
        }

        // Проверяем сахар
        var sugar = TryParseSugar(text);
        if (sugar != null)
        {
            sugar.MeasurementDateTime = ExtractTimeOfDay(text);
            return sugar;
        }

        _logger.LogDebug("Regex парсер не смог распознать измерение");
        return null;
    }

    /// <summary>
    /// Попытаться извлечь измерение сахара.
    /// </summary>
    private MeasurementExtraction? TryParseSugar(string text)
    {
        // Проверяем наличие ключевых слов
        var hasKeyword = SugarKeywords.Any(kw => text.Contains(kw, StringComparison.OrdinalIgnoreCase));
        var lowerText = text.ToLower();

        // Если есть ключевое слово или текст состоит только из числа
        var match = SugarPattern.Match(text);
        if (match.Success && (hasKeyword || OnlyNumberWithOptionalUnits(lowerText)))
        {
            if (decimal.TryParse(match.Groups[1].Value.Replace(',', '.'), out var value))
            {
                // Валидация: сахар обычно в диапазоне 1-30 ммоль/л
                if (value < 1 || value > 30)
                {
                    _logger.LogDebug("Значение сахара {Value} вне реалистичного диапазона", value);
                    return null;
                }

                return new MeasurementExtraction
                {
                    MeasurementType = MeasurementType.Sugar,
                    SugarLevel = value,
                    IsSuccessful = true
                };
            }
        }

        return null;
    }

    /// <summary>
    /// Попытаться извлечь измерение давления.
    /// </summary>
    private MeasurementExtraction? TryParsePressure(string text)
    {
        var hasKeyword = PressureKeywords.Any(kw => text.Contains(kw, StringComparison.OrdinalIgnoreCase));
        var match = PressurePattern.Match(text);

        if (match.Success)
        {
            if (int.TryParse(match.Groups[1].Value, out var systolic) &&
                int.TryParse(match.Groups[2].Value, out var diastolic))
            {
                // Валидация: давление обычно в диапазоне 60-250 систолическое, 30-150 диастолическое
                if (systolic < 60 || systolic > 250 || diastolic < 30 || diastolic > 150)
                {
                    _logger.LogDebug("Значение давления {Sys}/{Dia} вне реалистичного диапазона", systolic, diastolic);
                    return null;
                }

                var result = new MeasurementExtraction
                {
                    MeasurementType = MeasurementType.Pressure,
                    Systolic = systolic,
                    Diastolic = diastolic,
                    IsSuccessful = true
                };

                // Пытаемся извлечь пульс
                var pulseMatch = PulsePattern.Match(text);
                if (pulseMatch.Success && int.TryParse(pulseMatch.Groups[1].Value, out var pulse))
                {
                    if (pulse >= 30 && pulse <= 250)
                    {
                        result.Pulse = pulse;
                    }
                }

                return result;
            }
        }

        // Если есть ключевое слово для давления, но не найден паттерн
        if (hasKeyword)
        {
            _logger.LogDebug("Найдено ключевое слово давления, но не удалось распознать формат");
        }

        return null;
    }

    /// <summary>
    /// Проверить, состоит ли текст только из числа с опциональными единицами измерения.
    /// </summary>
    private static bool OnlyNumberWithOptionalUnits(string text)
    {
        // Удаляем пробелы и проверяем, что осталось только число и опциональные единицы
        var cleaned = Regex.Replace(text, @"\s+", "");
        return Regex.IsMatch(cleaned, @"^[\d\.,]+(?:ммоль|mmol)?$", RegexOptions.IgnoreCase);
    }

    /// <summary>
    /// Извлечь время суток из текста
    /// </summary>
    private static DateTime? ExtractTimeOfDay(string text)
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
                var hour = pattern.Value;
                return new DateTime(today.Year, today.Month, today.Day, hour, 0, 0, DateTimeKind.Utc);
            }
        }

        return null;
    }
}
