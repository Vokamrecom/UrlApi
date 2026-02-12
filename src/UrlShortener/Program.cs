using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using UrlShortener.Data;
using UrlShortener.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IUrlShortenerService, UrlShortenerService>();

var app = builder.Build();

// Автоматическое применение миграций при запуске
// Migrate() создаст БД и таблицы, если их нет, и применит все непримененные миграции
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        if (!dbContext.Database.CanConnect())
        {
            logger.LogError("Не удается подключиться к базе данных");
            throw new Exception("Не удается подключиться к базе данных");
        }
        
        dbContext.Database.Migrate();
        logger.LogInformation("База данных инициализирована");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Ошибка при инициализации базы данных: {Message}", ex.Message);
        
        // Fallback: если миграции не работают, используем EnsureCreated
        try
        {
            dbContext.Database.EnsureCreated();
            logger.LogInformation("Таблицы созданы через EnsureCreated");
        }
        catch (Exception ensureEx)
        {
            logger.LogError(ensureEx, "Ошибка при создании таблиц: {Message}", ensureEx.Message);
            if (app.Environment.IsDevelopment())
            {
                throw;
            }
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Маршрут для редиректа должен быть до MapRazorPages, чтобы короткие коды обрабатывались первыми
app.MapControllerRoute(
    name: "redirect",
    pattern: "{shortCode}",
    defaults: new { controller = "Redirect", action = "RedirectToUrl" },
    constraints: new { shortCode = @"^[A-Za-z0-9_-]{6,20}$" }
);

app.MapRazorPages();
app.MapControllers();

app.Run();
