using System;
using System.Collections.Generic;

namespace DDD_Ecomerce.Inventory.Domain;

public sealed class StockItem
{
    private readonly List<StockLevelChanged> _domainEvents = new();

    public StockItem(SkuId skuId, int quantity = 0)
    {
        if (quantity < 0) throw new InvalidOperationException("Quantity cannot be negative.");

        SkuId = skuId;
        Quantity = quantity;
    }

    public SkuId SkuId { get; }

    public int Quantity { get; private set; }

    public IReadOnlyCollection<StockLevelChanged> DomainEvents => _domainEvents.AsReadOnly();

    public void Increase(int amount)
    {
        if (amount <= 0) throw new InvalidOperationException("Increase amount must be positive.");
        UpdateQuantity(Quantity + amount);
    }

    public void Decrease(int amount)
    {
        if (amount <= 0) throw new InvalidOperationException("Decrease amount must be positive.");
        UpdateQuantity(Quantity - amount);
    }

    public void SetQuantity(int newQuantity)
    {
        if (newQuantity < 0) throw new InvalidOperationException("Quantity cannot be negative.");
        UpdateQuantity(newQuantity);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    private void UpdateQuantity(int newQuantity)
    {
        if (newQuantity < 0)
        {
            throw new InvalidOperationException("Quantity cannot be negative.");
        }

        if (newQuantity == Quantity)
        {
            return;
        }

        Quantity = newQuantity;
        _domainEvents.Add(new StockLevelChanged(SkuId, Quantity));
    }
}
