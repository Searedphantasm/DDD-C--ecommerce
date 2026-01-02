using DDD_Ecomerce.Catalog.Application.Commands;
using DDD_Ecomerce.Catalog.Application.Ports;
using DDD_Ecomerce.Catalog.Domain;
using DDD_Ecomerce.Shared;

namespace DDD_Ecomerce.Catalog.Application.Handlers;

public sealed class CreateProductHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IBrandRepository _brandRepository;
    private readonly ICategoryRepository _categoryRepository;

    public CreateProductHandler(IProductRepository productRepository, ICategoryRepository categoryRepository, IBrandRepository brandRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _brandRepository = brandRepository;
    }

    public async Task Handle(CreateProduct cmd)
    {
        if (!await _brandRepository.Exists(cmd.BrandId)) throw new InvalidOperationException("Brand not found");
        if (!await _categoryRepository.Exists(cmd.CategoryId)) throw new InvalidOperationException("Category not found");

        var slug = new Slug(cmd.Name);
        if ( await _productRepository.ExistsBySlug(slug)) throw new InvalidOperationException("Product already exists");

        var createdProduct = new CatalogProduct(
            cmd.ProductId, cmd.BrandId, cmd.CategoryId,
            cmd.Name, cmd.Description, cmd.HowToUse, cmd.PosterUrl, cmd.Shade, cmd.SkinType, cmd.CurrentPrice, cmd.PreviousPrice, cmd.IsAvailable
        );
        
        await _productRepository.Save(createdProduct);
    }
}