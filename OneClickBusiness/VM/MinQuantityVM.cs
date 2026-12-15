namespace OneClickBusiness.VM
{
    public class MinQuantityVM
    {
        public string Barcode { get; set; }
        public string ItemName { get; set; }
        public string ComponentName { get; set; }
        public string UnitName { get; set; }
        public decimal OpenBalance { get; set; }
        public decimal StockIn { get; set; }
        public decimal StockOut { get; set; }
        public decimal Balance { get; set; }
        public decimal MinQuantity { get; set; }
        public string StoreName { get; set; }
    }
}