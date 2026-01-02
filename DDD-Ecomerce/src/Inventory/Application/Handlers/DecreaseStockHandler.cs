using System;
using System.Threading.Tasks;
using DDD_Ecomerce.Inventory.Application.Commands;
using DDD_Ecomerce.Inventory.Application.Ports;
using DDD_Ecomerce.Inventory.Domain;

namespace DDD_Ecomerce.Inventory.Application.Handlers;

public sealed class DecreaseStockHandler : StockCommandHandlerBase
{
    public DecreaseStockHandler(IStockRepository stockRepository, IEventPublisher eventPublisher) : base(stockRepository, eventPublisher)
    {
    }

    public async Task Handle(DecreaseStock command)
    {
        var stockItem = await StockRepository.Get(command.SkuId)
            ?? throw new InvalidOperationException("Stock item must exist before decreasing.");

        stockItem.Decrease(command.Amount);
        await PublishAndClearEvents(stockItem);
    }
}
