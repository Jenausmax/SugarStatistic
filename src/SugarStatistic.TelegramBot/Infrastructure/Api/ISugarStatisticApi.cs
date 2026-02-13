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
    /// <returns>ID созданного измерения.</returns>
    [Post("/api/SugarMeasurement/Create")]
    Task<int> CreateSugarMeasurementAsync([Body] SugarMeasurementDto measurement);

    // TODO: Добавить получение измерений когда понадобится
    // [Get("/api/SugarMeasurement/ByUser/{userEmail}")]
    // Task<List<SugarMeasurementResponseDto>> GetSugarMeasurementsByUserAsync(string userEmail);

    /// <summary>
    /// Добавить измерение артериального давления.
    /// </summary>
    /// <param name="measurement">Данные измерения.</param>
    /// <returns>ID созданного измерения.</returns>
    [Post("/api/PressureMeasurement/Create")]
    Task<int> CreatePressureMeasurementAsync([Body] PressureMeasurementDto measurement);

    // TODO: Добавить получение измерений когда понадобится
    // [Get("/api/PressureMeasurement/ByUser/{userEmail}")]
    // Task<List<PressureMeasurementResponseDto>> GetPressureMeasurementsByUserAsync(string userEmail);
}
