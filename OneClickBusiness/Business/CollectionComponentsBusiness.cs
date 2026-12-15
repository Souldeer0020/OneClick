using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.VM;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using OneClickData;
using System.Data;
using OneClickBusiness.SearchModel;
using System.Data.SqlClient;
using OneClickBusiness.Resources;
using OneClickBusiness.Helpers;
using OneClickBusiness.Exceptions;

namespace OneClickBusiness.Business
{
    public class CollectionComponentsBusiness : BaseService
    {
        Functions f;
        public CollectionComponentsBusiness(UnitOfWork uow) : base(uow) { f = new Functions(uow.CS); }

        public async Task<PagedResponse<CollectionSaleComponentsVM, CollectionSaleComponentsSummary>> GetCollectionSaleComponents(
     PaginationDTO dto,
     CollectionSaleComponentsSM sm,
     SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new CollectionSaleComponentsSM();

            if (sm.FromDate is null)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
            }
            if (sm.ToDate is null)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
            }

            var data = GetComponentsSoldQuantity(sm.BranchId, sm.SessionId, sm.StoreId, sm.FromDate, sm.ToDate, dto.Search);

            var totalCounts = data.Count();
            var queryableData = data.AsQueryable();

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                queryableData = queryableData.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                queryableData = queryableData.OrderByDescending(x => x.No);
            }

            var pagedData = queryableData
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList();

            var inTotal = data.Sum(p => p.InTotal).ToString();
            var outTotal = data.Sum(p => p.OutTotal).ToString();

            var summary = new CollectionSaleComponentsSummary
            {
                InTotal = inTotal,
                OutTotal = outTotal,
            };
            return PagedResponse<CollectionSaleComponentsVM, CollectionSaleComponentsSummary>.Create(pagedData, dto.Page, dto.PageSize, totalCounts, summary);
        }


        public List<CollectionSaleComponentsVM> GetComponentsSoldQuantity(
            int? BranchId = null,
            string SessionId = null,
            string StoreId = null,
            DateTime? datefrom = null,
            DateTime? dateto = null,
            string search = "")
        {
            // 1️⃣ استعلام المخزون
            var query = Db.tbl_stock_permissions_info
                .Where(p => p.component_Id != null
                            && p.tbl_stock_permissions.IsDeleted != true
                            && p.IsDeleted != true
                            && p.SysK == SysK)
                .Where(p => p.tbl_stock_permissions.ConstraintTypeId >= 1 && p.tbl_stock_permissions.ConstraintTypeId <= 4);

            if (SessionId != null)
                query = query.Where(p => p.tbl_stock_permissions.SessionId == SessionId);

            if (datefrom != null)
                query = query.Where(p => p.tbl_stock_permissions.date >= datefrom);

            if (dateto != null)
                query = query.Where(p => p.tbl_stock_permissions.date <= dateto);

            if (BranchId != null)
                query = query.Where(p => p.tbl_stock_permissions.branch_id == BranchId);

            if (StoreId != null)
                query = query.Where(p => p.tbl_stock_permissions.store_id == StoreId);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.tbl_component.Name.Contains(search) || p.tbl_component.Barcode.Contains(search));

            var stockData = query
   .GroupBy(p => new
   {
       p.component_Id,
       ComponentName = p.tbl_component.Name,
       UnitName = p.tbl_component.tbl_units.Name,
       QuantityFromParent = p.tbl_component.tbl_units.QuantityFromParent
   })
   .Select(g => new
   {
       ComponentId = g.Key.component_Id,
       ComponentName = g.Key.ComponentName,
       UnitName = g.Key.UnitName,
       QuantityFromParent = (double)(g.Key.QuantityFromParent ?? 1),
       InQuantity = g.Sum(p => p.stock_in ?? 0),
       OutQuantity = g.Sum(p => p.stock_out ?? 0)
   })
   .ToList();

            var salesQuery = Db.tbl_sale_bill_transactions
                .Where(p => p.IsDeleted != true
                            && p.ComponentId != null
                            && p.tbl_SaleBills.IsDeleted != true
                            && p.SysK == SysK);

            if (SessionId != null)
                salesQuery = salesQuery.Where(p => p.tbl_SaleBills.Session_Id == SessionId);

            if (datefrom != null)
                salesQuery = salesQuery.Where(p => p.tbl_SaleBills.Date >= datefrom);

            if (dateto != null)
                salesQuery = salesQuery.Where(p => p.tbl_SaleBills.Date <= dateto);

            if (BranchId != null)
                salesQuery = salesQuery.Where(p => p.tbl_SaleBills.BranchId == BranchId);

            var salesData = salesQuery
                .GroupBy(p => p.ComponentId)
                .Select(g => new
                {
                    ComponentId = g.Key,
                    OutTotal = g.Sum(p => p.TotalCost ?? 0)
                })
                .ToList();

            var purchaseQuery = Db.tbl_Purchase_Bill_Transactions
                .Where(p => p.Component_Id != null
                            && p.tbl_purchase_bills.IsDeleted != true
                            && p.SysK == SysK);

            if (SessionId != null)
                purchaseQuery = purchaseQuery.Where(p => p.tbl_purchase_bills.Session_Id == SessionId);

            if (datefrom != null)
                purchaseQuery = purchaseQuery.Where(p => p.tbl_purchase_bills.Date >= datefrom);

            if (dateto != null)
                purchaseQuery = purchaseQuery.Where(p => p.tbl_purchase_bills.Date <= dateto);

            if (BranchId != null)
                purchaseQuery = purchaseQuery.Where(p => p.tbl_purchase_bills.Branch_Id == BranchId);

            if (StoreId != null)
                purchaseQuery = purchaseQuery.Where(p => p.tbl_purchase_bills.Store_Id == StoreId);

            var purchaseData = purchaseQuery
                .GroupBy(p => p.Component_Id)
                .Select(g => new
                {
                    ComponentId = g.Key,
                    InTotal = g.Sum(p => p.TotalPrice ?? 0)
                })
                .ToList();

            var result = stockData.Select((s, index) => new CollectionSaleComponentsVM
            {
                No = index + 1,
                ComponentId = s.ComponentId,
                ComponentName = s.ComponentName,
                UnitName = s.UnitName,
                CategoryId = "0",
                CategoryName = Messages.Component,
                InQuantity = s.InQuantity / s.QuantityFromParent,
                OutQuantity = s.OutQuantity / s.QuantityFromParent,
                BalanceQuantity = (s.InQuantity - s.OutQuantity) / s.QuantityFromParent,
                InTotal = purchaseData.FirstOrDefault(p => p.ComponentId == s.ComponentId) ?.InTotal ?? 0,
                OutTotal = salesData.FirstOrDefault(p => p.ComponentId == s.ComponentId) ?.OutTotal ?? 0
            }).ToList();

            return result;
        }

        public async Task<PagedResponse<CollectionPurchaseComponentsVM, CollectionPurchaseComponentsSummary>> GetCollectionPurchaseComponents(
      PaginationDTO dto,
      CollectionPurchaseComponentsSM sm,
      SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new CollectionPurchaseComponentsSM();

            sm.FromDate = sm.FromDate == null ? DateTime.Today : sm.FromDate;
            sm.ToDate = sm.ToDate == null ? DateTime.Today.AddDays(1).AddMinutes(-1) : sm.ToDate;

            var data = GetComponentsPurchaseQuantityAdo(sm.BranchId, sm.SessionId, sm.CategoryId, sm.FromDate, sm.ToDate, dto.Search, sm.SessionDate, sm.StoreId);

            object sumObject = data.Compute("Sum(totalP)", string.Empty);
            object sumQuantity = data.Compute("Sum(totalQ)", string.Empty);

            var totalCounts = data.Rows.Count;

            var allList = data.AsEnumerable().Select(item => new CollectionPurchaseComponentsVM
            {
                No = item["No"] == DBNull.Value ? (int?)null : Convert.ToInt32(item["No"]),
                Barcode = item["Barcode"] == DBNull.Value ? null : item["Barcode"].ToString(),
                ComponentName = item["Name"] == DBNull.Value ? null : item["Name"].ToString(),
                CategoryName = item["CategoryName"] == DBNull.Value ? null : item["CategoryName"].ToString(),
                PurchasePrice = item["PurchasePrice"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(item["PurchasePrice"]),
                TotalQ = item["totalQ"] == DBNull.Value ? (float?)null : Convert.ToSingle(item["totalQ"]),
                TotalP = item["totalP"] == DBNull.Value ? (float?)null : Convert.ToSingle(item["totalP"]),
                UnitName = item["ProductUnitName"] == DBNull.Value ? null : item["ProductUnitName"].ToString(),
                DiscountValue = item["DiscountValue"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(item["DiscountValue"]),
                AvgPrice = item["avgPrice"] == DBNull.Value ? (float?)null : Convert.ToSingle(item["avgPrice"]),
            }).AsQueryable();

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                allList = allList.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                allList = allList.OrderByDescending(p => p.No);
            }

            var list = allList
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList();

            var inTotal = sumObject == DBNull.Value ? "0.00" : Convert.ToDouble(sumObject).ToString("0.00");
            var totalQ = sumQuantity == DBNull.Value ? "0.00" : Convert.ToDouble(sumQuantity).ToString("0.00");

            var summary = new CollectionPurchaseComponentsSummary
            {
                InTotal = inTotal,
                TotalQ = totalQ,
            };

            return PagedResponse<CollectionPurchaseComponentsVM, CollectionPurchaseComponentsSummary>.Create(list, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public DataTable GetComponentsPurchaseQuantityAdo(int? BranchId = null, string SessionId = null, string CategoryId = null, DateTime? datefrom = null, DateTime? dateto = null, string search = "", DateTime? sessionDate = null, string StoreId = "")
        {

            string query = $@"select *, Round((totalP/totalQ),2) as avgPrice 
                              from ( SELECT   No, Barcode, Name, CategoryName,
                                              CONVERT(float, PurchasePrice) as PurchasePrice,
                                              CONVERT(float, SUM(Quantity * QuantityFromParentForPurchaseUnit) /
                                              MAX(QuantityFromParentForProductUnit)) AS totalQ ,
                                              CONVERT(float, SUM(TotalPrice)   ) AS totalP ,
                                              ProductUnitName ,
                                              SUM(DiscountValue) AS DiscountValue
		
                              FROM ( SELECT   dbo.tbl_component.SysK, dbo.tbl_component.Id, dbo.tbl_component.No, dbo.tbl_component.Barcode, dbo.tbl_component.Name, dbo.tbl_component.PurchasePrice, dbo.tbl_component.CategoryId, dbo.tbl_ComponentCategories.Name AS CategoryName, 
                                              CASE WHEN Is_Refund = 1 THEN dbo.tbl_Purchase_Bill_Transactions.Quantity * - 1 ELSE dbo.tbl_Purchase_Bill_Transactions.Quantity END AS Quantity, 
                                              CASE WHEN Is_Refund = 1 THEN dbo.tbl_Purchase_Bill_Transactions.TotalPrice * - 1 ELSE dbo.tbl_Purchase_Bill_Transactions.TotalPrice END AS TotalPrice, dbo.tbl_purchase_bills.ExternalBillNo, dbo.tbl_purchase_bills.Client_Id,
                                              dbo.tbl_purchase_bills.Is_Refund, dbo.tbl_purchase_bills.Session_Id, dbo.tbl_purchase_bills.casher_Id,  dbo.tbl_purchase_bills.Branch_Id, dbo.tbl_purchase_bills.IsDeleted AS IsDeletedComponentsBills, 
                                              dbo.tbl_purchase_bills.Date, dbo.tbl_component.UnitId, dbo.tbl_units.Name AS ProductUnitName, 
                                              dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, tbl_units_1.Name AS PurchaseUnitName, tbl_units_1.QuantityFromParent AS QuantityFromParentForPurchaseUnit, 
                                              dbo.tbl_Purchase_Bill_Transactions.UnitPrice,  dbo.tbl_Purchase_Bill_Transactions.DiscountValue, dbo.tbl_casher_sessions.DateFrom AS StartSession, dbo.tbl_purchase_bills.Store_Id
                                     FROM     dbo.tbl_component INNER JOIN
                                              dbo.tbl_ComponentCategories ON dbo.tbl_component.CategoryId = dbo.tbl_ComponentCategories.Id And dbo.tbl_component.SysK = @SysK INNER JOIN
                                              dbo.tbl_Purchase_Bill_Transactions ON dbo.tbl_component.Id = dbo.tbl_Purchase_Bill_Transactions.Component_Id And dbo.tbl_component.SysK = @SysK INNER JOIN
                                              dbo.tbl_purchase_bills ON dbo.tbl_Purchase_Bill_Transactions.Bill_Id = dbo.tbl_purchase_bills.Id And dbo.tbl_component.SysK = @SysK INNER JOIN
                                              dbo.tbl_units ON dbo.tbl_component.UnitId = dbo.tbl_units.Id And dbo.tbl_component.SysK = @SysK INNER JOIN
                                              dbo.tbl_units AS tbl_units_1 ON dbo.tbl_Purchase_Bill_Transactions.UnitId = tbl_units_1.Id And dbo.tbl_component.SysK = @SysK INNER JOIN
                                              dbo.tbl_casher_sessions ON dbo.tbl_purchase_bills.Session_Id = dbo.tbl_casher_sessions.Id And dbo.tbl_component.SysK = @SysK
                                      WHERE  (dbo.tbl_purchase_bills.IsDeleted <> 1 OR dbo.tbl_purchase_bills.IsDeleted IS NULL) AND dbo.tbl_component.SysK = @SysK)y

                               where (IsDeletedComponentsBills <> 1 or IsDeletedComponentsBills is null) AND SysK = @SysK ";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@SysK", SysK)
            };

            if (!string.IsNullOrEmpty(SessionId))
            {
                query += " AND Session_Id = @SessionId ";
                parameters.Add(new SqlParameter("@SessionId", SessionId));
            }

            if (!string.IsNullOrEmpty(CategoryId))
            {
                query += " AND CategoryId = @CategoryId ";
                parameters.Add(new SqlParameter("@CategoryId", CategoryId));
            }

            if (datefrom != null)
            {
                query += " AND Date >= @DateFrom ";
                parameters.Add(new SqlParameter("@DateFrom", datefrom));
            }

            if (dateto != null)
            {
                query += " AND Date < @DateTo ";
                parameters.Add(new SqlParameter("@DateTo", dateto));
            }

            if (sessionDate != null)
            {
                query += " AND StartSession >= @SessionDate ";
                query += " AND StartSession < @SessionDateNext ";

                parameters.Add(new SqlParameter("@SessionDate", sessionDate.Value.Date));
                parameters.Add(new SqlParameter("@SessionDateNext", sessionDate.Value.Date.AddDays(1)));
            }

            if (BranchId != null)
            {
                query += " AND Branch_Id = @BranchId ";
                parameters.Add(new SqlParameter("@BranchId", BranchId));
            }

            if (StoreId != null)
            {
                query += " AND Store_Id = @StoreId ";
                parameters.Add(new SqlParameter("@StoreId", StoreId));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query += @" AND (
                    Name LIKE @Search
                    OR Barcode LIKE @Search
                ) ";

                parameters.Add(new SqlParameter("@Search", $"%{search}%"));
            }
            
            query += " GROUP BY No, Barcode, Name, CategoryName, ProductUnitName, PurchasePrice)x where totalQ<>0  order by totalQ desc";


            return f.GetDataTable(query, parameters);
        }

        public ReportDTO GetPurchaseComponentsCollectionReport(CollectionPurchaseComponentsSM dto)
        {
            dto = dto ?? new CollectionPurchaseComponentsSM();
            string reportName = dto.LangIndex == 1 ? "ComponentCollectionPurchases_EN.rpt" : "ComponentCollectionPurchases.rpt";
            string reportTitle = dto.LangIndex == 1 ? "Components Collection" : " تجميع بالخامات ";

    

            Dictionary<string, object> pairs = new Dictionary<string, object>();

            DataTable data = GetComponentsPurchaseQuantityAdo(
                    dto.BranchId,
                    dto.SessionId,
                    dto.CategoryId,
                    dto.FromDate,
                    dto.ToDate,
                    dto.Search ?? "",
                    dto.SessionDate);

            pairs.Add("startDate", dto.FromDate.HasValue ? dto.FromDate.Value.ToString("yyyy/MM/dd") : "");
            pairs.Add("endDate", dto.ToDate.HasValue ? dto.ToDate.Value.ToString("yyyy/MM/dd") : "");

            #region Small Paper

            if (dto.UseSmallPaper)
            {
                if (!string.IsNullOrEmpty(dto.SessionId))
                {
                    string sessionId = dto.SessionId;

                    var sess = Db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sessionId);
                    var purchaseBills = Db.tbl_purchase_bills.Where(p => p.IsDeleted != true && p.Session_Id == sessionId && p.Is_Refund != true).ToList();

                    decimal purchasesFinalTotals = purchaseBills.Sum(p => p.Total) ?? 0;
                    decimal purchasesTotalDiscounts = purchaseBills.Sum(p => p.DiscountValue) ?? 0;
                    decimal purchasesTotalDeliveryService = purchaseBills.Sum(p => p.ChargingCost) ?? 0;
                    decimal purchasesTaxTotals = purchaseBills.Sum(p => p.VatValue) ?? 0;
                    decimal purchasesCount = purchaseBills.Count();
                    decimal netValue = purchaseBills.Sum(p => p.FinalValue) ?? 0;

                    pairs.Add("CasherName", sess?.tbl_users?.user_name ?? "");
                    pairs.Add("TotalItems", purchasesFinalTotals);
                    pairs.Add("ItemsCount", purchasesCount);
                    pairs.Add("TotalDis", purchasesTotalDiscounts);
                    pairs.Add("TotalVat", purchasesTaxTotals);
                    pairs.Add("TotalDeliveryService", purchasesTotalDeliveryService);
                    pairs.Add("NetValue", netValue);
                }
                else
                {
                    var currentUser = Db.tbl_users.FirstOrDefault(p => p.Id == UserId);

                    pairs.Add("CasherName", currentUser?.user_name ?? "");
                    pairs.Add("TotalItems", 0);
                    pairs.Add("ItemsCount", 0);
                    pairs.Add("TotalDis", 0);
                    pairs.Add("TotalVat", 0);
                    pairs.Add("TotalDeliveryService", 0);
                    pairs.Add("NetValue", 0);
                }

                reportName = "ComponentCollectionPurchases_80mm.rpt";
            }

            #endregion

            return new ReportDTO
            {
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = pairs,
                DataTable = data
            };
        }
        #region Collection Sale Components Report
        public async Task<ReportDTO> GetCollectionSaleComponentsReportAsync(
            CollectionSaleComponentsSM sm,
            string search,
            SortingDto sortingDto,
            bool isArabic)
        {
            if (sm == null) sm = new CollectionSaleComponentsSM();

            var fromDateText = sm.FromDate?.ToString("yyyy-MM-dd") ?? (isArabic ? "الكل" : "All");
            var toDateText = sm.ToDate?.ToString("yyyy-MM-dd") ?? (isArabic ? "الكل" : "All");

            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var result = await GetCollectionSaleComponents(dto, sm, sortingDto);
            var rows = result?.Data?.ToList() ?? new List<CollectionSaleComponentsVM>();

            string branchName = isArabic ? "كل الفروع" : "All Branches";
            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(b => b.Id == sm.BranchId.Value && b.SysK == SysK && b.IsDeleted != true);
                if (branch != null)
                    branchName = branch.branch_name;
            }

            string storeName = isArabic ? "كل المخازن" : "All Stores";
            if (!string.IsNullOrWhiteSpace(sm.StoreId))
            {
                var store = await Db.tbl_stores
                    .FirstOrDefaultAsync(s => s.Id == sm.StoreId && s.SysK == SysK && s.IsDeleted != true);
                if (store != null)
                    storeName = store.store_name;
            }

            string sessionName = isArabic ? "كل الورديات" : "All Sessions";
            if (!string.IsNullOrWhiteSpace(sm.SessionId))
            {
                var dropDownBusiness = new DropDownBusiness(Uow);
                var session = dropDownBusiness.LoadAllSessions().FirstOrDefault(s => s.Id == sm.SessionId);
                if (session != null)
                    sessionName = session.Name;
            }

            var pairs = new Dictionary<string, object>
    {
        { "BranchName", branchName },
        { "StoreName", storeName },
        { "SessionName", sessionName },
        { "FromDate", fromDateText },
        { "ToDate", toDateText },
        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
        { "InTotal", result?.Summary?.InTotal ?? "0" },
        { "OutTotal", result?.Summary?.OutTotal ?? "0" }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "CollectionSaleComponents_AR.rpt" : "CollectionSaleComponents_EN.rpt",
                ReportTitle = isArabic ? "تقرير تجميع مبيعات الخامات" : "Collection Sale Components Report",
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion
    }
}