using System.Threading.Tasks;
using DDD_Ecomerce.Catalog.Application.Ports;
using DDD_Ecomerce.Inventory.Domain;

namespace DDD_Ecomerce.Catalog.Application.Projections;

public sealed class CatalogStockProjection
{
    private const int LowStockThreshold = 5;
    private readonly ICatalogReadModelRepository _readModelRepository;

    public CatalogStockProjection(ICatalogReadModelRepository readModelRepository)
    {
        _readModelRepository = readModelRepository;
    }

    public Task Handle(StockLevelChanged stockLevelChanged)
    {
        var isOutOfStock = stockLevelChanged.NewQuantity == 0;
        var isLowStock = stockLevelChanged.NewQuantity > 0 && stockLevelChanged.NewQuantity <= LowStockThreshold;

        // Stock is projected so Catalog read models can react without owning inventory state.
        return _readModelRepository.UpdateStockFlags(stockLevelChanged.SkuId.Value, isLowStock, isOutOfStock);
    }
}
