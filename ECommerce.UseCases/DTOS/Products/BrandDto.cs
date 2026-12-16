using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.DTOS.Products
{
    public class BrandDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
    }
}
