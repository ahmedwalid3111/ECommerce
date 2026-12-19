using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.UseCases.DTOS.Baskets;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Profiles
{
    public class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();
            CreateMap<BasketItem, BasketItemDto>().ReverseMap();

        }
    }
}
