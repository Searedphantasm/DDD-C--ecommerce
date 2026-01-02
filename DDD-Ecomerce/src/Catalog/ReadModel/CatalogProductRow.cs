using System;

namespace DDD_Ecomerce.Catalog.ReadModel;

public sealed class CatalogProductRow
{
    public Guid Id { get; init; }
    public Guid SkuId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public uint CurrentPrice { get; init; }
    public bool IsAvailable { get; set; }
    public bool IsLowStock { get; set; }
    public bool IsOutOfStock { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
