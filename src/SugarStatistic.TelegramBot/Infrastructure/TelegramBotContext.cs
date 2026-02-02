using Microsoft.EntityFrameworkCore;
using SugarStatistic.TelegramBot.Models;

namespace SugarStatistic.TelegramBot.Infrastructure;

/// <summary>
/// Контекст базы данных Telegram бота (SQLite).
/// </summary>
public class TelegramBotContext : DbContext
{
    /// <summary>
    /// Пользователи бота.
    /// </summary>
    public DbSet<TelegramUser> TelegramUsers { get; set; }

    /// <summary>
    /// Чаты бота.
    /// </summary>
    public DbSet<TelegramChat> TelegramChats { get; set; }

    /// <summary>
    /// Конструктор с опциями.
    /// </summary>
    public TelegramBotContext(DbContextOptions<TelegramBotContext> options)
        : base(options)
    {
    }

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // TelegramUser configuration
        modelBuilder.Entity<TelegramUser>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.TelegramId).IsUnique();
            entity.HasIndex(e => e.Email);

            entity.Property(e => e.TelegramId).IsRequired();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Username).HasMaxLength(256);
            entity.Property(e => e.FirstName).HasMaxLength(256);
            entity.Property(e => e.LastName).HasMaxLength(256);
            entity.Property(e => e.LanguageCode).HasMaxLength(10);
        });

        // TelegramChat configuration
        modelBuilder.Entity<TelegramChat>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ChatId).IsUnique();

            entity.Property(e => e.ChatId).IsRequired();
            entity.Property(e => e.ChatType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(256);

            // Внешний ключ
            entity.HasOne(e => e.TelegramUser)
                .WithMany(u => u.Chats)
                .HasForeignKey(e => e.TelegramUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    /// <inheritdoc/>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Автоматическое обновление timestamp
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                // Для новых сущностей устанавливаем CreatedAt
                if (entry.Entity is TelegramUser user && user.CreatedAt == default)
                {
                    user.CreatedAt = DateTime.UtcNow;
                }
                else if (entry.Entity is TelegramChat chat && chat.CreatedAt == default)
                {
                    chat.CreatedAt = DateTime.UtcNow;
                }
            }

            // Всегда обновляем LastUpdate при изменении
            if (entry.Entity is TelegramUser userEntity)
            {
                userEntity.LastUpdate = DateTime.UtcNow;
            }
            else if (entry.Entity is TelegramChat chatEntity)
            {
                chatEntity.LastUpdate = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
