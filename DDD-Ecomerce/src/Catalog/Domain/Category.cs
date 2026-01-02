using DDD_Ecomerce.Shared;

namespace DDD_Ecomerce.Catalog.Domain;


public readonly record struct CategoryId(Guid Value);

public class Category
{
    private CategoryId Id { get; init; }
    public BoundedString Name { get; private set; }
    public BoundedString Description { get; private set; }
    public Slug Slug { get; private set; }

    public Category(CategoryId id, string name, string description)
    {
        Id = id;
        Name = new BoundedString(name, 200, "name");
        Slug = new Slug(name);
        Description = new BoundedString(description, 400, "description");
    }
}
