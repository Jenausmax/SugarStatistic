namespace SugarStatistic.TelegramBot.Models;

/// <summary>
/// Пользователь Telegram бота.
/// </summary>
public class TelegramUser
{
    /// <summary>
    /// Уникальный идентификатор пользователя.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Уникальный идентификатор пользователя в Telegram.
    /// </summary>
    public long TelegramId { get; set; }

    /// <summary>
    /// Имя пользователя (username в Telegram, может быть null).
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// Имя пользователя (first name).
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// Фамилия пользователя (last name, может быть null).
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// Email пользователя для связи с SugarStatistic API.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Язык кода пользователя (ISO 639-1).
    /// </summary>
    public string? LanguageCode { get; set; }

    /// <summary>
    /// Признак того, что пользователь удалён (мягкое удаление).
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

    // Навигационные свойства
    /// <summary>
    /// Чаты, связанные с пользователем.
    /// </summary>
    public ICollection<TelegramChat> Chats { get; set; } = new List<TelegramChat>();
}
