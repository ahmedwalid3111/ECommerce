using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.Infrastructure.Persistence.Seeder;
using ECommerce.Infrastructure.Persistence.Seeding.Data;
using ECommerce.Infrastructure.Persistence.Seeding.Data.Models;

namespace ECommerce.Infrastructure.Persistence.Seeding
{
    internal class ProductSeeder(StoreDbContext dbContext) : IDataSeeder
    {
        // Runs after brands (1) and types (2), which products reference
        public int Order => 3;

        public async Task SeedAsync(CancellationToken ct = default) =>
            await JsonSeeder.SeedIfEmpty<Product, ProductSeedModel>(
                dbContext.Products,
                "products.json",
                p => Product.Create(p.Name, p.Description, p.PictureUrl, p.Price, p.BrandId, p.ProductTypeId),
                ct);
    }
}