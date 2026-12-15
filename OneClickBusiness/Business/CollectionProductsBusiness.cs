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
using OneClickBusiness.Common;

namespace OneClickBusiness.Business
{
    public class CollectionProductsBusiness : BaseService
    {
        Functions f;

        public CollectionProductsBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<CollectionProductsVM, CollectionProductsSummary>> GetCollectionSaleProducts(
        PaginationDTO dto,
        CollectionSaleProductsSM sm,
        SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new CollectionSaleProductsSM();

            var Data = GetItemsSoldQuantityAdo(sm.BranchId, sm.SessionId, sm.CategoryId, sm.BillType, sm.FromDate, sm.ToDate, dto.Search, sm.MenuId, sm.SessionDate, sm.CaptainId, sm.StoreId);
            object sumQuantity = Data.Compute("Sum(totalQ)", string.Empty);
            object sumObject = Data.Compute("Sum(totalP)", string.Empty);
            object sumDiscount = Data.Compute("Sum(DiscountValue)", string.Empty);
            object sumCost = Data.Compute("Sum(TotalCost)", string.Empty);
            var locale = await Db.tbl_branches.Where(b => b.Id == BranchId && b.SysK == SysK && b.IsDeleted != true).Select(x => x.Locale).FirstOrDefaultAsync();

            List<CollectionProductsVM> list = new List<CollectionProductsVM>();
            foreach (DataRow item in Data.Rows)
            {
                CollectionProductsVM li = new CollectionProductsVM()
                {
                    No = item["No"] != DBNull.Value ? Convert.ToInt32(item["No"]) : 0,
                    Barcode = item["Barcode"]?.ToString(),
                    Name = item["Name"]?.ToString(),
                    CategoryName = item["category_name"]?.ToString() == Messages.Item ? "صنف" : Messages.Item,
                    ProductUnitName = item["ProductUnitName"]?.ToString(),
                    PriceList = item["PriceList"] != DBNull.Value ? Convert.ToDecimal(item["PriceList"]) : 0,
                    AvgPrice = item["avgPrice"] != DBNull.Value ? Convert.ToDouble(item["avgPrice"]) : 0,
                    Quantity = item["totalQ"] != DBNull.Value ? Convert.ToDecimal(item["totalQ"]) : 0,
                    TotalPBeforeDis = item["totalPBeforeDis"] != DBNull.Value ? Convert.ToDecimal(item["totalPBeforeDis"]) : 0,
                    DiscountValue = item["DiscountValue"] != DBNull.Value ? Convert.ToDecimal(item["DiscountValue"]) : 0,
                    TotalPrice = item["totalP"] != DBNull.Value ? Convert.ToDecimal(item["totalP"]) : 0,
                    TotalCost = item["TotalCost"] != DBNull.Value ? Convert.ToDecimal(item["TotalCost"]) : 0,
                    Type = Helper.GetOrderTypeByLocale(item["type"]?.ToString() ?? string.Empty, locale)
                };
                list.Add(li);
            }

            var totalCounts = list.Count;
            var queryableList = list.AsQueryable();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                queryableList = queryableList.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                queryableList = queryableList.OrderByDescending(x => x.No);
            }

            var data = queryableList
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList();

            var inTotal = sumObject == DBNull.Value ? "0.00" : Convert.ToDouble(sumObject).ToString("0.00");
            var totalQ = sumQuantity == DBNull.Value ? "0.00" : Convert.ToDouble(sumQuantity).ToString("0.00");
            var cost = sumCost == DBNull.Value ? "0.00" : Convert.ToDouble(sumCost).ToString("0.00");
            var totalDiscount = sumDiscount == DBNull.Value ? "0.00" : Convert.ToDouble(sumDiscount).ToString("0.00");
            var profit = ((sumObject == DBNull.Value ? 0 : Convert.ToDecimal(sumObject)) - (sumCost == DBNull.Value ? 0 : Convert.ToDecimal(sumCost))).ToString("G29");

            var summary = new CollectionProductsSummary
            {
                InTotal = inTotal,
                TotalQ = totalQ,
                Cost = cost,
                TotalDiscount = totalDiscount,
                Profit = profit
            };

            return PagedResponse<CollectionProductsVM, CollectionProductsSummary>.Create(data, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public DataTable GetItemsSoldQuantityAdo(
       int? BranchId = null,
       string SessionId = null,
       string CategoryId = null,
       string type = null,
       DateTime? dateFrom = null,
       DateTime? dateTo = null,
       string search = null,
       int? menuId = null,
       DateTime? sessionDate = null,
       string SalaCaptainId = null,
       string StoreId = null)
        {
            string query = @"
        SELECT  
            No, 
            Barcode, 
            Name, 
            category_name,
            ProductUnitName, 
            PriceList,
            CASE WHEN totalQ = 0 THEN 0 ELSE ROUND((totalPBeforeDis / totalQ), 2) END AS avgPrice, 
            totalQ, 
            totalPBeforeDis,
            DiscountValue, 
            totalP, 
            TotalCost, 
            type
        FROM
        (
            SELECT
                No,
                Barcode,
                Name,
                category_name,
                CONVERT(decimal(18,2), MAX(PriceList)) AS PriceList,
                CONVERT(decimal(18,2), SUM(Quantity * QuantityFromParentForSoldUnit) / 
                    NULLIF(MAX(QuantityFromParentForProductUnit), 0)) AS totalQ,
                CONVERT(decimal(18,2), SUM(TotalPrice)) AS totalP,
                ProductUnitName,
                SUM(DiscountValue) AS DiscountValue,
                CONVERT(decimal(18,2), SUM(TotalPrice + DiscountValue)) AS totalPBeforeDis,
                CONVERT(decimal(18,2), SUM(TotalCost)) AS TotalCost,
                MAX(type) AS type
            FROM View_SoldItems
            WHERE 1=1 AND (SysK = @SysK)";

            var parameters = new List<SqlParameter>();
            parameters.Add(new SqlParameter("@SysK", SysK));

            if (SessionId != null)
            {
                query += " AND Session_Id = @SessionId";
                parameters.Add(new SqlParameter("@SessionId", SessionId));
            }

            if (CategoryId != null)
            {
                query += " AND Category_Id = @CategoryId";
                parameters.Add(new SqlParameter("@CategoryId", CategoryId));
            }

            if (SalaCaptainId != null)
            {
                query += " AND SalaCaptinId = @SalaCaptainId";
                parameters.Add(new SqlParameter("@SalaCaptainId", SalaCaptainId));
            }

            if (menuId != null)
            {
                query += " AND MenuId = @MenuId";
                parameters.Add(new SqlParameter("@MenuId", menuId));
            }

            if (dateFrom != null)
            {
                dateFrom = DateFilterHelper.NormalizeFrom(dateFrom);
                query += " AND Date >= @dateFrom";
                parameters.Add(new SqlParameter("@dateFrom", dateFrom.Value));
            }

            if (dateTo != null)
            {
                dateTo = DateFilterHelper.NormalizeTo(dateTo);

                query += " AND Date < @dateTo";
                parameters.Add(new SqlParameter("@dateTo", dateTo.Value));
            }

            if (sessionDate.HasValue)
            {
                query += " AND StartSession >= @sessionDate AND StartSession < @sessionDateNext";
                parameters.Add(new SqlParameter("@sessionDate", sessionDate.Value.Date));
                parameters.Add(new SqlParameter("@sessionDateNext", sessionDate.Value.Date.AddDays(1)));
            }

            if (type != null)
            {
                query += " AND type = @type";
                parameters.Add(new SqlParameter("@type", type));
            }

            if (BranchId != null)
            {
                query += " AND BranchId = @BranchId";
                parameters.Add(new SqlParameter("@BranchId", BranchId));
            }

            if (StoreId != null)
            {
                query += " AND StoreId = @StoreId";
                parameters.Add(new SqlParameter("@StoreId", StoreId));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query += @" AND (
                    Name LIKE @search
                    OR Barcode LIKE @search
                  )";
                parameters.Add(new SqlParameter("@search", $"%{search}%"));
            }

            // ✅✅✅ شلت PriceList و type من الـ GROUP BY ✅✅✅
            query += @"
            GROUP BY No, Barcode, Name, category_name, ProductUnitName
        ) x
        WHERE totalQ <> 0
        ORDER BY totalQ DESC";

            return f.GetDataTable(query, parameters);
        }

        public async Task<PagedResponse<CollectionPurchaseProductsVM, CollectionProductsSummary>> GetCollectionPurchaseProducts(
        PaginationDTO dto,
        CollectionPurchaseProductsSM sm,
        SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new CollectionPurchaseProductsSM();

            var Data = GetItemsPurchaseQuantityAdo(sm.BranchId, sm.SessionId, sm.CategoryId, sm.FromDate, sm.ToDate, dto.Search, sm.MenuId, sm.SessionDate);
            object sumQuantity = Data.Compute("Sum(totalQ)", string.Empty);
            object sumObject = Data.Compute("Sum(totalP)", string.Empty);
            object sumDiscount = Data.Compute("Sum(DiscountValue)", string.Empty);

            List<CollectionPurchaseProductsVM> list = new List<CollectionPurchaseProductsVM>();
            foreach (DataRow item in Data.Rows)
            {
                CollectionPurchaseProductsVM li = new CollectionPurchaseProductsVM()
                {
                    No = item["No"] == DBNull.Value ? (int?)null : Convert.ToInt32(item["No"]),
                    Barcode = item["Barcode"] == DBNull.Value ? null : item["Barcode"].ToString(),
                    ProductName = item["Name"] == DBNull.Value ? null : item["Name"].ToString(),
                    CategoryName = item["category_name"] == DBNull.Value ? null : item["category_name"].ToString(),
                    PurchasePrice = item["PurchasePrice"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(item["PurchasePrice"]),
                    TotalQ = item["totalQ"] == DBNull.Value ? (float?)null : Convert.ToSingle(item["totalQ"]),
                    TotalP = item["totalP"] == DBNull.Value ? (float?)null : Convert.ToSingle(item["totalP"]),
                    AvgPrice = item["avgPrice"] == DBNull.Value ? (double?)null : Convert.ToDouble(item["avgPrice"]),
                    DiscountValue = item["DiscountValue"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(item["DiscountValue"]),
                    UnitName = item["ProductUnitName"] == DBNull.Value ? null : item["ProductUnitName"].ToString(),
                };
                list.Add(li);
            }

            var totalCounts = list.Count;
            var queryableList = list.AsQueryable();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                queryableList = queryableList.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                queryableList = queryableList.OrderBy(x => x.No);
            }

            var data = queryableList
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList();

            var inTotal = sumObject == DBNull.Value ? "0.00" : Convert.ToDouble(sumObject).ToString("0.00");
            var totalQ = sumQuantity == DBNull.Value ? "0.00" : Convert.ToDouble(sumQuantity).ToString("0.00");
            var totalDiscount = sumDiscount == DBNull.Value ? "0.00" : Convert.ToDouble(sumDiscount).ToString("0.00");

            var summary = new CollectionProductsSummary
            {
                InTotal = inTotal,
                TotalQ = totalQ,
                TotalDiscount = totalDiscount,
            };

            return PagedResponse<CollectionPurchaseProductsVM, CollectionProductsSummary>.Create(data, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public DataTable GetItemsPurchaseQuantityAdo(
            int? BranchId = null,
            string SessionId = null,
            string CategoryId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            string search = null,
            int? menuId = null,
            DateTime? sessionDate = null,
            string StoreId = "")
        {
            string query = @"
                    SELECT  
                        No, Barcode, Name, category_name,
                        PurchasePrice,
                        CASE WHEN totalQ = 0 THEN 0 ELSE ROUND((totalP / totalQ), 2) END AS avgPrice,
                        totalQ, totalP, ProductUnitName, DiscountValue
                    FROM
                    (
                        SELECT        
                            No, 
                            Barcode, 
                            Name, 
                            category_name,
                            CONVERT(decimal(18,2), MAX(PurchasePrice)) AS PurchasePrice,
                            CONVERT(decimal(18,2), SUM(Quantity * QuantityFromParentForPurchaseUnit) / 
                                NULLIF(MAX(QuantityFromParentForProductUnit), 0)) AS totalQ,
                            CONVERT(decimal(18,2), SUM(TotalPrice)) AS totalP,
                            ProductUnitName,
                            SUM(DiscountValue) AS DiscountValue
                        FROM View_PurchaseItems   
                        WHERE (DeletedPurchaseBills <> 1 OR DeletedPurchaseBills IS NULL) 
                          AND SysK = @SysK";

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
                query += " AND Category_Id = @CategoryId ";
                parameters.Add(new SqlParameter("@CategoryId", CategoryId));
            }

            if (!string.IsNullOrWhiteSpace(StoreId))
            {
                query += " AND Store_Id = @StoreId ";
                parameters.Add(new SqlParameter("@StoreId", StoreId));
            }

            if (menuId != null)
            {
                query += " AND MenuId = @MenuId ";
                parameters.Add(new SqlParameter("@MenuId", menuId));
            }

            if (dateFrom != null)
            {
                dateFrom = DateFilterHelper.NormalizeFrom(dateFrom);

                query += " AND Date >= @DateFrom ";
                parameters.Add(new SqlParameter("@DateFrom", dateFrom));
            }

            if (dateTo != null)
            {
                dateTo = DateFilterHelper.NormalizeTo(dateTo);

                query += " AND Date < @DateTo ";
                parameters.Add(new SqlParameter("@DateTo", dateTo));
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

            if (!string.IsNullOrWhiteSpace(search))
            {
                query += @" AND (
                    Name LIKE @Search
                    OR Barcode LIKE @Search
                  ) ";
                parameters.Add(new SqlParameter("@Search", $"%{search}%"));
            }

            // ✅✅✅ شلت PurchasePrice من الـ GROUP BY ✅✅✅
            query += @"
            GROUP BY No, Barcode, Name, category_name, ProductUnitName
        ) x
        WHERE totalQ <> 0
        ORDER BY totalQ DESC";

            return f.GetDataTable(query, parameters);
        }

        public async Task RefreshSoldItemsCache()
        {
            string sql = @"
        IF OBJECT_ID('dbo.ViewSoldItemsCache', 'U') IS NULL
        BEGIN
            SELECT * INTO dbo.ViewSoldItemsCache
            FROM dbo.View_SoldItems;

            CREATE INDEX IX_SoldItemsCache_Date
            ON dbo.ViewSoldItemsCache(Date);
        END
        ELSE
        BEGIN
            TRUNCATE TABLE dbo.ViewSoldItemsCache;

            INSERT INTO dbo.ViewSoldItemsCache
            SELECT * FROM dbo.View_SoldItems;
        END";

            await Db.Database.ExecuteSqlCommandAsync(sql);
        }

        public SessionCollectionSummaryVM GetSessionCollectionSummary(string sessionId, string currentUserName)
        {
            if (string.IsNullOrEmpty(sessionId))
            {
                return new SessionCollectionSummaryVM
                {
                    CasherName = currentUserName
                };
            }

            var sess = Db.tbl_casher_sessions
                         .FirstOrDefault(p =>
                             p.Id == sessionId &&
                             p.SysK == SysK &&
                             p.IsDeleted != true);

            var salesQuery = Db.tbl_SaleBills
                         .Where(p =>
                             p.IsDeleted != true &&
                             p.IsDone == true &&
                             p.Session_Id == sessionId &&
                             p.SysK == SysK);
                         
            var sales = salesQuery.Where(p => p.is_refund != true);
            var refunds = salesQuery.Where(p => p.is_refund == true);

            return new SessionCollectionSummaryVM
            {
                CasherName = sess?.tbl_users?.user_name ?? "",
                TotalItems = sales.Sum(p => (decimal?)p.Total) ?? 0,
                ItemsCount = sales.Count(),
                TotalDis = sales.Sum(p => (decimal?)p.DiscountValue) ?? 0,
                TotalVat = sales.Sum(p => (decimal?)p.VatValue) ?? 0,
                TotalService = sales.Sum(p => (decimal?)p.Service) ?? 0,
                TotalDeliveryService = sales.Sum(p => (decimal?)p.ChargingCost) ?? 0,
                NetValue = sales.Sum(p => (decimal?)p.FinalValue) ?? 0,
                CashPaid = sales.Sum(p => (decimal?)p.CashPaid) ?? 0,
                VisaPaid = sales.Sum(p => (decimal?)p.VisaPaid) ?? 0,
                RefundCount = refunds.Count(),
                TotalRefundItems = refunds.Sum(p => (decimal?)p.FinalValue) ?? 0
            };
        }

        public ReportDTO GetPurchaseProductCollectionReport(CollectionPurchaseProductsSM SM)
        {
            Dictionary<string, object> pairs =
                new Dictionary<string, object>();

            DataTable data = GetItemsPurchaseQuantityAdo(
                             SM.BranchId,
                             SM.SessionId,
                             SM.CategoryId,
                             SM.FromDate,
                             SM.ToDate,
                             SM.Search ?? "",
                             SM.MenuId,
                             SM.SessionDate);

            pairs.Add("startDate", SM.FromDate.HasValue ? SM.FromDate.Value.ToString("yyyy/MM/dd") : "");
            pairs.Add("endDate", SM.ToDate.HasValue ? SM.ToDate.Value.ToString("yyyy/MM/dd") : "");


            string reportName = SM.LangIndex == 1 ? "PurchaseProductCollection_EN.rpt" : "PurchaseProductCollection.rpt";
            string reportTitle =SM.LangIndex == 1 ? "Product Collection" : "تجميع بالاصناف ";

            //string reportName = "PurchaseProductCollection.rpt";

            #region Small Paper

            if (SM.UseSmallPaper)
            {
                if (!string.IsNullOrEmpty(SM.SessionId))
                {
                    string sessionId = SM.SessionId;

                    var sess = Db.tbl_casher_sessions.FirstOrDefault(p =>
                                  p.Id == sessionId &&
                                  p.SysK == SysK &&
                                  p.IsDeleted != true);

                    var purchaseBills = Db.tbl_purchase_bills .Where(p => p.IsDeleted != true && p.Session_Id == sessionId && p.Is_Refund != true && p.SysK == SysK).ToList();
                    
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
                    var currentUser = Db.tbl_users.FirstOrDefault(p => p.Id == UserId && p.SysK == SysK && p.IsDeleted != true);

                    pairs.Add("CasherName", currentUser?.user_name ?? "");
                    pairs.Add("TotalItems", 0);
                    pairs.Add("ItemsCount", 0);
                    pairs.Add("TotalDis", 0);
                    pairs.Add("TotalVat", 0);
                    pairs.Add("TotalDeliveryService", 0);
                    pairs.Add("NetValue", 0);
                }

                reportName = "ProductCollectionPurchases_80mm.rpt";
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
    }
}