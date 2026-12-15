using System;
using System.Collections.Generic;

namespace OneClickData.ModelsMenue
{
    public class ItemCycleVM
    {
        public ItemInfo ItemInfo { get; set; }
        public Totals Totals { get; set; }
        public List<StockInfoDTO> StockInfo { get; set; }
        public List<ItemPurchaseCycleDTO> Purchases { get; set; }
        public List<ItemSalesCycleDTO> Sales { get; set; }
        public List<ItemInventoryCycleDTO> InventorySettlement { get; set; }
        public List<ItemStockTransferDTO> StockTransfers { get; set; }
        public List<MortalsDTO> Mortals { get; set; }
        public List<StockCardReportDTO> Reporting { get; set; }
    }
    public class ItemInfo
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemBarcode { get; set; }
        public string UnitName { get; set; }
        public string CategoryName { get; set; }
        public decimal SalePrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal GainPercent { get; set; }
    }
    public class Totals
    {
        public decimal TotalPurchasesQuantity { get; set; }
        public decimal NetPurchasesQuantity { get; set; }
        public decimal TotalRefundPurchasesQuantity { get; set; }
        public decimal TotalSalesQuantity { get; set; }
        public decimal NetSalesQuantity { get; set; }
        public decimal TotalRefundSalesQuantity { get; set; }
        public decimal TotalTransferInQuantity { get; set; }
        public decimal TotalTransferOutQuantity { get; set; }
    }
    public class ItemPurchaseCycleDTO
    {
        public string BillCount { get; set; }
        public string Barcode { get; set; }
        public string TypeName { get; set; }
        public decimal? PurchasedQuantity { get; set; }
        public decimal? RefundQuantity { get; set; }
        public string Date { get; set; }
        public decimal? Quantity { get; set; }
        public string UnitName { get; set; }
        public decimal? Price { get; set; }
        public decimal? Total { get; set; }
        public string ClientName { get; set; }
    }
    public class ItemSalesCycleDTO
    {
        public string BillCount { get; set; }
        public string Barcode { get; set; }
        public string TypeName { get; set; }
        public decimal? SoldQuantity { get; set; }
        public decimal? RefundedQuantity { get; set; }
        public string Date { get; set; }
        public decimal? Quantity { get; set; }
        public string UnitName { get; set; }
        public decimal? Price { get; set; }
        public decimal? Total { get; set; }
        public string ClientName { get; set; }
    }
    public class ItemInventoryCycleDTO
    {
        public decimal? Quantity { get; set; }
        public string User_Name { get; set; }
        public string Number { get; set; }
        public string StoreName { get; set; }
        public decimal StockIn { get; set; }
        public decimal StockOut { get; set; }
        public DateTime? Date { get; set; }
        public string UnitName { get; set; }
    }
    public class ItemStockTransferDTO
    {
        public string StoreId { get; set; }
        public string NoTransfer { get; set; }
        public DateTime? Date { get; set; }
        public string Store_Name { get; set; }
        public string UnitName { get; set; }
        public string TypeName { get; set; }

        public decimal? Stock_In { get; set; }
        public decimal? Stock_Out { get; set; }

        public string User_Name { get; set; }

        public decimal? ItemQuaFromParent { get; set; }
        public decimal? InfoQuaFromParent { get; set; }

        public decimal StockIN { get; set; }
        public decimal StockOUT { get; set; }
    }
    public class StockInfoDTO
    {
        public string StoreId { get; set; }
        public string StoreName { get; set; }
        public decimal OpenBalance { get; set; }
        public decimal StockIn { get; set; }
        public decimal StockOut { get; set; }
        public decimal Balance { get; set; }
    }
    public class StockCardReportDTO
    {
        public int OperationNo { get; set; }
        public string OperationName { get; set; }
        public DateTime Date { get; set; }
        public string UnitName { get; set; }
        public string ClientName { get; set; }
        public string StoreName { get; set; }
        public decimal Incoming { get; set; }
        public decimal Outgoing { get; set; }
        public decimal Balance { get; set; }
        public string UserName { get; set; }
    }
    public class MortalsDTO
    {
        public string StoreId { get; set; }
        public string No { get; set; }
        public DateTime? Date { get; set; }
        public string UnitName { get; set; }
        public decimal MortalQuantity { get; set; }
        public string MortalUserName { get; set; }
    }
}
