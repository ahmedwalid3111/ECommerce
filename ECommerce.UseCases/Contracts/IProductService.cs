
using ECommerce.UseCases.Common;
using ECommerce.UseCases.DTOS.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Contracts
{
    public interface IProductService
    {
        Task<Result<ProductDto>> GetProductByIdAsync(Guid id, CancellationToken ct = default);
        Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParameters queryParameters, CancellationToken ct = default);
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default);
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);
    }
}
