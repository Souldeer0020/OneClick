using static OneClickBusiness.Sync.ServerChanges;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneClickBusiness.Sync;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.VM;
using System.Data.Entity;
using System;
using OneClickData;
using OneClickBusiness.Resources;

namespace OneClickBusiness.Business
{
    public class MachineSettingBusiness : BaseService
    {
        public MachineSettingBusiness(UnitOfWork uow) : base(uow) { f = new Functions(uow.CS); }

        Functions f = new Functions();

        public async Task<SettingsVM> GetSettings()
        {
            var company = await Db.tbl_Company.FirstOrDefaultAsync(x => x.SysK == SysK && x.IsDeleted != true);
            var branch = await Db.tbl_branches.FirstOrDefaultAsync(x => x.Id == BranchId && x.SysK == SysK && x.IsDeleted != true);
            var machine = await Db.tbl_cashier_machines.FirstOrDefaultAsync(x => x.Id == MachineId && x.SysK == SysK && x.IsDeleted != true);

            var result = new SettingsVM
            {
                Company = company == null ? null : new CompanySettingsVM
                {
                    Id = company.Id,
                    Name = company.branch_name,
                    Address = company.branch_address,
                    Phone = company.branch_phone,
                    Mobile1 = company.branch_mobile,
                    Mobile2 = company.branch_mobile2,
                    Email = company.email,
                    LogoUrl = company.LogoUrl,
                    HeaderUrl = "/Images/header.jpg",
                    Manager = company.branch_manager,
                    DefaultCategoryId = company.DefaultCategoryId
                },

                Branch = branch == null ? null : new BranchSettingsVM
                {
                    Id = branch.Id,
                    VatPercent = branch.VatPercent ?? 0,
                    DiscountPercent = branch.DiscountPercent ?? 0,
                    ChargingCost = branch.ChargingCost ?? 0,
                    ServicePercent = branch.ServecePercent ?? 0,

                    CurrencyName = branch.LogoUrl ?? "جنيه",
                    LogoUrl = branch.LogoUrl,
                    IsCountPerSession = branch.IsCountPerSession ?? false,
                    AlwaysShowCategoriesinSaleScreen = branch.AlwaysShowCategoriesinSaleScreen ?? false,
                    UseSameProductMultiTimsInSaleBill = branch.UseSameProductMultiTimsInSaleBill ?? false,
                    CountIsSessionNotTimes = branch.CountIsSessionNotTimes ?? false,

                    ShowPaymentScreen = branch.ShowPaymentScreen ?? true,
                    ShowVisaPayment = branch.ShowVisaPayment ?? false,
                    ShowPaymentType = branch.ShowPaymentType ?? false,
                    ShowSessionTotal = branch.ShowSessionTotal ?? false,

                    PointsActive = branch.PointsActive ?? false,
                    CaptinOrderNotRecieveBoon = branch.CaptinOrderNotRecieveBoon ?? false,

                    SalesBySession = branch.SalesBySession ?? false,
                    IsSaleCash = branch.IsSaleCash ?? false,

                    WhatsappNo = branch.WhatsappNo ?? "",

                    SaleStoreId = branch.SaleStoreId,
                    PurchaseStoreId = branch.PurchaseStoreId,

                    Locale = branch.Locale ?? "",
                    ShowPriceAfterVat = branch.ShowPriceAfterVat ?? false,

                    DayStartTime = branch.DayStartTime,
                    DayEndTime = branch.DayEndTime,

                    MustUseMoneySafeForTrx = branch.MustUseMoneySafeForTrx ?? false,
                    UseMoneySafeWhileSaleing = branch.UseMoneySafeWhileSaleing ?? false,
                    UseOneSession = branch.UseOneSession ?? false,
                    UseNumbersForNotes = branch.UseNumbersForNotes ?? false,
                },

                Machine = machine == null ? null : new MachineSettingsVM
                {
                    Id = machine.Id,
                    PrintUsage = machine.Print_Usage ?? false,
                    PrintKitchen = machine.PrintKitchen ?? false,
                    ReceiptPrinter = machine.Reciept_Printer_Name,
                    KitchenPrinter = machine.KitchenPrinter,
                    UsagePrinter = machine.Usage_Printer_Name,

                    BillCopies = machine.BillCopies ?? 1,
                    BackupIndex = machine.BackupIndex ?? 3,

                    ShowTikwayClient = machine.ShowTikwayClient ?? false,
                    ProductBigPicture = machine.ProductBigPicture ?? false,
                    ShowProductPicture = machine.ShowProductPicture ?? false,
                    UseSmallTableView = machine.UseSmallTableView ?? false,
                    ShowCategoryImage = machine.ShowCategoryImage ?? false,

                    AutoFinishTakeaway = machine.AutoFinishTakeaway ?? false,
                    AutoFinishDelivery = machine.AutoFinishDelivery ?? false,
                    AutoPrintTakeaway = machine.AutoPrintTakeaway ?? false,

                    ShowItemDiscountInSaleScreen = machine.ShowItemDiscountInSaleScreen ?? false,
                    SaleByStoreBalance = machine.SaleByStoreBalance ?? false,
                    UseBillTypeInDailyCounts = machine.UseBillTypeInDailyCounts ?? false,

                    BackupPath = machine.BackupPath ?? "",

                    WeighBalanceStartCode = machine.WeighBalanceStartCode,
                    WeightBarcodeUsingTotal = machine.WeightBarcodeUsingTotal ?? true,

                    BarcodeSize = machine.BarcodeSize ?? 0,
                    BillNotes = machine.BillNotes ?? "",

                    BarcodePrinterName = machine.Barcode_Printer_Name,

                    IsDeliveryPrinter = machine.IsDeliveryPrinter ?? false,
                    DeliveryPrinterName = machine.Delivery_Printer_Name,

                    AutoFinishSala = machine.AutoFinshSalaOreder ?? false,


                }
            };

            return result;
        }

        public async Task<bool> AddEditMachineSettingsAsync(MachineSettingsDTO dto)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try 
                {
                    var machine = await Db.tbl_cashier_machines
                        .FirstOrDefaultAsync(x =>
                                                x.Id == dto.Id &&
                                                x.SysK == SysK &&
                                                x.IsDeleted != true);

                    if (machine == null)
                        throw new Exception(Messages.MachineNotFound);

                    machine.Print_Usage = dto.PrintUsage; // طباعه بون الاستلام
                    machine.PrintKitchen = dto.PrintKitchen; // طباعه بون المطبخ
                    machine.Reciept_Printer_Name = dto.ReceiptPrinter; // طابعه الفواتير
                    machine.KitchenPrinter = dto.KitchenPrinter;  // اسم طابعه بون المطبخ
                    machine.Usage_Printer_Name = dto.UsagePrinter; //  اسم طابعه بون الاستلام
                    machine.BillCopies = dto.BillCopies; //  عدد مرات طباعة الرسيت
                    machine.BackupIndex = dto.BackupIndex; // عمل نسخ احتياطي
                    machine.ShowProductPicture = dto.ShowProductPicture;// عرض صور الأصناف
                    machine.ShowCategoryImage = dto.ShowCategoryImage; // عرض صورة الاقسام
                    machine.ProductBigPicture = dto.ProductBigPicture; // عرض الاصناف بحجم كبير في شاشة البيع
                    machine.BackupPath = dto.BackupPath; // مسار النسخ الاحطياتي
                    machine.Barcode_Printer_Name = dto.BarcodePrinter; // اسم طابعه الباركود
                    machine.BarcodeSize = dto.BarcodeSize; // حجم استيكر الباركود
                    machine.BillNotes = dto.BillNotes; // ملاحظات نهاية الفاتورة
                    machine.AutoFinishTakeaway = dto.AutoFinishTakeaway; // انهاء فاتورة التيك اوي في الحال
                    machine.AutoFinishDelivery = dto.AutoFinishDelivery; // انهاء فاتورة الدليفري في الحال
                    machine.AutoPrintTakeaway = dto.AutoPrintTakeaway; //  طباعة فاتورة التيك اوي عند الانهاء حالا
                    machine.SaleByStoreBalance = dto.SaleByStoreBalance; // صرف الأصناف التي لها رصيد بالمخزن فقط
                    machine.UseBillTypeInDailyCounts = dto.UseBillType; // ترقيم الفواتير اليومي يعتمد علي نوع الاوردر
                    machine.UseSmallTableView = dto.UseSmallTableView; // عرض الطاولات بحجم صغير في عرض الصالة
                    machine.AutoFinshSalaOreder = dto.AutoFinishSala; // انهاء فاتورة الصالة في الحال
                    machine.Delivery_Printer_Name = dto.DeliveryPrinter; // طابعه الدليفري
                    machine.IsDeliveryPrinter = dto.IsDeliveryPrinter; // طابعه الدليفري
                    machine.WeighBalanceStartCode = dto.WeightStartCode; // كود بادئة باركود الميزان
                    machine.WeightBarcodeUsingTotal = dto.WeightUsingTotal; // نوع باركود الميزان

                    machine.ShowTikwayClient = dto.ShowTikwayClient;
                    machine.ShowItemDiscountInSaleScreen = dto.ShowItemDiscountInSaleScreen;

                    machine.LastModifiedDate = DateTime.Now;
                    machine.LastActionUserId = UserId;

                    await Db.SaveChangesAsync();
                    tr.Commit();
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_cashier_machines",
                        action = ServerAction.Update,
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", machine.Id.ToString())
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                   

                    f.InsertIntoLog(
                        "tbl_cashier_machines",
                        "الإعدادات العامة",
                        "Update",
                        "تم تعديل إعدادات الجهاز",
                        null,
                        null,
                        machine.Id.ToString(),
                        UserId,
                        SessionId,
                        SysK
                    );

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> UpdateBranchSettingsAsync(BranchSettingsDTO dto)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var branch = await Db.tbl_branches
                        .FirstOrDefaultAsync(x =>
                                                 x.Id == dto.Id &&
                                                 x.SysK == SysK &&
                                                 x.IsDeleted != true);

                    branch.VatPercent = dto.VatPercent; //  نسبة الضريبة الإفتراضية
                    branch.DiscountPercent = dto.DiscountPercent; //نسبة الخصم الإفتراضية
                    branch.ChargingCost = dto.ChargingCost; //خدمة التوصيل الإفتراضية
                    branch.ServecePercent = dto.ServicePercent;  //نسبة الخدمة الإفتراضية 
                    branch.LogoUrl = dto.Currency;  //  اسم العملة  
                    branch.DayStartTime = dto.DayStart; //  وقت بداية اليوم
                    branch.DayEndTime = dto.DayEnd;  //  وقت نهايه اليوم
                    branch.ShowPaymentScreen = dto.ShowPaymentScreen;  //  اظهار شاشة الدفع
                    branch.ShowVisaPayment = dto.ShowVisa; //  اظهار الدفع بالفيزا في شاشة البيع
                    branch.ShowPaymentType = dto.ShowPaymentType;  //      اظهار نوع الدفع
                    branch.ShowSessionTotal = dto.ShowSessionTotal; // ظهور اجمالي الوردية للكاشير
                    branch.PointsActive = dto.PointsActive;  //  تفعيل نظام النقاط علي الفاتورة
                    branch.SaleStoreId = dto.SaleStoreId;  //  المخزن الافتراضي للبيع
                    branch.PurchaseStoreId = dto.PurchaseStoreId;  //  المخزن الافتراضي للشراء
                    branch.Locale = dto.Locale;  // اللغة
                    branch.WhatsappNo = dto.WhatsappNo;  // رقم المسؤول

                    branch.IsCountPerSession = dto.IsCountPerSession;
                    branch.AlwaysShowCategoriesinSaleScreen = dto.AlwaysShowCategoriesinSaleScreen;
                    branch.UseSameProductMultiTimsInSaleBill = dto.UseSameProductMultiTimsInSaleBill;
                    branch.CountIsSessionNotTimes = dto.CountIsSessionNotTimes;
                    branch.CaptinOrderNotRecieveBoon = dto.CaptinOrderNotRecieveBoon;
                    branch.SalesBySession = dto.SalesBySession;
                    branch.IsSaleCash = dto.IsSaleCash;
                    branch.ShowPriceAfterVat = dto.ShowPriceAfterVat;

                    branch.LastModifiedDate = DateTime.Now;
                    branch.LastActionUserId = UserId;
                    branch.MustUseMoneySafeForTrx = dto.MustUseMoneySafeForTrx;
                    branch.UseMoneySafeWhileSaleing = dto.UseMoneySafeWhileSaleing;
                    branch.UseOneSession = dto.UseOneSession;
                    branch.UseNumbersForNotes = dto.UseNumbersForNotes;

                    branch.UseNumbersForNotes = dto.UseNumbersForNotes;
                    branch.ProfitCostMethod = dto.ProfitCostMethod ?? 1; // <-- أضف هذا السطر (باسم العمود عندك)

              

                    await Db.SaveChangesAsync();
                    tr.Commit();
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_branches",
                        action = ServerAction.Update,
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", branch.Id.ToString())
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                   

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> GetUseMoneySafeWhileSaleing()
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                
                    return Db.tbl_branches.Find(BranchId, SysK).UseMoneySafeWhileSaleing ?? false;
               
            }
        }


    }
}