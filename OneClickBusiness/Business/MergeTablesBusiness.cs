using static OneClickBusiness.Sync.ServerChanges;
using System.Collections.Generic;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using OneClickData.Models;
using OneClickData;
using System.Linq;
using System;

namespace OneClickBusiness.Business
{
    public class MergeTablesBusiness : BaseService
    {
        Functions f;
        ValidateFunctions ValidateFunctions;
        List<ServerChangeDTO> serverChangesToSend = new List<ServerChangeDTO>();

        public MergeTablesBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS); ValidateFunctions = new ValidateFunctions(uow);
        }

        public tbl_SaleBills MergeTablesWithServerChanges(string fromBillId, string toBillId)
        {
            tbl_SaleBills toBill = null;

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var fromBill = Db.tbl_SaleBills.FirstOrDefault(p => p.Id == fromBillId && p.SysK == SysK && p.IsDeleted != true);

                    toBill = Db.tbl_SaleBills.FirstOrDefault(p => p.Id == toBillId && p.SysK == SysK && p.IsDeleted != true);

                    if (fromBill == null || toBill == null)
                        return null;

                    // قائمة لتخزين كل ServerChanges ليتم تنفيذها بعد Commit
                    var serverChangesList = new List<ServerChangeDTO>();

                    #region Stock Permissions Merge

                    var permFrom = Db.tbl_stock_permissions
                        .FirstOrDefault(p => p.ConstraintTypeId == 2 && p.ConstraintRowId == fromBillId && p.IsDeleted != true && p.SysK == SysK);

                    var permTo = Db.tbl_stock_permissions
                        .FirstOrDefault(p => p.ConstraintTypeId == 2 && p.ConstraintRowId == toBillId && p.IsDeleted != true && p.SysK == SysK);

                    if (permFrom != null && permTo != null)
                    {
                        int maxNo = permTo.tbl_stock_permissions_info
                            .Where(p => p.SysK == SysK)
                            .Max(p => p.No) ?? 0;

                        List<tbl_stock_permissions_info> infoList = new List<tbl_stock_permissions_info>();

                        foreach (var x in permFrom.tbl_stock_permissions_info.Where(p => p.IsDeleted != true && p.SysK == SysK))
                        {
                            infoList.Add(new tbl_stock_permissions_info
                            {
                                Id = Guid.NewGuid().ToString(),
                                No = x.No + maxNo,
                                stock_permission_id = permTo.Id,
                                component_Id = x.component_Id,
                                IsDeleted = false,
                                ItemId = x.ItemId,
                                stock_in = x.stock_in,
                                stock_out = x.stock_out,
                                TransactionId = x.TransactionId,
                                TrxUnitId = x.TrxUnitId,
                                CreatedDate = DateTime.Now,
                                SysK = SysK
                            });
                        }

                        Db.tbl_stock_permissions_info.AddRange(infoList);

                        // Soft delete permission info
                        foreach (var info in permFrom.tbl_stock_permissions_info.Where(x => x.IsDeleted != true && x.SysK == SysK))
                        {
                            info.IsDeleted = true;
                            info.LastModifiedDate = DateTime.Now;
                        }

                        // Soft delete permission
                        permFrom.IsDeleted = true;
                        permFrom.LastModifiedDate = DateTime.Now;

                        // ServerChanges
                        serverChangesList.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_stock_permissions_info",
                            keysValues = infoList.Select(i => new KeyValuePair<string, string>("Id", i.Id)).ToList(),
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });

                        serverChangesList.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", permFrom.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });

                        serverChangesList.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_stock_permissions_info",
                            keysValues = permFrom.tbl_stock_permissions_info.Select(i => new KeyValuePair<string, string>("Id", i.Id)).ToList(),
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    #endregion

                    #region Transactions Merge

                    var fromTransactions = Db.tbl_sale_bill_transactions
                        .Where(p => p.sale_bill_Id == fromBillId && p.IsDeleted != true && p.SysK == SysK)
                        .ToList();

                    var toTransactions = Db.tbl_sale_bill_transactions
                        .Where(p => p.sale_bill_Id == toBillId && p.IsDeleted != true && p.SysK == SysK)
                        .ToList();

                    int maxTransactionNo = toTransactions.Max(x => x.No) ?? 0;

                    foreach (var trx in fromTransactions.OrderBy(p => p.RelatedTransactionId))
                    {
                        var toTrx = toTransactions.FirstOrDefault(p => p.Product_Id == trx.Product_Id && p.IsDeleted != true && p.SysK == SysK);
                        if (toTrx != null && trx.RelatedTransactionId == null)
                        {

                            toTrx.Quantity += trx.Quantity;
                            toTrx.TotalBeforeDiscont += trx.TotalBeforeDiscont;
                            toTrx.DiscountPercent = (toTrx.DiscountPercent + trx.DiscountPercent) / 2;
                            toTrx.DiscountValue += trx.DiscountValue;
                            toTrx.TotalPrice += trx.TotalPrice;
                            toTrx.TotalCost += trx.TotalCost;
                            toTrx.QuantityToPrint += trx.QuantityToPrint;
                            toTrx.QuantityPrinted += trx.QuantityPrinted;
                            toTrx.KitchenPrinded = true;
                            trx.IsDeleted = true;
                            trx.LastModifiedDate = DateTime.Now;

                            if (!string.IsNullOrWhiteSpace(trx.Notes))
                            {
                                if (string.IsNullOrWhiteSpace(toTrx.Notes))
                                    toTrx.Notes = trx.Notes;
                                else
                                    toTrx.Notes += " | " + trx.Notes;
                            }
                            serverChangesList.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_sale_bill_transactions",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });

                            serverChangesList.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_sale_bill_transactions",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", toTrx.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });

                            // كل إضافات الصنف القديم
                            var oldAdds = Db.tbl_sale_bill_transactions
                                .Where(x =>
                                    x.RelatedTransactionId == trx.Id &&
                                    x.IsDeleted != true &&
                                    x.SysK == SysK)
                                .ToList();

                            // كل إضافات الصنف الجديد
                            var newAdds = Db.tbl_sale_bill_transactions
                                .Where(x =>
                                    x.RelatedTransactionId == toTrx.Id &&
                                    x.IsDeleted != true &&
                                    x.SysK == SysK)
                                .ToList();

                            foreach (var oldAdd in oldAdds)
                            {
                                var matchedAdd = newAdds.FirstOrDefault(x =>
                                    x.Product_Id == oldAdd.Product_Id &&
                                    x.ComponentId == oldAdd.ComponentId);

                                if (matchedAdd != null)
                                {
                                    matchedAdd.Quantity += oldAdd.Quantity;

                                    matchedAdd.TotalBeforeDiscont += oldAdd.TotalBeforeDiscont;
                                    matchedAdd.DiscountValue += oldAdd.DiscountValue;
                                    matchedAdd.TotalPrice += oldAdd.TotalPrice;
                                    matchedAdd.TotalCost += oldAdd.TotalCost;
                                    matchedAdd.QuantityToPrint += oldAdd.QuantityToPrint;
                                    matchedAdd.QuantityPrinted += oldAdd.QuantityPrinted;

                                    oldAdd.IsDeleted = true;
                                    oldAdd.LastModifiedDate = DateTime.Now;

                                    serverChangesList.Add(new ServerChangeDTO
                                    {
                                        connectionStr = Uow.CS,
                                        action = ServerAction.Update,
                                        tableName = "tbl_sale_bill_transactions",
                                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", matchedAdd.Id) },
                                        machineId = Uow.MachineId,
                                        synchronization = Uow.sync,
                                        pos = Uow.pos,
                                        SysK = Uow.SysK
                                    });

                                    serverChangesList.Add(new ServerChangeDTO
                                    {
                                        connectionStr = Uow.CS,
                                        action = ServerAction.Update,
                                        tableName = "tbl_sale_bill_transactions",
                                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", oldAdd.Id) },
                                        machineId = Uow.MachineId,
                                        synchronization = Uow.sync,
                                        pos = Uow.pos,
                                        SysK = Uow.SysK
                                    });
                                }
                                else
                                {
                                    oldAdd.sale_bill_Id = toBillId;
                                    oldAdd.RelatedTransactionId = toTrx.Id;
                                    oldAdd.LastModifiedDate = DateTime.Now;

                                    serverChangesList.Add(new ServerChangeDTO
                                    {
                                        connectionStr = Uow.CS,
                                        action = ServerAction.Update,
                                        tableName = "tbl_sale_bill_transactions",
                                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", oldAdd.Id) },
                                        machineId = Uow.MachineId,
                                        synchronization = Uow.sync,
                                        pos = Uow.pos,
                                        SysK = Uow.SysK
                                    });
                                }
                            }
                        }
                        else
                        {
                            trx.sale_bill_Id = toBillId;
                            trx.No = ++maxTransactionNo;
                            trx.LastModifiedDate = DateTime.Now;

                            serverChangesList.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_sale_bill_transactions",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });
                        }
                    }

                    #endregion

                    #region Bills Totals Merge
                    toBill.PersonsCount += fromBill.PersonsCount;
                    toBill.DiscountValue = (toBill.DiscountValue ?? 0) + (fromBill.DiscountValue ?? 0);
                    toBill.DiscountPercent = ((toBill.DiscountPercent ?? 0) + (fromBill.DiscountPercent ?? 0)) / 2;
                    toBill.Total = (toBill.Total ?? 0) + (fromBill.Total ?? 0);
                    toBill.TotalAfterDiscount = (toBill.TotalAfterDiscount ?? 0) + (fromBill.TotalAfterDiscount ?? 0);
                    toBill.FinalValue = (toBill.FinalValue ?? 0) + (fromBill.FinalValue ?? 0);
                    toBill.Service = (toBill.Service ?? 0) + (fromBill.Service ?? 0);
                    toBill.ChargingCost = (toBill.ChargingCost ?? 0) + (fromBill.ChargingCost ?? 0);
                    toBill.Paid += fromBill.Paid;
                    toBill.Rest += fromBill.Rest;
                    toBill.CashPaid = (toBill.CashPaid ?? 0) + (fromBill.CashPaid ?? 0);
                    toBill.VisaPaid = (toBill.VisaPaid ?? 0) + (fromBill.VisaPaid ?? 0);
                    toBill.RestPaid = (toBill.RestPaid ?? 0) + (fromBill.RestPaid ?? 0);
                    toBill.TotalAfterService = (toBill.TotalAfterService ?? 0) + (fromBill.TotalAfterService ?? 0);
                    toBill.TotalAfterVat = (toBill.TotalAfterVat ?? 0) + (fromBill.TotalAfterVat ?? 0);
                    toBill.VatPercent = ((toBill.VatPercent ?? 0) + (fromBill.VatPercent ?? 0)) / 2;
                    toBill.VatValue = (toBill.VatValue ?? 0) + (fromBill.VatValue ?? 0);
                    toBill.paymentTypeId = toBill.VisaPaid > 0 ? 2 : 1;
                    toBill.LastModifiedDate = DateTime.Now;

                    // Soft delete the fromBill
                    fromBill.IsDeleted = true;
                    fromBill.IsPermanentlyDeleted = true;
                    fromBill.LastModifiedDate = DateTime.Now;

                    serverChangesList.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", toBill.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    serverChangesList.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                       
                        action = ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", fromBill.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    #endregion

                    Db.SaveChanges();

                    tr.Commit();

                    // تنفيذ كل ServerChanges بعد Commit
                    foreach (var sc in serverChangesList)
                    {
                        ServerChanges.SaveServerChanges(sc);
                    }
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
            return toBill;
        }
    }
}

