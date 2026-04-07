using BookWarehouse.Catalog.Api.Data;
using BookWarehouse.Catalog.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var sqlConn = builder.Configuration.GetConnectionString("Catalog")
    ?? "Server=localhost,1433;Database=BookWarehouse;User Id=sa;Password=Your_password123;TrustServerCertificate=True;";

builder.Services.AddDbContext<CatalogDbContext>(o => o.UseSqlServer(sqlConn));

var redisConn = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
builder.Services.AddStackExchangeRedisCache(o => o.Configuration = redisConn);

builder.Services.AddScoped<ICatalogCacheService, CatalogCacheService>();

builder.Services.AddCors(o =>
{
    o.AddDefaultPolicy(p =>
    {
        p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
    });
});

var app = builder.Build();

app.UseCors();
app.MapControllers();

for (var attempt = 0; attempt < 15; attempt++)
{
    try
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        await db.Database.EnsureCreatedAsync();
        await CatalogDbSeeder.SeedAsync(db);
        break;
    }
    catch (Exception ex) when (attempt < 14)
    {
        var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
        logger.LogWarning(ex, "数据库尚未就绪，3 秒后重试 ({Attempt}/15)", attempt + 1);
        await Task.Delay(TimeSpan.FromSeconds(3));
    }
}

app.Run();
