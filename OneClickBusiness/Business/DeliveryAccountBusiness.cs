using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickBusiness.Helpers;
using OneClickData.Extentions;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using OneClickData.Models;
using OneClickBusiness.VM;
using System.Data.Entity;
using OneClickData;
using System.Data;
using System.Linq;
using System;

namespace OneClickBusiness.Business
{
    public class DeliveryAccountBusiness : BaseService
    {
        Functions f;
        List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

        public DeliveryAccountBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        private int GetNextBoxInOutNo()
        {
            return (Db.tbl_box_inout
                .Where(x => x.SysK == SysK)
                .Max(x => (int?)x.No) ?? 0) + 1;
        }

        public async Task<PagedResponse<DeliveryAccountsVM, DeliveryAccountsSummaryVM>> GetDeliveryAccountsAsync(
         PaginationDTO dto,
         DeliveryAccountsSM sm,
         SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new DeliveryAccountsSM();

            sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
            sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);

            if (string.IsNullOrEmpty(sm.DeliveryId))
            {
                return PagedResponse<DeliveryAccountsVM, DeliveryAccountsSummaryVM>.Create(null, dto.Page, dto.PageSize, 0, null);
            }

            var query = Db.tbl_SaleBills
                .AsNoTracking()
                .Where(u => u.IsDeleted != true && u.SysK == SysK &&
                            u.DeliveryManId == sm.DeliveryId &&
                            u.is_refund == false);

            if (sm.FromDate != null)
                query = query.Where(p => p.Date >= sm.FromDate);

            if (sm.ToDate != null)
                query = query.Where(p => p.Date <= sm.ToDate);

            if (!string.IsNullOrWhiteSpace(sm.SessionId))
                query = query.Where(x => x.Session_Id == sm.SessionId);

            if (sm.BranchId != null && sm.BranchId > 0)
                query = query.Where(s => s.BranchId == sm.BranchId);

            // الإجماليات
            var aggregates = await query
                .Select(p => new
                {
                    FinalValue = (decimal?)p.FinalValue ?? 0,
                    ChargingCost = (decimal?)p.ChargingCost ?? 0,
                    IsCollected = p.CollectedFromDeliver == true
                })
                .ToListAsync();

            decimal total = aggregates.Sum(x => x.FinalValue);
            decimal deliveryTotal = aggregates.Sum(x => x.ChargingCost);
            decimal collected = aggregates.Where(x => x.IsCollected).Sum(x => x.FinalValue);
            decimal unCollected = total - collected;

            var totalCounts = await query.CountAsync();

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("Count", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Count", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("ClientName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.Client_Name)
                        : query.OrderByDescending(p => p.Client_Name);
                }
                else if (sortingDto.ColumnName.Equals("DeliveryName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_deliverymen.de_name)
                        : query.OrderByDescending(p => p.tbl_deliverymen.de_name);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderBy(p => p.Count);
            }

            var rawData = await query
                .Include(p => p.tbl_deliverymen)
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            var allBox = await Db.tbl_box_inout
                .Where(p => p.IsDeleted != true && p.Side.Contains("فاتورة رقم"))
                .Select(p => p.Side)
                .ToListAsync();

            int startNo = ((dto.Page - 1) * dto.PageSize) + 1;

            var data = rawData.Select((p, index) => new DeliveryAccountsVM
            {
                Id = p.Id,
                No = startNo + index,
                Count = p.Count,
                Date = p.Date.ToString("yyyy-MM-dd"),
                BillTime = p.Date.ToString("hh:mm tt"),
                ClientName = p.Client_Name,
                ClientAddress = p.Client_Address,
                DeliveryName = p.tbl_deliverymen != null ? p.tbl_deliverymen.de_name : "",
                FinalValue = Math.Round(p.FinalValue ?? 0, 2),
                ChargingCost = p.ChargingCost,
                CashPaid = Math.Round(p.CashPaid ?? 0, 2),
                VisaPaid = Math.Round(p.VisaPaid ?? 0, 2),
                BillWithoutDelivery = Math.Round(((p.FinalValue ?? 0) - (p.ChargingCost ?? 0)), 2),
                CollectedFromDeliver = p.CollectedFromDeliver ?? false,
                DeliveryCostTaken = allBox.Any(s => (p.tbl_deliverymen != null && s.Contains(p.tbl_deliverymen.de_name)) && s.Contains("فاتورة رقم " + p.Count))
            }).ToList();

            var summary = new DeliveryAccountsSummaryVM
            {
                BillTotals = total.removeZeros().ToString(),
                TotalWithoutDelivery = (total - deliveryTotal).removeZeros().ToString(),
                Collected = collected.removeZeros().ToString(),
                UnCollected = unCollected.removeZeros().ToString(),
                DeliveryTotals = deliveryTotal.removeZeros().ToString(),
                RowCount = totalCounts.ToString(),
            };

            return PagedResponse<DeliveryAccountsVM, DeliveryAccountsSummaryVM>
                .Create(data, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public async Task<bool> CollectSelectedBill(string id, bool IsDeliveryTakeCost)
        {
            using (var tr = Db.Database.BeginTransaction())  // 🌟 استخدام Transaction داخل القوسين
            {
                try
                {
                    var bill = Db.tbl_SaleBills.FirstOrDefault(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);
                    if (bill != null && bill.IsDone == true)
                    {
                        bill.CollectedFromDeliver = true;
                        bill.LastModifiedDate = DateTime.Now;
                        bill.LastActionUserId = UserId;
                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_SaleBills",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK

                        });
                        if (IsDeliveryTakeCost)
                        {
                            DelielveryTakeCost(bill.ChargingCost ?? 0, bill.Count.ToString(), bill.tbl_deliverymen.de_name, false, bill.Session_Id);
                        }

                        await Db.SaveChangesAsync();
                        tr.Commit();

                        foreach (var sc in serverChangeDTOs)
                            ServerChanges.SaveServerChanges(sc);
                        return true;
                    }
                    return false;

                }
                catch
                {
                    tr.Rollback();
                    return false;
                }
            }
        }

        public async Task<bool> CollectAllBills(string deliveryId, bool IsDeliveryTakeCost)
        {
            using (var tr = Db.Database.BeginTransaction())  // 🌟 استخدام Transaction داخل القوسين
            {
                try
                {
                    var bills = Db.tbl_SaleBills.Where(p => p.DeliveryManId == deliveryId && p.IsDone == true && p.IsDeleted != true && p.CollectedFromDeliver != true && p.SysK == SysK);

                    foreach (var bill in bills)
                    {
                        bill.CollectedFromDeliver = true;
                        bill.LastModifiedDate = DateTime.Now;
                        bill.LastActionUserId = UserId;
                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_SaleBills",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK

                        });
                        if (IsDeliveryTakeCost)
                            DelielveryTakeCost(bill.ChargingCost ?? 0, bill.Count.ToString(), bill.tbl_deliverymen.de_name, false, bill.Session_Id);

                    }
                    await Db.SaveChangesAsync();
                    tr.Commit();

                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    return false;
                }
            }
        }

        public async Task<bool> CancelBillsCollection(string billId)
        {
            if (f.IsAdmin(UserId, SysK) != true)
                throw new BadRequestException(Messages.OnlyAdminCanCancelCollection);

            using (var tr = Db.Database.BeginTransaction())  // 🌟 استخدام Transaction داخل القوسين
            {
                try
                {
                    var bill = Db.tbl_SaleBills.FirstOrDefault(p => p.Id == billId && p.IsDeleted != true && p.CollectedFromDeliver == true && p.SysK == SysK);
                    if (bill != null)
                    {
                        bill.CollectedFromDeliver = false;
                        bill.LastModifiedDate = DateTime.Now;
                        bill.LastActionUserId = UserId;

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_SaleBills",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK

                        });

                        DelielveryTakeCost(bill.ChargingCost ?? 0, bill.Count.ToString(), bill.tbl_deliverymen.de_name, true, bill.Session_Id);
                        await Db.SaveChangesAsync();
                        tr.Commit();

                        foreach (var sc in serverChangeDTOs)
                            ServerChanges.SaveServerChanges(sc);

                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
                catch
                {
                    tr.Rollback();
                    return false;
                }
            }
        }
        
        private void DelielveryTakeCost(decimal deliveryCost, string billNo, string deliveryName, bool isDelete, string sessionId)
        {
            var InOut = Db.tbl_box_inout.FirstOrDefault(p => p.SysK == SysK && p.IsDeleted != true && p.Side.Contains("قيمة توصيل فاتورة") && p.Side.Contains(billNo));
            if (isDelete)
            {
                if (InOut != null)
                {
                    InOut.LastModifiedDate = DateTime.Now;
                    InOut.LastActionUserId = UserId;
                    InOut.IsDeleted = true;
                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_box_inout",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", InOut.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK

                    });
                }
            }

            else
            {
                if (InOut == null)
                {
                    InOut = new tbl_box_inout
                    {
                        Id = Guid.NewGuid().ToString(),
                        SysK = SysK,
                        No = GetNextBoxInOutNo(),
                        Session_Id = sessionId,
                        Date = DateTime.Now,
                        Side = $"سحب قيمة توصيل فاتورة رقم {billNo} للطيار {deliveryName}",
                        Value = deliveryCost,
                        Is_In = false,
                        SafeTrxID = null,
                        IsDeleted = false,
                        CreatedUserId = UserId,
                        CreatedDate = DateTime.Now,
                    };
                    Db.tbl_box_inout.Add(InOut);
                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Insert,
                        tableName = "tbl_box_inout",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", InOut.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK

                    });
                }
                else
                {
                    InOut.Side = $"صرف قيمة توصيل فاتورة رقم {billNo} لعامل التوصيل {deliveryName}";
                    InOut.Value = deliveryCost;
                    InOut.LastModifiedDate = DateTime.Now;
                    InOut.LastActionUserId = UserId;
                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_box_inout",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", InOut.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK

                    });
                }

            }
        }
        
    }
}