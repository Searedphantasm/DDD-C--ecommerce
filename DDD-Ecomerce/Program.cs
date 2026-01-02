using DDD_Ecomerce.Catalog.Application.Projections;
using DDD_Ecomerce.Catalog.Infrastructure;
using DDD_Ecomerce.Catalog.ReadModel;
using DDD_Ecomerce.Inventory.Application.Commands;
using DDD_Ecomerce.Inventory.Application.Handlers;
using DDD_Ecomerce.Inventory.Domain;
using DDD_Ecomerce.Inventory.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

await RunInventoryDemoAsync();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();

app.Run();

static async Task RunInventoryDemoAsync()
{
    var stockRepository = new InMemoryStockRepository();
    var eventBus = new InProcessEventBus();
    var catalogReadModel = new InMemoryCatalogReadModelRepository();
    var projection = new CatalogStockProjection(catalogReadModel);
    eventBus.Subscribe<StockLevelChanged>(projection.Handle);

    var setStockHandler = new SetStockQuantityHandler(stockRepository, eventBus);
    var decreaseStockHandler = new DecreaseStockHandler(stockRepository, eventBus);
    var skuId = SkuId.New();

    catalogReadModel.Seed(new CatalogProductRow
    {
        Id = Guid.NewGuid(),
        SkuId = skuId.Value,
        Name = "Demo Product",
        Slug = "demo-product",
        CurrentPrice = 100,
        IsAvailable = true,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    });

    await setStockHandler.Handle(new SetStockQuantity(skuId, 10));
    PrintFlags("After SetStockQuantity(10)");

    await decreaseStockHandler.Handle(new DecreaseStock(skuId, 6));
    PrintFlags("After DecreaseStock(6)");

    await decreaseStockHandler.Handle(new DecreaseStock(skuId, 4));
    PrintFlags("After DecreaseStock(4)");

    void PrintFlags(string description)
    {
        var row = catalogReadModel.GetBySku(skuId.Value);
        Console.WriteLine($"{description}: IsLowStock={row?.IsLowStock}, IsOutOfStock={row?.IsOutOfStock}");
    }
}
