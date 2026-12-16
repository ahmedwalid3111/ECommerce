using ECommerce.Domain.Entities;
using ECommerce.UseCases.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Specifications
{
    internal class ProductCountSpecification:BaseSpecification<Product>
    {
        public ProductCountSpecification(ProductQueryParameters parameters) : base(p => (parameters.BrandId == null || p.BrandId == parameters.BrandId) && (parameters.TypeId == null || p.ProductTypeId == parameters.TypeId) && (string.IsNullOrEmpty(parameters.SearchValue) || p.Name.ToLower().Contains(parameters.SearchValue.ToLower())))
        {

        }
    }
}
