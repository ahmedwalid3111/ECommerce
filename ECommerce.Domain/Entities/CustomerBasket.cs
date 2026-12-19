using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Entities
{
    public class CustomerBasket
    {
        public Guid Id { get; set; }
        public ICollection<BasketItem> Items { get; set; } = [];

    }
}
