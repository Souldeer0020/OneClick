using System;

namespace OneClickBusiness.SearchModel
{
    public class InventorySettlementSM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string CashierId { get; set; }
        public string StoreId { get; set; }
        public int? BranchId { get; set; }
    }
}
