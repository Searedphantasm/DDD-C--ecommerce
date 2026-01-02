using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DDD_Ecomerce.Catalog.Application.Ports;
using DDD_Ecomerce.Catalog.ReadModel;

namespace DDD_Ecomerce.Catalog.Infrastructure;

public sealed class InMemoryCatalogReadModelRepository : ICatalogReadModelRepository
{
    private readonly Dictionary<Guid, CatalogProductRow> _storage = new();
    private readonly object _lock = new();

    public Task UpdateStockFlags(Guid skuId, bool isLowStock, bool isOutOfStock)
    {
        lock (_lock)
        {
            if (_storage.TryGetValue(skuId, out var row))
            {
                row.IsLowStock = isLowStock;
                row.IsOutOfStock = isOutOfStock;
                row.UpdatedAt = DateTime.UtcNow;
            }
        }

        return Task.CompletedTask;
    }

    public void Seed(CatalogProductRow productRow)
    {
        lock (_lock)
        {
            _storage[productRow.SkuId] = productRow;
        }
    }

    public CatalogProductRow? GetBySku(Guid skuId)
    {
        lock (_lock)
        {
            _storage.TryGetValue(skuId, out var row);
            return row;
        }
    }
}
