using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.Models;
using UrlShortener.Services;
using Xunit;

namespace UrlShortener.Tests.Services;

/// <summary>
/// Тесты для сервиса сокращения URL.
/// Проверяют корректность работы основных операций с сокращенными ссылками.
/// </summary>
public class UrlShortenerServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly IUrlShortenerService _service;

    public UrlShortenerServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _service = new UrlShortenerService(_context);
    }

    [Fact]
    public async Task CreateShortUrlAsync_ValidUrl_CreatesShortUrl()
    {
        // Arrange
        var originalUrl = "https://example.com";

        // Act
        var result = await _service.CreateShortUrlAsync(originalUrl);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(originalUrl, result.OriginalUrl);
        Assert.NotEmpty(result.ShortCode);
        Assert.Equal(8, result.ShortCode.Length);
        Assert.Equal(0, result.ClickCount);
    }

    [Fact]
    public async Task CreateShortUrlAsync_DuplicateUrl_ReturnsExisting()
    {
        // Arrange
        var originalUrl = "https://example.com";
        var first = await _service.CreateShortUrlAsync(originalUrl);

        // Act
        var second = await _service.CreateShortUrlAsync(originalUrl);

        // Assert
        Assert.Equal(first.Id, second.Id);
        Assert.Equal(first.ShortCode, second.ShortCode);
    }

    [Fact]
    public async Task CreateShortUrlAsync_GeneratesUniqueCodes()
    {
        // Arrange
        var urls = new List<string>
        {
            "https://example1.com",
            "https://example2.com",
            "https://example3.com"
        };

        // Act
        var results = new List<ShortUrl>();
        foreach (var url in urls)
        {
            results.Add(await _service.CreateShortUrlAsync(url));
        }

        // Assert
        var codes = results.Select(r => r.ShortCode).ToList();
        Assert.Equal(codes.Count, codes.Distinct().Count());
    }

    [Fact]
    public async Task GetByShortCodeAsync_ExistingCode_ReturnsShortUrl()
    {
        // Arrange
        var originalUrl = "https://example.com";
        var created = await _service.CreateShortUrlAsync(originalUrl);

        // Act
        var result = await _service.GetByShortCodeAsync(created.ShortCode);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(created.Id, result.Id);
        Assert.Equal(originalUrl, result.OriginalUrl);
    }

    [Fact]
    public async Task GetByShortCodeAsync_NonExistingCode_ReturnsNull()
    {
        // Act
        var result = await _service.GetByShortCodeAsync("nonexistent");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllUrls()
    {
        // Arrange
        await _service.CreateShortUrlAsync("https://example1.com");
        await _service.CreateShortUrlAsync("https://example2.com");

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task UpdateAsync_ExistingId_UpdatesUrl()
    {
        // Arrange
        var created = await _service.CreateShortUrlAsync("https://example.com");
        var newUrl = "https://newexample.com";

        // Act
        var result = await _service.UpdateAsync(created.Id, newUrl);

        // Assert
        Assert.True(result);
        var updated = await _service.GetByIdAsync(created.Id);
        Assert.Equal(newUrl, updated.OriginalUrl);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingId_ReturnsFalse()
    {
        // Act
        var result = await _service.UpdateAsync(999, "https://example.com");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_DeletesUrl()
    {
        // Arrange
        var created = await _service.CreateShortUrlAsync("https://example.com");

        // Act
        var result = await _service.DeleteAsync(created.Id);

        // Assert
        Assert.True(result);
        var deleted = await _service.GetByIdAsync(created.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingId_ReturnsFalse()
    {
        // Act
        var result = await _service.DeleteAsync(999);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task IncrementClickCountAsync_IncrementsCount()
    {
        // Arrange
        var created = await _service.CreateShortUrlAsync("https://example.com");
        var initialCount = created.ClickCount;

        // Act
        await _service.IncrementClickCountAsync(created.ShortCode);
        await _service.IncrementClickCountAsync(created.ShortCode);

        // Assert
        var updated = await _service.GetByShortCodeAsync(created.ShortCode);
        Assert.Equal(initialCount + 2, updated.ClickCount);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
