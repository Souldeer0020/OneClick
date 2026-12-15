using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using System.Collections.Generic;
using OneClickBusiness.Resources;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using OneClickBusiness.VM;
using OneClickData.Models;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System;
using OneClickBusiness.Helpers;

namespace OneClickBusiness.Business
{
    public class MortalsBusiness : BaseService
    {
        Functions f;
        InventoryBusiness inventoryBusiness;
        List<ServerChangeDTO> serverChangesToSend = new List<ServerChangeDTO>();

        public MortalsBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.db);
            inventoryBusiness = new InventoryBusiness(uow);
        }

        public async Task<PagedResponse<MortalVM>> GetAsync(PaginationDTO dto, MortalSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new MortalSM();

            var query = Db.Mortals
                .Where(x => x.IsDeleted != true && x.SysK == SysK);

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

            if (sm.BranchId.HasValue)
            {
                query = query.Where(x => x.tbl_stores.branch_id == sm.BranchId.Value);
            }

            if (sm.FromDate.HasValue)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                query = query.Where(x => x.date >= sm.FromDate.Value);
            }
            if (sm.ToDate.HasValue)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                query = query.Where(x => x.date <= sm.ToDate.Value);
            }

            var totalCounts = await query.CountAsync();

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
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(x => x.number);
            }

            var rawData = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(x => new
                {
                    x.Id,
                    x.number,
                    x.date,
                    x.storeManager,
                    x.branchManager,
                    x.firstWittness,
                    x.secondWitness,
                    CashierId = x.user_id,
                    StoreId = x.tbl_stores.Id,
                    StoreName = x.tbl_stores.store_name,
                    BranchName = x.tbl_stores.tbl_branches.branch_name,
                    UserName = x.tbl_users.user_name
                })
                .ToListAsync();

            var data = rawData.Select(x => new MortalVM
            {
                Id = x.Id,
                No = x.number,
                StoreId = x.StoreId,
                StoreName = x.StoreName,
                BranchName = x.BranchName,
                CashierId = x.CashierId,
                UserName = x.UserName,
                Date = x.date.ToString("dd/MM/yyyy"),
                Time = x.date.ToString("hh:mm tt"),
                StoreManager = x.storeManager,
                BranchManager = x.branchManager,
                FirstWittness = x.firstWittness,
                SecondWitness = x.secondWitness
            }).ToList();

            f.InsertIntoLog("Mortals", " سجل ادارة الهالك", "عرض", "سجل ادارة الهالك ", null, null, null, UserId, SessionId, SysK);

            return PagedResponse<MortalVM>.Create(
                data,
                dto.Page,
                dto.PageSize,
                totalCounts
            );
        }

        public async Task<MortalVM> GetByIdAsync(string id)
        {

            var data = await Db.Mortals
                .Where(x =>
                    x.Id == id &&
                    x.IsDeleted != true &&
                    x.SysK == SysK)
                .Select(x => new
                {
                    x.Id,
                    x.number,
                    x.ExternalNumber,
                    x.storeId,
                    StoreName = x.tbl_stores.store_name,

                    x.date,
                    x.realDate,

                    x.storeManager,
                    x.branchManager,
                    x.firstWittness,
                    x.secondWitness,

                    CashierId = x.user_id,
                    UserName = x.tbl_users.user_name,

                    Details = x.MortalDetails
                        .Where(d => d.IsDeleted != true && d.SysK == SysK)
                        .OrderBy(d => d.row_number)
                        .Select(d => new
                        {
                            d.Id,
                            d.row_number,

                            d.ProductId,
                            d.ComponentId,

                            ProductName = d.tbl_product != null
                                ? d.tbl_product.Name
                                : d.tbl_component.Name,

                            Barcode = d.tbl_product != null
                                ? d.tbl_product.Barcode
                                : d.tbl_component.Barcode,

                            UnitName = d.tbl_product != null
                                ? d.tbl_product.tbl_units.Name
                                : d.tbl_component.tbl_units.Name,

                            Type = d.tbl_product != null
                                ? Messages.Item
                                : Messages.Component,

                            d.current_balance,
                            d.MortalCount,
                            d.ItemPrice,
                            d.TotalPrice,
                            d.LastBalance
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (data == null)
                throw new NotFoundException(Messages.ItemNotFound);

            return new MortalVM
            {
                Id = data.Id,
                No = data.number,
                ExternalNumber = data.ExternalNumber,

                StoreId = data.storeId,
                StoreName = data.StoreName,

                CashierId = data.CashierId,
                UserName = data.UserName,

                Date = data.date.ToString("dd/MM/yyyy"),
                Time = data.date.ToString("hh:mm tt"),

                BranchManager = data.branchManager,
                StoreManager = data.storeManager,

                FirstWittness = data.firstWittness,
                SecondWitness = data.secondWitness,

                Details = data.Details.Select(d => new MortalDetailVM
                {
                    Id = d.Id,
                    No = d.row_number,

                    ProductId = d.ProductId,
                    ComponentId = d.ComponentId,

                    ProductName = d.ProductName,
                    Barcode = d.Barcode,
                    UnitName = d.UnitName,
                    Type = d.Type,

                    CurrentBalance = d.current_balance,
                    MortalCount = d.MortalCount,

                    ItemPrice = d.ItemPrice,
                    TotalPrice = d.TotalPrice,

                    LastBalance = d.LastBalance
                }).ToList()
            };
        }

        public async Task<bool> AddMortalAsync(AddMortalDto dto)
        {
            if (dto == null || dto.Items == null || !dto.Items.Any())
                throw new BadRequestException(Messages.InventoryDataRequired);

            var serverChanges = new List<ServerChangeDTO>();

            var store = await Db.tbl_stores
                .FirstOrDefaultAsync(s =>
                    s.Id == dto.StoreId &&
                    s.SysK == SysK &&
                    s.IsDeleted != true);

            if (store == null)
                throw new BadRequestException(Messages.StoreNotFound);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    #region Mortal Header
                    int no = (Db.Mortals
                        .Where(p => p.SysK == SysK)
                        .Select(p => (int?)p.number)
                        .Max() ?? 0) + 1;

                    var mortal = new Mortal
                    {
                        Id = Guid.NewGuid().ToString(),
                        number = no,
                        ExternalNumber = (dto.ExternalNumber ?? 0) <= 0
                        ? no
                        : dto.ExternalNumber.Value,
                        storeId = dto.StoreId,
                        BranchId = dto.BranchId,
                        date = dto.RealDate ?? DateTime.Now,
                        realDate = dto.RealDate,

                        branchManager = dto.BranchManager,
                        storeManager = dto.StoreManager,
                        firstWittness = dto.Witness1,
                        secondWitness = dto.Witness2,

                        user_id = UserId,

                        CreatedDate = DateTime.Now,
                        CreatedUserId = UserId,
                        SysK = SysK,
                        SyssLd = DateTime.Now,
                        IsDeleted = false
                    };

                    Db.Mortals.Add(mortal);

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Insert,
                        tableName = "Mortals",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", mortal.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    #endregion

                    #region Stock Permission

                    int nextPermNo = Db.tbl_stock_permissions.Any(p => p.SysK == SysK)
                        ? (Db.tbl_stock_permissions
                            .Where(p => p.SysK == SysK)
                            .Max(p => p.No) ?? 0) + 1
                        : 1;

                    var permission = new tbl_stock_permissions
                    {
                        Id = Guid.NewGuid().ToString(),
                        branch_id = dto.BranchId ?? 1,
                        ConstraintTypeId = 6,
                        ConstraintRowId = mortal.Id,
                        date = dto.RealDate,
                        store_id = dto.StoreId,
                        type = "اذن صرف",
                        No = nextPermNo,
                        SessionId = SessionId,

                        CreatedUserId = UserId,
                        CreatedDate = DateTime.Now,

                        SysK = SysK,
                        IsDeleted = false
                    };

                    Db.tbl_stock_permissions.Add(permission);

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Insert,
                        tableName = "tbl_stock_permissions",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", permission.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    #endregion

                    #region Details

                    int rowNo = 1;

                    foreach (var item in dto.Items)
                    {
                        var detail = new MortalDetail
                        {
                            Id = Guid.NewGuid().ToString(),
                            MortalId = mortal.Id,

                            row_number = rowNo,

                            current_balance = item.CurrentBalance,
                            MortalCount = item.MortalCount,

                            ItemPrice = item.ItemPrice,
                            TotalPrice = item.TotalPrice,

                            LastBalance = item.LastBalance,

                            ProductId = item.ProductId,
                            ComponentId = item.ComponentId,

                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,

                            SysK = SysK,
                            IsDeleted = false
                        };

                        Db.MortalDetails.Add(detail);

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "MortalDetails",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", detail.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });

                        var unit = await Db.tbl_units
                            .FirstOrDefaultAsync(u => u.Id == item.UnitId && u.SysK == SysK && u.IsDeleted != true);

                        decimal factor = unit?.QuantityFromParent ?? 1;

                        var info = new tbl_stock_permissions_info
                        {
                            Id = Guid.NewGuid().ToString(),

                            component_Id = item.ComponentId,
                            ItemId = item.ProductId,

                            No = rowNo,

                            stock_in = 0,
                            stock_out = (double)(item.MortalCount * factor),

                            stock_permission_id = permission.Id,

                            TrxUnitId = item.UnitId,
                            TransactionId = detail.Id,

                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,

                            SysK = SysK,
                            IsDeleted = false
                        };

                        Db.tbl_stock_permissions_info.Add(info);

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_stock_permissions_info",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", info.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });

                        rowNo++;
                    }

                    #endregion

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    f.InsertIntoLog(
                        "Mortals",
                        "شاشة الهالك",
                        "إضافة",
                        $"تم إضافة هالك رقم {mortal.number}",
                        null,
                        null,
                        mortal.Id,
                        UserId,
                        SessionId,
                        SysK);

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    throw new ServerException(Messages.ErrorWhileSaving, ex);
                }
            }
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var obj = await Db.Mortals
                .FirstOrDefaultAsync(p =>
                    p.Id == id &&
                    p.IsDeleted != true &&
                    p.SysK == SysK);

            if (obj == null)
                throw new NotFoundException(Messages.ItemNotFound);

            var serverChangesToSend = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    #region Mortal

                    obj.IsDeleted = true;
                    obj.LastActionUserId = UserId;
                    obj.LastModifiedDate = DateTime.Now;

                    serverChangesToSend.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "Mortals",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", obj.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    #endregion

                    #region Mortal Details

                    var details = await Db.MortalDetails
                        .Where(p =>
                            p.MortalId == id &&
                            p.IsDeleted != true &&
                            p.SysK == SysK)
                        .ToListAsync();

                    foreach (var item in details)
                    {
                        item.IsDeleted = true;
                        item.LastActionUserId = UserId;
                        item.LastModifiedDate = DateTime.Now;

                        serverChangesToSend.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "MortalDetails",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", item.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    #endregion

                    #region Stock Permission Info

                    var permInfos = await Db.tbl_stock_permissions_info
                        .Where(p =>
                            p.tbl_stock_permissions.ConstraintRowId == id &&
                            p.tbl_stock_permissions.ConstraintTypeId == 6 &&
                            p.tbl_stock_permissions.IsDeleted != true &&
                            p.IsDeleted != true &&
                            p.SysK == SysK)
                        .ToListAsync();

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

                    #endregion

                    #region Stock Permission

                    var permissions = await Db.tbl_stock_permissions
                        .Where(p =>
                            p.ConstraintRowId == id &&
                            p.ConstraintTypeId == 6 &&
                            p.IsDeleted != true &&
                            p.SysK == SysK)
                        .ToListAsync();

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

                    #endregion

                    int saved = await Db.SaveChangesAsync();

                    transaction.Commit();

                    if (saved > 0)
                    {
                        f.InsertIntoLog(
                            "Mortals",
                            "سجل إدارة الهالك",
                            "حذف",
                            "حذف بيان الهالك",
                            null,
                            null,
                            obj.Id,
                            UserId,
                            SessionId,
                            SysK);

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

        public async Task<int> GetNoAsync()
        {
            return (await Db.Mortals
                            .Where(x => x.SysK == SysK)
                            .Select(x => (int?)x.number)
                            .MaxAsync() ?? 0) + 1;
        }

        public async Task<MortalVM> GetPreviousAsync(int currentNo)
        {
            var previousId = await Db.Mortals
                .Where(x =>
                    x.IsDeleted != true &&
                    x.SysK == SysK &&
                    x.number < currentNo)
                .OrderByDescending(x => x.number)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(previousId))
                return null;

            return await GetByIdAsync(previousId);
        }

        public async Task<MortalVM> GetNextAsync(int currentNo)
        {
            var nextId = await Db.Mortals
                .Where(x =>
                    x.IsDeleted != true &&
                    x.SysK == SysK &&
                    x.number > currentNo)
                .OrderBy(x => x.number)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(nextId))
                return null;

            return await GetByIdAsync(nextId);
        }

        public async Task<MortalVM> GetLastAsync()
        {
            var lastId = await Db.Mortals
                .Where(x =>
                    x.IsDeleted != true &&
                    x.SysK == SysK)
                .OrderByDescending(x => x.number)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(lastId))
                return null;

            return await GetByIdAsync(lastId);
        }

        public async Task<List<MortalItemVM>> GetAllProductsAsync(string storeId)
        {
            var products = await Db.tbl_product
                .Where(x =>
                    x.Deleted != true &&
                    x.SysK == SysK)
                .OrderBy(x => x.No)
                .Select(x => new
                {
                    x.Id,
                    x.Barcode,
                    x.Name,
                    x.PurchasePrice,
                    UnitName = x.tbl_units.Name
                })
                .ToListAsync();

            var result = new List<MortalItemVM>();

            foreach (var item in products)
            {
                decimal balance = inventoryBusiness.GetItemStockInfo(item.Id, storeId).Balance;

                result.Add(new MortalItemVM
                {
                    Id = item.Id,
                    Barcode = item.Barcode,
                    Name = item.Name,
                    Balance = balance,
                    PurchasePrice = item.PurchasePrice ?? 0,
                    Type = "صنف",
                    UnitName = item.UnitName
                });
            }

            return result;
        }

        public async Task<List<MortalItemVM>> GetAllComponentsAsync(string storeId)
        {
            var components = await Db.tbl_component
                .Where(x =>
                    x.IsDeleted != true &&
                    x.SysK == SysK)
                .OrderBy(x => x.No)
                .Select(x => new
                {
                    x.Id,
                    x.Barcode,
                    x.Name,
                    x.PurchasePrice,
                    UnitName = x.tbl_units.Name
                })
                .ToListAsync();

            var result = new List<MortalItemVM>();

            foreach (var item in components)
            {
                decimal balance = inventoryBusiness.GetComponentStockInfo(item.Id, storeId).Balance;

                result.Add(new MortalItemVM
                {
                    Id = item.Id,
                    Barcode = item.Barcode,
                    Name = item.Name,
                    Balance = balance,
                    PurchasePrice = item.PurchasePrice ?? 0,
                    Type = "خامة",
                    UnitName = item.UnitName
                });
            }

            return result;
        }

        public async Task<List<MortalItemVM>> GetProductsByCategoryAsync(string storeId, string categoryId)
        {
            var products = await Db.tbl_product
                .Where(x =>
                    x.Deleted != true &&
                    x.SysK == SysK &&
                    x.Category_Id == categoryId)
                .OrderBy(x => x.No)
                .Select(x => new
                {
                    x.Id,
                    x.Barcode,
                    x.Name,
                    x.PurchasePrice,
                    UnitName = x.tbl_units.Name
                })
                .ToListAsync();

            var result = new List<MortalItemVM>();

            foreach (var item in products)
            {
                decimal balance = inventoryBusiness.GetItemStockInfo(item.Id, storeId).Balance;

                result.Add(new MortalItemVM
                {
                    Id = item.Id,
                    Barcode = item.Barcode,
                    Name = item.Name,
                    Balance = balance,
                    PurchasePrice = item.PurchasePrice ?? 0,
                    Type = "صنف",
                    UnitName = item.UnitName
                });
            }

            return result;
        }

        public async Task<List<MortalItemVM>> GetComponentsByCategoryAsync(string storeId, string categoryId)
        {
            var components = await Db.tbl_component
                .Where(x =>
                    x.IsDeleted != true &&
                    x.SysK == SysK &&
                    x.CategoryId == categoryId)
                .OrderBy(x => x.No)
                .Select(x => new
                {
                    x.Id,
                    x.Barcode,
                    x.Name,
                    x.PurchasePrice,
                    UnitName = x.tbl_units.Name
                })
                .ToListAsync();

            var result = new List<MortalItemVM>();

            foreach (var item in components)
            {
                decimal balance = inventoryBusiness.GetComponentStockInfo(item.Id, storeId).Balance;

                result.Add(new MortalItemVM
                {
                    Id = item.Id,
                    Barcode = item.Barcode,
                    Name = item.Name,
                    Balance = balance,
                    PurchasePrice = item.PurchasePrice ?? 0,
                    Type = "خامة",
                    UnitName = item.UnitName
                });
            }

            return result;
        }

        public async Task<List<MortalItemVM>> GetProductsByBarcodeAsync(string storeId, string barcodeFrom, string barcodeTo)
        {
            int from = int.Parse(barcodeFrom);
            int to = int.Parse(barcodeTo);

            var products = await Db.tbl_product
                .Where(x =>
                    x.Deleted != true &&
                    x.SysK == SysK &&
                    int.Parse(x.Barcode) >= from &&
                    int.Parse(x.Barcode) <= to)
                .OrderBy(x => x.Barcode)
                .Select(x => new
                {
                    x.Id,
                    x.Barcode,
                    x.Name,
                    x.PurchasePrice,
                    UnitName = x.tbl_units.Name
                })
                .ToListAsync();

            var result = new List<MortalItemVM>();

            foreach (var item in products)
            {
                decimal balance = inventoryBusiness.GetItemStockInfo(item.Id, storeId).Balance;

                result.Add(new MortalItemVM
                {
                    Id = item.Id,
                    Barcode = item.Barcode,
                    Name = item.Name,
                    Balance = balance,
                    PurchasePrice = item.PurchasePrice ?? 0,
                    Type = "صنف",
                    UnitName = item.UnitName
                });
            }

            return result;
        }

        public async Task<List<MortalItemVM>> GetProductsByNameAsync(string storeId, int count)
        {
            var products = await Db.tbl_product
                .Where(x =>
                    x.Deleted != true &&
                    x.SysK == SysK)
                .OrderBy(x => x.Name)
                .Take(count)
                .Select(x => new
                {
                    x.Id,
                    x.Barcode,
                    x.Name,
                    x.PurchasePrice,
                    UnitName = x.tbl_units.Name
                })
                .ToListAsync();

            var result = new List<MortalItemVM>();

            foreach (var item in products)
            {
                decimal balance = inventoryBusiness.GetItemStockInfo(item.Id, storeId).Balance;

                result.Add(new MortalItemVM
                {
                    Id = item.Id,
                    Barcode = item.Barcode,
                    Name = item.Name,
                    Balance = balance,
                    PurchasePrice = item.PurchasePrice ?? 0,
                    Type = "صنف",
                    UnitName = item.UnitName
                });
            }

            return result;
        }

        public string GetUnitId(string productId, string componentId)
        {
            if (!string.IsNullOrEmpty(productId))
            {
                return Db.tbl_product
                    .Where(x => x.Id == productId && x.IsDeleted != true && x.Deleted != true &&  x.SysK == SysK)
                    .Select(x => x.UnitId)
                    .FirstOrDefault();
            }

            return Db.tbl_component
                .Where(x => x.Id == componentId && x.IsDeleted != true && x.SysK == SysK)
                .Select(x => x.UnitId)
                .FirstOrDefault();
        }
        #region Mortals Report
        public async Task<ReportDTO> GetMortalsReportAsync(
            MortalSM sm,
            string search,
            SortingDto sortingDto,
            bool isArabic)
        {
            if (sm == null) sm = new MortalSM();

            var fromDateText = sm.FromDate?.ToString("yyyy-MM-dd HH:mm") ?? (isArabic ? "الكل" : "All");
            var toDateText = sm.ToDate?.ToString("yyyy-MM-dd HH:mm") ?? (isArabic ? "الكل" : "All");

            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var result = await GetAsync(dto, sm, sortingDto);
            var rows = result?.Data?.ToList() ?? new List<MortalVM>();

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

            string cashierName = isArabic ? "الكل" : "All";
            if (!string.IsNullOrWhiteSpace(sm.CashierId))
            {
                var cashier = await Db.tbl_users
                    .FirstOrDefaultAsync(u => u.Id == sm.CashierId && u.SysK == SysK);
                if (cashier != null)
                    cashierName = cashier.user_name;
            }

            var pairs = new Dictionary<string, object>
    {
        { "BranchName", branchName },
        { "StoreName", storeName },
        { "CashierName", cashierName },
        { "FromDate", fromDateText },
        { "ToDate", toDateText },
        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
        { "TotalCount", rows.Count.ToString() }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "MortalsReport_AR.rpt" : "MortalsReport_EN.rpt",
                ReportTitle = isArabic ? "تقرير إدارة الهالك" : "Mortals Management Report",
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion

    }

}