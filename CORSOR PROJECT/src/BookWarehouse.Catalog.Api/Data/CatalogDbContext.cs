using BookWarehouse.Catalog.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookWarehouse.Catalog.Api.Data;

public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<StockItem> StockItems => Set<StockItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(e =>
        {
            e.HasIndex(x => x.Isbn).IsUnique();
            e.Property(x => x.Title).HasMaxLength(256);
            e.Property(x => x.Author).HasMaxLength(128);
            e.Property(x => x.Isbn).HasMaxLength(32);
            e.Property(x => x.Price).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Warehouse>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(128);
            e.Property(x => x.Region).HasMaxLength(64);
        });

        modelBuilder.Entity<StockItem>(e =>
        {
            e.HasIndex(x => new { x.BookId, x.WarehouseId }).IsUnique();
            e.HasOne(x => x.Book).WithMany(x => x.StockItems).HasForeignKey(x => x.BookId);
            e.HasOne(x => x.Warehouse).WithMany(x => x.StockItems).HasForeignKey(x => x.WarehouseId);
        });
    }
}
