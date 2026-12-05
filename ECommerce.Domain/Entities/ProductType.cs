using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Entities
{
    public class ProductType:BaseEntity
    {
        public string Name { get; private set; } = null!;
        public ICollection<Product> Products { get; private set; } = [];

        private ProductType() { }

        public static ProductType Create(Guid id, string name)
        {
            ArgumentException.ThrowIfNullOrEmpty(name);
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Product Type Id cannot be empty.", nameof(id));
            }
            return new() { Id = id, Name = name.Trim() };
        }
    }
}
