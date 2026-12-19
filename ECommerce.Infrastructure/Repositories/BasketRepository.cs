using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ECommerce.Infrastructure.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        private readonly StackExchange.Redis.IDatabase _database;
        public BasketRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            var value=JsonSerializer.Serialize(basket);
            var result = await _database.StringSetAsync(basket.Id.ToString(), value, timeToLive??TimeSpan.FromDays(7));
            return result ? basket : null;
        }

        public Task<bool> DeleteBasketAsync(Guid id, CancellationToken ct = default)
        {
            return _database.KeyDeleteAsync(id.ToString());
        }

        public async Task<CustomerBasket?> GetBasketAsync(Guid id, CancellationToken ct = default)
        {
            var basket = await _database.StringGetAsync(id.ToString());
            if(basket.IsNullOrEmpty)
            {
                return null;
            }
            else
            {
                return JsonSerializer.Deserialize<CustomerBasket>(basket.ToString());
            }
        }
    }
}
