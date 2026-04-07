using System.Text.Json;
using BookWarehouse.Catalog.Api.Data;
using BookWarehouse.Catalog.Api.Models;
using Microsoft.Extensions.Caching.Distributed;

namespace BookWarehouse.Catalog.Api.Services;

public class CatalogCacheService : ICatalogCacheService
{
    private const string DashboardKey = "bw:catalog:dashboard:v1";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly CatalogDbContext _db;
    private readonly IDistributedCache _cache;
    private readonly ILogger<CatalogCacheService> _logger;

    public CatalogCacheService(
        CatalogDbContext db,
        IDistributedCache cache,
        ILogger<CatalogCacheService> logger)
    {
        _db = db;
        _cache = cache;
        _logger = logger;
    }

    public async Task<CatalogDashboardDto> GetDashboardAsync(CancellationToken ct = default)
    {
        var cached = await _cache.GetStringAsync(DashboardKey, ct);
        if (!string.IsNullOrEmpty(cached))
        {
            try
            {
                var dto = JsonSerializer.Deserialize<CachedDashboardPayload>(cached, JsonOptions);
                if (dto is not null)
                {
                    return new CatalogDashboardDto(
                        dto.TotalBooks,
                        dto.TotalWarehouses,
                        dto.TotalStockUnits,
                        dto.GeneratedAtUtc,
                        FromCache: true);
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Invalid dashboard cache payload, rebuilding");
            }
        }

        var totalBooks = await _db.Books.CountAsync(ct);
        var totalWarehouses = await _db.Warehouses.CountAsync(ct);
        var totalStockUnits = await _db.StockItems.SumAsync(s => (int?)s.Quantity, ct) ?? 0;
        var generated = DateTimeOffset.UtcNow;

        var payload = new CachedDashboardPayload
        {
            TotalBooks = totalBooks,
            TotalWarehouses = totalWarehouses,
            TotalStockUnits = totalStockUnits,
            GeneratedAtUtc = generated
        };

        var json = JsonSerializer.Serialize(payload, JsonOptions);
        await _cache.SetStringAsync(
            DashboardKey,
            json,
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30) },
            ct);

        _logger.LogInformation("Dashboard snapshot written to Redis (first load or cache miss)");

        return new CatalogDashboardDto(totalBooks, totalWarehouses, totalStockUnits, generated, FromCache: false);
    }

    private sealed class CachedDashboardPayload
    {
        public int TotalBooks { get; set; }
        public int TotalWarehouses { get; set; }
        public int TotalStockUnits { get; set; }
        public DateTimeOffset GeneratedAtUtc { get; set; }
    }
}
