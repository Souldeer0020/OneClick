using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class ItemProfitRowDTO
    {
        public string ItemId { get; set; }
        public string Barcode { get; set; }
        public string ItemName { get; set; }
        public decimal SoldQty { get; set; }
        public decimal AvgSellPrice { get; set; }
        public decimal TotalSales { get; set; }
        public decimal AvgCostPrice { get; set; }
        public decimal TotalCost { get; set; }
        public decimal NetProfit { get; set; }
        public decimal ProfitMarginPercent { get; set; }
    }

    public class DetailedProfitReportDTO
    {
        public List<ItemProfitRowDTO> Rows { get; set; } = new List<ItemProfitRowDTO>();
        public int CostMethod { get; set; } // 1 = WAC, 2 = FIFO, 3 = LIFO
    }
}