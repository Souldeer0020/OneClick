using System;
using System.Collections.Generic;

namespace OneClickData.ModelsMenue
{
    public class ComponentCycleVM
    {

        public ComponentInfo ItemInfo { get; set; }
        public List<StockInfoDTO> StockInfo { get; set; }
        public List<SaleAndPurchaseBillVM> Purchases { get; set; }
        public List<SaleAndPurchaseBillVM> Sales { get; set; }
        public List<InventorySettlementsVM> InventorySettlement { get; set; }
        public List<TransfersVM> StockTransfers { get; set; }
        public List<Manufacturing> Manufacturing { get; set; }
        public List<Mortals> Mortals { get; set; }
        public List<StockCardReportDTO> Reporting { get; set; }
    }
    public class ComponentInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Barcode { get; set; }
        public string UnitName { get; set; }
        public string CategoryName { get; set; }
        public decimal SalePrice { get; set; }
        public decimal PurchasePrice { get; set; }
    }
    public class SaleAndPurchaseBillVM
    {
        public string BillNo { get; set; }
        public string Date { get; set; }
        public string Name { get; set; }
        public string OperationType { get; set; }
        public string Quantity { get; set; }
        public string ReturnQuantity { get; set; }
        public string UnitName { get; set; }
    }
    public class InventorySettlementsVM
    {
        public string No { get; set; }
        public string Date { get; set; }
        public string StoreName { get; set; }
        public string Type { get; set; }
        public string StockIn { get; set; }
        public string StockOut { get; set; }
        public string UnitName { get; set; }
        public string CasherName { get; set; }
    }
    public class TransfersVM
    {
        public string No { get; set; }
        public string Date { get; set; }
        public string StoreName { get; set; }
        public string Type { get; set; }
        public string StockIn { get; set; }
        public string StockOut { get; set; }
        public string UnitName { get; set; }
        public string CasherName { get; set; }
    }
    public class Manufacturing
    {
        public string No { get; set; }
        public string Date { get; set; }
        public string StoreName { get; set; }
        public string Import { get; set; }
        public string Export { get; set; }
        public string UnitName { get; set; }
        public string UserName { get; set; }
    }
    public class Mortals
    {
        public string StoreId { get; set; }
        public string StoreName { get; set; }
        public string No { get; set; }
        public string Date { get; set; }
        public string UnitName { get; set; }
        public string MortalQuantity { get; set; }
        public string MortalUserName { get; set; }
    }
}
