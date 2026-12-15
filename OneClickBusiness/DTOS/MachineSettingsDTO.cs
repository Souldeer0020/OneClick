using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class MachineSettingsDTO
    {
        public int Id { get; set; }

        public bool PrintUsage { get; set; }
        public bool PrintKitchen { get; set; }
        public string ReceiptPrinter { get; set; }
        public string KitchenPrinter { get; set; }
        public string UsagePrinter { get; set; }
        public string DeliveryPrinter { get; set; }
        public int BillCopies { get; set; }
        public int BackupIndex { get; set; }
        public bool ShowProductPicture { get; set; }
        public bool ShowCategoryImage { get; set; }
        public bool ProductBigPicture { get; set; }
        public bool ShowTikwayClient { get; set; }
        public bool ShowItemDiscountInSaleScreen { get; set; }
        public string BackupPath { get; set; }
        public string BarcodePrinter { get; set; }
        public int BarcodeSize { get; set; }
        public string BillNotes { get; set; }
        public bool AutoFinishTakeaway { get; set; }
        public bool AutoFinishDelivery { get; set; }
        public bool AutoPrintTakeaway { get; set; }
        public bool AutoFinishSala { get; set; }
        public bool SaleByStoreBalance { get; set; }
        public bool UseBillType { get; set; }
        public bool UseSmallTableView { get; set; }
        public bool IsDeliveryPrinter { get; set; }
        public string WeightStartCode { get; set; }
        public bool WeightUsingTotal { get; set; }
    }

    public class BranchSettingsDTO
    {
        public int Id { get; set; }

        public decimal VatPercent { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal ChargingCost { get; set; }
        public decimal ServicePercent { get; set; }
        public string Currency { get; set; }
        public TimeSpan DayStart { get; set; }
        public TimeSpan DayEnd { get; set; }
        public bool ShowPaymentScreen { get; set; }
        public bool ShowVisa { get; set; }
        public bool ShowPaymentType { get; set; }
        public bool ShowSessionTotal { get; set; }
        public bool PointsActive { get; set; }
        public string SaleStoreId { get; set; }
        public string PurchaseStoreId { get; set; }
        public string Locale { get; set; }
        public string WhatsappNo { get; set; }
        public bool ShowPriceAfterVat { get; set; }
        public bool IsCountPerSession { get; set; }
        public bool CountIsSessionNotTimes { get; set; }
        public bool CaptinOrderNotRecieveBoon { get; set; }
        public bool SalesBySession { get; set; }
        public bool UseSameProductMultiTimsInSaleBill { get; set; }
        public bool AlwaysShowCategoriesinSaleScreen { get; set; }
        public bool IsSaleCash { get; set; }
        public bool UseOneSession { get; set; }
        public bool MustUseMoneySafeForTrx { get; set; }
        public bool UseMoneySafeWhileSaleing { get; set; }
        public bool UseNumbersForNotes { get; set; }
        public int? ProfitCostMethod { get; set; } // استبدل الاسم باسم العمود الفعلي في tbl_branches

    }
}
