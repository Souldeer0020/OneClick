using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using System.Collections.Generic;
using OneClickBusiness.Resources;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using OneClickData.Models;
using System.Data.Entity;
using System.Data;
using System.Data.SqlClient;
using OneClickData;
using System.Linq;
using System;

using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Helpers;

namespace OneClickBusiness.Business
{
    public class PurchasesBusiness : BaseService
    {
        Functions f;
        ValidateFunctions ValidateFunctions;
        //List<ServerChangeDTO> serverChangesToSend = new List<ServerChangeDTO>();
        public PurchasesBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS); ValidateFunctions = new ValidateFunctions(uow);
        }

        public async Task<int> GetPurchasesMaxNoAsync(bool isRefund = false)
        {
            var query = Db.tbl_purchase_bills.Where(x => x.SysK == SysK);

            if (isRefund)
            {
                query = query.Where(x => x.Is_Refund == true);
            }
            else
            {
                query = query.Where(x => x.Is_Refund != true);
            }

            return (await query.Select(x => (int?)x.No).MaxAsync() ?? 0) + 1;
        }

        // ==================== PurchaseBill Main Function ====================
        public async Task<tbl_purchase_bills> AddEditPurchaseBillAsync(string oldBillId, PurchaseBillDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            var serverChanges = new List<ServerChangeDTO>();

            using (var db = new Entities(Uow.CS))
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    tbl_purchase_bills oldBill = string.IsNullOrEmpty(oldBillId)
                        ? null
                        : await db.tbl_purchase_bills.FindAsync(oldBillId, SysK);

                    bool isNewBill = oldBill == null;
                    var billId = oldBill?.Id ?? dto.Id ?? Guid.NewGuid().ToString();
                    tbl_purchase_bills bill = oldBill ?? new tbl_purchase_bills
                    {
                        Id = billId,
                        No = await GetPurchasesMaxNoAsync(dto.IsRefund),
                        SysK = SysK
                    };
                    if (isNewBill)
                        db.tbl_purchase_bills.Add(bill);

                    // ===== Bill Fields =====
                    bill.Date = isNewBill ? DateTime.Now : oldBill.Date;
                    bill.Session_Id = isNewBill ? dto.Session_Id : oldBill.Session_Id;
                    bill.casher_Id = isNewBill ? dto.UserId : oldBill.casher_Id;

                    bill.Client_Id = dto.Client_Id;
                    bill.Store_Id = dto.Store_Id;

                    bill.Total = dto.Total;
                    bill.DiscountPercent = dto.DiscountPercent;
                    bill.DiscountValue = dto.DiscountValue;
                    bill.TotalAfterDiscount = dto.TotalAfterDiscount;

                    bill.VatPercent = dto.VatPercent;
                    bill.VatValue = dto.VatValue;

                    bill.TotalAfterVat = dto.TotalAfterVat;
                    bill.FinalValue = dto.FinalValue;

                    bill.Paid = dto.Paid;
                    bill.Rest = dto.Rest;
                    bill.ExternalBillNo = dto.ExternalBillNo;
                    bill.Is_Refund = dto.IsRefund;
                    bill.IsDeleted = false;

                    if (bill.CreatedDate == null)
                        bill.CreatedDate = DateTime.Now;
                    if (bill.CreatedUserId == null)
                        bill.CreatedUserId = dto.UserId;

                    bill.LastModifiedDate = !isNewBill ? DateTime.Now : (DateTime?)null;
                    bill.LastActionUserId = dto.UserId;
                    bill.Branch_Id = dto.BranchId;
                    bill.paymentTypeId = dto.PaymentTypeId;
                    bill.Notes = dto.Notes;
                    bill.Date = dto.Date;

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isNewBill ? ServerAction.Insert : ServerAction.Update,
                        tableName = "tbl_purchase_bills",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // ===== Stock Permission =====
                    var existingPerm = await db.tbl_stock_permissions
                        .FirstOrDefaultAsync(p => p.ConstraintRowId == bill.Id && p.IsDeleted != true && p.SysK == SysK);

                    var perm = await AddEditStockPermissionAsync(db, existingPerm?.Id, bill, dto, serverChanges);

                    // ===== Transactions & StockPermissionInfos =====
                    var existingTrx = await db.tbl_Purchase_Bill_Transactions
                        .Where(p => p.Bill_Id == bill.Id && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    var existingInfos = await db.tbl_stock_permissions_info
                        .Where(p => p.stock_permission_id == perm.Id && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var trxDto in dto.Transactions)
                    {
                        var oldTrx = existingTrx.FirstOrDefault(x => x.ItemId == trxDto.ItemId || x.Component_Id == trxDto.ItemId);
                        trxDto.BillId = bill.Id;

                        var trxId = await AddEditPurchaseTransactionAsync(db, oldTrx?.Id, trxDto, serverChanges);
                        trxDto.Id = trxId;
                        if (oldTrx != null) existingTrx.Remove(oldTrx);

                        var oldInfo = existingInfos.FirstOrDefault(i => i.TransactionId == trxId);
                        await AddEditStockPermissionInfoAsync(db, oldInfo?.Id, perm.Id, trxDto, dto.IsRefund, serverChanges);
                        if (oldInfo != null) existingInfos.Remove(oldInfo);

                        // ===================== PRICE UPDATE =====================
                        if (dto.IsRefund == false)
                        {
                            bool isItem = !string.IsNullOrEmpty(trxDto.ItemId);
                            string itemId = isItem ? trxDto.ItemId : trxDto.ItemId;
                            bool shouldUpdatePrice = false;

                            if (isNewBill)
                            {
                                shouldUpdatePrice = true;
                            }
                            else
                            {
                                if (isItem)
                                {
                                    var lastBillTx = db.tbl_Purchase_Bill_Transactions
                                        .Where(t => t.ItemId == trxDto.ItemId && t.SysK == SysK && t.IsDeleted == false)
                                        .OrderByDescending(t => t.CreatedDate)
                                        .FirstOrDefault();

                                    if (lastBillTx != null && lastBillTx.Bill_Id == bill.Id)
                                        shouldUpdatePrice = true;
                                }
                                else
                                {
                                    var lastBillTx = db.tbl_Purchase_Bill_Transactions
                                        .Where(t => t.Component_Id == trxDto.ItemId && t.SysK == SysK && t.IsDeleted == false)
                                        .OrderByDescending(t => t.CreatedDate)
                                        .FirstOrDefault();

                                    if (lastBillTx != null && lastBillTx.Bill_Id == bill.Id)
                                        shouldUpdatePrice = true;
                                }
                            }

                            if (shouldUpdatePrice)
                            {
                                if (isItem)
                                {
                                    var product = db.tbl_product.FirstOrDefault(p => p.Id == trxDto.ItemId && p.SysK == SysK);
                                    if (product != null)
                                    {
                                        if (trxDto.UnitId == product.UnitId)
                                        {
                                            product.PurchasePrice = trxDto.UnitPrice;
                                        }
                                        else
                                        {
                                            var currentUnit = db.tbl_units.FirstOrDefault(u => u.Id == trxDto.UnitId && u.SysK == SysK);
                                            if (currentUnit != null && currentUnit.QuantityFromParent > 0)
                                            {
                                                product.PurchasePrice =
                                                    trxDto.UnitPrice * (product.tbl_units.QuantityFromParent / currentUnit.QuantityFromParent);
                                            }
                                        }

                                        // إضافة ServerChange لتحديث سعر المنتج
                                        serverChanges.Add(new ServerChangeDTO
                                        {
                                            connectionStr = Uow.CS,
                                            action = ServerAction.Update,
                                            tableName = "tbl_product",
                                            keysValues = new List<KeyValuePair<string, string>>
                                    {
                                        new KeyValuePair<string, string>("Id", product.Id)
                                    },
                                            machineId = Uow.MachineId,
                                            synchronization = Uow.sync,
                                            pos = Uow.pos,
                                            SysK = SysK
                                        });
                                    }
                                }
                                else
                                {
                                    var component = db.tbl_component.FirstOrDefault(p => p.Id == trxDto.ItemId && p.SysK == SysK);
                                    if (component != null)
                                    {
                                        if (trxDto.UnitId == component.UnitId)
                                        {
                                            component.PurchasePrice = trxDto.UnitPrice;
                                        }
                                        else
                                        {
                                            var currentUnit = db.tbl_units.FirstOrDefault(u => u.Id == trxDto.UnitId && u.SysK == SysK);
                                            if (currentUnit != null && currentUnit.QuantityFromParent > 0)
                                            {
                                                component.PurchasePrice =
                                                    trxDto.UnitPrice * (component.tbl_units.QuantityFromParent / currentUnit.QuantityFromParent);
                                            }
                                        }

                                        // إضافة ServerChange لتحديث سعر المكون
                                        serverChanges.Add(new ServerChangeDTO
                                        {
                                            connectionStr = Uow.CS,
                                            action = ServerAction.Update,
                                            tableName = "tbl_component",
                                            keysValues = new List<KeyValuePair<string, string>>
                                    {
                                        new KeyValuePair<string, string>("Id", component.Id)
                                    },
                                            machineId = Uow.MachineId,
                                            synchronization = Uow.sync,
                                            pos = Uow.pos,
                                            SysK = SysK
                                        });
                                    }
                                }
                            }
                        }
                        // ===================== END PRICE UPDATE =====================
                    }

                    // ===== Soft Delete Removed Transactions =====
                    foreach (var oldTrx in existingTrx)
                    {
                        oldTrx.IsDeleted = true;
                        oldTrx.LastModifiedDate = DateTime.Now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_Purchase_Bill_Transactions",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", oldTrx.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    // ===== Soft Delete Removed Infos =====
                    foreach (var oldInfo in existingInfos)
                    {
                        oldInfo.IsDeleted = true;
                        oldInfo.LastModifiedDate = DateTime.Now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_stock_permissions_info",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", oldInfo.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    if ((dto.TreasuryId != null) && bill.Paid >= 0)
                    {
                        decimal val = bill.Paid ?? 0;

                        if (val >= 0)
                        {
                            var oldSafes = db.tbl_MoneySafeTrxs.Where(p => p.IsDeleted != true && p.PurchaseBillId == bill.Id && p.SysK == SysK).ToList();
                            foreach (var trx in oldSafes)
                            {
                                DeleteMoneySafeTrxBill(trx.Id, Uow.MachineId, Uow.sync, Uow.pos, db, serverChanges);
                            }

                            if (val >= 0)
                            {
                                string clientName = bill.Client_Id != null
                                    ? db.tbl_clients
                                         .Where(c => c.Id == bill.Client_Id && c.SysK == SysK)
                                         .Select(c => c.client_name)
                                         .FirstOrDefault() ?? "نقدي"
                                    : "نقدي";

                                AddMoneySafeTransactionBill(null, new MoneySafeTrxDTO()
                                {
                                    PurchaseBillId = bill.Id,
                                    CasherMachineId = Uow.MachineId,
                                    InstallmentPaymentId = null,
                                    ClientPaymentId = null,
                                    ExpencesId = null,
                                    BoxInOutId = null,
                                    ConstraintId = dto.IsRefund == false ? "1" : "2",
                                    Date = bill.Date,
                                    MoneyIn = dto.IsRefund == true ? val : 0,
                                    MoneyOut = dto.IsRefund == false ? val : 0,
                                    Notes = dto.IsRefund == true
                                            ? $"استلام الفاتورة رقم {bill.No} الخاصة بالمورد {clientName} إلى الخزينة مباشرة"
                                            : $"سداد الفاتورة رقم {bill.No} الخاصة بالمورد {clientName} من الخزينة مباشرة",
                                    SafeId = dto.TreasuryId,
                                    SafeNotes = "",
                                    SessionId = bill?.Session_Id ?? dto.Session_Id,
                                    UserId = dto.UserId,
                                }, Uow.MachineId, Uow.sync, Uow.pos, db, serverChanges);
                            }
                        }
                    }
                    else
                    {
                        var oldSafes = db.tbl_MoneySafeTrxs
                                         .Where(p => p.IsDeleted != true &&
                                                     p.PurchaseBillId == bill.Id &&
                                                     p.SysK == SysK)
                                         .ToList();
                        foreach (var trx in oldSafes)
                        {
                            DeleteMoneySafeTrxBill(trx.Id, Uow.MachineId, Uow.sync, Uow.pos, db, serverChanges);
                        }
                    }

                    await db.SaveChangesAsync();
                    tran.Commit();

                    using (var versionDb = new Entities(Uow.CS))
                    {
                        InsertPurchaseBillVersion(versionDb, bill.Id, isNewBill ? "INSERT" : "UPDATE", dto.UserId, Uow.MachineId, SysK);
                    }

                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    var billType = bill.Is_Refund??false ? "فاتورة مرتجع شراء" : "فاتورة شراء";

                    f.InsertIntoLog(
                        "tbl_purchase_bills",
                        isNewBill ? $"اضافة {billType}" : $"تعديل {billType}",
                        isNewBill ? "اضافة" : "تعديل",
                        isNewBill
                            ? $"اضافة {billType} جديدة برقم {bill.No}"
                            : $"تعديل {billType} برقم {bill.No}",
                        null,
                        null,
                        bill.Id,
                        UserId,
                        dto.Session_Id,
                        SysK
                    );
                    return bill;
                }
                catch(Exception ex)
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public bool DeleteMoneySafeTrxBill(string id, int machineId, bool sync, bool pos, Entities dbContext, List<ServerChangeDTO> serverChanges)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    return false;

                var trx = dbContext.tbl_MoneySafeTrxs.Find(id, SysK);
                if (trx != null)
                {
                    trx.IsDeleted = true;
                    trx.LastModifiedDate = DateTime.Now;

                    dbContext.SaveChanges();

                    serverChanges?.Add(new ServerChangeDTO()
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_MoneySafeTrxs",
                        keysValues = new List<KeyValuePair<string, string>>()
                {
                    new KeyValuePair<string, string>("Id", trx.Id)
                },
                        machineId = machineId,
                        synchronization = sync,
                        pos = pos,
                        SysK = Uow.SysK
                    });
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public tbl_MoneySafeTrxs AddMoneySafeTransactionBill(string trxId, MoneySafeTrxDTO dto, int machineId, bool sync, bool pos, Entities dbContext, List<ServerChangeDTO> serverChanges)
        {
            try
            {
                tbl_MoneySafeTrxs safeTrx = new tbl_MoneySafeTrxs()
                {
                    Id = Guid.NewGuid().ToString(),
                    SysK = SysK,
                    No = dbContext.tbl_MoneySafeTrxs.Count() + 1,
                    CasherMachineId = machineId,
                    ConstraintId = dto.ConstraintId,
                    SessionId = dto.SessionId,
                    Date = dto.Date,
                    MoneyIn = dto.MoneyIn,
                    MoneyOut = dto.MoneyOut,
                    SafeId = dto.SafeId,
                    IsDeleted = false,
                    InsertDate = DateTime.Now,
                    LastModifiedDate = null,
                    PurchaseBillId = dto.PurchaseBillId,
                    BoxInOutId = dto.BoxInOutId,
                    ClientPaymentId = dto.ClientPaymentId,
                    ExpencesId = dto.ExpencesId,

                    UserId = dto.UserId,
                    Notes = dto.Notes,
                    SafeNotes = dto.SafeNotes,
                };

                dbContext.tbl_MoneySafeTrxs.Add(safeTrx);
                dbContext.SaveChanges();

                serverChanges?.Add(new ServerChangeDTO()
                {
                    connectionStr = Uow.CS,
                    SysK = Uow.SysK,
                    action = trxId == null ? ServerAction.Insert : ServerAction.Update,
                    tableName = "tbl_MoneySafeTrxs",
                    keysValues = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("Id", safeTrx.Id)
            },
                    machineId = machineId,
                    synchronization = sync,
                    pos = pos,
                });

                return safeTrx;
            }
            catch
            {
                return null;
            }
        }

        private async Task<tbl_stock_permissions> AddEditStockPermissionAsync(
         Entities db,
         string oldPermId,
         tbl_purchase_bills bill,
         PurchaseBillDto dto,
         List<ServerChangeDTO> serverChanges)
        {
            var nextNo = ((await db.tbl_stock_permissions.MaxAsync(p => (int?)p.No)) ?? 0) + 1;

            var storeManager = await db.tbl_stores
                .Where(s => s.Id == dto.Store_Id && s.SysK == SysK)
                .Select(s => s.store_resident)
                .FirstOrDefaultAsync() ?? "";

            bool isNew = string.IsNullOrEmpty(oldPermId);
            tbl_stock_permissions perm;

            if (isNew)
            {
                perm = new tbl_stock_permissions
                {
                    Id = Guid.NewGuid().ToString(),
                    SysK = SysK,
                    No = nextNo
                };
                db.tbl_stock_permissions.Add(perm);

                perm.CreatedDate = DateTime.Now;
                perm.CreatedUserId = dto.UserId;
            }
            else
            {
                perm = await db.tbl_stock_permissions.FindAsync(oldPermId, SysK);
                if (perm == null) // fallback
                {
                    perm = new tbl_stock_permissions
                    {
                        Id = oldPermId,
                        No = nextNo,
                        SysK = SysK
                    };
                    db.tbl_stock_permissions.Add(perm);
                    perm.CreatedDate = DateTime.Now;
                    perm.CreatedUserId = dto.UserId;
                }
            }

            perm.branch_id = bill.Branch_Id ?? 1;
            perm.ConstraintRowId = bill.Id;
            perm.ConstraintTypeId = dto.IsRefund ? 3 : 1;
            perm.store_id = dto.Store_Id;
            perm.store_manager = storeManager;
            perm.type = dto.IsRefund ? "اذن صرف" : "اذن استلام";
            perm.IsDeleted = false;
            perm.LastModifiedDate = DateTime.Now;
            perm.LastActionUserId = dto.UserId;
            perm.date = dto.Date;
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

        private async Task<string> AddEditPurchaseTransactionAsync(
        Entities db,
        string oldTrxId,
        PurchaseTransactionDto dto,
        List<ServerChangeDTO> serverChanges)
        {
            bool isNew = string.IsNullOrEmpty(oldTrxId);
            tbl_Purchase_Bill_Transactions trx;

            if (isNew)
            {
                trx = new tbl_Purchase_Bill_Transactions
                {
                    Id = Guid.NewGuid().ToString(),
                    Bill_Id = dto.BillId,
                    SysK = SysK,
                    CreatedDate = DateTime.Now,
                    CreatedUserId = dto.UserId
                };
                db.tbl_Purchase_Bill_Transactions.Add(trx);
            }
            else
            {
                trx = await db.tbl_Purchase_Bill_Transactions.FindAsync(oldTrxId, SysK);
                if (trx.CreatedDate == null)
                    trx.CreatedDate = DateTime.Now;
                if (trx.CreatedUserId == null)
                    trx.CreatedUserId = dto.UserId;
            }

            trx.No = dto.RowNo;
            trx.ItemId = dto.IsItem ? dto.ItemId : null;
            trx.Component_Id = dto.IsItem ? null : dto.ItemId;
            trx.Quantity = dto.Quantity;
            trx.UnitPrice = dto.UnitPrice;
            trx.DiscountPercent = dto.DiscountPercent;
            trx.DiscountValue = dto.DiscountValue;
            trx.TotalBeforeDiscont = dto.Quantity * dto.UnitPrice;
            trx.TotalPrice = dto.TotalPrice;
            trx.UnitId = dto.UnitId;
            trx.VatPercent = dto.VatPercent;
            trx.VatValue = dto.VatValue;
            trx.TotalAfterVat = dto.TotalAfterVat;
            trx.IsDeleted = false;
            trx.LastModifiedDate = DateTime.Now;
            trx.LastActionUserId = dto.UserId;

            serverChanges.Add(new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                action = isNew ? ServerAction.Insert : ServerAction.Update,
                tableName = "tbl_Purchase_Bill_Transactions",
                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = Uow.SysK
            });

            return trx.Id;
        }

        private async Task<tbl_stock_permissions_info> AddEditStockPermissionInfoAsync(
        Entities db,
        string oldInfoId,
        string permId,
        PurchaseTransactionDto dto,
        bool isRefund,
        List<ServerChangeDTO> serverChanges)
        {
            var unitFactor = await db.tbl_units
                .Where(u => u.Id == dto.UnitId && u.SysK == SysK)
                .Select(u => (decimal?)u.QuantityFromParent)
                .FirstOrDefaultAsync() ?? 1m;

            bool isNew = string.IsNullOrEmpty(oldInfoId);
            tbl_stock_permissions_info info;

            if (isNew)
            {
                info = new tbl_stock_permissions_info
                {
                    Id = Guid.NewGuid().ToString(),
                    SysK = SysK,
                    CreatedDate = DateTime.Now,
                    CreatedUserId = dto.UserId
                };
                db.tbl_stock_permissions_info.Add(info);
            }
            else
            {
                info = await db.tbl_stock_permissions_info.FindAsync(oldInfoId, SysK);
                if (info.CreatedDate == null)
                    info.CreatedDate = DateTime.Now;
                if (info.CreatedUserId == null)
                    info.CreatedUserId = dto.UserId;
            }

            info.component_Id = dto.IsItem ? null : dto.ItemId;
            info.ItemId = dto.IsItem ? dto.ItemId : null;
            info.No = dto.RowNo;
            info.stock_in = (double)((isRefund ? 0 : dto.Quantity) * unitFactor);
            info.stock_out = (double)((isRefund ? dto.Quantity : 0) * unitFactor);
            info.stock_permission_id = permId;
            info.TrxUnitId = dto.UnitId;
            info.TransactionId = dto.Id;
            info.IsDeleted = false;
            info.LastModifiedDate = DateTime.Now;
            info.LastActionUserId = dto.UserId;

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

        public async Task<bool> DeletePurchaseBillAsync(string billId)
        {
            if (string.IsNullOrEmpty(billId))
                throw new BadRequestException(Messages.InvalidInvoiceNumber);

            var serverChanges = new List<ServerChangeDTO>();

            // ================= Purchase Bill =================
            var bill = await Db.tbl_purchase_bills
                .Include(p => p.tbl_Purchase_Bill_Transactions)
                .FirstOrDefaultAsync(p =>
                    p.Id == billId &&
                    p.IsDeleted != true &&
                    p.SysK == SysK);

            if (bill == null)
                throw new NotFoundException(Messages.PurchaseInvoiceNotFound);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {

                    // ================= Stock Permission =================
                    var permission = await Db.tbl_stock_permissions
                        .FirstOrDefaultAsync(p =>
                            p.ConstraintRowId == billId &&
                            p.IsDeleted != true &&
                            p.SysK == SysK);

                    if (permission != null)
                    {
                        permission.IsDeleted = true;
                        permission.LastActionUserId = UserId;
                        permission.LastModifiedDate = DateTime.Now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", permission.Id)
                                },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });

                        // ================= Permission Info =================
                        var permInfos = await Db.tbl_stock_permissions_info
                            .Where(p =>
                                p.stock_permission_id == permission.Id &&
                                p.IsDeleted != true &&
                                p.SysK == SysK)
                            .ToListAsync();

                        foreach (var info in permInfos)
                        {
                            info.IsDeleted = true;
                            info.LastActionUserId = UserId;
                            info.LastModifiedDate = DateTime.Now;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", info.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                    }


                    bill.IsDeleted = true;
                    bill.LastActionUserId = UserId;
                    bill.LastModifiedDate = DateTime.Now;

                    // ================= Bill Transactions =================
                    foreach (var tx in bill.tbl_Purchase_Bill_Transactions
                                 .Where(p => p.IsDeleted != true))
                    {
                        tx.IsDeleted = true;
                        tx.LastActionUserId = UserId;
                        tx.LastModifiedDate = DateTime.Now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_Purchase_Bill_Transactions",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", tx.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    var safeTransactions = Db.tbl_MoneySafeTrxs
                         .Where(p =>
                             p.PurchaseBillId == bill.Id &&
                             p.SysK == SysK &&
                             p.IsDeleted != true)
                         .ToList();

                    foreach (var trx in safeTransactions)
                    {
                        trx.IsDeleted = true;
                        trx.LastActionUserId = UserId;
                        trx.LastModifiedDate = DateTime.Now;

                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", trx.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    using (var versionDb = new Entities(Uow.CS))
                    {
                        InsertPurchaseBillVersion(versionDb, bill.Id, "DELETE", UserId, Uow.MachineId, SysK);
                    }

                    // ================= Server Changes =================
                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_purchase_bills",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", bill.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });


                   


                    // ================= Log =================
                    f.InsertIntoLog(
                        "tbl_purchase_bills",
                        "سجل بحث مشتريات",
                        "حذف",
                        $"تم حذف بيان الفاتورة رقم {bill.No}",
                        null,
                        null,
                        bill.Id,
                        UserId,
                        SessionId,
                        SysK
                    );
                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public ReportDTO GetPurchaseBillReport(
        PurchaseBillsSM sm,
        string sessionId,int? langIndex = null)
        {
            sm = sm ?? new PurchaseBillsSM();

            tbl_casher_sessions session = null;
            string where = $" And tbl_purchase_bills.SysK = '{SysK}' ";
            string wherePayment = $" And tbl_client_payments.SysK = '{SysK}' ";

            if (sm.FromNum != null)
                where = where + $" and tbl_purchase_bills.No >= {sm.FromNum.Value} ";

            if (sm.ToNum != null)
                where = where + $" and tbl_purchase_bills.No <= {sm.ToNum.Value} ";

            if (sm.FromDate != null)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                where = where + $" and Date >= '{sm.FromDate.Value.ToString("  yyyy - MM - dd    HH:mm")}' ";
                wherePayment = wherePayment + $" and Date_Time >= '{sm.FromDate.Value.ToString("  yyyy - MM - dd    HH:mm")}' ";
            }
            if (sm.ToDate != null)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                where = where + $" and Date <= '{sm.ToDate.Value.ToString("  yyyy - MM - dd    HH:mm")}'";
                wherePayment = wherePayment + $" and Date_Time  <= '{sm.ToDate.Value.ToString("  yyyy - MM - dd    HH:mm")}' ";
            }

            if (!string.IsNullOrEmpty(sm.VendorId))
                where = where + $" and Client_Id  = '{sm.VendorId}'";

            if (sm.IsRefund != null)
            {
                bool isRefund = sm.IsRefund.Value ? true : false;

                where += $" AND ISNULL(tbl_purchase_bills.is_refund,0) = '{isRefund}' ";
            }

            if (!string.IsNullOrEmpty(sessionId))
                where = where + $" and tbl_purchase_bills.Session_Id = N'{sessionId}'";

            bool isEng = langIndex == 1;
            string sqlCulture = isEng ? "en-US" : "ar-EG";
            string purchaseText = isEng ? "Purchase" : "شراء";
            string refundText = isEng ? "Purchase Refund" : "مرتجع شراء";
            string query = $@"
        SELECT  
            FORMAT(tbl_purchase_bills.Date, 'yyyy/MM/dd hh:mm tt', '{sqlCulture}') AS [Date],
            tbl_purchase_bills.No, 
            tbl_clients.client_name, 
            tbl_clients.client_phone,
            tbl_users.user_name, 
            tbl_purchase_bills.Total, 
            tbl_purchase_bills.DiscountValue, 
            tbl_purchase_bills.VatValue, 
            tbl_purchase_bills.FinalValue, 
            tbl_purchase_bills.Paid, 
            tbl_purchase_bills.Rest,
            (CASE WHEN tbl_purchase_bills.is_refund = 0 OR tbl_purchase_bills.is_refund IS NULL 
                  THEN N'{purchaseText}' 
                  ELSE N'{refundText}' 
             END) AS billType,
            tbl_purchase_bills.is_refund, 
            tbl_purchase_bills.IsDeleted
        FROM tbl_purchase_bills 
        LEFT OUTER JOIN tbl_users 
            ON tbl_purchase_bills.CreatedUserId = tbl_users.Id AND tbl_purchase_bills.SysK = tbl_users.SysK 
        LEFT OUTER JOIN tbl_clients 
            ON tbl_purchase_bills.Client_Id = tbl_clients.Id AND tbl_purchase_bills.SysK = tbl_clients.SysK
        WHERE (ISNULL(tbl_purchase_bills.IsDeleted, 0) <> 1) {where} 
        ORDER BY No DESC";

            #region summation
            string SumPurchaseBills = "0";
            var SumPurchaseBillsT = f.GetDataTable($@"SELECT Sum(tbl_purchase_bills.FinalValue) 
                                                              FROM       tbl_purchase_bills 
                                                              WHERE     (ISNULL(tbl_purchase_bills.IsDeleted,0) <> 1) and (tbl_purchase_bills.is_refund = 0 or tbl_purchase_bills.is_refund is null) {where}  
                                                 ");
            if (SumPurchaseBillsT.Rows.Count > 0)
            {
                if (SumPurchaseBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumPurchaseBills = SumPurchaseBillsT.Rows[0][0].ToString();
                }
            }

            string SumRefundedBills = "0";
            var SumRefundedBillsT = f.GetDataTable($@"SELECT        Sum(tbl_purchase_bills.FinalValue) 
                                                 FROM            tbl_purchase_bills 
                                                 WHERE (ISNULL(tbl_purchase_bills.IsDeleted,0) <> 1) and (tbl_purchase_bills.is_refund=1 ) {where}  
                                                 ");

            if (SumRefundedBillsT.Rows.Count > 0)
            {
                if (SumRefundedBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumRefundedBills = SumRefundedBillsT.Rows[0][0].ToString();
                }
            }


            string SumPaidBills = "0";
            var SumPaidBillsT = f.GetDataTable($@"SELECT        Sum(tbl_purchase_bills.Paid) 
                                                 FROM            tbl_purchase_bills 
                                                 WHERE(ISNULL(tbl_purchase_bills.IsDeleted,0) <> 1) and (tbl_purchase_bills.is_refund = 0 or tbl_purchase_bills.is_refund is null) {where}  
                                                 ");

            if (SumPaidBillsT.Rows.Count > 0)
            {
                if (SumPaidBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumPaidBills = SumPaidBillsT.Rows[0][0].ToString();
                }
            }

            string SumTotalBills = "0";
            var SumTotalBillsT = f.GetDataTable($@"SELECT        Sum(tbl_purchase_bills.Total) 
                                                 FROM            tbl_purchase_bills 
                                                 WHERE(ISNULL(tbl_purchase_bills.IsDeleted,0) <> 1) and (tbl_purchase_bills.is_refund = 0 or tbl_purchase_bills.is_refund is null) {where}  
                                                 ");

            if (SumTotalBillsT.Rows.Count > 0)
            {
                if (SumTotalBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumTotalBills = SumTotalBillsT.Rows[0][0].ToString();
                }
            }

            string SumTaxBills = "0";
            var SumTaxBillsT = f.GetDataTable($@"SELECT        Sum(tbl_purchase_bills.VatValue) 
                                                 FROM            tbl_purchase_bills 
                                                                      
                                                 WHERE(ISNULL(tbl_purchase_bills.IsDeleted,0) <> 1) and (tbl_purchase_bills.is_refund = 0 or tbl_purchase_bills.is_refund is null) {where}  
                                                 ");

            if (SumTaxBillsT.Rows.Count > 0)
            {
                if (SumTaxBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumTaxBills = SumTaxBillsT.Rows[0][0].ToString();
                }
            }

            string SumDiscountBills = "0";
            var SumDiscountBillsT = f.GetDataTable($@"SELECT        Sum(tbl_purchase_bills.DiscountValue) 
                                                 FROM            tbl_purchase_bills 
                                                                          
                                                 WHERE(ISNULL(tbl_purchase_bills.IsDeleted,0) <> 1) and (tbl_purchase_bills.is_refund = 0 or tbl_purchase_bills.is_refund is null) {where}  
                                                 ");

            if (SumDiscountBillsT.Rows.Count > 0)
            {
                if (SumDiscountBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumDiscountBills = SumDiscountBillsT.Rows[0][0].ToString();
                }

            }

            string SumRestBills = "0";
            var SumRestBillsT = f.GetDataTable($@"SELECT        Sum(tbl_purchase_bills.Rest) 
                                                 FROM            tbl_purchase_bills LEFT OUTER JOIN
                                                                          tbl_users ON tbl_purchase_bills.CreatedUserId = tbl_users.Id 
                                                 WHERE(ISNULL(tbl_purchase_bills.IsDeleted,0) <> 1) and (tbl_purchase_bills.is_refund = 0 or tbl_purchase_bills.is_refund is null) {where}  
                                                 ");

            if (SumRestBillsT.Rows.Count > 0)
            {

                if (SumRestBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumRestBills = SumRestBillsT.Rows[0][0].ToString();
                }
            }

            string SumClientsPaymentsBills = "0";
            var SumClientsPaymentsBillsT = f.GetDataTable($@"SELECT        Sum(tbl_client_payments.RecievedFrom) 
                                                 FROM            tbl_client_payments 
                                                 WHERE(ISNULL(tbl_client_payments.IsDeleted,0) <> 1)  {wherePayment}  
                                                 "); ;

            if (SumClientsPaymentsBillsT.Rows.Count > 0)
            {

                if (SumClientsPaymentsBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumClientsPaymentsBills = SumClientsPaymentsBillsT.Rows[0][0].ToString();
                }
            }
            #endregion
            string reportName = langIndex == 1 ? "Purchasebills_EN.rpt" : "Purchasebills_AR.rpt";
            string reportTitle = langIndex == 1 ? "Purchase Bills Report" : "تقرير فواتير المشتريات";



            if (!string.IsNullOrEmpty(sessionId))
            {
                session = Db.tbl_casher_sessions.Find(sessionId, SysK);
            }

            var parameters = new Dictionary<string, object>
            {
                { "Casher",  session == null ? "" : session.tbl_users.user_name.ToString() },
                { "StartDate", session == null ? DateTime.Now.ToString("yyyy-MM-dd HH:mm") : (session.DateFrom.HasValue ? session.DateFrom.Value.ToString("yyyy-MM-dd HH:mm") : "")},
                { "EndDate",   session == null ? DateTime.Now.ToString("yyyy-MM-dd HH:mm") : (session.DateTo.HasValue ? session.DateTo.Value.ToString("yyyy-MM-dd HH:mm") : "") },
                { "SumRefundedBills", SumRefundedBills},
                { "SumTaxBills",  SumTaxBills },
                { "SumTotalBills",  SumTotalBills },
                { "SumDiscountBills",  SumDiscountBills },
                { "SumClientsPayments",  SumClientsPaymentsBills },
                { "PurchaseBalance",  decimal.Parse(SumPurchaseBills) - decimal.Parse(SumRefundedBills) },
            };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = parameters
            };
        }

        public class MoneySafeTrxDTO
        {
            public DateTime Date { get; set; }
            public decimal? MoneyIn { get; set; }
            public decimal? MoneyOut { get; set; }
            public string ConstraintId { get; set; }
            public string SafeId { get; set; }
            public int? CasherMachineId { get; set; }
            public string SessionId { get; set; }
            public string BillId { get; set; }
            public string PurchaseBillId { get; set; }
            public string ExpencesId { get; set; }
            public string EPaymentTrxId { get; set; }
            public string ClientPaymentId { get; set; }
            public string BoxInOutId { get; set; }
            public string InstallmentPaymentId { get; set; }
            public string UserId { get; set; }
            public string Notes { get; set; }
            public string SafeNotes { get; set; }

        }

        #region Purchase Bill Versions Methods

        private class ItemInfoLookup
        {
            public string Name { get; set; }
            public string Barcode { get; set; }
        }

        public static void InsertPurchaseBillVersion(Entities localDb, string billId, string actionType, string userId, int? machineId, string sysK)
        {
            try
            {
                if (string.IsNullOrEmpty(billId) || localDb == null) return;

                var versionIdParam = new SqlParameter("@VersionId", SqlDbType.BigInt) { Direction = ParameterDirection.Output };

                string sql = @"
DECLARE @NextVer INT;
SELECT @NextVer = ISNULL(MAX(VersionNo), 0) + 1
FROM dbo.tbl_PurchaseBills_Versions
WHERE BillId = @BillId AND SysK = @SysK;

INSERT INTO dbo.tbl_PurchaseBills_Versions
(
    BillId,
    VersionNo,
    ActionType,
    CreatedAt,
    VersionUserId,
    VersionMachineId,
    SysK,

    Date,
    Session_Id,
    casher_Id,
    Client_Id,
    Is_Refund,
    No,
    Branch_Id,
    Store_Id,
    Total,
    DiscountPercent,
    DiscountValue,
    TotalAfterDiscount,
    VatPercent,
    VatValue,
    TotalAfterVat,
    ChargingCost,
    FinalValue,
    Paid,
    Rest,
    ExternalBillNo,
    IsDeleted,
    CreatedDate,
    LastModifiedDate,
    LastActionUserId,
    CreatedUserId,
    SyssLd,
    paymentTypeId,
    Notes
)
SELECT
    b.Id,
    @NextVer,
    @ActionType,
    GETDATE(),
    @UserId,
    @MachineId,
    @SysK,

    b.Date,
    b.Session_Id,
    b.casher_Id,
    b.Client_Id,
    b.Is_Refund,
    b.No,
    b.Branch_Id,
    b.Store_Id,
    b.Total,
    b.DiscountPercent,
    b.DiscountValue,
    b.TotalAfterDiscount,
    b.VatPercent,
    b.VatValue,
    b.TotalAfterVat,
    b.ChargingCost,
    b.FinalValue,
    b.Paid,
    b.Rest,
    b.ExternalBillNo,
    b.IsDeleted,
    b.CreatedDate,
    b.LastModifiedDate,
    b.LastActionUserId,
    b.CreatedUserId,
    b.SyssLd,
    b.paymentTypeId,
    b.Notes
FROM dbo.tbl_purchase_bills b
WHERE b.Id = @BillId AND b.SysK = @SysK;

SET @VersionId = CONVERT(bigint, SCOPE_IDENTITY());

INSERT INTO dbo.tbl_PurchaseBill_Transactions_Versions
(
    VersionId,
    BillId,
    TransactionId,
    Id,
    SysK,

    Component_Id,
    Bill_Id,
    Quantity,
    No,
    UnitPrice,
    TotalBeforeDiscont,
    DiscountPercent,
    DiscountValue,
    TotalPrice,
    ItemId,
    ExternalBillNo,
    UnitId,
    CreatedDate,
    LastModifiedDate,
    LastActionUserId,
    CreatedUserId,
    SyssLd,
    IsDeleted,
    VatPercent,
    VatValue,
    TotalAfterVat
)
SELECT
    @VersionId,
    t.Bill_Id,
    t.Id,
    t.Id,
    t.SysK,

    t.Component_Id,
    t.Bill_Id,
    t.Quantity,
    t.No,
    t.UnitPrice,
    t.TotalBeforeDiscont,
    t.DiscountPercent,
    t.DiscountValue,
    t.TotalPrice,
    t.ItemId,
    t.ExternalBillNo,
    t.UnitId,
    t.CreatedDate,
    t.LastModifiedDate,
    t.LastActionUserId,
    t.CreatedUserId,
    t.SyssLd,
    t.IsDeleted,
    t.VatPercent,
    t.VatValue,
    t.TotalAfterVat
FROM dbo.tbl_Purchase_Bill_Transactions t
WHERE t.Bill_Id = @BillId AND t.SysK = @SysK
  AND ISNULL(t.IsDeleted, 0) = 0;
";

                localDb.Database.ExecuteSqlCommand(
                    sql,
                    new SqlParameter("@BillId", billId),
                    new SqlParameter("@ActionType", actionType),
                    new SqlParameter("@UserId", (object)userId ?? DBNull.Value),
                    new SqlParameter("@MachineId", (object)machineId?.ToString() ?? (object)DBNull.Value),
                    new SqlParameter("@SysK", sysK),
                    versionIdParam
                );
            }
            catch (Exception ex)
            {
                // لا يوقف عملية الحفظ
            }
        }

        public async Task<List<PurchaseBillVersionListItemDto>> GetPurchaseBillVersionsAsync(string billId)
        {
            if (string.IsNullOrWhiteSpace(billId))
                return new List<PurchaseBillVersionListItemDto>();

            int noVal = 0;
            bool isNo = int.TryParse(billId, out noVal);

            var query = Db.tbl_PurchaseBills_Versions
                .AsNoTracking()
                .Where(x => x.SysK == SysK);

            if (isNo)
            {
                query = query.Where(x => x.BillId == billId || x.No == noVal);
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

                return new PurchaseBillVersionListItemDto
                {
                    VersionId = x.VersionId,
                    VersionNo = x.VersionNo,
                    CreatedAt = x.CreatedAt,
                    ActionType = x.ActionType,
                    DisplayText = string.Format(Messages.VersionInfoFormat, x.VersionNo, actionName, x.CreatedAt.ToString("yyyy/MM/dd hh:mm tt"))
                };
            }).ToList();
        }

        public List<PurchaseBillVersionListItemDto> GetPurchaseBillVersions(string billId)
        {
            if (string.IsNullOrWhiteSpace(billId))
                return new List<PurchaseBillVersionListItemDto>();

            int noVal = 0;
            bool isNo = int.TryParse(billId, out noVal);

            var query = Db.tbl_PurchaseBills_Versions
                .AsNoTracking()
                .Where(x => x.SysK == SysK);

            if (isNo)
            {
                query = query.Where(x => x.BillId == billId || x.No == noVal);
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
                string actionName = x.ActionType == "INSERT" ? "إضافة" :
                                    x.ActionType == "UPDATE" ? "تعديل" :
                                    x.ActionType == "DELETE" ? "حذف" :
                                    x.ActionType;

                return new PurchaseBillVersionListItemDto
                {
                    VersionId = x.VersionId,
                    VersionNo = x.VersionNo,
                    CreatedAt = x.CreatedAt,
                    ActionType = x.ActionType,
                    DisplayText = string.Format(Messages.VersionInfoFormat, x.VersionNo, actionName, x.CreatedAt.ToString("yyyy/MM/dd hh:mm tt"))
                };
            }).ToList();
        }

        public async Task<PurchaseBillVersionDetailsDto> GetPurchaseBillVersionDetailsAsync(long versionId)
        {
            var bill = await Db.tbl_PurchaseBills_Versions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.VersionId == versionId && x.SysK == SysK);

            if (bill == null) return null;

            bool isRefund = bill.Is_Refund == true;

            var dto = new PurchaseBillVersionDetailsDto
            {
                VersionId = bill.VersionId,
                BillId = bill.BillId,
                VersionNo = bill.VersionNo,
                ActionType = bill.ActionType,
                CreatedAt = bill.CreatedAt,
                VersionUserId = bill.VersionUserId,
                VersionMachineId = bill.VersionMachineId,

                Date = bill.Date,
                BillNo = bill.No,
                ExternalBillNo = bill.ExternalBillNo,
                BillDateFormatted = bill.Date != DateTime.MinValue ? bill.Date.ToString("yyyy/MM/dd") : "",
                BillTimeFormatted = bill.Date != DateTime.MinValue ? bill.Date.ToString("hh:mm tt") : "",
                IsRefund = isRefund,
                StateText = isRefund ? "تفاصيل مرتجع فاتورة شراء" : "تفاصيل فاتورة شراء",

                BranchId = bill.Branch_Id,
                StoreId = bill.Store_Id,
                VendorId = bill.Client_Id,
                CashierId = bill.casher_Id,

                Total = bill.Total ?? 0,
                DiscountPercent = bill.DiscountPercent ?? 0,
                DiscountValue = bill.DiscountValue ?? 0,
                TotalAfterDiscount = bill.TotalAfterDiscount ?? 0,
                VatPercent = bill.VatPercent ?? 0,
                VatValue = bill.VatValue ?? 0,
                TotalAfterVat = bill.TotalAfterVat ?? 0,
                ChargingCost = bill.ChargingCost ?? 0,
                FinalValue = bill.FinalValue ?? 0,
                Paid = bill.Paid ?? 0,
                Rest = bill.Rest ?? 0,

                PaymentTypeId = bill.paymentTypeId,
                Notes = bill.Notes
            };

            // 1. Vendor (Client) Details
            if (!string.IsNullOrEmpty(bill.Client_Id))
            {
                var vendor = await Db.tbl_clients.AsNoTracking()
                    .Where(b => b.Id == bill.Client_Id && b.SysK == SysK)
                    .Select(b => new { b.client_no, b.client_name, b.client_phone, b.client_address })
                    .FirstOrDefaultAsync();

                if (vendor != null)
                {
                    dto.VendorNo = vendor.client_no;
                    dto.VendorName = vendor.client_name;
                    dto.VendorPhone = vendor.client_phone;
                    dto.VendorAddress = vendor.client_address;
                }
            }

            // 2. Branch Name
            if (bill.Branch_Id != null)
            {
                dto.BranchName = await Db.tbl_branches.AsNoTracking()
                    .Where(b => b.Id == bill.Branch_Id && b.SysK == SysK)
                    .Select(b => b.branch_name)
                    .FirstOrDefaultAsync() ?? bill.Branch_Id.ToString();
            }

            // 3. Store Name
            if (!string.IsNullOrEmpty(bill.Store_Id))
            {
                dto.StoreName = await Db.tbl_stores.AsNoTracking()
                    .Where(s => s.Id == bill.Store_Id && s.SysK == SysK)
                    .Select(s => s.store_name)
                    .FirstOrDefaultAsync() ?? "";
            }

            // 4. Cashier Name
            if (!string.IsNullOrEmpty(bill.casher_Id))
            {
                dto.CashierName = await Db.tbl_users.AsNoTracking()
                    .Where(u => u.Id == bill.casher_Id && u.SysK == SysK)
                    .Select(u => u.user_name)
                    .FirstOrDefaultAsync() ?? "غير مسجل";
            }
            else
            {
                dto.CashierName = "غير مسجل";
            }

            // 5. Payments
            dto.PaymentMethod = bill.paymentTypeId == "2" ? Messages.CreditPayment : Messages.Cash;
            dto.PaymentType = bill.paymentTypeId == "2" ? "آجل" : "نقدي";
            dto.CashPaid = bill.paymentTypeId == "2" ? 0 : dto.Paid;
            dto.VisaPaid = 0;

            // 6. Line items
            var items = await Db.tbl_PurchaseBill_Transactions_Versions.AsNoTracking()
                .Where(x => x.VersionId == versionId && (x.IsDeleted == false || x.IsDeleted == null))
                .OrderBy(x => x.No)
                .ToListAsync();

            if (items.Count > 0)
            {
                var productIds = items.Select(x => x.ItemId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
                var componentIds = items.Select(x => x.Component_Id).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
                var unitIds = items.Select(x => x.UnitId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();

                var productDict = new Dictionary<string, ItemInfoLookup>();
                if (productIds.Count > 0)
                {
                    var products = await Db.tbl_product.AsNoTracking()
                        .Where(p => productIds.Contains(p.Id) && p.SysK == SysK)
                        .Select(p => new { p.Id, p.Name, p.Barcode })
                        .ToListAsync();

                    foreach (var p in products)
                    {
                        if (!productDict.ContainsKey(p.Id))
                            productDict[p.Id] = new ItemInfoLookup { Name = p.Name ?? "", Barcode = p.Barcode ?? "" };
                    }
                }

                var componentDict = new Dictionary<string, ItemInfoLookup>();
                if (componentIds.Count > 0)
                {
                    var components = await Db.tbl_component.AsNoTracking()
                        .Where(c => componentIds.Contains(c.Id) && c.SysK == SysK)
                        .Select(c => new { c.Id, c.Name, c.Barcode })
                        .ToListAsync();

                    foreach (var c in components)
                    {
                        if (!componentDict.ContainsKey(c.Id))
                            componentDict[c.Id] = new ItemInfoLookup { Name = c.Name ?? "", Barcode = c.Barcode ?? "" };
                    }
                }

                var unitDict = new Dictionary<string, string>();
                if (unitIds.Count > 0)
                {
                    var units = await Db.tbl_units.AsNoTracking()
                        .Where(u => unitIds.Contains(u.Id) && u.SysK == SysK)
                        .Select(u => new { u.Id, u.Name })
                        .ToListAsync();

                    foreach (var u in units)
                    {
                        if (!unitDict.ContainsKey(u.Id))
                            unitDict[u.Id] = u.Name ?? "";
                    }
                }

                foreach (var item in items)
                {
                    string name = "";
                    string barcode = "";
                    string itemType = "منتج";
                    bool isComponent = false;

                    if (!string.IsNullOrEmpty(item.ItemId) && productDict.ContainsKey(item.ItemId))
                    {
                        var prod = productDict[item.ItemId];
                        name = prod.Name;
                        barcode = prod.Barcode;
                        itemType = "منتج";
                    }
                    else if (!string.IsNullOrEmpty(item.Component_Id) && componentDict.ContainsKey(item.Component_Id))
                    {
                        var comp = componentDict[item.Component_Id];
                        name = comp.Name;
                        barcode = comp.Barcode;
                        itemType = "مكون";
                        isComponent = true;
                    }

                    string unitName = "";
                    if (!string.IsNullOrEmpty(item.UnitId) && unitDict.ContainsKey(item.UnitId))
                        unitName = unitDict[item.UnitId];

                    dto.Items.Add(new PurchaseBillVersionItemDto
                    {
                        VersionLineId = item.VersionLineId,
                        VersionId = item.VersionId,
                        TransactionId = item.TransactionId,
                        ItemId = item.ItemId,
                        ComponentId = item.Component_Id,
                        IsComponent = isComponent,
                        Barcode = barcode,
                        Name = name,
                        UnitId = item.UnitId,
                        UnitName = unitName,
                        Quantity = item.Quantity ?? 0,
                        UnitPrice = item.UnitPrice ?? 0,
                        DiscountPercent = item.DiscountPercent ?? 0,
                        DiscountValue = item.DiscountValue ?? 0,
                        TotalBeforeDiscount = item.TotalBeforeDiscont ?? 0,
                        TotalPrice = item.TotalPrice ?? 0,
                        VatPercent = item.VatPercent ?? 0,
                        VatValue = item.VatValue ?? 0,
                        TotalAfterVat = item.TotalAfterVat ?? 0,
                        No = item.No,
                        ItemType = itemType
                    });
                }
            }

            return dto;
        }

        public PurchaseBillVersionDetailsDto GetPurchaseBillVersionDetails(long versionId)
        {
            var bill = Db.tbl_PurchaseBills_Versions
                .AsNoTracking()
                .FirstOrDefault(x => x.VersionId == versionId && x.SysK == SysK);

            if (bill == null) return null;

            bool isRefund = bill.Is_Refund == true;

            var dto = new PurchaseBillVersionDetailsDto
            {
                VersionId = bill.VersionId,
                BillId = bill.BillId,
                VersionNo = bill.VersionNo,
                ActionType = bill.ActionType,
                CreatedAt = bill.CreatedAt,
                VersionUserId = bill.VersionUserId,
                VersionMachineId = bill.VersionMachineId,

                Date = bill.Date,
                BillNo = bill.No,
                ExternalBillNo = bill.ExternalBillNo,
                BillDateFormatted = bill.Date != DateTime.MinValue ? bill.Date.ToString("yyyy/MM/dd") : "",
                BillTimeFormatted = bill.Date != DateTime.MinValue ? bill.Date.ToString("hh:mm tt") : "",
                IsRefund = isRefund,
                StateText = isRefund ? "تفاصيل مرتجع فاتورة شراء" : "تفاصيل فاتورة شراء",

                BranchId = bill.Branch_Id,
                StoreId = bill.Store_Id,
                VendorId = bill.Client_Id,
                CashierId = bill.casher_Id,

                Total = bill.Total ?? 0,
                DiscountPercent = bill.DiscountPercent ?? 0,
                DiscountValue = bill.DiscountValue ?? 0,
                TotalAfterDiscount = bill.TotalAfterDiscount ?? 0,
                VatPercent = bill.VatPercent ?? 0,
                VatValue = bill.VatValue ?? 0,
                TotalAfterVat = bill.TotalAfterVat ?? 0,
                ChargingCost = bill.ChargingCost ?? 0,
                FinalValue = bill.FinalValue ?? 0,
                Paid = bill.Paid ?? 0,
                Rest = bill.Rest ?? 0,

                PaymentTypeId = bill.paymentTypeId,
                Notes = bill.Notes
            };

            // 1. Vendor (Client) Details
            if (!string.IsNullOrEmpty(bill.Client_Id))
            {
                var vendor = Db.tbl_clients.AsNoTracking()
                    .Where(b => b.Id == bill.Client_Id && b.SysK == SysK)
                    .Select(b => new { b.client_no, b.client_name, b.client_phone, b.client_address })
                    .FirstOrDefault();

                if (vendor != null)
                {
                    dto.VendorNo = vendor.client_no;
                    dto.VendorName = vendor.client_name;
                    dto.VendorPhone = vendor.client_phone;
                    dto.VendorAddress = vendor.client_address;
                }
            }

            // 2. Branch Name
            if (bill.Branch_Id != null)
            {
                dto.BranchName = Db.tbl_branches.AsNoTracking()
                    .Where(b => b.Id == bill.Branch_Id && b.SysK == SysK)
                    .Select(b => b.branch_name)
                    .FirstOrDefault() ?? bill.Branch_Id.ToString();
            }

            // 3. Store Name
            if (!string.IsNullOrEmpty(bill.Store_Id))
            {
                dto.StoreName = Db.tbl_stores.AsNoTracking()
                    .Where(s => s.Id == bill.Store_Id && s.SysK == SysK)
                    .Select(s => s.store_name)
                    .FirstOrDefault() ?? "";
            }

            // 4. Cashier Name
            if (!string.IsNullOrEmpty(bill.casher_Id))
            {
                dto.CashierName = Db.tbl_users.AsNoTracking()
                    .Where(u => u.Id == bill.casher_Id && u.SysK == SysK)
                    .Select(u => u.user_name)
                    .FirstOrDefault() ?? "غير مسجل";
            }
            else
            {
                dto.CashierName = "غير مسجل";
            }

            // 5. Payments
            dto.PaymentMethod = bill.paymentTypeId == "2" ? Messages.CreditPayment : Messages.Cash;
            dto.PaymentType = bill.paymentTypeId == "2" ? "آجل" : "نقدي";
            dto.CashPaid = bill.paymentTypeId == "2" ? 0 : dto.Paid;
            dto.VisaPaid = 0;

            // 6. Line items
            var items = Db.tbl_PurchaseBill_Transactions_Versions.AsNoTracking()
                .Where(x => x.VersionId == versionId && (x.IsDeleted == false || x.IsDeleted == null))
                .OrderBy(x => x.No)
                .ToList();

            if (items.Count > 0)
            {
                var productIds = items.Select(x => x.ItemId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
                var componentIds = items.Select(x => x.Component_Id).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
                var unitIds = items.Select(x => x.UnitId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();

                var productDict = new Dictionary<string, ItemInfoLookup>();
                if (productIds.Count > 0)
                {
                    var products = Db.tbl_product.AsNoTracking()
                        .Where(p => productIds.Contains(p.Id) && p.SysK == SysK)
                        .Select(p => new { p.Id, p.Name, p.Barcode })
                        .ToList();

                    foreach (var p in products)
                    {
                        if (!productDict.ContainsKey(p.Id))
                            productDict[p.Id] = new ItemInfoLookup { Name = p.Name ?? "", Barcode = p.Barcode ?? "" };
                    }
                }

                var componentDict = new Dictionary<string, ItemInfoLookup>();
                if (componentIds.Count > 0)
                {
                    var components = Db.tbl_component.AsNoTracking()
                        .Where(c => componentIds.Contains(c.Id) && c.SysK == SysK)
                        .Select(c => new { c.Id, c.Name, c.Barcode })
                        .ToList();

                    foreach (var c in components)
                    {
                        if (!componentDict.ContainsKey(c.Id))
                            componentDict[c.Id] = new ItemInfoLookup { Name = c.Name ?? "", Barcode = c.Barcode ?? "" };
                    }
                }

                var unitDict = new Dictionary<string, string>();
                if (unitIds.Count > 0)
                {
                    var units = Db.tbl_units.AsNoTracking()
                        .Where(u => unitIds.Contains(u.Id) && u.SysK == SysK)
                        .Select(u => new { u.Id, u.Name })
                        .ToList();

                    foreach (var u in units)
                    {
                        if (!unitDict.ContainsKey(u.Id))
                            unitDict[u.Id] = u.Name ?? "";
                    }
                }

                foreach (var item in items)
                {
                    string name = "";
                    string barcode = "";
                    string itemType = "منتج";
                    bool isComponent = false;

                    if (!string.IsNullOrEmpty(item.ItemId) && productDict.ContainsKey(item.ItemId))
                    {
                        var prod = productDict[item.ItemId];
                        name = prod.Name;
                        barcode = prod.Barcode;
                        itemType = "منتج";
                    }
                    else if (!string.IsNullOrEmpty(item.Component_Id) && componentDict.ContainsKey(item.Component_Id))
                    {
                        var comp = componentDict[item.Component_Id];
                        name = comp.Name;
                        barcode = comp.Barcode;
                        itemType = "مكون";
                        isComponent = true;
                    }

                    string unitName = "";
                    if (!string.IsNullOrEmpty(item.UnitId) && unitDict.ContainsKey(item.UnitId))
                        unitName = unitDict[item.UnitId];

                    dto.Items.Add(new PurchaseBillVersionItemDto
                    {
                        VersionLineId = item.VersionLineId,
                        VersionId = item.VersionId,
                        TransactionId = item.TransactionId,
                        ItemId = item.ItemId,
                        ComponentId = item.Component_Id,
                        IsComponent = isComponent,
                        Barcode = barcode,
                        Name = name,
                        UnitId = item.UnitId,
                        UnitName = unitName,
                        Quantity = item.Quantity ?? 0,
                        UnitPrice = item.UnitPrice ?? 0,
                        DiscountPercent = item.DiscountPercent ?? 0,
                        DiscountValue = item.DiscountValue ?? 0,
                        TotalBeforeDiscount = item.TotalBeforeDiscont ?? 0,
                        TotalPrice = item.TotalPrice ?? 0,
                        VatPercent = item.VatPercent ?? 0,
                        VatValue = item.VatValue ?? 0,
                        TotalAfterVat = item.TotalAfterVat ?? 0,
                        No = item.No,
                        ItemType = itemType
                    });
                }
            }

            return dto;
        }

        #endregion
    }
}

