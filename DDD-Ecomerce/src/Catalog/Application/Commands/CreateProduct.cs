using DDD_Ecomerce.Catalog.Domain;

namespace DDD_Ecomerce.Catalog.Application.Commands;

public sealed record CreateProduct(
    ProductId ProductId,
    BrandId BrandId,
    CategoryId CategoryId,
    string Name,
    string Description,
    string HowToUse,
    string Shade,
    SkinType SkinType,
    string PosterUrl,
    uint CurrentPrice,
    uint PreviousPrice,
    bool IsAvailable);
