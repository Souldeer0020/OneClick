using System;
using System.Security.Cryptography.X509Certificates;

namespace OneClickBusiness.SearchModel
{
    public class CollectionPurchaseComponentsSM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? BranchId { get; set; }
        public string StoreId { get; set; }
        public DateTime? SessionDate { get; set; }
        public string SessionId { get; set; }
        public string CategoryId { get; set; }

        public string Search { get; set; }
        public bool UseSmallPaper { get; set; }
        public int LangIndex { get; set; }
    }
}
