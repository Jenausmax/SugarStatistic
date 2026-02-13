namespace SugarStatistic.TelegramBot.Models;

/// <summary>
/// Чат Telegram бота.
/// </summary>
public class TelegramChat
{
    /// <summary>
    /// Уникальный идентификатор чата.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Уникальный идентификатор чата в Telegram.
    /// </summary>
    public long ChatId { get; set; }

    /// <summary>
    /// Тип чата (private, group, supergroup, channel).
    /// </summary>
    public string ChatType { get; set; } = string.Empty;

    /// <summary>
    /// Название чата (для групп/каналов, может быть null для личных сообщений).
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Идентификатор пользователя, связанного с чатом.
    /// </summary>
    public int TelegramUserId { get; set; }

    /// <summary>
    /// Пользователь, связанный с чатом.
    /// </summary>
    public TelegramUser TelegramUser { get; set; } = null!;

    /// <summary>
    /// Признак того, что чат удалён (мягкое удаление).
    /// </summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// Дата и время последнего обновления записи.
    /// </summary>
    public DateTime LastUpdate { get; set; }

    /// <summary>
    /// Дата и время создания записи.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
