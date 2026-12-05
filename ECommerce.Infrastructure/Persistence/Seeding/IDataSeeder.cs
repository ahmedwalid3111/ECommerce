using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Persistence.Seeder
{
    public interface IDataSeeder
    {
        int Order { get; }
        Task SeedAsync(CancellationToken cancellationToken = default);
    }
}
