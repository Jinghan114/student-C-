namespace BookWarehouse.Catalog.Api.Models;

public record CatalogDashboardDto(
    int TotalBooks,
    int TotalWarehouses,
    int TotalStockUnits,
    DateTimeOffset GeneratedAtUtc,
    bool FromCache);
