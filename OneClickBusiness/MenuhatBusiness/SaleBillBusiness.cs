using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Common;
using OneClickBusiness.Common.Enums;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using OneClickBusiness.Sync;
using OneClickData;
using OneClickData.Extentions;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting;
using System.Threading.Tasks;

using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickBusiness.MenuhatBusiness
{
    public class SaleBillBusiness : BaseService
    {
        SessionBusiness sessionBusiness;
        MoneySafeTransacionsBusiness moneyTrxBus = null;
        Functions d = null;

        public SaleBillBusiness(UnitOfWork uow) : base(uow)
        {
            sessionBusiness = new SessionBusiness(uow);
            moneyTrxBus = new MoneySafeTransacionsBusiness(uow);
            d = new Functions(uow.db);
        }

        

        // كلاس مساعد بدل Tuple
        public class DayRange
        {
            public DateTime startDate { get; set; }
            public DateTime endDate { get; set; }
        }

        public async Task<OrderRequestVM> CreateNewOrder(string billId, SaleBillDto dto)
        {
            if (dto.Transactions.Count > 0)
            {
                var Machine = Db.tbl_cashier_machines.AsNoTracking().FirstOrDefault(p => p.Id == MachineId && p.SysK == SysK);

                tbl_branches branch = await Db.tbl_branches.FindAsync(dto.BranchId, SysK);
                var discountPercent = branch?.DiscountPercent ?? 0;
                decimal totalDiscount = 0;
                dto.DiscountPercent = discountPercent;
                if (dto.type == 2 && (dto.TableId == null || dto.SalaCaptinId == null))
                {
                    throw new BadRequestException(Messages.TableOrHallCaptainRequired);
                }

                int No = 1;
                List<SaleBillTransactionDto> saleBillTransactions = new List<SaleBillTransactionDto>();
                foreach (var row in dto.Transactions)
                {
                    decimal discountValue = row.UnitPrice * row.Quantity * discountPercent / 100;
                    totalDiscount += discountValue;

                    //var tx = Db.tbl_sale_bill_transactions.FirstOrDefault(p => p.sale_bill_Id == billId && p.Product_Id == row.ItemId && p.ComponentId == null && p.SysK == SysK);
                    saleBillTransactions.Add(new SaleBillTransactionDto()
                    {
                        Id = row.Id, /*tx?.Id,*/
                        ItemId = row.ItemId,
                        ComponentID = null,
                        DiscountPercent = discountPercent,
                        DiscountValue = discountValue,
                        name = row.name,
                        notes = row.notes,
                        Quantity = row.Quantity,
                        relatedTrxID = null,
                        RowNo = No,
                        UnitId = row.UnitId,
                        UnitPrice = row.UnitPrice,
                        KitchenPrinded = (Machine.PrintKitchen == true || Machine.Print_Usage == true),
                    });
                    No++;
                }

                List<SaleBillTransactionDto> saleBillAdditions = new List<SaleBillTransactionDto>();

                if (dto.Additions != null && dto.Additions.Any())
                {
                    int additionIndex = 0;

                    foreach (SaleBillTransactionDto ad in dto.Additions)
                    {
                        var parent = dto.Transactions.FirstOrDefault(x =>
                                x.ItemId == ad.RelatedItemId ||
                                x.ComponentID == ad.RelatedItemId);
                        saleBillAdditions.Add(new SaleBillTransactionDto()
                        {
                            Id = ad.Id,
                            ItemId = ad.ItemId,
                            name = ad.name,

                            ComponentID = null,

                            Quantity = ad.Quantity,
                            UnitId = ad.UnitId,
                            UnitPrice = ad.UnitPrice,

                            DiscountPercent = 0,
                            DiscountValue = 0,

                            notes = "",

                            relatedTrxID = null,

                            RelatedRowNo = parent?.RowNo,

                            // ❌ بلاش تعتمد عليه خالص
                            RelatedItemId = ad.RelatedItemId,
                            RowNo = saleBillTransactions.Count + additionIndex + 1,



                            KitchenPrinded = (Machine.PrintKitchen == true || Machine.Print_Usage == true),
                        });
                    }
                }
                dto.DiscountValue = totalDiscount;
                decimal services = (((branch.ServecePercent ?? 0) * (dto.Total - dto.DiscountValue) / 100) ?? 0).removeZeros();
                decimal totlaAfterService = ((dto.Total - dto.DiscountValue + services) ?? 0).removeZeros();
                decimal vatValue = ((branch.VatPercent ?? 0) * totlaAfterService / 100).removeZeros();
                decimal EntertainmentValue = (((branch.EntertainmentTaxPercent ?? 0) * dto.Total / 100) ?? 0).removeZeros();

                //Add Or Edit SaleBill

                var currentbill = await Db.tbl_SaleBills.FirstOrDefaultAsync(p => p.Id == billId && p.SysK == SysK);
                SaleBillDto billDto = new SaleBillDto()
                {
                    BillDate = currentbill?.Date == null ? DateTime.Now : currentbill.Date,
                    StoreId = dto.StoreId,

                    type = dto.type,
                    Printed = false,
                    User_Id = dto.User_Id,
                    BranchId = dto.BranchId,
                    Session_Id = dto.Session_Id,
                    IsRefund = false,

                    Client_Id = null,
                    Client_Name = null,
                    Client_Phone = null,
                    Client_Address = null,

                    Total = dto.Total,
                    DiscountPercent = dto.DiscountPercent,
                    DiscountValue = dto.DiscountValue,
                    Service = services.removeZeros(),
                    VatPercent = branch.VatPercent ?? 0,
                    VatValue = vatValue,
                    EntertainmentValue = EntertainmentValue,
                    ChargingCost = dto.ChargingCost,
                    FinalValue = totlaAfterService + vatValue + dto.ChargingCost,
                    CashPaid = totlaAfterService + vatValue + dto.ChargingCost,
                    Bill_Paid = totlaAfterService + vatValue + dto.ChargingCost,
                    VisaPaid = 0,
                    RestPaid = 0,
                    Paid = totlaAfterService + vatValue + dto.ChargingCost,
                    Rest = 0,

                    paymentTypeId = 1,
                    Is_Cash = true,
                    SalaCaptinId = dto.type == 2 ? dto.SalaCaptinId : null,
                    TableId = dto.type == 2 ? dto.TableId : null,
                    IsDone = false,
                    CountIsSessionNotTimes = branch.CountIsSessionNotTimes,
                    UseBillTypeInDailyCounts = Machine.UseBillTypeInDailyCounts,

                    PersonsCount = dto.PersonsCount,

                    Transactions = saleBillTransactions,
                    Additions = saleBillAdditions,
                };

                if (dto.type == 2)
                {
                    var tableBusyState = Db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.SysK == SysK && p.IsDone != true && p.TableId == billDto.TableId && (billId == null || p.Id != billId)).Any();
                    if (tableBusyState == true)
                    {
                        throw new BadRequestException(Messages.InvoiceSaveFailedTableOccupied);
                    }
                }

                var saleBill = await AddEditSaleBillAsync(billId, SysK, billDto, true);

                if (saleBill is null)
                {
                    return null;
                }
                return await GetOrderById(saleBill.Id);

            }
            else
            {
                return null;
            }
        }
        public async Task<OrderRequestVM> GetOrderById(string orderId)
        {
            var bill = await Db.tbl_SaleBills
                .Include("tbl_sale_bill_transactions.tbl_product")
                .Include("tbl_sale_bill_transactions.tbl_component")
                .Include("tbl_casher_sessions.tbl_cashier_machines")
                .FirstOrDefaultAsync(x => x.Id == orderId && x.SysK == SysK);

            if (bill == null)
                return null;

            var storeId = Db.tbl_stock_permissions
                .Where(x => x.ConstraintRowId == bill.Id && x.IsDeleted != true && x.SysK == SysK)
                .Select(x => x.store_id)
                .FirstOrDefault();

            var request = new OrderRequestVM
            {
                Id = bill.Id,
                StoreId = storeId,
                PersonCount = bill.PersonsCount ?? 0,
                TableId = bill.TableId,
                CaptinId = bill.SalaCaptinId,
                Total = bill.Total ?? 0
            };

            var transactions = bill.tbl_sale_bill_transactions
                .Where(x => x.RelatedTransactionId == null && x.IsDeleted != true && x.SysK == SysK)
                .OrderBy(x => x.No)
                .ToList();

            foreach (var trx in transactions)
            {
                var item = new OrderItemRequest
                {
                    TrxId = trx.Id,
                    ItemId = trx.Product_Id ?? trx.ComponentId,
                    Name = trx.Name,
                    Quantity = trx.Quantity ?? 0,
                    UnitId = trx.UnitId,
                    UnitPrice = trx.UnitPrice ?? 0,
                    Notes = trx.Notes,

                    Additions = bill.tbl_sale_bill_transactions
                        .Where(x => x.RelatedTransactionId == trx.Id && x.IsDeleted != true)
                        .Select(x => new OrderAdditionRequest
                        {
                            TrxId = x.Id,
                            AdditionId = x.Product_Id,        // Product Id
                            Name = x.Name,
                            Quantity = x.Quantity ?? 0,
                            UnitPrice = x.UnitPrice ?? 0,
                        })
                        .ToList()
                };

                request.Items.Add(item);
            }

            return request;
        }

        // دالة تقريب الكاشير: أي رقم ≥ 0.9 بعد الفاصلة يقرب لأعلى
        private decimal RoundCashier(decimal value)
        {
            // قرب لأقرب 0.01
            decimal rounded = Math.Round(value, 2, MidpointRounding.AwayFromZero);

            decimal integerPart = Math.Floor(rounded);
            decimal fraction = rounded - integerPart;

            // أي رقم ≥ 0.9 بعد الفاصلة → نقرب للعدد الصحيح التالي
            if (fraction >= 0.9m)
                return integerPart + 1;

            return rounded;
        }

        public async Task FinishOrder(
            string billId,
            bool isAdmin,
            string deliveryId = null,
            decimal? paidAmount = null)
        {
            try
            {
                var sessionId = await sessionBusiness.GetCurrentSessionId();

                if (string.IsNullOrEmpty(sessionId))
                    throw new BadRequestException(Messages.ShiftMustBeOpened);

                var bill = await Db.tbl_SaleBills
                    .Include(p => p.tbl_sale_bill_transactions)
                    .Include(p => p.tbl_deliverymen)
                    .Include(p => p.tbl_clients)
                    .FirstOrDefaultAsync(p =>
                        p.Id == billId &&
                        p.IsDeleted != true &&
                        p.IsDone != true &&
                        p.SysK == SysK);

                if (bill == null)
                    throw new NotFoundException(Messages.InvoiceNotFoundOrDeleted);


                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(x => x.Id == bill.BranchId && x.SysK == SysK && x.IsDeleted != true);


                // منع إنهاء طلب من وردية أخرى
                if (branch?.SalesBySession == true &&
                    bill.Session_Id != null &&
                    bill.Session_Id != sessionId &&
                    !isAdmin)
                {
                    throw new BadRequestException(Messages.OrderCannotBeFinishedFromAnotherSession);
                }


                // تيك أواي أو أي نوع غير الدليفري يحتاج فحص الدفع
                if (bill.type != Helper.ToArabic(OrderType.Delivery))
                {
                    HandlePaymentIfNeeded(bill, branch, paidAmount);
                }
                else
                {
                    // دليفري
                    if (string.IsNullOrEmpty(deliveryId))
                        throw new BadRequestException(Messages.SelectDriver);

                    bill.DeliveryManId = deliveryId;
                }


                // حساب وقت الطلب
                var timeSpan = DateTime.Now.Subtract(bill.Date);

                if (timeSpan.Days > 0)
                    bill.TableTime = $"{timeSpan.Hours + (timeSpan.Days * 24)} : {timeSpan.Minutes}";
                else
                    bill.TableTime = $"{timeSpan.Hours} : {timeSpan.Minutes}";


                bill.Session_Id = sessionId;
                bill.IsDone = true;
                bill.LastModifiedDate = DateTime.Now;
                bill.LastActionUserId = UserId;


                await Db.SaveChangesAsync();


                ServerChanges.SaveServerChanges(new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerAction.Update,
                    tableName = "tbl_SaleBills",
                    keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", bill.Id)
                    },
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = SysK
                });


                // واتساب الدليفري فقط
                if (bill.type == Helper.ToArabic(OrderType.Delivery))
                {
                    SendDeliveryWhatsappMessage(bill, branch);
                }

            }
            catch
            {
                throw;
            }
        }

        private void SendDeliveryWhatsappMessage(tbl_SaleBills bill, tbl_branches branch)
        {
            if (branch?.WhatsappActive != true)
                return;
            if (bill.Client_Id == null)
                return;

            var phone = bill.tbl_clients?.client_phone;

            if (string.IsNullOrWhiteSpace(phone))
                return;

            string items = "";

            int? countBill = branch.IsCountPerSession == true
                ? bill.CountPerSession
                : bill.Count;

            foreach (var item in bill.tbl_sale_bill_transactions)
            {
                string qty = Math.Round((double)item.Quantity, 3)
                    .ToString("0.##")
                    .PadRight(6);

                string name = item.Name.Length > 12
                    ? item.Name.Substring(0, 12)
                    : item.Name.PadRight(12);

                string price = Math.Round((double)item.UnitPrice, 2)
                    .ToString("0.##")
                    .PadLeft(6);

                string total = Math.Round((double)(item.UnitPrice * item.Quantity), 2)
                    .ToString("0.##")
                    .PadLeft(7);

                items += $"{qty} {name} * {price} = {total}\n";
            }

            string deliveryPhone = bill.tbl_deliverymen?.de_Phone1 ?? "غير متوفر";

            string msg =
                $"📦 *{branch.branch_name}*\n" +
                $"━━━━━━━━━━━━━━━━━━━━━━\n" +
                $"📋 *حالة الأوردر:* جاري التوصيل\n" +
                $"🧍 *اسم الطيار:* {bill.tbl_deliverymen?.de_name} - 📞 {deliveryPhone}\n" +
                $"🔢 *رقم الطلب:* {countBill}\n" +
                $"🕒 *وقت خروج الطلب:* {DateTime.Now:yyyy/MM/dd - hh:mm tt}\n" +
                $"━━━━━━━━━━━━━━━━━━━━━━\n" +
                $"*الكمية  الصنف        السعر  القيمة*\n" +
                $"{items}" +
                $"━━━━━━━━━━━━━━━━━━━━━━\n" +
                $"🚚 *خدمة التوصيل:* {Math.Round(Convert.ToDouble(bill.ChargingCost), 2)}\n" +
                $"💰 *الإجمالي:* {Math.Round(Convert.ToDouble(bill.FinalValue), 2)}";




        }

        private void HandlePaymentIfNeeded(tbl_SaleBills bill, tbl_branches branch, decimal? paidAmount = null)
        {
            if (branch?.ShowPaymentScreen != true)
                return;

            // السماح بالآجل (0) لكن لازم القيمة تكون مرسلة
            if (!paidAmount.HasValue)
                paidAmount = 0;
            //    throw new BadRequestException(Messages.InvalidPaidAmount);

            bill.Paid = paidAmount.Value;
            bill.Rest = paidAmount.Value - (bill.FinalValue ?? 0);
        }

        public async Task<tbl_SaleBills> AddEditSaleBillAsync(string oldBillId, string SysK, SaleBillDto dto, bool isTablet = false)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            string failBillId = null;
            var serverChangesList = new List<ServerChangeDTO>();

            using (var db = new Entities(Uow.CS))
            using (var dbTran = db.Database.BeginTransaction())
            {
                try
                {
                    decimal totalAfterDiscount = (dto.Total ?? 0) - (dto.DiscountValue ?? 0);
                    decimal totalAfterService = totalAfterDiscount + (dto.Service ?? 0);
                    decimal totalAfterVat = RoundCashier(totalAfterService + (dto.VatValue ?? 0));
                    decimal finalValue = totalAfterVat + (dto.ChargingCost ?? 0);

                    tbl_SaleBills oldBill = string.IsNullOrEmpty(oldBillId) ? null : await db.tbl_SaleBills.FindAsync(oldBillId, SysK);
                    var billId = oldBill?.Id ?? dto.Id ?? Guid.NewGuid().ToString();
                    failBillId = billId;

                    tbl_SaleBills bill = await db.tbl_SaleBills.FindAsync(billId, SysK);
                    bool isNewBill = bill == null;

                    if (isNewBill)
                    {
                        bill = new tbl_SaleBills { Id = billId, SysK = SysK };
                        db.tbl_SaleBills.Add(bill);
                    }

                    // ====== set bill properties ======
                    bill.Date = oldBill?.Date ?? dto.BillDate;
                    bill.BranchId = oldBill?.BranchId ?? dto.BranchId;
                    bill.User_Id = dto.User_Id;
                    bill.Session_Id = (oldBill?.IsDone == true) ? oldBill.Session_Id : dto.Session_Id;

                    if (!isNewBill)
                    {
                        bill.Count = oldBill.Count;
                        bill.DailyCount = oldBill.DailyCount;
                        bill.CountPerSession = oldBill.CountPerSession;
                        bill.YearCount = oldBill.YearCount;
                    }

                    // ====== Helper Function لمنع تكرار كود الـ ServerChange ======
                    void AddChange(string tableName, string id, ServerAction action)
                    {
                        serverChangesList.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = action,
                            tableName = tableName,
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    // ====== Helper Function لمنع تكرار كود حذف خزائن الفاتورة القديمة ======
                    void SoftDeleteOldSafes()
                    {
                        var oldSafes = db.tbl_MoneySafeTrxs.Where(p => p.IsDeleted != true && p.BillId == bill.Id && p.SysK == SysK).ToList();
                        foreach (var trx in oldSafes)
                        {
                            trx.IsPermanentlyDeleted = true;
                            trx.IsDeleted = true;
                            trx.LastModifiedDate = DateTime.Now;
                            trx.LastActionUserId = dto.User_Id;
                            AddChange("tbl_MoneySafeTrxs", trx.Id, ServerAction.Update);
                        }
                    }

                    // تحويل النوع الرقمي لنص (كلاسيك متوافق مع 4.8)
                    switch (dto.type)
                    {
                        case -1: bill.type = "قاعة"; break;
                        case 0: bill.type = "تيك اواي"; break;
                        case 1: bill.type = "دليفري"; break;
                        case 2: bill.type = "صالة"; break;
                        case 3: bill.type = "بالسيارة"; break;
                        default: bill.type = dto.type.ToString(); break;
                    }

                    bill.SysK = Uow.SysK;
                    bill.RoomId = dto.RoomId;
                    bill.DeviceId = dto.DeviceId;
                    bill.KitchenDone = oldBill?.KitchenDone;
                    bill.KitchenPrinted = oldBill?.KitchenPrinted;
                    bill.Printed = oldBill?.Printed;
                    bill.SalaCaptinId = dto.SalaCaptinId;
                    bill.PersonsCount = dto.PersonsCount;
                    bill.TableId = dto.TableId;
                    bill.TableTime = dto.TableTime;
                    bill.CollectedFromDeliver = oldBill?.CollectedFromDeliver;
                    bill.Client_Id = dto.Client_Id;
                    bill.Client_Name = dto.Client_Name;
                    bill.Client_Phone = dto.Client_Phone;
                    bill.Client_Address = dto.Client_Address;
                    bill.Total = dto.Total ?? 0;
                    bill.DiscountPercent = dto.DiscountPercent ?? 0;
                    bill.DiscountValue = dto.DiscountValue ?? 0;
                    bill.TotalAfterDiscount = totalAfterDiscount;
                    bill.Service = dto.Service ?? 0;
                    bill.TotalAfterService = totalAfterService;
                    bill.VatPercent = dto.VatPercent ?? 0;
                    bill.VatValue = dto.VatValue ?? 0;
                    bill.TotalAfterVat = totalAfterVat;
                    bill.ChargingCost = dto.ChargingCost ?? 0;
                    bill.FinalValue = finalValue;
                    bill.CashPaid = dto.CashPaid ?? 0;
                    bill.VisaPaid = dto.VisaPaid ?? 0;
                    bill.RestPaid = dto.RestPaid ?? 0;
                    bill.Paid = dto.Paid ?? 0;
                    bill.Rest = dto.Rest ?? 0;
                    bill.is_refund = dto.IsRefund;
                    bill.Is_Cash = dto.Is_Cash;
                    bill.IsCashVisa = dto.IsCashVisa;
                    bill.IsVisa = dto.IsVisa;
                    bill.paymentTypeId = dto.paymentTypeId;
                    bill.IsDone = oldBill?.IsDone ?? dto.IsDone;
                    bill.IsDeleted = false;
                    bill.EMenuBillId = dto.EMenuBillId;
                    bill.DeliveryAreaCostId = dto.DeliveryAreaCostId;
                    bill.DeliveryManId = oldBill?.DeliveryManId;
                    bill.Notes = dto.Notes;
                    bill.InKitchen = dto.InKitchen;
                    bill.CarType = dto.CarType;
                    bill.CarColor = dto.CarColor;
                    bill.CarPlateNo = dto.CarPlateNo;
                    bill.IsManyMoneySafes = dto.IsMethodsOfPayment;
                    bill.Bill_Paid = dto.Bill_Paid;
                    bill.Bill_Rest = dto.Bill_Rest;

                    if (isNewBill)
                    {
                        bill.CreatedDate = DateTime.Now;
                        bill.CreatedUserId = dto.User_Id;
                    }
                    else
                    {
                        bill.LastModifiedDate = DateTime.Now;
                        bill.LastActionUserId = dto.User_Id;
                    }

                    AddChange("tbl_SaleBills", bill.Id, isNewBill ? ServerAction.Insert : ServerAction.Update);

                    // ====== handle stock permissions ======
                    var existingPermsForBill = db.tbl_stock_permissions.Where(p => p.SysK == Uow.SysK && p.IsDeleted != true && p.ConstraintRowId == bill.Id).ToList();
                    var oldPermId = existingPermsForBill.FirstOrDefault()?.Id;

                    var perm = await AddEditStockPermissionAsync(db, oldPermId, new StockPermissionDto
                    {
                        Date = dto.BillDate,
                        BranchId = bill.BranchId ?? dto.BranchId,
                        ConstraintId = bill.Id,
                        ConstraintTypeId = (dto.IsRefund ?? false) ? 4 : 2,
                        IsIn = (dto.IsRefund ?? false),
                        SessionId = bill.Session_Id,
                        StoreId = dto.StoreId,
                        UserId = bill.User_Id,
                    }, serverChangesList);

                    if (perm == null) throw new Exception("خطأ في حفظ إذن الصرف الخاص بالفاتورة");

                    // Soft Delete للإذنيات القديمة
                    var permIdsForThisBill = db.tbl_stock_permissions.Where(p => p.IsDeleted != true && p.ConstraintRowId == bill.Id && p.SysK == Uow.SysK).Select(p => p.Id).ToList();
                    if (permIdsForThisBill.Any())
                    {
                        var oldInfos = db.tbl_stock_permissions_info.Where(p => permIdsForThisBill.Contains(p.stock_permission_id) && p.SysK == SysK && p.IsDeleted != true).ToList();
                        foreach (var info in oldInfos)
                        {
                            info.IsDeleted = true;
                            info.LastModifiedDate = DateTime.Now;
                            info.LastActionUserId = dto.User_Id;
                            AddChange("tbl_stock_permissions_info", info.Id, ServerAction.Update);
                        }
                    }

                    // ====== handle transactions ======
                    var transactions = db.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.sale_bill_Id == bill.Id && p.RelatedTransactionId == null && p.SysK == Uow.SysK).ToList();
                    var AddsTrxs = db.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.sale_bill_Id == bill.Id && p.RelatedTransactionId != null && p.SysK == Uow.SysK).ToList();
                    var deletedRows = db.tbl_sale_bill_transactions.Where(p => p.IsDeleted == true && p.sale_bill_Id == bill.Id && p.SysK == Uow.SysK).ToList();

                    foreach (var item in deletedRows) item.QuantityToPrint = 0;

                    // ====== main transactions ======
                    if (dto.Transactions != null)
                    {
                        foreach (var trxDto in dto.Transactions)
                        {
                            trxDto.BillId = bill.Id;
                            trxDto.UserId = bill.User_Id;
                            trxDto.SessionId = bill.Session_Id;
                            trxDto.BillCount = bill.Count;

                            var newTrx = await AddEditSaleBillTransactionAsync(db, trxDto.Id, trxDto, bill.DiscountPercent ?? 0, isTablet, serverChangesList);
                            if (newTrx == null) throw new Exception($"خطأ في حفظ {trxDto?.name}");
                            trxDto.Id = newTrx.Id;

                            transactions.RemoveAll(p => p.Id == trxDto.Id);

                            var product = !string.IsNullOrEmpty(trxDto.ItemId) ? await db.tbl_product.AsNoTracking().FirstOrDefaultAsync(p => p.Id == trxDto.ItemId && p.SysK == SysK) : null;

                            if (product?.StockTypeIndex == 1)
                            {
                                decimal factor = 1;
                                if (product.UnitId != trxDto.UnitId)
                                {
                                    var trxUnitQty = await db.tbl_units.AsNoTracking().Where(u => u.Id == trxDto.UnitId && u.SysK == Uow.SysK).Select(u => (decimal?)u.QuantityFromParent).FirstOrDefaultAsync() ?? 1;
                                    var productUnitQty = product.tbl_units?.QuantityFromParent ?? 1;
                                    if (productUnitQty == 0) productUnitQty = 1;
                                    factor = trxUnitQty / productUnitQty;
                                }

                                foreach (var pr_co in product.tbl_product_components?.Where(c => c.IsDeleted != true && c.SysK == Uow.SysK) ?? new List<tbl_product_components>())
                                {
                                    if (await AddEditStockPermissionInfoAsync(db, null, new StockPermissionInfoDto
                                    {
                                        ComponentId = pr_co.Component_Id,
                                        InQuantity = (dto.IsRefund ?? false) ? pr_co.Quantity.GetValueOrDefault() * trxDto.Quantity * factor : 0,
                                        OutQuantity = (dto.IsRefund ?? false) ? 0 : pr_co.Quantity.GetValueOrDefault() * trxDto.Quantity * factor,
                                        No = trxDto.RowNo,
                                        StockPermissionId = perm.Id,
                                        UnitId = pr_co.UnitId,
                                        TransactionId = newTrx.Id
                                    }, serverChangesList) == null) throw new Exception($"خطأ في حفظ مخزون {trxDto?.name}");
                                }
                            }
                            else
                            {
                                if (await AddEditStockPermissionInfoAsync(db, null, new StockPermissionInfoDto
                                {
                                    ItemId = trxDto.ItemId,
                                    ComponentId = trxDto.ComponentID,
                                    InQuantity = (dto.IsRefund ?? false) ? trxDto.Quantity : 0,
                                    OutQuantity = (dto.IsRefund ?? false) ? 0 : trxDto.Quantity,
                                    No = trxDto.RowNo,
                                    StockPermissionId = perm.Id,
                                    UnitId = trxDto.UnitId,
                                    TransactionId = newTrx.Id
                                }, serverChangesList) == null) throw new Exception($"خطأ في حفظ مخزون {trxDto?.name}");
                            }
                        }
                    }

                    // ====== additions ======
                    if (dto.Additions != null)
                    {
                        foreach (var trxDto in dto.Additions)
                        {
                            string mainTrxId = trxDto.relatedTrxID ?? dto.Transactions?.FirstOrDefault(p => (p.ItemId == null || p.ItemId == trxDto.RelatedItemId) && (p.ComponentID == null || p.ComponentID == trxDto.RelatedItemId) && (trxDto.RelatedRowNo == null || p.RowNo == trxDto.RelatedRowNo))?.Id;
                            if (mainTrxId == null) throw new Exception($"خطأ في ربط الإضافة {trxDto?.name}");

                            trxDto.BillId = bill.Id;
                            trxDto.relatedTrxID = mainTrxId;
                            trxDto.UserId = bill.User_Id;
                            trxDto.SessionId = bill.Session_Id;
                            trxDto.BillCount = bill.Count;

                            var newTrx = await AddEditSaleBillTransactionAsync(db, trxDto.Id, trxDto, bill.DiscountPercent ?? 0, isTablet, serverChangesList);
                            if (newTrx == null) throw new Exception($"خطأ في حفظ {trxDto?.name}");
                            trxDto.Id = newTrx.Id;

                            AddsTrxs.RemoveAll(p => p.Id == trxDto.Id);

                            var addedProduct = !string.IsNullOrEmpty(trxDto.ItemId) ? await db.tbl_product.AsNoTracking().FirstOrDefaultAsync(p => p.Id == trxDto.ItemId && p.SysK == SysK) : null;

                            if (addedProduct?.StockTypeIndex == 1)
                            {
                                foreach (var pr_co in addedProduct.tbl_product_components?.Where(p => p.SysK == Uow.SysK) ?? new List<tbl_product_components>())
                                {
                                    decimal factor = 1;
                                    if (pr_co.UnitId != trxDto.UnitId)
                                    {
                                        var trxUnitQty = await db.tbl_units.AsNoTracking().Where(u => u.Id == trxDto.UnitId).Select(u => (decimal?)u.QuantityFromParent).FirstOrDefaultAsync() ?? 1;
                                        var compUnitQty = pr_co.tbl_units?.QuantityFromParent ?? 1;
                                        if (compUnitQty == 0) compUnitQty = 1;
                                        factor = trxUnitQty / compUnitQty;
                                    }

                                    if (await AddEditStockPermissionInfoAsync(db, null, new StockPermissionInfoDto
                                    {
                                        ComponentId = pr_co.Component_Id,
                                        InQuantity = (dto.IsRefund ?? false) ? pr_co.Quantity.GetValueOrDefault() * trxDto.Quantity * factor : 0,
                                        OutQuantity = (dto.IsRefund ?? false) ? 0 : pr_co.Quantity.GetValueOrDefault() * trxDto.Quantity * factor,
                                        No = trxDto.RowNo,
                                        StockPermissionId = perm.Id,
                                        UnitId = pr_co.UnitId,
                                        TransactionId = newTrx.Id,
                                        UserId = bill.User_Id
                                    }, serverChangesList) == null) throw new Exception($"خطأ في حفظ مخزون إضافة {trxDto?.name}");
                                }
                            }
                            else
                            {
                                if (await AddEditStockPermissionInfoAsync(db, null, new StockPermissionInfoDto
                                {
                                    ItemId = trxDto.ItemId,
                                    ComponentId = trxDto.ComponentID,
                                    InQuantity = (dto.IsRefund ?? false) ? trxDto.Quantity : 0,
                                    OutQuantity = (dto.IsRefund ?? false) ? 0 : trxDto.Quantity,
                                    No = trxDto.RowNo,
                                    StockPermissionId = perm.Id,
                                    UnitId = trxDto.UnitId,
                                    TransactionId = newTrx.Id,
                                    UserId = bill.User_Id
                                }, serverChangesList) == null) throw new Exception($"خطأ في حفظ مخزون إضافة {trxDto?.name}");
                            }
                        }
                    }

                    // ====== soft delete remaining old transactions ======
                    foreach (var trx in transactions.Concat(AddsTrxs))
                    {
                        trx.QuantityToPrint = (trx.Quantity ?? 0).removeZeros();
                        trx.QuantityPrinted = (trx.Quantity ?? 0).removeZeros();
                        trx.IsDeleted = true;
                        trx.IsPermanentlyDeleted = true;
                        trx.LastModifiedDate = DateTime.Now;
                        trx.LastActionUserId = dto.User_Id;

                        AddChange("tbl_sale_bill_transactions", trx.Id, ServerAction.Update);
                    }

                    // ====== handle money safes ======
                    SoftDeleteOldSafes();

                    string clientName = "نقدي";
                    if (bill.Client_Id != null)
                        clientName = db.tbl_clients.AsNoTracking().Where(c => c.Id == bill.Client_Id && c.SysK == SysK).Select(c => c.client_name).FirstOrDefault() ?? "نقدي";

                    string safeNotes = (dto.IsRefund ?? false)
                        ? $"استلام الفاتورة رقم {bill.Count} الخاصة بالعميل {clientName} الي الخزينة مباشرة"
                        : $"سداد الفاتورة رقم {bill.Count} الخاصة بالعميل {clientName} من الخزينة مباشرة";

                    string constraintId = (dto.IsRefund ?? false) ? "2" : "1";
                    decimal moneyIn = 0, moneyOut = 0;
                    string targetSafeId = null;

                    if (dto.safes != null && dto.safes.Count > 0)
                    {
                        foreach (var safe in dto.safes)
                        {
                            if (safe.Value <= 0) continue;
                            moneyIn = (dto.IsRefund ?? false) ? 0 : safe.Value;
                            moneyOut = (dto.IsRefund ?? false) ? safe.Value : 0;
                            targetSafeId = safe.SafeId;

                            await moneyTrxBus.AddMoneySafeTransactionBill(db, null, new MoneySafesTrxsBillDto()
                            {
                                BillId = bill.Id,
                                CasherMachineId = Uow.MachineId,
                                SafeId = targetSafeId,
                                ConstraintId = constraintId,
                                Date = DateTime.Now,
                                MoneyIn = moneyIn,
                                MoneyOut = moneyOut,
                                Notes = safeNotes,
                                SessionId = bill.Session_Id,
                                UserId = dto.User_Id
                            }, serverChangesList);
                        }
                    }
                    else if (dto.TreasuryId != null && bill.Bill_Paid > 0)
                    {
                        moneyIn = (dto.IsRefund ?? false) ? 0 : bill.FinalValue ?? 0;
                        moneyOut = (dto.IsRefund ?? false) ? bill.FinalValue ?? 0 : 0;
                        targetSafeId = dto.TreasuryId;

                        await moneyTrxBus.AddMoneySafeTransactionBill(db, null, new MoneySafesTrxsBillDto()
                        {
                            BillId = bill.Id,
                            CasherMachineId = Uow.MachineId,
                            SafeId = targetSafeId,
                            ConstraintId = constraintId,
                            Date = DateTime.Now,
                            MoneyIn = moneyIn,
                            MoneyOut = moneyOut,
                            Notes = safeNotes,
                            SessionId = bill.Session_Id,
                            UserId = dto.User_Id
                        }, serverChangesList);
                    }
                    else if (bill.VisaPaid > 0)
                    {
                        moneyIn = (dto.IsRefund ?? false) ? 0 : bill.VisaPaid ?? 0;
                        moneyOut = (dto.IsRefund ?? false) ? bill.VisaPaid ?? 0 : 0;
                        targetSafeId = await db.tbl_MoneySafes.AsNoTracking().Where(p => p.BranchId == bill.BranchId && p.IsVisa == true && p.IsDeleted != true).Select(p => p.Id).FirstOrDefaultAsync() ?? "11111111";

                        await moneyTrxBus.AddMoneySafeTransactionBill(db, null, new MoneySafesTrxsBillDto()
                        {
                            BillId = bill.Id,
                            CasherMachineId = Uow.MachineId,
                            SafeId = targetSafeId,
                            ConstraintId = constraintId,
                            Date = DateTime.Now,
                            MoneyIn = moneyIn,
                            MoneyOut = moneyOut,
                            Notes = safeNotes,
                            SessionId = bill.Session_Id,
                            UserId = dto.User_Id
                        }, serverChangesList);
                    }

                    // ====== حجز الأرقام التسلسلية بأمان داخل نفس الـ Transaction قبل الحفظ الفعلي ======
                    if (isNewBill)
                    {
                        if (db.Database.Connection.State != ConnectionState.Open)
                            db.Database.Connection.Open();

                        var sqlCon = (SqlConnection)db.Database.Connection;
                        var sqlTran = (SqlTransaction)dbTran.UnderlyingTransaction;

                        var counts = GetCount(
     sqlCon,
     sqlTran,
     bill.BranchId ?? dto.BranchId,
     bill.Session_Id,
     dto.type,
     bill.Date,
     dto.CountIsSessionNotTimes ?? false,
     dto.UseBillTypeInDailyCounts ?? false,
     dto.IsRefund ?? false);

                        bill.Count = counts.count;
                        bill.DailyCount = counts.sessionCount;
                        bill.CountPerSession = counts.sessionCount;
                        bill.YearCount = counts.yearCount;

                        if (dto.Transactions != null)
                        {
                            foreach (var trxDto in dto.Transactions)
                                trxDto.BillCount = bill.Count;
                        }

                        if (dto.Additions != null)
                        {
                            foreach (var addDto in dto.Additions)
                                addDto.BillCount = bill.Count;
                        }

                        string clientNameFinal = "نقدي";
                        if (bill.Client_Id != null)
                            clientNameFinal = await db.tbl_clients.AsNoTracking()
                                .Where(c => c.Id == bill.Client_Id && c.SysK == SysK)
                                .Select(c => c.client_name)
                                .FirstOrDefaultAsync() ?? "نقدي";

                        string finalSafeNotes = (dto.IsRefund ?? false)
                            ? $"استلام الفاتورة رقم {bill.Count} الخاصة بالعميل {clientNameFinal} الي الخزينة مباشرة"
                            : $"سداد الفاتورة رقم {bill.Count} الخاصة بالعميل {clientNameFinal} من الخزينة مباشرة";

                        foreach (var entry in db.ChangeTracker.Entries<tbl_MoneySafeTrxs>()
                            .Where(e => e.State == EntityState.Added && e.Entity.BillId == bill.Id))
                        {
                            entry.Entity.Notes = finalSafeNotes;
                        }
                    }

                    await db.SaveChangesAsync();
                    dbTran.Commit();

                    foreach (var sc in serverChangesList) ServerChanges.SaveServerChanges(sc);

                    SaveBillVersion(bill.Id, isNewBill ? "INSERT" : "UPDATE", dto.User_Id, Uow.MachineId.ToString(), SysK, db);

                    return bill;
                }
                catch (Exception ex)
                {
                    try { dbTran.Rollback(); } catch { }
                    throw new ServerException(
                        $"حدث خطأ أثناء حفظ الفاتورة (BranchId={dto.BranchId}, SessionId={dto.Session_Id}, BillId={failBillId})", ex);
                }
            }
        }

        public SaleBillCount GetCount(
            int branchId,
            string sessionId,
            int type,
            DateTime billDate,
            bool countIsSessionNotTimes,
            bool useBillTypeInDailyCounts,
            bool isRefund = false)
        {
            using (var con = new SqlConnection(Uow.CS))
            {
                con.Open();
                using (var tran = con.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    var result = GetCount(
                        con,
                        tran,
                        branchId,
                        sessionId,
                        type,
                        billDate,
                        countIsSessionNotTimes,
                        useBillTypeInDailyCounts,
                        isRefund);

                    tran.Commit();
                    return result;
                }
            }
        }

        public SaleBillCount GetCount(
            SqlConnection con,
            SqlTransaction transaction,
            int branchId,
            string sessionId,
            int type,
            DateTime billDate,
            bool countIsSessionNotTimes,
            bool useBillTypeInDailyCounts,
            bool isRefund = false)
        {
            if (con == null)
                throw new ArgumentNullException(nameof(con));

            if (con.State != ConnectionState.Open)
                con.Open();

            if (countIsSessionNotTimes && string.IsNullOrWhiteSpace(sessionId))
                throw new ArgumentException("SessionId cannot be null or empty when counting by session.");

            string orderType = type == -1 ? "قاعة" :
                               type == 0 ? "تيك اواي" :
                               type == 1 ? "دليفري" :
                               type == 2 ? "صالة" : "بالسيارة";

            int count = GetNextNumber(
                con,
                transaction,
                branchId,
                orderType,
                null,
                null,
                sessionId,
                billDate,
                "Count",
                useSession: false,
                useDateRange: false,
                useType: false,
                isRefund: isRefund,
                yearFilter: false);

            int yearCount = GetNextNumber(
                con,
                transaction,
                branchId,
                orderType,
                null,
                null,
                sessionId,
                billDate,
                "YearCount",
                useSession: false,
                useDateRange: false,
                useType: false,
                isRefund: isRefund,
                yearFilter: true);

            int dailyCount;
            if (countIsSessionNotTimes)
            {
                dailyCount = GetNextNumber(
                    con,
                    transaction,
                    branchId,
                    orderType,
                    null,
                    null,
                    sessionId,
                    billDate,
                    "DailyCount",
                    useSession: true,
                    useDateRange: false,
                    useType: useBillTypeInDailyCounts,
                    isRefund: isRefund,
                    yearFilter: false);
            }
            else
            {
                var range = GetDayDateRange(con, transaction, branchId, billDate);
                dailyCount = GetNextNumber(
                    con,
                    transaction,
                    branchId,
                    orderType,
                    range.startDate,
                    range.endDate,
                    sessionId,
                    billDate,
                    "DailyCount",
                    useSession: false,
                    useDateRange: true,
                    useType: useBillTypeInDailyCounts,
                    isRefund: isRefund,
                    yearFilter: false);
            }

            return new SaleBillCount
            {
                count = count,
                sessionCount = dailyCount,
                yearCount = yearCount,
            };
        }

        private int GetNextNumber(
            SqlConnection con,
            SqlTransaction transaction,
            int branchId,
            string orderType,
            DateTime? startDate,
            DateTime? endDate,
            string sessionId,
            DateTime referenceDate,
            string columnName,
            bool useSession,
            bool useDateRange,
            bool useType,
            bool isRefund,
            bool yearFilter)
        {
            if (columnName != "Count" && columnName != "YearCount" && columnName != "DailyCount")
                throw new ArgumentException("Invalid column name.");

            string sql = $@"
        SELECT COALESCE(MAX([{columnName}]), 0) + 1
        FROM tbl_SaleBills WITH (UPDLOCK, HOLDLOCK)
        WHERE BranchId = @branchId
          AND ISNULL(is_refund, 0) = @isRefund
          AND ISNULL(IsDeleted, 0) = 0";

            if (yearFilter)
                sql += " AND YEAR([Date]) = @yearValue";

            if (useSession)
                sql += " AND Session_Id = @sessionId";

            if (useDateRange && startDate.HasValue && endDate.HasValue)
                sql += " AND [Date] >= @startDate AND [Date] < @endDate";

            if (useType)
                sql += " AND [type] = @orderType";

            using (var cmd = new SqlCommand(sql, con, transaction))
            {
                cmd.Parameters.Add("@branchId", SqlDbType.Int).Value = branchId;
                cmd.Parameters.Add("@isRefund", SqlDbType.Bit).Value = isRefund;

                if (yearFilter)
                    cmd.Parameters.Add("@yearValue", SqlDbType.Int).Value = referenceDate.Year;

                if (useSession)
                    cmd.Parameters.Add("@sessionId", SqlDbType.NVarChar, 100).Value = sessionId ?? string.Empty;

                if (useDateRange && startDate.HasValue && endDate.HasValue)
                {
                    cmd.Parameters.Add("@startDate", SqlDbType.DateTime).Value = startDate.Value;
                    cmd.Parameters.Add("@endDate", SqlDbType.DateTime).Value = endDate.Value;
                }

                if (useType)
                    cmd.Parameters.Add("@orderType", SqlDbType.NVarChar, 50).Value = orderType;

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private DayRange GetDayDateRange(SqlConnection con, SqlTransaction transaction, int branchId, DateTime referenceDate)
        {
            TimeSpan dayStart = TimeSpan.Zero;

            using (var cmd = new SqlCommand(
                "SELECT TOP 1 DayStartTime FROM tbl_branches WHERE Id = @branchId", con, transaction))
            {
                cmd.Parameters.Add("@branchId", SqlDbType.Int).Value = branchId;
                var val = cmd.ExecuteScalar();
                if (val != null && val != DBNull.Value)
                    dayStart = (TimeSpan)val;
            }

            DateTime businessDay = (referenceDate.TimeOfDay < dayStart)
                ? referenceDate.Date.AddDays(-1)
                : referenceDate.Date;

            DateTime startDate = businessDay.Add(dayStart);
            DateTime endDate = startDate.AddDays(1);

            return new DayRange
            {
                startDate = startDate,
                endDate = endDate
            };
        }

        #region Bill Versions Methods

        public void SaveBillVersion(string billId, string actionType, string userId, string machineId, string sysK, Entities dbContext = null)
        {
            try
            {
                var localDb = dbContext ?? new Entities(Uow.CS);

                var versionIdParam = new SqlParameter
                {
                    ParameterName = "@VersionId",
                    SqlDbType = SqlDbType.BigInt,
                    Direction = ParameterDirection.Output
                };

                string sql = @"
                                DECLARE @VersionNo int;
                                
                                SELECT @VersionNo = ISNULL(MAX(VersionNo), 0) + 1
                                FROM dbo.tbl_SaleBill_Versions WITH (UPDLOCK, HOLDLOCK)
                                WHERE BillId = @BillId AND SysK = @SysK;
                                
                                INSERT INTO dbo.tbl_SaleBill_Versions
                                (
                                    BillId,
                                    VersionNo,
                                    ActionType,
                                    CreatedAt,
                                    VersionUserId,
                                    VersionMachineId,
                                    SysK,
                                
                                    Date,
                                    Count,
                                    Client_Id,
                                    Client_Name,
                                    Client_Address,
                                    Client_Phone,
                                    Session_Id,
                                    User_Id,
                                    Is_Cash,
                                    is_refund,
                                    type,
                                    SalaCaptinId,
                                    IsDone,
                                    DeliveryManId,
                                    IsDeleted,
                                    BranchId,
                                    DailyCount,
                                    YearCount,
                                    TableId,
                                    Total,
                                    DiscountPercent,
                                    DiscountValue,
                                    TotalAfterDiscount,
                                    Service,
                                    TotalAfterService,
                                    VatPercent,
                                    VatValue,
                                    TotalAfterVat,
                                    ChargingCost,
                                    FinalValue,
                                    Paid,
                                    Rest,
                                    Printed,
                                    KitchenPrinted,
                                    CountPerSession,
                                    CashPaid,
                                    CollectedFromDeliver,
                                    KitchenDone,
                                    VisaPaid,
                                    PersonsCount,
                                    TableTime,
                                    RoomId,
                                    DeviceId,
                                    EMenuBillId,
                                    paymentTypeId,
                                    RestPaid,
                                    DeliveryAreaCostId,
                                    Notes,
                                    InKitchen,
                                    CarType,
                                    CarColor,
                                    CarPlateNo,
                                    CreatedDate,
                                    LastModifiedDate,
                                    LastActionUserId,
                                    CreatedUserId,
                                    SyssLd,
                                    IsPermanentlyDeleted,
                                    KidsAreaEndDate,
                                    EntertainmentTaxValue,
                                    IsManyMoneySafes,
                                    IsVisa,
                                    IsCashVisa,
                                    Bill_Paid,
                                    Bill_Rest
                                )
                                SELECT
                                    b.Id,
                                    @VersionNo,
                                    @ActionType,
                                    SYSDATETIME(),
                                    @UserId,
                                    @MachineId,
                                    b.SysK,
                                
                                    b.Date,
                                    b.Count,
                                    b.Client_Id,
                                    b.Client_Name,
                                    b.Client_Address,
                                    b.Client_Phone,
                                    b.Session_Id,
                                    b.User_Id,
                                    b.Is_Cash,
                                    b.is_refund,
                                    b.type,
                                    b.SalaCaptinId,
                                    b.IsDone,
                                    b.DeliveryManId,
                                    b.IsDeleted,
                                    b.BranchId,
                                    b.DailyCount,
                                    b.YearCount,
                                    b.TableId,
                                    b.Total,
                                    b.DiscountPercent,
                                    b.DiscountValue,
                                    b.TotalAfterDiscount,
                                    b.Service,
                                    b.TotalAfterService,
                                    b.VatPercent,
                                    b.VatValue,
                                    b.TotalAfterVat,
                                    b.ChargingCost,
                                    b.FinalValue,
                                    b.Paid,
                                    b.Rest,
                                    b.Printed,
                                    b.KitchenPrinted,
                                    b.CountPerSession,
                                    b.CashPaid,
                                    b.CollectedFromDeliver,
                                    b.KitchenDone,
                                    b.VisaPaid,
                                    b.PersonsCount,
                                    b.TableTime,
                                    b.RoomId,
                                    b.DeviceId,
                                    b.EMenuBillId,
                                    b.paymentTypeId,
                                    b.RestPaid,
                                    b.DeliveryAreaCostId,
                                    b.Notes,
                                    b.InKitchen,
                                    b.CarType,
                                    b.CarColor,
                                    b.CarPlateNo,
                                    b.CreatedDate,
                                    b.LastModifiedDate,
                                    b.LastActionUserId,
                                    b.CreatedUserId,
                                    b.SyssLd,
                                    b.IsPermanentlyDeleted,
                                    b.KidsAreaEndDate,
                                    b.EntertainmentTaxValue,
                                    b.IsManyMoneySafes,
                                    b.IsVisa,
                                    b.IsCashVisa,
                                    b.Bill_Paid,
                                    b.Bill_Rest
                                FROM dbo.tbl_SaleBills b
                                WHERE b.Id = @BillId AND b.SysK = @SysK;
                                
                                SET @VersionId = CONVERT(bigint, SCOPE_IDENTITY());
                                
                                INSERT INTO dbo.tbl_SaleBill_Transactions_Versions
                                (
                                    VersionId,
                                    BillId,
                                    TransactionId,
                                    Id,
                                    SysK,
                                
                                    sale_bill_Id,
                                    Product_Id,
                                    Name,
                                    No,
                                    ComponentId,
                                    UnitPrice,
                                    TotalBeforeDiscont,
                                    DiscountPercent,
                                    DiscountValue,
                                    TotalPrice,
                                    Quantity,
                                    UnitId,
                                    Notes,
                                    KitchenPrinded,
                                    QuantityPrinted,
                                    QuantityToPrint,
                                    RelatedTransactionId,
                                    UnitCost,
                                    TotalCost,
                                    IsDeleted,
                                    EMenuTransactionId,
                                    IsTimeStop,
                                    AddedDate,
                                    CreatedDate,
                                    LastModifiedDate,
                                    LastActionUserId,
                                    CreatedUserId,
                                    SyssLd,
                                    TimeStartCurrentSession,
                                    TotalMinutes,
                                    IsPermanentlyDeleted
                                )
                                SELECT
                                    @VersionId,
                                    t.sale_bill_Id,
                                    t.Id,
                                    t.Id,
                                    t.SysK,
                                
                                    t.sale_bill_Id,
                                    t.Product_Id,
                                    t.Name,
                                    t.No,
                                    t.ComponentId,
                                    t.UnitPrice,
                                    t.TotalBeforeDiscont,
                                    t.DiscountPercent,
                                    t.DiscountValue,
                                    t.TotalPrice,
                                    t.Quantity,
                                    t.UnitId,
                                    t.Notes,
                                    t.KitchenPrinded,
                                    t.QuantityPrinted,
                                    t.QuantityToPrint,
                                    t.RelatedTransactionId,
                                    t.UnitCost,
                                    t.TotalCost,
                                    t.IsDeleted,
                                    t.EMenuTransactionId,
                                    t.IsTimeStop,
                                    t.AddedDate,
                                    t.CreatedDate,
                                    t.LastModifiedDate,
                                    t.LastActionUserId,
                                    t.CreatedUserId,
                                    t.SyssLd,
                                    t.TimeStartCurrentSession,
                                    t.TotalMinutes,
                                    t.IsPermanentlyDeleted
                                FROM dbo.tbl_sale_bill_transactions t
                                WHERE t.sale_bill_Id = @BillId AND t.SysK = @SysK
                                  AND ISNULL(t.IsDeleted, 0) = 0;
                                ";

                localDb.Database.ExecuteSqlCommand(
                    sql,
                    new SqlParameter("@BillId", billId),
                    new SqlParameter("@ActionType", actionType),
                    new SqlParameter("@UserId", (object)userId ?? DBNull.Value),
                    new SqlParameter("@MachineId", (object)machineId ?? DBNull.Value),
                    new SqlParameter("@SysK", sysK),
                    versionIdParam
                );
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ أو تجاهله حتى لا يعطل إتمام عملية البيع
            }
        }

        public async Task<List<BillVersionListItemDto>> GetBillVersionsAsync(string billId)
        {
            if (string.IsNullOrWhiteSpace(billId))
                return new List<BillVersionListItemDto>();

            int countVal = 0;
            bool isCount = int.TryParse(billId, out countVal);

            var query = Db.tbl_SaleBill_Versions
                .AsNoTracking()
                .Where(x => x.SysK == SysK);

            if (isCount)
            {
                query = query.Where(x => x.BillId == billId || x.Count == countVal);
            }
            else
            {
                query = query.Where(x => x.BillId == billId);
            }

            var versions = await query
                .OrderByDescending(x => x.VersionNo)
                .Select(x => new
                {
                    x.VersionId,
                    x.VersionNo,
                    x.CreatedAt,
                    x.ActionType
                })
                .ToListAsync();

            return versions.Select(x =>
            {
                string actionName = x.ActionType == "INSERT" ? "إضافة" :
                                    x.ActionType == "UPDATE" ? "تعديل" :
                                    x.ActionType == "DELETE" ? "حذف" :
                                    x.ActionType;

                return new BillVersionListItemDto
                {
                    VersionId = x.VersionId,
                    VersionNo = x.VersionNo,
                    CreatedAt = x.CreatedAt,
                    ActionType = x.ActionType,
                    DisplayText = string.Format(Messages.VersionInfoFormat, x.VersionNo, actionName, x.CreatedAt.ToString("yyyy/MM/dd hh:mm tt"))
                };
            }).ToList();
        }

        public List<BillVersionListItemDto> GetBillVersions(string billId)
        {
            if (string.IsNullOrWhiteSpace(billId))
                return new List<BillVersionListItemDto>();

            int countVal = 0;
            bool isCount = int.TryParse(billId, out countVal);

            var query = Db.tbl_SaleBill_Versions
                .AsNoTracking()
                .Where(x => x.SysK == SysK);

            if (isCount)
            {
                query = query.Where(x => x.BillId == billId || x.Count == countVal);
            }
            else
            {
                query = query.Where(x => x.BillId == billId);
            }

            var versions = query
                .OrderByDescending(x => x.VersionNo)
                .Select(x => new
                {
                    x.VersionId,
                    x.VersionNo,
                    x.CreatedAt,
                    x.ActionType
                })
                .ToList();

            return versions.Select(x =>
            {
                string actionName = x.ActionType == "INSERT" ? Messages.Add :
                                    x.ActionType == "UPDATE" ? Messages.Edit :
                                    x.ActionType == "DELETE" ? Messages.Delete :
                                    x.ActionType;

                return new BillVersionListItemDto
                {
                    VersionId = x.VersionId,
                    VersionNo = x.VersionNo,
                    CreatedAt = x.CreatedAt,
                    ActionType = x.ActionType,
                    DisplayText = string.Format(Messages.VersionInfoFormat, x.VersionNo, actionName, x.CreatedAt.ToString("yyyy/MM/dd hh:mm tt"))
                };
            }).ToList();
        }

        public async Task<BillVersionDetailsDto> GetBillVersionDetailsAsync(long versionId)
        {
            var bill = await Db.tbl_SaleBill_Versions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.VersionId == versionId && x.SysK == SysK);

            if (bill == null) return null;

            var dto = new BillVersionDetailsDto
            {
                VersionId = bill.VersionId,
                BillId = bill.BillId,
                VersionNo = bill.VersionNo,
                ActionType = bill.ActionType,
                CreatedAt = bill.CreatedAt,
                VersionUserId = bill.VersionUserId,
                VersionMachineId = bill.VersionMachineId,

                Date = bill.Date,
                BillNo = bill.Count,
                BillDateFormatted = bill.Date != DateTime.MinValue ? bill.Date.ToString("yyyy/MM/dd") : "",
                BillTimeFormatted = bill.Date != DateTime.MinValue ? bill.Date.ToString("hh:mm tt") : "",
                Type = bill.type ?? "",
                IsRefund = bill.is_refund == true,
                StateText = bill.is_refund == true ? Messages.SaleReturn : Messages.saleBill,

                BranchId = bill.BranchId,
                ClientId = bill.Client_Id,
                ClientName = bill.Client_Name,
                ClientPhone = bill.Client_Phone,
                ClientAddress = bill.Client_Address ?? "",

                TableId = bill.TableId,
                SalaCaptainId = bill.SalaCaptinId,
                DeliveryManId = bill.DeliveryManId,
                CashierId = bill.User_Id,

                Total = bill.Total ?? 0,
                DiscountPercent = bill.DiscountPercent ?? 0,
                DiscountValue = bill.DiscountValue ?? 0,
                TotalAfterDiscount = bill.TotalAfterDiscount ?? 0,
                Service = bill.Service ?? 0,
                TotalAfterService = bill.TotalAfterService ?? 0,
                VatPercent = bill.VatPercent ?? 0,
                VatValue = bill.VatValue ?? 0,
                TotalAfterVat = bill.TotalAfterVat ?? 0,
                ChargingCost = bill.ChargingCost ?? 0,
                FinalValue = bill.FinalValue ?? 0,
                Paid = bill.Bill_Paid ?? bill.Paid ?? 0,
                Rest = bill.Bill_Rest ?? bill.Rest ?? 0,

                PaymentTypeId = bill.paymentTypeId,
                IsVisa = bill.IsVisa,
                IsCashVisa = bill.IsCashVisa
            };

            // 1. Client No and Name/Phone fallback
            if (!string.IsNullOrEmpty(bill.Client_Id))
            {
                var client = await Db.tbl_clients.AsNoTracking()
                    .Where(b => b.Id == bill.Client_Id && b.SysK == SysK)
                    .Select(b => new { b.client_no, b.client_name, b.client_phone })
                    .FirstOrDefaultAsync();

                if (client != null)
                {
                    dto.ClientNo = client.client_no;
                    if (string.IsNullOrEmpty(dto.ClientName)) dto.ClientName = client.client_name;
                    if (string.IsNullOrEmpty(dto.ClientPhone)) dto.ClientPhone = client.client_phone;
                }
            }

            // 2. Branch Name
            if (bill.BranchId != null)
            {
                dto.BranchName = await Db.tbl_branches.AsNoTracking()
                    .Where(b => b.Id == bill.BranchId && b.SysK == SysK)
                    .Select(b => b.branch_name)
                    .FirstOrDefaultAsync() ?? bill.BranchId.ToString();
            }

            // 3. Store Name
            if (!string.IsNullOrEmpty(bill.BillId))
            {
                dto.StoreName = await (from sp in Db.tbl_stock_permissions.AsNoTracking()
                                       join s in Db.tbl_stores.AsNoTracking() on sp.store_id equals s.Id
                                       where sp.ConstraintRowId == bill.BillId
                                          && sp.SysK == SysK
                                          && sp.IsDeleted != true
                                          && s.SysK == SysK
                                       select s.store_name).FirstOrDefaultAsync() ?? "";
            }

            // 4. Table Name, Captain, Delivery, Cashier
            if (!string.IsNullOrEmpty(bill.TableId))
            {
                dto.TableName = await Db.tbl_Tables.AsNoTracking()
                    .Where(t => t.Id == bill.TableId && t.SysK == SysK)
                    .Select(t => t.Name)
                    .FirstOrDefaultAsync() ?? bill.TableId;
            }

            if (!string.IsNullOrEmpty(bill.SalaCaptinId))
            {
                dto.CaptainName = await Db.tbl_SalaCaptain.AsNoTracking()
                    .Where(s => s.Id == bill.SalaCaptinId && s.SysK == SysK)
                    .Select(s => s.sc_Name)
                    .FirstOrDefaultAsync() ?? "غير مسجل";
            }
            else
            {
                dto.CaptainName = "غير مسجل";
            }

            if (!string.IsNullOrEmpty(bill.DeliveryManId))
            {
                dto.DeliveryManName = await Db.tbl_deliverymen.AsNoTracking()
                    .Where(d => d.Id == bill.DeliveryManId && d.SysK == SysK)
                    .Select(d => d.de_name)
                    .FirstOrDefaultAsync() ?? "غير مسجل";
            }
            else
            {
                dto.DeliveryManName = "غير مسجل";
            }

            if (!string.IsNullOrEmpty(bill.User_Id))
            {
                dto.CashierName = await Db.tbl_users.AsNoTracking()
                    .Where(u => u.Id == bill.User_Id && u.SysK == SysK)
                    .Select(u => u.user_name)
                    .FirstOrDefaultAsync() ?? "غير مسجل";
            }
            else
            {
                dto.CashierName = "غير مسجل";
            }

            // 5. Payments calculation
            decimal totalPaid = dto.Paid;
            decimal cashVal = 0;
            decimal visaVal = 0;

            if (bill.IsCashVisa == true)
            {
                cashVal = bill.CashPaid ?? 0;
                visaVal = bill.VisaPaid ?? 0;

                if (cashVal == 0 && visaVal > 0 && totalPaid > visaVal)
                    cashVal = totalPaid - visaVal;
                else if (visaVal == 0 && cashVal > 0 && totalPaid > cashVal)
                    visaVal = totalPaid - cashVal;
            }
            else if (bill.IsVisa == true)
            {
                visaVal = (bill.VisaPaid != null && bill.VisaPaid > 0) ? bill.VisaPaid.Value : totalPaid;
            }
            else
            {
                cashVal = (bill.CashPaid != null && bill.CashPaid > 0) ? bill.CashPaid.Value : totalPaid;
            }

            dto.CashPaid = cashVal;
            dto.VisaPaid = visaVal;

            dto.PaymentMethod = bill.paymentTypeId == 2 ? Messages.CreditPayment : Messages.Cash;
            if (bill.IsCashVisa == true)
                dto.PaymentType = "كاش وفيزا";
            else if (bill.IsVisa == true)
                dto.PaymentType = Messages.Visa;
            else
                dto.PaymentType = Messages.Cash;

            // 6. Line items
            var items = await Db.tbl_SaleBill_Transactions_Versions.AsNoTracking()
                .Where(x => x.VersionId == versionId && (x.IsDeleted == false || x.IsDeleted == null))
                .OrderBy(x => x.No)
                .ToListAsync();

            if (items.Count > 0)
            {
                var productIds = items.Select(x => x.Product_Id).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
                var unitIds = items.Select(x => x.UnitId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();

                var barcodeMap = await Db.tbl_product.AsNoTracking()
                    .Where(p => productIds.Contains(p.Id) && p.SysK == SysK)
                    .Select(p => new { p.Id, p.Barcode })
                    .ToListAsync();

                var barcodeDict = barcodeMap.GroupBy(p => p.Id).ToDictionary(k => k.Key, v => v.First().Barcode ?? "");

                var unitMap = await Db.tbl_units.AsNoTracking()
                    .Where(u => unitIds.Contains(u.Id) && u.SysK == SysK)
                    .Select(u => new { u.Id, u.Name })
                    .ToListAsync();

                var unitDict = unitMap.GroupBy(u => u.Id).ToDictionary(k => k.Key, v => v.First().Name ?? "");

                foreach (var item in items)
                {
                    string barcode = "";
                    if (!string.IsNullOrEmpty(item.Product_Id) && barcodeDict.ContainsKey(item.Product_Id))
                        barcode = barcodeDict[item.Product_Id];

                    string unitName = "";
                    if (!string.IsNullOrEmpty(item.UnitId) && unitDict.ContainsKey(item.UnitId))
                        unitName = unitDict[item.UnitId];

                    dto.Items.Add(new BillVersionItemDto
                    {
                        VersionLineId = item.VersionLineId,
                        VersionId = item.VersionId,
                        TransactionId = item.TransactionId,
                        ProductId = item.Product_Id,
                        Barcode = barcode,
                        Name = item.Name ?? "",
                        UnitId = item.UnitId,
                        UnitName = unitName,
                        Quantity = (decimal)(item.Quantity ?? 0),
                        UnitPrice = item.UnitPrice ?? 0,
                        DiscountPercent = item.DiscountPercent ?? 0,
                        DiscountValue = item.DiscountValue ?? 0,
                        TotalPrice = item.TotalPrice ?? 0,
                        Notes = item.Notes ?? "",
                        No = item.No
                    });
                }
            }

            return dto;
        }

        public BillVersionDetailsDto GetBillVersionDetails(long versionId)
        {
            var bill = Db.tbl_SaleBill_Versions
                .AsNoTracking()
                .FirstOrDefault(x => x.VersionId == versionId && x.SysK == SysK);

            if (bill == null) return null;

            var dto = new BillVersionDetailsDto
            {
                VersionId = bill.VersionId,
                BillId = bill.BillId,
                VersionNo = bill.VersionNo,
                ActionType = bill.ActionType,
                CreatedAt = bill.CreatedAt,
                VersionUserId = bill.VersionUserId,
                VersionMachineId = bill.VersionMachineId,

                Date = bill.Date,
                BillNo = bill.Count,
                BillDateFormatted = bill.Date != DateTime.MinValue ? bill.Date.ToString("yyyy/MM/dd") : "",
                BillTimeFormatted = bill.Date != DateTime.MinValue ? bill.Date.ToString("hh:mm tt") : "",
                Type = bill.type ?? "",
                IsRefund = bill.is_refund == true,
                StateText = bill.is_refund == true ? Messages.SaleReturn : Messages.saleBill,

                BranchId = bill.BranchId,
                ClientId = bill.Client_Id,
                ClientName = bill.Client_Name,
                ClientPhone = bill.Client_Phone,
                ClientAddress = bill.Client_Address ?? "",

                TableId = bill.TableId,
                SalaCaptainId = bill.SalaCaptinId,
                DeliveryManId = bill.DeliveryManId,
                CashierId = bill.User_Id,

                Total = bill.Total ?? 0,
                DiscountPercent = bill.DiscountPercent ?? 0,
                DiscountValue = bill.DiscountValue ?? 0,
                TotalAfterDiscount = bill.TotalAfterDiscount ?? 0,
                Service = bill.Service ?? 0,
                TotalAfterService = bill.TotalAfterService ?? 0,
                VatPercent = bill.VatPercent ?? 0,
                VatValue = bill.VatValue ?? 0,
                TotalAfterVat = bill.TotalAfterVat ?? 0,
                ChargingCost = bill.ChargingCost ?? 0,
                FinalValue = bill.FinalValue ?? 0,
                Paid = bill.Bill_Paid ?? bill.Paid ?? 0,
                Rest = bill.Bill_Rest ?? bill.Rest ?? 0,

                PaymentTypeId = bill.paymentTypeId,
                IsVisa = bill.IsVisa,
                IsCashVisa = bill.IsCashVisa
            };

            // 1. Client No and Name/Phone fallback
            if (!string.IsNullOrEmpty(bill.Client_Id))
            {
                var client = Db.tbl_clients.AsNoTracking()
                    .Where(b => b.Id == bill.Client_Id && b.SysK == SysK)
                    .Select(b => new { b.client_no, b.client_name, b.client_phone })
                    .FirstOrDefault();

                if (client != null)
                {
                    dto.ClientNo = client.client_no;
                    if (string.IsNullOrEmpty(dto.ClientName)) dto.ClientName = client.client_name;
                    if (string.IsNullOrEmpty(dto.ClientPhone)) dto.ClientPhone = client.client_phone;
                }
            }

            // 2. Branch Name
            if (bill.BranchId != null)
            {
                dto.BranchName = Db.tbl_branches.AsNoTracking()
                    .Where(b => b.Id == bill.BranchId && b.SysK == SysK)
                    .Select(b => b.branch_name)
                    .FirstOrDefault() ?? bill.BranchId.ToString();
            }

            // 3. Store Name
            if (!string.IsNullOrEmpty(bill.BillId))
            {
                dto.StoreName = (from sp in Db.tbl_stock_permissions.AsNoTracking()
                                 join s in Db.tbl_stores.AsNoTracking() on sp.store_id equals s.Id
                                 where sp.ConstraintRowId == bill.BillId
                                    && sp.SysK == SysK
                                    && sp.IsDeleted != true
                                    && s.SysK == SysK
                                 select s.store_name).FirstOrDefault() ?? "";
            }

            // 4. Table Name, Captain, Delivery, Cashier
            if (!string.IsNullOrEmpty(bill.TableId))
            {
                dto.TableName = Db.tbl_Tables.AsNoTracking()
                    .Where(t => t.Id == bill.TableId && t.SysK == SysK)
                    .Select(t => t.Name)
                    .FirstOrDefault() ?? bill.TableId;
            }

            if (!string.IsNullOrEmpty(bill.SalaCaptinId))
            {
                dto.CaptainName = Db.tbl_SalaCaptain.AsNoTracking()
                    .Where(s => s.Id == bill.SalaCaptinId && s.SysK == SysK)
                    .Select(s => s.sc_Name)
                    .FirstOrDefault() ?? Messages.NotRegistered;
            }
            else
            {
                dto.CaptainName = Messages.NotRegistered;
            }

            if (!string.IsNullOrEmpty(bill.DeliveryManId))
            {
                dto.DeliveryManName = Db.tbl_deliverymen.AsNoTracking()
                    .Where(d => d.Id == bill.DeliveryManId && d.SysK == SysK)
                    .Select(d => d.de_name)
                    .FirstOrDefault() ?? Messages.NotRegistered;
            }
            else
            {
                dto.DeliveryManName = Messages.NotRegistered;
            }

            if (!string.IsNullOrEmpty(bill.User_Id))
            {
                dto.CashierName = Db.tbl_users.AsNoTracking()
                    .Where(u => u.Id == bill.User_Id && u.SysK == SysK)
                    .Select(u => u.user_name)
                    .FirstOrDefault() ?? Messages.NotRegistered;
            }
            else
            {
                dto.CashierName = Messages.NotRegistered;
            }



            // 5. Payments calculation
            decimal totalPaid = dto.Paid;
            decimal cashVal = 0;
            decimal visaVal = 0;

            if (bill.IsCashVisa == true)
            {
                cashVal = bill.CashPaid ?? 0;
                visaVal = bill.VisaPaid ?? 0;

                if (cashVal == 0 && visaVal > 0 && totalPaid > visaVal)
                    cashVal = totalPaid - visaVal;
                else if (visaVal == 0 && cashVal > 0 && totalPaid > cashVal)
                    visaVal = totalPaid - cashVal;
            }
            else if (bill.IsVisa == true)
            {
                visaVal = (bill.VisaPaid != null && bill.VisaPaid > 0) ? bill.VisaPaid.Value : totalPaid;
            }
            else
            {
                cashVal = (bill.CashPaid != null && bill.CashPaid > 0) ? bill.CashPaid.Value : totalPaid;
            }

            dto.CashPaid = cashVal;
            dto.VisaPaid = visaVal;

            dto.PaymentMethod = bill.paymentTypeId == 2 ? Messages.CreditPayment : Messages.Cash;
            if (bill.IsCashVisa == true)
                dto.PaymentType = Messages.CashVisaType;
            else if (bill.IsVisa == true)
                dto.PaymentType = Messages.Visa;
            else
                dto.PaymentType = Messages.Cash;

            // 6. Line items
            var items = Db.tbl_SaleBill_Transactions_Versions.AsNoTracking()
                .Where(x => x.VersionId == versionId && (x.IsDeleted == false || x.IsDeleted == null))
                .OrderBy(x => x.No)
                .ToList();

            if (items.Count > 0)
            {
                var productIds = items.Select(x => x.Product_Id).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
                var unitIds = items.Select(x => x.UnitId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();

                var barcodeMap = Db.tbl_product.AsNoTracking()
                    .Where(p => productIds.Contains(p.Id) && p.SysK == SysK)
                    .Select(p => new { p.Id, p.Barcode })
                    .ToList();

                var barcodeDict = barcodeMap.GroupBy(p => p.Id).ToDictionary(k => k.Key, v => v.First().Barcode ?? "");

                var unitMap = Db.tbl_units.AsNoTracking()
                    .Where(u => unitIds.Contains(u.Id) && u.SysK == SysK)
                    .Select(u => new { u.Id, u.Name })
                    .ToList();

                var unitDict = unitMap.GroupBy(u => u.Id).ToDictionary(k => k.Key, v => v.First().Name ?? "");

                foreach (var item in items)
                {
                    string barcode = "";
                    if (!string.IsNullOrEmpty(item.Product_Id) && barcodeDict.ContainsKey(item.Product_Id))
                        barcode = barcodeDict[item.Product_Id];

                    string unitName = "";
                    if (!string.IsNullOrEmpty(item.UnitId) && unitDict.ContainsKey(item.UnitId))
                        unitName = unitDict[item.UnitId];

                    dto.Items.Add(new BillVersionItemDto
                    {
                        VersionLineId = item.VersionLineId,
                        VersionId = item.VersionId,
                        TransactionId = item.TransactionId,
                        ProductId = item.Product_Id,
                        Barcode = barcode,
                        Name = item.Name ?? "",
                        UnitId = item.UnitId,
                        UnitName = unitName,
                        Quantity = (decimal)(item.Quantity ?? 0),
                        UnitPrice = item.UnitPrice ?? 0,
                        DiscountPercent = item.DiscountPercent ?? 0,
                        DiscountValue = item.DiscountValue ?? 0,
                        TotalPrice = item.TotalPrice ?? 0,
                        Notes = item.Notes ?? "",
                        No = item.No
                    });
                }
            }

            return dto;
        }

        #endregion

        public void AddSaleBillLog(tbl_SaleBills bill, string sessionId, bool isNew)
        {
            string screenName = bill.is_refund == true ? "شاشة مرتجع بيع" : "شاشة البيع";

            string action = isNew
                ? (bill.is_refund == true ? "إضافة مرتجع بيع" : "إضافة أوردر")
                : (bill.is_refund == true ? "تعديل مرتجع بيع" : "تعديل أوردر");

            string description = $"{(isNew ? "عمل" : "تعديل بيانات")}{(bill.is_refund == true ? " مرتجع بيع" : " أوردر")} ورقم الفاتورة هو {bill.Count}";

            d.InsertIntoLog("tbl_SaleBills", screenName, action, description, null, null, bill.Id, UserId, sessionId, SysK);
        }

        private async Task<tbl_stock_permissions> AddEditStockPermissionAsync(Entities db, string oldPermId, StockPermissionDto dto, List<ServerChangeDTO> serverChanges)
        {
            // ✅ استخدام LINQ بدل SQLInjection العشوائي
            int nextNo = (await db.tbl_stock_permissions.Where(p => p.SysK == Uow.SysK).MaxAsync(p => (int?)p.No) ?? 0) + 1;
            string storeManager = await db.tbl_stores.AsNoTracking().Where(p => p.Id == dto.StoreId && p.SysK == Uow.SysK).Select(p => p.store_resident).FirstOrDefaultAsync() ?? "";

            tbl_stock_permissions perm;
            bool isNew = string.IsNullOrEmpty(oldPermId);

            if (!isNew)
            {
                perm = await db.tbl_stock_permissions.FindAsync(oldPermId, SysK) ?? new tbl_stock_permissions { Id = oldPermId, SysK = SysK };
                if (db.Entry(perm).State == EntityState.Detached) db.tbl_stock_permissions.Add(perm);
            }
            else
            {
                perm = new tbl_stock_permissions { Id = Guid.NewGuid().ToString(), SysK = Uow.SysK };
                db.tbl_stock_permissions.Add(perm);
            }

            perm.date = dto.Date;
            perm.branch_id = dto.BranchId;
            perm.ConstraintTypeId = dto.ConstraintTypeId;
            perm.ConstraintRowId = dto.ConstraintId;
            perm.store_id = dto.StoreId;
            perm.store_manager = storeManager;
            perm.type = dto.IsIn ? "اذن استلام" : "اذن صرف";
            perm.IsDeleted = false;
            perm.No = nextNo;
            perm.SessionId = dto.SessionId;

            // ✅ إصلاح خطأ التواريخ
            if (isNew)
            {
                perm.CreatedDate = DateTime.Now;
                perm.CreatedUserId = dto.UserId;
            }
            else
            {
                perm.LastModifiedDate = DateTime.Now;
                perm.LastActionUserId = dto.UserId;
            }

            serverChanges.Add(new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                action = isNew ? ServerAction.Insert : ServerAction.Update,
                tableName = "tbl_stock_permissions",
                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", perm.Id) },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = Uow.SysK
            });

            return perm;
        }

        private async Task<tbl_sale_bill_transactions> AddEditSaleBillTransactionAsync(Entities db, string oldTrxId, SaleBillTransactionDto dto, decimal disPer, bool isTablet, List<ServerChangeDTO> serverChanges)
        {
            var unitFactor = await db.tbl_units.AsNoTracking().Where(p => p.Id == dto.UnitId && p.SysK == SysK).Select(u => (decimal?)u.QuantityFromParent).FirstOrDefaultAsync() ?? 1m;

            decimal itemQuantityFromParent = 1;
            decimal itemCost = 0;

            if (!string.IsNullOrEmpty(dto.ItemId))
            {
                itemQuantityFromParent = (await db.tbl_product.AsNoTracking().Where(p => p.Id == dto.ItemId && p.SysK == SysK).Select(p => (decimal?)p.tbl_units.QuantityFromParent).FirstOrDefaultAsync() ?? 1m);
                if (itemQuantityFromParent == 0) itemQuantityFromParent = 1;
                itemCost = await new ItemBusiness(Uow.CS).CalculateItemCost(dto.ItemId, SysK);
            }
            else if (!string.IsNullOrEmpty(dto.ComponentID))
            {
                itemQuantityFromParent = (await db.tbl_component.AsNoTracking().Where(p => p.Id == dto.ComponentID && p.SysK == SysK).Select(c => (decimal?)c.tbl_units.QuantityFromParent).FirstOrDefaultAsync() ?? 1m);
                if (itemQuantityFromParent == 0) itemQuantityFromParent = 1;
                itemCost = await new ComponentBusiness(Uow.CS).CalculateComponentCostAsync(dto.ComponentID, Uow.SysK);
            }

            decimal totalCost = itemQuantityFromParent != 0 ? itemCost * (dto.Quantity * unitFactor / itemQuantityFromParent) : itemCost * (dto.Quantity * unitFactor);

            tbl_sale_bill_transactions oldTrx = string.IsNullOrEmpty(oldTrxId) ? null : await db.tbl_sale_bill_transactions.FindAsync(oldTrxId, SysK);
            bool isNew = oldTrx == null;

            tbl_sale_bill_transactions transaction = oldTrx ?? new tbl_sale_bill_transactions { Id = Guid.NewGuid().ToString(), sale_bill_Id = dto.BillId, SysK = SysK };
            if (isNew) db.tbl_sale_bill_transactions.Add(transaction);

            transaction.No = dto.RowNo;
            transaction.ComponentId = dto.ComponentID;
            transaction.Product_Id = dto.ItemId;
            transaction.Name = dto.name;
            transaction.UnitId = dto.UnitId;
            transaction.Quantity = dto.Quantity.removeZeros();
            transaction.UnitPrice = dto.UnitPrice.removeZeros();
            transaction.TotalBeforeDiscont = Math.Round(dto.Quantity * dto.UnitPrice, 3);
            transaction.DiscountPercent = dto.relatedTrxID == null ? dto.DiscountPercent.removeZeros() : disPer;
            transaction.DiscountValue = dto.relatedTrxID == null ? dto.DiscountValue.removeZeros() : (dto.Quantity * dto.UnitPrice * disPer / 100).removeZeros();
            transaction.TotalPrice = Math.Round((dto.Quantity * dto.UnitPrice) - (dto.relatedTrxID == null ? dto.DiscountValue : (dto.Quantity * dto.UnitPrice * disPer / 100)), 3);
            transaction.Notes = dto.notes;
            transaction.RelatedTransactionId = dto.relatedTrxID;
            transaction.UnitCost = itemCost;
            transaction.TotalCost = totalCost;
            transaction.IsDeleted = false;
            transaction.QuantityToPrint = isNew ? dto.Quantity : dto.Quantity - (oldTrx.QuantityPrinted ?? 0);
            transaction.QuantityPrinted = dto.Quantity;
            transaction.KitchenPrinded = dto.KitchenPrinded;
            transaction.IsTimeStop = dto.TimeStop;
            transaction.AddedDate = dto.AddedDate;
            transaction.TimeStartCurrentSession = oldTrx?.CreatedDate ?? DateTime.Now;

            // ✅ إصلاح خطأ التواريخ
            if (isNew)
            {
                transaction.CreatedDate = DateTime.Now;
                transaction.CreatedUserId = dto.UserId;
            }
            else
            {
                transaction.LastModifiedDate = DateTime.Now;
                transaction.LastActionUserId = dto.UserId;
            }

            serverChanges.Add(new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                action = isNew ? ServerAction.Insert : ServerAction.Update,
                tableName = "tbl_sale_bill_transactions",
                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", transaction.Id) },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = SysK
            });

            return transaction;
        }

        private async Task<tbl_stock_permissions_info> AddEditStockPermissionInfoAsync(Entities db, string oldInfoId, StockPermissionInfoDto dto, List<ServerChangeDTO> serverChanges)
        {
            var unitFactor = await db.tbl_units.AsNoTracking().Where(p => p.Id == dto.UnitId).Select(u => (decimal?)u.QuantityFromParent).FirstOrDefaultAsync() ?? 1m;

            decimal newInQuant = dto.InQuantity * unitFactor;
            decimal newOutQuant = dto.OutQuantity * unitFactor;

            tbl_stock_permissions_info info;
            bool isNew = string.IsNullOrEmpty(oldInfoId);

            if (!isNew)
            {
                info = await db.tbl_stock_permissions_info.FirstOrDefaultAsync(p => p.Id == oldInfoId && p.SysK == SysK) ?? new tbl_stock_permissions_info { Id = oldInfoId, SysK = SysK };
                if (db.Entry(info).State == EntityState.Detached) db.tbl_stock_permissions_info.Add(info);
            }
            else
            {
                info = new tbl_stock_permissions_info { Id = Guid.NewGuid().ToString(), SysK = SysK };
                db.tbl_stock_permissions_info.Add(info);
            }

            info.component_Id = dto.ComponentId;
            info.ItemId = dto.ItemId;
            info.No = dto.No;
            info.stock_in = (double)newInQuant;
            info.stock_out = (double)newOutQuant;
            info.stock_permission_id = dto.StockPermissionId;
            info.IsDeleted = false;
            info.TransactionId = dto.TransactionId;
            info.TrxUnitId = dto.UnitId;

            // ✅ إصلاح خطأ التواريخ
            if (isNew)
            {
                info.CreatedDate = DateTime.Now;
                info.CreatedUserId = dto.UserId;
            }
            else
            {
                info.LastModifiedDate = DateTime.Now;
                info.LastActionUserId = dto.UserId;
            }

            serverChanges.Add(new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                action = isNew ? ServerAction.Insert : ServerAction.Update,
                tableName = "tbl_stock_permissions_info",
                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", info.Id) },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = Uow.SysK
            });

            return info;
        }

        public class SaleBillCount
        {
            public int count { get; set; }
            public int yearCount { get; set; }
            public int sessionCount { get; set; }
        }
        public class FinishOrderResult
        {
            public bool Success { get; set; }
            public string Message { get; set; }
        }
    }
}
