using UrlShortener.Models;

namespace UrlShortener.Services;

/// <summary>
/// Интерфейс сервиса для работы с сокращенными URL.
/// </summary>
public interface IUrlShortenerService
{
    Task<ShortUrl> CreateShortUrlAsync(string originalUrl);
    Task<ShortUrl?> GetByShortCodeAsync(string shortCode);
    Task<ShortUrl?> GetByIdAsync(int id);
    Task<List<ShortUrl>> GetAllAsync();
    Task<bool> UpdateAsync(int id, string newOriginalUrl);
    Task<bool> DeleteAsync(int id);
    Task IncrementClickCountAsync(string shortCode);
}
