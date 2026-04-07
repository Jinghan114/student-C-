using BookWarehouse.Catalog.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookWarehouse.Catalog.Api.Controllers;

[ApiController]
[Route("api/catalog")]
public class CatalogController : ControllerBase
{
    private readonly ICatalogCacheService _cacheService;

    public CatalogController(ICatalogCacheService cacheService)
    {
        _cacheService = cacheService;
    }

    /// <summary>
    /// 首页统计：优先读 Redis，未命中时查 SQL Server 并写入 Redis。
    /// </summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(CancellationToken ct)
    {
        var dto = await _cacheService.GetDashboardAsync(ct);
        return Ok(dto);
    }
}
