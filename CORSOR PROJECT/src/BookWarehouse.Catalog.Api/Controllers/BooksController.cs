using BookWarehouse.Catalog.Api.Data;
using BookWarehouse.Catalog.Api.Entities;
using BookWarehouse.Catalog.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookWarehouse.Catalog.Api.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly CatalogDbContext _db;

    public BooksController(CatalogDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BookListItemDto>>> List(CancellationToken ct)
    {
        var rows = await _db.Books
            .AsNoTracking()
            .Select(b => new BookListItemDto(
                b.Id,
                b.Title,
                b.Author,
                b.Isbn,
                b.Price,
                b.StockItems.Sum(s => s.Quantity)))
            .OrderBy(b => b.Title)
            .ToListAsync(ct);
        return Ok(rows);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Book>> Get(int id, CancellationToken ct)
    {
        var book = await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, ct);
        if (book is null)
            return NotFound();
        return Ok(book);
    }

    public record CreateBookRequest(string Title, string Author, string Isbn, decimal Price);

    [HttpPost]
    public async Task<ActionResult<Book>> Create([FromBody] CreateBookRequest body, CancellationToken ct)
    {
        var book = new Book
        {
            Title = body.Title.Trim(),
            Author = body.Author.Trim(),
            Isbn = body.Isbn.Trim(),
            Price = body.Price,
            CreatedAt = DateTimeOffset.UtcNow
        };
        _db.Books.Add(book);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Get), new { id = book.Id }, book);
    }
}
