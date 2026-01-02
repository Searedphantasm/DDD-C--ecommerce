using System.Threading.Tasks;
using DDD_Ecomerce.Inventory.Domain;

namespace DDD_Ecomerce.Inventory.Application.Ports;

public interface IStockRepository
{
    Task<StockItem?> Get(SkuId skuId);
    Task Save(StockItem stockItem);
}

public interface IEventPublisher
{
    Task Publish<TEvent>(TEvent @event) where TEvent : notnull;
    void Subscribe<TEvent>(Func<TEvent, Task> handler) where TEvent : notnull;
}
