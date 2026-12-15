using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Helpers;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Sync;
using OneClickBusiness.VM;
using OneClickData;
using OneClickData.Extentions;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickBusiness.Business
{
    public class VendorBusiness : BaseService
    {
        MoneySafesBusiness moneyTrx = null;
        MoneySafeTransacionsBusiness moneyTrxBus = null;
        ClientsBusiness clientsBusiness = null;
        Functions f = new Functions();

        public VendorBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            moneyTrx = new MoneySafesBusiness(uow);
            moneyTrxBus = new MoneySafeTransacionsBusiness(uow);
            clientsBusiness = new ClientsBusiness(uow);
        }

        // ======================= الموردين =======================

        public async Task<int> GetVendorNoAsync()
        {
            return (await Db.tbl_clients
                .Where(x =>
                    x.Is_vendor == true &&
                    x.SysK == SysK)
                .Select(x => (int?)x.client_no)
                .MaxAsync() ?? 0) + 1;
        }

        public async Task<PagedResponse<VendorVM>> GetAllAsync(PaginationDTO dto, VendorSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new VendorSM();

            var query = Db.tbl_clients.Where(c => (c.Is_vendor == true) && (c.Is_Deleted ?? false) != true && c.IsDeleted != true && c.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(x => x.client_name.Contains(search));
            }

            if (sm != null)
            {
                if (!string.IsNullOrEmpty(sm.Phone))
                    query = query.Where(p => p.client_phone.Contains(sm.Phone));

                if (sm.FromNum != null)
                    query = query.Where(p => p.client_no >= sm.FromNum);

                if (sm.ToNum != null)
                    query = query.Where(p => p.client_no <= sm.ToNum);

                if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
                    query = query.Where(x => x.branch_id == sm.BranchId.Value);
            }

            var totalCounts = await query.CountAsync();

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("client_no", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("client_name", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Phone", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("client_phone", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Resident", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("client_resident", sortingDto.Dir);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.client_no);
            }

            var data = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            List<VendorVM> CasherSessionsVMs = new List<VendorVM>();
            foreach (var item in data)
            {
                var lastBill = await Db.tbl_SaleBills.Where(p => p.Client_Id == item.Id && p.SysK == SysK).OrderByDescending(p => p.Count).FirstOrDefaultAsync();
                var vendorVM = new VendorVM()
                {
                    Id = item.Id,
                    No = item.client_no,
                    Name = item.client_name,
                    Phone = item.client_phone,
                    Email = item.client_email,
                    Address = item.client_address,
                    OpenBalance = item.OpenBalance,
                    TradeNo = item.trade_no,
                    Resident = item.client_resident,
                    Notes = item.description,
                    LastBillDate = lastBill?.Date,
                    BranchName = item.tbl_branches.branch_name
                };
                CasherSessionsVMs.Add(vendorVM);
            };

            return PagedResponse<VendorVM>.Create(CasherSessionsVMs, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<VendorVM> GetVendorByIdAsync(string vendorId)
        {
            var item = await Db.tbl_clients
                .FirstOrDefaultAsync(c => c.Id == vendorId
                                       && c.Is_vendor == true
                                       && (c.Is_Deleted ?? false) != true
                                       && c.SysK == SysK);

            if (item == null)
                throw new NotFoundException(Messages.SupplierNotFound);

            var depitsValue = await GetSupplierCredits(item.Id);
            var lastBill = await Db.tbl_SaleBills
                .Where(p => p.Client_Id == item.Id && p.SysK == SysK)
                .OrderByDescending(p => p.Count)
                .FirstOrDefaultAsync();

            return new VendorVM
            {
                Id = item.Id,
                No = item.client_no,
                Name = item.client_name,
                Phone = item.client_phone,
                Email = item.client_email,
                Address = item.client_address,
                OpenBalance = item.OpenBalance,
                TradeNo = item.trade_no,
                Resident = item.client_resident,
                Notes = item.description,
                LastBillDate = lastBill?.Date,
                BranchId = item.branch_id,
                ClientAndVendor = item.Is_customer == true && item.Is_vendor == true
            };
        }

        public async Task<bool> AddEditVendorAsync(VendorDTO dto)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_clients vendor;
                    bool isEdit = !string.IsNullOrEmpty(dto.Id);
                    
                    if (!string.IsNullOrEmpty(dto.Phone))
                    {
                        bool isPhoneExists = await Db.tbl_clients.AnyAsync(x =>
                                x.client_phone == dto.Phone &&
                                x.Is_vendor == true &&
                                x.SysK == SysK &&
                                x.IsDeleted != true &&
                                (!isEdit || x.Id != dto.Id));

                        if (isPhoneExists)
                        {
                            throw new ConflictException(Messages.PhoneNoExist);
                        }
                    }

                    if (isEdit)
                    {
                        vendor = await Db.tbl_clients.FirstOrDefaultAsync(x => x.Id == dto.Id && x.SysK == SysK && x.IsDeleted != true);

                        if (vendor == null)
                            throw new NotFoundException(Messages.SupplierNotFound);

                        vendor.client_name = dto.Name;
                        vendor.client_phone = dto.Phone;
                        vendor.client_address = dto.Address;
                        vendor.client_resident = dto.Resident;
                        vendor.description = dto.Notes;
                        vendor.trade_no = dto.TradeNo;
                        vendor.OpenBalance = dto.OpenBalance;
                        vendor.LastModifiedDate = DateTime.Now;
                        vendor.LastActionUserId = UserId;
                        vendor.branch_id = dto.BranchId;
                        vendor.Is_vendor = true;
                        vendor.Is_customer = dto.ClientAndVendor == true;
                    }
                    else
                    {
                        vendor = new tbl_clients
                        {
                            Id = Guid.NewGuid().ToString(),
                            client_no = await GetVendorNoAsync(),
                            client_name = dto.Name,
                            client_phone = dto.Phone,
                            client_address = dto.Address,
                            client_email = "",
                            client_resident = dto.Resident,
                            OpenBalance = dto.OpenBalance,
                            trade_no = dto.TradeNo,
                            Is_vendor = true,
                            Is_customer = dto.ClientAndVendor == true,
                            Is_Deleted = false,
                            IsDeleted = false,
                            SeeYou = false,
                            description = dto.Notes,
                            branch_id = dto.BranchId,
                            AddDate = DateTime.Now,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            SysK = SysK
                        };

                        Db.tbl_clients.Add(vendor);
                    }

                    await Db.SaveChangesAsync();

                    // ===== ServerChange للمورد =====
                    var scVendor = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_clients",
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", vendor.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };
                    ServerChanges.SaveServerChanges(scVendor);

                    tr.Commit();

                    // 🔄 بعد الـ Commit: Insert Log
                    f.InsertIntoLog(
                        "tbl_clients",
                        isEdit ? "تعديل بيانات المورد" : "إضافة مورد",
                        isEdit ? "تعديل" : "إضافة",
                        isEdit
                            ? $"تم تعديل بيانات مورد بإسم ({vendor.client_name}) ورقم المورد ({vendor.client_no})"
                            : $"تم إضافة مورد جديد بإسم ({vendor.client_name}) ورقم المورد ({vendor.client_no})",
                        null,
                        null,
                        vendor.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task DeleteVendorAsync(string vendorId)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var cl = await Db.tbl_clients.SingleOrDefaultAsync(p => p.Id == vendorId && p.SysK == SysK && p.IsDeleted != true);
                    if (cl == null)
                        throw new NotFoundException(Messages.SupplierNotFound);

                    // فواتير مشتريات أو مرتجعات مشتريات
                    bool hasPurchaseBills = await Db.tbl_purchase_bills
                        .AnyAsync(x =>
                            x.Client_Id == vendorId &&
                            x.IsDeleted != true &&
                            x.SysK == SysK);

                    if (hasPurchaseBills)
                        throw new BadRequestException(Messages.CannotDeleteSupplierWithBills);

                    // سندات السداد
                    bool hasPayments = await Db.tbl_client_payments
                        .AnyAsync(x =>
                            x.Client_Id == vendorId &&
                            x.IsDeleted != true &&
                            x.SysK == SysK);

                    if (hasPayments)
                        throw new BadRequestException(Messages.CannotDeleteSupplierWithPayments);

                    // تحديث بيانات الحذف
                    cl.Is_Deleted = true;
                    cl.IsDeleted = true;
                    cl.LastActionUserId = UserId;
                    cl.LastModifiedDate = DateTime.Now;

                    // حفظ التغييرات على السيرفر المحلي
                    await Db.SaveChangesAsync();

                    // ServerChanges (لو تستخدم)
                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_clients",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", cl.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    // Commit
                    transaction.Commit();

                    // Insert Log بعد Commit
                    f.InsertIntoLog(
                        "tbl_clients",
                        "سجل الموردين",
                        "حذف",
                        $"حذف بيان مورد باسم {cl.client_name} ورقم المورد {cl.client_no}",
                        null,
                        null,
                        cl.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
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
        public async Task<ReportDTO> GetVendorDiscountsReportAsync(
    VendorDiscountsSM sm,
    string search,
    bool isArabic)
        {
            if (sm == null)
                sm = new VendorDiscountsSM();

            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var prevCulture = System.Threading.Thread.CurrentThread.CurrentUICulture;
            var targetCulture = new CultureInfo(isArabic ? "ar-EG" : "en-US");
            System.Threading.Thread.CurrentThread.CurrentUICulture = targetCulture;

            PagedResponse<VendorDiscountVM> result;
            try
            {
                result = await GetVendorDiscounts(dto, sm);
            }
            finally
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = prevCulture;
            }

            var rows = result?.Data?.Select(x => new
            {
                x.No,
                x.VendorName,
                x.Value,
                x.DateString,
                x.TimeString,
                x.UserName,
                x.BranchName,
                x.Notes
            }).ToList();

            string branchName = isArabic ? "كل الفروع" : "All Branches";
            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(b => b.Id == sm.BranchId.Value && b.SysK == SysK && b.IsDeleted != true);
                if (branch != null)
                    branchName = branch.branch_name;
            }

            string cashierName = isArabic ? "الكل" : "All";
            if (!string.IsNullOrWhiteSpace(sm.CasherId))
            {
                var cashier = await Db.tbl_users
                    .FirstOrDefaultAsync(u => u.Id == sm.CasherId && u.SysK == SysK);
                if (cashier != null)
                    cashierName = cashier.user_name;
            }

            decimal totalValue = result?.Data?.Sum(x => x.Value) ?? 0m;

            var pairs = new Dictionary<string, object>
    {
        { "BranchName", branchName },
        { "CashierName", cashierName },
        { "FromNum", sm.FromNum?.ToString() ?? (isArabic ? "الكل" : "All") },
        { "ToNum", sm.ToNum?.ToString() ?? (isArabic ? "الكل" : "All") },
        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
        { "TotalValue", totalValue.ToString("0.##") },
        { "TotalCount", (rows?.Count ?? 0).ToString() }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "VendorDiscountsReport_AR.rpt" : "VendorDiscountsReport_EN.rpt",
                ReportTitle = isArabic ? "تقرير خصم الموردين" : "Vendor Discounts Report",
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }

        public SuppliersReportDTO GetSuppliersReport(VendorSM sm)
        {
            var company = Db.tbl_Company
                .FirstOrDefault(c => c.IsDeleted != true && c.SysK == SysK);

            var branch = Db.tbl_branches
                .FirstOrDefault(b => b.IsDeleted != true && b.Id == BranchId && b.SysK == SysK);

            var query = Db.tbl_clients
                .Include(x => x.tbl_branches)
                .Where(x => x.IsDeleted != true
                    && x.SysK == SysK
                    && x.Is_vendor == true);

            if (sm.FromNum != null)
                query = query.Where(x => x.client_no >= sm.FromNum);

            if (sm.ToNum != null)
                query = query.Where(x => x.client_no <= sm.ToNum);

            var data = query
                .OrderBy(x => x.client_no)
                .Select(x => new SuppliersRowDTO
                {
                    ClientNo = x.client_no ?? 0,
                    ClientName = x.client_name ?? "",
                    Phone = x.client_phone ?? "",
                    Email = x.client_email ?? "",
                    Address = x.client_address ?? "",
                    Resident = x.client_resident ?? "",
                    TradeNo = x.trade_no ?? "",
                    BranchName = x.tbl_branches.branch_name ?? ""
                })
                .ToList();

            return new SuppliersReportDTO
            {
                CompanyName = company?.branch_name ?? "",
                BranchAddress = branch?.branch_address ?? "",
                BranchMobile = (branch?.branch_mobile + " - " + branch?.branch_mobile2) ?? "",
                Rows = data
            };
        }

        // ======================= سداد الموردين =======================

        public async Task<PagedResponse<ClientPaymentsVM, ClientPaymentsSummary>> GetPaymentVendors(PaginationDTO dto, PaymentCustomersSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new PaymentCustomersSM();

            var parameters = new List<SqlParameter>();
            var where = new StringBuilder();

            where.Append("WHERE ISNULL(p.IsDeleted, 0) <> 1 ");
            where.Append("AND c.Is_vendor = 1 ");
            where.Append("AND p.SysK = @SysK ");

            parameters.Add(new SqlParameter("@SysK", SysK));

            #region Search

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                int no;
                if (int.TryParse(dto.Search, out no))
                {
                    where.Append(" AND (c.client_name LIKE @Search OR p.No = @No) ");
                    parameters.Add(new SqlParameter("@Search", $"%{dto.Search}%"));
                    parameters.Add(new SqlParameter("@No", no));
                }
                else
                {
                    where.Append(" AND c.client_name LIKE @Search ");
                    parameters.Add(new SqlParameter("@Search", $"%{dto.Search}%"));
                }
            }

            #endregion

            #region Filters

            if (sm.FromDate != null)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                where.Append(" AND p.Date_Time >= @FromDate ");
                parameters.Add(new SqlParameter("@FromDate", sm.FromDate));
            }

            if (sm.ToDate != null)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                where.Append(" AND p.Date_Time <= @ToDate ");
                parameters.Add(new SqlParameter("@ToDate", sm.ToDate));
            }

            if (sm.FromNum != null)
            {
                where.Append(" AND p.No >= @FromNum ");
                parameters.Add(new SqlParameter("@FromNum", sm.FromNum));
            }

            if (sm.ToNum != null)
            {
                where.Append(" AND p.No <= @ToNum ");
                parameters.Add(new SqlParameter("@ToNum", sm.ToNum));
            }

            if (!string.IsNullOrEmpty(sm.CasherId))
            {
                where.Append(" AND p.Casher_Id = @CasherId ");
                parameters.Add(new SqlParameter("@CasherId", sm.CasherId));
            }

            #endregion

            #region Sorting

            string orderBy = "p.No DESC";
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                string dir = sortingDto.Dir ? "ASC" : "DESC";
                switch (sortingDto.ColumnName.ToLower())
                {
                    case "no":
                        orderBy = $"p.No {dir}";
                        break;
                    case "clientname":
                        orderBy = $"c.client_name {dir}";
                        break;
                    case "paidto":
                        orderBy = $"p.Paidto {dir}";
                        break;
                    case "recievedfrom":
                        orderBy = $"p.RecievedFrom {dir}";
                        break;
                    case "datetime":
                        orderBy = $"p.Date_Time {dir}";
                        break;
                    case "sessionno":
                        orderBy = $"s.No {dir}";
                        break;
                    default:
                        orderBy = "p.No DESC";
                        break;
                }
            }

            #endregion

            string sql =
            $@"SELECT 
        p.Id, 
        p.No,
        c.Id As ClientId,
        c.client_name,
        ROUND(p.Paidto, 2) AS Paidto,
        ROUND(p.RecievedFrom, 2) AS RecievedFrom,
        p.Date_Time,
        u.user_name,
        p.Casher_Id,
        s.No AS SessionNo,
        m.SafeId
    FROM tbl_client_payments AS p
    INNER JOIN tbl_clients AS c ON p.Client_Id = c.Id And p.SysK = c.SysK
    LEFT JOIN tbl_users AS u ON p.Casher_Id = u.Id And p.SysK = u.SysK
    LEFT JOIN tbl_casher_sessions AS s ON p.Session_Id = s.Id And p.SysK = s.SysK
    LEFT JOIN tbl_MoneySafeTrxs AS m ON m.ClientPaymentId = p.Id And ISNULL(m.IsDeleted, 0) <> 1 AND m.SysK = p.SysK
    {where}
    ORDER BY {orderBy}";

            DataTable dd = f.GetDataTable(sql, parameters);

            int totalCounts = dd.Rows.Count;

            var Query = dd.AsEnumerable().Skip((dto.Page - 1) * dto.PageSize).Take(dto.PageSize).ToList();

            List<ClientPaymentsVM> DataVMs = new List<ClientPaymentsVM>();
            foreach (var item in Query)
            {
                ClientPaymentsVM Data = new ClientPaymentsVM()
                {
                    Id = item["Id"].ToString(),
                    No = item["No"] == DBNull.Value ? (int?)null : Convert.ToInt32(item["No"]),
                    ClientId = item["ClientId"] == DBNull.Value ? null : item["ClientId"].ToString(),
                    ClientName = item["client_name"].ToString(),
                    Paidto = item["Paidto"] == DBNull.Value ? 0 : Convert.ToDouble(item["Paidto"]),
                    RecievedFrom = item["RecievedFrom"] == DBNull.Value ? 0 : Convert.ToDouble(item["RecievedFrom"]),
                    DateTime = item["Date_Time"] == DBNull.Value
                            ? DateTime.MinValue
                            : Convert.ToDateTime(item["Date_Time"]),
                    UserName = item["user_name"].ToString(),
                    SessionNo = item["SessionNo"] == DBNull.Value ? (int?)null : Convert.ToInt32(item["SessionNo"]),
                    SafeId = item["SafeId"] == DBNull.Value ? null : item["SafeId"].ToString()
                };
                DataVMs.Add(Data);
            }

            double totalPaid = dd.AsEnumerable().Sum(row => Convert.ToDouble(row["Paidto"] == DBNull.Value ? 0 : row["Paidto"]));
            double totalReceived = dd.AsEnumerable().Sum(row => Convert.ToDouble(row["RecievedFrom"] == DBNull.Value ? 0 : row["RecievedFrom"]));

            var summary = new ClientPaymentsSummary
            {
                TotalPaid = totalPaid.ToString("0.00"),
                TotalReceived = totalReceived.ToString("0.00")
            };
            return PagedResponse<ClientPaymentsVM, ClientPaymentsSummary>.Create(DataVMs, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public async Task<VendorPaymentDTO> GetPaymentVendorByIdAsync(string id)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id",   id),
                new SqlParameter("@SysK", SysK)
            };

            string sql =
            $@"SELECT 
            p.Id, 
            p.No,
            p.Client_Id,
            c.client_name,
            ROUND(p.Paidto, 2)       AS Paidto,
            ROUND(p.RecievedFrom, 2) AS RecievedFrom,
            p.Notes,
            p.Date_Time,
            p.Session_Id,
            p.Casher_Id,
            u.user_name,
            s.No AS SessionNo
            FROM tbl_client_payments AS p
            INNER JOIN tbl_clients         AS c ON p.Client_Id  = c.Id AND p.SysK = c.SysK
            LEFT  JOIN tbl_users           AS u ON p.Casher_Id  = u.Id AND p.SysK = u.SysK
            LEFT  JOIN tbl_casher_sessions AS s ON p.Session_Id = s.Id AND p.SysK = s.SysK
            WHERE ISNULL(p.IsDeleted, 0) <> 1
              AND c.Is_vendor = 1
              AND p.SysK = @SysK
              AND p.Id   = @Id";

            DataTable dt = f.GetDataTable(sql, parameters);

            if (dt.Rows.Count == 0)
                throw new BadRequestException(Messages.PaymentStatementNotFound);

            var row = dt.Rows[0];

            var safe = await Db.tbl_MoneySafeTrxs
                .Where(x => x.ClientPaymentId == id && x.IsDeleted != true && x.SysK == SysK)
                .Select(x => new SafesDTO { SafeId = x.SafeId, Notes = x.Notes }).ToListAsync();

            return new VendorPaymentDTO
            {
                Id = row["Id"].ToString(),
                No = row["No"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["No"]),
                Date = Convert.ToDateTime(row["Date_Time"]),
                VendorId = row["Client_Id"].ToString(),
                VendorName = row["client_name"].ToString(),
                PaidTo = row["Paidto"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Paidto"]),
                RecievedFrom = row["RecievedFrom"] == DBNull.Value ? 0 : Convert.ToDecimal(row["RecievedFrom"]),
                Notes = row["Notes"] == DBNull.Value ? null : row["Notes"].ToString(),
                safes = safe,
            };
        }

        public async Task<int> GetVendorPaymentNoAsync()
        {
            return (await Db.tbl_client_payments
                .Where(x =>
                    x.SysK == SysK &&
                    x.tbl_clients.Is_vendor == true)
                .Select(x => (int?)x.No)
                .MaxAsync() ?? 0) + 1;
        }

        public async Task AddEditVendorPaymentAsync(VendorPaymentDTO dto, bool isEdit)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_client_payments cp;
                    string actionText;

                    if (isEdit)
                    {
                        cp = await Db.tbl_client_payments.FirstOrDefaultAsync(p => p.Id == dto.Id && p.IsDeleted != true && p.SysK == SysK);
                        if (cp == null)
                            throw new BadRequestException(Messages.PaymentStatementNotFound);

                        cp.Client_Id = dto.VendorId;
                        cp.RecievedFrom = dto.RecievedFrom;
                        cp.Paidto = dto.PaidTo;
                        cp.Notes = dto.Notes;
                        cp.Date_Time = dto.Date;

                        actionText = "تعديل";

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_client_payments",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", cp.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }
                    else
                    {
                        cp = new tbl_client_payments
                        {
                            Id = Guid.NewGuid().ToString(),
                            Casher_Id = dto.CreatedUserId,
                            No = await GetVendorPaymentNoAsync(),
                            Client_Id = dto.VendorId,
                            Is_Cash = true,
                            IsDeleted = false,
                            Notes = dto.Notes,
                            RecievedFrom = dto.RecievedFrom,
                            Paidto = dto.PaidTo,
                            Date_Time = dto.Date,
                            Session_Id = dto.SessionId,
                            CreatedUserId = dto.CreatedUserId,
                            CreatedDate = DateTime.Now,
                            SysK = SysK
                        };
                        Db.tbl_client_payments.Add(cp);
                        actionText = "إضافة";

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_client_payments",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", cp.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // حفظ التغييرات على السيرفر المحلي
                    await Db.SaveChangesAsync();

                    #region Money Safe Transactions

                    // جلب العميل / المورد
                    var vendor = await Db.tbl_clients
                        .FirstOrDefaultAsync(x => x.Id == cp.Client_Id && x.SysK == SysK);

                    // حذف أي معاملات خزينة قديمة
                    var oldSafes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.IsDeleted != true && p.ClientPaymentId == cp.Id && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var trx in oldSafes)
                    {
                        await moneyTrxBus.DeleteAsync(trx.Id);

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

                    // إضافة معاملات خزينة جديدة
                    if (dto.safes != null && dto.safes.Any())
                    {
                        int nextNo = (await Db.tbl_MoneySafeTrxs
                                        .Where(x => x.SysK == SysK)
                                        .MaxAsync(x => (int?)x.No) ?? 0) + 1;

                        foreach (var safe in dto.safes)
                        {
                            if (dto.RecievedFrom > 0)
                            {
                                var safeTrx = new tbl_MoneySafeTrxs
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    No = nextNo++,
                                    CasherMachineId = Uow.MachineId,
                                    ConstraintId = "1",
                                    SessionId = cp.Session_Id,
                                    Date = cp.Date_Time,
                                    MoneyIn = dto.RecievedFrom,
                                    MoneyOut = 0,
                                    SafeId = safe.SafeId,
                                    IsDeleted = false,
                                    InsertDate = DateTime.Now,
                                    ClientPaymentId = cp.Id,
                                    UserId = UserId,
                                    Notes = $"تسجيل سداد المورد {vendor?.client_name} رقم {cp.No} إلى الخزينة مباشرة",
                                    SysK = SysK
                                };

                                Db.tbl_MoneySafeTrxs.Add(safeTrx);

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
                            else if (dto.PaidTo > 0)
                            {
                                var safeTrx = new tbl_MoneySafeTrxs
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    No = nextNo++,
                                    CasherMachineId = Uow.MachineId,
                                    ConstraintId = "2",
                                    SessionId = cp.Session_Id,
                                    Date = cp.Date_Time,
                                    MoneyIn = 0,
                                    MoneyOut = dto.PaidTo,
                                    SafeId = safe.SafeId,
                                    IsDeleted = false,
                                    InsertDate = DateTime.Now,
                                    ClientPaymentId = cp.Id,
                                    UserId = UserId,
                                    Notes = $"تسجيل سداد المورد {vendor?.client_name} رقم {cp.No} من الخزينة مباشرة",
                                    SysK = SysK
                                };

                                Db.tbl_MoneySafeTrxs.Add(safeTrx);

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
                    }

                    #endregion

                    await Db.SaveChangesAsync();

                    // Commit Transaction
                    transaction.Commit();

                    // 🔹 بعد Commit: Insert Log
                    f.InsertIntoLog(
                        "tbl_client_payments",
                        "شاشة سداد العملاء",
                        actionText,
                        isEdit
                            ? $"تم تعديل بيان سداد مورد رقم ({cp.No})"
                            : $"تم إضافة بيان سداد مورد رقم ({cp.No})",
                        null,
                        null,
                        cp.Id,
                        UserId,
                        dto.SessionId,
                        Uow.SysK
                    );

                    // 🔹 بعد Commit: تنفيذ ServerChanges
                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw; // الـ button يعرض الخطأ
                }
            }
        }

        public async Task CollectCheckAsync(string checkId)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();
            Functions f = new Functions();

            // 🔹 BeginTransaction بين قوسين باستخدام using
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var check = await Db.BankChecks.SingleOrDefaultAsync(p => p.Id == checkId && p.SysK == SysK && p.IsDeleted != true);
                    if (check == null)
                        throw new NotFoundException(Messages.CheckNotFound);

                    // 1️⃣ تحديث الشيك
                    check.Ended = true;

                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "BankChecks",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", check.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    await Db.SaveChangesAsync();

                    // 2️⃣ إضافة للصندوق
                    tbl_box_inout tbl = new tbl_box_inout
                    {
                        Id = Guid.NewGuid().ToString(),
                        Date = DateTime.Now,
                        Is_In = true,
                        Session_Id = Uow.SessionId,
                        Side = $"تحصيل شيك رقم: {check.No} للمورد: {check.tbl_clients.client_name}",
                        Value = (decimal)check.Value,
                        SysK = SysK
                    };
                    Db.tbl_box_inout.Add(tbl);

                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Insert,
                        tableName = "tbl_box_inout",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", tbl.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    await Db.SaveChangesAsync();

                    // 🔹 Commit
                    transaction.Commit();

                    // 3️⃣ Insert Log بعد Commit
                    f.InsertIntoLog(
                        "BankChecks",
                        "سجل الشيكات",
                        "تحصيل",
                        $"تم تحصيل شيك رقم {check.No}",
                        null,
                        null,
                        check.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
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

        public async Task DeleteVendorPaymentAsync(string paymentId)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var payment = await Db.tbl_client_payments.SingleOrDefaultAsync(p => p.Id == paymentId && p.SysK == SysK && p.IsDeleted != true);
                    if (payment == null)
                        throw new BadRequestException(Messages.PaymentStatementNotFound);

                    // 1️⃣ حذف بيان السداد
                    payment.IsDeleted = true;
                    payment.LastActionUserId = UserId;
                    payment.LastModifiedDate = DateTime.Now;

                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_client_payments",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", payment.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    await Db.SaveChangesAsync();

                    // 3 حذف الخزينة المرتبطة إذا موجودة
                    var safe = await Db.tbl_MoneySafeTrxs.FirstOrDefaultAsync(p => p.ClientPaymentId == paymentId && p.IsDeleted != true && p.SysK == SysK);
                    if (safe != null)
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

                        await Db.SaveChangesAsync();
                    }

                    // 3️⃣ Commit Transaction
                    transaction.Commit();

                    // 4️⃣ Insert Log بعد Commit
                    f.InsertIntoLog(
                        "tbl_client_payments",
                        "سجل سداد الموردين",
                        "حذف",
                        $"تم حذف بيان سداد مورد بإسم {payment.tbl_clients.client_name} ورقم السداد {payment.No}",
                        null,
                        null,
                        payment.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

                    // 5️⃣ تنفيذ ServerChanges بعد Commit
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

        public SuppliersPaymentsReportDTO GetSuppliersPaymentsReport(SuppliersPaymentsSM sm)
        {
            var company = Db.tbl_Company
                .FirstOrDefault(c => c.IsDeleted != true && c.SysK == SysK);

            var branch = Db.tbl_branches
                .FirstOrDefault(b => b.IsDeleted != true && b.Id == BranchId && b.SysK == SysK);

            var query = Db.tbl_client_payments
                .Where(p => p.IsDeleted != true
                    && p.SysK == SysK
                    && p.tbl_clients.Is_vendor == true
                    && p.tbl_clients.SysK == SysK);

            if (sm.FromNo != null)
                query = query.Where(p => p.No >= sm.FromNo);

            if (sm.ToNo != null)
                query = query.Where(p => p.No <= sm.ToNo);

            if (sm.FromDate != null)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                query = query.Where(p => p.Date_Time >= sm.FromDate);
            }
            if (sm.ToDate != null)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);

                query = query.Where(p => p.Date_Time <= sm.ToDate);
            }
            if (!string.IsNullOrEmpty(sm.SupplierId))
                query = query.Where(p => p.Client_Id == sm.SupplierId);

            var data = query
                .OrderBy(p => p.No)
                .Select(p => new SuppliersPaymentsRowDTO
                {
                    ClientName = p.tbl_clients.client_name,
                    Date = p.Date_Time,
                    PaidTo = p.Paidto,
                    ReceivedFrom = p.RecievedFrom,
                    UserName = p.tbl_users.user_name,
                    No = p.No ?? 0
                })
                .ToList();

            return new SuppliersPaymentsReportDTO
            {
                CompanyName = company?.branch_name ?? "",
                BranchAddress = branch?.branch_address ?? "",
                BranchMobile = (branch?.branch_mobile + " - " + branch?.branch_mobile2) ?? "",

                Rows = data,
                TotalPaid = data.Sum(x => x.PaidTo),
                TotalReceived = data.Sum(x => x.ReceivedFrom)
            };
        }

        // =======================  خصم الموردين =======================

        public async Task<PagedResponse<VendorDiscountVM>> GetVendorDiscounts(PaginationDTO dto, VendorDiscountsSM sm)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new VendorDiscountsSM();

            var parameters = new List<SqlParameter>();
            var where = new StringBuilder();

            parameters.Add(new SqlParameter("@SysK", SysK));

            #region Search

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                int no;
                if (int.TryParse(dto.Search, out no))
                {
                    where.Append(" AND (c.client_name LIKE @Search OR cd.No = @No) ");
                    parameters.Add(new SqlParameter("@Search", $"%{dto.Search}%"));
                    parameters.Add(new SqlParameter("@No", no));
                }
                else
                {
                    where.Append(" AND c.client_name LIKE @Search ");
                    parameters.Add(new SqlParameter("@Search", $"%{dto.Search}%"));
                }
            }

            #endregion

            #region Filters

            if (sm.FromNum != null)
            {
                where.Append(" AND cd.No >= @FromNum ");
                parameters.Add(new SqlParameter("@FromNum", sm.FromNum));
            }

            if (sm.ToNum != null)
            {
                where.Append(" AND cd.No <= @ToNum ");
                parameters.Add(new SqlParameter("@ToNum", sm.ToNum));
            }

            if (!string.IsNullOrEmpty(sm.CasherId))
            {
                where.Append(" AND cd.UserId = @CasherId ");
                parameters.Add(new SqlParameter("@CasherId", sm.CasherId));
            }

            if (sm.BranchId.HasValue)
            {
                where.Append(" AND cd.BranchId = @BranchId ");
                parameters.Add(new SqlParameter("@BranchId", sm.BranchId.Value));
            }

            #endregion

            string sql = $@"SELECT 
                      cd.Id,
                      cd.No,
                      c.Id AS VendorId,
                      c.client_name,
                      cd.Date,
                      ROUND(cd.Value, 2) AS Value,
                      FORMAT(cd.Date, 'dd/MM/yyyy') AS DateString,
                      FORMAT(cd.Date, 'hh:mm tt') AS TimeString, 
                      u.user_name,
                      cd.UserId,
                      cd.BranchId,
                      b.branch_name,
                      cd.Notes,
                      COUNT(*) OVER() AS TotalCount
                FROM  VendorsDiscounts AS cd
                INNER JOIN tbl_clients AS c 
                      ON cd.VendorId = c.Id AND cd.SysK = c.SysK
                INNER JOIN tbl_users AS u 
                      ON cd.UserId = u.Id AND cd.SysK = u.SysK
                LEFT JOIN tbl_branches AS b 
                      ON cd.BranchId = b.Id AND cd.SysK = b.SysK
                WHERE ISNULL(cd.IsDeleted, 0) = 0 AND cd.SysK = @SysK {where}
                ORDER BY cd.No DESC";

            DataTable ddb = f.GetDataTable(sql, parameters);

            int totalCounts = ddb.Rows.Count;

            var DataVMs = ddb.AsEnumerable()
                             .Skip((dto.Page - 1) * dto.PageSize)
                             .Take(dto.PageSize).ToList()
                            .Select(item => new VendorDiscountVM
                            {
                                Id = item["Id"].ToString(),
                                No = item["No"] == DBNull.Value ? (int?)null : Convert.ToInt32(item["No"]),
                                VendorId = item["VendorId"]?.ToString(),
                                VendorName = item["client_name"]?.ToString(),
                                UserName = item["user_name"]?.ToString(),
                                Date = item["Date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(item["Date"]),
                                Value = item["Value"] == DBNull.Value ? 0 : Convert.ToDecimal(item["Value"]),
                                DateString = item["DateString"] == DBNull.Value ? "" : item["DateString"]?.ToString(),
                                TimeString = item["TimeString"] == DBNull.Value ? "" : item["TimeString"]?.ToString(),
                                BranchName = item["branch_name"]?.ToString(),
                                Notes = item["Notes"].ToString(),
                            }).ToList();


            return PagedResponse<VendorDiscountVM>.Create(DataVMs, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<int> GetDiscounNoAsync()
        {
            return (await Db.VendorsDiscounts
                            .Where(x => x.SysK == SysK)
                            .Select(x => (int?)x.No)
                            .MaxAsync() ?? 0) + 1;
        }

        public VendorDiscountDTO GetVendorDiscountById(string id)
        {
            var discount = Db.VendorsDiscounts.Where(c => c.SysK == SysK && c.Id == id && c.IsDeleted != true).FirstOrDefault();
            if (discount is null)
                throw new NotFoundException(Messages.ItemNotFound);
            
            var result = new VendorDiscountDTO
            {
                Id = discount.Id,
                Value = discount.Value,
                VendorId = discount.VendorId,
                UserId = discount.UserId,
                SessionId = discount.SessionId,
                BranchId = discount.BranchId,
                No = (int)discount.No,
                BranchName = discount.tbl_branches.branch_name,
                Notes = discount.Notes
            };

            return result;
        }

        public async Task<VendorDiscountDTO> GetClientDiscountDataByIdAsync(string id)
        {
            var discount = await Db.VendorsDiscounts
                .FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted != true && x.SysK == SysK);

            if (discount == null)
                throw new Exception("Discount Not Found");
            
            decimal credits = (await GetSupplierCredits(discount.VendorId)).removeZeros();

            return new VendorDiscountDTO
            {
                Id = discount.Id,
                VendorId = discount.VendorId,
                No = discount.No ?? 0,
                Value = discount.Value.removeZeros(),
                Credits = credits,
                Notes = discount.Notes,
                BranchId = discount.BranchId
            };
        }

        public async Task<VendorsDiscount> SaveVendorDiscountAsync(VendorDiscountDTO dto)
        {
            using (var trans = Db.Database.BeginTransaction())
            {
                try
                {
                    VendorsDiscount entity;
                    bool isEdit = dto.IsEdit;

                    if (isEdit)
                    {
                        entity = await Db.VendorsDiscounts.FirstOrDefaultAsync(p => p.Id == dto.Id && p.IsDeleted != true && p.SysK == SysK);

                        if (entity == null)
                            throw new Exception(Messages.StatementNotFound);

                        entity.Value = dto.Value.removeZeros();
                        entity.LastModifiedDate = DateTime.Now;
                        entity.UserId = dto.UserId;
                        entity.BranchId = dto.BranchId;
                        entity.Notes = dto.Notes;
                    }
                    else
                    {
                        entity = new VendorsDiscount
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = await GetDiscounNoAsync(),
                            VendorId = dto.VendorId,
                            Value = dto.Value.removeZeros(),
                            Notes = dto.Notes,
                            Date = DateTime.Now,
                            InsertDate = DateTime.Now,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = dto.UserId,
                            UserId = dto.UserId,
                            BranchId = dto.BranchId,
                            SessionId = dto.SessionId,
                            IsDeleted = false,
                            SysK = SysK
                        };

                        Db.VendorsDiscounts.Add(entity);
                    }

                    await Db.SaveChangesAsync();
                    trans.Commit(); // ✅ Commit الأول

                    // 🔄 Server Changes (بعد Commit)
                    var sc = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "VendorsDiscounts",
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", entity.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    ServerChanges.SaveServerChanges(sc);

                    // 📝 Insert Log (بعد Commit)
                    f.InsertIntoLog(
                        "VendorsDiscounts",
                        "شاشة خصومات الموردين",
                        isEdit ? "تعديل" : "إضافة",
                        isEdit
                            ? $"تم تعديل خصم مورد رقم ({entity.No}) بقيمة {entity.Value}"
                            : $"تم إضافة خصم مورد رقم ({entity.No}) بقيمة {entity.Value}",
                        null,
                        null,
                        entity.Id,
                        dto.UserId,
                        dto.SessionId,
                        Uow.SysK
                    );

                    return entity;
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        public async Task DeleteVendorDiscountAsync(string id, string currentUserId)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException(Messages.ItemSelectionRequired);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    // استرجاع السجل
                    var cl = await Db.VendorsDiscounts.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);
                    if (cl == null)
                        throw new BadRequestException(Messages.DiscountNotFound);

                    // حذف لوجيكي
                    cl.IsDeleted = true;
                    cl.LastActionUserId = currentUserId;
                    cl.LastModifiedDate = DateTime.Now;

                    // حفظ التغييرات
                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // تسجيل ServerChange
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "VendorsDiscounts",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", cl.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };
                    ServerChanges.SaveServerChanges(serverChange);

                    // تسجيل اللوج
                    f.InsertIntoLog(
                        "VendorsDiscounts",
                        "سجل خصم الموردين",
                        "حذف",
                        $"حذف بيان خصم المورد بإسم {cl.tbl_clients.client_name} رقم خصم المورد هو {cl.No}",
                        null,
                        null,
                        cl.Id,
                        currentUserId,
                        null,
                        Uow.SysK
                    );
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        //public async Task CollectCheckAsync(string checkId)
        //{
        //    List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();
        //    Functions f = new Functions();

        //    // 🔹 BeginTransaction بين قوسين باستخدام using
        //    using (var transaction = Db.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            var check = await Db.BankChecks.SingleOrDefaultAsync(p => p.Id == checkId && p.SysK == SysK);
        //            if (check == null) throw new BadRequestException(Messages.CheckNotFound);

        //            // 1️⃣ تحديث الشيك
        //            check.Ended = true;

        //            serverChangeDTOs.Add(new ServerChangeDTO
        //            {
        //                connectionStr = Uow.CS,
        //                action = ServerAction.Update,
        //                tableName = "BankChecks",
        //                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", check.Id) },
        //                machineId = Uow.MachineId,
        //                synchronization = Uow.sync,
        //                pos = Uow.pos,
        //                SysK = Uow.SysK
        //            });

        //            await Db.SaveChangesAsync();

        //            // 2️⃣ إضافة للصندوق
        //            tbl_box_inout tbl = new tbl_box_inout
        //            {
        //                Id = Guid.NewGuid().ToString(),
        //                Date = DateTime.Now,
        //                Is_In = true,
        //                Session_Id = Uow.SessionId,
        //                Side = $"تحصيل شيك رقم: {check.No} للعميل: {check.tbl_clients.client_name}",
        //                Value = (decimal)check.Value,
        //                SysK = SysK
        //            };
        //            Db.tbl_box_inout.Add(tbl);

        //            serverChangeDTOs.Add(new ServerChangeDTO
        //            {
        //                connectionStr = Uow.CS,
        //                action = ServerAction.Insert,
        //                tableName = "tbl_box_inout",
        //                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", tbl.Id) },
        //                machineId = Uow.MachineId,
        //                synchronization = Uow.sync,
        //                pos = Uow.pos,
        //                SysK = Uow.SysK
        //            });

        //            await Db.SaveChangesAsync();

        //            // 🔹 Commit
        //            transaction.Commit();

        //            // 3️⃣ Insert Log بعد Commit
        //            f.InsertIntoLog(
        //                "BankChecks",
        //                "سجل الشيكات",
        //                "تحصيل",
        //                $"تم تحصيل شيك رقم {check.No}",
        //                null,
        //                null,
        //                check.Id,
        //                UserId,
        //                SessionId,
        //                Uow.SysK
        //            );

        //            // 4️⃣ تنفيذ ServerChanges بعد Commit
        //            foreach (var sc in serverChangeDTOs)
        //                ServerChanges.SaveServerChanges(sc);
        //        }
        //        catch
        //        {
        //            transaction.Rollback();
        //            throw;
        //        }
        //    }
        //}

        // ======================= مستحقات المورد =======================

        public async Task<decimal> GetSupplierCredits(string Id)
        {
            string query = $@"declare @ClientId nvarchar(50) = N'{Id}'
                              declare @SysK nvarchar(50) = N'{SysK}'
                            select sum(value) from(
                            select OpenBalance as value from tbl_clients where Id = @ClientId And SysK = @SysK
                            union All
                            select Rest as value from tbl_purchase_bills where Is_Refund <>1 and (IsDeleted <>1 or IsDeleted is null) and Client_Id = @ClientId And SysK = @SysK
                            union All
                            select -Rest as value from tbl_purchase_bills where Is_Refund = 1 and (IsDeleted <>1 or IsDeleted is null) and Client_Id = @ClientId And SysK = @SysK
                            union All
                            select -Paidto as value from tbl_client_payments where (IsDeleted <>1 or IsDeleted is null) and Client_Id = @ClientId And SysK = @SysK
                            union All
                            select RecievedFrom as value from tbl_client_payments where (IsDeleted <>1 or IsDeleted is null) and Client_Id = @ClientId And SysK = @SysK
                            union All
                            select -Value as value from VendorsDiscounts where (IsDeleted <> 1 or IsDeleted is null) and VendorId = @ClientId And SysK = @SysK
                            )x";
            decimal billsBalance = Convert.ToDecimal(query.ExecuteScalar(Uow.CS));


            var customer = await Uow.db.tbl_clients.FirstOrDefaultAsync(p => p.Id == Id && p.SysK == SysK);
            decimal openBalance = customer.OpenBalance ?? 0;
            decimal DepitsValue = billsBalance.removeZeros();
            return DepitsValue;
        }

        // ======================= كشف حساب مورد =======================

        public VendorStatementDTO GetVendorStatement(string vendorId, DateTime? startDate, DateTime? endDate)
        {
            var company = Db.tbl_Company.FirstOrDefault(c => c.IsDeleted != true && c.SysK == SysK);
            var branch = Db.tbl_branches.FirstOrDefault(b => b.IsDeleted != true && b.Id == BranchId && b.SysK == SysK);
            var client = Db.tbl_clients.FirstOrDefault(c => c.IsDeleted != true && c.Id == vendorId && c.SysK == SysK);

            if (client is null)
                throw new NotFoundException(Messages.VendorNotFoundOrNoData);

            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            startDate = DateFilterHelper.NormalizeFrom(startDate);
            endDate = DateFilterHelper.NormalizeTo(endDate);

            var trxs = clientsBusiness.clientStatementInDetails(vendorId, false, lang)
                .Where(p => (startDate == null || p.Date >= startDate) &&
                            (endDate == null || p.Date <= endDate))
                .OrderBy(p => p.Date)
                .ToList();

            decimal totalSales = Db.tbl_purchase_bills
                .Where(p => p.IsDeleted != true && p.Is_Refund != true && p.Client_Id == vendorId && p.SysK == SysK
                    && (startDate == null || p.Date >= startDate)
                    && (endDate == null || p.Date <= endDate))
                .Sum(p => (decimal?)p.FinalValue) ?? 0;

            decimal totalRefunds = Db.tbl_purchase_bills
                .Where(p => p.IsDeleted != true && p.Is_Refund == true && p.Client_Id == vendorId && p.SysK == SysK
                    && (startDate == null || p.Date >= startDate)
                    && (endDate == null || p.Date <= endDate))
                .Sum(p => (decimal?)p.FinalValue) ?? 0;

            decimal balance = 0;
            decimal totalDebits = 0;
            decimal totalCredits = 0;

            var rows = new List<ClientAccount>();

            foreach (var item in trxs)
            {
                decimal debit = item.depitor ?? 0;
                decimal credit = item.creditor ?? 0;

                balance += (credit - debit);

                totalDebits += debit;
                totalCredits += credit;

                rows.Add(new ClientAccount
                {
                    Id = item.Id,
                    Date = item.Date,
                    OperationNo = item.OperationNo?.ToString() ?? "",
                    Statement = item.Statement,
                    UnitName = item.UnitName ?? "",
                    quantity = (item.quantity != null && item.quantity != 0) ? item.quantity.Value.removeZeros() : 0,
                    price = (item.price != null && item.price != 0) ? item.price.Value.removeZerosToStr() : "",

                    creditor = credit == 0 ? 0 : Math.Round(credit, 2),
                    depitor = debit == 0 ? 0 : Math.Round(debit, 2),

                    balance = balance == 0 ? "0" : Math.Round(balance, 2).removeZerosToStr()
                });
            }

            return new VendorStatementDTO
            {
                CompanyName = company?.branch_name ?? "",
                ImageUrl = company?.LogoUrl ?? "",
                BranchAddress = branch?.branch_address ?? "",
                BranchMobile = (branch?.branch_mobile + " - " + branch?.branch_mobile2) ?? "",
                ClientName = client?.client_name ?? "",
                ClientPhone = client?.client_phone ?? "",
                ClientAddress = client?.client_address ?? "",
                ClientCode = client?.client_no ?? 0,
                BillDate = DateTime.Now.ToLongDateString(),
                Rows = rows,

                TotalDebits = totalDebits,
                TotalCredits = totalCredits,
                Balance = balance,
                TotalSales = totalSales,
                TotalRefunds = totalRefunds,
                NetSales = totalSales - totalRefunds
            };
        }

        public VendorReportDTO GetVendorReport(string vendorId, DateTime? startDate, DateTime? endDate)
        {
            var company = Db.tbl_Company.FirstOrDefault(c => c.IsDeleted != true && c.SysK == SysK);
            var branch = Db.tbl_branches.FirstOrDefault(b => b.IsDeleted != true && b.Id == BranchId && b.SysK == SysK);
            var client = Db.tbl_clients.FirstOrDefault(c => c.IsDeleted != true && c.Id == vendorId && c.SysK == SysK);

            if (client is null)
                throw new NotFoundException(Messages.VendorNotFoundOrNoData);
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            startDate = DateFilterHelper.NormalizeFrom(startDate);
            endDate = DateFilterHelper.NormalizeTo(endDate);

            var source = clientsBusiness.clientStatementInSummary(vendorId, false, lang)
                .Where(p => (startDate == null || p.Date >= startDate) &&
                            (endDate == null || p.Date <= endDate))
                .OrderBy(p => p.Date)
                .ToList();

            decimal balance = 0;
            var rows = new List<ClientAccountSummery>();

            foreach (var item in source)
            {
                decimal tempBalance = Convert.ToDecimal(item.creditor) - Convert.ToDecimal(item.depitor);
                balance += tempBalance;

                rows.Add(new ClientAccountSummery
                {
                    Date = item.Date,
                    OperationNo = item.OperationNo?.ToString() ?? "",
                    Statement = item.Statement ?? "",
                    Notes = item.Notes ?? "",
                    creditor = Math.Round(item.creditor, 2).showThousandSeperatorToStr(),
                    depitor = Math.Round(item.depitor, 2).showThousandSeperatorToStr(),
                    balance = balance.showThousandSeperatorToStr()
                });
            }

            return new VendorReportDTO
            {
                CompanyName = company?.branch_name ?? "",
                BranchAddress = branch?.branch_address ?? "",
                BranchMobile = (branch?.branch_mobile + " - " + branch?.branch_mobile2) ?? "",
                ClientName = client?.client_name ?? "",
                ClientNo = client?.client_no ?? 0,

                StartDate = startDate?.ToString("yyyy/MM/dd") ?? "",
                EndDate = endDate?.ToString("yyyy/MM/dd") ?? "",

                Rows = rows,
                TotalDebits = source.Sum(p => p.depitor),
                TotalCredits = source.Sum(p => p.creditor),
                Balance = balance
            };
        }

    }
}