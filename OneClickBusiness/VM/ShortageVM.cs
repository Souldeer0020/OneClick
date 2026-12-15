using System;

namespace OneClickBusiness.VM
{
    public class ShortageVM
    {
        public string Barcode { get; set; }
        public string ProductName { get; set; }
        public string ComponentName { get; set; }
        public string UnitName { get; set; }
        public Nullable<decimal> OpenBalance { get; set; }
        public Nullable<decimal> StockIn { get; set; }
        public Nullable<decimal> StockOut { get; set; }
        public Nullable<decimal> Balance { get; set; }
        public Nullable<decimal> MinQuantity { get; set; }
        public string StoreName { get; set; }

    }
}