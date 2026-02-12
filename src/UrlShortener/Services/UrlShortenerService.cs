using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.Models;

namespace UrlShortener.Services;

/// <summary>
/// Сервис для работы с сокращенными URL.
/// Реализует бизнес-логику создания, получения и управления сокращенными ссылками.
/// </summary>
public class UrlShortenerService : IUrlShortenerService
{
    private readonly ApplicationDbContext _context;
    private const int ShortCodeLength = 8; // Длина короткого кода
    private const int MaxAttempts = 10; // Максимальное количество попыток генерации уникального кода

    public UrlShortenerService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Создает сокращенную ссылку для указанного URL.
    /// </summary>
    public async Task<ShortUrl> CreateShortUrlAsync(string originalUrl)
    {
        // Возвращаем существующую ссылку для избежания дублирования
        var existing = await _context.ShortUrls
            .FirstOrDefaultAsync(u => u.OriginalUrl == originalUrl);

        if (existing != null)
        {
            return existing;
        }

        string shortCode;
        int attempts = 0;

        do
        {
            shortCode = GenerateShortCode();
            attempts++;

            if (attempts > MaxAttempts)
            {
                throw new InvalidOperationException("Не удалось создать уникальный короткий код после нескольких попыток.");
            }
        }
        while (await _context.ShortUrls.AnyAsync(u => u.ShortCode == shortCode));

        var shortUrl = new ShortUrl
        {
            OriginalUrl = originalUrl,
            ShortCode = shortCode,
            CreatedAt = DateTime.UtcNow,
            ClickCount = 0
        };

        _context.ShortUrls.Add(shortUrl);
        await _context.SaveChangesAsync();

        return shortUrl;
    }

    /// <summary>
    /// Генерирует непредсказуемый короткий код используя криптографически стойкий генератор.
    /// RandomNumberGenerator вместо Random используется для обеспечения непредсказуемости кодов.
    /// </summary>
    private string GenerateShortCode()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_";
        
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        var bytes = new byte[ShortCodeLength];
        rng.GetBytes(bytes);

        var result = new char[ShortCodeLength];
        for (int i = 0; i < ShortCodeLength; i++)
        {
            result[i] = chars[bytes[i] % chars.Length];
        }

        return new string(result);
    }

    public async Task<ShortUrl?> GetByShortCodeAsync(string shortCode)
    {
        return await _context.ShortUrls
            .FirstOrDefaultAsync(u => u.ShortCode == shortCode);
    }

    public async Task<ShortUrl?> GetByIdAsync(int id)
    {
        return await _context.ShortUrls.FindAsync(id);
    }

    public async Task<List<ShortUrl>> GetAllAsync()
    {
        return await _context.ShortUrls
            .OrderByDescending(u => u.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> UpdateAsync(int id, string newOriginalUrl)
    {
        var shortUrl = await _context.ShortUrls.FindAsync(id);
        if (shortUrl == null)
        {
            return false;
        }

        shortUrl.OriginalUrl = newOriginalUrl;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var shortUrl = await _context.ShortUrls.FindAsync(id);
        if (shortUrl == null)
        {
            return false;
        }

        _context.ShortUrls.Remove(shortUrl);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Увеличивает счетчик переходов по ссылке.
    /// </summary>
    public async Task IncrementClickCountAsync(string shortCode)
    {
        await _context.ShortUrls
            .Where(u => u.ShortCode == shortCode)
            .ExecuteUpdateAsync(u => u.SetProperty(x => x.ClickCount, x => x.ClickCount + 1));
    }
}
