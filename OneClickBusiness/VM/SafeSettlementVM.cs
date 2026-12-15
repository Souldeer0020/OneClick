using System;

namespace OneClickBusiness.VM
{
    public class SafeSettlementVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string SafeId { get; set; }
        public string SafeName { get; set; }
        public DateTime Date { get; set; }
        public decimal Balance { get; set; }
        public decimal RealBalance { get; set; }
        public decimal ?Increase { get; set; }
        public decimal ?Decrease { get; set; }
    }
}
