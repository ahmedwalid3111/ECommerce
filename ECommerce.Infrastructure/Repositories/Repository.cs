using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace ECommerce.Infrastructure.Repositories
{
    public sealed class Repository<T>(StoreDbContext dbContext) : IRepository<T> where T : BaseEntity
    {
        private readonly DbSet<T> _dbSet = dbContext.Set<T>();
        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public Task<int> CountAsync(ISpecifications<T> specs, CancellationToken ct = default)
        {
            return SpecificationEvaluator.CreateQuery(_dbSet, specs).CountAsync(ct);
        }

        public void Delete(T entity) => entity.MarkAsDeleted();
        

        public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
        {
            /*if(condition is not null)
            {
                return await _dbSet.AsNoTracking().Where(condition).ToListAsync(ct);
            }*/
            return await _dbSet.AsNoTracking().ToListAsync(ct);
        }

        public async Task<IReadOnlyList<T>> GetAllAsync(ISpecifications<T> specs, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(_dbSet, specs);
            return await query.AsNoTracking().ToListAsync(ct);
        }

        public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _dbSet.FirstOrDefaultAsync(entity=>entity.Id == id, ct);
        }

        public Task<T?> GetByIdAsync(ISpecifications<T> specs, Guid id, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(_dbSet, specs);
            return query.FirstOrDefaultAsync();
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
    }
}
