using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class BoxInOutVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string Side { get; set; }
        public decimal Value { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Type { get; set; }
        public string SafeId { get; set; }
    }
}