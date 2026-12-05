using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Persistence.DbContexts
{
    public class StoreDbContext(DbContextOptions<StoreDbContext>options ):DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreDbContext).Assembly);
        }
        public DbSet<Product> Products { set; get; }
        public DbSet<ProductBrand> ProductBrands { set; get; }
        public DbSet<ProductType> ProductTypes { set; get; }

    }
}
