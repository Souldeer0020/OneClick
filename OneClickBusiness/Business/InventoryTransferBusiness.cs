using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickData.ModelsMenue;
using System.Threading.Tasks;
using System.Data.SqlClient;
using OneClickBusiness.Sync;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Globalization;
using OneClickData.Models;
using OneClickBusiness.VM;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System.Data;
using System;
using OneClickBusiness.Helpers;

namespace OneClickBusiness.Business
{
    public class InventoryTransferBusiness : BaseService
    {
        SessionBusiness sessionBusiness;
        StockPermissionInfoBusiness info;
        StockPermissionBusiness stockPermissionBusiness;
        Functions f;
        public InventoryTransferBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            sessionBusiness = new SessionBusiness(uow);
            info = new StockPermissionInfoBusiness(uow);
            stockPermissionBusiness = new StockPermissionBusiness(uow);
        }

        public async Task<PagedResponse<StockTransfersVM>> GetStoreTransfers(PaginationDTO dto, StoreTransferSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new StoreTransferSM();

            var culture = new CultureInfo("ar-EG");

            List<SqlParameter> baseParams = new List<SqlParameter>();
            string where = @" WHERE ISNULL(st.IsDeleted,0) <> 1 AND st.SysK = @SysK";
            baseParams.Add(new SqlParameter("@SysK", SysK));

            #region Filter

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                int no;
                int.TryParse(dto.Search, out no);

                where += @" AND (
            st.No = @No
            OR s1.store_name LIKE '%' + @Text + '%'
            OR s2.store_name LIKE '%' + @Text + '%'
            OR u.user_name LIKE '%' + @Text + '%'
        )";

                baseParams.Add(new SqlParameter("@No", no));
                baseParams.Add(new SqlParameter("@Text", dto.Search.Trim()));
            }

            if (sm.FromNum != null)
            {
                where += " AND st.No >= @FromNum";
                baseParams.Add(new SqlParameter("@FromNum", sm.FromNum));
            }

            if (sm.ToNum != null)
            {
                where += " AND st.No <= @ToNum";
                baseParams.Add(new SqlParameter("@ToNum", sm.ToNum));
            }

            if (sm.FromDate.HasValue)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                where += " AND st.Date_Time >= @FromDate";
                baseParams.Add(new SqlParameter("@FromDate", sm.FromDate));
            }

            if (sm.ToDate.HasValue)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                where += " AND st.Date_Time <= @ToDate";
                baseParams.Add(new SqlParameter("@ToDate", sm.ToDate));
            }

            if (!string.IsNullOrEmpty(sm.StoreFrom))
            {
                where += " AND st.store_from_id = @StoreFrom";
                baseParams.Add(new SqlParameter("@StoreFrom", sm.StoreFrom));
            }

            if (!string.IsNullOrEmpty(sm.StoreTo))
            {
                where += " AND st.store_to_id = @StoreTo";
                baseParams.Add(new SqlParameter("@StoreTo", sm.StoreTo));
            }

            if (sm.BranchId.HasValue)
            {
                where += @" AND (s1.branch_id = @BranchId OR s2.branch_id = @BranchId)";
                baseParams.Add(new SqlParameter("@BranchId", sm.BranchId.Value));
            }

            #endregion

            string countSql = @"
        SELECT COUNT(*)
        FROM tble_stock_transfers st
        LEFT JOIN tbl_stores s1 ON st.store_from_id = s1.Id AND s1.SysK = @SysK AND ISNULL(s1.IsDeleted,0) <> 1
        LEFT JOIN tbl_stores s2 ON st.store_to_id   = s2.Id AND s2.SysK = @SysK AND ISNULL(s2.IsDeleted,0) <> 1
        LEFT JOIN tbl_users u   ON st.user_id       = u.Id AND u.SysK  = @SysK AND ISNULL(u.IsDeleted,0) <> 1
        " + where;

            var countParams = baseParams.Select(p => new SqlParameter(p.ParameterName, p.Value)).ToArray();
            int totalCounts = await Db.Database.SqlQuery<int>(countSql, countParams).FirstOrDefaultAsync();

            dto.PageSize = dto.PageSize <= 0 ? 20 : dto.PageSize;
            int skip = (dto.Page - 1) * dto.PageSize;

            // 🌟 تطبيق الترتيب الديناميكي
            string orderBy = " ORDER BY st.No DESC ";
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                string dir = sortingDto.Dir ? "ASC" : "DESC";
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY st.No {dir} ";
                else if (sortingDto.ColumnName.Equals("TransferFrom", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY s1.store_name {dir} ";
                else if (sortingDto.ColumnName.Equals("TransferTo", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY s2.store_name {dir} ";
                else if (sortingDto.ColumnName.Equals("Date", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY st.Date_Time {dir} ";
                else if (sortingDto.ColumnName.Equals("SystemUser", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY u.user_name {dir} ";
            }

            string sql = $@"
        SELECT 
            st.Id,
            st.No,
            ISNULL(s1.store_name, N'فارغ') AS TransferFrom,
            ISNULL(s2.store_name, N'فارغ') AS TransferTo,
            st.store_from_manager AS ManagerFrom,
            st.store_to_manager AS ManagerTo,
            st.Date_Time As Date,
            u.user_name AS SystemUser
        FROM tble_stock_transfers st
        LEFT JOIN tbl_stores s1 ON st.store_from_id = s1.Id AND s1.SysK = st.SysK AND ISNULL(s1.IsDeleted,0) <> 1
        LEFT JOIN tbl_stores s2 ON st.store_to_id   = s2.Id AND s2.SysK = st.SysK AND ISNULL(s2.IsDeleted,0) <> 1
        LEFT JOIN tbl_users u   ON st.user_id       = u.Id AND u.SysK  = st.SysK AND ISNULL(u.IsDeleted,0) <> 1
        " + where + orderBy + " OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY";

            List<SqlParameter> pagedParams = new List<SqlParameter>(baseParams.Select(p => new SqlParameter(p.ParameterName, p.Value)));
            pagedParams.Add(new SqlParameter("@Skip", skip));
            pagedParams.Add(new SqlParameter("@Take", dto.PageSize));

            var result = await Db.Database.SqlQuery<StockTransfersVM>(sql, pagedParams.ToArray()).ToListAsync();

            return PagedResponse<StockTransfersVM>.Create(result, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<StockTransferDetailsVM> GetStockTransferByIdAsync(string transferId)
        {
            if (string.IsNullOrEmpty(transferId))
                throw new BadRequestException(Messages.TransferNumberInvalid);

            var transfer = await Db.tble_stock_transfers
                .Where(p => p.Id == transferId && p.IsDeleted != true && p.SysK == SysK)
                .Select(p => new
                {
                    p.Id,
                    p.No,
                    p.Date_Time,
                    p.store_from_id,
                    p.store_to_id,
                    StoreFromName = p.tbl_stores.store_name,
                    StoreToName = p.tbl_stores1.store_name,
                    ManagerFrom = p.store_from_manager,
                    ManagerTo = p.store_to_manager,
                    FromBranch = p.tbl_stores.branch_id,
                    ToBranchId = p.tbl_stores1.branch_id,
                    p.Notes
                })
                .FirstOrDefaultAsync();

            if (transfer == null)
                throw new NotFoundException(Messages.TransferOrderNotFound);

            var items = await Db.tbl_stock_permissions_info
                .Where(p =>
                        p.tbl_stock_permissions.ConstraintRowId == transferId &&
                        p.tbl_stock_permissions.ConstraintTypeId == 8 &&
                        p.tbl_stock_permissions.IsDeleted != true &&
                        p.tbl_stock_permissions.SysK == SysK &&
                        p.IsDeleted != true &&
                        p.SysK == SysK)
                .Select(x => new StockTransferItemDetailsVM
                {
                    ItemId = x.ItemId ?? x.component_Id,
                    ItemName = x.ItemId != null ? x.tbl_product.Name : x.tbl_component.Name,
                    Barcode = x.ItemId != null ? x.tbl_product.Barcode : x.tbl_component.Barcode,
                    UnitId = x.TrxUnitId ?? (x.ItemId != null ? x.tbl_product.UnitId : x.tbl_component.UnitId),
                    UnitName = x.tbl_units.Name,
                    UnitPrice = x.ItemId != null ? x.tbl_product.PriceList / (x.tbl_product.tbl_units.QuantityFromParent ?? 1m)
                    : (x.tbl_component.Price ?? 0m) /  (x.tbl_component.tbl_units.QuantityFromParent ?? 1m),
                    Quantity = x.stock_in,
                    ItemType = x.ItemId != null
                        ? "صنف"
                        : "خامة",
                    QuantityFromParent = x.tbl_units.QuantityFromParent.Value
                })
                .ToListAsync();

            decimal? total = 0;
            int productsCount = 0;
            int componentsCount = 0;

            //foreach (var item in items)
            //{
            //    item.TotalPrice =
            //        ((decimal?)item.Quantity / item.QuantityFromParent) * item.UnitPrice;

            //    total += item.TotalPrice;

            //    if (item.ItemType == "صنف")
            //        productsCount++;
            //    else
            //        componentsCount++;
            //}

            foreach (var item in items)
            {
                item.Quantity = item.Quantity / (double?)item.QuantityFromParent;

                item.TotalPrice = (decimal?)item.Quantity * item.QuantityFromParent  * item.UnitPrice;

                total += item.TotalPrice;

                if (item.ItemType == "صنف")
                    productsCount++;
                else
                    componentsCount++;
            }

            return new StockTransferDetailsVM
            {
                Id = transfer.Id,
                No = transfer.No,
                Date = transfer.Date_Time.Value,
                StoreFromId = transfer.store_from_id,
                StoreToId = transfer.store_to_id,
                FromBranchId = transfer.FromBranch,
                ToBranchId = transfer.ToBranchId,
                StoreFromName = transfer.StoreFromName,
                StoreToName = transfer.StoreToName,
                ManagerFrom = transfer.ManagerFrom,
                ManagerTo = transfer.ManagerTo,
                Notes = transfer.Notes,

                Items = items,
                Total = total,
                ProductsCount = productsCount,
                ComponentsCount = componentsCount
            };
        }

        public async Task<int> GetMaxNo()
        {
            return (await Db.tble_stock_transfers
                            .Where(x => x.SysK == SysK)
                            .Select(x => (int?)x.No)
                            .MaxAsync() ?? 0) + 1;
        }

        public async Task<bool> AddEditStockTransferAsync(string transferId, StockTransferDto dto)
        {
            if (dto == null)
                throw new BadRequestException(Messages.InventoryDataRequired);

            if (dto.StoreFromId == dto.StoreToId)
                throw new BadRequestException(Messages.TransferSameStoreNotAllowed);

            var sessionId = await sessionBusiness.GetCurrentSessionId();

            if (string.IsNullOrEmpty(sessionId))
                throw new BadRequestException(Messages.ShiftMustBeOpened);

            var serverChangesList = new List<ServerChangeDTO>();
            
            bool isEdit = !string.IsNullOrEmpty(transferId);
            tble_stock_transfers entity;
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    if (isEdit)
                    {
                        entity = await Db.tble_stock_transfers
                            .FirstOrDefaultAsync(p => p.Id == transferId && p.IsDeleted != true && p.SysK == SysK);

                        if (entity == null)
                            throw new NotFoundException(Messages.TransferOrderNotFound);

                        entity.LastActionUserId = UserId;
                        entity.LastModifiedDate = DateTime.Now;
                    }
                    else
                    {
                        var storeFromManager = await Db.tbl_stores
                            .Where(p => p.Id == dto.StoreFromId && p.SysK == SysK && p.IsDeleted != true)
                            .Select(p => p.store_resident)
                            .FirstOrDefaultAsync();

                        var storeToManager = await Db.tbl_stores
                            .Where(p => p.Id == dto.StoreToId && p.SysK == SysK && p.IsDeleted != true)
                            .Select(p => p.store_resident)
                            .FirstOrDefaultAsync();

                        int no = await GetMaxNo();

                        entity = new tble_stock_transfers
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = no,
                            branch_id = BranchId.Value,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            user_id = UserId,
                            IsDeleted = false,
                            SysK = SysK,
                            store_from_manager = storeFromManager,
                            store_to_manager = storeToManager
                        };

                        Db.tble_stock_transfers.Add(entity);
                    }

                    // ================= Mapping =================
                    entity.Date_Time = dto.Date;
                    entity.Notes = dto.Notes;
                    entity.store_from_id = dto.StoreFromId;
                    entity.store_to_id = dto.StoreToId;
                    // ===========================================

                    await Db.SaveChangesAsync();

                    // ================= Soft Delete Old Permissions =================
                    var permissionsInfo = await Db.tbl_stock_permissions_info
                        .Where(p =>
                               p.tbl_stock_permissions.ConstraintRowId == entity.Id &&
                               p.tbl_stock_permissions.IsDeleted != true &&
                               p.tbl_stock_permissions.SysK == SysK &&
                               p.IsDeleted != true &&
                               p.SysK == SysK)
                        .ToListAsync();

                    foreach (var item in permissionsInfo)
                    {
                        item.IsDeleted = true;
                        item.LastActionUserId = UserId;
                        item.LastModifiedDate = DateTime.Now;
                        serverChangesList.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_stock_permissions_info",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", item.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    var permissions = await Db.tbl_stock_permissions
                        .Where(p => p.ConstraintRowId == entity.Id &&
                                    p.IsDeleted != true &&
                                    p.SysK == SysK)
                        .ToListAsync();

                    foreach (var item in permissions)
                    {
                        item.IsDeleted = true;
                        item.LastActionUserId = UserId;
                        item.LastModifiedDate = DateTime.Now;
                        serverChangesList.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", item.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }
                    
                    // ================= Re-Generate Permissions =================
                    await AddStockPermissionsAsync(entity.Id, dto, sessionId, serverChangesList);

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // ================= Server Changes =================
                    serverChangesList.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        tableName = "tble_stock_transfers",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", entity.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // ================= Logs =================
                    f.InsertIntoLog(
                        "tble_stock_transfers",
                        "شاشة التحويلات المخزنية",
                        isEdit ? "تعديل" : "إضافة",
                        isEdit
                            ? $"تم تعديل أمر تحويل مخزني رقم {entity.No}"
                            : $"تم إضافة أمر تحويل مخزني رقم {entity.No}",
                        null,
                        null,
                        entity.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    foreach (var sc in serverChangesList)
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

        private async Task AddStockPermissionsAsync(string stockTransferId, StockTransferDto dto, string sessionId, List<ServerChangeDTO> serverChangesList)
        {
            if (dto.Items == null || !dto.Items.Any())
                throw new BadRequestException(Messages.TransferItemsRequired);

            var outPerm = stockPermissionBusiness.InsertStockPermission(
                ConstraintTypeId: 7,
                ConstraintId: stockTransferId,
                StoreID: dto.StoreFromId,
                IsIn: false,
                sessionId: sessionId,
                date: dto.Date,
                serverChangesList: serverChangesList
            );

            var inPerm = stockPermissionBusiness.InsertStockPermission(
                ConstraintTypeId: 8,
                ConstraintId: stockTransferId,
                StoreID: dto.StoreToId,
                IsIn: true,
                sessionId: sessionId,
                date: dto.Date,
                serverChangesList: serverChangesList
                );

            int no = 1;

            foreach (var item in dto.Items)
            {
                if (item.Quantity <= 0)
                    throw new BadRequestException(Messages.QuantityMustBeGreaterThanZero);

                //if (string.IsNullOrEmpty(item.ItemId))
                //    throw new BadRequestException(Messages.ItemOrComponentInvalid);

                // ========== صرف ==========
                await info.AddEditStockPermissionInfo(null,
                     new StockPermissionInfoDto
                     {
                         ItemId = item.Type == "صنف" ? item.ItemId : null,
                         ComponentId = item.Type == "خامة" ? item.ComponentId : null,
                         No = no,
                         InQuantity = 0,
                         OutQuantity = item.Quantity,
                         StockPermissionId = outPerm.Id,
                         TransactionId = null,
                         UnitId = item.UnitId
                     },
                     serverChangesList);

                // ========== استلام ==========
                await info.AddEditStockPermissionInfo(null,
                      new StockPermissionInfoDto
                      {
                          ItemId = item.Type == "صنف" ? item.ItemId : null,
                          ComponentId = item.Type == "خامة" ? item.ComponentId : null,
                          No = no,
                          InQuantity = item.Quantity,
                          OutQuantity = 0,
                          StockPermissionId = inPerm.Id,
                          TransactionId = null,
                          UnitId = item.UnitId
                      },
                      serverChangesList);

                no++;
            }
        }

        public async Task<bool> DeleteStockTransferAsync(string transferId)
        {
            if (string.IsNullOrEmpty(transferId))
                throw new BadRequestException(Messages.TransferNumberInvalid);

            var serverChangesList = new List<ServerChangeDTO>();

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    // ================= Permissions Info =================
                    var permInfos = await Db.tbl_stock_permissions_info
                .Where(p =>
                       p.tbl_stock_permissions.ConstraintRowId == transferId &&
                       p.tbl_stock_permissions.IsDeleted != true &&
                       p.tbl_stock_permissions.SysK == SysK &&
                       p.IsDeleted != true &&
                       p.SysK == SysK)
                .ToListAsync();

                    foreach (var info in permInfos)
                    {
                        info.IsDeleted = true;
                        info.LastActionUserId = UserId;
                        info.LastModifiedDate = DateTime.Now;

                        serverChangesList.Add(new ServerChangeDTO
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

                    // ================= Permissions =================
                    var permissions = await Db.tbl_stock_permissions
                        .Where(p =>
                            p.ConstraintRowId == transferId &&
                            p.IsDeleted != true &&
                            p.SysK == SysK)
                        .ToListAsync();

                    foreach (var perm in permissions)
                    {
                        perm.IsDeleted = true;
                        perm.LastActionUserId = UserId;
                        perm.LastModifiedDate = DateTime.Now;
                        serverChangesList.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", perm.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // ================= Stock Transfer =================
                    var transfer = await Db.tble_stock_transfers
                        .FirstOrDefaultAsync(p =>
                            p.Id == transferId &&
                            p.IsDeleted != true &&
                            p.SysK == SysK);

                    if (transfer == null)
                        throw new NotFoundException(Messages.TransferNumberInvalid);

                    transfer.IsDeleted = true;
                    transfer.LastActionUserId = UserId;
                    transfer.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // ================= Server Changes =================
                    serverChangesList.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tble_stock_transfers",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", transferId)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // ================= Log =================
                    f.InsertIntoLog(
                        "tble_stock_transfers",
                        "شاشة التحويلات المخزنية",
                        "حذف",
                        $"تم حذف أمر تحويل مخزني رقم {transfer.No}",
                        null,
                        null,
                        transfer.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    foreach (var sc in serverChangesList)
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
    }
}