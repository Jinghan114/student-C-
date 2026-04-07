using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace BookWarehouse.Web.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IHttpClientFactory httpFactory, ILogger<HomeController> logger)
    {
        _httpFactory = httpFactory;
        _logger = logger;
    }

    /// <summary>
    /// 首次打开页面时请求目录服务；目录服务在 Redis 无数据时会写入缓存。
    /// </summary>
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var client = _httpFactory.CreateClient("Catalog");
        CatalogDashboardVm? dashboard = null;
        IReadOnlyList<BookRowVm>? books = null;

        try
        {
            var dashTask = client.GetFromJsonAsync<CatalogDashboardVm>(
                "api/catalog/dashboard",
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                ct);
            var booksTask = client.GetFromJsonAsync<IReadOnlyList<BookRowVm>>(
                "api/books",
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                ct);
            await Task.WhenAll(dashTask, booksTask);
            dashboard = await dashTask;
            books = await booksTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "调用 Catalog API 失败，请确认 SQL Server / Redis / Catalog 服务已启动");
            ViewBag.Error = "无法连接图书目录服务。若使用 Docker，请先执行 docker compose up。";
        }

        return View(new HomePageVm(dashboard, books ?? Array.Empty<BookRowVm>()));
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}

public record CatalogDashboardVm(
    int TotalBooks,
    int TotalWarehouses,
    int TotalStockUnits,
    DateTimeOffset GeneratedAtUtc,
    bool FromCache);

public record BookRowVm(
    int Id,
    string Title,
    string Author,
    string Isbn,
    decimal Price,
    int TotalQuantity);

public record HomePageVm(CatalogDashboardVm? Dashboard, IReadOnlyList<BookRowVm> Books);
