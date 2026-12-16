using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.UseCases.DTOS.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Profiles
{
    public class ProductProfile: Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType, TypeDto>();
            CreateMap<Product, ProductDto>()
                .ForMember(d => d.Brand, o => o.MapFrom(s => s.Brand.Name))
                .ForMember(d => d.ProductType, o => o.MapFrom(s => s.ProductType.Name))
                .ForMember(d=>d.PictureUrl, o=>o.MapFrom<PictureUrlResolver>());

        }
    }
}
