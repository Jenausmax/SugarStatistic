using Microsoft.EntityFrameworkCore;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Data;

/// <summary>
/// Интерфейс для абстракции контекста базы данных.
/// Позволяет переключаться между PostgreSQL и SQLite реализациями.
/// </summary>
public interface ISugarStatisticContext
{
    /// <summary>
    /// Таблица измерений давления.
    /// </summary>
    DbSet<PressureMeasurement> PressureMeasurements { get; set; }

    /// <summary>
    /// Таблица измерений сахара.
    /// </summary>
    DbSet<SugarMeasurement> SugarMeasurements { get; set; }

    /// <summary>
    /// Таблица пользователей.
    /// </summary>
    DbSet<User> Users { get; set; }

    /// <summary>
    /// Асинхронное сохранение изменений в базе данных.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
