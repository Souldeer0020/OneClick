using System;

namespace OneClickBusiness.VM
{
    public class SettingsVM
    {
        public CompanySettingsVM Company { get; set; }
        public BranchSettingsVM Branch { get; set; }
        public MachineSettingsVM Machine { get; set; }
    }
    public class CompanySettingsVM
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Mobile1 { get; set; }
        public string Mobile2 { get; set; }
        public string Email { get; set; }
        public string HeaderUrl { get; set; }
        public string Manager { get; set; }
        public string DefaultCategoryId { get; set; }
        public string LogoUrl { get; set; }

    }
    public class BranchSettingsVM
    {
        public int Id { get; set; }
        public decimal VatPercent { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal ChargingCost { get; set; }
        public decimal ServicePercent { get; set; }
        public TimeSpan? DayStartTime { get; set; }
        public TimeSpan? DayEndTime { get; set; }
        public string Locale { get; set; }
        public string WhatsappNo { get; set; }
        public string LogoUrl { get; set; }
        public bool ShowPaymentScreen { get; set; }
        public bool IsCountPerSession { get; set; }
        public bool CountIsSessionNotTimes { get; set; }
        public bool ShowSessionTotal { get; set; }
        public bool ShowVisaPayment { get; set; }
        public bool ShowPriceAfterVat { get; set; }
        public bool CaptinOrderNotRecieveBoon { get; set; }
        public bool SalesBySession { get; set; }
        public bool ShowPaymentType { get; set; }
        public bool IsSaleCash { get; set; }
        public bool PointsActive { get; set; }
        public bool AlwaysShowCategoriesinSaleScreen { get; set; }
        public bool UseSameProductMultiTimsInSaleBill { get; set; }
        public string CurrencyName { get; set; }
        public string SaleStoreId { get; set; }
        public string PurchaseStoreId { get; set; }
        public bool MustUseMoneySafeForTrx { get; set; }
        public bool UseMoneySafeWhileSaleing { get; set; }
        public bool UseOneSession { get; set; }
        public bool UseNumbersForNotes { get; set; }
    }

    public class MachineSettingsVM
    {
        public int Id { get; set; }

        public bool? PrintUsage { get; set; }
        public bool? PrintKitchen { get; set; }
        public string ReceiptPrinter { get; set; }
        public string KitchenPrinter { get; set; }
        public string UsagePrinter { get; set; }
        public string WeighBalanceStartCode { get; set; }
        public int BillCopies { get; set; }
        public bool ShowTikwayClient { get; set; }
        public bool ShowProductPicture { get; set; }
        public bool ProductBigPicture { get; set; }
        public bool UseBillTypeInDailyCounts { get; set; }
        public bool AutoFinishSala { get; set; }
        public bool AutoFinishTakeaway { get; set; }
        public bool AutoFinishDelivery { get; set; }
        public bool AutoPrintTakeaway { get; set; }
        public bool SaleByStoreBalance { get; set; }
        public bool UseSmallTableView { get; set; }
        public bool ShowItemDiscountInSaleScreen { get; set; }



        public int BackupIndex { get; set; }
        public bool ShowCategoryImage { get; set; }
        public string BackupPath { get; set; }
        public bool WeightBarcodeUsingTotal { get; set; }
        public int BarcodeSize { get; set; }
        public string BillNotes { get; set; }
        public string BarcodePrinterName { get; set; }
        public bool IsDeliveryPrinter { get; set; }
        public string DeliveryPrinterName { get; set; }
    }
}
