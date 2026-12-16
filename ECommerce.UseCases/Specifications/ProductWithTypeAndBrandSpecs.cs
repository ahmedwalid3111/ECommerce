using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.UseCases.Common;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ECommerce.UseCases.Specifications
{
    internal class ProductWithTypeAndBrandSpecs : BaseSpecification<Product>
    {
        public ProductWithTypeAndBrandSpecs(ProductQueryParameters parameters) : base(p=>(parameters.BrandId == null || p.BrandId == parameters.BrandId) && (parameters.TypeId == null || p.ProductTypeId == parameters.TypeId) && (string.IsNullOrEmpty(parameters.SearchValue) || p.Name.ToLower().Contains(parameters.SearchValue.ToLower())))
        {
            AddInclude(p => p.Brand);
            AddInclude(p => p.ProductType); 
            switch (parameters.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    AddOrderBy(p => p.Name);
                    break;
            }

            ApplyPagination(parameters.PageSize, parameters.PageIndex);
        }
        public ProductWithTypeAndBrandSpecs(Guid id) : base(p => p.Id == id)
        {
            AddInclude(p => p.Brand);
            AddInclude(p => p.ProductType);
        }
    }
    
}
