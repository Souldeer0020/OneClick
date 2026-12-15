using System;
using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class PurchaseBillDto
    {
        public string Id { get; set; }
        public int No { get; set; }
        public string Client_Id { get; set; }
        public string Store_Id { get; set; }
        public int? BranchId { get; set; }
        public decimal Total { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal TotalAfterDiscount { get; set; }
        public decimal VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalAfterVat { get; set; }
        public decimal FinalValue { get; set; }
        public decimal Paid { get; set; }
        public decimal Rest { get; set; }
        public decimal ChargingCost { get; set; }
        public string ExternalBillNo { get; set; }
        public bool IsRefund { get; set; }
        public string UserId { get; set; }
        public string Session_Id { get; set; }
        public string PaymentTypeId { get; set; }
        public List<PurchaseTransactionDto> Transactions { get; set; }
        public string TreasuryId { get; set; } 
        public List<PurchaseBillSafesDTO> safes { get; set; }
        public string Notes { get; set; }
        public DateTime Date { get; set; }
    }

    public class PurchaseBillSafesDTO
    {
        public string SafeId { set; get; }
        public decimal Value { set; get; }
    }

    public class PurchaseTransactionDto
    {
        public string Id { get; set; }
        public bool IsItem { get; set; }
        public string BillId { get; set; }
        public int RowNo { get; set; }
        public string ItemId { get; set; }
       
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal TotalPrice { get; set; }
        public string UnitId { get; set; }
        public decimal VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalAfterVat { get; set; }
        public string UserId { get; set; }
    }

    public class PurchaseBillsReportFilterDTO
    {
        public int? FromNo { get; set; }
        public int? ToNo { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string VendorId { get; set; }
        public bool? IsRefund { get; set; }
        public string SessionId { get; set; }
    }

    // ==================== Stock Permission DTO ====================
    public class PurchaseStockPermissionDto
    {
        public int? BranchId { get; set; }                
        public string ConstraintId { get; set; }          
        public int ConstraintTypeId { get; set; }         
        public bool IsIn { get; set; }                    
        public string StoreId { get; set; }               
        public string UserId { get; set; }                
        public string SessionId { get; set; }             
    }

    // ==================== Stock Permission Info DTO ====================
    public class PurchaseStockPermissionInfoDto
    {
        public string TransactionId { get; set; }          
        public string StockPermissionId { get; set; }      
        public string ComponentId { get; set; }            
        public string ItemId { get; set; }                 
        public int No { get; set; }                        
        public decimal InQuantity { get; set; }            
        public decimal OutQuantity { get; set; }           
        public string UnitId { get; set; }                 
        public string UserId { get; set; }                 
    }

    // ==================== Purchase Bill Versions DTOs ====================
    public class PurchaseBillVersionListItemDto
    {
        public long VersionId { get; set; }
        public int VersionNo { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ActionType { get; set; }
        public string DisplayText { get; set; }

        public override string ToString()
        {
            return DisplayText ?? $"نسخة {VersionNo} - {ActionType} ({CreatedAt:yyyy/MM/dd hh:mm tt})";
        }
    }

    public class PurchaseBillVersionItemDto
    {
        public long VersionLineId { get; set; }
        public long VersionId { get; set; }
        public string TransactionId { get; set; }
        public string ItemId { get; set; }
        public string ComponentId { get; set; }
        public bool IsComponent { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public string UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal TotalBeforeDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalAfterVat { get; set; }
        public int? No { get; set; }
        public string ItemType { get; set; }
    }

    public class PurchaseBillVersionDetailsDto
    {
        public long VersionId { get; set; }
        public string BillId { get; set; }
        public int VersionNo { get; set; }
        public string ActionType { get; set; }
        public DateTime CreatedAt { get; set; }
        public string VersionUserId { get; set; }
        public string VersionMachineId { get; set; }

        // Invoice Header
        public DateTime Date { get; set; }
        public int? BillNo { get; set; }
        public string ExternalBillNo { get; set; }
        public string BillDateFormatted { get; set; }
        public string BillTimeFormatted { get; set; }
        public bool IsRefund { get; set; }
        public string StateText { get; set; }

        // Branch & Store
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public string StoreId { get; set; }
        public string StoreName { get; set; }

        // Vendor (Client)
        public string VendorId { get; set; }
        public string VendorName { get; set; }
        public string VendorPhone { get; set; }
        public string VendorAddress { get; set; }
        public int? VendorNo { get; set; }

        // Cashier
        public string CashierId { get; set; }
        public string CashierName { get; set; }

        // Financials
        public decimal Total { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal TotalAfterDiscount { get; set; }
        public decimal VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalAfterVat { get; set; }
        public decimal ChargingCost { get; set; }
        public decimal FinalValue { get; set; }
        public decimal Paid { get; set; }
        public decimal Rest { get; set; }

        // Payments
        public string PaymentTypeId { get; set; }
        public string PaymentType { get; set; }
        public string PaymentMethod { get; set; }
        public decimal CashPaid { get; set; }
        public decimal VisaPaid { get; set; }

        public string Notes { get; set; }

        // Items
        public List<PurchaseBillVersionItemDto> Items { get; set; } = new List<PurchaseBillVersionItemDto>();
    }
}
