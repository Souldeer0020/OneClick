using OneClickBusiness.Business;
using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class VendorVM
    {
        public int? No { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string TradeNo { get; set; }
        public string Resident { get; set; }
        public string Notes { get; set; }
        public string BranchName { get; set; }
        public int? BranchId { get; set; }
        public Nullable<decimal> OpenBalance { get; set; }
        public DateTime? LastBillDate { get; set; }
        public bool? ClientAndVendor { get; set; }
    }



    public class ClientAccountSummery
    {
        public DateTime Date { get; set; }
        public string OperationNo { get; set; }
        public string Statement { get; set; }
        public string Notes { get; set; }
        public string depitor { get; set; }
        public string creditor { get; set; }
        public string balance { get; set; }
    }
}
