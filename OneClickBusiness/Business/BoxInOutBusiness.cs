using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using System.Collections.Generic;
using OneClickBusiness.Resources;
using OneClickBusiness.Helpers;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using OneClickBusiness.DTOS;
using OneClickBusiness.Base;
using OneClickBusiness.Sync;
using OneClickBusiness.VM;
using OneClickData.Models;
using System.Data.Entity;
using System.Threading;
using OneClickData;
using System.Data;
using System.Linq;
using System;

namespace OneClickBusiness.Business
{
    public class BoxInOutBusiness : BaseService
    {
        SessionBusiness sessionBusiness;
        Functions f;
        List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

        public BoxInOutBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            sessionBusiness = new SessionBusiness(uow);
        }

        public async Task<int> GetNoAsync()
        {
            var maxNo = await Db.tbl_box_inout
                               .Where(x => x.SysK == SysK)
                               .MaxAsync(x => (int?)x.No);

            return (maxNo ?? 0) + 1;
        }

        public async Task<PagedResponse<BoxInOutVM>> GetBoxInOut(PaginationDTO dto, BoxInOuSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.tbl_box_inout
                .Where(x => x.IsDeleted != true && x.SysK == SysK);

            if (sm != null)
            {
                if (sm.FromNum.HasValue)
                    query = query.Where(x => x.No >= sm.FromNum.Value);
                if (sm.ToNum.HasValue)
                    query = query.Where(x => x.No <= sm.ToNum.Value);
                if (sm.FromDate.HasValue)
                    query = query.Where(x => x.Date >= sm.FromDate.Value);
                if (sm.ToDate.HasValue)
                    query = query.Where(x => x.Date <= sm.ToDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(x => x.Side.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            IQueryable<tbl_box_inout> orderedQuery;
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                orderedQuery = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                orderedQuery = query.OrderByDescending(x => x.No);
            }

            var rawData = await orderedQuery
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            var data = rawData.Select(x => new BoxInOutVM
            {
                Id = x.Id,
                No = x.No,
                Side = x.Side,
                Value = x.Value,
                Date = x.Date.ToString("dd/MM/yyyy"),
                Time = x.Date.ToString("hh:mm tt"),
                Type = x.Is_In ? Messages.Deposit : Messages.Withdraw,
                SafeId = Db.tbl_MoneySafeTrxs
                            .Where(c => c.BoxInOutId == x.Id && c.IsDeleted != true && c.SysK == x.SysK)
                            .Select(f => f.SafeId)
                            .FirstOrDefault()
            }).ToList();

            return PagedResponse<BoxInOutVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<BoxInOutVM> GetBoxInOutById(string id)
        {
            var culture = Thread.CurrentThread.CurrentCulture;


            var p = await Db.tbl_box_inout
                .FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted != true && u.SysK == SysK);

            var obj = new BoxInOutVM
            {
                Id = p.Id,
                No = p.No,
                Value = p.Value,
                Side = p.Side,
                Date = p.Date.ToString("dd/MM/yyyy", culture),
                Time = p.Date.ToString("hh:mm tt", culture),
                Type = p.Is_In ? Messages.Deposit : Messages.Withdraw,
                SafeId = p.tbl_MoneySafeTrxs.Where(x => x.BoxInOutId == p.Id && x.IsDeleted != true && x.SysK == SysK).Select(x => x.SafeId).FirstOrDefault()
            };
            return obj;
        }

        public async Task<bool> AddBoxInOut(BoxInOutDTO dto)
        {
            var session = await Db.tbl_casher_sessions
                .FirstOrDefaultAsync(p =>
                    p.Branch_Id == Uow.BranchId &&
                    p.Casher_Id == Uow.UserId &&
                    p.Status == true &&
                    p.CacherMachineId == Uow.MachineId &&
                    p.SysK == SysK);

            if (session == null)
                throw new BadRequestException(Messages.OpenDrawerFirst);

            var result = await sessionBusiness.GetSessionTotalAsync(session.Id, SysK);
            decimal total = result.Balance;

            if (!dto.Is_In && dto.Value > total)
                throw new BadRequestException(Messages.DrawerAmountExceeded);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    // =============================
                    // 1. Create BoxInOut
                    // =============================
                    int no = await GetNoAsync();

                    var obj = new tbl_box_inout
                    {
                        Id = Guid.NewGuid().ToString(),
                        No = no,
                        Date = dto.Date,
                        Side = dto.Side,
                        Is_In = dto.Is_In,
                        Session_Id = session.Id,
                        Value = dto.Value,
                        SysK = SysK,
                        CreatedUserId = UserId,
                        CreatedDate = DateTime.Now,
                        IsDeleted = false,
                    };

                    Db.tbl_box_inout.Add(obj);

                    // =============================
                    // 2. Money Safe Transactions
                    // =============================

                    // حذف القديم (غالبًا مش هيبقى موجود في add لكن سيبناه للأمان)
                    var oldSafes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.IsDeleted != true && p.BoxInOutId == obj.Id && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var trx in oldSafes)
                    {
                        trx.IsDeleted = true;

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    #region Money Safe Transactions

                    // إضافة الجديد
                    if (dto.safes != null && dto.safes.Any())
                    {
                        int nextNo = (await Db.tbl_MoneySafeTrxs
                                        .Where(x => x.SysK == SysK)
                                        .MaxAsync(x => (int?)x.No) ?? 0) + 1;

                        foreach (var safe in dto.safes)
                        {
                            var safeTrx = new tbl_MoneySafeTrxs
                            {
                                Id = Guid.NewGuid().ToString(),
                                No = nextNo++,
                                CasherMachineId = Uow.MachineId,
                                ConstraintId = dto.Is_In ? "2" :"1",
                                SessionId = obj.Session_Id,
                                Date = obj.Date,
                                MoneyIn = dto.Is_In ? 0 : obj.Value,
                                MoneyOut = dto.Is_In ? obj.Value : 0,
                                SafeId = safe.SafeId,
                                IsDeleted = false,
                                InsertDate = DateTime.Now,
                                BoxInOutId = obj.Id,
                                UserId = UserId,
                                Notes = dto.Is_In
                                    ? $"إيداع خزنة رقم {obj.No}"
                                    : $"سحب من خزنة رقم {obj.No}",

                                SysK = SysK
                            };

                            Db.tbl_MoneySafeTrxs.Add(safeTrx);

                            obj.SafeTrxID = safeTrx.Id;

                            serverChangeDTOs.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_MoneySafeTrxs",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", safeTrx.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                    }

                    #endregion

                    // =============================
                    // 3. Save All (مرة واحدة)
                    // =============================
                    await Db.SaveChangesAsync();

                    // =============================
                    // 4. Commit
                    // =============================
                    tr.Commit();

                    // =============================
                    // 5. ServerChanges
                    // =============================
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Insert,
                        tableName = "tbl_box_inout",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    foreach (var change in serverChangeDTOs)
                    {
                        ServerChanges.SaveServerChanges(change);
                    }

                    // =============================
                    // 6. Log
                    // =============================
                    f.InsertIntoLog(
                        "tbl_box_inout",
                        "اضافة سحب/ايداع",
                        "اضافة",
                        "اضافة سحب/ايداع جديد برقم " + obj.No,
                        null,
                        null,
                        obj.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    return true;
                }
                catch(Exception ex)
                {
                    tr.Rollback();
                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        public async Task<bool> DeleteBoxInOutAsync(string id)
        {
            var obj = await Db.tbl_box_inout
                        .FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);

            if (obj == null)
                throw new BadRequestException(Messages.ItemNotFound);


            using (var tr = Db.Database.BeginTransaction()) // 🌟 Transaction داخل القوسين
            {
                try
                {
                    obj.IsPermanentlyDeleted = true;
                    obj.IsDeleted = true;
                    obj.LastModifiedDate = DateTime.Now;
                    obj.LastActionUserId = UserId;

                    await Db.SaveChangesAsync();

                    var oldSafes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.IsDeleted != true && p.BoxInOutId == obj.Id && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var trx in oldSafes)
                    {
                        trx.IsDeleted = true;

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    Uow.db.SaveChanges();
                    tr.Commit(); // 🌟 Commit بعد الحفظ

                    // ===== ServerChanges =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_box_inout",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id.ToString()) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };
                    ServerChanges.SaveServerChanges(serverChange);
                    foreach (var change in serverChangeDTOs)
                    {
                        ServerChanges.SaveServerChanges(change);
                    }
                    // ===== Insert Log =====
                    f.InsertIntoLog(
                        "tbl_box_inout",
                        "سجل القبض والصرف",
                        "حذف",
                        "حذف بيان القبض/الصرف رقم " + obj.No + "وقيمته هي " + obj.Value, null,
                        null,
                        obj.Id.ToString(),
                        UserId,
                        SessionId,
                        SysK
                    );

                    return true;
                }
                catch
                {
                    tr.Rollback(); // 🌟 Rollback عند الخطأ
                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        public ReportDTO GetBoxInOutReport(DateNumberSM sm, int langIndex)
        {
            sm = sm ?? new DateNumberSM();
            string where = $" AND tbl_box_inout.Sysk = '{SysK}' ";

            var list = Db.tbl_box_inout.Where(p => p.IsDeleted != true && p.SysK == SysK).Select(x => new
            {
                x.Date,
                x.No,
                x.Is_In,
                x.Value
            });

            if (sm.FromNum != null)
            {
                list = list.Where(p => p.No >= sm.FromNum);
                where = where + $" and No >= {sm.FromNum} ";
            }

            if (sm.ToNum != null)
            {
                list = list.Where(p => p.No <= sm.ToNum);
                where = where + $" and No <= {sm.ToNum} ";
            }

            if (sm.FromDate != null)
            {
                list = list.Where(p => p.Date >= sm.FromDate);

                where = where + $" and Date >= '{sm.FromDate.Value.ToString("yyyy/MM/dd")}' ";
            }

            if (sm.ToDate != null)
            {
                list = list.Where(p => p.Date <= sm.ToDate);
                where = where + $" and Date <= '{sm.ToDate.Value.ToString("yyyy/MM/dd")}'";
            }

            string query = $@"SELECT  No, Side, Value, Date, Is_In, CASE Is_In WHEN 'True' THEN N'مضاف الي الخزينة' WHEN 'False' THEN N'سحب من الخزينة' END AS status     
                              FROM   tbl_box_inout
                              where  (ISNULL(tbl_box_inout.IsDeleted,0) <> 1) {where} ORDER BY No desc";

            var parm = new Dictionary<string, object>();
            string input = (list.Where(p => p.Is_In == true).Sum(x => (decimal?)x.Value) ?? 0).ToString();
            string output = (list.Where(p => p.Is_In == false).Sum(x => (decimal?)x.Value) ?? 0).ToString();

            parm.Add("totalInput", input);
            parm.Add("totalOutput", output);

            string reportName = "Box_InOut_AR.rpt";
            string reportTitle = "تقرير سحب وايداع للخزينه";

            if (langIndex == 1)
            {
                reportName = "Box_InOut_EN.rpt";
                reportTitle = "Treasury Withdrawal / Deposit Report";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs=parm
            };
        }
    }
}