using DDD_Ecomerce.Shared;

namespace DDD_Ecomerce.Catalog.Domain;


public readonly record struct BrandId(Guid Value);

public class Brand
{
    private BrandId Id { get; init; }
    public BoundedString Name { get; private  set; }
    public BoundedString Description { get; private set; }
    public BoundedString CountryOfOrigin { get; private set; }
    public string LogoUrl { get; private set; }
    //? Generated from name
    public Slug Slug { get; private set; }
    
    
    public Brand(BrandId id,string name, string description, string countryOfOrigin, string logoUrl)
    {
        Id = id;
        Name = new BoundedString(name, 200, "name");
        Slug = new Slug(name);
        Description = new BoundedString(description, 200, "description");
        CountryOfOrigin = new BoundedString(countryOfOrigin, 200, "country of origin");
        LogoUrl = logoUrl;
    }
    
}