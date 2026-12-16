using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
namespace ECommerce.Domain.Repositories
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<T?> GetByIdAsync(ISpecifications<T> specs, Guid id, CancellationToken ct = default);
        Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<T>> GetAllAsync(ISpecifications<T> specs, CancellationToken ct = default);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);

        Task<int>CountAsync(ISpecifications<T> specs, CancellationToken ct = default);
    }
}
