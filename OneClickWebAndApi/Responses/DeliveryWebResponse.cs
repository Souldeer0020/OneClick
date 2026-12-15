using System;

namespace OneClickWebAndApi.Responses
{
    public class DeliveryWebResponse
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string DeliverName { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Address { get; set; }
        public string BirthDate { get; set; }
        public string IdNumber { get; set; }
        public string WarrantyIdNumber { get; set; }
        public bool? Available { get; set; }
        public bool? Default { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }

    }
}
