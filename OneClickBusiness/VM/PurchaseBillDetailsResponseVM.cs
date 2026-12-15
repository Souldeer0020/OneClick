using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class PurchaseBillDetailsResponseVM
    {
        public int TotalCounts { get; set; }


        public PurchaseBillSummaryVM Summary { get; set; }

        public List<PurchaseBillTransactionsVM> Data { get; set; }
    }
}
