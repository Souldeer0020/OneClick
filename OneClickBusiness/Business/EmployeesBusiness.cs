using OneClickBusiness.Auto_Mapper;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.VM;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using OneClickData;
using System.Data.SqlClient;
using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Sync;
using OneClickBusiness.SearchModel;
using System.Data;
using OneClickBusiness.Resources;
using System.IO;
using System.Windows.Forms;
using OneClickBusiness.Helpers;

namespace OneClickBusiness.Business
{
    public class EmployeesBusiness : BaseService
    {
        Functions f;
        SessionBusiness sessionBusiness;
        StoreBusiness storeBusiness;
        MoneySafesBusiness moneyTrx = null;
        MoneySafeTransacionsBusiness moneyTrxBus = null;

        public EmployeesBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            sessionBusiness = new SessionBusiness(uow);
            storeBusiness = new StoreBusiness(uow);
            moneyTrx = new MoneySafesBusiness(uow);
            moneyTrxBus = new MoneySafeTransacionsBusiness(uow);
        }

        Functions d = new Functions();

        // ======================= سلف الموظفين =======================

        public async Task<PagedResponse<EmployeeAdvanceVM, EmployeeAdvanceSummary>> GetEmployeesAdvances(PaginationDTO dto, AdvanceSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new AdvanceSM();

            var query = Db.tbl_employee_advences.Where(a => (a.IsDeleted != true) && a.SysK == SysK);

            if (!string.IsNullOrEmpty(dto.Search))
                query = query?.Where(p => p.tbl_employees.EmpName.Contains(dto.Search) || p.No.ToString().Contains(dto.Search) || p.tbl_casher_sessions.No.ToString().Contains(dto.Search) || p.tbl_users.user_name.Contains(dto.Search));

            if (!string.IsNullOrEmpty(sm.EmployeeId))
                query = query.Where(p => p.EmployeeId == sm.EmployeeId);

            if (sm.FromDate != null)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                query = query.Where(p => p.Date >= sm.FromDate);
            }

            if (sm.ToDate != null)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                query = query.Where(p => p.Date <= sm.ToDate);
            }

            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                query = query.Where(p => p.BranchId == sm.BranchId.Value);
            }

            var totalCounts = await query.CountAsync();
            var final = await query.SumAsync(s => (decimal?)s.Value) ?? 0;

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("No", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("EmployeeName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_employees.EmpName)
                        : query.OrderByDescending(p => p.tbl_employees.EmpName);
                }
                else if (sortingDto.ColumnName.Equals("Date", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Date", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Value", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Value", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_branches.branch_name)
                        : query.OrderByDescending(p => p.tbl_branches.branch_name);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.No);
            }

            var projectedQuery = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(p => new EmployeeAdvanceVM
                {
                    Id = p.Id,
                    No = p.No,
                    EmployeeId = p.EmployeeId,
                    EmployeeName = p.tbl_employees.EmpName,
                    Date = p.Date,
                    Value = p.Value,
                    DueDate = p.DueDate,
                    Notes = p.Notes,
                    UserName = p.tbl_users.user_name,
                    BranchName = p.tbl_branches.branch_name,
                    SessionNo = p.tbl_casher_sessions.No,
                    SafeId = p.tbl_MoneySafeTrxs.Where(x => x.EmpAdvencesId == p.Id && x.IsDeleted != true && x.SysK == SysK).Select(x => x.SafeId).FirstOrDefault(),
                    BranchId = p.BranchId
                }).ToListAsync();

            var summary = new EmployeeAdvanceSummary
            {
                Final = final
            };

            return PagedResponse<EmployeeAdvanceVM, EmployeeAdvanceSummary>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public async Task<int> GetEmployeeAdvanceNoAsync()
        {
            return (await Db.tbl_employee_advences
                            .Where(x => x.SysK == SysK)
                            .Select(x => (int?)x.No)
                            .MaxAsync() ?? 0) + 1;
        }

        public async Task<EmployeeAdvanceVM> GetEmployeeAdvanceByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentNullException(nameof(id), Messages.ItemMustBeSelectedFirst);

            var entity = await Db.tbl_employee_advences
                .FirstOrDefaultAsync(a => a.Id == id &&
                                        (a.IsDeleted != true) &&
                                        a.SysK == SysK);

            if (entity == null)
                throw new Exception(Messages.AdvanceStatementNotFound);

            var safeId = entity.tbl_MoneySafeTrxs.Where(x => x.EmpAdvencesId == id && x.IsDeleted != true && x.SysK == SysK).Select(x => x.SafeId).FirstOrDefault();

            return new EmployeeAdvanceVM
            {
                Id = entity.Id,
                No = entity.No,
                Value = entity.Value,
                Date = entity.Date,
                DueDate = entity.DueDate,
                Notes = entity.Notes ?? "",
                EmployeeName = entity.tbl_employees?.EmpName ?? "",
                EmployeeId = entity.EmployeeId,
                UserName = entity.tbl_users?.user_name ?? "",
                SessionNo = entity.tbl_casher_sessions?.No,
                SafeId = safeId,
                BranchId = entity.BranchId
            };
        }

        public async Task AddEditEmployeeAdvanceAsync(EmployeeAdvanceDTO dto)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_employee_advences entity;
                    bool isEdit = !string.IsNullOrEmpty(dto.Id);

                    if (isEdit)
                    {
                        // تعديل
                        entity = await Db.tbl_employee_advences.FirstOrDefaultAsync(p => p.Id == dto.Id && p.SysK == SysK && p.IsDeleted != true);
                        if (entity == null) throw new Exception(Messages.AdvanceStatementNotFound);

                        entity.EmployeeId = dto.EmployeeId;
                        entity.Value = dto.Value;
                        entity.BranchId = dto.BranchId;
                        entity.Notes = dto.Notes;
                        entity.Date = dto.Date;
                        entity.DueDate = dto.DueDate;
                        entity.SessionId = dto.SessionId;
                        entity.LastActionUserId = dto.UserId;
                        entity.LastModifiedDate = DateTime.Now;

                        // ServerChange
                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_employee_advences",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", entity.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }
                    else
                    {
                        // اضافة جديدة
                        entity = new tbl_employee_advences
                        {
                            Id = Guid.NewGuid().ToString(),
                            SysK = SysK,
                            No = await GetEmployeeAdvanceNoAsync(),
                            EmployeeId = dto.EmployeeId,
                            Value = dto.Value,
                            BranchId = dto.BranchId,
                            Notes = dto.Notes,
                            Date = dto.Date,
                            DueDate = dto.DueDate,
                            UserId = dto.UserId,
                            IsDeleted = false,
                            SessionId = dto.SessionId,
                            CreatedUserId = dto.UserId,
                            CreatedDate = DateTime.Now
                        };
                        Db.tbl_employee_advences.Add(entity);

                        // ServerChange
                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_employee_advences",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", entity.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    await Db.SaveChangesAsync();

                    #region Money Safe Transactions

                    // حذف معاملات الخزينة القديمة
                    var oldSafes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.IsDeleted != true && p.EmpAdvencesId == entity.Id && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var trx in oldSafes)
                    {
                        await moneyTrxBus.DeleteAsync(trx.Id);

                        ServerChanges.SaveServerChanges(new ServerChangeDTO()
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", trx.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // إضافة معاملات خزينة جديدة
                    if (dto.safes != null && dto.safes.Count > 0)
                    {
                        int nextNo = (await Db.tbl_MoneySafeTrxs
                                        .Where(x => x.SysK == SysK)
                                        .MaxAsync(x => (int?)x.No) ?? 0) + 1;

                        foreach (var safe in dto.safes)
                        {
                            if (dto.Value > 0)
                            {
                                var safeTrx = new tbl_MoneySafeTrxs()
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    No = nextNo++,
                                    ConstraintId = "2",
                                    MoneyIn = 0,
                                    MoneyOut = dto.Value,
                                    EmpAdvencesId = entity.Id,
                                    CasherMachineId = MachineId,
                                    Date = dto.Date,
                                    Notes = $"تسجيل سلفة رقم {entity.No} من الخزينة مباشرة",
                                    SafeId = safe.SafeId,
                                    SessionId = entity.SessionId,
                                    UserId = dto.UserId,
                                    InsertDate = DateTime.Now,
                                    IsDeleted = false,
                                    SysK = SysK
                                };

                                Db.tbl_MoneySafeTrxs.Add(safeTrx);

                                ServerChanges.SaveServerChanges(new ServerChangeDTO()
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Insert,
                                    tableName = "tbl_MoneySafeTrxs",
                                    keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", safeTrx.Id) },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK
                                });
                            }
                        }

                        await Db.SaveChangesAsync();
                    }

                    #endregion

                    // Commit
                    transaction.Commit();

                    // Insert Log بعد Commit
                    d.InsertIntoLog(
                        "tbl_employee_advences",
                        "سلفة الموظفين",
                        isEdit ? "تعديل" : "اضافة",
                        isEdit
                            ? $"تم تعديل بيان السلفة رقم {entity.No} بقيمة {entity.Value}"
                            : $"تم اضافة سلفة جديدة رقم {entity.No} بقيمة {entity.Value}",
                        null,
                        null,
                        entity.Id,
                        UserId,
                        dto.SessionId,
                        SysK
                    );

                    // تنفيذ ServerChanges بعد Commit
                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public async Task DeleteEmployeeAdvanceAsync(string advanceId)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var advance = await Db.tbl_employee_advences.SingleOrDefaultAsync(p => p.Id == advanceId && p.SysK == SysK && p.IsDeleted != true);

                    if (advance == null)
                        throw new NotFoundException(Messages.AdvanceStatementNotFound);

                    // 1️⃣ حذف السلفة
                    advance.IsDeleted = true;
                    advance.LastActionUserId = UserId;
                    advance.LastModifiedDate = DateTime.Now;

                    // ServerChange
                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_employee_advences",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", advance.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    await Db.SaveChangesAsync();

                    #region Delete MoneySafeTrxs

                    var safes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.EmpAdvencesId == advance.Id && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var safe in safes)
                    {
                        await moneyTrxBus.DeleteAsync(safe.Id);

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", safe.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    #endregion

                    // 2️⃣ Commit
                    transaction.Commit();

                    // 3️⃣ Insert Log بعد Commit
                    d.InsertIntoLog(
                        "tbl_employee_advences",
                        "سجل السلف",
                        "حذف",
                        $"تم حذف بيان سلفة بقيمة {advance.Value}",
                        null,
                        null,
                        advance.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    // 4️⃣ تنفيذ ServerChanges بعد Commit
                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public ReportDTO GetEmployeeAdvancesReport(DateTime? fromDate, DateTime? toDate, string employeeId, int langIndex)
        {
            string where = "";

            if (fromDate != null)
            {
                fromDate = DateFilterHelper.NormalizeFrom(fromDate);

                where += $" AND tbl_employee_advences.Date >= '{fromDate.Value:yyyy/MM/dd}'";
            }

            if (toDate != null)
            {
                toDate = DateFilterHelper.NormalizeTo(toDate);
                where += $" AND tbl_employee_advences.Date <= '{toDate.Value:yyyy/MM/dd}'";
            }

            if (!string.IsNullOrEmpty(employeeId))
                where += $" AND tbl_employee_advences.EmployeeId = N'{employeeId}'";
            string sqlCulture = langIndex == 1 ? "en-US" : "ar-EG";
            string query = $@"
                          SELECT 
                              tbl_employees.EmpName,
                              tbl_employee_advences.Value,
                              FORMAT(tbl_employee_advences.DueDate, 'yyyy/MM/dd') AS DueDate,
                              tbl_employee_advences.IsDeleted,
                              tbl_users.user_name,
                              tbl_branches.branch_name,
                              tbl_employee_advences.Notes,
                              FORMAT(tbl_employee_advences.Date, 'yyyy/MM/dd hh:mm tt','{sqlCulture}') AS [Date]
                          FROM tbl_employee_advences
                          INNER JOIN tbl_employees
                              ON tbl_employee_advences.EmployeeId = tbl_employees.ID
                              AND tbl_employee_advences.SysK = tbl_employees.SysK
                          INNER JOIN tbl_branches
                              ON tbl_employee_advences.BranchId = tbl_branches.Id
                              AND tbl_employees.BranchID = tbl_branches.Id
                              AND tbl_employee_advences.SysK = tbl_branches.SysK
                              AND tbl_employees.SysK = tbl_branches.SysK
                          INNER JOIN tbl_users
                              ON tbl_employee_advences.UserId = tbl_users.Id
                              AND tbl_branches.Id = tbl_users.branch_id
                              AND tbl_employee_advences.SysK = tbl_users.SysK
                              AND tbl_branches.SysK = tbl_users.SysK
                          WHERE tbl_employee_advences.IsDeleted <> 1  AND tbl_employee_advences.SysK = '{SysK}' {where}";

            string reportName = "EmployeeAdvences_AR.rpt";
            string reportTitle = "تقرير السلف";

            if (langIndex == 1)
            {
                reportName = "EmployeeAdvences_EN.rpt";
                reportTitle = "Employee Advences Report";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle
            };
        }

        public async Task<PagedResponse<EmpAttendancesVM>> GetAttendances(PaginationDTO dto, AttendanceSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new AttendanceSM();

            string query = $@"SELECT 
       a.Id,
       a.No,
       a.EmployeeId,
       a.IsLeaveInNextDay,
       e.EmpName,
       a.Date,
       CASE WHEN a.AttendTime IS NULL THEN '' ELSE FORMAT(CAST(a.AttendTime AS datetime), 'hh:mm tt') END AS AttendTime,
       CASE WHEN a.LeaveTime IS NULL THEN '' ELSE FORMAT(CAST(a.LeaveTime AS datetime), 'hh:mm tt') END AS LeaveTime,
       u.user_name,
       b.branch_name
    FROM tbl_attendance AS a
    INNER JOIN tbl_employees AS e ON a.EmployeeId = e.Id AND a.SysK = e.SysK
    INNER JOIN tbl_branches AS b ON a.BranchId = b.Id AND a.SysK = b.SysK
    INNER JOIN tbl_users AS u ON a.UserId = u.Id AND a.SysK = u.SysK
    WHERE ISNULL(a.IsDeleted, 0) <> 1 AND a.SysK = '{SysK}' ";

            #region Filter

            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                query += $" AND a.BranchId = '{sm.BranchId.Value}' ";
            }

            if (!string.IsNullOrEmpty(dto.Search))
                query += $" AND ( e.EmpName LIKE N'%{dto.Search}%' OR u.user_name LIKE N'%{dto.Search}%') ";

            if (sm.FromDate != null)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                string from = sm.FromDate.Value.ToString("yyyy-MM-dd");
                query += $" AND a.Date >= '{from}' ";
            }

            if (sm.ToDate != null)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                string to = sm.ToDate.Value.ToString("yyyy-MM-dd");
                query += $" AND a.Date <= '{to}' ";
            }

            if (!string.IsNullOrEmpty(sm.EmployeeId))
                query += $" AND a.EmployeeId = '{sm.EmployeeId}' ";

            #endregion

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            string orderBy = " ORDER BY a.No DESC ";
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                string dir = sortingDto.Dir ? "ASC" : "DESC";
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY a.No {dir} ";
                else if (sortingDto.ColumnName.Equals("EmployeesName", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY e.EmpName {dir} ";
                else if (sortingDto.ColumnName.Equals("Date", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY a.Date {dir} ";
                else if (sortingDto.ColumnName.Equals("AttendTime", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY a.AttendTime {dir} ";
                else if (sortingDto.ColumnName.Equals("LeaveTime", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY a.LeaveTime {dir} ";
                else if (sortingDto.ColumnName.Equals("UserName", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY u.user_name {dir} ";
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY b.branch_name {dir} ";
            }

            query += orderBy;

            DataTable ddb = f.GetDataTable(query);

            var totalCounts = ddb.Rows.Count;

            var projectedQuery = ddb
                .AsEnumerable()
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(item => new EmpAttendancesVM
                {
                    Id = item["Id"].ToString(),
                    No = Convert.ToInt32(item["No"]),
                    EmployeesName = item["EmpName"].ToString(),
                    EmployeeId = item["EmployeeId"].ToString(),
                    IsLeaveInNextDay = item["IsLeaveInNextDay"].ToNullableBool(),
                    Date = string.IsNullOrEmpty(item["Date"]?.ToString()) ? (DateTime?)null : Convert.ToDateTime(item["Date"]),
                    AttendTime = item["AttendTime"]?.ToString(),
                    LeaveTime = item["LeaveTime"]?.ToString(),
                    UserName = item["user_name"].ToString(),
                    BranchName = item["branch_name"].ToString(),
                }).ToList();

            return PagedResponse<EmpAttendancesVM>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<int> GetEmployeeAttendanceNoAsync()
        {
            return (await Db.tbl_attendance
                            .Where(x => x.SysK == SysK)
                            .Select(x => (int?)x.No)
                            .MaxAsync() ?? 0) + 1;
        }

        public Task<EmpAttendancesVM> GetEmployeeAttendanceByIdAsync(string id)
        {
            string query = @"SELECT 
                   a.Id,
                   a.No,
                   a.EmployeeId,
                   a.IsLeaveInNextDay,
                   e.EmpName,
                   a.Date,
                   CASE WHEN a.AttendTime IS NULL THEN '' ELSE FORMAT(CAST(a.AttendTime AS datetime), 'hh:mm tt') END AS AttendTime,
                   CASE WHEN a.LeaveTime IS NULL THEN '' ELSE FORMAT(CAST(a.LeaveTime AS datetime), 'hh:mm tt') END AS LeaveTime,
                   u.user_name,
                   b.branch_name,
                   a.BranchId

                   FROM tbl_attendance AS a
                   INNER JOIN tbl_employees AS e ON a.EmployeeId = e.Id And a.SysK = e.SysK
                   INNER JOIN tbl_branches AS b ON a.BranchId = b.Id And a.SysK = b.SysK
                   INNER JOIN tbl_users AS u ON a.UserId = u.Id And a.SysK = u.SysK
                   WHERE ISNULL(a.IsDeleted,0) <> 1 
                   AND a.SysK = @SysK
                   AND a.Id = @Id";

            var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@SysK", SysK),
                    new SqlParameter("@Id", id)
                };

            DataTable ddb = f.GetDataTable(query, parameters);

            if (ddb.Rows.Count == 0)
                return Task.FromResult<EmpAttendancesVM>(null);

            var item = ddb.Rows[0];

            return Task.FromResult(new EmpAttendancesVM
            {
                Id = item["Id"].ToString(),
                No = Convert.ToInt32(item["No"]),
                EmployeesName = item["EmpName"].ToString(),
                EmployeeId = item["EmployeeId"].ToString(),
                Date = string.IsNullOrEmpty(item["Date"]?.ToString()) ? (DateTime?)null : Convert.ToDateTime(item["Date"]),
                AttendTime = item["AttendTime"]?.ToString(),
                LeaveTime = item["LeaveTime"]?.ToString(),
                IsLeaveInNextDay = item["IsLeaveInNextDay"] != DBNull.Value && Convert.ToBoolean(item["IsLeaveInNextDay"]),
                UserName = item["user_name"].ToString(),
                BranchName = item["branch_name"].ToString(),
                BranchId = Convert.ToInt32(item["BranchId"]),
            });
        }

        public async Task<tbl_attendance> AddEditAttendanceAsync(string id, AttendanceDTO dto)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_attendance entity;
                    bool isEdit = !string.IsNullOrEmpty(id);

                    if (isEdit)
                    {
                        entity = await Db.tbl_attendance.FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);
                        if (entity == null) return null; // بدل false
                    }
                    else
                    {
                        entity = new tbl_attendance
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = await GetEmployeeAttendanceNoAsync(),
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            BranchId = dto.BranchId,
                            UserId = UserId,
                            IsDeleted = false,
                            SysK = SysK
                        };
                        Db.tbl_attendance.Add(entity);
                    }

                    entity.EmployeeId = dto.EmployeeId;
                    entity.Date = dto.Date;
                    entity.AttendTime = dto.AttendTime;
                    entity.LeaveTime = dto.LeaveTime;
                    entity.IsLeaveInNextDay = dto.IsLeaveInNextDay;
                    entity.LastModifiedDate = DateTime.Now;
                    entity.LastActionUserId = UserId;

                    var serverChanges = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        tableName = "tbl_attendance",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", entity.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    f.InsertIntoLog(
                        "tbl_attendance",
                        "شاشة الحضور",
                        isEdit ? "تعديل" : "إضافة",
                        $"تم {(isEdit ? "تعديل" : "إضافة")} بيان الحضور رقم {entity.No}",
                        null,
                        null,
                        entity.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    ServerChanges.SaveServerChanges(serverChanges);

                    return entity; // بدل true
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteAttendanceAsync(string id)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var entity = await Db.tbl_attendance.FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

                    if (entity == null)
                        return false;

                    entity.IsDeleted = true;
                    entity.LastActionUserId = UserId;
                    entity.LastModifiedDate = DateTime.Now;

                    var serverChanges = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_attendance",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", entity.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    f.InsertIntoLog(
                        "tbl_attendance",
                        "شاشة الحضور",
                        "حذف",
                        $"تم حذف بيان حضور رقم {entity.No}",
                        null,
                        null,
                        entity.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    ServerChanges.SaveServerChanges(serverChanges);

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public ReportDTO GetEmployeeAttendanceReport(
        DateTime? fromDate,
        DateTime? toDate,
        string employeeId,
        string userId,
        int langIndex)
        {
            string where = "";

            if (fromDate != null)
            {
                fromDate = DateFilterHelper.NormalizeFrom(fromDate);
                where += $" AND dbo.tbl_attendance.Date >= '{fromDate.Value:yyyy/MM/dd}'";
            }

            if (toDate != null)
            {
                toDate = DateFilterHelper.NormalizeTo(toDate);
                where += $" AND dbo.tbl_attendance.Date <= '{toDate.Value:yyyy/MM/dd}'";
            }

            if (!string.IsNullOrEmpty(employeeId))
                where += $" AND dbo.tbl_attendance.EmployeeId = N'{employeeId}'";

            if (!string.IsNullOrEmpty(userId))
                where += $" AND dbo.tbl_attendance.UserId = N'{userId}'";
            string sqlCulture = langIndex == 1 ? "en-US" : "ar-EG";
            string query = $@"
                              SELECT 
                                    tbl_employees.EmpName,
                                    CONVERT(VARCHAR(10), dbo.tbl_attendance.Date, 111) AS Date,
                                    CASE 
                                        WHEN tbl_attendance.AttendTime IS NULL THEN ''
                                        ELSE FORMAT(CAST(tbl_attendance.AttendTime AS datetime), 'hh:mm tt', '{sqlCulture}')
                                    END AS AttendTime,
                                    
                                    CASE 
                                        WHEN tbl_attendance.LeaveTime IS NULL THEN ''
                                        ELSE FORMAT(CAST(tbl_attendance.LeaveTime AS datetime), 'hh:mm tt', '{sqlCulture}')
                                    END AS LeaveTime,
                                    tbl_users.user_name,
                                    tbl_attendance.IsDeleted,
                                    tbl_attendance.No
                              FROM  tbl_attendance INNER JOIN
                                    tbl_employees  ON tbl_attendance.EmployeeId = tbl_employees.ID And tbl_attendance.SysK = tbl_employees.SysK INNER JOIN
                                    tbl_users  ON tbl_attendance.UserId = tbl_users.Id And tbl_attendance.SysK = tbl_users.SysK
                              WHERE tbl_attendance.IsDeleted <> 1 AND tbl_attendance.SysK = '{SysK}' {where}
                              ORDER BY tbl_attendance.No DESC";

            string reportName = "EmpAttendance_AR.rpt";
            string reportTitle = "تقرير الحضور والانصراف";

            if (langIndex == 1)
            {
                reportName = "EmpAttendance_EN.rpt";
                reportTitle = "Attendance and Departure Report";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle
            };
        }

        public ReportDTO GetAttendanceBoon(string attendanceId, string lang = null)
        {
            if (string.IsNullOrWhiteSpace(attendanceId))
                throw new Exception("Invalid attendance id");

            string query = $@"
        SELECT 
            tbl_attendance.No,

            CONVERT(VARCHAR(10), tbl_attendance.Date, 111) AS Date,

            CASE 
                WHEN tbl_attendance.AttendTime IS NULL THEN ''
                ELSE FORMAT(CAST(tbl_attendance.AttendTime AS datetime), 'hh:mm tt')
            END AS AttendTime,

            tbl_employees.EmpName,
            tbl_users.user_name

        FROM tbl_attendance

        INNER JOIN tbl_employees 
            ON tbl_attendance.EmployeeId = tbl_employees.Id And tbl_attendance.SysK = tbl_employees.SysK

        INNER JOIN tbl_users 
            ON tbl_attendance.UserId = tbl_users.Id And tbl_attendance.SysK = tbl_users.SysK

        WHERE 
            tbl_attendance.Id = N'{attendanceId}'
            AND tbl_attendance.SysK = '{SysK}'
            AND tbl_attendance.IsDeleted <> 1
    ";
            var reportName = "EmpAttendance.rpt";
            var reportTitle = "بون حضور";

            if (string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase))
            {
                reportName = "EmpAttendance_EN.rpt";
                reportTitle = "Attendance Voucher";
            }

            return new ReportDTO
            {
                Query = query,                    // 👈 مهم جدًا (يغذي الـ Command)
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = new Dictionary<string, object>() // 👈 فاضي (مش محتاج Parameters)
            };
        }

        // ======================= السداد =======================

        public async Task<PagedResponse<EmployeePaymentVM, EmployeeAdvanceSummary>> GetEmployeesPayments(PaginationDTO dto, AdvanceSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new AdvanceSM();

            var query = Db.tbl_employees_payments.Where(a => (a.IsDeleted != true) && a.SysK == SysK);

            if (!string.IsNullOrEmpty(dto.Search))
                query = query?.Where(p => p.tbl_employees.EmpName.Contains(dto.Search) || p.No.ToString().Contains(dto.Search) || p.tbl_users.user_name.Contains(dto.Search));

            if (!string.IsNullOrEmpty(sm.EmployeeId))
                query = query.Where(p => p.EmployeeId == sm.EmployeeId);

            if (sm.FromDate != null)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                query = query.Where(p => p.Date >= sm.FromDate);
            }

            if (sm.ToDate != null)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                query = query.Where(p => p.Date <= sm.ToDate);
            }

            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                query = query.Where(p => p.BranchId == sm.BranchId.Value);
            }

            var totalCounts = await query.CountAsync();
            var final = await query.SumAsync(s => (decimal?)s.Value) ?? 0;

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("No", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("EmployeeName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_employees.EmpName)
                        : query.OrderByDescending(p => p.tbl_employees.EmpName);
                }
                else if (sortingDto.ColumnName.Equals("Date", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Date", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Value", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Value", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_branches.branch_name)
                        : query.OrderByDescending(p => p.tbl_branches.branch_name);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.No);
            }

            var projectedQuery = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(p => new EmployeePaymentVM
                {
                    Id = p.Id,
                    No = p.No,
                    EmployeeId = p.EmployeeId,
                    EmployeeName = p.tbl_employees.EmpName,
                    Date = p.Date,
                    Value = p.Value,
                    Notes = p.Notes,
                    UserName = p.tbl_users.user_name,
                    BranchName = p.tbl_branches.branch_name ?? "",
                    SafeId = p.tbl_MoneySafeTrxs.Where(x => x.EmpPaymentsId == p.Id && x.IsDeleted != true && x.SysK == SysK).Select(x => x.SafeId).FirstOrDefault()
                }).ToListAsync();

            var summary = new EmployeeAdvanceSummary
            {
                Final = final
            };

            return PagedResponse<EmployeePaymentVM, EmployeeAdvanceSummary>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public async Task<int> GetEmployeePaymentNoAsync()
        {
            return (await Db.tbl_employees_payments
                            .Where(x => x.SysK == SysK)
                            .Select(x => (int?)x.No)
                            .MaxAsync() ?? 0) + 1;
        }

        public async Task<EmployeePaymentVM> GetEmployeePaymentByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            var payment = await Db.tbl_employees_payments
                .Include(p => p.tbl_employees)      // اسم الموظف
                .Include(p => p.tbl_users)          // اسم المستخدم
                .Where(x => x.Id == id &&
                           (x.IsDeleted != true) &&
                           x.SysK == SysK)
                .Select(p => new EmployeePaymentVM
                {
                    Id = p.Id,
                    No = p.No,
                    EmployeeId = p.EmployeeId,
                    EmployeeName = p.tbl_employees.EmpName,     // اسم الموظف
                    Date = p.Date,
                    Value = p.Value,
                    Notes = p.Notes,
                    UserName = p.tbl_users.user_name,          // اسم المستخدم
                    SafeId = p.tbl_MoneySafeTrxs.Where(x => x.EmpPaymentsId == p.Id && x.IsDeleted != true && x.SysK == SysK).Select(x => x.SafeId).FirstOrDefault(),
                    BranchId = p.BranchId ?? 0

                })
                .FirstOrDefaultAsync();

            return payment;
        }

        public async Task<bool> AddEditEmployeePaymentAsync(EmployeePaymentDto dto, bool isEdit)
        {
            tbl_employees_payments emp;

            if (isEdit)
            {
                emp = await Db.tbl_employees_payments.FirstOrDefaultAsync(p => p.Id == dto.ID && p.SysK == SysK && p.IsDeleted != true);
                if (emp == null)
                    throw new Exception(Messages.PaymentStatementNotFound);

                emp.LastActionUserId = UserId;
                emp.LastModifiedDate = DateTime.Now;
                emp.BranchId = dto.BranchId;

            }
            else
            {
                if (dto.Value <= 0)
                    throw new Exception(Messages.QuantityMustBeGreaterThanZero);

                emp = new tbl_employees_payments
                {
                    Id = Guid.NewGuid().ToString(),
                    No = await GetEmployeePaymentNoAsync(),
                    UserId = UserId,
                    CreatedUserId = UserId,
                    CreatedDate = DateTime.Now,
                    IsDeleted = false,
                    SessionId = dto.SessionId,
                    SysK = SysK
                };
                Db.tbl_employees_payments.Add(emp);
            }

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    // ================= Mapping DTO =================
                    emp.EmployeeId = dto.EmployeeId;
                    emp.Value = dto.Value;
                    emp.BranchId = dto.BranchId;
                    emp.Notes = dto.Notes;
                    emp.Date = dto.Date;
                    // ==============================================

                    await Db.SaveChangesAsync();

                    #region Money Safe Transactions

                    // حذف معاملات الخزينة القديمة
                    var oldSafes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.IsDeleted != true && p.EmpPaymentsId == emp.Id && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var trx in oldSafes)
                    {
                        await moneyTrxBus.DeleteAsync(trx.Id);

                        ServerChanges.SaveServerChanges(new ServerChangeDTO()
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", trx.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // إضافة معاملات خزينة جديدة
                    if (dto.safes != null && dto.safes.Count > 0)
                    {
                        int nextNo = (await Db.tbl_MoneySafeTrxs
                                        .Where(x => x.SysK == SysK)
                                        .MaxAsync(x => (int?)x.No) ?? 0) + 1;

                        foreach (var safe in dto.safes)
                        {
                            if (dto.Value > 0)
                            {
                                var safeTrx = new tbl_MoneySafeTrxs()
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    No = nextNo++,
                                    ConstraintId = "1",
                                    MoneyIn = dto.Value,
                                    MoneyOut = 0,
                                    EmpPaymentsId = emp.Id,
                                    CasherMachineId = MachineId,
                                    Date = dto.Date,
                                    Notes = $"تسجيل سداد رقم {emp.No} من الخزينة مباشرة",
                                    SafeId = safe.SafeId,
                                    SessionId = emp.SessionId,
                                    UserId = dto.UserId,
                                    InsertDate = DateTime.Now,
                                    IsDeleted = false,
                                    SysK = SysK
                                };

                                Db.tbl_MoneySafeTrxs.Add(safeTrx);

                                ServerChanges.SaveServerChanges(new ServerChangeDTO()
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Insert,
                                    tableName = "tbl_MoneySafeTrxs",
                                    keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", safeTrx.Id) },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK
                                });
                            }
                        }

                        await Db.SaveChangesAsync();
                    }

                    #endregion

                    tr.Commit();
                    // ================= Server Changes =================
                    var sc = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_employees_payments",
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", emp.Id)
                            },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };
                    ServerChanges.SaveServerChanges(sc);
                    // ================================================

                    // ================= Insert Log =================
                    f.InsertIntoLog(
                        "tbl_employees_payments",
                        isEdit ? "تعديل بيانات سداد موظف" : "اضافة سداد موظف جديد",
                        isEdit ? "تعديل" : "اضافة",
                        isEdit
                            ? $"تم تعديل بيان سداد الموظف رقم {emp.No}، قيمة السداد {emp.Value}"
                            : $"تم اضافة بيان سداد الموظف رقم {emp.No}، قيمة السداد {emp.Value}",
                        null,
                        null,
                        emp.Id,
                        UserId,
                        dto.SessionId,
                        Uow.SysK
                    );
                    // ================================================


                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }

            }
        }

        public async Task<bool> DeleteEmployeePaymentAsync(string id)
        {
            var empPayment = await Db.tbl_employees_payments
                .FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);

            if (empPayment == null)
                throw new Exception(Messages.StatementNotFound);

            if (!string.IsNullOrEmpty(empPayment.GivenSalaryId))
            {
                throw new ConflictException(Messages.CannotDeletePayment);
            }

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    // ================== حذف منطقي ==================
                    empPayment.IsDeleted = true;
                    empPayment.LastActionUserId = UserId;
                    empPayment.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();

                    #region Delete MoneySafeTrxs

                    var safes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.EmpPaymentsId == empPayment.Id && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var safe in safes)
                    {
                        await moneyTrxBus.DeleteAsync(safe.Id);

                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", safe.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    #endregion

                    tr.Commit();

                    // ================== Server Changes ==================
                    var sc = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_employees_payments",
                        action = ServerAction.Delete,
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", empPayment.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };

                    ServerChanges.SaveServerChanges(sc);
                    // ================================================

                    // ================== Insert Log ==================
                    f.InsertIntoLog(
                        "tbl_employees_payments",
                        "سجل سداد سلف الموظفين",
                        "حذف",
                        $"تم حذف بيان السداد رقم {empPayment.No}، قيمة السداد {empPayment.Value}",
                        null,
                        null,
                        empPayment.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );
                    // ================================================

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public ReportDTO GetEmployeesPaymentsReport(
        DateTime? fromDate,
        DateTime? toDate,
        string employeeId,
        string userId,
        int langIndex)
        {
            string where = "";

            if (fromDate != null)
            {
                fromDate = DateFilterHelper.NormalizeFrom(fromDate);
                where += $" AND tbl_employees_payments.Date >= '{fromDate.Value:yyyy/MM/dd}'";
            }
            if (toDate != null)
            {
                toDate = DateFilterHelper.NormalizeTo(toDate);
                where += $" AND tbl_employees_payments.Date <= '{toDate.Value:yyyy/MM/dd}'";
            }
            if (!string.IsNullOrEmpty(employeeId))
                where += $" AND tbl_employees_payments.EmployeeId = N'{employeeId}'";

            if (!string.IsNullOrEmpty(userId))
                where += $" AND tbl_employees_payments.UserId = N'{userId}'";

            string query = $@"
                          SELECT 
                              tbl_employees.EmpName,
                              FORMAT(tbl_employees_payments.Date, 'yyyy/MM/dd hh:mm tt', 'ar-EG') AS [Date],
                              tbl_employees_payments.Value,
                              tbl_employees_payments.IsDeleted,
                              tbl_users.user_name,
                              tbl_employees_payments.Notes
                          FROM  tbl_employees_payments LEFT JOIN 
                                tbl_users ON tbl_employees_payments.UserId = tbl_users.Id And tbl_employees_payments.SysK = tbl_users.SysK LEFT JOIN 
                                tbl_employees ON tbl_employees_payments.EmployeeId = tbl_employees.ID And tbl_employees_payments.SysK = tbl_employees.SysK 
                          WHERE tbl_employees_payments.IsDeleted <> 1 AND tbl_employees_payments.SysK = '{SysK}' {where}";

            string reportName = "EmployeesPayments_AR.rpt";
            string reportTitle = "تقرير سداد الموظفين";

            if (langIndex == 1)
            {
                reportName = "EmployeesPayments_EN.rpt";
                reportTitle = "Staff payment report";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle
            };
        }

        // ======================= الموظفين =======================

        public List<EmployeeSearchVM> GetEmployeesForSearch(string search)
        {
            var query = Db.tbl_employees.Where(x =>
                x.IsDeleted != true &&
                x.NotActive != true &&
                x.SysK == SysK &&
                x.BranchID == BranchId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.EmpName.Contains(search) ||
                    x.Phone.Contains(search) ||
                    x.Address.Contains(search));
            }

            return query
                .OrderBy(x => x.EmpName)
                .Select(x => new EmployeeSearchVM
                {
                    Id = x.Id,
                    No = x.No ?? 0,
                    Name = x.EmpName,
                    Phone = x.Phone,
                    Address = x.Address,
                    BranchName = x.tbl_branches.branch_name
                })
                .ToList();
        }

        public async Task<PagedResponse<EmployeeVM>> GetAllEmployeeAsync(PaginationDTO dto, int? branchId = null, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.tbl_employees.Where(u => (u.IsDeleted != true) && u.SysK == SysK);

            if (branchId.HasValue && branchId.Value > 0)
            {
                query = query.Where(p => p.BranchID == branchId.Value);
            }

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.EmpName.Contains(search) || p.Phone.Contains(search) || p.Mobile.Contains(search) || p.Address.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("No", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("EmpName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.EmpName)
                        : query.OrderByDescending(p => p.EmpName);
                }
                else if (sortingDto.ColumnName.Equals("IDNumber", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.IDNumber)
                        : query.OrderByDescending(p => p.IDNumber);
                }
                else if (sortingDto.ColumnName.Equals("Phone", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.Phone)
                        : query.OrderByDescending(p => p.Phone);
                }
                else if (sortingDto.ColumnName.Equals("SalaryValue", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.Salary_Value)
                        : query.OrderByDescending(p => p.Salary_Value);
                }
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_branches.branch_name)
                        : query.OrderByDescending(p => p.tbl_branches.branch_name);
                }
                else if (sortingDto.ColumnName.Equals("Active", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.NotActive)
                        : query.OrderByDescending(p => p.NotActive);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.No);
            }

            var projectedQuery = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(p => new EmployeeVM
                {
                    Id = p.Id,
                    No = p.No,
                    EmpName = p.EmpName,
                    BirthDate = p.BirthDate,
                    BirthPlace = p.BirthPlace,
                    SocialState = p.SocialState,
                    Religion = p.Religion,
                    IDNumber = p.IDNumber,
                    Phone = p.Phone,
                    SalaryValue = p.Salary_Value,
                    Mobile = p.Mobile,
                    Address = p.Address,
                    UnAttendDayPrice = p.UnAttendDayPrice ?? 0,
                    UnAttendHourPrice = p.UnAttendHourPrice ?? 0,
                    HourOverPrice = p.HourOverPrice ?? 0,
                    WeeklyVacationCount = p.WeeklyVacationCount ?? 0,
                    WorkHoursPerDay = p.WorkHoursPerDay ?? 0,
                    Notes = p.Notes,
                    Salary_Type_id = p.Salary_Type_id ?? 0,
                    EmployeeImage = p.EmployeeImage,
                    BranchName = p.tbl_branches.branch_name,
                    BranchId = p.BranchID,
                    NotActive = p.NotActive
                }).ToListAsync();

            return PagedResponse<EmployeeVM>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<EmployeeVM> GetEmployeeByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            var employee = await Db.tbl_employees
                .Where(x => x.Id == id &&
                           (x.IsDeleted != true) &&
                           x.SysK == SysK)
                .FirstOrDefaultAsync();

            if (employee == null)
                return null;

            return new EmployeeVM
            {
                Id = employee.Id,
                No = employee.No,
                EmpName = employee.EmpName,
                BirthDate = employee.BirthDate,
                BirthPlace = employee.BirthPlace,
                Religion = employee.Religion,
                SocialState = employee.SocialState,
                IDNumber = employee.IDNumber,
                Phone = employee.Phone,
                Mobile = employee.Mobile,
                Address = employee.Address,
                SalaryValue = employee.Salary_Value,
                UnAttendDayPrice = employee.UnAttendDayPrice ?? 0,
                UnAttendHourPrice = employee.UnAttendHourPrice ?? 0,
                HourOverPrice = employee.HourOverPrice ?? 0,
                WeeklyVacationCount = employee.WeeklyVacationCount ?? 0,
                WorkHoursPerDay = employee.WorkHoursPerDay ?? 0,
                Notes = employee.Notes,
                Salary_Type_id = employee.Salary_Type_id ?? 0,
                EmployeeImage = employee.EmployeeImage,
                SalaryDayInMonth = employee.SalaryDayInMonth ?? 0,
                SalaryDayInWeek = employee.SalaryDayInWeek ?? 0,
                BranchId = employee.BranchID,
                NotActive = employee.NotActive
            };
        }

        public async Task<int> GetEmployeeNoAsync()
        {
            return (await Db.tbl_employees
                            .Where(x => x.SysK == SysK)
                            .Select(x => (int?)x.No)
                            .MaxAsync() ?? 0) + 1;
        }

        public async Task<bool> AddEditEmployeeAsync(EmployeeDto dto, bool isEdit)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_employees emp;

                    if (isEdit)
                    {
                        emp = await Db.tbl_employees.FirstOrDefaultAsync(x => x.Id == dto.ID && x.SysK == SysK && x.IsDeleted != true);
                        if (emp == null)
                            throw new Exception(Messages.EmployeeNotFound);

                        emp.LastModifiedDate = DateTime.Now;
                        emp.LastActionUserId = UserId;
                        emp.BranchID = dto.BranchId;
                    }
                    else
                    {
                        emp = new tbl_employees
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = await GetEmployeeNoAsync(),
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            BranchID = dto.BranchId,
                            IsDeleted = false,
                            NotActive = false,
                            SysK = SysK
                        };

                        Db.tbl_employees.Add(emp);
                    }

                    // ================== Mapping ==================
                    emp.EmpName = dto.EmpName;
                    emp.IDNumber = dto.IDNumber;
                    emp.Address = dto.Address;
                    emp.BirthDate = dto.BirthDate;
                    emp.BirthPlace = dto.BirthPlace;
                    emp.Mobile = dto.Mobile;
                    emp.Phone = dto.Phone;
                    emp.Religion = dto.Religion;
                    emp.SocialState = dto.SocialState;
                    emp.WorkHoursPerDay = dto.WorkHoursPerDay;
                    emp.Salary_Value = dto.Salary_Value;
                    emp.UnAttendDayPrice = dto.UnAttendDayPrice;
                    emp.UnAttendHourPrice = dto.UnAttendHourPrice;
                    emp.HourOverPrice = dto.HourOverPrice;
                    emp.WeeklyVacationCount = dto.WeeklyVacationCount;
                    emp.Salary_Type_id = dto.Salary_Type_id;
                    emp.Notes = dto.Notes;
                    emp.SalaryDayInMonth = dto.SalaryDayInMonth;
                    emp.SalaryDayInWeek = dto.SalaryDayInWeek;
                    emp.NotActive = dto.NotActive ?? true;

                    if (dto.EmployeeImage != null)
                        emp.EmployeeImage = dto.EmployeeImage;
                    // ==============================================

                    await Db.SaveChangesAsync();

                    // ================= Server Changes =================
                    var sc = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_employees",
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", emp.Id)
                            },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };

                    tr.Commit();

                    ServerChanges.SaveServerChanges(sc);
                    // ==================================================

                    // ================= Insert Log =====================
                    f.InsertIntoLog(
                        "tbl_employees",
                        isEdit ? "تعديل بيانات موظف" : "إضافة موظف",
                        isEdit ? "تعديل" : "إضافة",
                        isEdit
                            ? $"تم تعديل بيانات الموظف بإسم ({emp.EmpName}) ورقم الموظف ({emp.No})"
                            : $"تم إضافة موظف جديد بإسم ({emp.EmpName}) ورقم الموظف ({emp.No})",
                        null,
                        null,
                        emp.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );
                    // ==================================================
                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteEmployeeAsync(EmployeeDeleteDto dto)
        {
            var emp = await Db.tbl_employees.FirstOrDefaultAsync(p => p.Id == dto.ID && p.SysK == SysK && p.IsDeleted != true);
            if (emp == null)
                throw new NotFoundException(Messages.EmployeeNotFound);
            if (await Db.tbl_given_salaries.AnyAsync(p => p.IsDeleted != true && p.SysK == SysK && p.EmployeeId == emp.Id))
            {
                throw new ConflictException(string.Format(Messages.EmployeeCannotDeleteHasRelatedRecords, Messages.Salaries));
            }
            if (await Db.tbl_employee_advences.AnyAsync(p => p.IsDeleted != true && p.SysK == SysK && p.EmployeeId == emp.Id))
            {
                throw new ConflictException(string.Format(Messages.EmployeeCannotDeleteHasRelatedRecords, Messages.Advances));
            }
            if (await Db.tbl_employees_payments.AnyAsync(p => p.IsDeleted != true && p.SysK == SysK && p.EmployeeId == emp.Id))
            {
                throw new ConflictException(string.Format(Messages.EmployeeCannotDeleteHasRelatedRecords, Messages.Payments));
            }
            if (await Db.tbl_employees_consumptions.AnyAsync(p => p.IsDeleted != true && p.SysK == SysK && p.EmployeeId == emp.Id))
            {
                throw new ConflictException(string.Format(Messages.EmployeeCannotDeleteHasRelatedRecords, Messages.Consumption));
            }
            if (await Db.tbl_prizes_punishments.AnyAsync(p => p.IsDeleted != true && p.SysK == SysK && p.EmployeeId == emp.Id))
            {
                throw new ConflictException(string.Format(Messages.EmployeeCannotDeleteHasRelatedRecords, Messages.PrizesPunishment));
            }
            if (await Db.tbl_attendance.AnyAsync(p => p.IsDeleted != true && p.SysK == SysK && p.EmployeeId == emp.Id))
            {
                throw new ConflictException(string.Format(Messages.EmployeeCannotDeleteHasRelatedRecords, Messages.AttendanceAndDeparture));
            }
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    // ================== حذف منطقي ==================
                    emp.Deleted = true;
                    emp.IsDeleted = true;
                    emp.LastActionUserId = UserId;
                    emp.LastModifiedDate = DateTime.Now;
                    // =============================================

                    await Db.SaveChangesAsync();



                    tr.Commit();

                    // ================== Server Changes ==================
                    var sc = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_employees",
                        action = ServerAction.Delete,
                        keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", emp.Id)
                            },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };
                    ServerChanges.SaveServerChanges(sc);
                    // ================================================

                    // ================== Insert Log ==================
                    f.InsertIntoLog(
                        "tbl_employees",
                        "سجل الموظفين",
                        "حذف",
                        $"تم حذف بيان الموظف باسم {emp.EmpName} , هاتف الموظف {emp.Phone}" +
                        (string.IsNullOrWhiteSpace(dto.Reason) ? "" : $" , سبب الحذف: {dto.Reason}"),
                        null,
                        null,
                        emp.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );
                    // ================================================

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public decimal GetEmployeeBalance(string employeeId)
        {

            // اجمالي السلف (المبالغ اللي اخدها)
            decimal totalAdvances = Db.tbl_employee_advences
                .Where(p => p.EmployeeId == employeeId && p.IsDeleted != true && p.SysK == SysK)
                .Sum(p => (decimal?)p.Value) ?? 0;



            // اجمالي السداد (اللي دفعه)
            decimal totalPayments = Db.tbl_employees_payments
                .Where(p => p.EmployeeId == employeeId && p.IsDeleted != true && p.SysK == SysK)
                .Sum(p => (decimal?)p.Value) ?? 0;

            // المعادلة = (السلف + العهد + المرتبات) - المبالغ المسددة
            decimal balance = totalAdvances - totalPayments;

            return Math.Round(balance, 2);

        }

        public ReportDTO GetEmployeeReport(string employeeId, int langIndex, string imageBasePath)
        {
            var emp = Db.tbl_employees.FirstOrDefault(p => p.Id == employeeId && p.IsDeleted != true && p.SysK == SysK);

            if (emp == null)
                throw new Exception(Messages.EmployeeNotFound);

            string query = $@"
                                SELECT 
                                    No,
                                    EmpName,
                                    BirthDate, 
                                    BirthPlace,
                                    Religion, 
                                    SocialState, 
                                    IDNumber, 
                                    Job,
                                    EmployeeImage, 
                                    Phone,
                                    Mobile,
                                    Address, 
                                    Email,
                                    Salary_Value,
                                    Deleted
                                FROM dbo.tbl_employees
                                WHERE IsDeleted <> 1 AND tbl_employees.SysK = '{SysK}' AND Id = N'{employeeId}'
                                ORDER BY No";

            string reportName = "EmpData_AR.rpt";
            string reportTitle = " استمارة تعريف موظف";

            if (langIndex == 1)
            {
                reportName = "EmpData_EN.rpt";
                reportTitle = "Employee Report";
            }

            Dictionary<string, object> pairs = new Dictionary<string, object>();

            if (emp.EmployeeImage != null && !string.IsNullOrEmpty(imageBasePath))
            {
                string name = Guid.NewGuid().ToString();
                string path = Path.Combine(imageBasePath, name + ".jpg");

                File.WriteAllBytes(path, emp.EmployeeImage);

                pairs.Add("EmployeeImage", path);
            }
            else
            {
                pairs.Add("EmployeeImage", "");
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = pairs
            };
        }

        public ReportDTO GetEmployeesReport(int? fromNo, int? toNo, string employeeId, int langIndex)
        {
            string where = "";

            if (fromNo != null)
                where += $" AND tbl_employees.No >= {fromNo}";

            if (toNo != null)
                where += $" AND tbl_employees.No <= {toNo}";

            if (!string.IsNullOrEmpty(employeeId))
                where += $" AND tbl_employees.Id = N'{employeeId}'";

            string query = $@"
                          SELECT No,
                                 EmpName,
                                 Deleted,
                                 BirthDate,
                                 Job,
                                 Phone,
                                 Address,
                                 branch_name,
                                 Salary_Value
                          FROM  tbl_employees INNER JOIN
                                tbl_branches ON tbl_employees.BranchID = tbl_branches.Id
                          WHERE (Deleted <> 1 OR Deleted IS NULL) AND tbl_employees.SysK = '{SysK}' {where}
                          ORDER BY tbl_employees.No";

            string reportName = "Employees_AR.rpt";
            string reportTitle = "تقرير الموظفين";

            if (langIndex == 1)
            {
                reportName = "Employees_EN.rpt";
                reportTitle = "Employees Report";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle
            };
        }

        // ======================= الرواتب =======================
        public async Task<PagedResponse<EmployeeSalaryVM>> GetEmployeeSalaries(PaginationDTO dto, SalarySM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new SalarySM();

            string query = $@"
    SELECT
        s.Id,
        s.No,
        s.EmployeeId,
        e.EmpName,
        s.DueDate,
        s.NetSalary,
        ISNULL(s.ReceveValue,0) AS RecievedSalary,
        s.StandardValue,
        s.SalaryTypeId,
        s.ReceveDate,
        ISNULL(s.ExtraValue,0) AS ExtraValue,
        ISNULL(s.DiscountValue,0) AS DiscountValue,
        b.branch_name
    FROM tbl_salary s
    INNER JOIN tbl_employees e ON s.EmployeeId = e.Id And s.SysK = e.SysK
    INNER JOIN tbl_branches b ON s.BranchId = b.Id And s.SysK = b.SysK
    WHERE ISNULL(s.IsDeleted,0) <> 1
    AND s.SysK = '{SysK}'
    AND s.BranchId = '{BranchId}'
    ";

            #region Filter

            if (!string.IsNullOrEmpty(dto.Search))
            {
                query += $@" AND (
                    e.EmpName LIKE N'%{dto.Search}%'
                    OR b.branch_name LIKE N'%{dto.Search}%'
                    OR CAST(s.No AS NVARCHAR) = N'{dto.Search}'
                )";
            }

            if (sm.Month != null)
                query += $" AND s.Month = {sm.Month}";

            if (sm.Year != null)
                query += $" AND s.Year = {sm.Year}";

            if (!string.IsNullOrEmpty(sm.EmployeeId))
                query += $" AND s.EmployeeId = '{sm.EmployeeId}'";

            if (sm.IsReceived == true)
                query += $" AND s.ReceveDate IS NOT NULL";

            if (sm.IsReceived == false)
                query += $" AND s.ReceveDate IS NULL";

            if (sm.BranchId > 0)
            {
                query += $" AND s.BranchId = '{sm.BranchId}'";
            }
            else if (BranchId > 0)
            {
                query += $" AND s.BranchId = '{BranchId}'";
            }

            #endregion

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            string orderBy = " ORDER BY s.No DESC ";
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                string dir = sortingDto.Dir ? "ASC" : "DESC";
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY s.No {dir} ";
                else if (sortingDto.ColumnName.Equals("EmployeeName", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY e.EmpName {dir} ";
                else if (sortingDto.ColumnName.Equals("StandardValue", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY s.StandardValue {dir} ";
                else if (sortingDto.ColumnName.Equals("NetSalary", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY s.NetSalary {dir} ";
                else if (sortingDto.ColumnName.Equals("ExtraValue", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY s.ExtraValue {dir} ";
                else if (sortingDto.ColumnName.Equals("DiscountValue", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY s.DiscountValue {dir} ";
                else if (sortingDto.ColumnName.Equals("RecievedSalary", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY s.ReceveValue {dir} ";
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY b.branch_name {dir} ";
            }

            query += orderBy;

            DataTable ddb = f.GetDataTable(query);

            var totalCounts = ddb.Rows.Count;

            var projectedQuery = ddb
                .AsEnumerable()
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList()
                .Select(item => new EmployeeSalaryVM
                {
                    Id = item["Id"].ToString(),
                    No = Convert.ToInt32(item["No"]),
                    EmployeeId = item["EmployeeId"].ToString(),
                    EmployeeName = item["EmpName"].ToString(),
                    DueDate = string.IsNullOrEmpty(item["DueDate"]?.ToString()) ? (DateTime?)null : Convert.ToDateTime(item["DueDate"]),
                    NetSalary = Convert.ToDecimal(item["NetSalary"]),
                    RecievedSalary = Convert.ToDecimal(item["RecievedSalary"]),
                    StandardValue = Convert.ToDecimal(item["StandardValue"]),
                    ExtraValue = Convert.ToDecimal(item["ExtraValue"]),
                    DiscountValue = Convert.ToDecimal(item["DiscountValue"]),
                    SalaryTypeName = item["SalaryTypeId"] == DBNull.Value ? "" :
                        Convert.ToInt32(item["SalaryTypeId"]) == 0 ? "راتب يومي" :
                        Convert.ToInt32(item["SalaryTypeId"]) == 1 ? "راتب أسبوعي" :
                        Convert.ToInt32(item["SalaryTypeId"]) == 2 ? "راتب شهري" : "",
                    RecivedDate = string.IsNullOrEmpty(item["ReceveDate"]?.ToString()) ? "" : Convert.ToDateTime(item["ReceveDate"]).ToString("yyyy/MM/dd"),
                    BranchName = item["branch_name"].ToString()
                }).ToList();

            return PagedResponse<EmployeeSalaryVM>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts);
        }

        //public async Task GenerateSalariesAsync(int month, int year, string sessionId)
        //{
        //    var employees = await Db.tbl_employees
        //        .Where(p => p.IsDeleted != true && p.SysK == SysK)
        //        .ToListAsync();

        //    var allAttendances = await Db.tbl_attendance
        //        .Where(a => a.IsDeleted != true &&
        //                    a.Date.HasValue &&
        //                    a.Date.Value.Month == month &&
        //                    a.Date.Value.Year == year &&
        //                    a.SysK == SysK)
        //        .ToListAsync();

        //    var existingSalaries = await Db.tbl_salary
        //        .Where(s => s.IsDeleted != true &&
        //                      s.SysK == SysK &&
        //                    ((s.Month == month && s.Year == year)
        //                    || (s.Month == null && s.Year == year)))
        //        .ToListAsync();

        //    foreach (var emp in employees)
        //    {
        //        if (emp == null) continue;

        //        int salaryType = emp.Salary_Type_id ?? 2;
        //        decimal netSalary = emp.Salary_Value ?? 0;

        //        switch (salaryType)
        //        {
        //            case 0:
        //                {
        //                    DateTime startDay = new DateTime(year, month, 1);
        //                    int daysInMonth = DateTime.DaysInMonth(year, month);

        //                    for (int d = 0; d < daysInMonth; d++)
        //                    {
        //                        DateTime currentDay = startDay.AddDays(d);

        //                        bool attended = allAttendances.Any(a =>
        //                            a.EmployeeId == emp.Id &&
        //                            a.SysK == SysK &&
        //                            a.Date.Value.Date == currentDay.Date &&
        //                            a.LeaveTime != null);

        //                        if (!attended) continue;

        //                        bool salaryExists = existingSalaries.Any(s =>
        //                            s.EmployeeId == emp.Id &&
        //                            s.SysK == SysK &&
        //                            s.DueDate.HasValue &&
        //                            s.DueDate.Value.Date == currentDay.Date);

        //                        if (!salaryExists)
        //                        {
        //                            await AddOrUpdateSalaryAsync(
        //                                null, emp.Id, currentDay, null,
        //                                netSalary, 0, 0, netSalary, null,
        //                                0, currentDay.Month, currentDay.Year, sessionId);
        //                        }
        //                    }
        //                    break;
        //                }

        //            case 1:
        //                {
        //                    DayOfWeek salaryDay = (DayOfWeek)(((emp.SalaryDayInWeek ?? 1) - 1 + 7) % 7);
        //                    DateTime startDate = new DateTime(year, month, 1);

        //                    while (startDate.DayOfWeek != salaryDay)
        //                        startDate = startDate.AddDays(1);

        //                    for (DateTime dueDate = startDate; dueDate.Month == month; dueDate = dueDate.AddDays(7))
        //                    {
        //                        DateTime weekStart = dueDate.AddDays(-6);

        //                        bool attended = allAttendances.Any(a =>
        //                            a.EmployeeId == emp.Id &&
        //                            a.SysK == SysK &&
        //                            a.Date.HasValue &&
        //                            a.Date.Value.Date >= weekStart.Date &&
        //                            a.Date.Value.Date <= dueDate.Date &&
        //                            a.LeaveTime.HasValue);

        //                        if (!attended) continue;

        //                        bool salaryExists = existingSalaries.Any(s =>
        //                            s.EmployeeId == emp.Id &&
        //                            s.SysK == SysK &&
        //                            s.DueDate.HasValue &&
        //                            s.DueDate.Value.Date == dueDate.Date);

        //                        if (!salaryExists)
        //                        {
        //                            await AddOrUpdateSalaryAsync(
        //                                null, emp.Id, dueDate, null,
        //                                netSalary, 0, 0, netSalary, null,
        //                                1, dueDate.Month, dueDate.Year, sessionId);
        //                        }
        //                    }
        //                    break;
        //                }

        //            case 2:
        //                {
        //                    DateTime dueDate = new DateTime(year, month, DateTime.DaysInMonth(year, month));

        //                    bool salaryExists = existingSalaries.Any(s =>
        //                        s.EmployeeId == emp.Id &&
        //                        s.SysK == SysK &&
        //                        s.Month == month &&
        //                        s.Year == year);

        //                    if (!salaryExists)
        //                    {
        //                        await AddOrUpdateSalaryAsync(
        //                            null, emp.Id, dueDate, null,
        //                            netSalary, 0, 0, netSalary, null,
        //                            2, month, year, sessionId);
        //                    }
        //                    break;
        //                }
        //        }
        //    }
        //}

        public async Task GenerateSalariesAsync(int month, int year, string sessionId)
        {
            // استبعاد الموظفين المحذوفين وغير النشطين
            var employees = await Db.tbl_employees
                .Where(p => p.IsDeleted != true && p.SysK == SysK && (p.NotActive == null || p.NotActive == false))
                .ToListAsync();

            // جلب سجلات حضور الشهر المحدد
            var allAttendances = await Db.tbl_attendance
                .Where(a => a.IsDeleted != true &&
                            a.Date.HasValue &&
                            a.Date.Value.Month == month &&
                            a.Date.Value.Year == year &&
                            a.SysK == SysK)
                .ToListAsync();

            // جلب الرواتب الموجودة مسبقاً لمنع التكرار
            var existingSalaries = await Db.tbl_salary
                .Where(s => s.IsDeleted != true &&
                            s.SysK == SysK &&
                            s.Month == month &&
                            s.Year == year)
                .ToListAsync();

            foreach (var emp in employees)
            {
                if (emp == null) continue;

                // الافتراضي راتب شهري = 2
                int salaryType = emp.Salary_Type_id ?? 2;
                decimal netSalary = emp.Salary_Value ?? 0;
                int? targetBranchId = emp.BranchID ?? BranchId;

                switch (salaryType)
                {
                    // 🔹 0: راتب يومي (يشترط حضور وانصراف مسجل لليوم)
                    case 0:
                        {
                            DateTime startDay = new DateTime(year, month, 1);
                            int daysInMonth = DateTime.DaysInMonth(year, month);

                            for (int d = 0; d < daysInMonth; d++)
                            {
                                DateTime currentDay = startDay.AddDays(d);

                                bool attended = allAttendances.Any(a =>
                                    a.EmployeeId == emp.Id &&
                                    a.SysK == SysK &&
                                    a.Date.Value.Date == currentDay.Date &&
                                    a.LeaveTime != null);

                                if (!attended) continue;

                                bool salaryExists = existingSalaries.Any(s =>
                                    s.EmployeeId == emp.Id &&
                                    s.DueDate.HasValue &&
                                    s.DueDate.Value.Date == currentDay.Date);

                                if (!salaryExists)
                                {
                                    await AddOrUpdateSalaryAsync(
                                        id: null,
                                        employeeId: emp.Id,
                                        dueDate: currentDay,
                                        receveDate: null,
                                        standardValue: netSalary,
                                        extraValue: null,
                                        discountValue: null,
                                        netSalary: netSalary,
                                        receveValue: null,
                                        salaryTypeId: 0,
                                        month: currentDay.Month,
                                        year: currentDay.Year,
                                        sessionId: sessionId,
                                        branchId: targetBranchId);
                                }
                            }
                            break;
                        }

                    // 🔹 1: راتب أسبوعي (السبت = 0، ويشترط حضور يوم واحد على الأقل بالأسبوع)
                    case 1:
                        {
                            DateTime monthStart = new DateTime(year, month, 1);
                            DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);

                            for (DateTime dueDate = monthStart; dueDate <= monthEnd; dueDate = dueDate.AddDays(1))
                            {
                                // مطابقة معادلة سمارت كاشير (السبت = 0)
                                int dayIndex = ((int)dueDate.DayOfWeek + 1) % 7;

                                if (dayIndex != (emp.SalaryDayInWeek ?? 0))
                                    continue;

                                DateTime periodStart = dueDate.AddDays(-6);
                                DateTime periodEnd = dueDate;

                                // يكفي حضور يوم واحد داخل نطاق الأسبوع دون اشتراط بصمة انصراف
                                bool attended = allAttendances.Any(a =>
                                    a.EmployeeId == emp.Id &&
                                    a.SysK == SysK &&
                                    a.Date.HasValue &&
                                    a.Date.Value.Date >= periodStart.Date &&
                                    a.Date.Value.Date <= periodEnd.Date);

                                if (!attended) continue;

                                bool salaryExists = existingSalaries.Any(s =>
                                    s.EmployeeId == emp.Id &&
                                    s.DueDate.HasValue &&
                                    s.DueDate.Value.Date == dueDate.Date);

                                if (!salaryExists)
                                {
                                    await AddOrUpdateSalaryAsync(
                                        id: null,
                                        employeeId: emp.Id,
                                        dueDate: dueDate,
                                        receveDate: null,
                                        standardValue: netSalary,
                                        extraValue: null,
                                        discountValue: null,
                                        netSalary: netSalary,
                                        receveValue: null,
                                        salaryTypeId: 1,
                                        month: dueDate.Month,
                                        year: dueDate.Year,
                                        sessionId: sessionId,
                                        branchId: targetBranchId);
                                }
                            }
                            break;
                        }

                    // 🔹 2: راتب شهري (ينزل فوراً بدون اشتراط أي حضور)
                    case 2:
                        {
                            DateTime dueDate = new DateTime(year, month, DateTime.DaysInMonth(year, month));

                            bool salaryExists = existingSalaries.Any(s =>
                                s.EmployeeId == emp.Id &&
                                s.Month == month &&
                                s.Year == year);

                            // ينزل مباشرة إذا لم ينزل له راتب لهذا الشهر من قبل
                            if (!salaryExists)
                            {
                                await AddOrUpdateSalaryAsync(
                                    id: null,
                                    employeeId: emp.Id,
                                    dueDate: dueDate,
                                    receveDate: null,
                                    standardValue: netSalary,
                                    extraValue: null,
                                    discountValue: null,
                                    netSalary: netSalary,
                                    receveValue: null,
                                    salaryTypeId: 2,
                                    month: month,
                                    year: year,
                                    sessionId: sessionId,
                                    branchId: targetBranchId);
                            }
                            break;
                        }
                }
            }
        }

        //public async Task<SalaryVM> GetSalaryDetailsAsync(string id)
        //{
        //    var result = await Db.tbl_salary
        //        .Where(x => x.Id == id && x.IsDeleted != true && x.SysK == SysK)
        //        .Select(x => new SalaryVM
        //        {
        //            Id = x.Id,
        //            No = x.No,
        //            EmployeeId = x.EmployeeId,
        //            EmployeeName = x.tbl_employees.EmpName,
        //            DueDate = x.DueDate,
        //            StandardValue = x.StandardValue,
        //            ExtraValue = x.ExtraValue,
        //            DiscountValue = x.DiscountValue,
        //            NetSalary = x.NetSalary,
        //            Month = x.Month,
        //            Year = x.Year,
        //            SalaryTypeId = x.SalaryTypeId
        //        }).FirstOrDefaultAsync();

        //    if (result is null)
        //        throw new NotFoundException(Messages.ItemNotFound);

        //    return result;

        //}
        public async Task<bool> GiveSalaryAsync(GiveSalaryDto dto)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    // ================= تعديل الراتب =================
                    var salary = await Db.tbl_salary.FirstOrDefaultAsync(p => p.Id == dto.SalaryId && p.SysK == SysK && p.IsDeleted != true);
                    if (salary == null)
                        throw new NotFoundException(Messages.SalaryNotFound);

                    var sessionId = await sessionBusiness.GetCurrentSessionId();

                    var employeeName = await Db.tbl_employees
                       .Where(x => x.Id == salary.EmployeeId && x.SysK == SysK && x.IsDeleted != true)
                       .Select(x => x.EmpName)
                       .FirstOrDefaultAsync() ?? salary.EmployeeId;

                    if (string.IsNullOrWhiteSpace(sessionId))
                        throw new BadRequestException(Messages.ShiftMustBeOpened);

                    salary.ReceveDate = dto.ReceiveDate;
                    salary.ReceveValue = dto.ReceiveValue;
                    salary.DiscountValue = dto.DiscountValue;
                    salary.ExtraValue = dto.ExtraValue;
                    salary.NetSalary = dto.NetSalary;
                    salary.LastModifiedDate = DateTime.Now;
                    salary.LastActionUserId = UserId;

                    await Db.SaveChangesAsync();

                    // ================= إضافة بيان استلام الراتب =================
                    var givenSalary = new tbl_given_salaries
                    {
                        Id = Guid.NewGuid().ToString(),
                        SysK = SysK,
                        No = Db.tbl_given_salaries.Any(p => p.SysK == SysK) ? Db.tbl_given_salaries.Max(p => p.No) + 1 : 1,
                        BranchId = BranchId,
                        SalaryId = salary.Id,
                        Date = dto.ReceiveDate,
                        EmployeeId = salary.EmployeeId,
                        SessionId = sessionId,
                        UserId = UserId,
                        Value = dto.ReceiveValue,
                        InsertDate = DateTime.Now
                    };
                    Db.tbl_given_salaries.Add(givenSalary);
                    await Db.SaveChangesAsync();

                    // ================= سداد ضمن الراتب =================
                    tbl_employees_payments empPayment = null;
                    if (dto.DisAmount > 0)
                    {
                        empPayment = new tbl_employees_payments
                        {
                            Id = Guid.NewGuid().ToString(),
                            SysK = SysK,
                            EmployeeId = salary.EmployeeId,
                            Value = dto.DisAmount,
                            BranchId = BranchId,
                            SessionId = sessionId,
                            GivenSalaryId = givenSalary.Id,
                            IsDeleted = false,
                            No = Db.tbl_employees_payments.Any() ? Db.tbl_employees_payments.Max(p => p.No) + 1 : 1,
                            Notes = $"تسديد خلال استلام الراتب يوم {DateTime.Now:yyyy/MM/dd}",
                            Date = DateTime.Now,
                            UserId = UserId,
                            CreatedDate = DateTime.Now
                        };
                        Db.tbl_employees_payments.Add(empPayment);
                        await Db.SaveChangesAsync();
                    }

                    #region Money Safe Transactions

                    // حذف معاملات الخزينة القديمة
                    var oldSafes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.IsDeleted != true && p.SalariesId == givenSalary.Id && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var trx in oldSafes)
                    {
                        await moneyTrxBus.DeleteAsync(trx.Id);

                        ServerChanges.SaveServerChanges(new ServerChangeDTO()
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", trx.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // إضافة معاملات خزينة جديدة
                    if (dto.safes != null && dto.safes.Count > 0)
                    {
                        int nextNo = (await Db.tbl_MoneySafeTrxs
                                        .Where(x => x.SysK == SysK)
                                        .MaxAsync(x => (int?)x.No) ?? 0) + 1;

                        foreach (var safe in dto.safes)
                        {
                            //if (dto.NetSalary > 0)
                            //{
                            var safeTrx = new tbl_MoneySafeTrxs()
                            {
                                Id = Guid.NewGuid().ToString(),
                                No = nextNo++,
                                ConstraintId = "2",
                                MoneyIn = 0,
                                MoneyOut = dto.NetSalary,
                                SalariesId = givenSalary.Id,
                                CasherMachineId = MachineId,
                                Date = dto.ReceiveDate,
                                Notes = $"صرف راتب رقم {salary.No} للموظف {salary.tbl_employees.EmpName}",
                                SafeId = safe.SafeId,
                                SessionId = givenSalary.SessionId,
                                UserId = dto.UserId,
                                InsertDate = DateTime.Now,
                                IsDeleted = false,
                                SysK = SysK
                            };

                            Db.tbl_MoneySafeTrxs.Add(safeTrx);

                            ServerChanges.SaveServerChanges(new ServerChangeDTO()
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_MoneySafeTrxs",
                                keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", safeTrx.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                        //}

                        await Db.SaveChangesAsync();
                    }

                    #endregion

                    // ================= Commit Transaction =================
                    tr.Commit();

                    // ================= الآن نفذ Log و ServerChanges بعد التأكيد =================
                    var scSalary = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_salary",
                        action = ServerAction.Update,
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", salary.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };
                    ServerChanges.SaveServerChanges(scSalary);

                    f.InsertIntoLog(
                        "tbl_salary",
                        "تعديل بيانات الراتب",
                        "تعديل",
                        $"تم تعديل الراتب رقم {salary.No} للموظف رقم {employeeName}، قيمة الاستلام {salary.ReceveValue}",
                        null,
                        null,
                        salary.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

                    var scGiven = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_given_salaries",
                        action = ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", givenSalary.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };
                    ServerChanges.SaveServerChanges(scGiven);

                    f.InsertIntoLog(
                        "tbl_given_salaries",
                        "اضافة بيان استلام راتب",
                        "اضافة",
                        $"تم إضافة بيان استلام راتب رقم {givenSalary.No} للموظف رقم {employeeName}, قيمة الراتب {givenSalary.Value}",
                        null,
                        null,
                        givenSalary.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

                    if (empPayment != null)
                    {
                        var scPayment = new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            tableName = "tbl_employees_payments",
                            action = ServerAction.Insert,
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", empPayment.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        };
                        ServerChanges.SaveServerChanges(scPayment);

                        f.InsertIntoLog(
                            "tbl_employees_payments",
                            "سداد ضمن استلام الراتب",
                            "اضافة",
                            $"تم إضافة بيان سداد للموظف رقم {employeeName}، قيمة السداد {empPayment.Value}, رقم البيان {empPayment.No}",
                            null,
                            null,
                            empPayment.Id,
                            UserId,
                            SessionId,
                            Uow.SysK
                        );
                    }

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        //public async Task<tbl_salary> AddOrUpdateSalaryAsync(
        //string id,
        //string employeeId,
        //DateTime dueDate,
        //DateTime? receveDate,
        //decimal standardValue,
        //decimal extraValue,
        //decimal discountValue,
        //decimal netSalary,
        //decimal? receveValue,
        //int salaryTypeId,
        //int? month,
        //int year,
        //string sessionId
        //)
        //{
        //    using (var tr = Db.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            Functions d = new Functions();
        //            tbl_salary salary;
        //            bool isEdit = !string.IsNullOrEmpty(id);

        //            int newNo = await Db.tbl_salary
        //                              .Where(x => x.SysK == SysK && x.IsDeleted != true)
        //                              .Select(x => (int?)x.No)
        //                              .MaxAsync() ?? 0;

        //            newNo += 1;

        //            // =========================
        //            // UPDATE
        //            // =========================
        //            if (isEdit)
        //            {
        //                salary = await Db.tbl_salary
        //                    .FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted != true && x.SysK == SysK);

        //                if (salary == null)
        //                    throw new Exception(Messages.SalaryNotFound);

        //                salary.EmployeeId = employeeId;
        //                salary.ReceveDate = receveDate;
        //                salary.ReceveValue = receveValue;
        //                salary.StandardValue = standardValue;
        //                salary.ExtraValue = extraValue;
        //                salary.DiscountValue = discountValue;
        //                salary.NetSalary = netSalary;
        //                salary.SalaryTypeId = salaryTypeId;
        //                salary.Month = month;
        //                salary.Year = year;
        //                salary.DueDate = dueDate;
        //                salary.LastModifiedDate = DateTime.Now;
        //                salary.LastActionUserId = UserId;
        //            }
        //            // =========================
        //            // INSERT
        //            // =========================
        //            else
        //            {
        //                //int newNo = d.getMax("tbl_salary", "No", $"SysK = {SysK}") + 1;

        //                salary = new tbl_salary
        //                {
        //                    Id = Guid.NewGuid().ToString(),
        //                    No = newNo,
        //                    EmployeeId = employeeId,
        //                    ReceveDate = receveDate,
        //                    ReceveValue = receveValue,
        //                    RegesterDate = DateTime.Now,
        //                    SessionId = sessionId,
        //                    CacherId = UserId,
        //                    BranchId = BranchId,
        //                    SalaryTypeId = salaryTypeId,
        //                    StandardValue = standardValue,
        //                    ExtraValue = extraValue,
        //                    DiscountValue = discountValue,
        //                    NetSalary = netSalary,
        //                    Month = month,
        //                    Year = year,
        //                    DueDate = dueDate,
        //                    CreatedDate = DateTime.Now,
        //                    CreatedUserId = UserId,
        //                    SysK = SysK,
        //                    SyssLd = DateTime.Now,
        //                    IsDeleted = false
        //                };

        //                Db.tbl_salary.Add(salary);
        //            }

        //            await Db.SaveChangesAsync();
        //            tr.Commit();

        //            // ================== Server Changes ==================
        //            var sc = new ServerChangeDTO
        //            {
        //                connectionStr = Uow.CS,
        //                tableName = "tbl_salary",
        //                action = isEdit ? ServerAction.Update : ServerAction.Insert,
        //                keysValues = new List<KeyValuePair<string, string>>
        //                        {
        //                            new KeyValuePair<string, string>("Id", salary.Id)
        //                        },
        //                machineId = Uow.MachineId,
        //                synchronization = Uow.sync,
        //                pos = Uow.pos,
        //                SysK = salary.SysK
        //            };
        //            ServerChanges.SaveServerChanges(sc);
        //            // ===================================================

        //            // ================== Insert Log =====================

        //            var employeeName = await Db.tbl_employees
        //                .Where(x => x.Id == employeeId && x.SysK == SysK)
        //                .Select(x => x.EmpName)
        //                .FirstOrDefaultAsync();

        //            f.InsertIntoLog(
        //                    "tbl_salary",
        //                    isEdit ? "تعديل بيانات الراتب" : "إضافة راتب جديد",
        //                    isEdit ? "تعديل" : "إضافة",
        //                    isEdit
        //                        ? $"تم تعديل الراتب للموظف ({employeeName}) برقم {salary.No} بقيمة {netSalary}"
        //                        : $"تم إضافة راتب جديد للموظف ({employeeName}) برقم {salary.No} بقيمة {netSalary}",
        //                    null,
        //                    null,
        //                    salary.Id,
        //                    UserId,
        //                    sessionId,
        //                    salary.SysK
        //                );
        //            // ===================================================

        //            return salary;
        //        }
        //        catch (Exception ex)
        //        {
        //            tr.Rollback();
        //            throw;
        //        }
        //    }
        //}

        public async Task<tbl_salary> AddOrUpdateSalaryAsync(
            string id,
            string employeeId,
            DateTime dueDate,
            DateTime? receveDate,
            decimal standardValue,
            decimal? extraValue,
            decimal? discountValue,
            decimal netSalary,
            decimal? receveValue,
            int salaryTypeId,
            int? month,
            int year,
            string sessionId,
            int? branchId = null)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    Functions f = new Functions(Uow.CS);
                    tbl_salary salary;
                    bool isEdit = !string.IsNullOrEmpty(id);

                    if (isEdit)
                    {
                        salary = await Db.tbl_salary
                            .FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted != true && x.SysK == SysK);

                        if (salary == null)
                            throw new Exception(Messages.SalaryRecordDoesNotExist);

                        salary.EmployeeId = employeeId;
                        salary.ReceveDate = receveDate;
                        salary.ReceveValue = receveValue;
                        salary.StandardValue = standardValue;
                        salary.ExtraValue = extraValue;
                        salary.DiscountValue = discountValue;
                        salary.NetSalary = netSalary;
                        salary.SalaryTypeId = salaryTypeId;
                        salary.Month = month;
                        salary.Year = year;
                        salary.DueDate = dueDate;
                        salary.LastModifiedDate = DateTime.Now;
                        salary.LastActionUserId = UserId;
                    }
                    else
                    {
                        // توليد المسلسل فقط عند الإضافة
                        int newNo = (await Db.tbl_salary
                            .Where(x => x.SysK == SysK && x.IsDeleted != true)
                            .Select(x => (int?)x.No)
                            .MaxAsync() ?? 0) + 1;

                        salary = new tbl_salary
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = newNo,
                            EmployeeId = employeeId,
                            ReceveDate = receveDate,
                            ReceveValue = receveValue,
                            RegesterDate = DateTime.Now,
                            SessionId = sessionId,
                            CacherId = UserId,
                            BranchId = branchId ?? BranchId,
                            SalaryTypeId = salaryTypeId,
                            StandardValue = standardValue,
                            ExtraValue = extraValue,
                            DiscountValue = discountValue,
                            NetSalary = netSalary,
                            Month = month,
                            Year = year,
                            DueDate = dueDate,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            SysK = SysK,
                            SyssLd = DateTime.Now,
                            IsDeleted = false
                        };

                        Db.tbl_salary.Add(salary);
                    }

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // مزامنة السيرفر ServerChanges
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_salary",
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", salary.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = salary.SysK
                    });

                    // تسجيل Log
                    var employeeName = await Db.tbl_employees
                        .Where(x => x.Id == employeeId && x.SysK == SysK)
                        .Select(x => x.EmpName)
                        .FirstOrDefaultAsync() ?? "";

                    f.InsertIntoLog(
                        "tbl_salary",
                        isEdit ? "تعديل بيانات الراتب" : "إضافة راتب جديد",
                        isEdit ? "تعديل" : "إضافة",
                        isEdit
                            ? $"تم تعديل راتب الموظف ({employeeName}) برقم {salary.No} بقيمة {netSalary}"
                            : $"تم إنشاء استحقاق راتب للموظف ({employeeName}) برقم {salary.No} بقيمة {netSalary}",
                        null,
                        null,
                        salary.Id,
                        UserId,
                        sessionId,
                        salary.SysK
                    );

                    return salary;
                }
                catch (Exception)
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteSalaryAsync(string salaryId)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    // جلب الراتب
                    var salary = await Db.tbl_salary.FirstOrDefaultAsync(s => s.Id == salaryId && s.IsDeleted != true && s.SysK == SysK);

                    if (salary == null)
                        throw new Exception(Messages.SalaryNotFound);

                    // جلب بيانات الاستلام
                    var givenSalaries = await Db.tbl_given_salaries
                        .Where(g => g.SalaryId == salary.Id && g.IsDeleted != true && g.SysK == SysK)
                        .ToListAsync();

                    var givenIds = givenSalaries.Select(x => x.Id).ToList();

                    // جلب السداد
                    var payments = await Db.tbl_employees_payments
                        .Where(p => givenIds.Contains(p.GivenSalaryId) && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    var paymentIds = payments.Select(x => x.Id).ToList();

                    // ================== حذف منطقي ==================
                    salary.IsDeleted = true;
                    salary.LastModifiedDate = DateTime.Now;
                    salary.LastActionUserId = UserId;

                    foreach (var given in givenSalaries)
                    {
                        given.IsDeleted = true;
                        given.LastModifiedDate = DateTime.Now;
                        given.LastActionUserId = UserId;
                    }

                    foreach (var payment in payments)
                    {
                        payment.IsDeleted = true;
                        payment.LastModifiedDate = DateTime.Now;
                        payment.LastActionUserId = UserId;
                    }

                    // ================== حفظ التغييرات ==================
                    await Db.SaveChangesAsync();

                    #region Delete MoneySafeTrxs

                    var safes = await Db.tbl_MoneySafeTrxs
                        .Where(p =>
                            (givenIds.Contains(p.SalariesId) ||
                             paymentIds.Contains(p.EmpPaymentsId))
                             && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var safe in safes)
                    {
                        await moneyTrxBus.DeleteAsync(safe.Id);

                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", safe.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    #endregion

                    tr.Commit();

                    // ================== ServerChanges بعد commit ==================
                    var scSalary = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_salary",
                        action = ServerAction.Delete,
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", salary.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };
                    ServerChanges.SaveServerChanges(scSalary);

                    foreach (var given in givenSalaries)
                    {
                        var scGiven = new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            tableName = "tbl_given_salaries",
                            action = ServerAction.Delete,
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", given.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        };
                        ServerChanges.SaveServerChanges(scGiven);
                    }

                    foreach (var payment in payments)
                    {
                        var scPayment = new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            tableName = "tbl_employees_payments",
                            action = ServerAction.Delete,
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", payment.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        };
                        ServerChanges.SaveServerChanges(scPayment);
                    }

                    // ================== Insert Log ==================
                    var empName = (await Db.tbl_employees.FirstOrDefaultAsync(e => e.Id == salary.EmployeeId))?.EmpName;
                    f.InsertIntoLog(
                        "tbl_salary",
                        "سجل المرتبات",
                         "حذف",
                         $"تم حذف راتب الموظف {empName} بتاريخ استحقاق {salary.DueDate?.ToString("yyyy/MM/dd")}",
                         null,
                        null,
                        salary.Id,
                        UserId,
                        SessionId,
                         salary.SysK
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

        public async Task<SalaryDetailsVM> GetSalaryFullDetails(string salaryId)
        {
            var salary = await Db.tbl_salary
                .Include(s => s.tbl_employees)
                .FirstOrDefaultAsync(s => s.Id == salaryId && s.IsDeleted != true);

            if (salary == null)
                throw new NotFoundException(Messages.SalaryNotFound);

            if (!salary.DueDate.HasValue)
                throw new BadRequestException(Messages.SalaryDueDate);

            var emp = salary.tbl_employees;

            var dueDate = salary.DueDate.Value;
            var fromWeek = dueDate.AddDays(-7);
            var fromMonth = dueDate.AddMonths(-1);

            // ================== Attendance ==================
            var source = Db.tbl_attendance
                .Where(p =>
                    p.IsDeleted != true &&
                    p.tbl_employees.BranchID == BranchId &&
                    p.EmployeeId == salary.EmployeeId &&
                    p.Date.HasValue &&
                    p.Date <= dueDate)
                .ToList();

            if (salary.SalaryTypeId == 0)
                source = source.Where(p => p.Date == dueDate).ToList();

            if (salary.SalaryTypeId == 1)
                source = source.Where(p =>
                    p.Date.Value.Year == salary.Year &&
                    p.Date.Value.Date > fromWeek).ToList();

            if (salary.SalaryTypeId == 2)
                source = source.Where(p =>
                    p.Date.Value.Month == salary.Month &&
                    p.Date.Value.Year == salary.Year &&
                    p.Date.Value.Date > fromMonth).ToList();

            int daysCount = source.Select(x => x.Date.Value.Date).Distinct().Count();

            // ================== Prices ==================
            decimal absencePrice = emp.UnAttendDayPrice ?? 0;
            decimal latePrice = emp.UnAttendHourPrice ?? 0;
            decimal overtimePrice = emp.HourOverPrice ?? 0;

            int vacations = emp.WeeklyVacationCount ?? 1;

            // ================== Absence ==================
            decimal absenceDays = 0;

            if (salary.SalaryTypeId == 1)
                absenceDays = 7 - daysCount - vacations;

            if (salary.SalaryTypeId == 2)
            {
                int daysInMonth = DateTime.DaysInMonth(salary.Year ?? dueDate.Year, salary.Month ?? dueDate.Month);
                absenceDays = daysInMonth - daysCount - vacations;
            }

            // ================== Prizes & Punishments ==================
            decimal prizes = 0;
            decimal punishments = 0;

            if (salary.SalaryTypeId == 0)
            {
                prizes = Db.tbl_prizes_punishments.Where(p => p.IsDeleted != true && p.EmployeeId == salary.EmployeeId && p.IsPrize == true && p.Date == dueDate).Sum(p => (decimal?)p.Value) ?? 0;
                punishments = Db.tbl_prizes_punishments.Where(p => p.IsDeleted != true && p.EmployeeId == salary.EmployeeId && p.IsPrize != true && p.Date == dueDate).Sum(p => (decimal?)p.Value) ?? 0;
            }
            else if (salary.SalaryTypeId == 1)
            {
                prizes = Db.tbl_prizes_punishments.Where(p => p.IsDeleted != true && p.EmployeeId == salary.EmployeeId && p.IsPrize == true && p.Date <= dueDate && p.Date > fromWeek).Sum(p => (decimal?)p.Value) ?? 0;
                punishments = Db.tbl_prizes_punishments.Where(p => p.IsDeleted != true && p.EmployeeId == salary.EmployeeId && p.IsPrize != true && p.Date <= dueDate && p.Date > fromWeek).Sum(p => (decimal?)p.Value) ?? 0;
            }
            else if (salary.SalaryTypeId == 2)
            {
                prizes = Db.tbl_prizes_punishments.Where(p => p.IsDeleted != true && p.EmployeeId == salary.EmployeeId && p.IsPrize == true && p.Date <= dueDate && p.Date > fromMonth).Sum(p => (decimal?)p.Value) ?? 0;
                punishments = Db.tbl_prizes_punishments.Where(p => p.IsDeleted != true && p.EmployeeId == salary.EmployeeId && p.IsPrize != true && p.Date <= dueDate && p.Date > fromMonth).Sum(p => (decimal?)p.Value) ?? 0;
            }

            // ================== Attendance Calculations ==================
            double totalAttendHours = 0;
            double totalOverHours = 0;
            double totalAbsontHours = 0;

            var perDayWorked = new Dictionary<DateTime, double>();

            foreach (var item in source)
            {
                if (item.AttendTime == null)
                    continue;

                DateTime inTime = item.Date.Value.Date + item.AttendTime;
                DateTime outTime;

                if (item.LeaveTime == null)
                {
                    double hoursToAdd = Convert.ToDouble((emp.WorkHoursPerDay ?? 8) - 1);
                    outTime = inTime.AddHours(hoursToAdd);
                }
                else
                {
                    outTime = item.Date.Value.Date + item.LeaveTime.Value;
                }

                if (item.IsLeaveInNextDay == true)
                    outTime = outTime.AddDays(1);

                if (outTime < inTime)
                    outTime = outTime.AddDays(1);

                double workedHours = (outTime - inTime).TotalHours;
                totalAttendHours += workedHours;

                DateTime day = inTime.Date;

                if (!perDayWorked.ContainsKey(day))
                    perDayWorked[day] = 0;

                perDayWorked[day] += workedHours;
            }

            double expectedHours = (double)(emp.WorkHoursPerDay ?? 0);

            foreach (var day in perDayWorked)
            {
                if (day.Value > expectedHours)
                    totalOverHours += day.Value - expectedHours;

                else if (day.Value < expectedHours)
                    totalAbsontHours += expectedHours - day.Value;
            }

            // ================== Results (زي القديم بالظبط) ==================
            decimal overtimeResult = (decimal)totalOverHours * overtimePrice;
            decimal lateHours = Math.Round((decimal)totalAbsontHours, 0);
            decimal lateResult = lateHours * latePrice;
            decimal absenceResult = absenceDays * absencePrice;

            decimal netSalary =
                (salary.StandardValue ?? 0)
                + overtimeResult
                - lateResult
                - absenceResult
                + prizes
                - punishments;

            var advances = GetEmployeeBalance(salary.EmployeeId);

            return new SalaryDetailsVM
            {
                No = emp.No ?? 0,
                DueDate = salary.DueDate,

                EmployeeName = emp.EmpName,

                SalaryType =
                    salary.SalaryTypeId == 0 ? "يومي" :
                    salary.SalaryTypeId == 1 ? "اسبوعي" :
                    "شهري",

                StandardValue = salary.StandardValue ?? 0,

                DaysCount = daysCount,

                // 👇 زي القديم مش actual
                TotalWorkHours = (emp.WorkHoursPerDay ?? 0) * daysCount,

                RealWorkHours = (decimal)totalAttendHours,

                OvertimeHours = (decimal)totalOverHours,
                LateHours = (decimal)totalAbsontHours,

                AbsenceDays = absenceDays,

                AbsencePrice = absencePrice,
                LatePrice = latePrice,
                OvertimePrice = overtimePrice,

                AbsenceResult = absenceResult,
                LateResult = lateResult,
                OvertimeResult = overtimeResult,

                Vacations = vacations,

                Prizes = prizes,
                Punishments = punishments,

                Advances = advances,

                NetSalary = netSalary,
                ReceivedSalary = netSalary,

                Details = source.Select(x => new AttendanceDetailsVM
                {
                    Id = x.Id,
                    No = x.No,
                    Date = x.Date,
                    AttendTime = x.AttendTime,
                    LeaveTime = x.LeaveTime,
                    IsLeaveInNextDay = x.IsLeaveInNextDay
                }).ToList()
            };
        }

        public static SalaryCalculationVM CalculateSalary(SalaryCalculationDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            decimal absenceResult = dto.UseAbsentDays ? dto.AbsencePrice * dto.AbsenceDays : 0;
            decimal lateResult = dto.UseLateDays ? dto.LatePrice * dto.LateHours : 0;
            decimal overtimeResult = dto.UseOverTime ? dto.OvertimePrice * dto.OvertimeHours : 0;

            decimal netSalary = dto.StandardValue
                - absenceResult
                - lateResult
                + overtimeResult
                + dto.Prizes
                - dto.Punishments;

            netSalary = Math.Round(netSalary, 2);

            return new SalaryCalculationVM
            {
                AbsenceResult = absenceResult,
                LateResult = lateResult,
                OvertimeResult = overtimeResult,
                NetSalary = netSalary,
                ReceivedSalary = Math.Round(netSalary - dto.DisAmount, 2)
            };
        }

        public static SalaryStatusCalculationVM CalculateSalaryStatus(SalaryStatusCalculationDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var details = dto.Details ?? new List<AttendanceDTO>();

            int daysCount = details
                .Where(r => r.Date != default(DateTime))
                .Select(r => r.Date.Date)
                .Distinct()
                .Count();

            decimal dailyWorkHours = Math.Abs((decimal)(dto.WorkTimeTo - dto.WorkTimeFrom).TotalHours);
            decimal totalWorkHours = daysCount * dailyWorkHours;
            decimal realWorkHours = 0;
            decimal lateHours = 0;
            decimal overtimeHours = 0;

            foreach (var item in details)
            {
                if (item.LeaveTime == null)
                    continue;

                var attendTime = item.AttendTime;
                var leaveTime = item.LeaveTime.Value;

                decimal workedHours = (decimal)(leaveTime - attendTime).TotalHours;
                if (item.IsLeaveInNextDay || workedHours < 0)
                    workedHours += 24;

                realWorkHours += workedHours;

                if (attendTime > dto.WorkTimeFrom)
                    lateHours += (decimal)(attendTime - dto.WorkTimeFrom).TotalHours;

                if (leaveTime > dto.WorkTimeTo)
                    overtimeHours += (decimal)(leaveTime - dto.WorkTimeTo).TotalHours;
            }

            dto.LateHours = lateHours;
            dto.OvertimeHours = overtimeHours;

            var salary = CalculateSalary(dto);

            return new SalaryStatusCalculationVM
            {
                DaysCount = daysCount,
                TotalWorkHours = Math.Round(totalWorkHours, 2),
                RealWorkHours = Math.Round(realWorkHours, 2),
                LateHours = Math.Round(lateHours, 2),
                OvertimeHours = Math.Round(overtimeHours, 2),
                AbsenceResult = salary.AbsenceResult,
                LateResult = salary.LateResult,
                OvertimeResult = salary.OvertimeResult,
                NetSalary = salary.NetSalary,
                ReceivedSalary = salary.ReceivedSalary
            };
        }

        public ReportDTO GetSalariesReport(
        int? fromNo,
        int? toNo,
        DateTime? fromDate,
        DateTime? toDate,
        string employeeId,
        string userId,
        int langIndex)
        {
            string where = $"And  dbo.tbl_salary.SysK ='{SysK}'";

            if (fromNo != null)
                where = where + $" and  dbo.tbl_salary.No >= {fromNo.Value} ";

            if (toNo != null)
                where = where + $" and  dbo.tbl_salary.No <= {toNo.Value} ";

            if (fromDate != null)
            {
                fromDate = DateFilterHelper.NormalizeFrom(fromDate);

                where = where + $" and dbo.tbl_salary.ReceveDate >= '{fromDate.Value.ToString("yyyy/MM/dd")}' ";
            }
            if (toDate != null)
            {
                toDate = DateFilterHelper.NormalizeTo(toDate);
                where = where + $" and dbo.tbl_salary.ReceveDate <= '{toDate.Value.ToString("yyyy/MM/dd")}'";
            }
            if (!string.IsNullOrEmpty(employeeId))
                where = where + $" and tbl_salary.EmployeeId = N'{employeeId}'";

            if (!string.IsNullOrEmpty(userId))
                where = where + $" and tbl_salary.CacherId = N'{userId}'";
            string daily = langIndex == 1 ? "Daily" : "يومي";
            string weekly = langIndex == 1 ? "Weekly" : "أسبوعي";
            string monthly = langIndex == 1 ? "Monthly" : "شهري";

            string query = $@"SELECT        dbo.tbl_salary.No, dbo.tbl_employees.EmpName, dbo.tbl_salary.ReceveDate, dbo.tbl_salary.ReceveValue, dbo.tbl_salary.RegesterDate, dbo.tbl_users.user_name, dbo.tbl_employees.Salary_Value, 
                         dbo.tbl_employees.Salary_Type_id, CASE tbl_employees.Salary_Type_id 
                     WHEN '0' THEN N'{daily}' 
                     WHEN '1' THEN N'{weekly}' 
                     WHEN '2' THEN N'{monthly}' END AS status, dbo.tbl_employees.No AS Ex
                         FROM            dbo.tbl_salary INNER JOIN
                         dbo.tbl_employees ON dbo.tbl_salary.EmployeeId = dbo.tbl_employees.ID AND dbo.tbl_salary.SysK = dbo.tbl_employees.SysK INNER JOIN
                         dbo.tbl_users ON dbo.tbl_salary.CacherId = dbo.tbl_users.Id And dbo.tbl_salary.SysK = dbo.tbl_users.SysK
                            where  1=1 {where} And  ISNULL(tbl_salary.IsDeleted, 0) <> 1  ORDER BY  dbo.tbl_salary.No DESC ";

            string reportName = "Salaries_AR.rpt";
            string reportTitle = "تقرير الرواتب";

            if (langIndex == 1)
            {
                reportName = "Salaries_EN.rpt";
                reportTitle = "Salaries Report";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
            };
        }
        // ======================= الجزائات =======================

        public async Task<PagedResponse<PrizesPunishmentsVM, PrizesPunishmentsSummary>> GetAllEmployeesPrizesPunishmentAsync(PaginationDTO dto, PrizesPunishmentSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new PrizesPunishmentSM();

            var query = Db.tbl_prizes_punishments
                         .Where(c => c.IsDeleted != true && c.SysK == SysK)
                                .Join(Db.tbl_employees,
                                    p => p.EmployeeId,
                                    e => e.Id,
                                    (p, e) => new { p, e })
                                .Join(Db.tbl_users,
                                    pe => pe.p.UserId,
                                    u => u.Id,
                                    (pe, u) => new
                                    {
                                        pe.p.Id,
                                        pe.p.No,
                                        pe.p.EmployeeId,
                                        Type = pe.p.IsPrize == true ? Messages.Prize : Messages.Punishment,
                                        pe.e.EmpName,
                                        pe.p.Reason,
                                        pe.p.Date,
                                        pe.p.Value,
                                        pe.p.Notes,
                                        u.user_name,
                                        pe.p.BranchId,
                                        BranchName = pe.p.tbl_branches.branch_name,
                                    });

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.EmpName.Contains(search) || p.No.ToString().Contains(search) || p.user_name.Contains(search) || p.Type.Contains(search));
            }

            if (!string.IsNullOrEmpty(sm.EmployeeId))
                query = query.Where(p => p.EmployeeId == sm.EmployeeId);

            if (sm.FromDate != null)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                query = query.Where(p => p.Date >= sm.FromDate);
            }
            if (sm.ToDate != null)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                query = query.Where(p => p.Date <= sm.ToDate);
            }

            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                query = query.Where(p => p.BranchId == sm.BranchId.Value);
            }

            var totalCounts = await query.CountAsync();
            var totalPrizes = await query.Where(x => x.Type == Messages.Prize).SumAsync(x => (decimal?)x.Value) ?? 0;
            var totalPunishments = await query.Where(x => x.Type == Messages.Punishment).SumAsync(x => (decimal?)x.Value) ?? 0;
            var total = await query.SumAsync(x => (decimal?)x.Value) ?? 0;

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("No", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("EmployeeName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.EmpName)
                        : query.OrderByDescending(p => p.EmpName);
                }
                else if (sortingDto.ColumnName.Equals("Type", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.Type)
                        : query.OrderByDescending(p => p.Type);
                }
                else if (sortingDto.ColumnName.Equals("Date", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Date", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Value", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Value", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.BranchName)
                        : query.OrderByDescending(p => p.BranchName);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.No);
            }

            var projectedQuery = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(p => new PrizesPunishmentsVM
                {
                    Id = p.Id,
                    No = p.No,
                    EmployeeId = p.EmployeeId,
                    EmployeeName = p.EmpName,
                    Reason = p.Reason,
                    Date = p.Date,
                    Value = p.Value,
                    Notes = p.Notes,
                    UserName = p.user_name,
                    BranchName = p.BranchName,
                    Type = p.Type,
                }).ToListAsync();

            var summary = new PrizesPunishmentsSummary
            {
                TotalPrizes = total.ToString(),
                TotalIncentive = totalPrizes.ToString(),
                TotalPunishments = totalPunishments.ToString()
            };

            return PagedResponse<PrizesPunishmentsVM, PrizesPunishmentsSummary>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public async Task<int> GetEmployeePrizePunishmentNoAsync()
        {
            return (await Db.tbl_prizes_punishments
                            .Where(x => x.SysK == SysK)
                            .Select(x => (int?)x.No)
                            .MaxAsync() ?? 0) + 1;
        }

        public async Task<PrizesPunishmentsVM> GetEmployeePrizePunishmentByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            var prizePunishment = await Db.tbl_prizes_punishments
                .Include(p => p.tbl_employees)
                .Include(p => p.tbl_users)
                .Where(x => x.Id == id &&
                           x.IsDeleted != true &&
                           x.SysK == SysK)
                .Select(p => new PrizesPunishmentsVM
                {
                    Id = p.Id,
                    No = p.No,
                    EmployeeName = p.tbl_employees.EmpName,
                    EmployeeId = p.EmployeeId,
                    Reason = p.Reason,
                    Date = p.Date,
                    Value = p.Value,
                    Notes = p.Notes,
                    UserName = p.tbl_users.user_name,
                    Type = p.IsPrize == true ? "حافز" : "جزاء",
                    BranchName = p.tbl_branches.branch_name,
                    BranchId = p.BranchId
                })
                .FirstOrDefaultAsync();

            return prizePunishment;
        }

        public async Task<bool> AddEditPrizePunishmentAsync(PrizePunishmentDto dto, bool isEdit)
        {
            var sessionId = await sessionBusiness.GetCurrentSessionId();

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_prizes_punishments entity;

                    if (isEdit)
                    {
                        entity = await Db.tbl_prizes_punishments.FirstOrDefaultAsync(p => p.Id == dto.Id);
                        if (entity == null)
                            throw new Exception(Messages.StatementNotFound);

                        entity.LastModifiedDate = DateTime.Now;
                        entity.LastActionUserId = UserId;
                    }
                    else
                    {
                        entity = new tbl_prizes_punishments
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = await GetEmployeePrizePunishmentNoAsync(),
                            UserId = UserId,
                            SessionId = sessionId,
                            CreatedUserId = UserId,
                            CreatedDate = DateTime.Now,
                            IsDeleted = false,
                            SysK = SysK
                        };
                        Db.tbl_prizes_punishments.Add(entity);
                    }

                    // ================= Mapping =================
                    entity.EmployeeId = dto.EmployeeId;
                    entity.Value = dto.Value;
                    entity.Notes = dto.Notes;
                    entity.Date = dto.Date;
                    entity.Reason = dto.Reason;
                    entity.IsPrize = dto.IsPrize;
                    entity.BranchId = dto.BranchId;
                    // ============================================

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    // ================= ServerChanges + Log =================
                    var sc = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_prizes_punishments",
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", entity.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };
                    ServerChanges.SaveServerChanges(sc);

                    f.InsertIntoLog(
                        "tbl_prizes_punishments",
                        isEdit ? "تعديل بيانات حافز / جزاء" : "اضافة بيانات حافز / جزاء",
                        isEdit ? "تعديل" : "اضافة",
                        isEdit
                            ? $"تم تعديل بيان الحافز / الجزاء رقم {entity.No} بقيمة {entity.Value}"
                            : $"تم إضافة بيان الحافز / الجزاء رقم {entity.No} بقيمة {entity.Value}",
                        null,
                        null,
                        entity.Id,
                        UserId,
                        sessionId,
                        Uow.SysK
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

        public async Task<bool> DeletePrizePunishmentAsync(string id)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var prize = await Db.tbl_prizes_punishments.FirstOrDefaultAsync(x => x.Id == id && x.SysK == SysK && x.IsDeleted != true);

                    if (prize == null)
                        throw new Exception(Messages.StatementNotFound);

                    // ================== Soft Delete ==================
                    prize.IsDeleted = true;
                    prize.LastActionUserId = UserId;
                    prize.LastModifiedDate = DateTime.Now;
                    // =================================================

                    await Db.SaveChangesAsync();
                    tr.Commit(); // ✅ Commit الأول

                    // ================== Server Changes ==================
                    var sc = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_prizes_punishments",
                        action = ServerAction.Delete,
                        keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", prize.Id)
                    },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };
                    ServerChanges.SaveServerChanges(sc);
                    // ====================================================

                    // ================== Insert Log ==================
                    f.InsertIntoLog(
                        "tbl_prizes_punishments",
                        "سجل الحوافز والجزاءات",
                        "حذف",
                        $"تم حذف بيان حافز / جزاء بقيمة ({prize.Value})",
                        null,
                        null,
                        prize.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );
                    // =================================================

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public ReportDTO GetPrizesPunishmentsReport(
        int? fromNo,
        int? toNo,
        DateTime? fromDate,
        DateTime? toDate,
        string employeeId,
        string userId,
        int langIndex)
        {
            string where = "";

            if (fromNo != null)
                where += $" AND tbl_prizes_punishments.No >= {fromNo}";

            if (toNo != null)
                where += $" AND tbl_prizes_punishments.No <= {toNo}";

            if (fromDate != null)
            {
                fromDate = DateFilterHelper.NormalizeFrom(fromDate);
                where += $" AND tbl_prizes_punishments.Date >= '{fromDate.Value:yyyy/MM/dd}'";
            }

            if (toDate != null)
            {
                toDate = DateFilterHelper.NormalizeTo(toDate);
                where += $" AND tbl_prizes_punishments.Date <= '{toDate.Value:yyyy/MM/dd}'";
            }

            if (!string.IsNullOrEmpty(employeeId))
                where += $" AND tbl_prizes_punishments.EmployeeId = N'{employeeId}'";

            if (!string.IsNullOrEmpty(userId))
                where += $" AND tbl_prizes_punishments.UserId = N'{userId}'";

            var list = Db.tbl_prizes_punishments
                .Where(p => p.IsDeleted != true && p.SysK == SysK &&
                       (fromNo == null || p.No >= fromNo) &&
                       (toNo == null || p.No <= toNo) &&
                       (fromDate == null || p.Date >= fromDate) &&
                       (toDate == null || p.Date <= toDate) &&
                       (string.IsNullOrEmpty(employeeId) || p.EmployeeId == employeeId) &&
                       (string.IsNullOrEmpty(userId) || p.UserId == userId))
                .ToList();

            decimal prize = list.Where(p => p.IsPrize == true).Sum(x => x.Value) ?? 0;
            decimal punishment = list.Where(p => p.IsPrize == false).Sum(x => x.Value) ?? 0;
            string prizeText = langIndex == 1 ? "Incentive" : "حافز";
            string punishmentText = langIndex == 1 ? "Penalty" : "جزاء";

            string query = $@"
                              SELECT 
                                    tbl_prizes_punishments.No,
                                    tbl_employees.EmpName,
                                    FORMAT(tbl_prizes_punishments.Date, 'yyyy/MM/dd') AS Date,
                                    tbl_prizes_punishments.IsPrize,
                                    CASE tbl_prizes_punishments.IsPrize 
                                        WHEN 1 THEN N'{prizeText}' 
                                        WHEN 0 THEN N'{punishmentText}'
                                    END AS status,
                                    tbl_prizes_punishments.Value,
                                    tbl_prizes_punishments.Reason,
                                    tbl_users.user_name,
                                    tbl_prizes_punishments.IsDeleted
                              FROM  tbl_prizes_punishments INNER JOIN
                                    tbl_employees ON tbl_prizes_punishments.EmployeeId = tbl_employees.ID And tbl_prizes_punishments.SysK = tbl_employees.SysK INNER JOIN
                                    tbl_users ON tbl_prizes_punishments.UserId = tbl_users.Id And tbl_prizes_punishments.SysK = tbl_users.SysK
                              WHERE tbl_prizes_punishments.IsDeleted <> 1 AND tbl_prizes_punishments.SysK = '{SysK}' {where}
                              ORDER BY tbl_prizes_punishments.No DESC";

            string reportName = "PrizesPunishments_AR.rpt";
            string reportTitle = "تقرير الحوافز و الجزاءات";

            if (langIndex == 1)
            {
                reportName = "PrizesPunishment_En.rpt";
                reportTitle = "Incentives and Rewards Report";
            }

            var parameters = new Dictionary<string, object>
            {
                { "Prize", prize },
                { "Punishment", punishment }
            };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = parameters
            };
        }

        // ======================= استهلاك الموظفين =======================

        public async Task<int> GetEmployeeConsumptionNoAsync()
        {
            return (await Db.tbl_employees_consumptions
                .Where(x => x.SysK == SysK && (BranchId == 0 || x.tbl_casher_sessions.Branch_Id == BranchId))
                .Select(x => (int?)x.No)
                .MaxAsync() ?? 0) + 1;
        }

        public async Task<PagedResponse<EmployeesConsumptionsVM, EmployeeAdvanceSummary>> GetAllEmployeesConsumptionAsync(PaginationDTO dto, EmployeeConsumptionSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new EmployeeConsumptionSM();

            var query = Db.tbl_employees_consumptions
                 .Where(c => c.IsDeleted != true && c.SysK == SysK)
                 .Select(c => new
                 {
                     c.Id,
                     c.No,
                     c.Date,
                     c.Notes,
                     EmployeeName = c.tbl_employees.EmpName,
                     CasherName = c.tbl_users.user_name,
                     BranchName = c.tbl_branches.branch_name,
                     c.CasherId,
                     c.SessionId,
                     c.BranchId,
                     c.EmployeeId,
                     TotalConsumption = c.tbl_employees_consumption_details.Where(p => p.IsDeleted != true)
                     .Select(d => (decimal?)(d.Price ?? d.tbl_product.PriceList) * (decimal?)(d.Quantity ?? 1)).Sum() ?? 0
                 });

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.EmployeeName.Contains(search) || p.No.ToString().Contains(search) || p.CasherName.Contains(search));
            }

            if (sm.FromDate != null)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                query = query.Where(q => q.Date >= sm.FromDate);
            }

            if (sm.ToDate != null)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                query = query.Where(q => q.Date <= sm.ToDate);
            }

            if (!string.IsNullOrEmpty(sm.userId))
                query = query.Where(q => q.CasherId == sm.userId);

            if (!string.IsNullOrEmpty(sm.EmployeeId))
                query = query.Where(q => q.EmployeeId == sm.EmployeeId);

            if (!string.IsNullOrEmpty(sm.SessionId))
                query = query.Where(q => q.SessionId == sm.SessionId);

            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                query = query.Where(p => p.BranchId == sm.BranchId.Value);
            }

            var totalCounts = await query.CountAsync();

            decimal final = await query
                .Select(s => s.TotalConsumption)
                .DefaultIfEmpty(0)
                .SumAsync();

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("No", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("EmployeeName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.EmployeeName)
                        : query.OrderByDescending(p => p.EmployeeName);
                }
                else if (sortingDto.ColumnName.Equals("Date", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Date", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("TotalConsumption", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.TotalConsumption)
                        : query.OrderByDescending(p => p.TotalConsumption);
                }
                else if (sortingDto.ColumnName.Equals("CasherName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.CasherName)
                        : query.OrderByDescending(p => p.CasherName);
                }
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.BranchName)
                        : query.OrderByDescending(p => p.BranchName);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.No);
            }

            var projectedQuery = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(p => new EmployeesConsumptionsVM
                {
                    Id = p.Id,
                    No = p.No,
                    EmployeeName = p.EmployeeName,
                    Date = p.Date,
                    CasherName = p.CasherName,
                    Notes = p.Notes,
                    BranchName = p.BranchName,
                    TotalConsumption = p.TotalConsumption,
                }).ToListAsync();

            var summary = new EmployeeAdvanceSummary
            {
                Final = (decimal?)final
            };

            return PagedResponse<EmployeesConsumptionsVM, EmployeeAdvanceSummary>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public async Task<EmployeeConsumptionInfoVM> GetEmployeeConsumptionByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            // 1. جلب الاستهلاك مع بيانات الموظف والفرع والكاشير باستخدام Include
            var consumption = await Db.tbl_employees_consumptions
                .Include(c => c.tbl_employees)
                .Include(c => c.tbl_branches)
                .Include(c => c.tbl_users)
                .FirstOrDefaultAsync(c => c.Id == id && c.IsDeleted != true && c.SysK == SysK);

            if (consumption == null)
                throw new NotFoundException(Messages.EmployeeConsumptionNotFound);

            // ================= Stock Permission =================
            var perm = await Db.tbl_stock_permissions
                .FirstOrDefaultAsync(p => p.ConstraintRowId == id && p.IsDeleted != true && p.SysK == SysK);

            // ================= Details =================
            var details = await Db.tbl_employees_consumption_details
                .Include(d => d.tbl_product)
                .Include(d => d.tbl_component)
                .Where(d => d.ConsumptionId == id && d.IsDeleted != true && d.SysK == SysK)
                .ToListAsync();

            var result = new EmployeeConsumptionInfoVM
            {
                No = consumption.No,
                EmployeeName = consumption.tbl_employees?.EmpName ?? "غير محدد",
                BranchName = consumption.tbl_branches?.branch_name ?? "غير محدد",
                CasherName = consumption.tbl_users?.user_name ?? "غير محدد",
                Date = consumption.Date?.ToString("yyyy/MM/dd"),
                Time = consumption.Date?.ToString("HH:mm"),
                Notes = consumption.Notes,
                StoreName = perm?.store_id,
                Details = details.Select(d => new EmployeeConsumptionDetailVM
                {
                    RowNo = d.No,
                    IsItem = d.ProductId != null,
                    ItemId = d.ProductId != null
                           ? (d.ProductId)
                           : (d.ComponentId),
                    ItemName = d.ProductId != null
                           ? (d.tbl_product?.Name ?? "منتج غير معروف")
                           : (d.tbl_component?.Name ?? "مكون غير معروف"),
                    Quantity = d.Quantity ?? 0,
                    UnitId = d.UnitId,
                    UnitName = d.tbl_units.Name,
                    Price = d.Price ?? 0,
                }).ToList()
            };

            return result;
        }

        public EmployeeConsumptionInfoVM GetEmployeeConsumptionById(string consumptionId)
        {
            if (string.IsNullOrWhiteSpace(consumptionId))
                return null;

            var result = Db.tbl_employees_consumptions
            .Where(p => p.Id == consumptionId &&
                        p.IsDeleted != true &&
                        p.SysK == SysK)
            .Select(p => new
            {
                p.No,
                EmployeeName = p.tbl_employees.EmpName,
                BranchName = p.tbl_branches.branch_name,
                p.Notes,
                p.Date,
                CasherName = p.tbl_users.user_name,
                Details = p.tbl_employees_consumption_details
                    .Where(x => x.IsDeleted != true &&
                                x.SysK == SysK)
                    .OrderBy(x => x.No)
                    .Select(x => new EmployeeConsumptionDetailVM
                    {
                        RowNo = x.No,
                        Quantity = x.Quantity ?? 0,

                        UnitName = x.ProductId != null
                            ? x.tbl_product.tbl_units.Name
                            : x.tbl_component.tbl_units.Name,

                        Price = x.ProductId != null
                            ? (x.Price ?? x.tbl_product.PriceList)
                            : (x.tbl_component.Price ?? 0),

                        ItemName = x.ProductId != null
                            ? x.tbl_product.Name
                            : x.tbl_component.Name
                    }).ToList()
            })
            .AsEnumerable()
            .Select(p => new EmployeeConsumptionInfoVM
            {
                No = p.No,
                EmployeeName = p.EmployeeName,
                BranchName = p.BranchName,
                Notes = p.Notes,
                Time = p.Date?.ToShortTimeString() ?? "",
                Date = p.Date?.ToLongDateString() ?? "",
                CasherName = p.CasherName,
                StoreName = "",
                Details = p.Details
            })
            .FirstOrDefault();

            return result;
        }

        public async Task<tbl_employees_consumptions> AddEditEmployeeConsumptionAsync(EmployeeConsumptionDTO dto, bool print)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (string.IsNullOrEmpty(dto.EmployeeId)) return null;
            if (string.IsNullOrEmpty(dto.SessionId))
            {
                return null;
            }

            var serverChanges = new List<ServerChangeDTO>();

            using (var db = new Entities(Uow.CS))
            using (var tr = db.Database.BeginTransaction())
            {
                try
                {
                    // ================= Main Consumption =================
                    var consumption = string.IsNullOrEmpty(dto.Id)
                        ? new tbl_employees_consumptions { Id = Guid.NewGuid().ToString(), SysK = SysK }
                        : await db.tbl_employees_consumptions.FindAsync(dto.Id, SysK);

                    bool isNew = consumption == null || string.IsNullOrEmpty(dto.Id);
                    if (isNew)
                    {
                        consumption = new tbl_employees_consumptions
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = await GetEmployeeConsumptionNoAsync(),
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            IsDeleted = false,
                            SessionId = dto.SessionId,
                            SysK = SysK
                        };
                        db.tbl_employees_consumptions.Add(consumption);
                    }
                    else
                    {
                        consumption.LastModifiedDate = DateTime.Now;
                        consumption.LastActionUserId = UserId;
                    }

                    consumption.BranchId = dto.BranchId;
                    consumption.CasherId = UserId;
                    consumption.Date = DateTime.Now;
                    consumption.EmployeeId = dto.EmployeeId;
                    consumption.Notes = dto.Notes;

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isNew ? ServerAction.Insert : ServerAction.Update,
                        tableName = "tbl_employees_consumptions",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", consumption.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    await db.SaveChangesAsync();

                    // ================= Stock Permission =================
                    var existingPerm = await db.tbl_stock_permissions
                        .FirstOrDefaultAsync(p => p.ConstraintRowId == consumption.Id && p.IsDeleted != true && p.SysK == SysK);

                    var perm = string.IsNullOrEmpty(existingPerm?.Id)
                        ? new tbl_stock_permissions
                        {
                            Id = Guid.NewGuid().ToString(),
                            SysK = SysK,
                            No = (await Db.tbl_stock_permissions
                            .Where(x => x.SysK == SysK)
                            .Select(x => (int?)x.No)
                            .MaxAsync() ?? 0) + 1,
                            branch_id = dto.BranchId,
                            date = DateTime.Now,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                        }
                        : existingPerm;

                    perm.ConstraintTypeId = 11;
                    perm.ConstraintRowId = consumption.Id;
                    perm.store_id = dto.StoreId; // جاي من DTO
                    perm.store_manager = await db.tbl_stores.Where(s => s.Id == dto.StoreId && s.SysK == SysK)
                                                            .Select(s => s.store_resident)
                                                            .FirstOrDefaultAsync() ?? "";
                    perm.type = "اذن صرف";
                    perm.SessionId = consumption.SessionId;
                    perm.LastModifiedDate = DateTime.Now;
                    perm.LastActionUserId = UserId;
                    perm.IsDeleted = false;

                    if (isNew) db.tbl_stock_permissions.Add(perm);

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

                    await db.SaveChangesAsync();

                    // ================= Consumption Details =================
                    var existingDetails = await db.tbl_employees_consumption_details
                        .Where(d => d.ConsumptionId == consumption.Id && d.IsDeleted != true && d.SysK == SysK)
                        .ToListAsync();

                    foreach (var dtoDetail in dto.Details)
                    {
                        var detail = existingDetails.FirstOrDefault(d => d.Id == dtoDetail.Id);
                        bool isNewDetail = detail == null;

                        if (isNewDetail)
                        {
                            detail = new tbl_employees_consumption_details
                            {
                                Id = Guid.NewGuid().ToString(),
                                ConsumptionId = consumption.Id,
                                CreatedDate = DateTime.Now,
                                CreatedUserId = UserId,
                                IsDeleted = false,
                                SysK = SysK
                            };
                            db.tbl_employees_consumption_details.Add(detail);
                        }
                        else
                        {
                            existingDetails.Remove(detail);
                            detail.LastModifiedDate = DateTime.Now;
                            detail.LastActionUserId = UserId;
                        }

                        detail.No = dtoDetail.RowNo;
                        detail.ComponentId = dtoDetail.IsItem ? null : dtoDetail.Id;
                        detail.ProductId = dtoDetail.IsItem ? dtoDetail.Id : null;
                        detail.Quantity = dtoDetail.Quantity;
                        detail.UnitId = dtoDetail.UnitId;
                        detail.Price = dtoDetail.Price;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = isNewDetail ? ServerAction.Insert : ServerAction.Update,
                            tableName = "tbl_employees_consumption_details",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", detail.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });

                        // ================= Stock Permission Info =================
                        var unit = await db.tbl_units
                            .FirstOrDefaultAsync(x =>
                                x.Id == dtoDetail.UnitId &&
                                x.SysK == SysK &&
                                x.IsDeleted != true);

                        decimal factor = unit?.QuantityFromParent ?? 1;

                        var info = new tbl_stock_permissions_info
                        {
                            Id = Guid.NewGuid().ToString(),
                            stock_permission_id = perm.Id,
                            ItemId = dtoDetail.IsItem ? dtoDetail.Id : null,
                            component_Id = dtoDetail.IsItem ? null : dtoDetail.Id,
                            No = dtoDetail.RowNo,
                            TrxUnitId = dtoDetail.UnitId,
                            TransactionId = detail.Id,

                            stock_in = 0,
                            stock_out = Convert.ToDouble(dtoDetail.Quantity * factor),

                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            IsDeleted = false,
                            SysK = SysK
                        };

                        db.tbl_stock_permissions_info.Add(info);

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_stock_permissions_info",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", info.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    // ================= Deleted Details =================
                    foreach (var oldDetail in existingDetails)
                    {
                        oldDetail.IsDeleted = true;
                        oldDetail.LastModifiedDate = DateTime.Now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_employees_consumption_details",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", oldDetail.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    await db.SaveChangesAsync();
                    tr.Commit();

                    // ================= ServerChanges After Commit =================
                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    // ================= Insert Log =================
                    await Task.Run(() =>
                    {
                        f.InsertIntoLog(
                            "tbl_employees_consumptions",
                            "شاشة استهلاك موظف",
                            "اضافة/تعديل",
                            $"تم حفظ استهلاك الموظف رقم {consumption.No}",
                            null,
                            null,
                            consumption.Id,
                            UserId,
                            SessionId,
                            Uow.SysK
                        );
                    });

                    return consumption;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteEmployeeConsumptionAsync(string id)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var obj = await Db.tbl_employees_consumptions
                                        .FirstOrDefaultAsync(x => x.Id == id && x.SysK == SysK && x.IsDeleted != true);

                    if (obj == null)
                        throw new Exception(Messages.EmployeeConsumptionNotFound);

                    // ================== Soft Delete ==================
                    obj.IsDeleted = true;
                    obj.LastActionUserId = UserId;
                    obj.LastModifiedDate = DateTime.Now;
                    // =================================================

                    // حذف التفاصيل
                    var details = await Db.tbl_employees_consumption_details
                        .Where(x => x.ConsumptionId == obj.Id && x.IsDeleted != true && x.SysK == SysK)
                        .ToListAsync();

                    foreach (var d in details)
                    {
                        d.IsDeleted = true;
                        d.LastModifiedDate = DateTime.Now;
                        d.LastActionUserId = UserId;

                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            tableName = "tbl_employees_consumption_details",
                            action = ServerAction.Delete,
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", d.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    await storeBusiness.DeleteStockPermissionByConstraintAsync(obj.Id, 11);

                    await Db.SaveChangesAsync();

                    tr.Commit(); // ✅ Commit الأول

                    // ================== Server Changes ==================
                    var sc = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_employees_consumptions",
                        action = ServerAction.Delete,
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };
                    ServerChanges.SaveServerChanges(sc);
                    // ====================================================

                    // ================== Insert Log ==================
                    f.InsertIntoLog(
                        "tbl_employees_consumptions",
                        "سجل استهلاك الموظفين",
                        "حذف",
                        "حذف بيان استهلاك الموظف رقم " + obj.No,
                        null,
                        null,
                        obj.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

                    // =================================================

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public ReportDTO GetEmployeeConsumptionsReport(
        DateTime? fromDate,
        DateTime? toDate,
        string employeeId,
        string casherId,
        int langIndex)
        {
            string where = "";

            if (fromDate != null)
            {
                fromDate = DateFilterHelper.NormalizeFrom(fromDate);
                where += $" AND tbl_employees_consumptions.Date >= '{fromDate.Value:yyyy/MM/dd}'";
            }

            if (toDate != null)
            {
                toDate = DateFilterHelper.NormalizeTo(toDate);
                where += $" AND tbl_employees_consumptions.Date <= '{toDate.Value:yyyy/MM/dd}'";
            }

            if (!string.IsNullOrEmpty(employeeId))
                where += $" AND tbl_employees_consumptions.EmployeeId = N'{employeeId}'";

            if (!string.IsNullOrEmpty(casherId))
                where += $" AND tbl_employees_consumptions.CasherId = N'{casherId}'";
            string sqlCulture = langIndex == 1 ? "en-US" : "ar-EG";
            string query = $@"
                             SELECT 
                                   tbl_employees_consumptions.No,
                                   tbl_employees.EmpName,
                                   FORMAT(tbl_employees_consumptions.Date, 'yyyy/MM/dd hh:mm tt','{sqlCulture}' ) AS [Date],
                                   tbl_employees_consumptions.Notes,
                                   tbl_users.user_name,
                                   tbl_employees_consumptions.IsDeleted
                             FROM  tbl_employees_consumptions INNER JOIN
					        	   tbl_users ON tbl_employees_consumptions.CasherId = tbl_users.Id And  tbl_employees_consumptions.SysK = tbl_users.SysK INNER JOIN
					        	   tbl_employees ON tbl_employees_consumptions.EmployeeId = tbl_employees.ID And tbl_employees_consumptions.SysK = tbl_employees.SysK
                             WHERE tbl_employees_consumptions.IsDeleted <> 1 AND tbl_employees_consumptions.SysK = '{SysK}' {where}";

            string reportName = "EmployeeConsumptions_AR.rpt";
            string reportTitle = "تقرير استهلاك الموظفين";

            if (langIndex == 1)
            {
                reportName = "EmployeeConsumptions_EN.rpt";
                reportTitle = "Employee Consumptions Report";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle
            };
        }

        // ======================= كشف حساب موظف =======================

        public async Task<EmployeeStatementResultVM> GetEmployeeStatementAsync(string employeeId, DateTime? startDate = null, DateTime? endDate = null)
        {
            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentNullException(nameof(employeeId), Messages.ItemMustBeSelectedFirst);

            if (startDate != null)
                startDate = DateFilterHelper.NormalizeFrom(startDate);

            if (endDate != null)
                endDate = DateFilterHelper.NormalizeTo(endDate);

            var empName = await Db.tbl_employees
                .Where(e => e.Id == employeeId && e.SysK == SysK && e.IsDeleted != true)
                .Select(e => e.EmpName)
                .FirstOrDefaultAsync() ?? "";

            string query = @"
                -- ===================== السلف =====================
                SELECT 
                    A.Id,
                    A.Date,
                    A.No AS OperationNo,
                    N'" + Messages.EmployeeAdvance_Statement + @"' + ISNULL(' - ' + A.Notes, '') AS Statement,
                    CAST(NULL AS NVARCHAR(50)) AS UnitName,
                    CONVERT(DECIMAL(18, 4), 0) AS Quantity,
                    CONVERT(DECIMAL(18, 4), 0) AS Price,
                    CONVERT(DECIMAL(18, 4), 0) AS Creditor,
                    CONVERT(DECIMAL(18, 4), A.Value) AS Depitor,
                    CONVERT(DECIMAL(18, 4), 0) AS Balance
                FROM tbl_employee_advences A
                WHERE (A.EmployeeId = @EmpId OR @EmpId IS NULL)
                  AND (A.SysK = @SysK OR @SysK IS NULL)
                  AND (A.IsDeleted <> 1 OR A.IsDeleted IS NULL)

                UNION ALL

                -- ===================== المدفوعات =====================
                SELECT 
                    P.Id,
                    P.Date,
                    P.No AS OperationNo,
                    N'" + Messages.EmployeePayment + @"' + ISNULL(' - ' + P.Notes, '') AS Statement,
                    CAST(NULL AS NVARCHAR(50)) AS UnitName,
                    CONVERT(DECIMAL(18, 4), 0) AS Quantity,
                    CONVERT(DECIMAL(18, 4), 0) AS Price,
                    CONVERT(DECIMAL(18, 4), P.Value) AS Creditor,
                    CONVERT(DECIMAL(18, 4), 0) AS Depitor,
                    CONVERT(DECIMAL(18, 4), 0) AS Balance
                FROM tbl_employees_payments P
                WHERE (P.EmployeeId = @EmpId OR @EmpId IS NULL)
                  AND (P.SysK = @SysK OR @SysK IS NULL)
                  AND (P.IsDeleted <> 1 OR P.IsDeleted IS NULL)

                UNION ALL

                -- ===================== الحوافز والجزاءات =====================
                SELECT 
                    PR.ID AS Id,
                    PR.Date,
                    PR.No AS OperationNo,
                    CASE 
                        WHEN PR.IsPrize = 1 THEN N'" + Messages.EmployeeIncentive + @"'
                        ELSE N'" + Messages.EmployeePenalty + @"'
                    END + ISNULL(' - ' + PR.Reason, '') AS Statement,
                    CAST(NULL AS NVARCHAR(50)) AS UnitName,
                    CONVERT(DECIMAL(18, 4), 0) AS Quantity,
                    CONVERT(DECIMAL(18, 4), 0) AS Price,
                    CONVERT(DECIMAL(18, 4), CASE WHEN PR.IsPrize = 1 THEN PR.Value ELSE 0 END) AS Creditor,
                    CONVERT(DECIMAL(18, 4), CASE WHEN PR.IsPrize = 0 THEN PR.Value ELSE 0 END) AS Depitor,
                    CONVERT(DECIMAL(18, 4), 0) AS Balance
                FROM tbl_prizes_punishments PR
                WHERE (PR.EmployeeId = @EmpId OR @EmpId IS NULL)
                  AND (PR.SysK = @SysK OR @SysK IS NULL)
                  AND (PR.IsDeleted <> 1 OR PR.IsDeleted IS NULL)

                ORDER BY Date; ";

            var empParam = new SqlParameter("@EmpId", (object)employeeId ?? DBNull.Value);
            var sysParam = new SqlParameter("@SysK", (object)SysK ?? DBNull.Value);

            var rawList = await Db.Database.SqlQuery<EmployeeStatmentRaw>(query, empParam, sysParam).ToListAsync();

            var filteredList = rawList
                .Where(p => (startDate == null || p.Date >= startDate) && (endDate == null || p.Date <= endDate))
                .OrderBy(p => p.Date)
                .ToList();

            decimal runningBalance = 0;
            decimal totalDepits = 0;
            decimal totalCredits = 0;

            var transactions = new List<EmployeeAccountVM>();

            foreach (var item in filteredList)
            {
                decimal dep = item.Depitor ?? 0;
                decimal cred = item.Creditor ?? 0;

                runningBalance += (dep - cred);
                totalDepits += dep;
                totalCredits += cred;

                transactions.Add(new EmployeeAccountVM
                {
                    Id = item.Id,
                    Date = item.Date,
                    OperationNo = item.OperationNo?.ToString() ?? "",
                    Statement = item.Statement,
                    Depitor = Math.Round(dep, 2),
                    Creditor = Math.Round(cred, 2),
                    Balance = Math.Round(runningBalance, 2)
                });
            }

            return new EmployeeStatementResultVM
            {
                EmployeeId = employeeId,
                EmployeeName = empName,
                StartDate = startDate,
                EndDate = endDate,
                TotalDepits = Math.Round(totalDepits, 2),
                TotalCredits = Math.Round(totalCredits, 2),
                FinalBalance = Math.Round(runningBalance, 2),
                Transactions = transactions
            };
        }

        public ReportDTO GetEmployeeStatementReport(string employeeId, DateTime? fromDate, DateTime? toDate, int langIndex, string imageBasePath = "")
        {
            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentNullException(nameof(employeeId), Messages.ItemMustBeSelectedFirst);

            string whereAdv = "";
            string wherePay = "";
            string wherePr = "";

            if (fromDate != null)
            {
                fromDate = DateFilterHelper.NormalizeFrom(fromDate);
                string fromStr = fromDate.Value.ToString("yyyy-MM-dd HH:mm:ss");

                whereAdv += $" AND A.Date >= '{fromStr}'";
                wherePay += $" AND P.Date >= '{fromStr}'";
                wherePr += $" AND PR.Date >= '{fromStr}'";
            }

            if (toDate != null)
            {
                toDate = DateFilterHelper.NormalizeTo(toDate);
                string toStr = toDate.Value.ToString("yyyy-MM-dd HH:mm:ss");

                whereAdv += $" AND A.Date <= '{toStr}'";
                wherePay += $" AND P.Date <= '{toStr}'";
                wherePr += $" AND PR.Date <= '{toStr}'";
            }

            // 1. الاستعلام المدمج بالكامل لملء جدول التقرير
            string query = $@"
                -- ===================== السلف =====================
                SELECT 
                    A.Id,
                    A.Date,
                    A.No AS OperationNo,
                    N'{Messages.EmployeeAdvance_Statement}' + ISNULL(' - ' + A.Notes, '') AS Statement,
                    CONVERT(DECIMAL(18, 4), 0) AS creditor,
                    CONVERT(DECIMAL(18, 4), A.Value) AS depitor
                FROM tbl_employee_advences A
                WHERE A.EmployeeId = N'{employeeId}'
                  AND A.SysK = '{SysK}'
                  AND ISNULL(A.IsDeleted, 0) <> 1
                  {whereAdv}

                UNION ALL

                -- ===================== المدفوعات =====================
                SELECT 
                    P.Id,
                    P.Date,
                    P.No AS OperationNo,
                    N'{Messages.EmployeePayment}' + ISNULL(' - ' + P.Notes, '') AS Statement,
                    CONVERT(DECIMAL(18, 4), P.Value) AS creditor,
                    CONVERT(DECIMAL(18, 4), 0) AS depitor
                FROM tbl_employees_payments P
                WHERE P.EmployeeId = N'{employeeId}'
                  AND P.SysK = '{SysK}'
                  AND ISNULL(P.IsDeleted, 0) <> 1
                  {wherePay}

                ORDER BY Date; ";

            // 2. حساب الإجماليات والرصيد بنفس المنطق
            DataTable dt = f.GetDataTable(query);

            decimal totalDepits = 0;
            decimal totalCredits = 0;

            foreach (DataRow row in dt.Rows)
            {
                totalDepits += row["depitor"] != DBNull.Value ? Convert.ToDecimal(row["depitor"]) : 0;
                totalCredits += row["creditor"] != DBNull.Value ? Convert.ToDecimal(row["creditor"]) : 0;
            }

            decimal balance = totalDepits - totalCredits;

            // 3. جلب بيانات الشركة، الفرع، والموظف
            var company = Db.tbl_Company.FirstOrDefault();
            var branch = Db.tbl_branches.FirstOrDefault(p => p.Id == BranchId && p.SysK == SysK);
            var emp = Db.tbl_employees.FirstOrDefault(p => p.Id == employeeId && p.SysK == SysK);

            // مسار الشعار
            string logoImagePath = "";
            if (!string.IsNullOrWhiteSpace(company?.LogoUrl))
            {
                try
                {
                    string fullPath = Path.IsPathRooted(company.LogoUrl)
                        ? company.LogoUrl
                        : Path.Combine(string.IsNullOrEmpty(imageBasePath) ? AppDomain.CurrentDomain.BaseDirectory : imageBasePath, company.LogoUrl);

                    if (File.Exists(fullPath))
                    {
                        logoImagePath = fullPath;
                    }
                }
                catch
                {
                    logoImagePath = "";
                }
            }

            // 4. تحديد اسم الملف والعنوان
            string reportName = "EmployeeStatement.rpt";
            string reportTitle = "كشف حساب موظف";

            if (langIndex == 1)
            {
                reportName = "EmployeeStatement_EN.rpt";
                reportTitle = "Employee Statement Report";
            }

            // 5. قاموس البرامترات
            var pairs = new Dictionary<string, object>
            {
                { "CompanyName", company?.branch_name ?? "" },
                { "BranchAddress", branch?.branch_address ?? "" },
                { "BranchMobile", (branch?.branch_mobile + " - " + branch?.branch_mobile2) ?? "" },
                { "EmpName", emp?.EmpName ?? "" },
                { "StartDate", fromDate?.ToLongDateString() ?? "" },
                { "EndDate", toDate?.ToLongDateString() ?? "" },
                { "ImageUrl", logoImagePath },
                { "totalDepits", f.formatdecimals(totalDepits) },
                { "TotalCredits", f.formatdecimals(totalCredits) },
                { "TotalBalnce", f.formatdecimals(balance) }
            };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = pairs
            };
        }

        // ======================= ارصدة الموظفين =======================

        // ======================= ارصدة الموظفين =======================

        public ReportDTO GetEmployeeBalancesReport(EmployeeReportFilterDTO filter, int langIndex, string imageBasePath = "")
        {
            string dateFilterAdv = "";
            string dateFilterPay = "";
            string dateFilterPrize = "";
            string branchFilter = "";
            string employeeFilter = "";

            var parameters = new List<SqlParameter>
    {
        new SqlParameter("@SysK", SysK)
    };

            if (filter.StartDate != null)
            {
                var fromDate = DateFilterHelper.NormalizeFrom(filter.StartDate);
                parameters.Add(new SqlParameter("@StartDate", fromDate.Value));
                dateFilterAdv += " AND A.Date >= @StartDate ";
                dateFilterPay += " AND P.Date >= @StartDate ";
                dateFilterPrize += " AND PR.Date >= @StartDate ";
            }

            if (filter.EndDate != null)
            {
                var toDate = DateFilterHelper.NormalizeTo(filter.EndDate);
                parameters.Add(new SqlParameter("@EndDate", toDate.Value));
                dateFilterAdv += " AND A.Date <= @EndDate ";
                dateFilterPay += " AND P.Date <= @EndDate ";
                dateFilterPrize += " AND PR.Date <= @EndDate ";
            }

            if (filter.BranchId.HasValue && filter.BranchId.Value > 0)
            {
                branchFilter = " AND E.BranchId = @BranchId ";
                parameters.Add(new SqlParameter("@BranchId", filter.BranchId.Value));
            }

            if (!string.IsNullOrEmpty(filter.EmployeeId))
            {
                employeeFilter = " AND E.ID = @EmployeeId ";
                parameters.Add(new SqlParameter("@EmployeeId", filter.EmployeeId));
            }

            if (!string.IsNullOrEmpty(filter.EmployeeName))
            {
                employeeFilter += " AND E.EmpName LIKE '%' + @EmployeeName + '%' ";
                parameters.Add(new SqlParameter("@EmployeeName", filter.EmployeeName));
            }

            string query = $@"
        SELECT 
            E.ID,
            E.EmpName,
            B.branch_name AS BranchName,
            
            -- 1. إجمالي المدين (السلف + الجزاءات)
            CONVERT(DECIMAL(18, 4), 
                ISNULL((
                    SELECT SUM(A.Value) 
                    FROM tbl_employee_advences A 
                    WHERE A.EmployeeId = E.ID 
                      AND A.SysK = @SysK
                      AND (A.IsDeleted <> 1 OR A.IsDeleted IS NULL)
                      {dateFilterAdv}
                ), 0) + 
                ISNULL((
                    SELECT SUM(PR.Value) 
                    FROM tbl_prizes_punishments PR 
                    WHERE PR.EmployeeId = E.ID 
                      AND PR.SysK = @SysK
                      AND PR.IsPrize = 0
                      AND (PR.IsDeleted <> 1 OR PR.IsDeleted IS NULL)
                      {dateFilterPrize}
                ), 0)
            ) AS TotalDepits,

            -- 2. إجمالي الدائن (المدفوعات + الحوافز)
            CONVERT(DECIMAL(18, 4), 
                ISNULL((
                    SELECT SUM(P.Value)
                    FROM tbl_employees_payments P
                    WHERE P.EmployeeId = E.ID 
                      AND P.SysK = @SysK
                      AND (P.IsDeleted <> 1 OR P.IsDeleted IS NULL)
                      {dateFilterPay}
                ), 0) + 
                ISNULL((
                    SELECT SUM(PR.Value) 
                    FROM tbl_prizes_punishments PR 
                    WHERE PR.EmployeeId = E.ID 
                      AND PR.SysK = @SysK
                      AND PR.IsPrize = 1
                      AND (PR.IsDeleted <> 1 OR PR.IsDeleted IS NULL)
                      {dateFilterPrize}
                ), 0)
            ) AS TotalCredits

        FROM tbl_employees E
        LEFT JOIN tbl_branches B 
            ON E.BranchId = B.Id AND B.SysK = @SysK
        WHERE E.SysK = @SysK
          AND (E.IsDeleted <> 1 OR E.IsDeleted IS NULL)
          {branchFilter}
          {employeeFilter}
        ORDER BY E.EmpName; ";

            // جلب البيانات مع تمرير الباراميترات كـ List مباشرة
            DataTable dt = f.GetDataTable(query, parameters);

            if (!dt.Columns.Contains("Balance"))
                dt.Columns.Add("Balance", typeof(decimal));

            decimal totalDepits = 0;
            decimal totalCredits = 0;

            foreach (DataRow row in dt.Rows)
            {
                decimal dep = row["TotalDepits"] != DBNull.Value ? Convert.ToDecimal(row["TotalDepits"]) : 0;
                decimal cred = row["TotalCredits"] != DBNull.Value ? Convert.ToDecimal(row["TotalCredits"]) : 0;
                row["Balance"] = dep - cred;

                totalDepits += dep;
                totalCredits += cred;
            }

            decimal totalBalance = totalDepits - totalCredits;

            var company = Db.tbl_Company.FirstOrDefault();
            var branch = Db.tbl_branches.FirstOrDefault(p => p.Id == BranchId && p.SysK == SysK);

            string logoImagePath = "";
            if (!string.IsNullOrWhiteSpace(company?.LogoUrl))
            {
                try
                {
                    string fullPath = Path.IsPathRooted(company.LogoUrl)
                        ? company.LogoUrl
                        : Path.Combine(string.IsNullOrEmpty(imageBasePath) ? AppDomain.CurrentDomain.BaseDirectory : imageBasePath, company.LogoUrl);

                    if (File.Exists(fullPath))
                    {
                        logoImagePath = fullPath;
                    }
                }
                catch
                {
                    logoImagePath = "";
                }
            }

            string reportName = langIndex == 1 ? "EmployeeBalacneReport_EN.rpt" : "EmployeeBalacneReport.rpt";
            string reportTitle = langIndex == 1 ? "Employee Balances Report" : "تقرير أرصدة الموظفين";

            var branchMobiles = new[] { branch?.branch_mobile, branch?.branch_mobile2 }
                .Where(s => !string.IsNullOrWhiteSpace(s));

            var pairs = new Dictionary<string, object>
    {
        { "CompanyName", company?.branch_name ?? "" },
        { "BranchAddress", branch?.branch_address ?? "" },
        { "BranchMobile", string.Join(" - ", branchMobiles) },
        { "StartDate", filter.StartDate?.ToLongDateString() ?? "" },
        { "EndDate", filter.EndDate?.ToLongDateString() ?? "" },
        { "ImageUrl", logoImagePath },
        { "TotalDepits", f.formatdecimals(totalDepits) },
        { "TotalCredits", f.formatdecimals(totalCredits) },
        { "TotalBalance", f.formatdecimals(totalBalance) }
    };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = pairs,
                DataTable = dt
            };
        }

    }
}
