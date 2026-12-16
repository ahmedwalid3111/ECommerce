using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Common
{
    public class PaginatedResult<T>
    {
        public PaginatedResult(int pageIndex, int pageSize, int count, IReadOnlyList<T> data)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            Count = count;
            Data = data;
        }

        public int PageIndex { get; }
        public int PageSize { get; }
        public int Count { get;  }
        public IReadOnlyList<T> Data { get; }
    }
}
