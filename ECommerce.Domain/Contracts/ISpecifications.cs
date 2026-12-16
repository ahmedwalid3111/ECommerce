using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ECommerce.Domain.Contracts
{
    public interface ISpecifications<T> where T : BaseEntity
    {
        ICollection<Expression<Func<T, object>>> IncludeExpressions { get; }
        Expression<Func<T, bool>> Criteria { get; }

        Expression<Func<T, object>> OrderBy { get; }
        Expression<Func<T, object>> OrderByDescending { get; }
        int Take { get;}
        int Skip { get;}
        bool IsPaginated { get; }
    }
}
