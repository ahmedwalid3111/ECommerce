using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.DTOS.Baskets
{
    public class BasketDto
    {
        public Guid Id { get; set; }
        public ICollection<BasketItemDto> Items { get; set; } = [];
    }
}
