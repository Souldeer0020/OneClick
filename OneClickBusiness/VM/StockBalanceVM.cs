using System;

namespace OneClickBusiness.VM
{
    public class StockBalanceVM
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Barcode { get; set; }
        public string UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal OpenBalance { get; set; }
        public double StockIn { get; set; }
        public double StockOut { get; set; }
        public double Balance { get; set; }

    }
}