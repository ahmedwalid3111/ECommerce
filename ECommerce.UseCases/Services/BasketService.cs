using AutoMapper;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.UseCases.Common;
using ECommerce.UseCases.Contracts;
using ECommerce.UseCases.DTOS.Baskets;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;
        public BasketService(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basketDto, TimeSpan? ttl = null, CancellationToken ct = default)
        {
            var basket = _mapper.Map<CustomerBasket>(basketDto);
            var result =await _basketRepository.CreateOrUpdateBasketAsync(basket, ttl, ct);
            return result == null ? Result<BasketDto>.Fail(Error.Failure("BasketCreate.Failure", "Failed to create or update basket.")) : Result<BasketDto>.Ok(basketDto);
        }

        public async Task<Result<bool>> DeleteBasketAsync(Guid id, CancellationToken ct = default)
        {
            var result = await _basketRepository.DeleteBasketAsync(id, ct);
            return result ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failure("BasketDelete.Failure", "Failed to delete basket."));
        }

        public async Task<Result<BasketDto>> GetBasketAsync(Guid id, CancellationToken ct = default)
        {
            var basket =await _basketRepository.GetBasketAsync(id, ct);
            return basket == null ? Result<BasketDto>.Fail(Error.NotFound("BasketGet.Failure", "Failed to get basket.")) : _mapper.Map<BasketDto>(basket);
        }
    }
}
