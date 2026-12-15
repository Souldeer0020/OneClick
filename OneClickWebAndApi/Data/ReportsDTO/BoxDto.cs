using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickWebAndApi.Data.ReportsDTO
{
    public class BoxDto
    {
        public int? BoxInCount { get; set; }
        public int? BoxOutCount { get; set; }
        public decimal? BoxInTotal { get; set; }
        public decimal? BoxOutTotal { get; set; }
    }
}
