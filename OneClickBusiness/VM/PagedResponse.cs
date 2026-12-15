using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.VM
{
    public class PagedResponse<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCounts { get; set; }
        public int TotalPages { get; set; }
        public List<T> Data { get; set; }

        public static PagedResponse<T> Create(
            List<T> data,
            int pageNumber,
            int pageSize,
            int totalCounts)
        {
            return new PagedResponse<T>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCounts = totalCounts,
                TotalPages = (int)Math.Ceiling(totalCounts / (double)pageSize),
                Data = data,
            };
        }
    }
    public class PagedResponse<T, TSummary> : PagedResponse<T>
    {
        public TSummary Summary { get; set; }

        public static PagedResponse<T, TSummary> Create(
            List<T> data,
            int pageNumber,
            int pageSize,
            int totalCounts,
            TSummary summary)
        {
            return new PagedResponse<T, TSummary>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCounts = totalCounts,
                TotalPages = (int)Math.Ceiling(totalCounts / (double)pageSize),
                Data = data,
                Summary = summary
            };
        }
    }


}
