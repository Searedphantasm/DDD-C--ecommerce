using DDD_Ecomerce.Catalog.Domain;
using DDD_Ecomerce.Shared;

namespace DDD_Ecomerce.Catalog.Application.Ports;

public interface IProductRepository
{
    Task<CatalogProduct?> Get(ProductId id);
    Task<List<CatalogProduct>> GetAll();
    Task Save(CatalogProduct catalogProduct);
    Task<bool> ExistsBySlug(Slug slug);
}

public interface IBrandRepository
{
    Task<bool> Exists(BrandId id);
}

public interface ICategoryRepository
{
    Task<bool> Exists(CategoryId id);
}