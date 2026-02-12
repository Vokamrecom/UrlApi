using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Models;

/// <summary>
/// Модель для хранения информации о сокращенной ссылке.
/// </summary>
public class ShortUrl
{
    public int Id { get; set; }

    [Required]
    [MaxLength(2048)]
    public string OriginalUrl { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string ShortCode { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ClickCount { get; set; } = 0;
}
