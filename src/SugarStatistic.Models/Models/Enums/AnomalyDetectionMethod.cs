namespace SugarStatistic.Models.Models.Enums;

/// <summary>
/// Метод обнаружения аномалии.
/// </summary>
public enum AnomalyDetectionMethod
{
    /// <summary>
    /// Обнаружено по медицинским порогам.
    /// </summary>
    Medical = 0,

    /// <summary>
    /// Обнаружено по статистическому отклонению от личной нормы (IQR).
    /// </summary>
    Statistical = 1
}
