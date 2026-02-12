using Microsoft.AspNetCore.Mvc;
using Moq;
using UrlShortener.Controllers;
using UrlShortener.Models;
using UrlShortener.Services;
using Xunit;

namespace UrlShortener.Tests.Controllers;

/// <summary>
/// Тесты для API контроллера.
/// Проверяют корректность обработки HTTP запросов и валидацию данных.
/// </summary>
public class ApiControllerTests
{
    private readonly Mock<IUrlShortenerService> _mockService;
    private readonly ApiController _controller;

    public ApiControllerTests()
    {
        _mockService = new Mock<IUrlShortenerService>();
        _controller = new ApiController(_mockService.Object);
    }

    [Fact]
    public async Task Create_ValidUrl_ReturnsOk()
    {
        // Arrange
        var request = new CreateUrlRequest { Url = "https://example.com" };
        var shortUrl = new ShortUrl
        {
            Id = 1,
            OriginalUrl = request.Url,
            ShortCode = "abc12345",
            CreatedAt = DateTime.UtcNow,
            ClickCount = 0
        };

        _mockService.Setup(s => s.CreateShortUrlAsync(request.Url))
            .ReturnsAsync(shortUrl);

        // Act
        var result = await _controller.Create(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedUrl = Assert.IsType<ShortUrl>(okResult.Value);
        Assert.Equal(shortUrl.Id, returnedUrl.Id);
    }

    [Fact]
    public async Task Create_EmptyUrl_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateUrlRequest { Url = "" };

        // Act
        var result = await _controller.Create(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Create_InvalidUrl_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateUrlRequest { Url = "not-a-valid-url" };

        // Act
        var result = await _controller.Create(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsOk()
    {
        // Arrange
        var shortUrl = new ShortUrl
        {
            Id = 1,
            OriginalUrl = "https://example.com",
            ShortCode = "abc12345",
            CreatedAt = DateTime.UtcNow,
            ClickCount = 0
        };

        _mockService.Setup(s => s.GetByIdAsync(1))
            .ReturnsAsync(shortUrl);

        // Act
        var result = await _controller.GetById(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedUrl = Assert.IsType<ShortUrl>(okResult.Value);
        Assert.Equal(shortUrl.Id, returnedUrl.Id);
    }

    [Fact]
    public async Task GetById_NonExistingId_ReturnsNotFound()
    {
        // Arrange
        _mockService.Setup(s => s.GetByIdAsync(999))
            .ReturnsAsync((ShortUrl?)null);

        // Act
        var result = await _controller.GetById(999);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Update_ValidRequest_ReturnsNoContent()
    {
        // Arrange
        var request = new UpdateUrlRequest { Url = "https://newexample.com" };
        _mockService.Setup(s => s.UpdateAsync(1, request.Url))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Update(1, request);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Update_NonExistingId_ReturnsNotFound()
    {
        // Arrange
        var request = new UpdateUrlRequest { Url = "https://example.com" };
        _mockService.Setup(s => s.UpdateAsync(999, request.Url))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Update(999, request);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ExistingId_ReturnsNoContent()
    {
        // Arrange
        _mockService.Setup(s => s.DeleteAsync(1))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_NonExistingId_ReturnsNotFound()
    {
        // Arrange
        _mockService.Setup(s => s.DeleteAsync(999))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}
