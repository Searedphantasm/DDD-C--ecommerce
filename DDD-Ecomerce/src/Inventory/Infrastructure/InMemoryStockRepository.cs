using System.Collections.Generic;
using System.Threading.Tasks;
using DDD_Ecomerce.Inventory.Application.Ports;
using DDD_Ecomerce.Inventory.Domain;

namespace DDD_Ecomerce.Inventory.Infrastructure;
//* SKU = Stock Keeping Unit
public sealed class InMemoryStockRepository : IStockRepository
{
    private readonly Dictionary<SkuId, StockItem> _storage = new();
    private readonly object _lock = new();

    public Task<StockItem?> Get(SkuId skuId)
    {
        lock (_lock)
        {
            _storage.TryGetValue(skuId, out var stockItem);
            return Task.FromResult(stockItem);
        }
    }

    public Task Save(StockItem stockItem)
    {
        lock (_lock)
        {
            _storage[stockItem.SkuId] = stockItem;
        }

        return Task.CompletedTask;
    }
}
