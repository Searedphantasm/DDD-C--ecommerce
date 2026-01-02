using System;

namespace DDD_Ecomerce.Inventory.Domain;

public readonly record struct SkuId(Guid Value)
{
    public static SkuId New() => new(Guid.NewGuid());
}
