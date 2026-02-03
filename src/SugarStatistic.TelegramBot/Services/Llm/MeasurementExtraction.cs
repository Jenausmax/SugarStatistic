namespace SugarStatistic.TelegramBot.Services.Llm;

/// <summary>
/// Результат извлечения измерения из текста
/// </summary>
public class MeasurementExtraction
{
    /// <summary>
    /// Тип измерения
    /// </summary>
    public MeasurementType MeasurementType { get; set; }

    /// <summary>
    /// Уровень сахара (ммоль/л)
    /// </summary>
    public decimal? SugarLevel { get; set; }

    /// <summary>
    /// Систолическое давление (мм рт. ст.)
    /// </summary>
    public int? Systolic { get; set; }

    /// <summary>
    /// Диастолическое давление (мм рт. ст.)
    /// </summary>
    public int? Diastolic { get; set; }

    /// <summary>
    /// Пульс (уд/мин)
    /// </summary>
    public int? Pulse { get; set; }

    /// <summary>
    /// Дата/время измерения (если указано)
    /// </summary>
    public DateTime? MeasurementDateTime { get; set; }

    /// <summary>
    /// Дополнительные заметки
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Успешно ли извлечены данные
    /// </summary>
    public bool IsSuccessful { get; set; }

    /// <summary>
    /// Сообщение об ошибке (если не удалось извлечь)
    /// </summary>
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Тип измерения
/// </summary>
public enum MeasurementType
{
    /// <summary>
    /// Не определено
    /// </summary>
    Unknown,

    /// <summary>
    /// Уровень сахара в крови
    /// </summary>
    Sugar,

    /// <summary>
    /// Артериальное давление
    /// </summary>
    Pressure
}
