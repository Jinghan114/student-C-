using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace BookWarehouse.Web.Controllers;

public class BooksController : Controller
{
    private readonly IHttpClientFactory _httpFactory;

    public BooksController(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    [HttpGet]
    public IActionResult Create() => View();

    public record CreateForm(string Title, string Author, string Isbn, decimal Price);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] CreateForm form, CancellationToken ct)
    {
        var client = _httpFactory.CreateClient("Catalog");
        var payload = new { form.Title, form.Author, form.Isbn, form.Price };
        var res = await client.PostAsJsonAsync("api/books", payload, ct);
        if (!res.IsSuccessStatusCode)
        {
            var body = await res.Content.ReadAsStringAsync(ct);
            ModelState.AddModelError(string.Empty, $"保存失败: {(int)res.StatusCode} {body}");
            return View(form);
        }

        return RedirectToAction("Index", "Home");
    }
}
