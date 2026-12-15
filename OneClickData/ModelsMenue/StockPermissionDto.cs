using System;

namespace OneClickData.ModelsMenue
{
    public class StockPermissionDto
    {
        public DateTime Date { get; set; }
        public int BranchId { set; get; }
        public int ConstraintTypeId { set; get; }
        public string SessionId { set; get; }
        public string ConstraintId { set; get; }
        public string StoreId { set; get; }
        public bool IsIn { set; get; }
        public string UserId { get; set; }
    }
}
