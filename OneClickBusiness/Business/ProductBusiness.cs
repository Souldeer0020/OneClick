using static OneClickBusiness.Business.DropDownBusiness;
using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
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

namespace OneClickBusiness.Business
{
    public class ProductBusiness : BaseService
    {
        ItemBusiness itemBusiness;
        Functions f;
        public ProductBusiness(UnitOfWork uow) : base(uow) { f = new Functions(uow.CS); itemBusiness = new ItemBusiness(uow.CS); }

        public int GetNextNo()
        {
            var query = Db.tbl_product
                .Where(p =>
                    p.SysK == SysK &&
                    p.IsAddition != true);

            if (!query.Any())
                return 1;

            return (query.Max(p => p.No) ?? 0) + 1;
        }

        public List<DropDownItem> GetUnits()
        {
            return Db.tbl_units
                .Where(p => p.IsDeleted != true && p.SysK == SysK)
                .Select(x => new DropDownItem
                {
                    Value = x.Id,
                    Text = x.Name
                })
                .ToList();
        }

        public List<DropDownItem> GetCategories()
        {
            return Db.tbl_categories
                .Where(p =>
                    p.IsDeleted != true &&
                    p.SysK == SysK)
                .Select(x => new DropDownItem
                {
                    Value = x.Id,
                    Text = x.category_name
                })
                .ToList();
        }

        public List<DropDownItem> GetAdditions()
        {
            return Db.tbl_product
                .Where(p =>
                    p.Deleted != true &&
                    p.IsDeleted != true &&
                    p.IsAddition == true &&
                    p.SysK == SysK)
                .Select(x => new DropDownItem
                {
                    Value = x.Id,
                    Text = x.Name
                })
                .ToList();
        }

        public List<DropDownItem> GetStores()
        {
            return Db.tbl_stores
                .Where(p =>
                    p.branch_id == BranchId &&
                    p.IsDeleted != true &&
                    p.SysK == SysK)
                .Select(x => new DropDownItem
                {
                    Value = x.Id,
                    Text = x.store_name
                })
                .ToList();
        }

        public List<DropDownItem> GetAllStores()
        {
            return Db.tbl_stores
                .Where(p =>
                    p.IsDeleted != true &&
                    p.SysK == SysK)
                .Select(x => new DropDownItem
                {
                    Value = x.Id,
                    Text = x.store_name
                })
                .ToList();
        }

        public async Task<PagedResponse<ProductsVM>> GetAllAsync(PaginationDTO dto, string categoryId = null, bool? isMultiSize = null, bool IsCalculateItemCost = false, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query =
                from p in Db.tbl_product
                join c in Db.tbl_categories.Where(c => c.SysK == SysK && c.IsDeleted != true) on p.Category_Id equals c.Id
                join m in Db.ItemsMenus.Where(c => c.SysK == SysK && c.IsDeleted != true) on c.MenuId equals m.Id into menuJoin
                from m in menuJoin.DefaultIfEmpty()
                where p.Deleted != true && p.IsDeleted != true && p.IsAddition != true && p.SysK == SysK && (string.IsNullOrEmpty(categoryId) || p.Category_Id == categoryId)
                select new ProductsVM
                {
                    Id = p.Id,
                    No = p.No,
                    Name = p.Name,
                    Barcode = p.Barcode,
                    ItemCost = p.PurchasePrice,
                    Price = p.PriceList,
                    UnitId = p.UnitId,
                    UnitName = p.tbl_units.Name,
                    CategoryName = c.category_name,
                    Menu = m != null ? m.Name : "",
                    ParentId = p.parent_Id
                };

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.Name.Contains(search) || p.UnitName.Contains(search) || p.CategoryName.Contains(search));
            }

            if (isMultiSize.HasValue)
            {
                query = isMultiSize.Value
                    ? query.Where(p => p.ParentId != null)
                    : query.Where(p => p.ParentId == null);
            }

            var totalCounts = await query.CountAsync();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                query = query.OrderByDescending(x => x.No);
            }

            var data = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            var lst = await Task.WhenAll(data.Select(async (row, index) => new ProductsVM
            {
                Id = row.Id,
                Barcode = row.Barcode,
                Index = ((dto.Page - 1) * dto.PageSize) + index + 1,
                No = row.No,
                Name = row.Name,
                Price = row.Price,
                UnitId = row.UnitId,
                UnitName = row.UnitName,
                CategoryName = row.CategoryName,
                ItemCost = IsCalculateItemCost ?  await itemBusiness.CalculateItemCost(row.Id, SysK) : 0,
                Menu = row.Menu,
                ParentId = row.ParentId
            }));

            return PagedResponse<ProductsVM>.Create(
                lst.ToList(),
                dto.Page,
                dto.PageSize,
                totalCounts
            );
        }

        public async Task<ProductDetailsVM> GetProductByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                throw new Exception(Messages.ItemMustBeSelectedFirst);

            var product = await Db.tbl_product
                .Where(p => p.Id == id && p.SysK == SysK && p.Deleted != true && p.IsDeleted != true)
                .FirstOrDefaultAsync();

            if (product == null)
                throw new Exception(Messages.ItemNotFound);

            var dto = new ProductDetailsVM
            {
                Id = product.Id,
                No = product.No ?? 1,
                Barcode = product.Barcode,
                Name = product.Name,
                PriceList = product.PriceList,
                PurchasePrice = product.PurchasePrice ?? 0,
                MinQuantity = product.MinQuantity,
                PointsCount = product.PointsCount,
                CategoryId = product.Category_Id,
                UnitId = product.UnitId,
                StockTypeIndex = product.StockTypeIndex,
                PartsCount = product.PartsCount,
                SpicyNormalPopUp = product.SpicyNormalPopUp,
                IsNotVisible = product.IsNotVisible,
                Notes = product.Notes,
                ImageLocation = product.ImagePath,
                ParentId = product.parent_Id
            };

            if (!string.IsNullOrEmpty(product.parent_Id))
            {
                dto.ParentName = await Db.tbl_products_parents
                    .Where(p => p.Id == product.parent_Id && p.SysK == SysK && p.IsDeleted != true)
                    .Select(p => p.Name)
                    .FirstOrDefaultAsync();
            }

            // ================== Components ==================
            if (product.StockTypeIndex != 0 && product.StockTypeIndex != 2)
            {
                dto.Components = await Db.tbl_product_components
                    .Where(c => c.Product_Id == id && c.SysK == SysK && c.IsDeleted != true)
                    .Select(c => new ProductComponentVM
                    {
                        ComponentId = c.Component_Id,
                        ComponentName = c.tbl_component.Name,
                        UnitId = c.UnitId,
                        UnitName = c.tbl_units.Name,
                        Quantity = c.Quantity
                    })
                    .ToListAsync();
            }

            // ================== Additions ==================
            dto.Additions = await Db.ProductAdditions
                .Where(a =>
                    a.ProductId == id &&
                    a.SysK == SysK &&
                    a.IsDeleted != true)
                .Select(a => new ProductAdditionVM
                {
                    AdditionId = a.ProductAdditionId,
                    AdditionName = Db.tbl_product
                        .Where(p =>
                            p.Id == a.ProductAdditionId &&
                            p.SysK == SysK &&
                            p.IsDeleted != true &&
                            p.Deleted != true)
                        .Select(p => p.Name)
                        .FirstOrDefault()
                })
                .ToListAsync();

            // ================== Open Balances ==================
            dto.OpenBalances = await Db.tbl_stock_open_balance
                .Where(b => b.ProductId == id && b.SysK == SysK && b.IsDeleted != true)
                .Select(b => new OpenBalanceVM
                {
                    StoreId = b.StoreId,
                    StoreName = b.tbl_stores.store_name,
                    Quantity = b.Quantity
                })
                .ToListAsync();

            // ================== Minimum Charge ==================
            var branch = await Db.tbl_branches
                .Where(b => b.Id == Uow.BranchId && b.IsDeleted != true && b.SysK == SysK)
                .FirstOrDefaultAsync();

            if (branch != null && branch.MinimumChargeItemId == id)
            {
                dto.IsMinCharge = true;
                dto.MinChargePrice2 = branch.MinimumChargePrice2 ?? 0;
                dto.MinChargePrice3 = branch.MinimumChargePrice3 ?? 0;
            }

            return dto;
        }

        public async Task<tbl_product> AddEditProductWithTransactionAsync(ProductDTO dto)
        {
            var serverChangesToSend = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction()) // غيرناش ده
            {
                try
                {
                    // ===== 1️⃣ Product =====
                    tbl_product obj = string.IsNullOrEmpty(dto.Id)
                        ? new tbl_product()
                        : Db.tbl_product.FirstOrDefault(p => p.Id == dto.Id && p.IsDeleted != true && p.Deleted != true && p.SysK == SysK);

                    bool isNew = string.IsNullOrEmpty(dto.Id);


                    obj.Barcode = dto.Barcode;
                    obj.Name = dto.Name;
                    obj.PriceList = dto.PriceList;
                    obj.PurchasePrice = dto.PurchasePrice;
                    obj.MinQuantity = dto.MinQuantity;
                    obj.PointsCount = dto.PointsCount;
                    obj.Category_Id = dto.CategoryId;
                    obj.UnitId = dto.UnitId;
                    obj.StockTypeIndex = dto.StockTypeIndex;
                    obj.PartsCount = dto.PartsCount;
                    obj.SpicyNormalPopUp = dto.SpicyNormalPopUp;
                    obj.IsNotVisible = dto.IsNotVisible;
                    obj.Notes = dto.Notes;
                    obj.ImagePath = dto.ImageLocation;

                    if (isNew)
                    {
                        obj.Id = Guid.NewGuid().ToString();
                        obj.SysK = SysK;
                        obj.Deleted = false;
                        obj.IsAddition = false;
                        obj.CreatedUserId = UserId;
                        obj.CreatedDate = DateTime.Now;

                        int? maxNo = Db.tbl_product
                            .Where(p => p.IsAddition != true && p.SysK == SysK)
                            .Select(p => p.No).DefaultIfEmpty(0).Max();
                        obj.No = maxNo + 1;

                        Db.tbl_product.Add(obj);

                        serverChangesToSend.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_product",
                            keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", obj.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK

                        });


                    }
                    else
                    {
                        obj.LastActionUserId = UserId;
                        obj.LastModifiedDate = DateTime.Now;

                        serverChangesToSend.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_product",
                            keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", obj.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK

                        });
                    }

                    await Db.SaveChangesAsync();

                    if (dto.StockTypeIndex == 0 || dto.StockTypeIndex == 2)
                    {
                        // ===== 2️⃣ Components =====
                        var existingComponentss = Db.tbl_product_components
                            .Where(p => p.Product_Id == obj.Id && p.SysK == SysK && p.IsDeleted != true)
                            .ToList();


                        foreach (var c in existingComponentss)
                        {

                            c.IsDeleted = true;
                            c.LastActionUserId = UserId;
                            c.LastModifiedDate = DateTime.Now;

                            serverChangesToSend.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
                                tableName = "tbl_product_components",
                                keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", c.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK

                            });

                        }
                    }
                    else
                    {
                        // ===== 2️⃣ Components =====
                        var existingComponents = Db.tbl_product_components
                            .Where(p => p.Product_Id == obj.Id && p.SysK == SysK && p.IsDeleted != true)
                            .ToList();
                        var dtoComponentIds = dto.Components.Select(c => c.ComponentId).ToList();

                        foreach (var c in existingComponents)
                        {
                            if (!dtoComponentIds.Contains(c.Component_Id))
                            {
                                c.IsDeleted = true;
                                c.LastActionUserId = UserId;
                                c.LastModifiedDate = DateTime.Now;

                                serverChangesToSend.Add(new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Delete,
                                    tableName = "tbl_product_components",
                                    keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", c.Id) },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK

                                });
                            }
                            else
                            {
                                var dtoC = dto.Components.First(x => x.ComponentId == c.Component_Id);
                                c.Quantity = dtoC.Quantity;
                                c.UnitId = dtoC.UnitId;
                                c.LastActionUserId = UserId;
                                c.LastModifiedDate = DateTime.Now;

                                serverChangesToSend.Add(new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Update,
                                    tableName = "tbl_product_components",
                                    keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", c.Id) },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK

                                });
                            }
                        }

                        foreach (var c in dto.Components.Where(x => !existingComponents.Any(y => y.Component_Id == x.ComponentId)))
                        {
                            var newComp = new tbl_product_components
                            {
                                Id = Guid.NewGuid().ToString(),
                                Product_Id = obj.Id,
                                Component_Id = c.ComponentId,
                                UnitId = c.UnitId,
                                Quantity = c.Quantity,
                                IsDeleted = false,
                                CreatedUserId = UserId,
                                CreatedDate = DateTime.Now,
                                SysK = SysK
                            };
                            Db.tbl_product_components.Add(newComp);

                            serverChangesToSend.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_product_components",
                                keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", newComp.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK

                            });
                        }
                    }


                    await Db.SaveChangesAsync();

                    // ===== 3️⃣ Additions =====
                    var existingAdditions = Db.ProductAdditions
                        .Where(p => p.ProductId == obj.Id && p.SysK == SysK && p.IsDeleted != true)
                        .ToList();
                    var dtoAdditionIds = dto.Additions.Select(a => a.AdditionId).ToList();

                    foreach (var a in existingAdditions)
                    {
                        if (!dtoAdditionIds.Contains(a.ProductAdditionId))
                        {
                            a.IsDeleted = true;
                            a.LastActionUserId = UserId;
                            a.LastModifiedDate = DateTime.Now;

                            serverChangesToSend.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
                                tableName = "ProductAdditions",
                                keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", a.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK

                            });
                        }
                    }

                    foreach (var a in dto.Additions.Where(x => !existingAdditions.Any(y => y.ProductAdditionId == x.AdditionId)))
                    {
                        var newAdd = new ProductAddition
                        {
                            Id = Guid.NewGuid().ToString(),
                            ProductId = obj.Id,
                            ProductAdditionId = a.AdditionId,
                            IsDeleted = false,
                            CreatedUserId = UserId,
                            CreatedDate = DateTime.Now,
                            SysK = SysK
                        };
                        Db.ProductAdditions.Add(newAdd);

                        serverChangesToSend.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "ProductAdditions",
                            keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", newAdd.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK

                        });
                    }

                    await Db.SaveChangesAsync();

                    // ===== 4️⃣ OpenBalances =====
                    var existingBalances = Db.tbl_stock_open_balance
                        .Where(p => p.ProductId == obj.Id && p.SysK == SysK && p.IsDeleted != true)
                        .ToList();
                    var dtoStoreIds = dto.OpenBalances.Select(x => x.StoreId).ToList();

                    foreach (var b in existingBalances)
                    {
                        if (!dtoStoreIds.Contains(b.StoreId))
                        {
                            b.IsDeleted = true;
                            b.LastActionUserId = UserId;
                            b.LastModifiedDate = DateTime.Now;

                            serverChangesToSend.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
                                tableName = "tbl_stock_open_balance",
                                keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", b.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK

                            });
                        }
                        else
                        {
                            var dtoB = dto.OpenBalances.First(x => x.StoreId == b.StoreId);
                            b.Quantity = dtoB.Quantity;
                            b.LastActionUserId = UserId;
                            b.LastModifiedDate = DateTime.Now;

                            serverChangesToSend.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_stock_open_balance",
                                keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", b.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK

                            });
                        }
                    }

                    foreach (var b in dto.OpenBalances.Where(x => !existingBalances.Any(y => y.StoreId == x.StoreId)))
                    {
                        var newBal = new tbl_stock_open_balance
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = f.getMax("tbl_stock_open_balance", "No"),
                            ProductId = obj.Id,
                            UnitId = obj.UnitId,
                            StoreId = b.StoreId,
                            Quantity = b.Quantity,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            IsDeleted = false,
                            SysK = SysK
                        };
                        Db.tbl_stock_open_balance.Add(newBal);

                        serverChangesToSend.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_stock_open_balance",
                            keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", newBal.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK

                        });
                    }

                    await Db.SaveChangesAsync();

                    // ===== 5️⃣ Minimum Charge =====
                    if (dto.IsMinCharge)
                    {
                        var branch = Db.tbl_branches.FirstOrDefault(x =>
                                        x.Id == Uow.BranchId &&
                                        x.SysK == SysK &&
                                        x.IsDeleted != true);
                        branch.MinimumChargeItemId = obj.Id;
                        branch.MinimumChargePrice1 = obj.PriceList;
                        branch.MinimumChargePrice2 = dto.MinChargePrice2;
                        branch.MinimumChargePrice3 = dto.MinChargePrice3;
                        branch.LastActionUserId = UserId;
                        branch.LastModifiedDate = DateTime.Now;

                        serverChangesToSend.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_branches",
                            keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", branch.Id.ToString()) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK

                        });

                        await Db.SaveChangesAsync();
                    }

                    // ===== 6️⃣ Commit Transaction =====
                    transaction.Commit();

                    // ===== 7️⃣ إرسال ServerChanges بعد التأكيد =====
                    foreach (var sc in serverChangesToSend)
                    {
                        ServerChanges.SaveServerChanges(sc);
                    }

                    f.InsertIntoLog(
                                   "tbl_product",
                                   "شاشة الاصناف",
                                   isNew ? "إضافة" : "تعديل",
                                   $"تم {(isNew ? "إضافة" : "تعديل")} السجل رقم {obj.No}",
                                   null,
                                   null,
                                   obj.Id,
                                   UserId,
                                   null, // لو فيه sessionId ممكن تحطه هنا
                                   SysK
                               );

                    return obj;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteProductAsync(string productId)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var serverChangesToSend = new List<ServerChangeDTO>();

                    // جلب المنتج
                    var product = await Db.tbl_product
                        .FirstOrDefaultAsync(p =>
                            p.Id == productId &&
                            (p.Deleted != true && p.IsDeleted != true) &&
                            p.SysK == SysK);

                    if (product == null)
                        throw new BadRequestException(Messages.ItemNotFound);

                    // التحقق من وجود معاملات مرتبطة
                    bool hasTransactions = await Db.tbl_sale_bill_transactions
                        .AnyAsync(p => p.Product_Id == productId && p.IsDeleted != true && p.SysK == SysK);

                    if (hasTransactions)
                        throw new BadRequestException(Messages.ItemCannotDeleteHasTransactions);

                    // =========================
                    // Product Components
                    // =========================
                    var components = await Db.tbl_product_components
                        .Where(x =>
                            x.Product_Id == productId &&
                            x.SysK == SysK &&
                            x.IsDeleted != true)
                        .ToListAsync();

                    foreach (var item in components)
                    {
                        item.IsDeleted = true;
                        item.LastActionUserId = UserId;
                        item.LastModifiedDate = DateTime.Now;

                        serverChangesToSend.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_product_components",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", item.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // =========================
                    // Product Additions
                    // =========================
                    var additions = await Db.ProductAdditions
                        .Where(x =>
                            x.ProductId == productId &&
                            x.SysK == SysK &&
                            x.IsDeleted != true)
                        .ToListAsync();

                    foreach (var item in additions)
                    {
                        item.IsDeleted = true;
                        item.LastActionUserId = UserId;
                        item.LastModifiedDate = DateTime.Now;

                        serverChangesToSend.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "ProductAdditions",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", item.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // =========================
                    // Open Balances
                    // =========================
                    var balances = await Db.tbl_stock_open_balance
                        .Where(x =>
                            x.ProductId == productId &&
                            x.SysK == SysK &&
                            x.IsDeleted != true)
                        .ToListAsync();

                    foreach (var item in balances)
                    {
                        item.IsDeleted = true;
                        item.LastActionUserId = UserId;
                        item.LastModifiedDate = DateTime.Now;

                        serverChangesToSend.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_stock_open_balance",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", item.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // =========================
                    // Product
                    // =========================
                    product.Deleted = true;
                    product.IsDeleted = true;
                    product.LastModifiedDate = DateTime.Now;
                    product.LastActionUserId = UserId;

                    serverChangesToSend.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_product",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", product.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    await Db.SaveChangesAsync();

                    transaction.Commit();

                    // إرسال ServerChanges بعد نجاح الـ Commit
                    foreach (var sc in serverChangesToSend)
                    {
                        ServerChanges.SaveServerChanges(sc);
                    }

                    // Log
                    f.InsertIntoLog(
                        "tbl_product",
                        "شاشة المنتجات",
                        "حذف",
                        $"تم حذف المنتج رقم {product.No}",
                        null,
                        null,
                        product.Id,
                        UserId,
                        null,
                        SysK
                    );

                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> UpdatePricesByCategoryAsync(string categoryId, decimal? percent, decimal? value)
        {
            if (string.IsNullOrEmpty(categoryId))
                throw new BadRequestException(Messages.CategorySelectionRequired);

            var serverChanges = new List<ServerChangeDTO>();

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var items = await Db.tbl_product
                        .Where(p => p.Category_Id == categoryId && p.IsDeleted != true && p.Deleted != true && p.SysK == SysK)
                        .ToListAsync();

                    if (!items.Any())
                        return false;

                    foreach (var item in items)
                    {

                        if (percent.HasValue && percent.Value != 0)
                        {
                            item.PriceList += (percent.Value * item.PriceList / 100);
                        }
                        else if (value.HasValue && value.Value != 0)
                        {
                            item.PriceList += value.Value;
                        }
                       
                        item.LastModifiedDate = DateTime.Now;
                        item.LastActionUserId = UserId;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_product",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", item.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // 🔥 بعد Commit فقط
                    foreach (var sc in serverChanges)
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

        public async Task<bool> UpdatePricesByBillAsync(int billNo, decimal? percent, decimal? value)
        {
            var serverChanges = new List<ServerChangeDTO>();

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var bill = await Db.tbl_purchase_bills
                        .FirstOrDefaultAsync(p =>
                            p.No == billNo &&
                            p.IsDeleted != true &&
                            p.Is_Refund != true &&
                            p.SysK == SysK);

                    if (bill == null)
                        throw new NotFoundException(Messages.InvoiceNumberNotFound);

                    var txs = await Db.tbl_Purchase_Bill_Transactions
                        .Where(p => p.Bill_Id == bill.Id && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    if (!txs.Any())
                        return false;

                    foreach (var tx in txs)
                    {
                        var item = await Db.tbl_product
                            .FirstOrDefaultAsync(p => p.Id == tx.ItemId && p.Deleted != true && p.IsDeleted != true && p.SysK == SysK);

                        if (item == null)
                            continue;

                 
                        if (percent.HasValue && percent.Value != 0)
                        {
                            item.PriceList += (percent.Value * item.PriceList / 100);
                        }
                        else if (value.HasValue && value.Value != 0)
                        {
                            item.PriceList += value.Value;
                        }
            

                        item.LastModifiedDate = DateTime.Now;
                        item.LastActionUserId = UserId;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_product",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", item.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    foreach (var sc in serverChanges)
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

        public async Task<bool> UpdateOrderAsync(string productId, int orderNo)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var product = await Db.tbl_product.FirstOrDefaultAsync(p =>
                        p.Id == productId &&
                        p.IsDeleted != true &&
                        p.Deleted != true &&
                        p.SysK == SysK);

                    if (product == null)
                        throw new NotFoundException(Messages.ItemNotFound);

                    product.No = orderNo;
                    product.LastModifiedDate = DateTime.Now;
                    product.LastActionUserId = UserId;

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_product",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", product.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    f.InsertIntoLog(
                        "tbl_product",
                        "شاشة الأصناف",
                        "تعديل ترتيب",
                        $"تم تعديل ترتيب الصنف {product.Name} إلى {orderNo}",
                        null,
                        null,
                        product.Id,
                        UserId,
                        null,
                        SysK);

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<int> GetCountProductsByCategoryId(string categoryId)
        {
            return await Db.tbl_product.Where(p =>
                            p.Deleted != true &&
                            p.IsDeleted != true &&
                            p.SysK == SysK &&
                            p.Category_Id == categoryId)
                            .CountAsync();
        }

        public async Task<List<MainAdditionProduct>> GetProductAdditions(string id)
        {
            // الإضافات الأساسية المرتبطة بالصنف
            var additions = await (
                from pa in Db.ProductAdditions
                join p in Db.tbl_product on pa.ProductAdditionId equals p.Id
                where pa.ProductId == id
                      && pa.IsDeleted != true
                      && p.IsDeleted != true
                      && pa.SysK == SysK
                      && p.SysK == SysK
                select new MainAdditionProduct
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.PriceList.ToString()
                }
            ).ToListAsync();


            var additionIds = additions.Select(x => x.Id).ToList();

            // الإضافات الفرعية لكل إضافة أساسية
            var subAdditions = await (
                from pa in Db.ProductAdditions
                join p in Db.tbl_product on pa.AdditionId equals p.Id
                where additionIds.Contains(pa.ProductId)
                      && pa.IsDeleted != true
                      && p.IsDeleted != true
                      && pa.SysK == SysK
                      && p.SysK == SysK
                select new
                {
                    ParentId = pa.ProductId,
                    Item = new SubAdditionProduct
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.PriceList.ToString()
                    }
                }
            ).ToListAsync();


            foreach (var item in additions)
            {
                item.SubAddition = subAdditions
                    .Where(x => x.ParentId == item.Id)
                    .Select(x => x.Item)
                    .ToList();
            }


            return additions;
        }
        #region Products Report
        public async Task<ReportDTO> GetProductsReportAsync(
            string search,
            string categoryId,
            bool? isMultiSize,
            bool isCalculateItemCost,
            SortingDto sortingDto,
            bool isArabic)
        {
            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var result = await GetAllAsync(dto, categoryId, isMultiSize, isCalculateItemCost, sortingDto);
            var rows = result?.Data?.ToList() ?? new List<ProductsVM>();

            string categoryName = isArabic ? "كل الأقسام" : "All Categories";
            if (!string.IsNullOrWhiteSpace(categoryId))
            {
                var category = await Db.tbl_categories
                    .FirstOrDefaultAsync(c => c.Id == categoryId && c.SysK == SysK && c.IsDeleted != true);
                if (category != null)
                    categoryName = category.category_name;
            }

            string multiSizeText = isArabic ? "الكل" : "All";
            if (isMultiSize.HasValue)
            {
                multiSizeText = isMultiSize.Value
                    ? (isArabic ? "متعدد الأحجام" : "Multi-Size")
                    : (isArabic ? "حجم واحد" : "Single Size");
            }

            var pairs = new Dictionary<string, object>
    {
        { "CategoryName", categoryName },
        { "MultiSizeText", multiSizeText },
        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
        { "TotalCount", rows.Count.ToString() }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "ProductsReport_AR.rpt" : "ProductsReport_EN.rpt",
                ReportTitle = isArabic ? "تقرير قائمة المنتجات" : "Products List Report",
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion

    }

}