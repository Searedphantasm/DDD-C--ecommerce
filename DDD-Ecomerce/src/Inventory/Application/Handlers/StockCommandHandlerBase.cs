using System.Threading.Tasks;
using DDD_Ecomerce.Inventory.Application.Ports;
using DDD_Ecomerce.Inventory.Domain;

namespace DDD_Ecomerce.Inventory.Application.Handlers;

public abstract class StockCommandHandlerBase
{
    protected readonly IStockRepository StockRepository;
    protected readonly IEventPublisher EventPublisher;

    protected StockCommandHandlerBase(IStockRepository stockRepository, IEventPublisher eventPublisher)
    {
        StockRepository = stockRepository;
        EventPublisher = eventPublisher;
    }

    protected async Task<StockItem> LoadOrCreate(SkuId skuId)
    {
        var existing = await StockRepository.Get(skuId);
        return existing ?? new StockItem(skuId);
    }

    protected async Task PublishAndClearEvents(StockItem stockItem)
    {
        await StockRepository.Save(stockItem);
        foreach (var domainEvent in stockItem.DomainEvents)
        {
            await EventPublisher.Publish(domainEvent);
        }

        stockItem.ClearDomainEvents();
    }
}
