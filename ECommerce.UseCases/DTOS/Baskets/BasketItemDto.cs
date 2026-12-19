using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.UseCases.DTOS.Baskets
{
    public class BasketItemDto
    {
        [Required(ErrorMessage = "Product ID is required")]
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Product name is required")]
        public string ProductName { get; set; } = default!;
        public string PictureUri { get; set; } = default!;
        [Range(1, double.MaxValue)]
        public decimal Price { get; set; }
        [Range(1,50, ErrorMessage = "Quantity must be between 1 and 50")]
        public int Quantity { get; set; }
    }
}
