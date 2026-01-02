using System;
using System.Threading.Tasks;

namespace DDD_Ecomerce.Catalog.Application.Ports;

public interface ICatalogReadModelRepository
{
    Task UpdateStockFlags(Guid skuId, bool isLowStock, bool isOutOfStock);
}
