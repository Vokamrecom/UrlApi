using Microsoft.AspNetCore.Mvc;
using UrlShortener.Models;
using UrlShortener.Services;

namespace UrlShortener.Controllers;

/// <summary>
/// API контроллер для работы с сокращенными URL.
/// Предоставляет REST API для создания, получения, обновления и удаления ссылок.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ApiController : ControllerBase
{
    private readonly IUrlShortenerService _urlShortenerService;

    public ApiController(IUrlShortenerService urlShortenerService)
    {
        _urlShortenerService = urlShortenerService;
    }

    /// <summary>
    /// Получает все сокращенные URL.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ShortUrl>>> GetAll()
    {
        var urls = await _urlShortenerService.GetAllAsync();
        return Ok(urls);
    }

    /// <summary>
    /// Создает новую сокращенную ссылку.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ShortUrl>> Create([FromBody] CreateUrlRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Url))
        {
            return BadRequest(new { error = "URL не может быть пустым" });
        }

        if (!Uri.TryCreate(request.Url, UriKind.Absolute, out var uri))
        {
            return BadRequest(new { error = "Некорректный формат URL" });
        }

        try
        {
            var shortUrl = await _urlShortenerService.CreateShortUrlAsync(request.Url);
            return Ok(shortUrl);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = $"Ошибка при создании ссылки: {ex.Message}" });
        }
    }

    /// <summary>
    /// Получает информацию о сокращенной ссылке по ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ShortUrl>> GetById(int id)
    {
        var shortUrl = await _urlShortenerService.GetByIdAsync(id);
        if (shortUrl == null)
        {
            return NotFound();
        }
        return Ok(shortUrl);
    }

    /// <summary>
    /// Обновляет оригинальный URL для сокращенной ссылки.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateUrlRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Url))
        {
            return BadRequest(new { error = "URL не может быть пустым" });
        }

        if (!Uri.TryCreate(request.Url, UriKind.Absolute, out var uri))
        {
            return BadRequest(new { error = "Некорректный формат URL" });
        }

        var success = await _urlShortenerService.UpdateAsync(id, request.Url);
        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }

    /// <summary>
    /// Удаляет сокращенную ссылку.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var success = await _urlShortenerService.DeleteAsync(id);
        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }
}

/// <summary>
/// Модель запроса для создания URL.
/// </summary>
public class CreateUrlRequest
{
    public string Url { get; set; } = string.Empty;
}

/// <summary>
/// Модель запроса для обновления URL.
/// </summary>
public class UpdateUrlRequest
{
    public string Url { get; set; } = string.Empty;
}
