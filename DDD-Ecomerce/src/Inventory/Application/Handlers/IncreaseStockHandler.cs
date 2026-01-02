using System.Threading.Tasks;
using DDD_Ecomerce.Inventory.Application.Commands;
using DDD_Ecomerce.Inventory.Application.Ports;
using DDD_Ecomerce.Inventory.Domain;

namespace DDD_Ecomerce.Inventory.Application.Handlers;

public sealed class IncreaseStockHandler : StockCommandHandlerBase
{
    public IncreaseStockHandler(IStockRepository stockRepository, IEventPublisher eventPublisher) : base(stockRepository, eventPublisher)
    {
    }

    public async Task Handle(IncreaseStock command)
    {
        var stockItem = await LoadOrCreate(command.SkuId);
        stockItem.Increase(command.Amount);
        await PublishAndClearEvents(stockItem);
    }
}
