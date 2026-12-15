using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class TableDTO
    {
        public string Id { get; set; }
        public int No { get; set; }
        public int ChairsCount { get; set; }
        public string Name { get; set; }
        public int BranchId { get; set; }
        public string TableCategoryId { get; set; }
    }

    public class TableReservationDTO
    {
        public string Id { get; set; }
        public DateTime FromDate { get; set; }
        public TimeSpan FromTime { get; set; }
        public int No { get; set; }
        public decimal MoneyPaid { get; set; }
        public string TableId { get; set; }
        public string ClientId { get; set; }
        public int BranchId { get; set; }
    }

}
