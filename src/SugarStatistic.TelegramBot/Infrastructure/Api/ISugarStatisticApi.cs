using Refit;

namespace SugarStatistic.TelegramBot.Infrastructure.Api;

/// <summary>
/// Refit интерфейс для работы с SugarStatistic API.
/// </summary>
public interface ISugarStatisticApi
{
    /// <summary>
    /// Добавить измерение сахара в кровь.
    /// </summary>
    /// <param name="measurement">Данные измерения.</param>
    /// <returns>Созданное измерение.</returns>
    [Post("/api/SugarMeasurement/Create")]
    Task<SugarMeasurementResponseDto> CreateSugarMeasurementAsync([Body] SugarMeasurementDto measurement);

    /// <summary>
    /// Получить все измерения сахара пользователя.
    /// </summary>
    /// <param name="userEmail">Email пользователя.</param>
    /// <returns>Список измерений.</returns>
    [Get("/api/SugarMeasurement/ByUser/{userEmail}")]
    Task<List<SugarMeasurementResponseDto>> GetSugarMeasurementsByUserAsync(string userEmail);

    /// <summary>
    /// Добавить измерение артериального давления.
    /// </summary>
    /// <param name="measurement">Данные измерения.</param>
    /// <returns>Созданное измерение.</returns>
    [Post("/api/PressureMeasurement/Create")]
    Task<PressureMeasurementResponseDto> CreatePressureMeasurementAsync([Body] PressureMeasurementDto measurement);

    /// <summary>
    /// Получить все измерения давления пользователя.
    /// </summary>
    /// <param name="userEmail">Email пользователя.</param>
    /// <returns>Список измерений.</returns>
    [Get("/api/PressureMeasurement/ByUser/{userEmail}")]
    Task<List<PressureMeasurementResponseDto>> GetPressureMeasurementsByUserAsync(string userEmail);
}
