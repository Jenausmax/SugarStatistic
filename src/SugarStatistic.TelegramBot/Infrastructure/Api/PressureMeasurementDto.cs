namespace SugarStatistic.TelegramBot.Infrastructure.Api;

/// <summary>
/// DTO для создания измерения артериального давления.
/// </summary>
public record PressureMeasurementDto
{
    /// <summary>
    /// Дата и время измерения.
    /// </summary>
    public DateTime DateTime { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// Описание (опционально).
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Email пользователя (обязательно).
    /// </summary>
    public string UserEmail { get; init; } = string.Empty;

    /// <summary>
    /// Систолическое давление (верхнее).
    /// </summary>
    public int UpperPressure { get; init; }

    /// <summary>
    /// Диастолическое давление (нижнее).
    /// </summary>
    public int LowerPressure { get; init; }
}

/// <summary>
/// DTO ответа от API с созданным измерением давления.
/// </summary>
public record PressureMeasurementResponseDto
{
    /// <summary>
    /// ID измерения.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Дата и время измерения.
    /// </summary>
    public DateTime DateTime { get; init; }

    /// <summary>
    /// Описание.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Email пользователя.
    /// </summary>
    public string UserEmail { get; init; } = string.Empty;

    /// <summary>
    /// Систолическое давление.
    /// </summary>
    public int UpperPressure { get; init; }

    /// <summary>
    /// Диастолическое давление.
    /// </summary>
    public int LowerPressure { get; init; }
}
