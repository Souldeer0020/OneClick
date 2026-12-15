using System;

namespace OneClickBusiness.DTOS
{
    public class StockPermissionQueryDto
    {
        public string id { get; set; }
        public int No { get; set; }
        public string type { get; set; }
        public string Way { get; set; }
        public string WayEn { get; set; }
        public int? ConstraintTypeId { get; set; }
        public string ConstraintRowId { get; set; }
        public string sale_bill_id { get; set; }
        public string purchase_bill_id { get; set; }
        public DateTime? date { get; set; }
        public string store_id { get; set; }
        public string store_name { get; set; }
        public string store_resident { get; set; }
        public string branch_name { get; set; }
        public int branch_id { get; set; }
    }
}
