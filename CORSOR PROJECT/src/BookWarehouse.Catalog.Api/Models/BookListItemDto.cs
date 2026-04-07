namespace BookWarehouse.Catalog.Api.Models;

public record BookListItemDto(
    int Id,
    string Title,
    string Author,
    string Isbn,
    decimal Price,
    int TotalQuantity);
