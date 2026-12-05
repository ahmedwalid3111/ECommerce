using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.Infrastructure.Persistence.Seeder;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Persistence.Seeding
{
    public sealed class DatabaseSeeder(StoreDbContext dbContext, IEnumerable<IDataSeeder> seeders)
    {
        public async Task SeedAsync(CancellationToken ct = default)
        {
            foreach (var seeder in seeders.OrderBy(s => s.Order))
            {
                await seeder.SeedAsync(ct);
                await dbContext.SaveChangesAsync(ct);
            }
        }
    }
}
