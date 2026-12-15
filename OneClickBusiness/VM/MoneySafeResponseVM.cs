using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class MoneySafeResponseVM
    {
        public MoneySafeSummaryVM Summary { get; set; }

        public List<MoneySafesTrxsVM> Data { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCounts { get; set; }
        public int TotalPages { get; set; }
    }

    public class MoneySafeSummaryVM
    {
        public decimal OpenBalance { get; set; }
        public decimal TotalMoneyIn { get; set; }
        public decimal TotalMoneyOut { get; set; }
        public decimal FinalBalance { get; set; }
    }

}
