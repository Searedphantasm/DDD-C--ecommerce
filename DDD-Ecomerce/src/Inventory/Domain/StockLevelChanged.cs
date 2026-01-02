namespace DDD_Ecomerce.Inventory.Domain;

public sealed record StockLevelChanged(SkuId SkuId, int NewQuantity);
