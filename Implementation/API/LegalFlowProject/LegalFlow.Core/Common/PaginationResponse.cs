using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Common
{
    internal class PaginationResponse<T>
    {

        public List<T> Data { get; set; } = new();

        public int TotalCount { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalPages =>
            (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
