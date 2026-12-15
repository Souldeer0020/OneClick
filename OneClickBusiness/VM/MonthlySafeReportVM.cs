using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class MonthlySafeReportVM
    {
        public decimal TotalIn { get; set; }
        public decimal TotalOut { get; set; }
        public decimal TotalSales { get; set; }
        public decimal Final { get; set; }

        public List<CasherSessions> CasherSessions { get; set; } = new List<CasherSessions>();
        public List<BoxInOut> BoxInOut { get; set; } = new List<BoxInOut>();
        public List<ViewSoldItemsCacheVM> SoldItems { get; set; } = new List<ViewSoldItemsCacheVM>();
    }
    public class BoxInOut
    {
        public string Side { get; set; }
        public decimal Value { get; set; }
        public string Date { get; set; }
        public string Type { get; set; }
        public string Safe { get; set; }
    }
    public class CasherSessions
    {
        public string Id { get; set; }
        public Nullable<int> No { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string UserName { get; set; }
        public Nullable<decimal> PreBalance { get; set; }
        public Nullable<decimal> FinalBalance { get; set; }
    }
    public class ViewSoldItemsCacheVM
    {
        public Nullable<int> No { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public string Categoryname { get; set; }
        public decimal PriceList { get; set; }
        public Nullable<decimal> Quantity { get; set; }
        public Nullable<decimal> TotalPBeforeDis { get; set; }
        public double AvgPrice { get; set; }
        public string ProductUnitName { get; set; }
        public string DiscountValue { get; set; }
        public string TotalPrice { get; set; }
        public string TotalCost { get; set; }
    }
}
