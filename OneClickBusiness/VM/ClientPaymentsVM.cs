using System;

namespace OneClickBusiness.VM
{
    public class ClientPaymentsVM
    {
        public string Id { get; set; }
        public DateTime DateTime { get; set; }
        public double Paidto { get; set; }
        public double RecievedFrom { get; set; }
        public decimal DiscountValue { get; set; }
        public Nullable<int> No { get; set; }
        public string ClientId { get; set; }
        public string ClientName { get; set; }
        public string UserName { get; set; }
        public int? SessionNo { get; set; }
        public string Notes { get; set; }
        public string SafeId { get; set; }
    }
    public class ClientPaymentsSummary
    {
        public string TotalReceived { get; set; }
        public string TotalPaid { get; set; }
    }

}

