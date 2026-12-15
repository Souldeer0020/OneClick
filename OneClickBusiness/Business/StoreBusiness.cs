using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data.SqlClient;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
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
    public class StoreBusiness : BaseService
    {
        public StoreBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        Functions f = new Functions();

        public async Task<List<StoreVM>> GetAllStores()
        {
            var stores = await Db.tbl_stores.Where(p => p.IsDeleted != true && p.SysK == SysK).OrderByDescending(x => x.CreatedDate).Select(x => new StoreVM
            {
                Id = x.Id,
                Name = x.store_name,
                BranchId = x.branch_id,
                BranchName = x.tbl_branches.branch_name,
                StoreResident = x.store_resident,
                Phone = x.store_phone,
                Address = x.store_address
            }).ToListAsync();
            return stores;
        }

        public async Task AddEditStoreAsync(StoreDTO dto, bool isEdit)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            tbl_stores store;
            string actionText;

            if (isEdit)
            {
                store = await Db.tbl_stores.FirstOrDefaultAsync(x => x.Id == dto.Id && x.SysK == SysK && x.IsDeleted != true);

                if (store == null)
                    throw new NotFoundException(Messages.StoreNotFound);

                store.store_name = dto.Name;
                store.store_address = dto.Address;
                store.store_phone = dto.Phone;
                store.store_resident = dto.StoreResident;
                store.branch_id = dto.branch_id;
                store.LastModifiedDate = DateTime.Now;
                store.LastActionUserId = UserId;

                actionText = "تعديل";
            }
            else
            {
                store = new tbl_stores
                {
                    Id = "b" + dto.branch_id + "-" + f.GenerateId(6),
                    store_name = dto.Name,
                    store_address = dto.Address,
                    store_phone = dto.Phone,
                    store_resident = dto.StoreResident,
                    branch_id = dto.branch_id,
                    CreatedDate = DateTime.Now,
                    CreatedUserId = UserId,
                    SysK = SysK
                };

                Db.tbl_stores.Add(store);
                actionText = "إضافة";
            }
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    await Db.SaveChangesAsync();

                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_stores",
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", store.Id.ToString())
                    },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    tr.Commit();

                    f.InsertIntoLog(
                        "tbl_stores",
                        "شاشة الأعدادات",
                        actionText,
                        isEdit
                            ? $"تم تعديل بيانات مخزن بإسم : {store.store_name}"
                            : $"تم إضافة مخزن جديد بإسم : {store.store_name}",
                        null,
                        null,
                        store.Id.ToString(),
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task DeleteStoreAsync(string storeId)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            var store = await Db.tbl_stores.SingleOrDefaultAsync(p => p.Id == storeId && p.SysK == SysK && p.IsDeleted != true);
            if (store == null)
                throw new NotFoundException(Messages.StoreNotFound);

            if (await Db.tbl_stock_permissions.AnyAsync(p => p.store_id == store.Id && p.SysK == SysK && p.IsDeleted != true))
                throw new ConflictException(Messages.StoreCannotDeleteHasTransactions);

            if (await Db.tbl_stock_open_balance.AnyAsync(p => p.StoreId == store.Id && p.SysK == SysK && p.IsDeleted != true))
                throw new ConflictException(Messages.StoreCannotDeleteHasOpeningBalance);
    
            var storesCount = await Db.tbl_stores
                .Where(s => s.SysK == SysK && s.IsDeleted != true)
                .Select(s => s.Id)
                .Take(2)
                .CountAsync();

            if (storesCount == 1)
                throw new BadRequestException(Messages.AtLeastOneStoreRequired);

            store.IsDeleted = true;
            store.LastActionUserId = UserId;
            store.LastModifiedDate = DateTime.Now;

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    await Db.SaveChangesAsync();

                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_stores",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", store.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    transaction.Commit();

                    f.InsertIntoLog(
                        "tbl_stores",
                        "شاشة الأعدادات",
                        "حذف",
                        $"حذف مخزن باسم : {store.store_name}",
                        null,
                        null,
                        store.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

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

        public async Task<bool> AddEditStockTransferAsync(StockTransferDto dto)
        {
            var serverChanges = new List<ServerChangeDTO>();
            var now = DateTime.Now;
            tble_stock_transfers tb;
            bool isNew = string.IsNullOrEmpty(dto.Id);

            try
            {
                using (var tr = Db.Database.BeginTransaction())
                {
                    // =========================
                    // Stock Transfer
                    // =========================
                    if (isNew)
                    {
                        tb = new tble_stock_transfers
                        {
                            Id = Guid.NewGuid().ToString(),
                            branch_id = BranchId ?? 1,
                            No = dto.No,
                            Date_Time = dto.Date,
                            Notes = dto.Notes,
                            store_from_id = dto.StoreFromId,
                            store_to_id = dto.StoreToId,
                            store_from_manager = Db.tbl_stores.FirstOrDefault(p => p.Id == dto.StoreFromId && p.SysK == SysK && p.IsDeleted != true)?.store_resident,
                            store_to_manager = Db.tbl_stores.FirstOrDefault(p => p.Id == dto.StoreToId && p.SysK == SysK && p.IsDeleted != true)?.store_resident,
                            user_id = UserId,
                            SysK = SysK,
                            CreatedDate = now,
                            CreatedUserId = UserId
                        };
                        Db.tble_stock_transfers.Add(tb);

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tble_stock_transfers",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", tb.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }
                    else
                    {
                        tb = await Db.tble_stock_transfers.FirstOrDefaultAsync(p => p.Id == dto.Id && p.SysK == SysK && p.IsDeleted != true);
                        if (tb == null)
                            throw new NotFoundException(Messages.TransferOrderNotFound);

                        tb.Date_Time = dto.Date;
                        tb.Notes = dto.Notes;
                        tb.store_from_id = dto.StoreFromId;
                        tb.store_from_manager = Db.tbl_stores.FirstOrDefault(p => p.Id == dto.StoreFromId && p.SysK == SysK && p.IsDeleted != true)?.store_resident;
                        tb.store_to_id = dto.StoreToId;
                        tb.store_to_manager = Db.tbl_stores.FirstOrDefault(p => p.Id == dto.StoreToId && p.SysK == SysK && p.IsDeleted != true)?.store_resident;
                        tb.LastActionUserId = UserId;
                        tb.LastModifiedDate = now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tble_stock_transfers",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", tb.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    await Db.SaveChangesAsync();

                    // =========================
                    // Stock Permissions
                    // =========================
                    // جلب كل الأذونات المتعلقة بالتحويل
                    var perms = Db.tbl_stock_permissions
                                  .Where(p => p.ConstraintRowId == tb.Id && p.IsDeleted != true && p.SysK == SysK)
                                  .ToList();

                    // ✨ إنشاء Out Permission إذا مش موجود
                    var outPerm = perms.FirstOrDefault(p => p.ConstraintTypeId == 7);
                    if (outPerm == null)
                    {
                        outPerm = new tbl_stock_permissions
                        {
                            Id = Guid.NewGuid().ToString(),
                            branch_id = Db.tbl_stores.FirstOrDefault(s => s.Id == dto.StoreFromId && s.SysK == SysK && s.IsDeleted != true)?.branch_id ?? BranchId ?? 1,
                            ConstraintTypeId = 7,
                            ConstraintRowId = tb.Id,
                            date = dto.Date,
                            No = Db.tbl_stock_permissions.Any(p => p.SysK == SysK) ? Db.tbl_stock_permissions.Where(p => p.SysK == SysK).Max(p => p.No) + 1 : 1,
                            store_id = dto.StoreFromId,
                            store_manager = Db.tbl_stores.FirstOrDefault(s => s.Id == dto.StoreFromId && s.SysK == SysK && s.IsDeleted != true)?.store_resident,
                            type = "اذن صرف",
                            SessionId = SessionId,
                            IsDeleted = false,
                            CreatedUserId = UserId,
                            CreatedDate = now,
                            SysK = SysK,
                        };

                        Db.tbl_stock_permissions.Add(outPerm);

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", outPerm.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    // ✨ إنشاء In Permission إذا مش موجود
                    var inPerm = perms.FirstOrDefault(p => p.ConstraintTypeId == 8);
                    if (inPerm == null)
                    {
                        inPerm = new tbl_stock_permissions
                        {
                            Id = Guid.NewGuid().ToString(),
                            branch_id = Db.tbl_stores.FirstOrDefault(s => s.Id == dto.StoreToId && s.SysK == SysK && s.IsDeleted != true)?.branch_id ?? BranchId ?? 1,
                            ConstraintTypeId = 8,
                            ConstraintRowId = tb.Id,
                            date = dto.Date,
                            No = (outPerm?.No ?? 0) + 1,
                            store_id = dto.StoreToId,
                            store_manager = Db.tbl_stores.FirstOrDefault(s => s.Id == dto.StoreToId && s.SysK == SysK && s.IsDeleted != true)?.store_resident,
                            type = "اذن استلام",
                            SessionId = SessionId,
                            IsDeleted = false,
                            CreatedUserId = UserId,
                            CreatedDate = now,
                            SysK = SysK
                        };

                        Db.tbl_stock_permissions.Add(inPerm);

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", inPerm.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    // حفظ كل التغييرات
                    await Db.SaveChangesAsync();

                    // =========================
                    // Stock Permission Info
                    // =========================
                    var oldInfos = Db.tbl_stock_permissions_info.Where(p => p.tbl_stock_permissions.ConstraintRowId == tb.Id && p.SysK == SysK && p.IsDeleted != true && p.SysK == SysK).ToList();

                    foreach (var dtoItem in dto.Items)
                    {
                        decimal factor = Db.tbl_units.Where(u => u.Id == dtoItem.UnitId && u.SysK == SysK && u.IsDeleted != true)
                                                     .Select(u => u.QuantityFromParent ?? 1).FirstOrDefault();

                        // ===== Out Info =====
                        var oldOut = oldInfos.FirstOrDefault(p =>
                            p.stock_permission_id == outPerm.Id &&
                            p.ItemId == (dtoItem.Type == "صنف" ? dtoItem.ItemId : null) &&
                            p.component_Id == (dtoItem.Type == "خامة" ? dtoItem.ComponentId : null));

                        if (oldOut != null)
                        {
                            oldOut.stock_out = (double)(dtoItem.Quantity * factor);
                            oldOut.TrxUnitId = dtoItem.UnitId;
                            oldOut.IsDeleted = false;
                            oldOut.LastActionUserId = UserId;
                            oldOut.LastModifiedDate = now;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", oldOut.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });

                            oldInfos.Remove(oldOut);
                        }
                        else
                        {
                            var newOut = new tbl_stock_permissions_info
                            {
                                Id = Guid.NewGuid().ToString(),
                                stock_permission_id = outPerm.Id,
                                ItemId = dtoItem.Type == "صنف" ? dtoItem.ItemId : null,
                                component_Id = dtoItem.Type == "خامة" ? dtoItem.ComponentId : null,
                                No = dto.Items.IndexOf(dtoItem) + 1,
                                stock_in = 0,
                                stock_out = (double)(dtoItem.Quantity * factor),
                                TrxUnitId = dtoItem.UnitId,
                                IsDeleted = false,
                                SysK = SysK

                            };
                            Db.tbl_stock_permissions_info.Add(newOut);

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", newOut.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });
                        }

                        // ===== In Info =====
                        var oldIn = oldInfos.FirstOrDefault(p =>
                            p.stock_permission_id == inPerm.Id &&
                            p.ItemId == (dtoItem.Type == "صنف" ? dtoItem.ItemId : null) &&
                            p.component_Id == (dtoItem.Type == "خامة" ? dtoItem.ComponentId : null));

                        if (oldIn != null)
                        {
                            oldIn.stock_in = (double)(dtoItem.Quantity * factor);
                            oldIn.TrxUnitId = dtoItem.UnitId;
                            oldIn.IsDeleted = false;
                            oldIn.LastActionUserId = UserId;
                            oldIn.LastModifiedDate = now;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", oldIn.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });

                            oldInfos.Remove(oldIn);
                        }
                        else
                        {
                            var newIn = new tbl_stock_permissions_info
                            {
                                Id = Guid.NewGuid().ToString(),
                                stock_permission_id = inPerm.Id,
                                ItemId = dtoItem.Type == "صنف" ? dtoItem.ItemId : null,
                                component_Id = dtoItem.Type == "خامة" ? dtoItem.ComponentId : null,
                                No = dto.Items.IndexOf(dtoItem) + 1,
                                stock_in = (double)(dtoItem.Quantity * factor),
                                stock_out = 0,
                                TrxUnitId = dtoItem.UnitId,
                                IsDeleted = false,
                                SysK = SysK
                            };
                            Db.tbl_stock_permissions_info.Add(newIn);

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", newIn.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });
                        }
                    }

                    // أي عنصر قديم باقي → SoftDelete
                    foreach (var old in oldInfos)
                    {
                        old.IsDeleted = true;
                        old.LastActionUserId = UserId;
                        old.LastModifiedDate = now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_stock_permissions_info",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", old.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    await Db.SaveChangesAsync();
                    tr.Commit();
                } // نهاية using transaction

                // =========================
                // حفظ ServerChanges
                // =========================
                foreach (var sc in serverChanges)
                    ServerChanges.SaveServerChanges(sc);

                // =========================
                // Log
                // =========================
                f.InsertIntoLog(
                    "tble_stock_transfers",
                    "شاشة التحويل المخزني",
                    isNew ? "إضافة" : "تعديل",
                    isNew ? $"تم إضافة امر تحويل جديد برقم {tb.No}" : $"تم تعديل امر التحويل رقم {tb.No}",
                    null,
                    null,
                    tb.Id,
                     UserId,
                    SessionId,
                    Uow.SysK

                );

                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task DeleteStockPermissionByConstraintAsync(string constraintRowId, int constraintTypeId)
        {
            // جلب الاذن
            var permission = await Db.tbl_stock_permissions
                .FirstOrDefaultAsync(x =>
                    x.ConstraintRowId == constraintRowId &&
                    x.ConstraintTypeId == constraintTypeId &&
                    x.SysK == SysK &&
                    x.IsDeleted != true);

            if (permission == null)
                return;

            // ================= حذف التفاصيل =================
            var infos = await Db.tbl_stock_permissions_info
                .Where(x => x.stock_permission_id == permission.Id &&
                            x.SysK == SysK &&
                            x.IsDeleted != true)
                .ToListAsync();

            foreach (var info in infos)
            {
                info.IsDeleted = true;
                info.LastModifiedDate = DateTime.Now;
                info.LastActionUserId = UserId;

                ServerChanges.SaveServerChanges(new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    tableName = "tbl_stock_permissions_info",
                    action = ServerAction.Delete,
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

            // ================= حذف الاذن =================
            permission.IsDeleted = true;
            permission.LastModifiedDate = DateTime.Now;
            permission.LastActionUserId = UserId;

            ServerChanges.SaveServerChanges(new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                tableName = "tbl_stock_permissions",
                action = ServerAction.Delete,
                keysValues = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("Id", permission.Id)
        },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = Uow.SysK
            });

            await Db.SaveChangesAsync();
        }

        public DataTable GetShortageItems(MinQuantitySM dto)
        {
            string storeId = dto.StoreId;
            int? branchId = dto.BranchId;
            string searchText = dto.Search?.Trim();
            int type = dto.Type;

            // 1. فلترة البحث بالباركود والاسم
            string searchFilterItem = "";
            string searchFilterComp = "";
            if (!string.IsNullOrEmpty(searchText))
            {
                searchFilterItem = " AND (p.Barcode LIKE '%' + @SearchText + '%' OR p.Name LIKE '%' + @SearchText + '%')";
                searchFilterComp = " AND (c.Barcode LIKE '%' + @SearchText + '%' OR c.Name LIKE '%' + @SearchText + '%')";
            }

            // 2. فلترة الإذن المخزني في جملة الـ ON للحفاظ على الـ LEFT JOIN
            string spFilter = "";
            if (!string.IsNullOrEmpty(storeId))
                spFilter += " AND sp.store_id = @StoreId";

            if (branchId.HasValue)
                spFilter += " AND sp.branch_id = @BranchId";

            // 3. فلترة الرصيد الافتتاحي بالمخزن أو الفرع
            string obFilter = "";
            if (!string.IsNullOrEmpty(storeId))
            {
                obFilter += " AND ob.StoreId = @StoreId";
            }
            else if (branchId.HasValue)
            {
                obFilter += " AND ob.StoreId IN (SELECT s.Id FROM tbl_stores s WHERE s.branch_id = @BranchId AND s.SysK = @SysK AND ISNULL(s.IsDeleted, 0) <> 1)";
            }

            string itemsQuery = $@"
        SELECT
            p.Id,
            p.Barcode,
            p.Name AS ItemName,
            NULL AS ComponentName,
            u.Id AS UnitId,
            u.Name AS UnitName,
            u.QuantityFromParent,
            ISNULL(p.MinQuantity, 0) AS MinQuantity,

            ROUND(
                ISNULL(
                    (
                        SELECT SUM(ob.Quantity)
                        FROM tbl_stock_open_balance ob
                        WHERE ISNULL(ob.IsDeleted, 0) <> 1
                          AND ob.ProductId = p.Id
                          AND ob.SysK = @SysK
                          {obFilter}
                    ), 0), 3
            ) AS OpenBalance,

            ROUND(ISNULL(SUM(spi.stock_in), 0) / ISNULL(u.QuantityFromParent, 1), 3) AS StockIn,

            ROUND(ISNULL(SUM(spi.stock_out), 0) / ISNULL(u.QuantityFromParent, 1), 3) AS StockOut,

            ROUND(
                ISNULL(
                    (
                        SELECT SUM(ob.Quantity)
                        FROM tbl_stock_open_balance ob
                        WHERE ISNULL(ob.IsDeleted, 0) <> 1
                          AND ob.ProductId = p.Id
                          AND ob.SysK = @SysK
                          {obFilter}
                    ), 0)
                +
                (
                    (ISNULL(SUM(spi.stock_in), 0) - ISNULL(SUM(spi.stock_out), 0))
                    / ISNULL(u.QuantityFromParent, 1)
                )
            , 3) AS Balance,

            0 AS TypeIndex

        FROM tbl_product p

        LEFT JOIN tbl_units u
            ON p.UnitId = u.Id
            AND u.SysK = @SysK

        LEFT JOIN tbl_stock_permissions_info spi
            ON spi.ItemId = p.Id
            AND ISNULL(spi.IsDeleted, 0) <> 1
            AND spi.SysK = @SysK

        LEFT JOIN tbl_stock_permissions sp
            ON sp.Id = spi.stock_permission_id
            AND ISNULL(sp.IsDeleted, 0) <> 1
            AND sp.SysK = @SysK
            {spFilter}

        WHERE
            ISNULL(p.IsDeleted, 0) <> 1
            AND p.SysK = @SysK
            AND p.StockTypeIndex = 0
            {searchFilterItem}

        GROUP BY
            p.Id,
            p.Barcode,
            p.Name,
            u.Id,
            u.Name,
            u.QuantityFromParent,
            p.MinQuantity";

            string componentsQuery = $@"
        SELECT
            c.Id,
            c.Barcode,
            NULL AS ItemName,
            c.Name AS ComponentName,
            u.Id AS UnitId,
            u.Name AS UnitName,
            u.QuantityFromParent,
            ISNULL(c.MinQuantity, 0) AS MinQuantity,

            ROUND(
                ISNULL(
                    (
                        SELECT SUM(ob.Quantity)
                        FROM tbl_stock_open_balance ob
                        WHERE ISNULL(ob.IsDeleted, 0) <> 1
                          AND ob.ComponentId = c.Id
                          AND ob.SysK = @SysK
                          {obFilter}
                    ), 0), 3
            ) AS OpenBalance,

            ROUND(ISNULL(SUM(spi.stock_in), 0) / ISNULL(u.QuantityFromParent, 1), 3) AS StockIn,

            ROUND(ISNULL(SUM(spi.stock_out), 0) / ISNULL(u.QuantityFromParent, 1), 3) AS StockOut,

            ROUND(
                ISNULL(
                    (
                        SELECT SUM(ob.Quantity)
                        FROM tbl_stock_open_balance ob
                        WHERE ISNULL(ob.IsDeleted, 0) <> 1
                          AND ob.ComponentId = c.Id
                          AND ob.SysK = @SysK
                          {obFilter}
                    ), 0)
                +
                (
                    (ISNULL(SUM(spi.stock_in), 0) - ISNULL(SUM(spi.stock_out), 0))
                    / ISNULL(u.QuantityFromParent, 1)
                )
            , 3) AS Balance,

            1 AS TypeIndex

        FROM tbl_component c

        LEFT JOIN tbl_units u
            ON c.UnitId = u.Id
            AND u.SysK = @SysK

        LEFT JOIN tbl_stock_permissions_info spi
            ON spi.component_Id = c.Id
            AND ISNULL(spi.IsDeleted, 0) <> 1
            AND spi.SysK = @SysK

        LEFT JOIN tbl_stock_permissions sp
            ON sp.Id = spi.stock_permission_id
            AND ISNULL(sp.IsDeleted, 0) <> 1
            AND sp.SysK = @SysK
            {spFilter}

        WHERE
            ISNULL(c.IsDeleted, 0) <> 1
            AND c.SysK = @SysK
            {searchFilterComp}

        GROUP BY
            c.Id,
            c.Barcode,
            c.Name,
            u.Id,
            u.Name,
            u.QuantityFromParent,
            c.MinQuantity";

            string unionSql =
                type == 1 ? itemsQuery :
                type == 2 ? componentsQuery :
                itemsQuery + " UNION ALL " + componentsQuery;

            // الشرط: اعتبار الـ NULL في الرصيد أو الحد الأدنى كـ 0، ومقارنة الرصيد بالحد الأدنى
            string finalSql = $@"
        SELECT *
        FROM
        (
            {unionSql}
        ) F
        WHERE ISNULL(F.Balance, 0) <= ISNULL(F.MinQuantity, 0)
        ORDER BY F.Balance";

            using (SqlConnection con = new SqlConnection(Uow.CS))
            {
                SqlCommand cmd = new SqlCommand(finalSql, con);

                cmd.Parameters.AddWithValue("@SysK", SysK);

                if (!string.IsNullOrEmpty(searchText))
                    cmd.Parameters.AddWithValue("@SearchText", searchText);

                if (!string.IsNullOrEmpty(storeId))
                    cmd.Parameters.AddWithValue("@StoreId", storeId);

                if (branchId.HasValue)
                    cmd.Parameters.AddWithValue("@BranchId", branchId.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dt.Columns.Add("StoreName", typeof(string));
                dt.Columns.Add("BranchName", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    row["StoreName"] = dto.StoreName;
                    row["BranchName"] = dto.BranchName;
                }

                return dt;
            }
        }

        public ReportDTO GetTransferStoreReport(
        DateTime? fromDate,
        DateTime? toDate,
        string transferId,
        int langIndex)
        {
            string where = $" And tble_stock_transfers.SysK = '{SysK}'";

            if (fromDate != null)
            {
                fromDate = DateFilterHelper.NormalizeFrom(fromDate);
                where += $" AND tble_stock_transfers.Date_Time >= '{fromDate.Value:yyyy/MM/dd}'";
            }
            if (toDate != null)
            {
                toDate = DateFilterHelper.NormalizeTo(toDate);
                where += $" AND tble_stock_transfers.Date_Time <= '{toDate.Value:yyyy/MM/dd}'";
            }
            if (!string.IsNullOrEmpty(transferId))
                where += $" AND tble_stock_transfers.Id = N'{transferId}'";

            string query = $@"
        SELECT 
            tble_stock_transfers.No,
            tbl_stores.store_name AS [From Store],
            stores_to.store_name AS [To Store],
            tbl_branches.branch_name,
            tbl_users.user_name,
            tble_stock_transfers.branch_id,
            tble_stock_transfers.user_id,
            tble_stock_transfers.Date_Time,
            tble_stock_transfers.store_to_manager,
            tble_stock_transfers.store_from_manager,
            tble_stock_transfers.store_to_id,
            tble_stock_transfers.store_from_id

        FROM tble_stock_transfers

        LEFT OUTER JOIN tbl_branches
            ON tble_stock_transfers.branch_id = tbl_branches.Id And tble_stock_transfers.SysK = tbl_branches.SysK

        LEFT OUTER JOIN tbl_users
            ON tble_stock_transfers.user_id = tbl_users.Id And tble_stock_transfers.SysK = tbl_users.SysK

        LEFT OUTER JOIN tbl_stores AS stores_to
            ON tble_stock_transfers.store_to_id = stores_to.Id And tble_stock_transfers.SysK = stores_to.SysK

        LEFT OUTER JOIN tbl_stores
            ON tble_stock_transfers.store_from_id = tbl_stores.Id And tble_stock_transfers.SysK = tbl_stores.SysK

        WHERE 1 = 1 {where}

        ORDER BY tble_stock_transfers.store_from_id";

            string reportName = "Transfer_store_AR.rpt";
            string reportTitle = "تقرير تحويل مخزني";

            if (langIndex == 1)
            {
                reportName = "Transfer_store_EN.rpt";
                reportTitle = "Transfer Store Report";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle
            };
        }
    }
}