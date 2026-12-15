using OneClickBusiness.Common.Enums;
using System;

namespace OneClickBusiness.SearchModel
{
    public class ClientSM
    {
        public DateTime? AddedFrom { get; set; }
        public DateTime? AddedTo { get; set; }

        public int? FromNum { get; set; }
        public int? ToNum { get; set; }

        public DateTime? LastBillFrom { get; set; }
        public DateTime? LastBillTo { get; set; }

        public int? BranchId { get; set; }
        public OrderType? OrderTypeId { get; set; }
    }
}
