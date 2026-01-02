using System.Threading.Tasks;
using DDD_Ecomerce.Inventory.Application.Commands;
using DDD_Ecomerce.Inventory.Application.Ports;
using DDD_Ecomerce.Inventory.Domain;

namespace DDD_Ecomerce.Inventory.Application.Handlers;

public sealed class SetStockQuantityHandler : StockCommandHandlerBase
{
    public SetStockQuantityHandler(IStockRepository stockRepository, IEventPublisher eventPublisher) : base(stockRepository, eventPublisher)
    {
    }

    public async Task Handle(SetStockQuantity command)
    {
        var stockItem = await LoadOrCreate(command.SkuId);
        stockItem.SetQuantity(command.Quantity);
        await PublishAndClearEvents(stockItem);
    }
}
