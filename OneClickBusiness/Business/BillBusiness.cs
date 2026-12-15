using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.VM;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using OneClickData;
using OneClickBusiness.SearchModel;
using System.Data;
using System.Globalization;
using OneClickBusiness.Common;
using OneClickBusiness.Common.Enums;
using OneClickData.Extentions;
using OneClickBusiness.Exceptions;
using System.Data.SqlClient;
using OneClickBusiness.Resources;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using OneClickBusiness.Sync;
using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.MenuhatBusiness;
using System.Data.Entity.Migrations;
using System.Windows.Forms;
using OneClickBusiness.Helpers;

namespace OneClickBusiness.Business
{
    public class BillBusiness : BaseService
    {
        Functions f;
        public BillBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }
        public async Task<List<OpenSaleBillDto>> GetCurrentOrdersAsync(
              string phone = null)
        {
            bool isAdmin = f.IsAdmin(UserId, SysK);

            var branch = await Db.tbl_branches
                .FirstOrDefaultAsync(b =>
                    b.Id == BranchId &&
                    b.SysK == SysK &&
                    b.IsDeleted != true);

            var sessionId = Db.tbl_casher_sessions
                .Where(s => s.Casher_Id == UserId
                         && s.SysK == SysK
                         && s.IsDeleted != true
                         && s.Status == true)
                .Select(s => s.Id)
                .FirstOrDefault();

            string sql = @"
    SELECT
        sb.Id,
        sb.Count AS BillNumber,
        sb.CountPerSession AS SessionBillNumber,
        sb.Session_Id AS SessionId,

        CONVERT(VARCHAR(10), sb.Date, 120) AS BillDate,
        FORMAT(sb.Date, 'hh:mm tt') AS BillTime,

        CASE 
            WHEN sb.[type] = N'قاعة' THEN -1
            WHEN sb.[type] = N'تيك اواي' THEN 0
            WHEN sb.[type] = N'دليفري' THEN 1
            WHEN sb.[type] = N'صالة' THEN 2
            ELSE 3
        END AS OrderType,

        sb.FinalValue AS FinalValue,
        sb.FinalValue AS PaidAmount,

        ISNULL(sb.CashPaid, 0) AS CashPaid,
        ISNULL(sb.VisaPaid, 0) AS VisaPaid,
        ISNULL(sb.RestPaid, 0) AS RemainingAmount,

        sc.sc_Name AS CaptainName,

        ISNULL(CAST(t.No AS NVARCHAR), '') AS TableNumber,

        CASE WHEN t.Id IS NOT NULL THEN tc.Name ELSE '' END AS TableCategoryName,

        CASE 
            WHEN t.Id IS NOT NULL 
            THEN CAST(t.No AS NVARCHAR) + ' - ' + ISNULL(t.Name, '')
            ELSE '' 
        END AS TableDisplayName,

        sb.Client_Name AS CustomerName,
        sb.Client_Phone AS CustomerPhone,
        sb.Client_Address AS CustomerAddress,

        ISNULL(u.user_name, '') AS UserName,

        DATEDIFF(MINUTE, sb.Date, GETDATE()) % 60 AS MinutesElapsed,
        DATEDIFF(HOUR, sb.Date, GETDATE()) AS HoursElapsed,

        sb.Date AS StartTime,
        sb.Printed

    FROM tbl_SaleBills sb
    LEFT JOIN tbl_Tables t ON sb.TableId = t.Id And t.SysK = sb.SysK
    LEFT JOIN TablesCategories tc ON t.TableCategoryId = tc.Id And t.SysK = tc.SysK
    LEFT JOIN tbl_SalaCaptain sc ON sb.SalaCaptinId = sc.Id And sc.SysK = sb.SysK
    LEFT JOIN tbl_users u ON sb.User_Id = u.Id And sb.SysK = u.SysK

    WHERE ISNULL(sb.IsDeleted, 0) <> 1
      AND ISNULL(sb.IsDone, 0) <> 1
      AND ISNULL(sb.is_refund, 0) <> 1
      AND sb.DeviceId IS NULL
      AND sb.RoomId IS NULL
      AND sb.SysK = @SysK
      AND (@SalesBySession = 0 OR @IsAdmin = 1 OR sb.Session_Id = @SessionId)
      AND (
            @Phone IS NULL
            OR sb.Client_Phone = @Phone
            OR (@PhoneIsNumeric = 1 AND t.No = @TableNo)
          )

    ORDER BY sb.Count;
    ";

            bool phoneIsNumeric = int.TryParse(phone, out int tableNo);

            var result = await Db.Database
                .SqlQuery<OpenSaleBillDto>(
                    sql,
                    new SqlParameter("@SysK", SysK),
                    new SqlParameter("@SalesBySession", branch?.SalesBySession ?? false),
                    new SqlParameter("@IsAdmin", isAdmin),
                    new SqlParameter("@SessionId", (object)sessionId ?? DBNull.Value),
                    new SqlParameter("@Phone", (object)phone ?? DBNull.Value),
                    new SqlParameter("@PhoneIsNumeric", phoneIsNumeric),
                    new SqlParameter("@TableNo", phoneIsNumeric ? tableNo : (object)DBNull.Value)
                )
                .ToListAsync();

            return result;
        }
        public async Task<PagedResponse<SaleBillVM, SaleBillSummary>> GetSaleBillsAsync(PaginationDTO dto, SaleBillsSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new SaleBillsSM();

            var query = Db.tbl_SaleBills.Where(u => u.IsDeleted != true && u.IsDone == true && u.SysK == SysK);

            #region Filteration

            if (!string.IsNullOrEmpty(dto.Search))
            {
                string txt = dto.Search.Trim();
                int txtNo = 0;
                int.TryParse(txt, out txtNo);
                query = query.Where(p => p.Count == txtNo || p.CountPerSession == txtNo || p.Client_Name.Contains(txt) || p.Client_Phone.Contains(txt)
                || (p.SalaCaptinId == null ? false : p.tbl_SalaCaptain.sc_Name.Contains(txt))
                || (p.TableId == null ? false : p.tbl_Tables.Name.Contains(txt))
                || (p.TableId == null ? false : p.tbl_Tables.No == txtNo));
            }

            if (sm.BranchId != null)
            {
                query = query.Where(p => p.BranchId == sm.BranchId);
            }

            if (sm.CasherId != null)
            {
                query = query.Where(p => p.User_Id == sm.CasherId);
            }

            if (sm.StoreId != null)
            {
                string storeIdStr = sm.StoreId.ToString();

                query = query.Where(p => Db.tbl_stock_permissions.Any(sp =>
                    sp.ConstraintRowId == p.Id
                    && sp.store_id == storeIdStr
                    && sp.SysK == SysK
                    && sp.IsDeleted != true));
            }

            if (sm.OrderTypeId != null && Enum.IsDefined(typeof(OrderType), sm.OrderTypeId))
            {
                var arabicType = Helper.ToArabic((OrderType)sm.OrderTypeId);
                query = query.Where(p => p.type == arabicType);
            }

            if (sm.PaymentType != null)
            {
                int payType = sm.PaymentType.Value;
                query = query.Where(p => p.paymentTypeId == payType);
            }

            if (sm.ClientId != null)
            {
                query = query.Where(p => p.Client_Id == sm.ClientId);
            }

            if (sm.SessionId != null)
            {
                query = query.Where(p => p.Session_Id == sm.SessionId);
            }

            if (sm.DeliveryId != null)
            {
                query = query.Where(p => p.DeliveryManId == sm.DeliveryId);
            }

            if (sm.SalaCaptainId != null)
            {
                query = query.Where(p => p.SalaCaptinId == sm.SalaCaptainId);
            }

            if (sm?.IsRefund != null)
            {
                query = query.Where(p => p.is_refund == sm.IsRefund);
            }

            if (sm.ShowEMenuBillsOnly == true)
            {
                query = query.Where(p => p.EMenuBillId != null);
            }

            if (sm.FromNum != null)
            {
                query = query.Where(p => p.Count >= sm.FromNum);
            }

            if (sm.ToNum != null)
            {
                query = query.Where(p => p.Count <= sm.ToNum);
            }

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

            #region Payment Method Filter (طريقة الدفع: كاش / فيزا / كاش وفيزا)
            var paidType = sm.PaidType?.Trim();
            if (string.IsNullOrEmpty(paidType) && sm.IsVisaPayment != null)
            {
                paidType = sm.IsVisaPayment.Value ? "Visa" : "Cash";
            }

            if (string.Equals(paidType, "Cash", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p =>
                    (p.IsVisa == false || p.IsVisa == null)
                    && (p.IsCashVisa == false || p.IsCashVisa == null)
                    && (p.VisaPaid == null || p.VisaPaid == 0)
                    && !p.tbl_MoneySafeTrxs.Any(t => t.IsDeleted != true && t.tbl_MoneySafes.IsVisa == true && (t.MoneyIn > 0 || t.MoneyOut > 0))
                    && (
                        p.Is_Cash == true
                        || (p.CashPaid > 0)
                        || (p.paymentTypeId == 1 && (p.is_refund == true || p.Paid > 0 || p.Bill_Paid > 0 || p.FinalValue == 0))
                        || p.tbl_MoneySafeTrxs.Any(t => t.IsDeleted != true && (t.tbl_MoneySafes.IsVisa == false || t.tbl_MoneySafes.IsVisa == null) && (t.MoneyIn > 0 || t.MoneyOut > 0))
                    )
                );
            }
            else if (string.Equals(paidType, "Visa", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p =>
                    (p.IsCashVisa == false || p.IsCashVisa == null)
                    && (p.CashPaid == null || p.CashPaid == 0)
                    && !p.tbl_MoneySafeTrxs.Any(t => t.IsDeleted != true && (t.tbl_MoneySafes.IsVisa == false || t.tbl_MoneySafes.IsVisa == null) && (t.MoneyIn > 0 || t.MoneyOut > 0))
                    && (
                        p.IsVisa == true
                        || (p.VisaPaid > 0)
                        || p.tbl_MoneySafeTrxs.Any(t => t.IsDeleted != true && t.tbl_MoneySafes.IsVisa == true && (t.MoneyIn > 0 || t.MoneyOut > 0))
                    )
                );
            }
            else if (string.Equals(paidType, "CashVisa", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p =>
                    p.IsCashVisa == true
                    || (p.CashPaid > 0 && p.VisaPaid > 0)
                    || (
                        (p.IsVisa == true || p.VisaPaid > 0 || p.tbl_MoneySafeTrxs.Any(t => t.IsDeleted != true && t.tbl_MoneySafes.IsVisa == true && (t.MoneyIn > 0 || t.MoneyOut > 0)))
                        && (p.Is_Cash == true || p.CashPaid > 0 || p.tbl_MoneySafeTrxs.Any(t => t.IsDeleted != true && (t.tbl_MoneySafes.IsVisa == false || t.tbl_MoneySafes.IsVisa == null) && (t.MoneyIn > 0 || t.MoneyOut > 0)))
                    )
                );
            }
            #endregion

            #endregion

            var totalCounts = await query.CountAsync();

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Count", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Date", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Date", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("ClientName", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Client_Name", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Total", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Total", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("FinalValue", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("FinalValue", sortingDto.Dir);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.Count);
            }

            var rawData = await query.Skip((dto.Page - 1) * dto.PageSize).Take(dto.PageSize).ToListAsync();

            tbl_branches branch = sm.BranchId.HasValue ? await Db.tbl_branches.FindAsync(sm.BranchId.Value, SysK) : null;
            bool useCountPerSession = branch?.IsCountPerSession == true;
            var locale = await Db.tbl_branches.Where(b => b.Id == BranchId && b.SysK == SysK && b.IsDeleted != true).Select(x => x.Locale).FirstOrDefaultAsync();
            var data = rawData.Select(item => new SaleBillVM
            {
                BillId = item.Id,
                No = useCountPerSession ? (item.CountPerSession ?? item.Count) : item.Count,
                CountPerSession = item.CountPerSession,
                Date = item.Date.ToString("dd/MM/yyyy"),
                Time = item.Date.ToString("hh:mm tt"),
                ClientName = item.Client_Name ?? "---",
                ClientAddress = item.Client_Address ?? "---",
                Total = Math.Round(item.Total ?? 0, 2, MidpointRounding.AwayFromZero),
                DiscountPercent = Math.Round(item?.DiscountPercent ?? 0, 2, MidpointRounding.AwayFromZero),
                DiscountValue = Math.Round(item?.DiscountValue ?? 0, 2, MidpointRounding.AwayFromZero),
                TotalAfterDiscount = Math.Round(item?.TotalAfterDiscount ?? 0, 2, MidpointRounding.AwayFromZero),
                Service = Math.Round(item?.Service ?? 0, 2, MidpointRounding.AwayFromZero),
                TotalAfterService = Math.Round(item?.TotalAfterService ?? 0, 2, MidpointRounding.AwayFromZero),
                TaxValue = Math.Round(item?.VatValue ?? 0, 2, MidpointRounding.AwayFromZero),
                TaxPercent = Math.Round(item?.VatPercent ?? 0, 2, MidpointRounding.AwayFromZero),
                TotalAfterTax = Math.Round(item?.TotalAfterVat ?? 0, 2, MidpointRounding.AwayFromZero),
                ChargingCost = Math.Round(item?.ChargingCost ?? 0, 2, MidpointRounding.AwayFromZero),
                FinalValue = Math.Round(item?.FinalValue ?? 0, 3, MidpointRounding.AwayFromZero),
                BillRest = item.Bill_Rest ?? 0,
                BillPaid = item.Bill_Paid ?? 0,
                CashPaid = Math.Round(item.CashPaid ?? 0, 3, MidpointRounding.AwayFromZero),
                VisaPaid = item.VisaPaid ?? 0,
                ClientPhone = item.Client_Phone ?? "",
                CasherName = item.tbl_users != null ? item.tbl_users.user_name : "",
                Type = item.type,
                DeliveryId = item.DeliveryManId,
                DeliveryManName = item.DeliveryManId != null ? item.tbl_deliverymen.de_name : "",
                CaptainName = item.SalaCaptinId != null ? item.tbl_SalaCaptain.sc_Name : "",
                TableNo = item.tbl_Tables != null ? $"{item.tbl_Tables.TablesCategory?.Name} ( {item.tbl_Tables.No} )" : "",
                BillType = (item.is_refund == true ? Messages.SalesReturnInvoice : Messages.SaleInvoice),
                PaymentType = item.IsCashVisa == true ? $"{Messages.CashType} & {Messages.Visa}" : item.IsVisa == true ? Messages.Visa : item.Is_Cash == true ? Messages.CashType : Messages.PaymentTypeSafes,
                TimeDuration = item.TableTime ?? "",
            }).ToList();

            var totalFinal = Convert.ToDecimal(query.Sum(x => x.is_refund == true ? -1 * x.FinalValue : x.FinalValue) ?? 0);
            var totalPaidCash = query.Sum(x => (decimal?)(x.is_refund == true
                ? -1 * (x.CashPaid > 0 ? x.CashPaid : ((x.VisaPaid == null || x.VisaPaid == 0) && (x.IsVisa == false || x.IsVisa == null) ? x.Paid : 0))
                : (x.CashPaid > 0 ? x.CashPaid : ((x.VisaPaid == null || x.VisaPaid == 0) && (x.IsVisa == false || x.IsVisa == null) ? x.Paid : 0)))) ?? 0;
            var totalPaidVisa = query.Sum(x => (decimal?)(x.is_refund == true
                ? -1 * (x.VisaPaid > 0 ? x.VisaPaid : ((x.CashPaid == null || x.CashPaid == 0) && (x.Is_Cash == false || x.Is_Cash == null) && x.IsVisa == true ? x.Paid : 0))
                : (x.VisaPaid > 0 ? x.VisaPaid : ((x.CashPaid == null || x.CashPaid == 0) && (x.Is_Cash == false || x.Is_Cash == null) && x.IsVisa == true ? x.Paid : 0)))) ?? 0;
            var totalPaid = query.Sum(x => x.is_refund == true ? -1 * x.Paid : x.Paid) ?? 0;
            var totalService = (query.Sum(x => x.Service) ?? 0);
            var totalDisValue = query.Sum(x => x.DiscountValue) ?? 0;
            var totalVatValue = query.Sum(x => x.VatValue) ?? 0;
            var totalChargingCost = query.Sum(x => x.ChargingCost) ?? 0;

            var salaCaptainCount = query.Where(p => p.type == "صالة").Count().ToString();
            var deliveryCount = query.Where(p => p.type == "دليفري").Count().ToString();
            var takeAwayCount = query.Where(p => p.type == "تيك اواي").Count().ToString();

            var billIds = data.Select(x => x.BillId).ToList();

            var safeInfoList = await Db.tbl_MoneySafeTrxs
                .Where(x => billIds.Contains(x.BillId) && x.SysK == SysK && x.IsDeleted != true)
                .Select(x => new { x.BillId, SafeName = x.tbl_MoneySafes.Name, IsVisa = x.tbl_MoneySafes.IsVisa })
                .ToListAsync();

            var safeNames = safeInfoList
                .GroupBy(x => x.BillId)
                .ToDictionary(g => g.Key, g => string.Join(" , ", g.Select(s => s.SafeName)));

            var safeHasVisa = new HashSet<string>(safeInfoList
                .Where(x => x.IsVisa == true)
                .Select(x => x.BillId));


            foreach (var item in data)
            {

                item.Type = Helper.GetOrderTypeByLocale(item.Type, locale);


                if (item.PaymentType == Messages.PaymentTypeSafes)
                {
                    item.PaymentType = safeHasVisa.Contains(item.BillId) ? Messages.Visa : Messages.CashType;
                }

                var safeName = safeNames.ContainsKey(item.BillId) ? safeNames[item.BillId] : "";

                item.SafeNames = item.CashPaid > 0 && !string.IsNullOrEmpty(safeName)
                    ? string.Format(Messages.DrawerAndSafe, safeName)
                    : item.CashPaid > 0 ? Messages.Drawer : safeName;
            }

            var summary = new SaleBillSummary
            {
                TotalFinal = totalFinal,
                TotalPaidCash = totalPaidCash,
                TotalPaidVisa = totalPaidVisa,
                TotalPaid = totalPaid,
                TotalService = totalService,
                TotalDisValue = totalDisValue,
                TotalTaxValue = totalVatValue,
                TotalChargingCost = totalChargingCost,
                SalaCaptinCount = salaCaptainCount,
                DeliveryCount = deliveryCount,
                TakeAwayCount = takeAwayCount
            };

            return PagedResponse<SaleBillVM, SaleBillSummary>.Create(data, dto.Page, dto.PageSize, totalCounts, summary);
        }
        public async Task<PagedResponse<DeletedOrderVM, DeletedOrdersSummary>> GetDeletedOrdersAsync(PaginationDTO dto, int? branchId = null, SortingDto sortingDto = null)
        {
            var culture = new CultureInfo("ar-EG");

            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.tbl_SaleBills
                .Where(u => u.IsDeleted == true
                            && u.IsDone == true
                            && u.IsPermanentlyDeleted != true
                            && u.SysK == SysK);

            if (branchId.HasValue)
            {
                query = query.Where(p => p.BranchId == branchId.Value);
            }

            if (!string.IsNullOrEmpty(dto.Search))
            {
                string txt = dto.Search.Trim();
                int txtNo = 0;
                int.TryParse(txt, out txtNo);
                query = query.Where(p =>
                    p.Count == txtNo ||
                    (p.Client_Name != null && p.Client_Name.Contains(txt)) ||
                    (p.Client_Phone != null && p.Client_Phone.Contains(txt)) ||
                    (p.type != null && p.type.Contains(txt)) ||
                    (p.tbl_SalaCaptain != null && p.tbl_SalaCaptain.sc_Name.Contains(txt)) ||
                    (p.tbl_deliverymen != null && p.tbl_deliverymen.de_name.Contains(txt))
                );
            }

            var totalCounts = await query.CountAsync();

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Count", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Date", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Date", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("ClientName", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Client_Name", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("FinalValue", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("FinalValue", sortingDto.Dir);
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
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize).ToListAsync();

            var data = rawData.Select(item => new DeletedOrderVM
            {
                BillId = item.Id,
                No = item.Count,
                Date = item.Date.ToString("dd/MM/yyyy", culture),
                Time = item.Date.ToString("hh:mm tt", culture),
                ClientPhone = item.Client_Phone,
                ClientName = item.Client_Name ?? "---",
                CashierName = item.tbl_users != null ? item.tbl_users.user_name : "",
                DeliveryManName = item.tbl_deliverymen != null ? item.tbl_deliverymen.de_name : "",
                CaptainName = item.tbl_SalaCaptain != null ? item.tbl_SalaCaptain.sc_Name : " ",
                BillType = item.is_refund == true ? Messages.SalesReturnInvoice : Messages.SaleInvoice,
                Type = item.type,
                Total = Math.Round(item.Total ?? 0, 2, MidpointRounding.AwayFromZero),
                DiscountPercent = Math.Round(item.DiscountPercent ?? 0, 2, MidpointRounding.AwayFromZero),
                DiscountValue = Math.Round(item.DiscountValue ?? 0, 2, MidpointRounding.AwayFromZero),
                TotalAfterDiscount = Math.Round(item.TotalAfterDiscount ?? 0, 2, MidpointRounding.AwayFromZero),
                Service = Math.Round(item.Service ?? 0, 2, MidpointRounding.AwayFromZero),
                TotalAfterService = Math.Round(item.TotalAfterService ?? 0, 2, MidpointRounding.AwayFromZero),
                TaxPercent = Math.Round(item.VatPercent ?? 0, 2, MidpointRounding.AwayFromZero),
                TaxValue = Math.Round(item.VatValue ?? 0, 2, MidpointRounding.AwayFromZero),
                TotalAfterTax = Math.Round(item.TotalAfterVat ?? 0, 2, MidpointRounding.AwayFromZero),
                ChargingCost = Math.Round(item.ChargingCost ?? 0, 2, MidpointRounding.AwayFromZero),
                FinalValue = Math.Round(item.FinalValue ?? 0, 3, MidpointRounding.AwayFromZero),
                Paid = item.Paid ?? 0,
                Rest = item.Rest ?? 0,
                RestPaid = item.RestPaid ?? 0,
                DeletedDate = item.LastModifiedDate.HasValue ? item.LastModifiedDate.Value.ToString("yyyy/MM/dd HH:mm tt") : "",
                LastUserDeletedBill = Db.tbl_users.Where(u => u.Id == item.LastActionUserId && u.SysK == SysK).Select(u => u.user_name).FirstOrDefault()
            }).ToList();

            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            foreach (var item in data)
            {
                if (lang != "ar")
                {
                    item.Type = Helper.ToEnglish(item.Type);
                }
            }

            var TotalFinal = query.Sum(x => x.FinalValue) ?? 0;
            var totalFinal = TotalFinal.removeZeros().ToString();

            var summary = new DeletedOrdersSummary
            {
                TotalFinal = totalFinal,
            };

            return PagedResponse<DeletedOrderVM, DeletedOrdersSummary>.Create(data, dto.Page, dto.PageSize, totalCounts, summary);
        }
        public async Task<PagedResponse<PurchaseBillsVM, PurchaseSummary>> GetPurchaseBillsAsync(
            PaginationDTO dto,
            PurchaseBillsSM sm,
            SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new PurchaseBillsSM();

            var query = Db.tbl_purchase_bills
                .Where(u => u.IsDeleted != true && u.SysK == SysK);

            #region Filteration
            if (!string.IsNullOrEmpty(dto.Search))
            {
                string txt = dto.Search.Trim();
                int txtNo = 0;
                int.TryParse(txt, out txtNo);
                query = query.Where(p => (p.No == txtNo) || (p.ExternalBillNo != null && p.ExternalBillNo.Contains(txt)) ||
                         (p.tbl_clients != null &&
                         (p.tbl_clients.client_name.Contains(txt) ||
                          p.tbl_clients.client_phone.Contains(txt))));
            }

            if (sm.VendorId != null)
            {
                query = query.Where(p => p.Client_Id == sm.VendorId);
            }
            if (sm.IsRefund != null)
            {
                bool isRefund = sm.IsRefund.Value;
                query = query.Where(p => p.Is_Refund == isRefund);
            }
            if (sm.FromNum != null)
            {
                query = query.Where(p => p.No >= sm.FromNum);
            }
            if (sm.ToNum != null)
            {
                query = query.Where(p => p.No <= sm.ToNum);
            }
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
            if (sm.StoreId != null)
            {
                query = query.Where(p => p.Store_Id == sm.StoreId);
            }
            if (sm.BranchId != null)
            {
                query = query.Where(p => p.Branch_Id == sm.BranchId);
            }
            #endregion

            var totalCounts = await query.CountAsync();

            // 🌟 تطبيق الترتيب الديناميكي مع ضمان وجود OrderBy افتراضي دائماً لمنع خطأ الـ Skip
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                switch (sortingDto.ColumnName.Trim().ToLowerInvariant())
                {
                    case "billno":
                    case "no":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.No)
                            : query.OrderByDescending(p => p.No);
                        break;

                    case "externalbillno":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.ExternalBillNo).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.ExternalBillNo).ThenBy(p => p.No);
                        break;

                    case "date":
                    case "time":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.Date).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.Date).ThenBy(p => p.No);
                        break;

                    case "suppliername":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.tbl_clients.client_name).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.tbl_clients.client_name).ThenBy(p => p.No);
                        break;

                    case "billtype":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.Is_Refund).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.Is_Refund).ThenBy(p => p.No);
                        break;

                    case "total":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.Total).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.Total).ThenBy(p => p.No);
                        break;

                    case "discountpercent":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.DiscountPercent).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.DiscountPercent).ThenBy(p => p.No);
                        break;

                    case "discountvalue":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.DiscountValue).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.DiscountValue).ThenBy(p => p.No);
                        break;

                    case "totalafterdiscount":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.TotalAfterDiscount).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.TotalAfterDiscount).ThenBy(p => p.No);
                        break;

                    case "taxpercent":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.VatPercent).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.VatPercent).ThenBy(p => p.No);
                        break;

                    case "taxvalue":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.VatValue).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.VatValue).ThenBy(p => p.No);
                        break;

                    case "totalaftertax":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.TotalAfterVat).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.TotalAfterVat).ThenBy(p => p.No);
                        break;

                    case "finalvalue":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.FinalValue).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.FinalValue).ThenBy(p => p.No);
                        break;

                    case "paid":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.Paid).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.Paid).ThenBy(p => p.No);
                        break;

                    case "rest":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.Rest).ThenBy(p => p.No)
                            : query.OrderByDescending(p => p.Rest).ThenBy(p => p.No);
                        break;

                    default:
                        query = query.OrderByDescending(p => p.No);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.No);
            }

            var rawData = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            var data = rawData.Select(item => new PurchaseBillsVM
            {
                BillId = item.Id,
                BillNo = item.No,
                ExternalBillNo = item.ExternalBillNo,
                Date = item.Date.ToString("dd/MM/yyyy"),
                Time = item.Date.ToString("hh:mm tt"),
                SupplierName = item.tbl_clients?.client_name ?? "---",
                BillType = (item.Is_Refund ?? false) ? Messages.PurchaseReturn : Messages.PurchaseBill,
                Total = Math.Round(item.Total ?? 0, 2),
                DiscountPercent = Math.Round(item.DiscountPercent ?? 0, 2),
                DiscountValue = Math.Round(item.DiscountValue ?? 0, 2),
                TotalAfterDiscount = Math.Round(item.TotalAfterDiscount ?? 0, 2),
                TaxValue = Math.Round(item.VatValue ?? 0, 2),
                TaxPercent = Math.Round(item.VatPercent ?? 0, 2),
                TotalAfterTax = Math.Round(item.TotalAfterVat ?? 0, 2),
                FinalValue = Math.Round(item.FinalValue ?? 0, 2),
                Paid = Math.Round(item.Paid ?? 0, 2),
                Rest = Math.Round(item.Rest ?? 0, 2),
                StoreName = item.tbl_stores?.store_name,
                BranchName = item.tbl_branches?.branch_name,
                Notes = item.Notes
            }).ToList();

            var totalFinal = (await query.SumAsync(x => (decimal?)x.FinalValue) ?? 0).ToString("0.00");
            var totalPaid = (await query.SumAsync(x => (decimal?)x.Paid) ?? 0).ToString("0.00");
            var totalReset = (await query.SumAsync(x => (decimal?)x.Rest) ?? 0).ToString("0.00");

            var summary = new PurchaseSummary
            {
                TotalFinal = totalFinal,
                TotalPaid = totalPaid,
                TotalReset = totalReset
            };

            return PagedResponse<PurchaseBillsVM, PurchaseSummary>.Create(data, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public async Task<SaleBillDetailsResponseVM> GetSaleBillsDetailsAsync(string billId, bool includeDeleted = false)
        {
            var bill = await Db.tbl_SaleBills.FirstOrDefaultAsync(p => p.Id == billId && p.SysK == SysK);

            if (bill == null)
                throw new NotFoundException(Messages.InvoiceNotFoundOrDeleted);

            var stockPermmison = await Db.tbl_stock_permissions.Include(x => x.tbl_stores).FirstOrDefaultAsync(s => s.ConstraintRowId == billId && (includeDeleted || s.IsDeleted != true) && s.SysK == SysK);

            List<SaleBillTransactionsVM> SaleBillTransactionsVMs = new List<SaleBillTransactionsVM>();

            var transactionsQuery = Db.tbl_sale_bill_transactions.Where(p => p.sale_bill_Id == billId && p.SysK == SysK);

            if (!includeDeleted)
            {
                transactionsQuery = transactionsQuery
                    .Where(p => p.IsDeleted != true);
            }

            var transactions = await transactionsQuery
                .Include(t => t.tbl_product)
                .Include(t => t.tbl_component)
                .Include(t => t.tbl_units)
                .OrderBy(p => p.No)
                .ToListAsync();

            foreach (var item in transactions)
            {
                bool isProduct = item.tbl_product != null;

                var productId =
                   isProduct ? item.Product_Id : item.tbl_component != null
                   ? item.ComponentId : null;

                var productName =
                    isProduct ? item.tbl_product.Name : item.tbl_component != null
                    ? item.tbl_component.Name : "";

                var unitName =
                    item.tbl_units != null ? item.tbl_units.Name : "";

                SaleBillTransactionsVMs.Add(new SaleBillTransactionsVM
                {
                    Id = item.Id,
                    RelatedTransactionId = item.RelatedTransactionId,
                    ItemId = productId,
                    IsItem = isProduct,
                    No = item.No,
                    ProductName = productName,
                    Quantity = item.Quantity?.removeZeros(),
                    UnitId = item.UnitId,
                    UnitName = unitName,
                    UnitPrice = item.UnitPrice?.removeZeros(),
                    TotalBeforeDiscont = item.TotalBeforeDiscont?.removeZeros(),
                    DiscountPercent = item.DiscountPercent?.removeZeros(),
                    DiscountValue = item.DiscountValue.Value.removeZeros(),
                    TotalPrice = item.TotalPrice.Value.removeZeros(),
                    Notes = item.Notes
                });
            }

            var TotalAfterDiscount = Math.Round(bill.TotalAfterDiscount.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();

            var safes = await Db.tbl_MoneySafeTrxs.Where(p => p.IsDeleted != true && p.BillId == billId && p.SysK == SysK)
                .Select(p => new BillSafesDTO { SafeId = p.SafeId, Value = (bill.is_refund ?? false) ? p.MoneyOut.Value : p.MoneyIn.Value }).ToListAsync();

            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var billType = bill.type == null
                ? Messages.NotRegistered
                : (CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "ar"
                    ? Helper.ToEnglish(bill.type.ToString())
                    : bill.type.ToString());

            var summary = new SaleBillDetailsVM
            {
                ClientNo = bill.tbl_clients != null ? bill.tbl_clients.client_no.ToString() : "",
                TotalAfterVat = Math.Round(bill.TotalAfterVat ?? 0).removeZeros().ToString(),
                DisValue = Math.Round(bill.DiscountValue ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                DisPercent = Math.Round(bill.DiscountPercent ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                VatValue = Math.Round(bill.VatValue ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                VatPercent = Math.Round(bill.VatPercent ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                TotalAfterDiscount = TotalAfterDiscount,
                lPaid = Math.Round(bill.Paid ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                Rest = Math.Round(bill.Rest ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                RestPaid = Math.Round(bill.RestPaid ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                CashPaid = Math.Round(bill.CashPaid ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                VisaPaid = Math.Round(bill.VisaPaid ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                Bill_Paid = Math.Round(bill.Bill_Paid ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                Bill_Rest = Math.Round(bill.Bill_Rest ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                BillTotal = Math.Round(bill.Total ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                Final = Math.Round(bill.FinalValue ?? 0, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                DeliveryService = bill.ChargingCost == null ? Messages.NotRegistered : bill.ChargingCost.ToString(),
                Service = bill.Service == null ? Messages.NotRegistered : bill.Service.ToString(),
                TotalAfterService = bill.TotalAfterService == null ? TotalAfterDiscount : bill.TotalAfterService.ToString(),
                Date = bill.Date,
                BillNo = bill.Count.ToString(),
                StoreId = stockPermmison?.store_id,
                StoreName = stockPermmison?.tbl_stores.store_name,
                SessionId = bill.Session_Id,
                CashierId = bill.User_Id,
                Casher = bill.tbl_users?.user_name ?? "",
                ClientPhone = bill.Client_Phone,
                ClientId = bill.Client_Id,
                Client = bill.Client_Name,
                Addresse = bill.Client_Address,
                RoomId = bill.RoomId,
                DeviceId = bill.DeviceId,
                DeliveryId = bill.DeliveryManId,
                DeliveryMan = bill.tbl_deliverymen == null ? Messages.NotRegistered : bill.tbl_deliverymen.de_name,
                HallId = bill.TableId == null ? null : bill.tbl_Tables.TableCategoryId,
                TableId = bill.TableId,
                TableNo = bill.tbl_Tables == null ? Messages.NotRegistered : bill.tbl_Tables.No.ToString(),
                TypeId = Helper.FromArabic(bill.type).ToString(),
                Type = billType,
                CaptinId = bill.SalaCaptinId,
                Captin = bill.SalaCaptinId == null ? Messages.NotRegistered : bill.tbl_SalaCaptain.sc_Name.ToString(),
                PaymentTypeId = bill.paymentTypeId?.ToString() ?? null,
                PaymentType = bill.paymentTypeId == 2 ? Messages.CreditPayment : Messages.Cash,
                PaymentMethodId = bill.Is_Cash == true ? "1" : bill.CashPaid > 0 && bill.VisaPaid > 0 ? "3" : "2",
                PaymentMethod = bill.IsCashVisa == true ? $"{Messages.CashType} & {Messages.Visa}" : bill.IsVisa == true ? Messages.Visa : bill.Is_Cash == true ? Messages.CashType : "خزن",
                TreasuryId = bill.IsManyMoneySafes == true ? null : safes.FirstOrDefault()?.SafeId,
                Safes = bill.IsManyMoneySafes == true ? safes : null,
                IsManyMoneySafes = bill.IsManyMoneySafes
            };
            return new SaleBillDetailsResponseVM
            {
                TotalCounts = SaleBillTransactionsVMs.Count(),
                Summary = summary,
                Data = SaleBillTransactionsVMs
            };
        }
        public async Task<PurchaseBillDetailsResponseVM> GetPurchaseBillsDetailsAsync(string billId)
        {
            List<PurchaseBillTransactionsVM> PurchaseBillTransactionsVMs = new List<PurchaseBillTransactionsVM>();

            var bill = await Db.tbl_purchase_bills
                .FirstOrDefaultAsync(p => p.Id == billId && p.SysK == SysK && p.IsDeleted != true);
            if (bill is null)
                throw new NotFoundException(Messages.InvoiceNotFoundOrDeleted);

            var transactions = await Db.tbl_Purchase_Bill_Transactions
                .Include(x => x.tbl_product)
                .Include(x => x.tbl_component)
                .Where(x => x.Bill_Id == billId && x.SysK == SysK && x.IsDeleted != true)
                .OrderBy(x => x.No)
                .ToListAsync();

            foreach (var item in transactions)
            {
                bool isProduct = item.ItemId != null;

                PurchaseBillTransactionsVMs.Add(new PurchaseBillTransactionsVM
                {
                    Id = item.Id,
                    No = item.No,
                    ItemId = isProduct ? item.ItemId : null,
                    ComponentId = isProduct ? null : item.Component_Id,
                    ProductName = isProduct ? item.tbl_product?.Name : item.tbl_component?.Name,
                    Quantity = item.Quantity?.removeZeros(),
                    UnitId = item.UnitId,
                    UnitPrice = item.UnitPrice?.removeZeros(),
                    TotalPrice = item.TotalPrice.Value.removeZeros(),
                    VatValue = item.VatValue?.removeZeros(),
                    TotalAfterVat = item.TotalAfterVat?.removeZeros(),
                    Type = isProduct ? Messages.Item : Messages.Component
                });
            }
            var safes = await Db.tbl_MoneySafeTrxs.Where(p => p.IsDeleted != true && p.BillId == billId && p.SysK == SysK).Select(p => p.SafeId).ToListAsync();
            var summary = new PurchaseBillSummaryVM
            {
                VendorNo = bill.tbl_clients != null ? bill.tbl_clients.client_no.ToString() : "",
                VatValue = Math.Round(bill.VatValue.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                VatPercent = Math.Round(bill.VatPercent.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                TotalAfterVat = Math.Round(bill.TotalAfterVat.Value).removeZeros().ToString(),
                DisValue = Math.Round(bill.DiscountValue.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                DisPercent = Math.Round(bill.DiscountPercent.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                TotalAfterDiscount = Math.Round(bill.TotalAfterDiscount.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                Paid = Math.Round(bill.Paid.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                Rest = Math.Round(bill.Rest.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                BillTotal = Math.Round(bill.Total.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                Final = Math.Round(bill.FinalValue.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString(),
                DeliveryService = bill.ChargingCost == null ? Messages.NotRegistered : bill.ChargingCost.ToString(),
                BillDate = bill.Date.ToString("yyyy-MM-dd"),
                BillTime = bill.Date.ToLongTimeString(),
                Casher = bill.tbl_users.user_name,
                BillNo = bill.No.ToString(),
                VendorId = bill.Client_Id,
                VendorPhone = bill.tbl_clients != null ? bill.tbl_clients.client_phone : "",
                VendorName = bill.tbl_clients != null ? bill.tbl_clients.client_name : "",
                StoreId = bill.Store_Id,
                StoreName = bill.tbl_stores != null ? bill.tbl_stores.store_name : "",
                SafeId = safes.Count() != 0 ? safes.FirstOrDefault() : null,
                Notes = bill.Notes ?? ""
            };
            return new PurchaseBillDetailsResponseVM
            {
                TotalCounts = PurchaseBillTransactionsVMs.Count(),
                Summary = summary,
                Data = PurchaseBillTransactionsVMs
            };
        }
        public async Task<List<ProductOfferCategoryDto>> GetCurrentCategoryOffers()
        {
            string offerCatId = await Db.tbl_Company
                .Where(p => p.SysK == SysK && p.IsDeleted != true)
                .Select(x => x.DefaultCategoryId)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(offerCatId))
                throw new BadRequestException(Messages.OffersSectionMustBeSelected);

            var offers = await Db.tbl_product
                .Where(p => p.Deleted != true && p.TypeId == 2 && p.Category_Id == offerCatId && p.SysK == SysK)
                .OrderBy(p => p.No)
                .ToListAsync();
            var categoriesLookup = await Db.tbl_categories
            .Where(c => c.SysK == SysK && c.IsDeleted != true)
            .Select(c => new
            {
                c.Id,
                c.category_name
            }).ToListAsync();
            return offers.Select(p => new ProductOfferCategoryDto
            {
                Id = p.Id,
                No = p.No,
                Name = p.Name,
                Price = p.PriceList,
                Barcode = p.Barcode,

                SupportedCategories = (p.IfOfferSupportedCats ?? "")
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => categoriesLookup
                        .Where(c => c.Id == id)
                        .Select(c => new OfferCategoryDto
                        {
                            Id = c.Id,
                            Name = c.category_name
                        })
                        .FirstOrDefault())
                    .Where(c => c != null)
                    .ToList()

            }).ToList();
        }

        public ReportDTO GetSaleBillReport(SaleBillReport sm)
        {
            sm = sm ?? new SaleBillReport();
            tbl_casher_sessions session = null;

            string locale = Db.tbl_branches.Where(p => p.Id == BranchId && p.SysK == SysK && p.IsDeleted != true).Select(x => x.Locale).FirstOrDefault();
            string where = $" And tbl_SaleBills.SysK = '{SysK}' ";
            string wherePayment = $" And tbl_client_payments.SysK = '{SysK}' ";

            if (sm.FromNo != null)
                where = where + $"  and Count >= {sm.FromNo.Value} ";

            if (sm.ToNo != null)
                where = where + $" and Count <= {sm.ToNo.Value} ";

            if (sm.FromDate != null)
            {
                where = where + $" and Date >= '{sm.FromDate.Value.ToString("  yyyy - MM - dd    HH:mm")}' ";
                wherePayment = wherePayment + $" and Date_Time >= '{sm.FromDate.Value.ToString("  yyyy - MM - dd    HH:mm")}' ";
            }
            if (sm.ToDate != null)
            {
                where = where + $" and Date <= '{sm.ToDate.Value.ToString("  yyyy - MM - dd    HH:mm")}'";
                wherePayment = wherePayment + $" and Date_Time  <= '{sm.ToDate.Value.ToString("  yyyy - MM - dd    HH:mm")}' ";
            }

            if (!string.IsNullOrEmpty(sm.ClientId))
                where = where + $" and Client_Id  = '{sm.ClientId}'";

            if (!string.IsNullOrEmpty(sm.DeliveryId))
                where = where + $" and DeliveryManId  = '{sm.DeliveryId}'";

            if (sm.IsRefund != null)
            {
                bool isRefund = sm.IsRefund.Value ? true : false;

                where += $" AND ISNULL(tbl_SaleBills.is_refund,0) = '{isRefund}' ";
            }

            if (sm.TypeIndex != null)
            {
                string type = Helper.ToArabic((OrderType)sm.TypeIndex);
                where += $" and type = N'{type}' ";
            }

            if (sm.IsCash != null)
            {
                if (sm.IsCash.Value)
                {
                    where = where + $" and paymentTypeId = N'1'";
                }
                else
                {
                    where = where + $" and paymentTypeId = N'2'";
                }
            }

            if (!string.IsNullOrEmpty(sm.SessionId))
                where = where + $" and tbl_SaleBills.Session_Id = N'{sm.SessionId}'";
            bool isEng = sm.LangIndex == 1;
            string sqlCulture = isEng ? "en-US" : "ar-EG";
            string saleText = isEng ? "Sale" : "بيع";
            string refundText = isEng ? "Sale Refund" : "مرتجع بيع";

            string query = $@"
                                  DECLARE @Locale NVARCHAR(20) = N'{locale}'
                                  SELECT  tbl_SaleBills.Date, tbl_SaleBills.Count, tbl_SaleBills.Client_Name, tbl_SaleBills.Client_Phone,  CASE 
                                    WHEN {(isEng ? "1=1" : "1=0")} AND (tbl_SaleBills.type = N'تيك اواي' OR tbl_SaleBills.type = N'سفري') THEN N'Takeaway'
                                    WHEN {(isEng ? "1=1" : "1=0")} AND (tbl_SaleBills.type = N'دليفري' OR tbl_SaleBills.type = N'توصيل') THEN N'Delivery'
                                    WHEN {(isEng ? "1=1" : "1=0")} AND (tbl_SaleBills.type = N'صالة' OR tbl_SaleBills.type = N'محلي') THEN N'Dine In'
              
                                    WHEN @Locale = N'سعودي' AND tbl_SaleBills.type = N'تيك اواي' THEN N'سفري'
                                    WHEN @Locale = N'سعودي' AND tbl_SaleBills.type = N'دليفري' THEN N'توصيل'
                                    WHEN @Locale = N'سعودي' AND tbl_SaleBills.type = N'صالة'    THEN N'محلي'
                                    ELSE tbl_SaleBills.type END AS type,
                                      tbl_users.user_name, tbl_SaleBills.Total, tbl_SaleBills.DiscountValue, tbl_SaleBills.Service, tbl_SaleBills.VatValue, 
                                          tbl_SaleBills.ChargingCost, tbl_SaleBills.FinalValue, tbl_SaleBills.CashPaid,
						                 (CASE WHEN tbl_SaleBills.is_refund = 0 OR tbl_SaleBills.is_refund IS NULL 
                                                   THEN N'{saleText}' 
                                                   ELSE N'{refundText}' 
                                                    END) AS billType,
                                		  tbl_SaleBills.is_refund, tbl_SaleBills.VisaPaid, tbl_deliverymen.de_name, tbl_SaleBills.IsDeleted
                                  FROM    tbl_SaleBills LEFT OUTER JOIN
                                          tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id And tbl_SaleBills.SysK = tbl_users.SysK LEFT OUTER JOIN
                                          tbl_deliverymen ON tbl_SaleBills.DeliveryManId = tbl_deliverymen.Id And tbl_SaleBills.SysK = tbl_deliverymen.SysK
                                  WHERE  (ISNULL(tbl_SaleBills.IsDeleted,0) <> 1) and (tbl_SaleBills.IsDone = 1) {where} 
                                  ORDER BY Count desc";

            #region summation
            string SumsaleBills = "0";
            var SumsaleBillsT = f.GetDataTable($@"SELECT Sum(tbl_SaleBills.FinalValue) 
                                                              FROM       tbl_SaleBills 
                                                              WHERE     (ISNULL(tbl_SaleBills.IsDeleted,0) <> 1) and (tbl_SaleBills.IsDone = 1) and (tbl_SaleBills.is_refund = 0 or tbl_SaleBills.is_refund is null) {where}  
                                                 ");
            if (SumsaleBillsT.Rows.Count > 0)
            {
                if (SumsaleBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumsaleBills = SumsaleBillsT.Rows[0][0].ToString();
                }
            }

            string SumServiceSaleBills = "0";
            var SumServiceSaleBillsT = f.GetDataTable($@"SELECT Sum(tbl_SaleBills.Service) 
                                                                     FROM       tbl_SaleBills 
                                                                                             
                                                                     WHERE     (ISNULL(tbl_SaleBills.IsDeleted,0) <> 1) and (tbl_SaleBills.IsDone = 1) and (tbl_SaleBills.is_refund = 0 or tbl_SaleBills.is_refund is null) {where}  
                                                 ");
            if (SumServiceSaleBillsT.Rows.Count > 0)
            {
                if (SumServiceSaleBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumServiceSaleBills = SumServiceSaleBillsT.Rows[0][0].ToString();
                }
            }

            string SumRefundedBills = "0";
            var SumRefundedBillsT = f.GetDataTable($@"SELECT        Sum(tbl_SaleBills.FinalValue) 
                                                 FROM            tbl_SaleBills 
                                                 WHERE(ISNULL(tbl_SaleBills.IsDeleted,0) <> 1) and (tbl_SaleBills.IsDone = 1) and (tbl_SaleBills.is_refund=1 ) {where}  
                                                 ");

            if (SumRefundedBillsT.Rows.Count > 0)
            {
                if (SumRefundedBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumRefundedBills = SumRefundedBillsT.Rows[0][0].ToString();
                }
            }


            string SumCashBills = "0";
            var SumCashBillsT = f.GetDataTable($@"SELECT        Sum(tbl_SaleBills.CashPaid) 
                                                 FROM            tbl_SaleBills 
                                                 WHERE(ISNULL(tbl_SaleBills.IsDeleted,0) <> 1) and (tbl_SaleBills.IsDone = 1) and (tbl_SaleBills.is_refund = 0 or tbl_SaleBills.is_refund is null) {where}  
                                                 "); ;

            if (SumCashBillsT.Rows.Count > 0)
            {
                if (SumCashBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumCashBills = SumCashBillsT.Rows[0][0].ToString();
                }
            }

            string SumVisaBills = "0";
            var SumVisaBillsT = f.GetDataTable($@"SELECT        Sum(tbl_SaleBills.VisaPaid) 
                                                 FROM            tbl_SaleBills 
                                                 WHERE(ISNULL(tbl_SaleBills.IsDeleted,0) <> 1) and (tbl_SaleBills.IsDone = 1) and (tbl_SaleBills.is_refund = 0 or tbl_SaleBills.is_refund is null) {where}  
                                                 "); ;

            if (SumVisaBillsT.Rows.Count > 0)
            {
                if (SumVisaBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumVisaBills = SumVisaBillsT.Rows[0][0].ToString();
                }
            }


            string SumTotalBills = "0";
            var SumTotalBillsT = f.GetDataTable($@"SELECT        Sum(tbl_SaleBills.Total) 
                                                 FROM            tbl_SaleBills 
                                                 WHERE(ISNULL(tbl_SaleBills.IsDeleted,0) <> 1) and (tbl_SaleBills.IsDone = 1) and (tbl_SaleBills.is_refund = 0 or tbl_SaleBills.is_refund is null) {where}  
                                                 "); ;

            if (SumTotalBillsT.Rows.Count > 0)
            {
                if (SumTotalBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumTotalBills = SumTotalBillsT.Rows[0][0].ToString();
                }
            }

            string SumTaxBills = "0";
            var SumTaxBillsT = f.GetDataTable($@"SELECT        Sum(tbl_SaleBills.VatValue) 
                                                 FROM            tbl_SaleBills 
                                                                      
                                                 WHERE(ISNULL(tbl_SaleBills.IsDeleted,0) <> 1) and (tbl_SaleBills.IsDone = 1) and (tbl_SaleBills.is_refund = 0 or tbl_SaleBills.is_refund is null) {where}  
                                                 "); ;

            if (SumTaxBillsT.Rows.Count > 0)
            {
                if (SumTaxBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumTaxBills = SumTaxBillsT.Rows[0][0].ToString();
                }
            }

            string SumDiscountBills = "0";
            var SumDiscountBillsT = f.GetDataTable($@"SELECT        Sum(tbl_SaleBills.DiscountValue) 
                                                 FROM            tbl_SaleBills 
                                                                          
                                                 WHERE(ISNULL(tbl_SaleBills.IsDeleted,0) <> 1) and (tbl_SaleBills.IsDone = 1) and (tbl_SaleBills.is_refund = 0 or tbl_SaleBills.is_refund is null) {where}  
                                                 "); ;

            if (SumDiscountBillsT.Rows.Count > 0)
            {
                if (SumDiscountBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumDiscountBills = SumDiscountBillsT.Rows[0][0].ToString();
                }

            }

            string SumChargingCostBills = "0";
            var SumChargingCostBillsT = f.GetDataTable($@"SELECT        Sum(tbl_SaleBills.ChargingCost) 
                                                 FROM            tbl_SaleBills LEFT OUTER JOIN
                                                                          tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id 
                                                 WHERE(ISNULL(tbl_SaleBills.IsDeleted,0) <> 1) and (tbl_SaleBills.IsDone = 1) and (tbl_SaleBills.is_refund = 0 or tbl_SaleBills.is_refund is null) {where}  
                                                 "); ;

            if (SumChargingCostBillsT.Rows.Count > 0)
            {
                if (SumChargingCostBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumChargingCostBills = SumChargingCostBillsT.Rows[0][0].ToString();
                }

            }

            string SumRestBills = "0";
            var SumRestBillsT = f.GetDataTable($@"SELECT        Sum(tbl_SaleBills.RestPaid) 
                                                 FROM            tbl_SaleBills LEFT OUTER JOIN
                                                                          tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id 
                                                 WHERE(ISNULL(tbl_SaleBills.IsDeleted,0) <> 1) and (tbl_SaleBills.IsDone = 1) and (tbl_SaleBills.is_refund = 0 or tbl_SaleBills.is_refund is null) {where}  
                                                 "); ;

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
                                                 WHERE(tbl_client_payments.IsDeleted <> 1 or tbl_client_payments.IsDeleted is null)  {wherePayment}  
                                                 "); ;

            if (SumClientsPaymentsBillsT.Rows.Count > 0)
            {

                if (SumClientsPaymentsBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumClientsPaymentsBills = SumClientsPaymentsBillsT.Rows[0][0].ToString();
                }
            }
            #endregion

            string reportName = locale == "سعودي" ? "Salesbills_AR_Suadi.rpt" : "Salesbills_AR.rpt";
            string reportTitle = "تقرير فواتير البيع";
            if (sm.LangIndex == 1)
            {
                reportName = "Salesbills_EN.rpt";
                reportTitle = "Sales bills Reports";
            }
            if (!string.IsNullOrEmpty(sm.SessionId))
            {
                session = Db.tbl_casher_sessions.Find(session, SysK);
            }

            var parameters = new Dictionary<string, object>
            {
                { "Casher",  session == null ? "" : session.tbl_users.user_name.ToString() },
                { "StartDate", session == null ? DateTime.Now.ToString("yyyy-MM-dd HH:mm") : (session.DateFrom.HasValue ? session.DateFrom.Value.ToString("yyyy-MM-dd HH:mm") : "")},
                { "EndDate",   session == null ? DateTime.Now.ToString("yyyy-MM-dd HH:mm") : (session.DateTo.HasValue ? session.DateTo.Value.ToString("yyyy-MM-dd HH:mm") : "") },
                { "SumsaleBills", SumsaleBills},
                { "SumServiceSaleBills", SumServiceSaleBills},
                { "SumRefundedBills", SumRefundedBills},
                { "SumCashBills",  SumCashBills },
                { "SumVisaBills",  SumVisaBills },
                { "SumTaxBills",  SumTaxBills },
                { "SumTotalBills",  SumTotalBills },
                { "SumDiscountBills",  SumDiscountBills },
                { "SumChargingCostBills",  SumChargingCostBills },
                { "SumRestBills",  SumRestBills },
                { "SumClientsPayments",  SumClientsPaymentsBills },
                { "SalesBalance",  decimal.Parse(SumsaleBills) - decimal.Parse(SumRefundedBills) },
            };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = parameters
            };
        }

        public async Task DeleteSaleBillAsync(string billId)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var saleBill = await Db.tbl_SaleBills.SingleOrDefaultAsync(p => p.Id == billId && p.IsDeleted != true && p.SysK == SysK);

                    if (saleBill == null)
                        throw new NotFoundException(Messages.InvoiceNotFound);

                    saleBill.IsDeleted = true;
                    saleBill.LastActionUserId = UserId;
                    saleBill.LastModifiedDate = DateTime.Now;

                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", saleBill.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    var transactionsList = saleBill.tbl_sale_bill_transactions
                        .Where(p => p.IsDeleted != true)
                        .ToList();

                    foreach (var tx in transactionsList)
                    {
                        tx.IsDeleted = true;
                        tx.IsPermanentlyDeleted = false;
                        tx.LastActionUserId = UserId;
                        tx.LastModifiedDate = DateTime.Now;

                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_sale_bill_transactions",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", tx.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    var permission = Db.tbl_stock_permissions
                                    .FirstOrDefault(p =>
                                        p.ConstraintRowId == saleBill.Id &&
                                        p.SysK == SysK &&
                                        p.IsDeleted != true);

                    if (permission != null)
                    {
                        var infos = await Db.tbl_stock_permissions_info
                            .Where(p =>
                                      p.stock_permission_id == permission.Id &&
                                      p.SysK == SysK &&
                                      p.IsDeleted != true)
                            .ToListAsync();

                        foreach (var info in infos)
                        {
                            info.IsDeleted = true;
                            info.LastActionUserId = UserId;
                            info.LastModifiedDate = DateTime.Now;

                            ServerChanges.SaveServerChanges(new ServerChangeDTO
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
                                SysK = Uow.SysK
                            });
                        }

                        permission.IsDeleted = true;
                        permission.LastActionUserId = UserId;
                        permission.LastModifiedDate = DateTime.Now;

                        ServerChanges.SaveServerChanges(new ServerChangeDTO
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
                            SysK = Uow.SysK
                        });
                    }

                    string countStr = saleBill.Count.ToString();

                    var boxOut = Db.tbl_box_inout
                        .FirstOrDefault(p =>
                            p.IsDeleted != true &&
                            p.SysK == SysK &&
                            p.Side.Contains("قيمة توصيل فاتورة") &&
                            p.Side.Contains(countStr));

                    if (boxOut != null)
                    {
                        boxOut.IsPermanentlyDeleted = false;
                        boxOut.IsDeleted = true;
                        boxOut.LastActionUserId = UserId;
                        boxOut.LastModifiedDate = DateTime.Now;

                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_box_inout",
                            keysValues = new List<KeyValuePair<string, string>>
                             {
                                 new KeyValuePair<string, string>("Id", boxOut.Id)
                             },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    var safeTransactions = Db.tbl_MoneySafeTrxs
                          .Where(p =>
                              p.BillId == saleBill.Id &&
                              p.SysK == SysK &&
                              p.IsDeleted != true)
                          .ToList();

                    foreach (var trx in safeTransactions)
                    {
                        trx.IsPermanentlyDeleted = false;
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

                    transaction.Commit();

                    f.InsertIntoLog(
                    "tbl_SaleBills",
                    "سجل بحث المبيعات",
                    "حذف",
                    "حذف فاتورة بيع",
                    null,
                    null,
                    billId,
                    UserId,
                    null,
                    SysK
                    );

                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public async Task<PagedResponse<SaleBillVM, SaleBillSummary>> GetBillsByDateRangeAsync(DateTime from, DateTime to, bool deliveryOnly = false)
        {
            var query = Db.tbl_SaleBills.Where(p =>
                p.IsDeleted != true &&
                p.IsDone == true &&
                p.SysK == SysK &&
                p.Date >= from &&
                p.Date < to);

            if (deliveryOnly)
            {
                query = query.Where(p => p.DeliveryManId != null);
            }

            var totalCounts = await query.CountAsync();

            var rawData = await query
                .OrderByDescending(p => p.Count)
                .ToListAsync();

            var locale = Db.tbl_branches
                .Where(p =>
                       p.Id == BranchId &&
                       p.SysK == SysK &&
                       p.IsDeleted != true)
                .Select(p => p.Locale)
                .FirstOrDefault();

            var data = rawData.Select(item => new SaleBillVM
            {
                BillId = item.Id,
                No = item.Count,
                Date = item.Date.ToString("dd/MM/yyyy"),
                Time = item.Date.ToString("hh:mm tt"),
                ClientPhone = item.Client_Phone ?? "",
                ClientName = item.Client_Name ?? "---",
                ClientAddress = item.Client_Address ?? "---",
                CasherName = item.tbl_users != null ? item.tbl_users.user_name : "",
                DeliveryManName = item.DeliveryManId != null ? item.tbl_deliverymen.de_name : "",
                CaptainName = item.SalaCaptinId != null ? item.tbl_SalaCaptain.sc_Name : "",
                Type = Helper.GetOrderTypeByLocale(item.type, locale),
                TableNo = item.tbl_Tables != null ? $"{item.tbl_Tables.TablesCategory?.Name} ( {item.tbl_Tables.No} )" : "",
                BillType = (item.is_refund == true ? Messages.SalesReturn : Messages.saleBill) + "  " + (item.Is_Cash == false ? Messages.Visa : item.paymentTypeId == 2 ? " " + Messages.Agel : " " + Messages.Nakdy),
                TimeDuration = item.TableTime ?? "",
                Total = Math.Round(item.Total ?? 0, 2, MidpointRounding.AwayFromZero),
                DiscountPercent = Math.Round(item.DiscountPercent ?? 0, 2, MidpointRounding.AwayFromZero),
                DiscountValue = Math.Round(item.DiscountValue ?? 0, 2, MidpointRounding.AwayFromZero),
                TotalAfterDiscount = Math.Round(item.TotalAfterDiscount ?? 0, 2, MidpointRounding.AwayFromZero),
                Service = Math.Round(item.Service ?? 0, 2, MidpointRounding.AwayFromZero),
                TotalAfterService = Math.Round(item.TotalAfterService ?? 0, 2, MidpointRounding.AwayFromZero),
                TaxPercent = Math.Round(item.VatPercent ?? 0, 2, MidpointRounding.AwayFromZero),
                TaxValue = Math.Round(item.VatValue ?? 0, 2, MidpointRounding.AwayFromZero),
                TotalAfterTax = Math.Round(item.TotalAfterVat ?? 0, 2, MidpointRounding.AwayFromZero),
                ChargingCost = Math.Round(item.ChargingCost ?? 0, 2, MidpointRounding.AwayFromZero),
                FinalValue = Math.Round(item.FinalValue ?? 0, 3, MidpointRounding.AwayFromZero),
                CashPaid = Math.Round(item.CashPaid ?? 0, 3, MidpointRounding.AwayFromZero),
                VisaPaid = item.VisaPaid ?? 0,
                BillRest = item.RestPaid ?? 0
            }).ToList();

            var summary = new SaleBillSummary
            {
                TotalFinal = data.Sum(x => x.FinalValue ?? 0),
                TotalPaidCash = data.Sum(x => x.CashPaid ?? 0),
                TotalPaidVisa = data.Sum(x => x.VisaPaid ?? 0),
                TotalService = data.Sum(x => x.Service ?? 0),
                TotalDisValue = data.Sum(x => x.DiscountValue ?? 0),
                TotalTaxValue = data.Sum(x => x.TaxValue ?? 0),
                TotalChargingCost = data.Sum(x => x.ChargingCost ?? 0),
                SalaCaptinCount = rawData.Count(x => x.type == "صالة").ToString(),
                DeliveryCount = rawData.Count(x => x.type == "دليفري").ToString(),
                TakeAwayCount = rawData.Count(x => x.type == "تيك اواي").ToString()
            };

            return PagedResponse<SaleBillVM, SaleBillSummary>
                .Create(
                    data,
                    1,
                    data.Count,
                    totalCounts,
                    summary);
        }

        public tbl_SaleBills GetSaleBillById(string billId)
        {
            return Db.tbl_SaleBills
                     .SingleOrDefault(p =>
                         p.Id == billId &&
                         p.SysK == SysK &&
                         p.IsDeleted != true);
        }

        public async Task RestoreDeletedBillAsync(string billId)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var bill = await Db.tbl_SaleBills
                        .SingleOrDefaultAsync(p =>
                            p.Id == billId &&
                            p.SysK == SysK);

                    if (bill == null)
                        throw new Exception(Messages.BillNotFound);

                    bill.IsDeleted = false;
                    bill.LastActionUserId = UserId;
                    bill.LastModifiedDate = DateTime.Now;

                    ServerChanges.SaveServerChanges(
                        new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_SaleBills",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });

                    foreach (var tx in bill.tbl_sale_bill_transactions.Where(p => p.IsDeleted == true && p.SysK == SysK && (p.IsPermanentlyDeleted == false || p.IsPermanentlyDeleted == null)))
                    {
                        tx.IsDeleted = false;
                        tx.LastActionUserId = UserId;
                        tx.LastModifiedDate = DateTime.Now;

                        ServerChanges.SaveServerChanges(
                            new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_sale_bill_transactions",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", tx.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });
                    }

                    var permission = Db.tbl_stock_permissions.FirstOrDefault(p => p.ConstraintRowId == bill.Id && p.SysK == SysK);

                    if (permission != null)
                    {
                        permission.IsDeleted = false;
                        permission.LastActionUserId = UserId;
                        permission.LastModifiedDate = DateTime.Now;

                        ServerChanges.SaveServerChanges(
                            new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_stock_permissions",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", permission.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });

                        foreach (var info in Db.tbl_stock_permissions_info.Where(p => p.stock_permission_id == permission.Id && p.SysK == SysK))
                        {
                            info.IsDeleted = false;
                            info.LastActionUserId = UserId;
                            info.LastModifiedDate = DateTime.Now;

                            ServerChanges.SaveServerChanges(
                                new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Update,
                                    tableName = "tbl_stock_permissions_info",
                                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", info.Id) },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = Uow.SysK
                                });
                        }
                    }

                    string count = bill.Count.ToString();

                    var inOut = Db.tbl_box_inout.Where(p => p.IsDeleted == true && p.IsPermanentlyDeleted == false && p.SysK == SysK).FirstOrDefault(p => p.Side.Contains("قيمة توصيل فاتورة") && p.Side.Contains(count));

                    if (inOut != null)
                    {
                        inOut.IsDeleted = false;
                        inOut.LastActionUserId = UserId;
                        inOut.LastModifiedDate = DateTime.Now;

                        ServerChanges.SaveServerChanges(
                            new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_box_inout",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", inOut.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });
                    }

                    // restore Money Safe Trx
                    var oldSafes = Db.tbl_MoneySafeTrxs.Where(p => p.IsDeleted == true && p.BillId == bill.Id && p.SysK == SysK && p.IsPermanentlyDeleted == false).ToList();
                    foreach (var trx in oldSafes)
                    {
                        trx.IsPermanentlyDeleted = false;
                        trx.IsDeleted = false;
                        trx.LastModifiedDate = DateTime.Now;
                        trx.LastActionUserId = UserId;

                        ServerChanges.SaveServerChanges(
                            new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_MoneySafeTrxs",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });
                    }

                    await Db.SaveChangesAsync();

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public async Task PermanentlyDeleteBillAsync(string billId)
        {
            var bill = await Db.tbl_SaleBills.SingleOrDefaultAsync(p => p.Id == billId && p.SysK == SysK);

            if (bill == null)
                throw new Exception(Messages.BillNotFound);

            bill.IsPermanentlyDeleted = true;
            bill.LastActionUserId = UserId;
            bill.LastModifiedDate = DateTime.Now;

            ServerChanges.SaveServerChanges(
                new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerAction.Delete,
                    tableName = "tbl_SaleBills",
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = Uow.SysK
                });

            await Db.SaveChangesAsync();
        }

        //Split Order

        public SplitOrderDataVM ShowData(string oldBillId)
        {
            var bill = Db.tbl_SaleBills
                .SingleOrDefault(p =>
                    p.Id == oldBillId &&
                    p.SysK == SysK);

            if (bill == null)
                return null;

            decimal servicePercent = 0;

            if ((bill.TotalAfterDiscount ?? 0) != 0)
            {
                servicePercent =
                    ((bill.Service ?? 0) / bill.TotalAfterDiscount.Value) * 100;
            }

            return new SplitOrderDataVM
            {
                OldBill = bill,

                DiscountPercent = Math.Round(
                    bill.DiscountPercent ?? 0,
                    1,
                    MidpointRounding.AwayFromZero),

                VatPercent = Math.Round(
                    bill.VatPercent ?? 0,
                    1,
                    MidpointRounding.AwayFromZero),

                ChargingCost = Math.Round(
                    bill.ChargingCost ?? 0,
                    1,
                    MidpointRounding.AwayFromZero),

                ServicePercent = Math.Round(
                    servicePercent,
                    1,
                    MidpointRounding.AwayFromZero),

                OldBillTransactions = Db.tbl_sale_bill_transactions
                    .Where(p =>
                        p.sale_bill_Id == oldBillId &&
                        p.IsDeleted != true &&
                        p.SysK == SysK)
                    .OrderBy(p => p.No)
                    .ToList(),

                NewBillTransactions = new List<tbl_sale_bill_transactions>()
            };
        }

        public async Task<tbl_stock_permissions_info> InsertStockPermissionInfoTransactionalAsync(
    string stockPermissionId,
    string componentId,
    string itemId,
    int no,
    decimal inQuantity,
    decimal outQuantity,
    string unitId,
    string trxId)
        {
            var currentUnit = await Db.tbl_units
                .FirstOrDefaultAsync(p =>
                    p.Id == unitId &&
                    p.SysK == SysK);

            if (currentUnit == null)
                throw new Exception(Messages.UnitNotFound);

            decimal newInQuantity = inQuantity * currentUnit.QuantityFromParent.GetValueOrDefault(1);
            decimal newOutQuantity = outQuantity * currentUnit.QuantityFromParent.GetValueOrDefault(1);

            var info = new tbl_stock_permissions_info
            {
                Id = Guid.NewGuid().ToString(),
                component_Id = componentId,
                ItemId = itemId,
                No = no,
                stock_in = (double)newInQuantity,
                stock_out = (double)newOutQuantity,
                stock_permission_id = stockPermissionId,
                IsDeleted = false,
                SysK = SysK,

                TrxUnitId = unitId,
                TransactionId = trxId,

                CreatedDate = DateTime.Now,
                CreatedUserId = UserId,
                LastModifiedDate = DateTime.Now,
                LastActionUserId = UserId
            };

            Db.tbl_stock_permissions_info.Add(info);

            await Db.SaveChangesAsync();

            return info;
        }


        public async Task EditOldBillAsync(
    string oldBillId,
    List<tbl_sale_bill_transactions> oldBillTransactions,
    EditOldBillVM model)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    int oldNo = 1;

                    var oldBill = await Db.tbl_SaleBills
                        .FirstOrDefaultAsync(p =>
                            p.Id == oldBillId &&
                            p.SysK == SysK &&
                            p.IsDeleted != true);

                    if (oldBill == null)
                        throw new Exception(Messages.OldBillNotFound);

                    var oldPermission = await Db.tbl_stock_permissions
                        .FirstOrDefaultAsync(p =>
                            p.ConstraintRowId == oldBillId &&
                            p.SysK == SysK &&
                            p.IsDeleted != true);

                    #region Soft Delete

                    if (oldPermission != null)
                    {
                        foreach (var info in oldPermission.tbl_stock_permissions_info.Where(x => x.IsDeleted != true))
                        {
                            info.IsDeleted = true;
                            info.LastModifiedDate = DateTime.Now;
                            info.LastActionUserId = UserId;
                        }
                    }

                    foreach (var trx in oldBill.tbl_sale_bill_transactions.Where(x => x.IsDeleted != true))
                    {
                        trx.IsDeleted = true;
                        trx.LastModifiedDate = DateTime.Now;
                        trx.LastActionUserId = UserId;
                    }

                    #endregion

                    #region Update Bill

                    oldBill.Total = model.Total;
                    oldBill.DiscountPercent = model.DiscountPercent;
                    oldBill.DiscountValue = model.DiscountValue;
                    oldBill.TotalAfterDiscount = model.Total - model.DiscountValue;

                    oldBill.Service = model.Service;

                    oldBill.VatPercent = model.VatPercent;
                    oldBill.VatValue = model.VatValue;

                    oldBill.TotalAfterService =
                        oldBill.TotalAfterDiscount +
                        oldBill.Service +
                        oldBill.VatValue;

                    oldBill.ChargingCost = model.ChargingCost;
                    oldBill.FinalValue = oldBill.TotalAfterService + oldBill.ChargingCost;

                    oldBill.CashPaid =
                        oldBill.paymentTypeId == 2
                            ? oldBill.CashPaid
                            : (oldBill.VisaPaid == null || oldBill.VisaPaid == 0)
                                ? oldBill.FinalValue
                                : (oldBill.FinalValue - oldBill.VisaPaid);

                    oldBill.VisaPaid =
                        oldBill.paymentTypeId == 2
                            ? oldBill.VisaPaid
                            : (oldBill.VisaPaid == null || oldBill.VisaPaid == 0)
                                ? 0
                                : oldBill.VisaPaid;

                    oldBill.RestPaid =
                        oldBill.paymentTypeId == 1
                            ? 0
                            : (oldBill.FinalValue - oldBill.CashPaid - oldBill.VisaPaid);

                    oldBill.Paid = oldBill.FinalValue;
                    oldBill.Rest = 0;
                    oldBill.LastModifiedDate = DateTime.Now;
                    oldBill.LastActionUserId = UserId;

                    #endregion

                    #region Insert Transactions

                    foreach (var trx in oldBillTransactions.OrderBy(x => x.RelatedTransactionId))
                    {
                        var newTrx = new tbl_sale_bill_transactions
                        {
                            Id = trx.Id,
                            sale_bill_Id = oldBillId,
                            SysK = SysK,

                            No = oldNo,

                            Product_Id = trx.Product_Id,
                            ComponentId = trx.ComponentId,
                            Name = trx.Name,
                            UnitId = trx.UnitId,
                            UnitPrice = trx.UnitPrice,
                            Quantity = trx.Quantity,
                            TotalBeforeDiscont = trx.TotalBeforeDiscont,
                            DiscountPercent = trx.DiscountPercent,
                            DiscountValue = trx.DiscountValue,
                            TotalPrice = trx.TotalPrice,
                            RelatedTransactionId = trx.RelatedTransactionId,
                            QuantityToPrint = trx.QuantityToPrint,
                            QuantityPrinted = trx.QuantityPrinted,
                            KitchenPrinded = true,
                            UnitCost = trx.UnitCost,
                            TotalCost = trx.TotalCost,
                            Notes = trx.Notes,
                            EMenuTransactionId = trx.EMenuTransactionId,

                            IsDeleted = false,

                            CreatedDate = trx.CreatedDate ?? DateTime.Now,
                            CreatedUserId = UserId,

                            LastModifiedDate = DateTime.Now,
                            LastActionUserId = UserId
                        };

                        Db.tbl_sale_bill_transactions.AddOrUpdate(newTrx);

                        if (oldPermission != null)
                        {
                            await InsertStockPermissionInfoTransactionalAsync(
                                oldPermission.Id,
                                trx.Product_Id == null ? trx.ComponentId : null,
                                trx.Product_Id == null ? null : trx.Product_Id,
                                oldNo,
                                0,
                                trx.Quantity ?? 0,
                                trx.UnitId,
                                trx.Id);
                        }

                        oldNo++;
                    }

                    #endregion

                    await Db.SaveChangesAsync();

                    transaction.Commit();

                    #region Server Changes

                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", oldBill.Id)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    if (oldPermission != null)
                    {
                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", oldPermission.Id)
                    },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });

                        foreach (var trx in oldBillTransactions)
                        {
                            ServerChanges.SaveServerChanges(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_sale_bill_transactions",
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
                    }

                    #endregion
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public async Task<tbl_SaleBills> AddNewBillAsync(
    string newBillId,
    tbl_SaleBills oldBill,
    List<tbl_sale_bill_transactions> newBillTransactions,
    EditNewBillVM model)
        {
            int rowNo = 1;

            List<SaleBillTransactionDto> saleBillTransactions = newBillTransactions
                .Where(p => p.RelatedTransactionId == null)
                .Select(trx => new SaleBillTransactionDto
                {
                    Id = trx.Id,
                    ItemId = trx.Product_Id,
                    ComponentID = trx.ComponentId,
                    DiscountPercent = trx.DiscountPercent ?? 0,
                    DiscountValue = trx.DiscountValue ?? 0,
                    name = trx.Name,
                    notes = trx.Notes,
                    Quantity = trx.Quantity ?? 1,
                    relatedTrxID = null,
                    RowNo = rowNo++,
                    UnitId = trx.UnitId,
                    UnitPrice = trx.UnitPrice ?? 0,
                    KitchenPrinded = true,
                    QuantityPrinted = trx.QuantityPrinted ?? 1,
                    Quantitytoprint = trx.QuantityToPrint ?? 0,
                    CreatedDate = DateTime.Now,
                    CreatedUserId = UserId
                })
                .ToList();

            List<SaleBillTransactionDto> saleBillAdditions = newBillTransactions
                .Where(p => p.RelatedTransactionId != null)
                .Select(trx => new SaleBillTransactionDto
                {
                    Id = trx.Id,
                    ItemId = trx.Product_Id,
                    ComponentID = trx.ComponentId,
                    DiscountPercent = trx.DiscountPercent ?? 0,
                    DiscountValue = trx.DiscountValue ?? 0,
                    name = trx.Name,
                    notes = trx.Notes,
                    Quantity = trx.Quantity ?? 1,
                    relatedTrxID = trx.RelatedTransactionId,
                    RowNo = rowNo++,
                    RelatedItemId = null,
                    RelatedRowNo = null,
                    UnitPrice = trx.UnitPrice ?? 0,
                    UnitId = trx.UnitId,
                    KitchenPrinded = true,
                    QuantityPrinted = trx.QuantityPrinted ?? 1,
                    Quantitytoprint = trx.QuantityToPrint ?? 0,
                    CreatedDate = DateTime.Now,
                    CreatedUserId = UserId
                })
                .ToList();

            var perm = Db.tbl_stock_permissions
                .FirstOrDefault(p =>
                    p.ConstraintRowId == oldBill.Id &&
                    p.SysK == SysK);

            if (perm == null)
                throw new Exception(Messages.StockPermissionNotFound);

            SaleBillDto billDto = new SaleBillDto
            {
                Id = newBillId,
                StoreId = perm.store_id,
                type = 2,
                Printed = false,

                User_Id = UserId,
                BranchId = BranchId ?? 1,
                Session_Id = oldBill.Session_Id,

                Client_Id = oldBill.Client_Id,
                Client_Name = oldBill.Client_Name,
                Client_Phone = oldBill.Client_Phone,
                Client_Address = oldBill.Client_Address,

                BillDate = oldBill.Date,

                Total = model.Total,
                DiscountPercent = model.DiscountPercent,
                DiscountValue = model.DiscountValue,
                Service = model.Service,
                VatPercent = model.VatPercent,
                VatValue = model.VatValue,
                ChargingCost = 0,
                FinalValue = model.FinalValue,

                CashPaid = model.CashPaid,
                VisaPaid = model.VisaPaid,
                RestPaid = model.FinalValue - model.CashPaid - model.VisaPaid,
                Paid = model.FinalValue,
                Rest = 0,

                kitchenprinted = true,
                paymentTypeId = 1,
                Is_Cash = model.IsCash,

                SalaCaptinId = oldBill.SalaCaptinId,
                TableId = model.TransferItem ? model.TableId : oldBill.TableId,
                IsDone = model.TransferItem ? false : true,

                CountIsSessionNotTimes = Db.tbl_branches
                    .Where(x => x.Id == BranchId && x.SysK == SysK)
                    .Select(x => x.CountIsSessionNotTimes)
                    .FirstOrDefault(),

                UseBillTypeInDailyCounts = model.UseBillTypeInDailyCounts,

                Transactions = saleBillTransactions,
                Additions = saleBillAdditions,

                IsRefund = false,

                CreatedDate = DateTime.Now,
                CreatedUserId = UserId
            };

            var saleBillBusiness = new SaleBillBusiness(Uow);

            var result = await saleBillBusiness.AddEditSaleBillAsync(
                null,
                SysK,
                billDto
            );

            return result;
        }


        public void MoveItemToNewBill(string oldTransactionId, string newBillId, List<tbl_sale_bill_transactions> oldBillTransactions, List<tbl_sale_bill_transactions> newBillTransactions, decimal newDiscountPercent)
        {
            bool exist = false;

            var oldTrx = oldBillTransactions.FirstOrDefault(p => p.Id == oldTransactionId);

            decimal moveQty = Math.Min(oldTrx?.Quantity ?? 0m, 1m);

            if (oldTrx == null)
                return;

            var oldTransactionAdditions = oldBillTransactions.Where(p => p.RelatedTransactionId == oldTransactionId).ToList();

            tbl_sale_bill_transactions newTrx = null;
            List<tbl_sale_bill_transactions> newTransactionAdditions = null;

            foreach (var trx in newBillTransactions.Where(p => p.RelatedTransactionId == null))
            {
                if (trx.Product_Id == oldTrx.Product_Id &&
                    trx.ComponentId == oldTrx.ComponentId)
                {
                    if (oldTransactionAdditions.Count == 0)
                    {
                        exist = true;
                        newTrx = trx;
                        newTransactionAdditions = newBillTransactions
                            .Where(p => p.RelatedTransactionId == trx.Id)
                            .ToList();
                        break;
                    }
                    else
                    {
                        bool additionExist = true;

                        var additions = newBillTransactions
                            .Where(p => p.RelatedTransactionId == trx.Id)
                            .ToList();

                        foreach (var item in oldTransactionAdditions)
                        {
                            if (!additions.Any(p =>
                                p.Product_Id == item.Product_Id &&
                                p.ComponentId == item.ComponentId))
                            {
                                additionExist = false;
                                break;
                            }
                        }

                        if (additionExist)
                        {
                            exist = true;
                            newTrx = trx;
                            newTransactionAdditions = additions;
                            break;
                        }
                    }
                }
            }

            if (exist)
            {
                newTrx.Quantity += moveQty;

                newTrx.TotalBeforeDiscont = Math.Round(
                    (newTrx.Quantity ?? 1) * (newTrx.UnitPrice ?? 0),
                    2,
                    MidpointRounding.AwayFromZero);

                newTrx.DiscountValue = Math.Round(
                    (newTrx.TotalBeforeDiscont ?? 0) *
                    (newTrx.DiscountPercent ?? 0) / 100,
                    2,
                    MidpointRounding.AwayFromZero);

                newTrx.TotalPrice = Math.Round(
                    (newTrx.TotalBeforeDiscont ?? 0) -
                    (newTrx.DiscountValue ?? 0),
                    2,
                    MidpointRounding.AwayFromZero);

                newTrx.TotalCost = Math.Round(
                    (newTrx.Quantity ?? 1) *
                    (newTrx.UnitCost ?? 0),
                    2,
                    MidpointRounding.AwayFromZero);

                foreach (var trx in oldTransactionAdditions)
                {
                    var newAddition = newTransactionAdditions
                        .FirstOrDefault(p =>
                            p.Product_Id == trx.Product_Id &&
                            p.ComponentId == trx.ComponentId);

                    if (newAddition != null)
                    {
                        newAddition.Quantity++;

                        newAddition.TotalBeforeDiscont = Math.Round(
                            (newAddition.Quantity ?? 1) *
                            (newAddition.UnitPrice ?? 0),
                            2,
                            MidpointRounding.AwayFromZero);

                        newAddition.DiscountValue = Math.Round(
                            (newAddition.TotalBeforeDiscont ?? 0) *
                            (newAddition.DiscountPercent ?? 0) / 100,
                            2,
                            MidpointRounding.AwayFromZero);

                        newAddition.TotalPrice = Math.Round(
                            (newAddition.TotalBeforeDiscont ?? 0) -
                            (newAddition.DiscountValue ?? 0),
                            2,
                            MidpointRounding.AwayFromZero);

                        newAddition.TotalCost = Math.Round(
                            (newAddition.Quantity ?? 1) *
                            (newAddition.UnitCost ?? 0),
                            2,
                            MidpointRounding.AwayFromZero);
                    }
                    else
                    {
                        newBillTransactions.Add(new tbl_sale_bill_transactions()
                        {
                            Id = Guid.NewGuid().ToString(),
                            sale_bill_Id = newBillId,
                            No = newBillTransactions.Count + 1,
                            Product_Id = trx.Product_Id,
                            ComponentId = trx.ComponentId,
                            Name = trx.Name,
                            UnitId = trx.UnitId,
                            UnitPrice = trx.UnitPrice,
                            Quantity = 1,
                            TotalBeforeDiscont = Math.Round(trx.UnitPrice ?? 0, 2, MidpointRounding.AwayFromZero),
                            DiscountPercent = newDiscountPercent,
                            DiscountValue = Math.Round((trx.UnitPrice ?? 0) * newDiscountPercent / 100, 2, MidpointRounding.AwayFromZero),
                            TotalPrice = Math.Round((trx.UnitPrice ?? 0) - ((trx.UnitPrice ?? 0) * newDiscountPercent / 100), 2, MidpointRounding.AwayFromZero),
                            RelatedTransactionId = newTrx.Id,
                            QuantityToPrint = 0,
                            QuantityPrinted = 1,
                            KitchenPrinded = true,
                            UnitCost = trx.UnitCost,
                            TotalCost = Math.Round(trx.UnitCost ?? 0, 2, MidpointRounding.AwayFromZero),
                            Notes = trx.Notes,
                            EMenuTransactionId = null,
                            IsDeleted = false,
                            SysK = SysK
                        });
                    }
                }
            }
            else
            {
                newTrx = new tbl_sale_bill_transactions()
                {
                    Id = Guid.NewGuid().ToString(),
                    sale_bill_Id = newBillId,
                    No = newBillTransactions.Count + 1,
                    Product_Id = oldTrx.Product_Id,
                    ComponentId = oldTrx.ComponentId,
                    Name = oldTrx.Name,
                    UnitId = oldTrx.UnitId,
                    UnitPrice = oldTrx.UnitPrice,
                    Quantity = moveQty,
                    TotalBeforeDiscont = Math.Round(moveQty * (oldTrx.UnitPrice ?? 0), 2, MidpointRounding.AwayFromZero),
                    DiscountPercent = newDiscountPercent,
                    DiscountValue = Math.Round((moveQty * (oldTrx.UnitPrice ?? 0)) * newDiscountPercent / 100, 2, MidpointRounding.AwayFromZero),
                    TotalPrice = Math.Round((moveQty * (oldTrx.UnitPrice ?? 0)) - ((moveQty * (oldTrx.UnitPrice ?? 0)) * newDiscountPercent / 100), 2, MidpointRounding.AwayFromZero),
                    RelatedTransactionId = null,
                    QuantityPrinted = 1,
                    QuantityToPrint = 0,
                    KitchenPrinded = true,
                    UnitCost = oldTrx.UnitCost,
                    TotalCost = Math.Round(moveQty * (oldTrx.UnitCost ?? 0), 2, MidpointRounding.AwayFromZero),
                    Notes = oldTrx.Notes,
                    EMenuTransactionId = null,
                    IsDeleted = false,
                    SysK = SysK
                };

                newBillTransactions.Add(newTrx);

                foreach (var item in oldBillTransactions.Where(p => p.RelatedTransactionId == oldTrx.Id))
                {
                    newBillTransactions.Add(new tbl_sale_bill_transactions()
                    {
                        Id = Guid.NewGuid().ToString(),
                        sale_bill_Id = newBillId,
                        No = newBillTransactions.Count + 1,
                        Product_Id = item.Product_Id,
                        ComponentId = item.ComponentId,
                        Name = item.Name,
                        UnitId = item.UnitId,
                        UnitPrice = item.UnitPrice,
                        Quantity = 1,
                        TotalBeforeDiscont = Math.Round(item.UnitPrice ?? 0, 2, MidpointRounding.AwayFromZero),
                        DiscountPercent = newDiscountPercent,
                        DiscountValue = Math.Round((item.UnitPrice ?? 0) * newDiscountPercent / 100, 2, MidpointRounding.AwayFromZero),
                        TotalPrice = Math.Round((item.UnitPrice ?? 0) - ((item.UnitPrice ?? 0) * newDiscountPercent / 100), 2, MidpointRounding.AwayFromZero),
                        RelatedTransactionId = newTrx.Id,
                        QuantityToPrint = 0,
                        QuantityPrinted = 1,
                        KitchenPrinded = true,
                        UnitCost = item.UnitCost,
                        TotalCost = Math.Round(item.UnitCost ?? 0, 2, MidpointRounding.AwayFromZero),
                        Notes = item.Notes,
                        EMenuTransactionId = null,
                        IsDeleted = false,
                        SysK = SysK
                    });
                }
            }

            if ((oldTrx.Quantity ?? 0) <= moveQty)
            {
                foreach (var trx in oldTransactionAdditions)
                {
                    if (trx.Quantity == 1)
                    {
                        oldBillTransactions.Remove(trx);
                    }
                    else
                    {
                        trx.Quantity--;

                        trx.TotalBeforeDiscont = Math.Round(
                            (trx.Quantity ?? 1) * (trx.UnitPrice ?? 0),
                            2,
                            MidpointRounding.AwayFromZero);

                        trx.DiscountValue = Math.Round(
                            (trx.TotalBeforeDiscont ?? 0) *
                            (trx.DiscountPercent ?? 0) / 100,
                            2,
                            MidpointRounding.AwayFromZero);

                        trx.TotalPrice = Math.Round(
                            (trx.TotalBeforeDiscont ?? 0) -
                            (trx.DiscountValue ?? 0),
                            2,
                            MidpointRounding.AwayFromZero);

                        trx.TotalCost = Math.Round(
                            (trx.Quantity ?? 1) *
                            (trx.UnitCost ?? 0),
                            2,
                            MidpointRounding.AwayFromZero);
                    }
                }

                oldBillTransactions.Remove(oldTrx);
            }
            else
            {
                oldTrx.Quantity -= moveQty;

                oldTrx.TotalBeforeDiscont = Math.Round(
                    (oldTrx.Quantity ?? 1) *
                    (oldTrx.UnitPrice ?? 0),
                    2,
                    MidpointRounding.AwayFromZero);

                oldTrx.DiscountValue = Math.Round(
                    (oldTrx.TotalBeforeDiscont ?? 0) *
                    (oldTrx.DiscountPercent ?? 0) / 100,
                    2,
                    MidpointRounding.AwayFromZero);

                oldTrx.TotalPrice = Math.Round(
                    (oldTrx.TotalBeforeDiscont ?? 0) -
                    (oldTrx.DiscountValue ?? 0),
                    2,
                    MidpointRounding.AwayFromZero);

                oldTrx.TotalCost = Math.Round(
                    (oldTrx.Quantity ?? 1) *
                    (oldTrx.UnitCost ?? 0),
                    2,
                    MidpointRounding.AwayFromZero);

                foreach (var trx in oldTransactionAdditions)
                {
                    if (trx.Quantity == 1)
                    {
                        oldBillTransactions.Remove(trx);
                    }
                    else
                    {
                        trx.Quantity--;

                        trx.TotalBeforeDiscont = Math.Round(
                            (trx.Quantity ?? 1) *
                            (trx.UnitPrice ?? 0),
                            2,
                            MidpointRounding.AwayFromZero);

                        trx.DiscountValue = Math.Round(
                            (trx.TotalBeforeDiscont ?? 0) *
                            (trx.DiscountPercent ?? 0) / 100,
                            2,
                            MidpointRounding.AwayFromZero);

                        trx.TotalPrice = Math.Round(
                            (trx.TotalBeforeDiscont ?? 0) -
                            (trx.DiscountValue ?? 0),
                            2,
                            MidpointRounding.AwayFromZero);

                        trx.TotalCost = Math.Round(
                            (trx.Quantity ?? 1) *
                            (trx.UnitCost ?? 0),
                            2,
                            MidpointRounding.AwayFromZero);
                    }
                }
            }
        }


        public void MoveItemToOldBill(string newTransactionId, string oldBillId, List<tbl_sale_bill_transactions> oldBillTransactions, List<tbl_sale_bill_transactions> newBillTransactions, decimal oldDisPer)
        {
            bool exist = false;

            var newTrx = newBillTransactions.FirstOrDefault(p => p.Id == newTransactionId);
            var newTransactionAdditions = newBillTransactions.Where(p => p.RelatedTransactionId == newTransactionId).ToList();

            decimal moveQty = Math.Min(newTrx?.Quantity ?? 0m, 1m);

            tbl_sale_bill_transactions oldTrx = null;
            List<tbl_sale_bill_transactions> oldTransactionAdditions = null;

            foreach (var trx in oldBillTransactions.Where(p => p.RelatedTransactionId == null))
            {
                if (trx.Product_Id == newTrx.Product_Id &&
                    trx.ComponentId == newTrx.ComponentId)
                {
                    if (newTransactionAdditions.Count == 0)
                    {
                        exist = true;
                        oldTrx = trx;
                        oldTransactionAdditions = oldBillTransactions
                            .Where(p => p.RelatedTransactionId == trx.Id)
                            .ToList();
                        break;
                    }
                    else
                    {
                        bool additionExist = true;

                        foreach (var trxAddition in newTransactionAdditions)
                        {
                            if (oldBillTransactions.Any(p =>
                                p.RelatedTransactionId == trx.Id &&
                                p.Product_Id == trxAddition.Product_Id &&
                                p.ComponentId == trxAddition.ComponentId) == false)
                            {
                                additionExist = false;
                                break;
                            }
                        }

                        if (additionExist)
                        {
                            exist = true;
                            oldTrx = trx;
                            oldTransactionAdditions = oldBillTransactions
                                .Where(p => p.RelatedTransactionId == trx.Id)
                                .ToList();
                            break;
                        }
                    }
                }
            }

            // Add Item To Old Bill
            if (exist)
            {
                oldTrx.Quantity += moveQty;
                oldTrx.TotalBeforeDiscont = Math.Round((oldTrx.Quantity ?? 1) * (oldTrx.UnitPrice ?? 0), 2, MidpointRounding.AwayFromZero);
                oldTrx.DiscountValue = Math.Round((oldTrx.TotalBeforeDiscont ?? 0) * (oldTrx.DiscountPercent ?? 0) / 100, 2, MidpointRounding.AwayFromZero);
                oldTrx.TotalPrice = Math.Round((oldTrx.TotalBeforeDiscont ?? 0) - (oldTrx.DiscountValue ?? 0), 2, MidpointRounding.AwayFromZero);
                oldTrx.TotalCost = Math.Round((oldTrx.Quantity ?? 1) * (oldTrx.UnitCost ?? 0), 2, MidpointRounding.AwayFromZero);

                foreach (var trx in newTransactionAdditions)
                {
                    var oldTrxAddition = oldTransactionAdditions
                        .FirstOrDefault(p =>
                            p.Product_Id == trx.Product_Id &&
                            p.ComponentId == trx.ComponentId);

                    if (oldTrxAddition != null)
                    {
                        oldTrxAddition.Quantity += 1;

                        oldTrxAddition.TotalBeforeDiscont = Math.Round((oldTrxAddition.Quantity ?? 1) * (oldTrxAddition.UnitPrice ?? 0), 2, MidpointRounding.AwayFromZero);
                        oldTrxAddition.DiscountValue = Math.Round((oldTrxAddition.TotalBeforeDiscont ?? 0) * (oldTrxAddition.DiscountPercent ?? 0) / 100, 2, MidpointRounding.AwayFromZero);
                        oldTrxAddition.TotalPrice = Math.Round((oldTrxAddition.TotalBeforeDiscont ?? 0) - (oldTrxAddition.DiscountValue ?? 0), 2, MidpointRounding.AwayFromZero);
                        oldTrxAddition.TotalCost = Math.Round((oldTrxAddition.Quantity ?? 1) * (oldTrxAddition.UnitCost ?? 0), 2, MidpointRounding.AwayFromZero);
                    }
                    else
                    {
                        oldBillTransactions.Add(new tbl_sale_bill_transactions()
                        {
                            Id = Guid.NewGuid().ToString(),
                            sale_bill_Id = oldBillId,
                            No = newBillTransactions.Count() + 1,
                            Product_Id = trx.Product_Id,
                            ComponentId = trx.ComponentId,
                            Name = trx.Name,
                            UnitId = trx.UnitId,
                            UnitPrice = trx.UnitPrice,
                            Quantity = 1,
                            TotalBeforeDiscont = Math.Round(trx.UnitPrice ?? 0, 2, MidpointRounding.AwayFromZero),
                            DiscountPercent = oldDisPer,
                            DiscountValue = Math.Round((trx.UnitPrice ?? 0) * oldDisPer / 100, 2, MidpointRounding.AwayFromZero),
                            TotalPrice = Math.Round((trx.UnitPrice ?? 0) - ((trx.UnitPrice ?? 0) * oldDisPer / 100), 2, MidpointRounding.AwayFromZero),
                            RelatedTransactionId = oldTrxAddition.Id,
                            QuantityToPrint = 0,
                            QuantityPrinted = 1,
                            KitchenPrinded = true,
                            UnitCost = trx.UnitCost,
                            TotalCost = Math.Round(trx.UnitCost ?? 0, 2, MidpointRounding.AwayFromZero),
                            Notes = trx.Notes,
                            EMenuTransactionId = null,
                            IsDeleted = false,
                        });
                    }
                }
            }
            else
            {
                oldTrx = new tbl_sale_bill_transactions()
                {
                    Id = Guid.NewGuid().ToString(),
                    sale_bill_Id = oldBillId,
                    No = newBillTransactions.Count() + 1,
                    Product_Id = newTrx.Product_Id,
                    ComponentId = newTrx.ComponentId,
                    Name = newTrx.Name,
                    UnitId = newTrx.UnitId,
                    UnitPrice = newTrx.UnitPrice,
                    Quantity = moveQty,
                    TotalBeforeDiscont = Math.Round(moveQty * (newTrx.UnitPrice ?? 0), 2, MidpointRounding.AwayFromZero),
                    DiscountPercent = oldDisPer,
                    DiscountValue = Math.Round((moveQty * (newTrx.UnitPrice ?? 0)) * oldDisPer / 100, 2, MidpointRounding.AwayFromZero),
                    TotalPrice = Math.Round((moveQty * (newTrx.UnitPrice ?? 0)) - ((moveQty * (newTrx.UnitPrice ?? 0)) * oldDisPer / 100), 2, MidpointRounding.AwayFromZero),
                    UnitCost = newTrx.UnitCost,
                    TotalCost = Math.Round(moveQty * (newTrx.UnitCost ?? 0), 2, MidpointRounding.AwayFromZero),
                    RelatedTransactionId = null,
                    QuantityPrinted = 1,
                    QuantityToPrint = 0,
                    KitchenPrinded = true,
                    Notes = newTrx.Notes,
                    EMenuTransactionId = null,
                    IsDeleted = false,
                };

                oldBillTransactions.Add(oldTrx);

                foreach (var item in newBillTransactions.Where(p => p.RelatedTransactionId == newTrx.Id))
                {
                    oldBillTransactions.Add(new tbl_sale_bill_transactions()
                    {
                        Id = Guid.NewGuid().ToString(),
                        sale_bill_Id = oldBillId,
                        No = newBillTransactions.Count() + 1,
                        Product_Id = item.Product_Id,
                        ComponentId = item.ComponentId,
                        Name = item.Name,
                        UnitId = item.UnitId,
                        UnitPrice = item.UnitPrice,
                        Quantity = 1,
                        TotalBeforeDiscont = Math.Round(item.UnitPrice ?? 0, 2, MidpointRounding.AwayFromZero),
                        DiscountPercent = oldDisPer,
                        DiscountValue = Math.Round((item.UnitPrice ?? 0) * oldDisPer / 100, 2, MidpointRounding.AwayFromZero),
                        TotalPrice = Math.Round((item.UnitPrice ?? 0) - ((item.UnitPrice ?? 0) * oldDisPer / 100), 2, MidpointRounding.AwayFromZero),
                        RelatedTransactionId = oldTrx.Id,
                        QuantityToPrint = 0,
                        QuantityPrinted = 1,
                        KitchenPrinded = true,
                        UnitCost = item.UnitCost,
                        TotalCost = Math.Round(item.UnitCost ?? 0, 2, MidpointRounding.AwayFromZero),
                        Notes = item.Notes,
                        EMenuTransactionId = null,
                        IsDeleted = false,
                    });
                }
            }

            // decreas Quanitiy Or Remove From New Bill
            if ((newTrx.Quantity ?? 0) <= moveQty)
            {
                foreach (var trx in newTransactionAdditions)
                {
                    if (trx.Quantity == 1)
                    {
                        newBillTransactions.Remove(trx);
                    }
                    else
                    {
                        trx.Quantity = trx.Quantity - 1;
                        trx.TotalBeforeDiscont = Math.Round((trx.Quantity ?? 1) * (trx.UnitPrice ?? 0), 2, MidpointRounding.AwayFromZero);
                        trx.DiscountValue = Math.Round((trx.TotalBeforeDiscont ?? 0) * (trx.DiscountPercent ?? 0) / 100, 2, MidpointRounding.AwayFromZero);
                        trx.TotalPrice = Math.Round((trx.TotalBeforeDiscont ?? 0) - (trx.DiscountValue ?? 0), 2, MidpointRounding.AwayFromZero);
                        trx.TotalCost = Math.Round((trx.Quantity ?? 1) * (trx.UnitCost ?? 0), 2, MidpointRounding.AwayFromZero);
                    }
                }

                newBillTransactions.Remove(newTrx);
            }
            else
            {
                newTrx.Quantity -= moveQty;
                newTrx.TotalBeforeDiscont = Math.Round((newTrx.Quantity ?? 1) * (newTrx.UnitPrice ?? 0), 2, MidpointRounding.AwayFromZero);
                newTrx.DiscountValue = Math.Round((newTrx.TotalBeforeDiscont ?? 0) * (newTrx.DiscountPercent ?? 0) / 100, 2, MidpointRounding.AwayFromZero);
                newTrx.TotalPrice = Math.Round((newTrx.TotalBeforeDiscont ?? 0) - (newTrx.DiscountValue ?? 0), 2, MidpointRounding.AwayFromZero);
                newTrx.TotalCost = Math.Round((newTrx.Quantity ?? 1) * (newTrx.UnitCost ?? 0), 2, MidpointRounding.AwayFromZero);

                foreach (var trx in newTransactionAdditions)
                {
                    if (trx.Quantity == 1)
                    {
                        newBillTransactions.Remove(trx);
                    }
                    else
                    {
                        trx.Quantity = trx.Quantity - 1;
                        trx.TotalBeforeDiscont = Math.Round((trx.Quantity ?? 1) * (trx.UnitPrice ?? 0), 2, MidpointRounding.AwayFromZero);
                        trx.DiscountValue = Math.Round((trx.TotalBeforeDiscont ?? 0) * (trx.DiscountPercent ?? 0) / 100, 2, MidpointRounding.AwayFromZero);
                        trx.TotalPrice = Math.Round((trx.TotalBeforeDiscont ?? 0) - (trx.DiscountValue ?? 0), 2, MidpointRounding.AwayFromZero);
                        trx.TotalCost = Math.Round((trx.Quantity ?? 1) * (trx.UnitCost ?? 0), 2, MidpointRounding.AwayFromZero);
                    }
                }
            }
        }


        public int GetDailyCountPerTimes(bool useBillTypeInDailyCounts, string type)
        {
            if (Db.tbl_branches
                    .Where(x => x.Id == BranchId && x.SysK == SysK)
                    .Select(x => x.CountIsSessionNotTimes)
                    .FirstOrDefault() != true)
            {
                TimeSpan tstart = Db.tbl_branches
                    .Where(x => x.Id == BranchId && x.SysK == SysK)
                    .Select(x => x.DayStartTime)
                    .FirstOrDefault() ?? new TimeSpan(0, 0, 0);

                DateTime startDate = DateTime.Now.Date.Add(tstart);

                TimeSpan tend = Db.tbl_branches
                    .Where(x => x.Id == BranchId && x.SysK == SysK)
                    .Select(x => x.DayEndTime)
                    .FirstOrDefault() ?? new TimeSpan(23, 59, 59);

                DateTime endDate = DateTime.Now.Date.Add(tend);

                if (tend < tstart)
                    endDate = endDate.AddDays(1);

                if (startDate > DateTime.Now)
                    startDate = startDate.AddDays(-1);

                if ((endDate - startDate).Days == 1)
                    endDate = endDate.AddDays(-1);

                IQueryable<tbl_SaleBills> query = Db.tbl_SaleBills.Where(x =>
                    x.BranchId == BranchId &&
                    x.SysK == SysK &&
                    x.Date < endDate &&
                    x.Date > startDate);

                if (useBillTypeInDailyCounts)
                    query = query.Where(x => x.type == type);

                var c = query.Max(x => (int?)x.DailyCount);

                return c.HasValue ? c.Value + 1 : 1;
            }
            else
            {
                var c = Db.tbl_SaleBills
                    .Where(x =>
                        x.Session_Id == SessionId &&
                        x.SysK == SysK)
                    .Max(x => (int?)x.DailyCount);

                return c.HasValue ? c.Value + 1 : 1;
            }
        }

        public int GetCount()
        {
            var c = Db.tbl_SaleBills
                .Where(x =>
                    x.BranchId == BranchId &&
                    x.SysK == SysK)
                .Max(x => (int?)x.Count);

            return c.HasValue ? c.Value + 1 : 1;
        }

        public int GetYearCount()
        {
            int year = DateTime.Now.Year;

            var c = Db.tbl_SaleBills
                .Where(x =>
                    x.BranchId == BranchId &&
                    x.SysK == SysK &&
                    x.Date.Year == year)
                .Max(x => (int?)x.YearCount);

            return c.HasValue ? c.Value + 1 : 1;
        }

        public async Task ChangeDeliveryAsync(string orderId, string deliveryManId)
        {
            var order = await Db.tbl_SaleBills
                .FirstOrDefaultAsync(x =>
                    x.Id == orderId &&
                    x.SysK == SysK &&
                    x.IsDeleted != true);

            if (order == null)
                throw new NotFoundException(Messages.OrderNotFound);

            order.DeliveryManId = deliveryManId;
            order.LastActionUserId = UserId;
            order.LastModifiedDate = DateTime.Now;

            await Db.SaveChangesAsync();

            ServerChanges.SaveServerChanges(new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                action = ServerAction.Update,
                tableName = "tbl_SaleBills",
                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", order.Id) },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = Uow.SysK
            });

            f.InsertIntoLog(
                "tbl_SaleBills",
                "تغير الدليفري",
                "عمل تغير",
                $"تغير الدليفري رقم: {order.Count}",
                null,
                null,
                order.Id,
                UserId,
                Uow.SessionId,
                SysK);
        }

        public async Task<tbl_SaleBills> AssignDeliveryToOrderAsync(string orderId, string deliveryManId, string sessionId, string casherId)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    // 1️⃣ جلب الطلب
                    var order = await Db.tbl_SaleBills.FirstOrDefaultAsync(p => p.Id == orderId && p.SysK == SysK);
                    if (order == null)
                        throw new Exception(Messages.OrderNotFound);

                    // 2️⃣ تعديل بيانات الطلب
                    order.DeliveryManId = deliveryManId;
                    order.Session_Id = sessionId;

                    var timespan = DateTime.Now.Subtract(order.Date);
                    order.TableTime = timespan.Days > 0
                        ? $" {timespan.Hours + (timespan.Days * 24)} : {timespan.Minutes}"
                        : $" {timespan.Hours} : {timespan.Minutes}";

                    //order.IsDone = true;
                    order.LastActionUserId = casherId;
                    order.LastModifiedDate = DateTime.Now;

                    // 3️⃣ حفظ التغييرات داخل الـ Db الحالي
                    await Db.SaveChangesAsync();

                    // 4️⃣ Commit
                    transaction.Commit();

                    // 5️⃣ إضافة ServerChanges بعد Commit ناجح
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", order.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    // 6️⃣ تسجيل الـ Log
                    f.InsertIntoLog(
                        "tbl_SaleBills",
                        "تحديد الدليفري",
                        "تحديد الدليفري",
                        "تحديد الدليفري رقم " + order.Count,
                        null,
                        null,
                        order.Id,
                        UserId,
                        Uow.SessionId,
                        SysK
                    );

                    return order;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public async Task SaveMovedItemsAsync(string oldBillId, BillTotalsDTO oldTotals, List<tbl_sale_bill_transactions> oldTransactions, string newBillId, BillTotalsDTO newTotals, List<tbl_sale_bill_transactions> newTransactions, string currentUserId)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    int oldNo = 1;

                    // =======================
                    // تعديل الفاتورة القديمة
                    // =======================
                    var oldBillObj = await Db.tbl_SaleBills
                        .FirstOrDefaultAsync(p => p.Id == oldBillId && p.SysK == SysK && p.IsDeleted != true);

                    if (oldBillObj == null)
                        throw new Exception(Messages.OldBillNotFound);

                    var oldPerm = await Db.tbl_stock_permissions
                        .FirstOrDefaultAsync(p => p.ConstraintRowId == oldBillId && p.SysK == SysK && p.IsDeleted != true);

                    // Soft Delete للمخازن والمعاملات القديمة
                    if (oldPerm != null)
                    {
                        foreach (var info in oldPerm.tbl_stock_permissions_info
                            .Where(p => p.IsDeleted != true && p.SysK == SysK))
                        {
                            info.IsDeleted = true;
                            info.LastModifiedDate = DateTime.Now;
                            info.LastActionUserId = currentUserId;
                        }
                    }

                    foreach (var trx in oldBillObj.tbl_sale_bill_transactions
                        .Where(p => p.IsDeleted != true && p.SysK == SysK))
                    {
                        trx.IsDeleted = true;
                        trx.LastModifiedDate = DateTime.Now;
                        trx.LastActionUserId = currentUserId;
                    }

                    await Db.SaveChangesAsync();

                    // =======================
                    // تحديث بيانات الفاتورة القديمة
                    // =======================
                    oldBillObj.Total = oldTotals.Total;
                    oldBillObj.DiscountPercent = oldTotals.DiscountPercent;
                    oldBillObj.DiscountValue = oldTotals.DiscountValue;
                    oldBillObj.TotalAfterDiscount = oldBillObj.Total - oldBillObj.DiscountValue;
                    oldBillObj.Service = oldTotals.ServiceValue;
                    oldBillObj.VatPercent = oldTotals.VatPercent;
                    oldBillObj.VatValue = oldTotals.VatValue;
                    oldBillObj.TotalAfterService = oldBillObj.TotalAfterDiscount + oldBillObj.VatValue + oldBillObj.Service;
                    oldBillObj.ChargingCost = oldTotals.ChargingCost;
                    oldBillObj.FinalValue = oldBillObj.TotalAfterService + oldBillObj.ChargingCost;

                    oldBillObj.CashPaid = oldBillObj.paymentTypeId == 2
                        ? oldBillObj.CashPaid
                        : (oldBillObj.VisaPaid == null || oldBillObj.VisaPaid == 0
                            ? oldBillObj.FinalValue
                            : (oldBillObj.FinalValue - oldBillObj.VisaPaid));

                    oldBillObj.VisaPaid = oldBillObj.paymentTypeId == 2
                        ? oldBillObj.VisaPaid
                        : (oldBillObj.VisaPaid == null || oldBillObj.VisaPaid == 0
                            ? 0
                            : oldBillObj.VisaPaid);

                    oldBillObj.RestPaid = oldBillObj.paymentTypeId == 1
                        ? 0
                        : (oldBillObj.FinalValue - oldBillObj.CashPaid - oldBillObj.VisaPaid);

                    oldBillObj.Paid = oldBillObj.FinalValue;
                    oldBillObj.Rest = 0;
                    oldBillObj.LastModifiedDate = DateTime.Now;
                    oldBillObj.LastActionUserId = currentUserId;

                    await Db.SaveChangesAsync();

                    // =======================
                    // إعادة إدخال المعاملات القديمة
                    // =======================
                    foreach (var trx in oldTransactions.OrderBy(p => p.RelatedTransactionId))
                    {
                        var newTrx = new tbl_sale_bill_transactions
                        {
                            Id = trx.Id,
                            sale_bill_Id = oldBillId,
                            No = oldNo,
                            Product_Id = trx.Product_Id,
                            ComponentId = trx.ComponentId,
                            Name = trx.Name,
                            UnitId = trx.UnitId,
                            UnitPrice = trx.UnitPrice,
                            Quantity = trx.Quantity,
                            TotalBeforeDiscont = trx.TotalBeforeDiscont,
                            DiscountPercent = trx.DiscountPercent,
                            DiscountValue = trx.DiscountValue,
                            TotalPrice = trx.TotalPrice,
                            RelatedTransactionId = trx.RelatedTransactionId,
                            QuantityToPrint = 0,
                            QuantityPrinted = 1,
                            KitchenPrinded = true,
                            UnitCost = trx.UnitCost,
                            TotalCost = trx.TotalCost,
                            Notes = trx.Notes,
                            EMenuTransactionId = trx.EMenuTransactionId,
                            IsDeleted = false,
                            CreatedDate = trx.CreatedDate ?? DateTime.Now,
                            CreatedUserId = currentUserId,
                            LastModifiedDate = DateTime.Now,
                            LastActionUserId = currentUserId,
                            SysK = SysK
                        };

                        Db.tbl_sale_bill_transactions.AddOrUpdate(newTrx);

                        await Db.SaveChangesAsync();

                        if (oldPerm != null)
                        {
                            var info = await InsertStockPermissionInfoAsync(
                                oldPerm.Id,
                                trx.Product_Id == null ? trx.ComponentId : null,
                                trx.Product_Id != null ? trx.Product_Id : null,
                                oldNo,
                                0,
                                trx.Quantity ?? 0,
                                trx.UnitId,
                                trx.Id,
                                currentUserId
                                );

                            ServerChanges.SaveServerChanges(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", info.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });
                        }

                        oldNo++;
                    }

                    // =======================
                    // بداية معالجة الفاتورة الجديدة
                    // =======================

                    int newNo = 1;

                    var newBillObj = await Db.tbl_SaleBills
                        .FirstOrDefaultAsync(p => p.Id == newBillId && p.SysK == SysK && p.IsDeleted != true);

                    if (newBillObj == null)
                        throw new Exception(Messages.NewBillNotFound);

                    var newPerm = await Db.tbl_stock_permissions
                        .FirstOrDefaultAsync(p => p.ConstraintRowId == newBillId && p.SysK == SysK && p.IsDeleted != true);

                    // Soft Delete للمخازن والمعاملات القديمة
                    if (newPerm != null)
                    {
                        foreach (var info in newPerm.tbl_stock_permissions_info
                            .Where(p => p.IsDeleted != true && p.SysK == SysK))
                        {
                            info.IsDeleted = true;
                            info.LastModifiedDate = DateTime.Now;
                            info.LastActionUserId = currentUserId;
                        }
                    }

                    foreach (var trx in newBillObj.tbl_sale_bill_transactions
                        .Where(p => p.IsDeleted != true && p.SysK == SysK))
                    {
                        trx.IsDeleted = true;
                        trx.LastModifiedDate = DateTime.Now;
                        trx.LastActionUserId = currentUserId;
                    }

                    await Db.SaveChangesAsync();

                    // =======================
                    // تحديث بيانات الفاتورة الجديدة
                    // =======================

                    newBillObj.Total = newTotals.Total;
                    newBillObj.DiscountPercent = newTotals.DiscountPercent;
                    newBillObj.DiscountValue = newTotals.DiscountValue;
                    newBillObj.TotalAfterDiscount = newBillObj.Total - newBillObj.DiscountValue;
                    newBillObj.Service = newTotals.ServiceValue;
                    newBillObj.VatPercent = newTotals.VatPercent;
                    newBillObj.VatValue = newTotals.VatValue;
                    newBillObj.TotalAfterService = newBillObj.TotalAfterDiscount + newBillObj.VatValue + newBillObj.Service;
                    newBillObj.ChargingCost = newTotals.ChargingCost;
                    newBillObj.FinalValue = newBillObj.TotalAfterService + newBillObj.ChargingCost;

                    newBillObj.CashPaid = newBillObj.paymentTypeId == 2
                        ? newBillObj.CashPaid
                        : (newBillObj.VisaPaid == null || newBillObj.VisaPaid == 0
                            ? newBillObj.FinalValue
                            : (newBillObj.FinalValue - newBillObj.VisaPaid));

                    newBillObj.VisaPaid = newBillObj.paymentTypeId == 2
                        ? newBillObj.VisaPaid
                        : (newBillObj.VisaPaid == null || newBillObj.VisaPaid == 0
                            ? 0
                            : newBillObj.VisaPaid);

                    newBillObj.RestPaid = newBillObj.paymentTypeId == 1
                        ? 0
                        : (newBillObj.FinalValue - newBillObj.CashPaid - newBillObj.VisaPaid);

                    newBillObj.Paid = newBillObj.FinalValue;
                    newBillObj.Rest = 0;
                    newBillObj.LastModifiedDate = DateTime.Now;
                    newBillObj.LastActionUserId = currentUserId;

                    await Db.SaveChangesAsync();

                    // =======================
                    // إعادة إدخال المعاملات الجديدة
                    // =======================

                    foreach (var trx in newTransactions.OrderBy(p => p.RelatedTransactionId))
                    {
                        var newTrx = new tbl_sale_bill_transactions
                        {
                            Id = trx.Id,
                            sale_bill_Id = newBillId,
                            No = newNo,
                            Product_Id = trx.Product_Id,
                            ComponentId = trx.ComponentId,
                            Name = trx.Name,
                            UnitId = trx.UnitId,
                            UnitPrice = trx.UnitPrice,
                            Quantity = trx.Quantity,
                            TotalBeforeDiscont = trx.TotalBeforeDiscont,
                            DiscountPercent = trx.DiscountPercent,
                            DiscountValue = trx.DiscountValue,
                            TotalPrice = trx.TotalPrice,
                            RelatedTransactionId = trx.RelatedTransactionId,
                            QuantityToPrint = 0,
                            QuantityPrinted = 1,
                            KitchenPrinded = true,
                            UnitCost = trx.UnitCost,
                            TotalCost = trx.TotalCost,
                            Notes = trx.Notes,
                            EMenuTransactionId = trx.EMenuTransactionId,
                            IsDeleted = false,
                            CreatedDate = trx.CreatedDate ?? DateTime.Now,
                            CreatedUserId = currentUserId,
                            LastModifiedDate = DateTime.Now,
                            LastActionUserId = currentUserId,
                            SysK = SysK
                        };

                        Db.tbl_sale_bill_transactions.AddOrUpdate(newTrx);

                        await Db.SaveChangesAsync();

                        if (newPerm != null)
                        {
                            var info = await InsertStockPermissionInfoAsync(
                                newPerm.Id,
                                trx.Product_Id == null ? trx.ComponentId : null,
                                trx.Product_Id != null ? trx.Product_Id : null,
                                newNo,
                                0,
                                trx.Quantity ?? 0,
                                trx.UnitId,
                                trx.Id,
                                currentUserId);

                            ServerChanges.SaveServerChanges(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", info.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });
                        }

                        newNo++;
                    }

                    // =======================
                    // Commit transaction
                    // =======================
                    transaction.Commit();

                    // =======================
                    // ServerChanges
                    // =======================

                    // SaleBills

                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", oldBillObj.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", newBillObj.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    // StockPermissions
                    if (oldPerm != null)
                    {
                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", oldPerm.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    if (newPerm != null)
                    {
                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", newPerm.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    // SaleBillTransactions
                    foreach (var trx in oldBillObj.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.SysK == SysK))
                    {
                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_sale_bill_transactions",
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

                    foreach (var trx in newBillObj.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.SysK == SysK))
                    {
                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_sale_bill_transactions",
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
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private async Task<tbl_stock_permissions_info> InsertStockPermissionInfoAsync(string stockPermissionId, string component_Id, string item_id, int no, decimal inQuantity, decimal outQuantity, string unitId, string trxId, string userId)
        {
            var currentUnit = await Db.tbl_units.FirstOrDefaultAsync(p => p.Id == unitId && p.IsDeleted != true && p.SysK == SysK);
            if (currentUnit == null) throw new Exception(Messages.UnitNotFound);

            decimal newInQuant = inQuantity * currentUnit.QuantityFromParent.GetValueOrDefault(1);
            decimal newOutQuant = outQuantity * currentUnit.QuantityFromParent.GetValueOrDefault(1);

            var info = new tbl_stock_permissions_info()
            {
                Id = Guid.NewGuid().ToString(),
                component_Id = component_Id,
                ItemId = item_id,
                No = no,
                stock_in = (double)newInQuant,
                stock_out = (double)newOutQuant,
                stock_permission_id = stockPermissionId,
                IsDeleted = false,
                TrxUnitId = unitId,
                TransactionId = trxId,
                CreatedDate = DateTime.Now,
                CreatedUserId = userId,
                LastModifiedDate = DateTime.Now,
                LastActionUserId = userId,
                SysK = SysK
            };

            Db.tbl_stock_permissions_info.Add(info);
            await Db.SaveChangesAsync();
            return info;
        }

        //public void MoveItemFromOldBill(MoveBillItemDto dto)
        //{
        //    bool exist = false;

        //    var oldTrx = dto.SourceTransactions
        //        .FirstOrDefault(p => p.Id == dto.TransactionId);

        //    if (oldTrx == null)
        //        return;

        //    var oldTransactionAdditions = dto.SourceTransactions
        //        .Where(p => p.RelatedTransactionId == dto.TransactionId)
        //        .ToList();

        //    // Check if Product Exist in New Bill
        //    foreach (var trx in dto.DestinationTransactions.Where(p => p.RelatedTransactionId == null))
        //    {
        //        if ((trx.Product_Id ?? trx.ComponentId) ==
        //            (oldTrx.Product_Id ?? oldTrx.ComponentId))
        //        {
        //            if (oldTransactionAdditions.Count == 0)
        //            {
        //                exist = true;
        //                break;
        //            }
        //            else
        //            {
        //                bool additionExist = true;

        //                var newTransactionAdditions = dto.DestinationTransactions
        //                    .Where(p => p.RelatedTransactionId == trx.Id)
        //                    .ToList();

        //                foreach (var item in oldTransactionAdditions)
        //                {
        //                    if (dto.DestinationTransactions.Any(p =>
        //                            p.RelatedTransactionId == trx.Id &&
        //                            p.Product_Id == item.Product_Id &&
        //                            p.ComponentId == item.ComponentId) == false)
        //                    {
        //                        additionExist = false;
        //                        break;
        //                    }
        //                }

        //                if (additionExist)
        //                {
        //                    exist = true;
        //                    break;
        //                }
        //            }
        //        }
        //    }

        //    decimal newDisPer = dto.DestinationDiscountPercent;

        //    // Add Item To New Bill
        //    if (exist)
        //    {
        //        var newTrx = dto.DestinationTransactions
        //            .FirstOrDefault(p =>
        //                p.RelatedTransactionId == null &&
        //                (p.Product_Id ?? p.ComponentId) ==
        //                (oldTrx.Product_Id ?? oldTrx.ComponentId));

        //        var newTransactionAdditions = dto.DestinationTransactions
        //            .Where(p => p.RelatedTransactionId == newTrx.Id)
        //            .ToList();

        //        newTrx.Quantity = newTrx.Quantity + 1;
        //        newTrx.TotalBeforeDiscont = (newTrx.Quantity ?? 1) * (newTrx.UnitPrice ?? 0);
        //        newTrx.DiscountValue = (newTrx.TotalBeforeDiscont ?? 0) * (newTrx.DiscountPercent ?? 0) / 100;
        //        newTrx.TotalPrice = (newTrx.TotalBeforeDiscont ?? 0) - (newTrx.DiscountValue ?? 0);
        //        newTrx.TotalCost = (newTrx.Quantity ?? 1) * (newTrx.UnitCost ?? 0);

        //        foreach (var trx in oldTransactionAdditions)
        //        {
        //            var newTrxAddition = newTransactionAdditions.FirstOrDefault(p =>
        //                p.Product_Id == trx.Product_Id &&
        //                p.ComponentId == trx.ComponentId);

        //            if (newTrxAddition != null)
        //            {
        //                newTrxAddition.Quantity = newTrxAddition.Quantity + 1;
        //                newTrxAddition.TotalBeforeDiscont = (newTrxAddition.Quantity ?? 1) * (newTrxAddition.UnitPrice ?? 0);
        //                newTrxAddition.DiscountValue = (newTrxAddition.TotalBeforeDiscont ?? 0) * (newTrxAddition.DiscountPercent ?? 0) / 100;
        //                newTrxAddition.TotalPrice = (newTrxAddition.TotalBeforeDiscont ?? 0) - (newTrxAddition.DiscountValue ?? 0);
        //                newTrxAddition.TotalCost = (newTrxAddition.Quantity ?? 1) * (newTrxAddition.UnitCost ?? 0);
        //            }
        //            else
        //            {
        //                dto.DestinationTransactions.Add(new tbl_sale_bill_transactions()
        //                {
        //                    Id = Guid.NewGuid().ToString(),
        //                    sale_bill_Id = dto.DestinationBillId,
        //                    No = dto.DestinationTransactions.Count + 1,
        //                    Product_Id = trx.Product_Id,
        //                    ComponentId = trx.ComponentId,
        //                    Name = trx.Name,
        //                    UnitId = trx.UnitId,
        //                    UnitPrice = trx.UnitPrice,
        //                    Quantity = 1,
        //                    TotalBeforeDiscont = trx.UnitPrice,
        //                    DiscountPercent = newDisPer,
        //                    DiscountValue = trx.UnitPrice * newDisPer / 100,
        //                    TotalPrice = trx.UnitPrice - (trx.UnitPrice * newDisPer / 100),
        //                    RelatedTransactionId = newTrx.Id,
        //                    QuantityToPrint = 0,
        //                    QuantityPrinted = 1,
        //                    KitchenPrinded = true,
        //                    UnitCost = trx.UnitCost,
        //                    TotalCost = trx.UnitCost,
        //                    Notes = trx.Notes,
        //                    EMenuTransactionId = null,
        //                    IsDeleted = false,
        //                });
        //            }
        //        }
        //    }
        //    else
        //    {
        //        var newTrx = new tbl_sale_bill_transactions()
        //        {
        //            Id = Guid.NewGuid().ToString(),
        //            sale_bill_Id = dto.DestinationBillId,
        //            No = dto.DestinationTransactions.Count + 1,
        //            Product_Id = oldTrx.Product_Id,
        //            ComponentId = oldTrx.ComponentId,
        //            Name = oldTrx.Name,
        //            UnitId = oldTrx.UnitId,
        //            UnitPrice = oldTrx.UnitPrice,
        //            Quantity = 1,
        //            TotalBeforeDiscont = oldTrx.UnitPrice,
        //            DiscountPercent = newDisPer,
        //            DiscountValue = oldTrx.UnitPrice * newDisPer / 100,
        //            TotalPrice = oldTrx.UnitPrice - (oldTrx.UnitPrice * newDisPer / 100),
        //            RelatedTransactionId = null,
        //            QuantityPrinted = 1,
        //            QuantityToPrint = 0,
        //            KitchenPrinded = true,
        //            UnitCost = oldTrx.UnitCost,
        //            TotalCost = oldTrx.UnitCost,
        //            Notes = oldTrx.Notes,
        //            EMenuTransactionId = null,
        //            IsDeleted = false,
        //        };

        //        dto.DestinationTransactions.Add(newTrx);

        //        foreach (var item in dto.SourceTransactions.Where(p => p.RelatedTransactionId == oldTrx.Id))
        //        {
        //            dto.DestinationTransactions.Add(new tbl_sale_bill_transactions()
        //            {
        //                Id = Guid.NewGuid().ToString(),
        //                sale_bill_Id = dto.DestinationBillId,
        //                No = dto.DestinationTransactions.Count + 1,
        //                Product_Id = item.Product_Id,
        //                ComponentId = item.ComponentId,
        //                Name = item.Name,
        //                UnitId = item.UnitId,
        //                UnitPrice = item.UnitPrice,
        //                Quantity = 1,
        //                TotalBeforeDiscont = item.UnitPrice,
        //                DiscountPercent = newDisPer,
        //                DiscountValue = item.UnitPrice * newDisPer / 100,
        //                TotalPrice = item.UnitPrice - (item.UnitPrice * newDisPer / 100),
        //                RelatedTransactionId = newTrx.Id,
        //                QuantityToPrint = 0,
        //                QuantityPrinted = 1,
        //                KitchenPrinded = true,
        //                UnitCost = item.UnitCost,
        //                TotalCost = item.UnitCost,
        //                Notes = item.Notes,
        //                EMenuTransactionId = null,
        //                IsDeleted = false,
        //            });
        //        }
        //    }

        //    // decreas Quantity Or Remove From Old Bill
        //    if (oldTrx.Quantity == 1)
        //    {
        //        foreach (var trx in oldTransactionAdditions)
        //        {
        //            if (trx.Quantity == 1)
        //            {
        //                dto.SourceTransactions.Remove(trx);
        //            }
        //            else
        //            {
        //                trx.Quantity = trx.Quantity - 1;
        //                trx.TotalBeforeDiscont = (trx.Quantity ?? 1) * (trx.UnitPrice ?? 0);
        //                trx.DiscountValue = (trx.TotalBeforeDiscont ?? 0) * (trx.DiscountPercent ?? 0) / 100;
        //                trx.TotalPrice = (trx.TotalBeforeDiscont ?? 0) - (trx.DiscountValue ?? 0);
        //                trx.TotalCost = (trx.Quantity ?? 1) * (trx.UnitCost ?? 0);
        //            }
        //        }

        //        dto.SourceTransactions.Remove(oldTrx);
        //    }
        //    else
        //    {
        //        oldTrx.Quantity = oldTrx.Quantity - 1;
        //        oldTrx.TotalBeforeDiscont = (oldTrx.Quantity ?? 1) * (oldTrx.UnitPrice ?? 0);
        //        oldTrx.DiscountValue = (oldTrx.TotalBeforeDiscont ?? 0) * (oldTrx.DiscountPercent ?? 0) / 100;
        //        oldTrx.TotalPrice = (oldTrx.TotalBeforeDiscont ?? 0) - (oldTrx.DiscountValue ?? 0);
        //        oldTrx.TotalCost = (oldTrx.Quantity ?? 1) * (oldTrx.UnitCost ?? 0);

        //        foreach (var trx in oldTransactionAdditions)
        //        {
        //            if (trx.Quantity == 1)
        //            {
        //                dto.SourceTransactions.Remove(trx);
        //            }
        //            else
        //            {
        //                trx.Quantity = trx.Quantity - 1;
        //                trx.TotalBeforeDiscont = (trx.Quantity ?? 1) * (trx.UnitPrice ?? 0);
        //                trx.DiscountValue = (trx.TotalBeforeDiscont ?? 0) * (trx.DiscountPercent ?? 0) / 100;
        //                trx.TotalPrice = (trx.TotalBeforeDiscont ?? 0) - (trx.DiscountValue ?? 0);
        //                trx.TotalCost = (trx.Quantity ?? 1) * (trx.UnitCost ?? 0);
        //            }
        //        }
        //    }
        //}

        //public void MoveItemFromNewBill(MoveBillItemDto dto)
        //{
        //    bool exist = false;

        //    var newTrx = dto.SourceTransactions
        //        .FirstOrDefault(p => p.Id == dto.TransactionId);

        //    if (newTrx == null)
        //        return;

        //    var newTransactionAdditions = dto.SourceTransactions
        //        .Where(p => p.RelatedTransactionId == dto.TransactionId)
        //        .ToList();

        //    foreach (var trx in dto.DestinationTransactions.Where(p => p.RelatedTransactionId == null))
        //    {
        //        if ((trx.Product_Id ?? trx.ComponentId) ==
        //            (newTrx.Product_Id ?? newTrx.ComponentId))
        //        {
        //            if (newTransactionAdditions.Count == 0)
        //            {
        //                exist = true;
        //                break;
        //            }
        //            else
        //            {
        //                bool additionExist = true;

        //                foreach (var item in newTransactionAdditions)
        //                {
        //                    if (!dto.DestinationTransactions.Any(p =>
        //                        p.RelatedTransactionId == trx.Id &&
        //                        p.Product_Id == item.Product_Id &&
        //                        p.ComponentId == item.ComponentId))
        //                    {
        //                        additionExist = false;
        //                        break;
        //                    }
        //                }

        //                if (additionExist)
        //                {
        //                    exist = true;
        //                    break;
        //                }
        //            }
        //        }
        //    }

        //    decimal oldDisPer = dto.DestinationDiscountPercent;

        //    if (exist)
        //    {
        //        var oldTrx = dto.DestinationTransactions.First(p =>
        //            p.RelatedTransactionId == null &&
        //            (p.Product_Id ?? p.ComponentId) ==
        //            (newTrx.Product_Id ?? newTrx.ComponentId));

        //        var oldTransactionAdditions = dto.DestinationTransactions
        //            .Where(p => p.RelatedTransactionId == oldTrx.Id)
        //            .ToList();

        //        oldTrx.Quantity = oldTrx.Quantity + 1;
        //        oldTrx.TotalBeforeDiscont = (oldTrx.Quantity ?? 1) * (oldTrx.UnitPrice ?? 0);
        //        oldTrx.DiscountValue = (oldTrx.TotalBeforeDiscont ?? 0) * (oldTrx.DiscountPercent ?? 0) / 100;
        //        oldTrx.TotalPrice = (oldTrx.TotalBeforeDiscont ?? 0) - (oldTrx.DiscountValue ?? 0);
        //        oldTrx.TotalCost = (oldTrx.Quantity ?? 1) * (oldTrx.UnitCost ?? 0);

        //        foreach (var trx in newTransactionAdditions)
        //        {
        //            var oldTrxAddition = oldTransactionAdditions.FirstOrDefault(p =>
        //                p.Product_Id == trx.Product_Id &&
        //                p.ComponentId == trx.ComponentId);

        //            if (oldTrxAddition != null)
        //            {
        //                oldTrxAddition.Quantity++;
        //                oldTrxAddition.TotalBeforeDiscont = (oldTrxAddition.Quantity ?? 1) * (oldTrxAddition.UnitPrice ?? 0);
        //                oldTrxAddition.DiscountValue = (oldTrxAddition.TotalBeforeDiscont ?? 0) * (oldTrxAddition.DiscountPercent ?? 0) / 100;
        //                oldTrxAddition.TotalPrice = (oldTrxAddition.TotalBeforeDiscont ?? 0) - (oldTrxAddition.DiscountValue ?? 0);
        //                oldTrxAddition.TotalCost = (oldTrxAddition.Quantity ?? 1) * (oldTrxAddition.UnitCost ?? 0);
        //            }
        //            else
        //            {
        //                dto.DestinationTransactions.Add(new tbl_sale_bill_transactions()
        //                {
        //                    Id = Guid.NewGuid().ToString(),
        //                    sale_bill_Id = dto.DestinationBillId,
        //                    No = dto.DestinationTransactions.Count + 1,
        //                    Product_Id = trx.Product_Id,
        //                    ComponentId = trx.ComponentId,
        //                    Name = trx.Name,
        //                    UnitId = trx.UnitId,
        //                    UnitPrice = trx.UnitPrice,
        //                    Quantity = 1,
        //                    TotalBeforeDiscont = trx.UnitPrice,
        //                    DiscountPercent = oldDisPer,
        //                    DiscountValue = trx.UnitPrice * oldDisPer / 100,
        //                    TotalPrice = trx.UnitPrice - (trx.UnitPrice * oldDisPer / 100),
        //                    RelatedTransactionId = oldTrx.Id,
        //                    QuantityToPrint = 0,
        //                    QuantityPrinted = 1,
        //                    KitchenPrinded = true,
        //                    UnitCost = trx.UnitCost,
        //                    TotalCost = trx.UnitCost,
        //                    Notes = trx.Notes,
        //                    EMenuTransactionId = null,
        //                    IsDeleted = false,
        //                });
        //            }
        //        }
        //    }

        //    else
        //    {
        //        var oldTrx = new tbl_sale_bill_transactions()
        //        {
        //            Id = Guid.NewGuid().ToString(),
        //            sale_bill_Id = dto.DestinationBillId,
        //            No = dto.DestinationTransactions.Count + 1,
        //            Product_Id = newTrx.Product_Id,
        //            ComponentId = newTrx.ComponentId,
        //            Name = newTrx.Name,
        //            UnitId = newTrx.UnitId,
        //            UnitPrice = newTrx.UnitPrice,
        //            Quantity = 1,
        //            TotalBeforeDiscont = newTrx.UnitPrice,
        //            DiscountPercent = oldDisPer,
        //            DiscountValue = newTrx.UnitPrice * oldDisPer / 100,
        //            TotalPrice = newTrx.UnitPrice - (newTrx.UnitPrice * oldDisPer / 100),
        //            RelatedTransactionId = null,
        //            QuantityPrinted = 1,
        //            QuantityToPrint = 0,
        //            KitchenPrinded = true,
        //            UnitCost = newTrx.UnitCost,
        //            TotalCost = newTrx.UnitCost,
        //            Notes = newTrx.Notes,
        //            EMenuTransactionId = null,
        //            IsDeleted = false,
        //        };

        //        dto.DestinationTransactions.Add(oldTrx);

        //        foreach (var item in newTransactionAdditions)
        //        {
        //            dto.DestinationTransactions.Add(new tbl_sale_bill_transactions()
        //            {
        //                Id = Guid.NewGuid().ToString(),
        //                sale_bill_Id = dto.DestinationBillId,
        //                No = dto.DestinationTransactions.Count + 1,
        //                Product_Id = item.Product_Id,
        //                ComponentId = item.ComponentId,
        //                Name = item.Name,
        //                UnitId = item.UnitId,
        //                UnitPrice = item.UnitPrice,
        //                Quantity = 1,
        //                TotalBeforeDiscont = item.UnitPrice,
        //                DiscountPercent = oldDisPer,
        //                DiscountValue = item.UnitPrice * oldDisPer / 100,
        //                TotalPrice = item.UnitPrice - (item.UnitPrice * oldDisPer / 100),
        //                RelatedTransactionId = oldTrx.Id,
        //                QuantityPrinted = 1,
        //                QuantityToPrint = 0,
        //                KitchenPrinded = true,
        //                UnitCost = item.UnitCost,
        //                TotalCost = item.UnitCost,
        //                Notes = item.Notes,
        //                EMenuTransactionId = null,
        //                IsDeleted = false,
        //            });
        //        }
        //    }
        //    if (newTrx.Quantity == 1)
        //    {
        //        foreach (var trx in newTransactionAdditions)
        //        {
        //            if (trx.Quantity == 1)
        //            {
        //                dto.SourceTransactions.Remove(trx);
        //            }
        //            else
        //            {
        //                trx.Quantity--;

        //                trx.TotalBeforeDiscont = (trx.Quantity ?? 1) * (trx.UnitPrice ?? 0);
        //                trx.DiscountValue = (trx.TotalBeforeDiscont ?? 0) * (trx.DiscountPercent ?? 0) / 100;
        //                trx.TotalPrice = (trx.TotalBeforeDiscont ?? 0) - (trx.DiscountValue ?? 0);
        //                trx.TotalCost = (trx.Quantity ?? 1) * (trx.UnitCost ?? 0);
        //            }
        //        }

        //        dto.SourceTransactions.Remove(newTrx);
        //    }
        //    else
        //    {
        //        newTrx.Quantity--;

        //        newTrx.TotalBeforeDiscont = (newTrx.Quantity ?? 1) * (newTrx.UnitPrice ?? 0);
        //        newTrx.DiscountValue = (newTrx.TotalBeforeDiscont ?? 0) * (newTrx.DiscountPercent ?? 0) / 100;
        //        newTrx.TotalPrice = (newTrx.TotalBeforeDiscont ?? 0) - (newTrx.DiscountValue ?? 0);
        //        newTrx.TotalCost = (newTrx.Quantity ?? 1) * (newTrx.UnitCost ?? 0);

        //        foreach (var trx in newTransactionAdditions)
        //        {
        //            if (trx.Quantity == 1)
        //            {
        //                dto.SourceTransactions.Remove(trx);
        //            }
        //            else
        //            {
        //                trx.Quantity--;

        //                trx.TotalBeforeDiscont = (trx.Quantity ?? 1) * (trx.UnitPrice ?? 0);
        //                trx.DiscountValue = (trx.TotalBeforeDiscont ?? 0) * (trx.DiscountPercent ?? 0) / 100;
        //                trx.TotalPrice = (trx.TotalBeforeDiscont ?? 0) - (trx.DiscountValue ?? 0);
        //                trx.TotalCost = (trx.Quantity ?? 1) * (trx.UnitCost ?? 0);
        //            }
        //        }
        //    }
        //}

        public void MoveItemFromOldBill(MoveBillItemDto dto)
        {
            bool exist = false;

            var oldTrx = dto.SourceTransactions
                .FirstOrDefault(p => p.Id == dto.TransactionId);

            if (oldTrx == null)
                return;

            var oldTransactionAdditions = dto.SourceTransactions
                .Where(p => p.RelatedTransactionId == dto.TransactionId)
                .ToList();

            var selectedAdditions = dto.SelectedAdditions ?? new List<MoveAdditionDto>();

            decimal newDisPer = dto.DestinationDiscountPercent;

            tbl_sale_bill_transactions targetTransaction = null;

            foreach (var trx in dto.DestinationTransactions.Where(x => x.RelatedTransactionId == null))
            {
                if ((trx.Product_Id ?? trx.ComponentId) !=
                    (oldTrx.Product_Id ?? oldTrx.ComponentId))
                    continue;

                var destinationAdditions = dto.DestinationTransactions
                    .Where(x => x.RelatedTransactionId == trx.Id)
                    .ToList();

                bool additionMatched = true;

                foreach (var selected in selectedAdditions)
                {
                    var sourceAddition = oldTransactionAdditions
                        .FirstOrDefault(x => x.Id == selected.TransactionId);

                    if (sourceAddition == null)
                        continue;

                    bool found = destinationAdditions.Any(x =>
                        x.Product_Id == sourceAddition.Product_Id &&
                        x.ComponentId == sourceAddition.ComponentId);

                    if (!found)
                    {
                        additionMatched = false;
                        break;
                    }
                }

                if (additionMatched)
                {
                    exist = true;
                    targetTransaction = trx;
                    break;
                }
            }    // Add Item To New Bill
            if (exist)
            {
                IncreaseTransaction(targetTransaction, 1);

                var destinationAdditions = dto.DestinationTransactions
                    .Where(x => x.RelatedTransactionId == targetTransaction.Id)
                    .ToList();

                foreach (var selected in selectedAdditions)
                {
                    var sourceAddition = oldTransactionAdditions
                        .FirstOrDefault(x => x.Id == selected.TransactionId);

                    if (sourceAddition == null)
                        continue;

                    var destinationAddition = destinationAdditions
                        .FirstOrDefault(x =>
                            x.Product_Id == sourceAddition.Product_Id &&
                            x.ComponentId == sourceAddition.ComponentId);

                    if (destinationAddition != null)
                    {
                        IncreaseTransaction(
                            destinationAddition,
                            selected.Quantity);
                    }
                    else
                    {
                        var newAddition = CreateTransaction(
                            sourceAddition,
                            dto.DestinationBillId,
                            targetTransaction.Id,
                            newDisPer,
                            selected.Quantity,
                            dto.DestinationTransactions.Count + 1);

                        dto.DestinationTransactions.Add(newAddition);
                    }
                }
            }
            else
            {
                var newTrx = CreateTransaction(
                    oldTrx,
                    dto.DestinationBillId,
                    null,
                    newDisPer,
                    1,
                    dto.DestinationTransactions.Count + 1);

                dto.DestinationTransactions.Add(newTrx);

                foreach (var selected in selectedAdditions)
                {
                    var sourceAddition = oldTransactionAdditions
                        .FirstOrDefault(x => x.Id == selected.TransactionId);

                    if (sourceAddition == null)
                        continue;

                    var newAddition = CreateTransaction(
                        sourceAddition,
                        dto.DestinationBillId,
                        newTrx.Id,
                        newDisPer,
                        selected.Quantity,
                        dto.DestinationTransactions.Count + 1);

                    dto.DestinationTransactions.Add(newAddition);
                }
            }    // Decrease Quantity Or Remove From Old Bill
            if (oldTrx.Quantity == 1)
            {
                foreach (var selected in selectedAdditions)
                {
                    var sourceAddition = oldTransactionAdditions
                        .FirstOrDefault(x => x.Id == selected.TransactionId);

                    if (sourceAddition == null)
                        continue;

                    DecreaseTransaction(
                        dto.SourceTransactions,
                        sourceAddition,
                        selected.Quantity);
                }

                dto.SourceTransactions.Remove(oldTrx);
            }
            else
            {
                DecreaseTransaction(
                    dto.SourceTransactions,
                    oldTrx,
                    1);

                foreach (var selected in selectedAdditions)
                {
                    var sourceAddition = oldTransactionAdditions
                        .FirstOrDefault(x => x.Id == selected.TransactionId);

                    if (sourceAddition == null)
                        continue;

                    DecreaseTransaction(
                        dto.SourceTransactions,
                        sourceAddition,
                        selected.Quantity);
                }
            }
        }

        public void MoveItemFromNewBill(MoveBillItemDto dto)
        {
            bool exist = false;

            var newTrx = dto.SourceTransactions
                .FirstOrDefault(x => x.Id == dto.TransactionId);

            if (newTrx == null)
                return;

            var newTransactionAdditions = dto.SourceTransactions
                .Where(x => x.RelatedTransactionId == dto.TransactionId)
                .ToList();

            var selectedAdditions = dto.SelectedAdditions ?? new List<MoveAdditionDto>();

            decimal oldDisPer = dto.DestinationDiscountPercent;

            tbl_sale_bill_transactions targetTransaction = null;

            foreach (var trx in dto.DestinationTransactions.Where(x => x.RelatedTransactionId == null))
            {
                if ((trx.Product_Id ?? trx.ComponentId) !=
                    (newTrx.Product_Id ?? newTrx.ComponentId))
                    continue;

                var destinationAdditions = dto.DestinationTransactions
                    .Where(x => x.RelatedTransactionId == trx.Id)
                    .ToList();

                bool additionMatched = true;

                foreach (var selected in selectedAdditions)
                {
                    var sourceAddition = newTransactionAdditions
                        .FirstOrDefault(x => x.Id == selected.TransactionId);

                    if (sourceAddition == null)
                        continue;

                    bool found = destinationAdditions.Any(x =>
                        x.Product_Id == sourceAddition.Product_Id &&
                        x.ComponentId == sourceAddition.ComponentId);

                    if (!found)
                    {
                        additionMatched = false;
                        break;
                    }
                }

                if (additionMatched)
                {
                    exist = true;
                    targetTransaction = trx;
                    break;
                }
            }    // Add Item To Old Bill
            if (exist)
            {
                IncreaseTransaction(targetTransaction, 1);

                var destinationAdditions = dto.DestinationTransactions
                    .Where(x => x.RelatedTransactionId == targetTransaction.Id)
                    .ToList();

                foreach (var selected in selectedAdditions)
                {
                    var sourceAddition = newTransactionAdditions
                        .FirstOrDefault(x => x.Id == selected.TransactionId);

                    if (sourceAddition == null)
                        continue;

                    var destinationAddition = destinationAdditions
                        .FirstOrDefault(x =>
                            x.Product_Id == sourceAddition.Product_Id &&
                            x.ComponentId == sourceAddition.ComponentId);

                    if (destinationAddition != null)
                    {
                        IncreaseTransaction(destinationAddition, selected.Quantity);
                    }
                    else
                    {
                        var newAddition = CreateTransaction(
                            sourceAddition,
                            dto.DestinationBillId,
                            targetTransaction.Id,
                            oldDisPer,
                            selected.Quantity,
                            dto.DestinationTransactions.Count + 1);

                        dto.DestinationTransactions.Add(newAddition);
                    }
                }
            }
            else
            {
                var oldTrx = CreateTransaction(
                    newTrx,
                    dto.DestinationBillId,
                    null,
                    oldDisPer,
                    1,
                    dto.DestinationTransactions.Count + 1);

                dto.DestinationTransactions.Add(oldTrx);

                foreach (var selected in selectedAdditions)
                {
                    var sourceAddition = newTransactionAdditions
                        .FirstOrDefault(x => x.Id == selected.TransactionId);

                    if (sourceAddition == null)
                        continue;

                    var newAddition = CreateTransaction(
                        sourceAddition,
                        dto.DestinationBillId,
                        oldTrx.Id,
                        oldDisPer,
                        selected.Quantity,
                        dto.DestinationTransactions.Count + 1);

                    dto.DestinationTransactions.Add(newAddition);
                }
            }    // Decrease Quantity Or Remove From New Bill
            if (newTrx.Quantity == 1)
            {
                foreach (var selected in selectedAdditions)
                {
                    var sourceAddition = newTransactionAdditions
                        .FirstOrDefault(x => x.Id == selected.TransactionId);

                    if (sourceAddition == null)
                        continue;

                    DecreaseTransaction(
                        dto.SourceTransactions,
                        sourceAddition,
                        selected.Quantity);
                }

                dto.SourceTransactions.Remove(newTrx);
            }
            else
            {
                DecreaseTransaction(
                    dto.SourceTransactions,
                    newTrx,
                    1);

                foreach (var selected in selectedAdditions)
                {
                    var sourceAddition = newTransactionAdditions
                        .FirstOrDefault(x => x.Id == selected.TransactionId);

                    if (sourceAddition == null)
                        continue;

                    DecreaseTransaction(
                        dto.SourceTransactions,
                        sourceAddition,
                        selected.Quantity);
                }
            }
        }

        private void RecalculateTransaction(tbl_sale_bill_transactions trx)
        {
            trx.TotalBeforeDiscont = (trx.Quantity ?? 0) * (trx.UnitPrice ?? 0);
            trx.DiscountValue = (trx.TotalBeforeDiscont ?? 0) * (trx.DiscountPercent ?? 0) / 100;
            trx.TotalPrice = (trx.TotalBeforeDiscont ?? 0) - (trx.DiscountValue ?? 0);
            trx.TotalCost = (trx.Quantity ?? 0) * (trx.UnitCost ?? 0);
        }

        private tbl_sale_bill_transactions CreateTransaction(tbl_sale_bill_transactions source, string billId, string relatedTransactionId, decimal discountPercent, decimal quantity, int no)
        {
            var trx = new tbl_sale_bill_transactions()
            {
                Id = Guid.NewGuid().ToString(),
                sale_bill_Id = billId,
                No = no,
                Product_Id = source.Product_Id,
                ComponentId = source.ComponentId,
                Name = source.Name,
                UnitId = source.UnitId,
                UnitPrice = source.UnitPrice,
                Quantity = quantity,
                DiscountPercent = discountPercent,
                RelatedTransactionId = relatedTransactionId,
                QuantityPrinted = 1,
                QuantityToPrint = 0,
                KitchenPrinded = true,
                UnitCost = source.UnitCost,
                Notes = source.Notes,
                EMenuTransactionId = null,
                IsDeleted = false,
            };

            RecalculateTransaction(trx);

            return trx;
        }

        private void IncreaseTransaction(tbl_sale_bill_transactions trx, decimal quantity)
        {
            trx.Quantity = (trx.Quantity ?? 0) + quantity;

            RecalculateTransaction(trx);
        }

        private bool DecreaseTransaction(List<tbl_sale_bill_transactions> list, tbl_sale_bill_transactions trx, decimal quantity)
        {
            var newQty = (trx.Quantity ?? 0) - quantity;

            if (newQty <= 0)
            {
                list.Remove(trx);
                return true;
            }

            trx.Quantity = newQty;

            RecalculateTransaction(trx);

            return false;
        }

        private List<(tbl_sale_bill_transactions Addition, decimal Quantity)> GetSelectedAdditions(MoveBillItemDto dto, List<tbl_sale_bill_transactions> additions)
        {
            return dto.SelectedAdditions
                .Join(additions,
                    s => s.TransactionId,
                    a => a.Id,
                    (s, a) => (a, s.Quantity))
                .ToList();
        }

        private bool IsSameAdditionSet(tbl_sale_bill_transactions parent, List<(tbl_sale_bill_transactions Addition, decimal Quantity)> selectedAdditions, List<tbl_sale_bill_transactions> allTransactions)
        {
            foreach (var item in selectedAdditions)
            {
                if (!allTransactions.Any(x =>
                    x.RelatedTransactionId == parent.Id &&
                    x.Product_Id == item.Addition.Product_Id &&
                    x.ComponentId == item.Addition.ComponentId))
                {
                    return false;
                }
            }

            return true;
        }

        public void ChangeBillTable(ChangeTableDto dto)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var bill = Db.tbl_SaleBills.Find(dto.BillId, SysK);
                    if (bill == null)
                        throw new Exception(Messages.BillNotFound);

                    bill.TableId = dto.TableId;
                    bill.LastActionUserId = Uow.UserId;
                    bill.LastModifiedDate = DateTime.Now;

                    Uow.db.SaveChanges();

                    transaction.Commit();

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
                        SysK = Uow.SysK
                    });

                    f.InsertIntoLog(
                        "tbl_SaleBills",
                        "تغيير طاولة",
                        "تغيير طاولة",
                        $"تم تغيير الطاولة إلى {dto.TableId}",
                        null,
                        null,
                        bill.Id,
                        Uow.UserId,
                        Uow.SessionId,
                        Uow.SysK);
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void ChangeBillPersonsCount(ChangePersonsCountDto dto)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var bill = Db.tbl_SaleBills.Find(dto.BillId, SysK);
                    if (bill == null)
                        throw new Exception(Messages.BillNotFound);

                    bill.PersonsCount = dto.PersonsCount;
                    bill.LastActionUserId = Uow.UserId;
                    bill.LastModifiedDate = DateTime.Now;

                    Db.SaveChanges();

                    transaction.Commit();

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
                        SysK = Uow.SysK
                    });

                    f.InsertIntoLog(
                        "tbl_SaleBills",
                        "تعديل عدد الأشخاص",
                        "تعديل عدد الأشخاص",
                        $"تم تعديل عدد الأشخاص إلى {bill.PersonsCount}",
                        null,
                        null,
                        bill.Id,
                        Uow.UserId,
                        Uow.SessionId,
                        Uow.SysK);
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public tbl_SaleBills GetCurrentTableBill(string tableId)
        {
            return Db.tbl_SaleBills
                .Where(p =>
                    (p.IsDone == false || p.IsDone == null) &&
                    p.type == "صالة" &&
                    p.TableId == tableId &&
                    p.SysK == SysK)
                .OrderByDescending(p => p.Count)
                .FirstOrDefault();
        }

        public tbl_SaleBills GetOpenBillByTableAndOrderByDate(string tableId)
        {
            return Db.tbl_SaleBills
                .Where(p =>
                    p.TableId == tableId &&
                    p.IsDeleted != true &&
                    (p.IsDone == false || p.IsDone == null) &&
                    p.SysK == SysK)
                .OrderBy(p => p.Date)
                .FirstOrDefault();
        }

        public tbl_SaleBills GetOpenBillByTableAndOrderByCount(string tableId)
        {
            return Db.tbl_SaleBills
                .Where(p =>
                    p.TableId == tableId &&
                    p.IsDeleted != true &&
                    (p.IsDone == false || p.IsDone == null) &&
                    p.SysK == SysK)
                .OrderBy(p => p.Count)
                .FirstOrDefault();
        }

        public tbl_SaleBills PrintBillWithoutFinishOrder(string tableId)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var bill = Db.tbl_SaleBills
                        .Where(p =>
                            p.TableId == tableId &&
                            p.IsDeleted != true &&
                            (p.IsDone == false || p.IsDone == null) &&
                            p.SysK == SysK)
                        .OrderBy(p => p.Count)
                        .FirstOrDefault();

                    if (bill == null)
                        throw new Exception(Messages.NoOpenInvoiceForThisTable);

                    bill.Printed = true;
                    bill.LastActionUserId = Uow.UserId;
                    bill.LastModifiedDate = DateTime.Now;

                    Db.SaveChanges();

                    transaction.Commit();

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
                        SysK = Uow.SysK
                    });

                    f.InsertIntoLog(
                        "tbl_SaleBills",
                        "طباعة فاتورة",
                        "طباعة فاتورة",
                        $"تم طباعة الفاتورة رقم {bill.Count}",
                        null,
                        null,
                        bill.Id,
                        Uow.UserId,
                        Uow.SessionId,
                        Uow.SysK);

                    return bill;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public tbl_SaleBills FinishTableBill(FinishTableBillDto dto)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var bill = Db.tbl_SaleBills
                        .Where(p =>
                            (p.IsDone == false || p.IsDone == null) &&
                            p.IsDeleted != true &&
                            p.type == "صالة" &&
                            p.TableId == dto.TableId &&
                            p.SysK == SysK)
                        .OrderByDescending(p => p.Count)
                        .FirstOrDefault();

                    if (bill == null)
                        throw new Exception(Messages.NoOpenInvoiceForThisTable);

                    bill.IsDone = true;
                    bill.Session_Id = dto.SessionId;
                    bill.Date = DateTime.Now;
                    bill.LastActionUserId = Uow.UserId;
                    bill.LastModifiedDate = DateTime.Now;

                    Db.SaveChanges();

                    transaction.Commit();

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
                        SysK = Uow.SysK
                    });

                    f.InsertIntoLog(
                        "tbl_SaleBills",
                        "تحصيل فاتورة",
                        "تحصيل فاتورة",
                        $"تم إنهاء الفاتورة رقم {bill.Count} للطاولة",
                        null,
                        null,
                        bill.Id,
                        Uow.UserId,
                        Uow.SessionId,
                        Uow.SysK);

                    return bill;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
        #region Deleted Orders Report
        public async Task<ReportDTO> GetDeletedOrdersReportAsync(
            int? branchId,
            string search,
            SortingDto sortingDto,
            bool isArabic)
        {
            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var result = await GetDeletedOrdersAsync(dto, branchId, sortingDto);
            var rows = result?.Data?.ToList() ?? new List<DeletedOrderVM>();

            if (!isArabic)
            {
                foreach (var item in rows)
                {
                    item.Type = Helper.ToEnglish(item.Type);
                }
            }

            string branchName = isArabic ? "كل الفروع" : "All Branches";
            if (branchId.HasValue && branchId.Value > 0)
            {
                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(b => b.Id == branchId.Value && b.SysK == SysK && b.IsDeleted != true);
                if (branch != null)
                    branchName = branch.branch_name;
            }

            var pairs = new Dictionary<string, object>
    {
        { "BranchName", branchName },
        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
        { "TotalFinal", result?.Summary?.TotalFinal ?? "0" }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "DeletedOrders_AR.rpt" : "DeletedOrders_EN.rpt",
                ReportTitle = isArabic ? "تقرير الفواتير المحذوفة" : "Deleted Orders Report",
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion

    }

    public class BillTotalsDTO
    {
        public decimal ItemsTotal { get; set; }
        public decimal AdditionTotal { get; set; }
        public decimal Total { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal ServicePercent { get; set; }
        public decimal ServiceValue { get; set; }
        public decimal VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal ChargingCost { get; set; }
        public decimal FinalValue { get; set; }
    }

    public class MoveAdditionDto
    {
        public string TransactionId { get; set; }
        public decimal Quantity { get; set; }
    }

    public class ChangeTableDto
    {
        public string BillId { get; set; }
        public string TableId { get; set; }
    }

    public class ChangePersonsCountDto
    {
        public string BillId { get; set; }
        public int PersonsCount { get; set; }
    }

    public class FinishTableBillDto
    {
        public string TableId { get; set; }
        public string SessionId { get; set; }
    }
}