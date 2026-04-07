using BookWarehouse.Catalog.Api.Entities;

namespace BookWarehouse.Catalog.Api.Data;

public static class CatalogDbSeeder
{
    public static async Task SeedAsync(CatalogDbContext db, CancellationToken ct = default)
    {
        if (await db.Books.AnyAsync(ct))
            return;

        var w1 = new Warehouse { Name = "华东一号仓", Region = "上海" };
        var w2 = new Warehouse { Name = "华北中心仓", Region = "北京" };
        db.Warehouses.AddRange(w1, w2);
        await db.SaveChangesAsync(ct);

        var books = new[]
        {
            new Book { Title = "深入理解计算机系统", Author = "Randal E. Bryant", Isbn = "9787111544937", Price = 139m, CreatedAt = DateTimeOffset.UtcNow },
            new Book { Title = "CLR via C#", Author = "Jeffrey Richter", Isbn = "9787302448030", Price = 128m, CreatedAt = DateTimeOffset.UtcNow },
            new Book { Title = "设计模式", Author = "Gang of Four", Isbn = "9787111075752", Price = 45m, CreatedAt = DateTimeOffset.UtcNow },
        };
        db.Books.AddRange(books);
        await db.SaveChangesAsync(ct);

        db.StockItems.AddRange(
            new StockItem { BookId = books[0].Id, WarehouseId = w1.Id, Quantity = 120 },
            new StockItem { BookId = books[0].Id, WarehouseId = w2.Id, Quantity = 80 },
            new StockItem { BookId = books[1].Id, WarehouseId = w1.Id, Quantity = 45 },
            new StockItem { BookId = books[2].Id, WarehouseId = w2.Id, Quantity = 200 }
        );
        await db.SaveChangesAsync(ct);
    }
}
