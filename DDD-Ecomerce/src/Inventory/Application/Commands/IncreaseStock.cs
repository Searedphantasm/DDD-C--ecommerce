using DDD_Ecomerce.Inventory.Domain;

namespace DDD_Ecomerce.Inventory.Application.Commands;

public sealed record IncreaseStock(SkuId SkuId, int Amount);
