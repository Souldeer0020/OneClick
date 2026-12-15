using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.SearchModel
{
    public class MoneySafeTRansactionSM
    {
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public string SafeId { get; set; }

        public string OperationId { get; set; }

    }
}
