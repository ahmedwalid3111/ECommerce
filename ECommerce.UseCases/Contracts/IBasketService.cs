using ECommerce.UseCases.Common;
using ECommerce.UseCases.DTOS.Baskets;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Contracts
{
    public interface IBasketService
    {
        Task<Result<BasketDto>> GetBasketAsync(Guid id, CancellationToken ct = default);
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basketDto, TimeSpan? ttl = default, CancellationToken ct = default);
        Task<Result<bool>> DeleteBasketAsync(Guid id, CancellationToken ct = default);
    }
}
