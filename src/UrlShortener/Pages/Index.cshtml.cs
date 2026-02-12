using Microsoft.AspNetCore.Mvc.RazorPages;
using UrlShortener.Models;
using UrlShortener.Services;

namespace UrlShortener.Pages;

public class IndexModel : PageModel
{
    private readonly IUrlShortenerService _urlShortenerService;

    public IndexModel(IUrlShortenerService urlShortenerService)
    {
        _urlShortenerService = urlShortenerService;
    }

    public List<ShortUrl> ShortUrls { get; set; } = new();

    public async Task OnGetAsync()
    {
        ShortUrls = await _urlShortenerService.GetAllAsync();
    }
}
