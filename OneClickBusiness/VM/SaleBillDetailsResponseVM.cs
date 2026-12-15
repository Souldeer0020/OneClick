using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class SaleBillDetailsResponseVM
    {
        public int TotalCounts { get; set; }

        public SaleBillDetailsVM Summary { get; set; }

        public List<SaleBillTransactionsVM> Data { get; set; }
    }
}
