using Microsoft.EntityFrameworkCore;
using UrlShortener.Models;

namespace UrlShortener.Data;

/// <summary>
/// Контекст базы данных для работы с сокращенными URL.
/// Используется Entity Framework Core для доступа к данным MySQL.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ShortUrl> ShortUrls { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Уникальный индекс на ShortCode для быстрого поиска при редиректе
        modelBuilder.Entity<ShortUrl>()
            .HasIndex(u => u.ShortCode)
            .IsUnique();
    }
}
