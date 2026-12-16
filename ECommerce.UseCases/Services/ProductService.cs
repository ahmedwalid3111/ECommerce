using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.UseCases.Common;
using ECommerce.UseCases.Contracts;
using ECommerce.UseCases.DTOS.Products;
using ECommerce.UseCases.Specifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands =await  _unitOfWork.Repository<ProductBrand>().GetAllAsync(ct);

            var data = _mapper.Map<IReadOnlyList<BrandDto>>(brands);
            return Result<IReadOnlyList<BrandDto>>.Ok(data);


        }

        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParameters queryParameters, CancellationToken ct = default)
        {
            var specs = new ProductWithTypeAndBrandSpecs(queryParameters);
            var products = await _unitOfWork.Repository<Product>().GetAllAsync(specs, ct);
            var countOfAllProducts = await _unitOfWork.Repository<Product>().CountAsync(new ProductCountSpecification(queryParameters), ct);
            var result= new PaginatedResult<ProductDto>(queryParameters.PageIndex, queryParameters.PageSize, countOfAllProducts, _mapper.Map<IReadOnlyList<ProductDto>>(products));

            return Result<PaginatedResult<ProductDto>>.Ok(result);
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await _unitOfWork.Repository<ProductType>().GetAllAsync(ct);
            var data = _mapper.Map<IReadOnlyList<TypeDto>>(types);
            return Result<IReadOnlyList<TypeDto>>.Ok(data);  
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(Guid id, CancellationToken ct = default)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(new ProductWithTypeAndBrandSpecs(id), id, ct);
            
            if (product is null)
            {
                return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound", $"Product with ID {id} not found."));
            }

            var data = _mapper.Map<ProductDto>(product);
            return Result<ProductDto>.Ok(data);
        }

        
    }
}
