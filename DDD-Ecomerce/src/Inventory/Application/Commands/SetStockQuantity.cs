using DDD_Ecomerce.Inventory.Domain;

namespace DDD_Ecomerce.Inventory.Application.Commands;

public sealed record SetStockQuantity(SkuId SkuId, int Quantity);
