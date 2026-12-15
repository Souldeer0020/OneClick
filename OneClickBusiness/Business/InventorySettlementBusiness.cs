using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using System.Globalization;
using OneClickBusiness.VM;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System;
using OneClickBusiness.Helpers;

namespace OneClickBusiness.Business
{
    public class InventorySettlementBusiness : BaseService
    {
        SessionBusiness sessionBusiness;
        StockPermissionInfoBusiness infoBusiness;
        StockPermissionBusiness stockPermissionBusiness;
        Functions f;
        List<ServerChangeDTO> serverChangesToSend = new List<ServerChangeDTO>();

        public InventorySettlementBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.db);
            sessionBusiness = new SessionBusiness(uow);
            infoBusiness = new StockPermissionInfoBusiness(uow);
            stockPermissionBusiness = new StockPermissionBusiness(uow);
        }

        public async Task<PagedResponse<InventorySettlementVM>> GetInventorySettlement(PaginationDTO dto, InventorySettlementSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new InventorySettlementSM();

            var culture = new CultureInfo("ar-EG");

            var query = Db.tbl_Inventory_adjustment
                .Where(u => u.IsDeleted != true && u.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                int number;
                bool isNumber = int.TryParse(search, out number);

                query = query.Where(p =>
                    p.tbl_stores.store_name.Contains(search) ||
                    (isNumber && p.number == number)
                );
            }

            if (!string.IsNullOrEmpty(sm.CashierId))
                query = query.Where(x => x.user_id == sm.CashierId);

            if (!string.IsNullOrEmpty(sm.StoreId))
                query = query.Where(x => x.storeId == sm.StoreId);

            if (sm.BranchId != null)
                query = query.Where(x => x.tbl_stores.branch_id == sm.BranchId);

            if (sm.FromDate.HasValue)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                query = query.Where(op => op.date >= sm.FromDate.Value);
            }
            if (sm.ToDate.HasValue)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                query = query.Where(op => op.date <= sm.ToDate.Value);
            }

            var totalCounts = await query.CountAsync();

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("number", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("StoreName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_stores.store_name)
                        : query.OrderByDescending(p => p.tbl_stores.store_name);
                }
                else if (sortingDto.ColumnName.Equals("Date", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("date", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("UserName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_users.user_name)
                        : query.OrderByDescending(p => p.tbl_users.user_name);
                }
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_stores.tbl_branches.branch_name)
                        : query.OrderByDescending(p => p.tbl_stores.tbl_branches.branch_name);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.number);
            }

            var rawData = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(p => new
                {
                    p.Id,
                    p.number,
                    p.ExternalNumber,
                    p.date,
                    p.branchManager,
                    p.storeManager,
                    p.firstWittness,
                    p.secondWitness,
                    p.storeId,
                    StoreName = p.tbl_stores.store_name,
                    UserName = p.tbl_users.user_name,
                    BranchName = p.tbl_stores.tbl_branches.branch_name,
                    Details = p.tbl_inventory_details.Where(d => d.SysK == SysK && d.IsDeleted != true).Select(d => new
                    {
                        d.ProductId,
                        d.row_number,
                        ProductName = d.tbl_product != null ? d.tbl_product.Name : d.tbl_component.Name,
                        Barcode = d.tbl_product != null ? d.tbl_product.Barcode : d.tbl_component.Barcode,
                        d.current_balance,
                        d.real_balance,
                        d.increase,
                        d.decrease,
                        Type = d.tbl_product != null ? "صنف" : "خامة"
                    }).ToList()
                })
                .ToListAsync();

            var data = rawData.Select(p => new InventorySettlementVM
            {
                Id = p.Id,
                No = p.number,
                ExternalNumber = p.ExternalNumber,
                StoreId = p.storeId,
                StoreName = p.StoreName,
                BranchName = p.BranchName,
                Date = p.date.ToString("dd/MM/yyyy", culture),
                Time = p.date.ToString("hh:mm tt", culture),
                BranchManager = p.branchManager,
                StoreManager = p.storeManager,
                FirstWittness = p.firstWittness,
                SecondWitness = p.secondWitness,
                UserName = p.UserName,
                Details = p.Details.Select(d => new InventoryDetailsVM
                {
                    No = d.row_number,
                    ProductId = d.ProductId,
                    ProductName = d.ProductName,
                    Barcode = d.Barcode,
                    CurrentBalance = d.current_balance,
                    RealBalance = d.real_balance,
                    Increase = d.increase,
                    Decrease = d.decrease,
                    Type = d.Type
                }).ToList()
            }).ToList();

            return PagedResponse<InventorySettlementVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<InventorySettlementVM> GetInventoryByIdAsync(string id)
        {
            var target = await Db.tbl_Inventory_adjustment
                 .Where(x => x.Id == id && x.IsDeleted != true && x.SysK == SysK)
                 .Select(p => new InventorySettlementVM
                 {
                     Id = p.Id,
                     No = p.number,
                     ExternalNumber=p.ExternalNumber,
                     Date = p.date.ToString(),
                     BranchManager = p.branchManager,
                     StoreManager = p.storeManager,
                     FirstWittness = p.firstWittness,
                     SecondWitness = p.secondWitness,
                     StoreName = p.tbl_stores.store_name,
                     StoreId = p.storeId,
                     Details = p.tbl_inventory_details.Where(d => d.IsDeleted != true && d.SysK == SysK).Select(d => new InventoryDetailsVM
                     {

                         No = d.row_number,
                         ProductId = d.ProductId,
                         ComponentId = d.ComponentId,
                         ProductName = d.tbl_product != null ? d.tbl_product.Name : (d.tbl_component != null ? d.tbl_component.Name : ""),
                         Barcode = d.tbl_product != null ? d.tbl_product.Barcode : (d.tbl_component != null ? d.tbl_component.Barcode : ""),
                         RealBalance = d.real_balance,
                         CurrentBalance = d.current_balance,
                         Increase = d.increase,
                         Decrease = d.decrease,
                         Type = d.tbl_product != null ? "صنف" : "خامة"
                     }).ToList()
                 }).FirstOrDefaultAsync();

            return target;
        }

        public async Task<InventorySettlementVM> GetInventoryByNoAsync(int inventoryNo)
        {
            var target = await Db.tbl_Inventory_adjustment
                 .Where(x => x.number == inventoryNo && x.IsDeleted != true && x.SysK == SysK)
                 .Select(p => new InventorySettlementVM
                 {
                     Id = p.Id,
                     No = p.number,
                     ExternalNumber= p.ExternalNumber,
                     Date = p.date.ToString(),
                     BranchManager = p.branchManager,
                     StoreManager = p.storeManager,
                     FirstWittness = p.firstWittness,
                     SecondWitness = p.secondWitness,
                     StoreName = p.tbl_stores.store_name,
                     StoreId = p.storeId,
                     Details = p.tbl_inventory_details.Where(d => d.IsDeleted != true && d.SysK == SysK).Select(d => new InventoryDetailsVM
                     {
                         No = d.row_number,
                         ProductId = d.ProductId,
                         ComponentId = d.ComponentId,
                         ProductName = d.tbl_product != null ? d.tbl_product.Name : (d.tbl_component != null ? d.tbl_component.Name : ""),
                         Barcode = d.tbl_product != null ? d.tbl_product.Barcode : (d.tbl_component != null ? d.tbl_component.Barcode : ""),
                         RealBalance = d.real_balance,
                         CurrentBalance = d.current_balance,
                         Increase = d.increase,
                         Decrease = d.decrease,
                         Type = d.tbl_product != null ? "صنف" : "خامة"
                     }).ToList()
                 }).FirstOrDefaultAsync();

            return target;
        }

        public async Task<int> GetNoAsync()
        {
            return (await Db.tbl_Inventory_adjustment
                            .Where(x => x.SysK == SysK)
                            .Select(x => (int?)x.number)
                            .MaxAsync() ?? 0) + 1;
        }

        public async Task<bool> DeleteAsync(string id)
        {

            var obj = await Db.tbl_Inventory_adjustment.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);
            if (obj == null)
                throw new NotFoundException(Messages.ItemNotFound);

            using (var transaction = Db.Database.BeginTransaction()) // 🌟 Transaction داخل القوسين
            {
                try
                {
                    obj.IsDeleted = true;
                    obj.LastActionUserId = UserId;
                    obj.LastModifiedDate = DateTime.Now;

                    serverChangesToSend.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_Inventory_adjustment",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    var details = await Db.tbl_inventory_details
                        .Where(p => p.inventory_Id == id && p.IsDeleted != true && p.SysK == SysK).ToListAsync();
                    foreach (var item in details)
                    {
                        item.IsDeleted = true;
                        item.LastActionUserId = UserId;
                        item.LastModifiedDate = DateTime.Now;

                        serverChangesToSend.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_inventory_details",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", item.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    var permInfos = await Db.tbl_stock_permissions_info
                        .Where(p => p.tbl_stock_permissions.ConstraintRowId == id && p.IsDeleted != true && p.SysK == SysK).ToListAsync();
                    foreach (var info in permInfos)
                    {
                        info.IsDeleted = true;
                        info.LastActionUserId = UserId;
                        info.LastModifiedDate = DateTime.Now;

                        serverChangesToSend.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_stock_permissions_info",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", info.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    var permissions = await Db.tbl_stock_permissions
                        .Where(p => p.ConstraintRowId == id && p.IsDeleted != true && p.SysK == SysK).ToListAsync();
                    foreach (var perm in permissions)
                    {
                        perm.IsDeleted = true;
                        perm.LastActionUserId = UserId;
                        perm.LastModifiedDate = DateTime.Now;

                        serverChangesToSend.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", perm.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    int saved = await Db.SaveChangesAsync();
                    transaction.Commit();

                    if (saved > 0)
                    {
                        // ===== Insert Log =====
                        f.InsertIntoLog(
                            "tbl_Inventory_adjustment",
                            "سجل ادارة الجرد",
                            "حذف",
                            $"حذف بيان الجرد",
                            null,
                            null,
                            obj.Id,
                            UserId,
                            null,
                            SysK
                        );

                        foreach (var sc in serverChangesToSend)
                            ServerChanges.SaveServerChanges(sc);

                        return true;
                    }
                    return false;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }

            }


        }
        
        public ReportDTO GetInventorySettlementReport(
        int? fromNo,
        int? toNo,
        DateTime? fromDate,
        DateTime? toDate,
        string branchId,
        string storeId,
        int langIndex)
        {
            string where = $"And dbo.tbl_Inventory_adjustment.SysK ='{SysK}' And tbl_stores.branch_id = {branchId}";

            if (fromNo != null)
                where = where + $" and  tbl_Inventory_adjustment.number >= {fromNo.Value} ";

            if (toNo != null)
                where = where + $" and  tbl_Inventory_adjustment.number <= {toNo.Value} ";

            if (fromDate != null)
            {
                fromDate = DateFilterHelper.NormalizeFrom(fromDate);
                where = where + $" and tbl_Inventory_adjustment.Date >= '{fromDate.Value.ToString("yyyy/MM/dd")}' ";
            }
           
            if (toDate != null)
            {
                toDate = DateFilterHelper.NormalizeTo(toDate);
                where = where + $" and tbl_Inventory_adjustment.Date <= '{toDate.Value.ToString("yyyy/MM/dd")}'";
            }
          
            if (!string.IsNullOrEmpty(storeId))
                where = where + $" and  tbl_stores.Id = N'{storeId}' ";

            string sqlCulture = langIndex == 1 ? "en-US" : "ar-EG";

            string query = $@"SELECT 
                                tbl_Inventory_adjustment.number,
                                FORMAT(tbl_Inventory_adjustment.date,'yyyy/MM/dd hh:mm tt', '{sqlCulture}')  AS [date],
                                tbl_Inventory_adjustment.storeManager,
                                tbl_Inventory_adjustment.branchManager,
                                tbl_Inventory_adjustment.firstWittness, 
                                tbl_Inventory_adjustment.secondWitness,
                                tbl_Inventory_adjustment.user_id,
                                FORMAT(tbl_Inventory_adjustment.realDate, 'yyyy/MM/dd hh:mm tt', '{sqlCulture}') AS [realDate],
                                tbl_Inventory_adjustment.ExternalNumber,
                                tbl_Inventory_adjustment.storeId,
                                tbl_stores.store_name, 
                                tbl_users.user_name

                         FROM   tbl_Inventory_adjustment 

                         INNER JOIN tbl_stores ON tbl_Inventory_adjustment.storeId = tbl_stores.Id AND tbl_Inventory_adjustment.SysK = tbl_stores.SysK AND ISNULL(tbl_stores.IsDeleted,0) <> 1
                         INNER JOIN tbl_users ON tbl_Inventory_adjustment.user_id = tbl_users.Id AND tbl_Inventory_adjustment.SysK = tbl_users.SysK AND ISNULL(tbl_users.IsDeleted,0) <> 1
                         WHERE  1 = 1 {where} And ISNULL(tbl_Inventory_adjustment.IsDeleted, 0) <> 1  ORDER BY number";

            string reportName = "InventoryAdjustment_AR.rpt";
            string reportTitle = "تقرير الجرد العام";

            if (langIndex == 1)
            {
                reportName = "InventoryAdjustment_EN.rpt";
                reportTitle = "General Inventory Report";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
            };
        }
     
        public ReportDTO GetInventorySettlementComponentReport(
        string categoryId,
        int branchId,
        string storeId,
        int langIndex)
        {
            string where = $"And c.SysK ='{SysK}'";

            var branchName = Db.tbl_branches.FirstOrDefault(p => p.Id == branchId && p.IsDeleted != true && p.SysK == SysK).branch_name;

            string storeName = "كل مخازن الفرع";

            if (!string.IsNullOrEmpty(categoryId))
                where = where + $" AND (c.CategoryId = N'{categoryId}') ";

            if (!string.IsNullOrEmpty(storeId))
            {
                storeName = Db.tbl_stores.FirstOrDefault(p => p.Id == storeId && p.IsDeleted != true && p.SysK == SysK).store_name;
            }

            string query = $@";WITH OpenBalanceCTE AS (
                                SELECT 
                                    ComponentId, 
                                    SUM(Quantity) AS OpenQty
                                FROM tbl_stock_open_balance
                                WHERE SysK = '{SysK}' AND ISNULL(IsDeleted,0) <> 1 AND (NULLIF('{storeId}', '') IS NULL OR StoreId = '{storeId}')
                                GROUP BY ComponentId
                            ),StockMovementCTE AS (
                                SELECT 
                                    spi.component_Id,
                                    SUM(CASE WHEN ( NULLIF('{storeId}', '') IS NULL OR sp.store_id = '{storeId}') THEN spi.stock_in ELSE 0 END) AS TotalIn,
                                    SUM(CASE WHEN ( NULLIF('{storeId}', '') IS NULL OR sp.store_id = '{storeId}') THEN spi.stock_out ELSE 0 END) AS TotalOut
                                FROM tbl_stock_permissions_info spi
                                INNER JOIN tbl_stock_permissions sp 
                                    ON sp.Id = spi.stock_permission_id 
                                   AND sp.SysK = spi.SysK
                                   AND ISNULL(sp.IsDeleted,0) <> 1
                                WHERE spi.SysK = '{SysK}' 
                                  AND ISNULL(spi.IsDeleted,0) <> 1
                                GROUP BY spi.component_Id
                            )
                         SELECT c.Id, c.Name, c.IsDeleted, c.Barcode, c.No, u.Name AS Expr1, c.UnitId, c.Price,
                         ROUND((ISNULL(ob.OpenQty, 0) + ISNULL(sm.TotalIn, 0) - ISNULL(sm.TotalOut, 0)) / NULLIF(u.QuantityFromParent, 0),3) AS OpenBalance
                         FROM tbl_component AS c
                         LEFT JOIN tbl_units AS u ON c.UnitId = u.Id AND u.SysK = c.SysK AND ISNULL(u.IsDeleted,0) <> 1
                         LEFT JOIN OpenBalanceCTE ob ON ob.ComponentId = c.Id
                         LEFT JOIN StockMovementCTE sm ON sm.component_Id = c.Id
                         WHERE (ISNULL(c.IsDeleted,0) <> 1)  {where}";

            string reportName = "";
            string reportTitle = "";

            var parameters = new Dictionary<string, object>
            {
                { "BranchName", branchName },
                { "StoreName", storeName },
            };

            if (langIndex == 1)
            {
                reportName = "InventoryComponent_EN.rpt";
                reportTitle = "Component Inventory Count Form";
            }
            else
            {
                reportName = "InventoryComponent_AR.rpt";
                reportTitle = "استمارة جرد الخامات";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = parameters
            };
        }
      
        public ReportDTO GetInventorySettlementItemReport(
        string categoryId,
        int branchId,
        string storeId,
        int langIndex)
        {
            string where = $"And p.SysK ='{SysK}'";

            var branchName = Db.tbl_branches.FirstOrDefault(p => p.Id == branchId && p.IsDeleted != true && p.SysK == SysK).branch_name;

            string storeName = "كل مخازن الفرع";

            if (!string.IsNullOrEmpty(categoryId))
                where = where + $" AND (p.Category_Id = N'{categoryId}') ";

            if (!string.IsNullOrEmpty(storeId))
                storeName = Db.tbl_stores.FirstOrDefault(p => p.Id == storeId && p.IsDeleted != true && p.SysK == SysK).store_name;
            
            string query = $@";WITH OpenBalanceCTE AS (
                                SELECT 
                                    ProductId, 
                                    SUM(Quantity) AS OpenQty
                                FROM tbl_stock_open_balance
                                WHERE SysK = '{SysK}' AND ISNULL(IsDeleted,0) <> 1 AND (NULLIF('{storeId}', '') IS NULL OR StoreId = '{storeId}')
                                GROUP BY ProductId
                            ),StockMovementCTE AS (
                                SELECT 
                                    spi.ItemId,
                                    SUM(CASE WHEN ( NULLIF('{storeId}', '') IS NULL OR sp.store_id = '{storeId}') THEN spi.stock_in ELSE 0 END) AS TotalIn,
                                    SUM(CASE WHEN ( NULLIF('{storeId}', '') IS NULL OR sp.store_id = '{storeId}') THEN spi.stock_out ELSE 0 END) AS TotalOut
                                FROM tbl_stock_permissions_info spi
                                INNER JOIN tbl_stock_permissions sp 
                                    ON sp.Id = spi.stock_permission_id 
                                   AND sp.SysK = spi.SysK
                                   AND ISNULL(sp.IsDeleted,0) <> 1
                                WHERE spi.SysK = '{SysK}' 
                                  AND ISNULL(spi.IsDeleted,0) <> 1
                                GROUP BY spi.ItemId
                            )
                        SELECT p.Id, p.Name, p.PriceList, p.Barcode, p.No, c.category_name, u.Name AS UnitName,
                        ROUND((ISNULL(ob.OpenQty, 0) + ISNULL(sm.TotalIn, 0) - ISNULL(sm.TotalOut, 0)) / NULLIF(u.QuantityFromParent, 0),3) AS Balance
                        FROM tbl_product AS p INNER JOIN
                        tbl_categories As c ON p.Category_Id = c.Id And p.SysK = c.SysK AND ISNULL(c.IsDeleted,0) <> 1
                        LEFT JOIN tbl_units AS u ON p.UnitId = u.Id AND u.SysK = p.SysK AND ISNULL(u.IsDeleted,0) <> 1
                        LEFT JOIN OpenBalanceCTE ob ON ob.ProductId = p.Id
                        LEFT JOIN StockMovementCTE sm ON sm.ItemId = p.Id
                        WHERE ISNULL(p.Deleted,0) <> 1 AND ISNULL(p.IsDeleted,0) <> 1  AND p.StockTypeIndex = 0  {where}";

            string reportName = "";
            string reportTitle = "";

            var parameters = new Dictionary<string, object>
            {
                { "BranchName", branchName },
                { "StoreName", storeName },
            };

            if (langIndex == 1)
            {
                reportName = "Inventory_EN.rpt";
                reportTitle = "Product Inventory Count Form";
            }
            else
            {
                reportName = "Inventory_AR.rpt";
                reportTitle = "استمارة جرد الأصناف";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = parameters
            };
        }


    }

}