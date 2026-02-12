using Microsoft.AspNetCore.Mvc;
using UrlShortener.Services;

namespace UrlShortener.Controllers;

/// <summary>
/// Контроллер для обработки редиректов по коротким ссылкам.
/// При переходе по короткой ссылке увеличивает счетчик переходов и перенаправляет на оригинальный URL.
/// </summary>
public class RedirectController : ControllerBase
{
    private readonly IUrlShortenerService _urlShortenerService;
    private readonly ILogger<RedirectController> _logger;

    public RedirectController(
        IUrlShortenerService urlShortenerService,
        ILogger<RedirectController> logger)
    {
        _urlShortenerService = urlShortenerService;
        _logger = logger;
    }

    /// <summary>
    /// Обрабатывает переход по короткой ссылке.
    /// Используется асинхронное увеличение счетчика для оптимизации производительности.
    /// </summary>
    [HttpGet("{shortCode}")]
    public async Task<IActionResult> RedirectToUrl(string shortCode)
    {
        if (string.IsNullOrWhiteSpace(shortCode))
        {
            return BadRequest();
        }

        var shortUrl = await _urlShortenerService.GetByShortCodeAsync(shortCode);
        if (shortUrl == null)
        {
            return NotFound();
        }

        // Увеличиваем счетчик перед редиректом для гарантии обновления
        try
        {
            await _urlShortenerService.IncrementClickCountAsync(shortCode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при увеличении счетчика для {ShortCode}", shortCode);
            // Продолжаем выполнение даже при ошибке счетчика
        }

        return Redirect(shortUrl.OriginalUrl);
    }
}
