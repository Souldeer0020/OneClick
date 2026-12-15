using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickData.Extentions;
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
    public class AssetsBusiness : BaseService
    {
        Functions f = new Functions();
        MoneySafesBusiness moneyTrx = null;
        MoneySafeTransacionsBusiness moneyTrxBus = null;

        public AssetsBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            moneyTrx = new MoneySafesBusiness(uow);
            moneyTrxBus = new MoneySafeTransacionsBusiness(uow);
        }

        #region Assets

        public async Task<AssetVM> GetById(string id)
        {
            var p = await Db.Assets
                .Include(x => x.AssetCategory)
                .Include(x => x.tbl_branches)
                .Include(x => x.AssetDepreciationEntries)
                .FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted != true && u.SysK == SysK);

            if (p == null)
                throw new NotFoundException(Messages.ItemNotFound);

            decimal accDep = p.AssetDepreciationEntries != null
                ? p.AssetDepreciationEntries.Where(x => x.IsDeleted != true && x.SysK == SysK).Sum(x => (decimal?)x.DepreciationAmount) ?? 0
                : 0;

            var obj = new AssetVM
            {
                Id = p.Id,
                AssetCode = p.AssetCode,
                AssetName = p.AssetName,
                CategoryId = p.CategoryId,
                CategoryName = p.AssetCategory?.CategoryName,
                BranchId = p.BranchId,
                BranchName = p.tbl_branches?.branch_name,
                PurchaseDate = p.PurchaseDate,
                ServiceStartDate = p.ServiceStartDate,
                PurchaseCost = Math.Round(p.PurchaseCost, 2).removeZeros(),
                AdditionalCosts = Math.Round(p.AdditionalCosts, 2).removeZeros(),
                TotalCost = Math.Round(p.TotalCost, 2).removeZeros(),
                SalvageValue = Math.Round(p.SalvageValue, 2).removeZeros(),
                DepreciationRate = Math.Round(p.DepreciationRate, 2).removeZeros(),
                LifeMonths = p.LifeMonths,
                AccumulatedDepreciation = Math.Round(accDep, 2).removeZeros(),
                NetBookValue = Math.Round(p.TotalCost - accDep, 2).removeZeros(),
                Status = p.Status,
                StatusName = GetStatusName(p.Status),
                Notes = p.Notes,
                SafeId = Db.tbl_MoneySafeTrxs
                    .Where(x => x.AssetId == p.Id && x.IsDeleted != true && x.SysK == p.SysK)
                    .Select(x => x.SafeId)
                    .FirstOrDefault()
            };

            return obj;
        }

        public async Task<PagedResponse<AssetVM, AssetSummaryVM>> GetAllAsync(PaginationDTO dto, AssetSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new AssetSM();

            var query = Db.Assets
                .Include(x => x.AssetCategory)
                .Include(x => x.tbl_branches)
                .Include(x => x.AssetDepreciationEntries)
                .Where(x => x.IsDeleted != true && x.SysK == SysK);

            // فلترة التواريخ
            if (sm.FromPurchaseDate != null)
            {
                sm.FromPurchaseDate = DateFilterHelper.NormalizeFrom(sm.FromPurchaseDate);
                query = query.Where(x => x.PurchaseDate >= sm.FromPurchaseDate);
            }

            if (sm.ToPurchaseDate != null)
            {
                sm.ToPurchaseDate = DateFilterHelper.NormalizeTo(sm.ToPurchaseDate);
                query = query.Where(x => x.PurchaseDate <= sm.ToPurchaseDate);
            }

            // فلترة التصنيف
            if (!string.IsNullOrEmpty(sm.CategoryId))
                query = query.Where(x => x.CategoryId == sm.CategoryId);

            // فلترة الفرع
            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
                query = query.Where(x => x.BranchId == sm.BranchId.Value);

            // فلترة الحالة
            if (sm.Status.HasValue && sm.Status.Value > 0)
                query = query.Where(x => x.Status == sm.Status.Value);

            // بحث بالاسم أو الكود
            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(x => x.AssetName.Contains(search) || x.AssetCode.Contains(search) ||
                                         (x.AssetCategory != null && x.AssetCategory.CategoryName.Contains(search)));
            }

            var totalCounts = await query.CountAsync();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("CategoryName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.AssetCategory.CategoryName)
                        : query.OrderByDescending(p => p.AssetCategory.CategoryName);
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
                query = query.OrderByDescending(p => p.PurchaseDate);
            }

            var rawData = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            var data = rawData.Select(p =>
            {
                decimal accDep = p.AssetDepreciationEntries != null
                    ? p.AssetDepreciationEntries.Where(x => x.IsDeleted != true && x.SysK == SysK).Sum(x => (decimal?)x.DepreciationAmount) ?? 0
                    : 0;

                return new AssetVM
                {
                    Id = p.Id,
                    AssetCode = p.AssetCode,
                    AssetName = p.AssetName,
                    CategoryId = p.CategoryId,
                    CategoryName = p.AssetCategory?.CategoryName,
                    BranchId = p.BranchId,
                    BranchName = p.tbl_branches?.branch_name,
                    PurchaseDate = p.PurchaseDate,
                    ServiceStartDate = p.ServiceStartDate,
                    PurchaseCost = Math.Round(p.PurchaseCost, 2).removeZeros(),
                    AdditionalCosts = Math.Round(p.AdditionalCosts, 2).removeZeros(),
                    TotalCost = Math.Round(p.TotalCost, 2).removeZeros(),
                    SalvageValue = Math.Round(p.SalvageValue, 2).removeZeros(),
                    DepreciationRate = Math.Round(p.DepreciationRate, 2).removeZeros(),
                    LifeMonths = p.LifeMonths,
                    AccumulatedDepreciation = Math.Round(accDep, 2).removeZeros(),
                    NetBookValue = Math.Round(p.TotalCost - accDep, 2).removeZeros(),
                    Status = p.Status,
                    StatusName = GetStatusName(p.Status),
                    Notes = p.Notes,
                    SafeId = Db.tbl_MoneySafeTrxs
                        .Where(x => x.AssetId == p.Id && x.IsDeleted != true && x.SysK == p.SysK)
                        .Select(x => x.SafeId)
                        .FirstOrDefault()
                };
            }).ToList();

            var summary = new AssetSummaryVM
            {
                TotalAssetsCost = (await query.SumAsync(x => (decimal?)x.TotalCost) ?? 0).removeZeros(),
                TotalAccumulatedDepreciation = data.Sum(x => x.AccumulatedDepreciation).removeZeros(),
                TotalNetBookValue = data.Sum(x => x.NetBookValue).removeZeros()
            };

            var resultWithSummary = PagedResponse<AssetVM, AssetSummaryVM>.Create(data, dto.Page, dto.PageSize, totalCounts, summary);
            f.InsertIntoLog("Assets", "سجل الأصول الثابتة", "عرض", "عرض سجل الأصول الثابتة", null, null, null, UserId, SessionId, SysK);

            return resultWithSummary;
        }

        public async Task<string> GetNextAssetCodeAsync()
        {
            int count = (await Db.Assets
                .Where(x => x.SysK == SysK)
                .CountAsync()) + 1;

            return $"FA-{count:D4}";
        }

        public async Task<bool> AddEditAssetAsync(AssetDTO dto, bool isEdit)
        {
            using (var trans = Db.Database.BeginTransaction())
            {
                try
                {
                    Asset asset;
                    dto.TotalCost = dto.PurchaseCost + dto.AdditionalCosts;

                    if (isEdit)
                    {
                        asset = await Db.Assets.SingleAsync(p =>
                            p.Id == dto.Id &&
                            p.SysK == SysK &&
                            p.IsDeleted != true);

                        asset.AssetCode = dto.AssetCode;
                        asset.AssetName = dto.AssetName;
                        asset.CategoryId = dto.CategoryId;
                        asset.BranchId = dto.BranchId;
                        asset.CustodianEmployeeId = dto.CustodianEmployeeId;
                        asset.PurchaseDate = dto.PurchaseDate;
                        asset.ServiceStartDate = dto.ServiceStartDate;
                        asset.PurchaseCost = dto.PurchaseCost;
                        asset.AdditionalCosts = dto.AdditionalCosts;
                        asset.TotalCost = dto.TotalCost;
                        asset.SalvageValue = dto.SalvageValue;
                        asset.DepreciationRate = dto.DepreciationRate;
                        asset.LifeMonths = dto.LifeMonths;
                        asset.DepreciationMethod = dto.DepreciationMethod;
                        asset.Status = dto.Status;
                        asset.Notes = dto.Notes;
                        asset.LastActionUserId = UserId;
                        asset.LastModifiedDate = DateTime.Now;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(dto.Id))
                            dto.Id = Guid.NewGuid().ToString();

                        asset = new Asset
                        {
                            Id = dto.Id,
                            SysK = SysK,
                            AssetCode = dto.AssetCode,
                            AssetName = dto.AssetName,
                            CategoryId = dto.CategoryId,
                            BranchId = dto.BranchId,
                            CustodianEmployeeId = dto.CustodianEmployeeId,
                            PurchaseDate = dto.PurchaseDate,
                            ServiceStartDate = dto.ServiceStartDate,
                            PurchaseCost = dto.PurchaseCost,
                            AdditionalCosts = dto.AdditionalCosts,
                            TotalCost = dto.TotalCost,
                            SalvageValue = dto.SalvageValue,
                            DepreciationRate = dto.DepreciationRate,
                            LifeMonths = dto.LifeMonths,
                            DepreciationMethod = dto.DepreciationMethod,
                            Status = dto.Status,
                            Notes = dto.Notes,
                            IsDeleted = false,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId
                        };

                        Db.Assets.Add(asset);
                    }

                    await Db.SaveChangesAsync();

                    #region Money Safe Transactions

                    var oldSafes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.IsDeleted != true && p.AssetId == asset.Id && p.SysK == SysK)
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

                    if (dto.safes != null && dto.safes.Count > 0 && dto.TotalCost > 0)
                    {
                        int nextNo = (await Db.tbl_MoneySafeTrxs
                            .Where(x => x.SysK == SysK)
                            .MaxAsync(x => (int?)x.No) ?? 0) + 1;

                        foreach (var safe in dto.safes)
                        {
                            var safeTrx = new tbl_MoneySafeTrxs()
                            {
                                Id = Guid.NewGuid().ToString(),
                                No = nextNo++,
                                ConstraintId = "2",
                                MoneyIn = 0,
                                MoneyOut = dto.TotalCost,
                                AssetId = asset.Id,
                                CasherMachineId = MachineId,
                                Date = dto.PurchaseDate,
                                Notes = $"شراء أصل ثابت رقم {asset.AssetCode} ({asset.AssetName}) من الخزينة مباشرة",
                                SafeId = safe.SafeId,
                                SessionId = dto.Session_Id,
                                UserId = UserId,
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
                                keysValues = new List<KeyValuePair<string, string>>()
                                {
                                    new KeyValuePair<string, string>("Id", safeTrx.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }

                        await Db.SaveChangesAsync();
                    }

                    #endregion

                    trans.Commit();

                    ServerChangeDTO serverDto = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        tableName = "Assets",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", asset.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    ServerChanges.SaveServerChanges(serverDto);

                    f.InsertIntoLog(
                        "Assets",
                        "شاشة الأصول الثابتة",
                        isEdit ? "تعديل" : "إضافة",
                        isEdit ? $"تم تعديل الأصل: {asset.AssetName}" : $"تم إضافة أصل جديد: {asset.AssetName}",
                        null,
                        null,
                        asset.Id,
                        dto.LastActionUserId ?? dto.CreatedUserId ?? UserId,
                        dto.Session_Id,
                        SysK
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw new Exception(string.Format(Messages.ErrorSavingAsset,ex.Message));
                }
            }
        }

        public async Task<bool> DeleteAssetAsync(string assetId)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var asset = await Db.Assets
                        .SingleOrDefaultAsync(p => p.Id == assetId && p.SysK == SysK && p.IsDeleted != true);

                    if (asset == null)
                        return false;

                    asset.IsDeleted = true;
                    asset.LastActionUserId = UserId;
                    asset.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();

                    #region Delete MoneySafeTrxs

                    var safes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.AssetId == asset.Id && p.IsDeleted != true && p.SysK == SysK)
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

                    transaction.Commit();

                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "Assets",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", asset.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);

                    f.InsertIntoLog(
                        "Assets",
                        "شاشة الأصول الثابتة",
                        "حذف",
                        $"تم حذف الأصل: {asset.AssetName}",
                        null,
                        null,
                        asset.Id,
                        UserId,
                        null,
                        SysK
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception(string.Format(Messages.ErrorSavingAsset, ex.Message));
                }
            }
        }

        #endregion

        #region Categories

        public async Task<PagedResponse<DropDownVM<string>>> GetAllCategoriesAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.AssetCategories.Where(u => u.IsDeleted != true && u.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(x => x.CategoryName.Contains(search) || x.CategoryCode.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("CategoryName", sortingDto.Dir);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderBy(p => p.CreatedDate);
            }

            var rawData = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            var data = rawData.Select(p => new DropDownVM<string>
            {
                Id = p.Id,
                Name = p.CategoryName,
            }).ToList();

            return PagedResponse<DropDownVM<string>>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<AssetCategoryDTO> GetCategoryByIdAsync(string id)
        {
            var category = await Db.AssetCategories.FirstOrDefaultAsync(p =>
                p.Id == id &&
                p.SysK == SysK &&
                p.IsDeleted != true);

            if (category is null)
                throw new NotFoundException(Messages.ItemNotFound);

            return new AssetCategoryDTO
            {
                Id = category.Id,
                CategoryCode = category.CategoryCode,
                CategoryName = category.CategoryName,
                DefaultDepreciationRate = category.DefaultDepreciationRate,
                DefaultLifeMonths = category.DefaultLifeMonths,
                DepreciationMethod = category.DepreciationMethod,
                Notes = category.Notes
            };
        }

        public async Task AddEditCategoryAsync(AssetCategoryDTO dto)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    AssetCategory category;
                    bool isNew = string.IsNullOrEmpty(dto.Id);

                    if (isNew)
                    {
                        if (await ExistsCategoryByNameAsync(dto.CategoryName))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        category = new AssetCategory
                        {
                            Id = Guid.NewGuid().ToString(),
                            CategoryCode = dto.CategoryCode,
                            CategoryName = dto.CategoryName,
                            DefaultDepreciationRate = dto.DefaultDepreciationRate,
                            DefaultLifeMonths = dto.DefaultLifeMonths,
                            DepreciationMethod = dto.DepreciationMethod,
                            Notes = dto.Notes,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = dto.UserId,
                            IsDeleted = false,
                            SysK = SysK
                        };
                        Db.AssetCategories.Add(category);
                    }
                    else
                    {
                        category = await Db.AssetCategories.FirstOrDefaultAsync(p => p.Id == dto.Id && p.SysK == SysK);
                        if (category == null)
                            throw new NotFoundException(Messages.ItemNotFound);

                        if (await ExistsCategoryByNameAsync(dto.CategoryName, dto.Id))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        category.CategoryCode = dto.CategoryCode;
                        category.CategoryName = dto.CategoryName;
                        category.DefaultDepreciationRate = dto.DefaultDepreciationRate;
                        category.DefaultLifeMonths = dto.DefaultLifeMonths;
                        category.DepreciationMethod = dto.DepreciationMethod;
                        category.Notes = dto.Notes;
                        category.LastActionUserId = dto.UserId;
                        category.LastModifiedDate = DateTime.Now;
                    }

                    await Db.SaveChangesAsync();
                    transaction.Commit();

                    ServerChangeDTO change = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isNew ? ServerAction.Insert : ServerAction.Update,
                        tableName = "AssetCategories",
                        keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", category.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };
                    ServerChanges.SaveServerChanges(change);

                    f.InsertIntoLog(
                        "AssetCategories",
                        "شاشة تصنيفات الأصول",
                        isNew ? "إضافة" : "تعديل",
                        isNew ? $"تم إضافة تصنيف أصل جديد: {category.CategoryName}" : $"تم تعديل تصنيف الأصل: {category.CategoryName}",
                        null,
                        null,
                        category.Id,
                        dto.UserId,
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

        public async Task<bool> DeleteCategoryAsync(string categoryId)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var category = await Db.AssetCategories
                        .FirstOrDefaultAsync(p =>
                            p.Id == categoryId &&
                            p.SysK == SysK &&
                            p.IsDeleted != true);

                    if (category == null)
                        return false;

                    bool hasAssets = await Db.Assets.AnyAsync(x =>
                        x.CategoryId == categoryId &&
                        x.SysK == SysK &&
                        x.IsDeleted != true);

                    if (hasAssets)
                    {
                        throw new BadRequestException(Messages.ClassificationCantBeDeleted);
                    }

                    category.IsDeleted = true;
                    category.LastActionUserId = UserId;
                    category.LastModifiedDate = DateTime.Now;

                    int saved = await Db.SaveChangesAsync();
                    transaction.Commit();

                    if (saved > 0)
                    {
                        var serverChange = new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "AssetCategories",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", category.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        };

                        ServerChanges.SaveServerChanges(serverChange);

                        f.InsertIntoLog(
                            "AssetCategories",
                            "شاشة تصنيفات الأصول",
                            "حذف",
                            $"تم حذف تصنيف الأصل: {category.CategoryName}",
                            null,
                            null,
                            category.Id,
                            UserId,
                            null,
                            SysK
                        );

                        return true;
                    }

                    return false;
                }
                catch (BadRequestException)
                {
                    transaction.Rollback();
                    throw;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception(string.Format(Messages.ErrorDeletingAsset, ex.Message));
                }
            }
        }

        private async Task<bool> ExistsCategoryByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.AssetCategories
                .AnyAsync(p => p.CategoryName == name &&
                               p.IsDeleted != true &&
                               p.SysK == SysK &&
                               (excludeId == null || p.Id != excludeId));
        }
        
        public async Task<string> GetNextAssetCategoryCodeAsync()
        {
            int count = (await Db.AssetCategories
                .Where(x => x.SysK == SysK)
                .CountAsync()) + 1;
            
            return $"CAT-{count:D2}";
        }
        #endregion

        #region Helpers

        private static string GetStatusName(int status)
        {
            switch (status)
            {
                case 1: return Messages.Working;
                case 2: return Messages.underMaintainance;
                case 3: return Messages.excludedSold;
                default: return Messages.NotWorking;
            }
        }

        #endregion

        #region Depreciation Entries

        public async Task<int> CalculateMonthlyDepreciationAsync(int year, int month)
        {
            var serverChangeDTOs = new List<ServerChangeDTO>();

            using (var trans = Db.Database.BeginTransaction())
            {
                try
                {
                    var assets = await Db.Assets
                        .Include(x => x.AssetDepreciationEntries)
                        .Where(x => x.IsDeleted != true &&
                                    x.SysK == SysK &&
                                    x.Status == 1 &&
                                    (x.ServiceStartDate.Year < year || (x.ServiceStartDate.Year == year && x.ServiceStartDate.Month <= month))).ToListAsync();

                    int processedCount = 0;

                    foreach (var asset in assets)
                    {
                        bool alreadyCalculated = asset.AssetDepreciationEntries
                            .Any(e => e.PeriodYear == year && e.PeriodMonth == month && e.IsDeleted != true && e.SysK == SysK);

                        if (alreadyCalculated)
                            continue;

                        decimal currentAccDep = asset.AssetDepreciationEntries
                            .Where(e => e.IsDeleted != true && e.SysK == SysK)
                            .Sum(e => (decimal?)e.DepreciationAmount) ?? 0;

                        decimal depreciableBase = asset.TotalCost - asset.SalvageValue;

                        if (depreciableBase <= 0 || currentAccDep >= depreciableBase)
                            continue;

                        decimal monthlyDep = 0;
                        if (asset.LifeMonths > 0)
                        {
                            monthlyDep = Math.Round(depreciableBase / asset.LifeMonths, 4);
                        }
                        else if (asset.DepreciationRate > 0)
                        {
                            monthlyDep = Math.Round((asset.TotalCost * (asset.DepreciationRate / 100m)) / 12m, 4);
                        }

                        if (monthlyDep <= 0)
                            continue;

                        if (currentAccDep + monthlyDep > depreciableBase)
                        {
                            monthlyDep = depreciableBase - currentAccDep;
                        }

                        decimal newAccDep = currentAccDep + monthlyDep;
                        decimal netBookValue = asset.TotalCost - newAccDep;

                        var entry = new AssetDepreciationEntry
                        {
                            Id = Guid.NewGuid().ToString(),
                            SysK = SysK,
                            AssetId = asset.Id,
                            PeriodYear = year,
                            PeriodMonth = month,
                            DepreciationAmount = monthlyDep,
                            AccumulatedDepreciation = newAccDep,
                            NetBookValue = netBookValue,
                            IsPosted = false,
                            IsDeleted = false,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId
                        };

                        Db.AssetDepreciationEntries.Add(entry);

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "AssetDepreciationEntries",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", entry.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });

                        processedCount++;
                    }

                    await Db.SaveChangesAsync();
                    trans.Commit();

                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);

                    f.InsertIntoLog(
                        "AssetDepreciationEntries",
                        "احتساب الإهلاك الدوري",
                        "إضافة",
                        $"تم احتساب وتوليد الإهلاك لشهر {month}/{year} لعدد {processedCount} أصل",
                        null, null, null, UserId, SessionId, SysK
                    );

                    return processedCount;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw new Exception(string.Format(Messages.ErrorCalculatingAndGeneratingPeriodicDepreciation,ex.Message));
                }
            }
        }

        #endregion

        #region Disposals

        public async Task<bool> DisposeAssetAsync(AssetDisposalDTO dto)
        {
            var serverChangeDTOs = new List<ServerChangeDTO>();

            using (var trans = Db.Database.BeginTransaction())
            {
                try
                {
                    var asset = await Db.Assets
                        .Include(x => x.AssetDepreciationEntries)
                        .SingleOrDefaultAsync(x => x.Id == dto.AssetId && x.SysK == SysK && x.IsDeleted != true);

                    if (asset == null)
                        throw new NotFoundException(Messages.ItemNotFound);

                    if (asset.Status == 3)
                        throw new BadRequestException(Messages.AssetAlreadyExcluded);

                    decimal accDep = asset.AssetDepreciationEntries
                        .Where(x => x.IsDeleted != true && x.SysK == SysK)
                        .Sum(x => (decimal?)x.DepreciationAmount) ?? 0;

                    decimal costAtDisposal = asset.TotalCost;
                    decimal netBookValue = costAtDisposal - accDep;
                    decimal gainOrLoss = dto.SaleAmount - netBookValue;

                    if (string.IsNullOrEmpty(dto.Id))
                        dto.Id = Guid.NewGuid().ToString();

                    var disposal = new AssetDisposal
                    {
                        Id = dto.Id,
                        SysK = SysK,
                        AssetId = asset.Id,
                        DisposalDate = dto.DisposalDate,
                        DisposalType = dto.DisposalType,
                        SaleAmount = dto.SaleAmount,
                        CostAtDisposal = costAtDisposal,
                        AccumulatedDepAtDisposal = accDep,
                        NetBookValueAtDisposal = netBookValue,
                        GainOrLoss = gainOrLoss,
                        Notes = dto.Notes,
                        IsDeleted = false,
                        CreatedDate = DateTime.Now,
                        CreatedUserId = UserId
                    };

                    Db.AssetDisposals.Add(disposal);

                    asset.Status = 3;
                    asset.LastActionUserId = UserId;
                    asset.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();

                    #region Safe Transaction

                    if (dto.SaleAmount > 0 && !string.IsNullOrEmpty(dto.SafeId))
                    {
                        int nextNo = (await Db.tbl_MoneySafeTrxs
                            .Where(x => x.SysK == SysK)
                            .MaxAsync(x => (int?)x.No) ?? 0) + 1;

                        var safeTrx = new tbl_MoneySafeTrxs
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = nextNo,
                            ConstraintId = "1",
                            MoneyIn = dto.SaleAmount,
                            MoneyOut = 0,
                            AssetId = asset.Id,
                            CasherMachineId = MachineId,
                            Date = dto.DisposalDate,
                            Notes = $"توريد قيمة بيع أصل رقم {asset.AssetCode} ({asset.AssetName}) إلى الخزينة",
                            SafeId = dto.SafeId,
                            SessionId = SessionId,
                            UserId = UserId,
                            InsertDate = DateTime.Now,
                            IsDeleted = false,
                            SysK = SysK
                        };

                        Db.tbl_MoneySafeTrxs.Add(safeTrx);
                        await Db.SaveChangesAsync();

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

                    #endregion

                    trans.Commit();

                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Insert,
                        tableName = "AssetDisposals",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", disposal.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "Assets",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", asset.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);

                    f.InsertIntoLog(
                        "AssetDisposals",
                        "استبعاد الأصول الثابتة",
                        "استبعاد",
                        $"تم استبعاد الأصل {asset.AssetName} بقيمة بيع {dto.SaleAmount} وصافي ربح/خسارة {gainOrLoss}",
                        null, null, disposal.Id, UserId, SessionId, SysK
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw new Exception(string.Format(Messages.ErrorExcludingAsset,ex.Message));
                }
            }
        }

        #endregion
        #region Assets Report
        public async Task<ReportDTO> GetAssetsReportAsync(
            AssetSM sm,
            string search,
            SortingDto sortingDto,
            bool isArabic)
        {
            if (sm == null) sm = new AssetSM();

            var fromDateText = sm.FromPurchaseDate?.ToString("yyyy-MM-dd") ?? (isArabic ? "الكل" : "All");
            var toDateText = sm.ToPurchaseDate?.ToString("yyyy-MM-dd") ?? (isArabic ? "الكل" : "All");

            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var result = await GetAllAsync(dto, sm, sortingDto);
            var rows = result?.Data?.ToList() ?? new List<AssetVM>();

            string branchName = isArabic ? "كل الفروع" : "All Branches";
            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(b => b.Id == sm.BranchId.Value && b.SysK == SysK && b.IsDeleted != true);
                if (branch != null)
                    branchName = branch.branch_name;
            }

            string categoryName = isArabic ? "الكل" : "All";
            if (!string.IsNullOrWhiteSpace(sm.CategoryId))
            {
                var category = await Db.AssetCategories
                    .FirstOrDefaultAsync(c => c.Id == sm.CategoryId && c.SysK == SysK && c.IsDeleted != true);
                if (category != null)
                    categoryName = category.CategoryName;
            }

            string statusName = (sm.Status.HasValue && sm.Status.Value > 0)
                ? GetStatusName(sm.Status.Value)
                : (isArabic ? "الكل" : "All");

            var pairs = new Dictionary<string, object>
    {
        { "BranchName", branchName },
        { "CategoryName", categoryName },
        { "StatusName", statusName },
        { "FromDate", fromDateText },
        { "ToDate", toDateText },
        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
        { "TotalAssetsCost", (result?.Summary?.TotalAssetsCost ?? 0m).ToString("0.##") },
        { "TotalAccDep", (result?.Summary?.TotalAccumulatedDepreciation ?? 0m).ToString("0.##") },
        { "TotalNetVal", (result?.Summary?.TotalNetBookValue ?? 0m).ToString("0.##") }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "AssetsReport_AR.rpt" : "AssetsReport_EN.rpt",
                ReportTitle = isArabic ? "تقرير سجل الأصول الثابتة" : "Fixed Assets Register Report",
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion
    }
}