using DDD_Ecomerce.Shared;

namespace DDD_Ecomerce.Catalog.Domain;


public readonly record struct ProductId(Guid Value);

public enum SkinType
{
    Oily,
    Dry,
    Combination,
    AllSkinTypes
}

public class CatalogProduct
{
    private ProductId Id { get; init; }
    public BrandId BrandId { get; }
    public CategoryId CategoryId { get; }
    public BoundedString Name { get; private set; }
    public BoundedString Description { get; private set; }
    public BoundedString HowToUse { get; private set; }
    public BoundedString Shade { get; private set; }
    public Slug Slug { get; private set; }
    public Money ListPrice { get; private set; }        // قیمت اصلی
    public Money? CompareAtPrice { get; private set; }
    public bool IsAvailable { get; private set; }
    public string PosterUrl { get; private set; }
    public SkinType SkinType { get; private set; }

    public CatalogProduct(
        ProductId id,
        BrandId brandId,
        CategoryId categoryId,
        string name,
        string description,
        string howToUse,
        string posterUrl,
        string shade,
        SkinType skinType,
        uint  currentPrice,
        uint?  previousPrice,
        bool isAvailable)
    {
        Id = id;
        BrandId = brandId;
        CategoryId = categoryId;
        Name = new BoundedString(name, 200, "name");
        Description = new BoundedString(description, 1000, "description");
        HowToUse = new BoundedString(howToUse, 500, "how to use");
        Shade = new BoundedString(shade, 100, "shade");
        Slug = new Slug(name);
        PosterUrl = posterUrl;
        ListPrice = new Money(currentPrice, null);
        if (previousPrice is not null) CompareAtPrice = new Money(previousPrice.Value, null);
        IsAvailable = isAvailable;
        SkinType = skinType;
    }

    public void UpdateAvailability(bool isAvailable)
    {
        IsAvailable = isAvailable;
    }

    public void UpdatePricing(Money listPrice, Money? compareAtPrice)
    {
        if (compareAtPrice is not null && compareAtPrice?.Value <= listPrice.Value)
        {
            throw new InvalidOperationException("Compare at price must be greater than list price.");
        }

        ListPrice = listPrice;
        CompareAtPrice = compareAtPrice;
    }
}
