namespace OneClickBusiness.VM
{
    public class CollectionSaleComponentsVM
    {
        public int No { get; set; }
        public string ComponentId { get; set; }
        public string ComponentName { get; set; }
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public double? InQuantity { get; set; }
        public decimal? InTotal { get; set; }
        public double? OutQuantity { get; set; }
        public decimal? OutTotal { get; set; }
        public double? BalanceQuantity { get; set; }
        public string UnitName { get; set; }
    }

    public class CollectionSaleComponentsSummary
    {
        public string InTotal { get; set; }
        public string OutTotal { get; set; }


    }

}
