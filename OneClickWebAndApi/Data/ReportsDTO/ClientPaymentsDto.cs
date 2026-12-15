using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickWebAndApi.Data.ReportsDTO
{
    public class ClientPaymentsDto
    {
        public int? PaidCount { get; set; }
        public decimal? ClientpaidTotal { get; set; }
        public int? ReciveCount { get; set; }
        public decimal? ClientRecieveTotal { get; set; }
    }
}
