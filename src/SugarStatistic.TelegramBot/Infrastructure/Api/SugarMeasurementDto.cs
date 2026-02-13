namespace SugarStatistic.TelegramBot.Infrastructure.Api;

/// <summary>
/// DTO для создания измерения сахара.
/// </summary>
public record SugarMeasurementDto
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
    /// Значение сахара в крови (ммоль/л).
    /// </summary>
    public double Value { get; init; }

    /// <summary>
    /// Время после еды (опционально): BeforeEating, After1Hour, After2Hours.
    /// </summary>
    public int? TimesAfterEating { get; init; }
}

/// <summary>
/// DTO ответа от API с созданным измерением сахара.
/// </summary>
public record SugarMeasurementResponseDto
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
    /// Значение сахара.
    /// </summary>
    public double Value { get; init; }

    /// <summary>
    /// Время после еды.
    /// </summary>
    public int? TimesAfterEating { get; init; }
}
