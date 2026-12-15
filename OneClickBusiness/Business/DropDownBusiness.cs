using System.Collections.Generic;
using OneClickBusiness.Resources;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using System.Globalization;
using OneClickBusiness.VM;
using OneClickData.Models;
using System.Data.Entity;
using System.Linq;
using System;

namespace OneClickBusiness.Business
{
    public class DropDownBusiness : BaseService
    {
        MoneySafesBusiness _moneySafesBusiness;
        MenuhatBusiness.ComponentBusiness _componentBusiness;
        public DropDownBusiness(UnitOfWork uow) : base(uow)
        {
            _moneySafesBusiness = new MoneySafesBusiness(uow);
            _componentBusiness = new MenuhatBusiness.ComponentBusiness(uow.CS);

        }

        public class DropDownItem
        {
            public string Value { get; set; }
            public string Text { get; set; }
        }

        public class DropDownItemInt
        {
            public int Value { get; set; }
            public string Text { get; set; }
        }

        public List<DropDownVM<string>> MainUnitsAsync()
        {
            return Db.tbl_units.Where(p =>
            p.SysK == SysK &&
            p.IsDeleted != true &&
            p.IsMainUnit == true)
                .OrderBy(p => p.Name)
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.Name })
                .ToList();
        }

        public List<DropDownVM<string>> LoadAllUnitsAsync()
        {
            return (from p in base.Db.tbl_units
                    where p.SysK == SysK && p.IsDeleted != (bool?)true
                    orderby p.Name
                    select p into x
                    select new DropDownVM<string>
                    {
                        Id = x.Id,
                        Name = x.Name
                    }).ToList();
        }

        public List<DropDownVM<string>> LoadEmployessAsync(int? branchId = null)
        {
            return (from p in base.Db.tbl_employees
                    where p.SysK == SysK
                          && (!branchId.HasValue || p.BranchID == branchId.Value)
                          && p.Deleted != (bool?)true
                          && p.IsDeleted != (bool?)true
                          && p.NotActive != true
                    orderby p.EmpName
                    select p into x
                    select new DropDownVM<string>
                    {
                        Id = x.Id,
                        Name = x.EmpName
                    }).ToList();
        }

        public List<DropDownVM<string>> LoadAllSizes()
        {
            return (from p in base.Db.tbl_sizes
                    where p.SysK == SysK && p.IsDeleted != (bool?)true
                    orderby p.OrderNo
                    select p into x
                    select new DropDownVM<string>
                    {
                        Id = x.Id,
                        Name = x.SizeName
                    }).ToList();
        }

        public List<DropDownVM<string>> GetProductSuggestions(string term, int take = 10)
        {
            // For Security
            if (take > 50) take = 20;

            if (string.IsNullOrWhiteSpace(term))
                return new List<DropDownVM<string>>();

            return Db.tbl_product
                .Where(p => p.SysK == SysK &&
                            p.IsDeleted != true && p.Deleted != true &&
                            p.Name.Contains(term))
                .OrderBy(p => p.Name)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .Take(take)
                .ToList();
        }

        public List<DropDownVM<string>> GetComponentSuggestions(string term, int take = 10)
        {
            // For Security
            if (take > 50) take = 20;

            if (string.IsNullOrWhiteSpace(term))
                return new List<DropDownVM<string>>();

            return Db.tbl_component
                .Where(c => c.SysK == SysK &&
                            c.IsDeleted != true &&
                            c.Name.Contains(term))
                .OrderBy(c => c.Name)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .Take(take)
                .ToList();
        }

        public List<DropDownVM<string>> GetBarcodeComponentsSuggestions(string term, int take = 10)
        {
            // For Security
            if (take > 50) take = 20;

            if (string.IsNullOrWhiteSpace(term))
                return new List<DropDownVM<string>>();

            return Db.tbl_component
                .Where(c => c.SysK == SysK &&
                            c.IsDeleted != true &&
                            c.Barcode.Contains(term))
                .OrderBy(c => c.Barcode)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.Barcode
                })
                .Take(take)
                .ToList();
        }

        public List<DropDownVM<string>> GetBarcodeProductsSuggestions(string term, int take = 10)
        {
            // For Security
            if (take > 50) take = 20;

            if (string.IsNullOrWhiteSpace(term))
                return new List<DropDownVM<string>>();

            return Db.tbl_product
                .Where(c => c.SysK == SysK &&
                            c.IsDeleted != true &&
                            c.Barcode.Contains(term))
                .OrderBy(c => c.Barcode)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.Barcode
                })
                .Take(take)
                .ToList();
        }

        public List<ProductSaleScreenVM> LoadAllProducts(string categoryId = null, string barcode = null, bool? isPurchasePrice = false)
        {
            var query = Db.tbl_product.AsNoTracking()
                .Where(p =>
                    p.SysK == SysK &&
                    p.IsDeleted != true &&
                    p.Deleted != true &&
                    p.IsNotVisible != true &&
                    p.IsAddition != true &&
                    p.tbl_categories.isVisable != false);

            if (!string.IsNullOrEmpty(categoryId))
                query = query.Where(p => p.Category_Id == categoryId);

            if (!string.IsNullOrEmpty(barcode))
                query = query.Where(p => p.Barcode.Contains(barcode));

            return query
                .OrderBy(p => p.Name)
                .Select(x => new ProductSaleScreenVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    UnitId = x.UnitId,
                    Price = isPurchasePrice ?? false ? x.PurchasePrice ?? 0 : x.PriceList,
                    PartsCount = x.PartsCount,
                    SpicyNormalPopUp = x.SpicyNormalPopUp,
                    HasAdditions = x.ProductAdditions1.Any(a => a.IsDeleted != true)
                })
                .ToList();
        }

        public List<DropDownVM<string>> LoadAllBarcodeProducts(string CategoryId = null)
        {
            return Db.tbl_product.Where(p =>
            p.SysK == SysK &&
            (string.IsNullOrEmpty(CategoryId) || p.Category_Id == CategoryId) &&
            p.Deleted != true && p.IsDeleted != true && p.IsAddition != true
            )
                .OrderBy(p => p.Barcode)
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.Barcode })
                .ToList();
        }

        public List<DropDownVM<string>> LoadAllBarcodeComponents(string CategoryId = null)
        {
            return Db.tbl_component.Where(p =>
            p.SysK == SysK &&
            (string.IsNullOrEmpty(CategoryId) || p.CategoryId == CategoryId) &&
            p.IsDeleted != true
            )
                .OrderBy(p => p.Barcode)
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.Barcode })
                .ToList();
        }

        public List<DropDownVM<string>> LoadTableCategoryAsync()
        {
            return (from p in base.Db.TablesCategories
                    where p.SysK == SysK && p.IsDeleted != (bool?)true
                    orderby p.Name
                    select p into x
                    select new DropDownVM<string>
                    {
                        Id = x.Id,
                        Name = x.Name
                    }).ToList();
        }

        public List<DropDownVM<string>> LoadTableCategoryBranch(int branch)
        {
            return (from p in base.Db.TablesCategories
                    where p.SysK == SysK && p.BranchId == branch && p.IsDeleted != (bool?)true
                    orderby p.Name
                    select p into x
                    select new DropDownVM<string>
                    {
                        Id = x.Id,
                        Name = x.Name
                    }).ToList();
        }

        public List<ItemUnitPriceVM> LoadAdditions()
        {
            return Db.tbl_product.Where(p =>
            p.SysK == SysK &&
            p.IsDeleted != true &&
            p.IsAddition == true &&
            p.Deleted != true)
                .OrderBy(p => p.Name)
                .Select(x => new ItemUnitPriceVM { Id = x.Id, Name = x.Name, Price = x.PriceList })
                .ToList();
        }

        public List<DropDownVM<int>> LoadItemMenues()
        {
            return Db.ItemsMenus
                .Where(p => p.SysK == SysK && p.IsDeleted != true)
                .OrderBy(p => p.Name)
                .Select(x => new DropDownVM<int>
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToList();
        }

        public List<DropDownVM<string>> LoadStockTransferNo()
        {
            // أولًا جلب البيانات من قاعدة البيانات
            var transfers = Db.tble_stock_transfers
                .Where(p => p.SysK == SysK && p.IsDeleted != true)
                .OrderBy(p => p.No)
                .ToList(); // جلب البيانات إلى الذاكرة

            // الآن تحويل رقم الفاتورة إلى string بعد الجلب
            return transfers
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.No.HasValue ? x.No.Value.ToString() : ""
                })
                .ToList();
        }

        public List<DropDownVM<string>> LoadDeliveryMen(bool? isSaleScreen = null, int? branchId = null)
        {
            var query = Db.tbl_deliverymen.Where(p => p.SysK == SysK && p.IsDeleted != true);

            if (branchId.HasValue)
                query = query.Where(p => p.BranchId == branchId.Value);

            if (isSaleScreen == true)
                query = query.Where(p => p.Availabe == true);

            return query.OrderBy(p => p.de_name)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.de_name
                }).ToList();
        }

        public List<DeliveryAreaCostVM> LoadDeliveryAreaCosts()
        {
            return Db.DeliveryAreaCosts.Where(p =>
            p.SysK == SysK &&
            p.IsDeleted != true)
                .OrderBy(p => p.No)
                .Select(x => new DeliveryAreaCostVM { Id = x.Id, No = x.No, Name = x.AreaName, Cost = x.DeliveryCost }).ToList();
        }

        public List<DropDownVM<string>> LoadCategories(int? menuId = null, bool? isSaleScreen = null)
        {

            var query = Db.tbl_categories.Where(p =>
                p.SysK == SysK &&
                p.IsDeleted != true &&
                (menuId == null || p.MenuId == menuId)
            );

            if (isSaleScreen == true)
            {
                query = query.Where(p => p.isVisable == true && p.Is_Additions == false);
            }

            return query
                .OrderBy(p => p.category_name)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.category_name,
                })
                .ToList();

        }

        public List<ItemUnitPriceVM> LoadComponents(string categoryId = null, string barcode = null, bool? isPurchasePrice = false)
        {
            var query = Db.tbl_component.AsNoTracking()
                .Where(p =>
                    p.SysK == SysK &&
                    p.IsDeleted != true);

            if (!string.IsNullOrEmpty(categoryId))
                query = query.Where(p => p.CategoryId == categoryId);

            if (!string.IsNullOrEmpty(barcode))
                query = query.Where(p => p.Barcode == barcode);

            return query
                .OrderBy(p => p.Name)
                .Select(x => new ItemUnitPriceVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    Price = isPurchasePrice ?? false ? x.PurchasePrice ?? 0 : x.Price ?? 0,
                })
                .ToList();
        }

        public List<DropDownVM<string>> LoadComponentCategories()
        {
            return Db.tbl_ComponentCategories.Where(p =>
            p.SysK == SysK &&
            p.IsDeleted != true)
                .OrderBy(p => p.Name)
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.Name }).ToList();
        }

        public List<DropDownVM<string>> LoadUsers(bool includeAdmin = true)
        {
            return Db.tbl_users.Where(p =>
            p.SysK == SysK &&
            p.IsDeleted != true && (includeAdmin || p.Is_Admin != true))
                .OrderBy(p => p.user_name)
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.user_name }).ToList();
        }

        public List<DropDownVM<string>> LoadStores(int? branchId = null)
        {
            return Db.tbl_stores
                .Where(p =>
                    p.SysK == SysK &&
                    p.IsDeleted != true &&
                    (!branchId.HasValue || p.branch_id == branchId.Value)
                )
                .OrderBy(p => p.store_name)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.store_name
                })
                .ToList();
        }

        public List<DropDownVM<string>> LoadStoreByBranch(int? branchId = null)
        {
            var query = Db.tbl_stores.Where(p =>
            p.SysK == SysK &&
           (p.IsDeleted == false || p.IsDeleted == null) &&
            p.branch_id == branchId);

            return query
                .OrderBy(p => p.store_name)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.store_name
                })
                .ToList();
        }

        public List<DropDownVM<int>> LoadBranches(int? branchId = null)
        {
            var query = Db.tbl_branches.Where(p =>
                p.SysK == SysK &&
                p.IsDeleted != true
            );

            if (branchId.HasValue && branchId > 0)
                query = query.Where(p => p.Id == branchId.Value);

            return query
                .OrderBy(p => p.branch_name)
                .Select(x => new DropDownVM<int>
                {
                    Id = x.Id,
                    Name = x.branch_name
                })
                .ToList();
        }

        public List<DropDownVM<string>> LoadAllHalls(int? branchId = null)
        {
            return Db.TablesCategories.Where(p =>
            p.SysK == SysK &&
            p.IsDeleted != true && (branchId == null || p.BranchId == branchId))
                .OrderBy(p => p.Name)
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.Name }).ToList();
        }
        
        public List<DropDownVM<string>> LoadExpensesSide()
        {
            return Db.tbl_expences_sides.Where(p =>
            p.SysK == SysK &&
            p.IsDeleted != true)
                .OrderBy(p => p.side_name)
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.side_name }).ToList();
        }

        public List<DropDownVM<string>> LoadAllClients(int? branchId = null)
        {
            var query = Db.tbl_clients.Where(p =>
                p.SysK == SysK &&
                p.Is_Deleted != true &&
                p.IsDeleted != true &&
                p.Is_customer == true
            );

            // فلترة اختيارية بالفرع
            if (branchId.HasValue && branchId > 0)
                query = query.Where(p => p.branch_id == branchId.Value);

            return query
                .OrderBy(p => p.client_name)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.client_name
                })
                .ToList();
        }

        public List<DropDownVM<string>> LoadAllSupplier(int? branchId = null)
        {
            var query = Db.tbl_clients.Where(p =>
                p.SysK == SysK &&
                p.Is_Deleted != true &&
                p.IsDeleted != true &&
                p.Is_vendor == true
            );

            // فلترة اختيارية بالفرع
            if (branchId.HasValue && branchId > 0)
                query = query.Where(p => p.branch_id == branchId.Value);

            return query
                .OrderBy(p => p.client_name)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.client_name
                })
                .ToList();
        }

        public async Task<List<DropDownVM<string>>> GetItemUnitsAsync(tbl_product item = null, string itemId = null)
        {
            item = item ?? await Db.tbl_product.Where(p => p.Id == itemId && p.IsAddition != true && p.IsDeleted != true && p.Deleted != true && p.SysK == SysK).FirstOrDefaultAsync();

            if (item == null)
                return new List<DropDownVM<string>>();

            string ITemUnitId = item.UnitId;
            string itemPArentId = item.tbl_units.ParentUnitId;
            if (itemPArentId == null)
            {
                itemPArentId = ITemUnitId;
            }
            var unitsId = Db.tbl_units
                            .Where(p => p.IsDeleted != true && (p.ParentUnitId == itemPArentId || p.Id == itemPArentId) && p.SysK == SysK)
                            .Select(x => x.Id)
                            .Distinct()
                            .ToList();

            return await Db.tbl_units.Where(p => p.IsDeleted != true && unitsId.Contains(p.Id) && p.SysK == SysK)
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.Name }).ToListAsync();
        }

        public async Task<List<ItemUnitPriceVM>> GetItemUnitsWithPriceAsync(tbl_product item = null, string itemId = null, bool? isPurchasePrice = false)
        {
            item = item ?? await Db.tbl_product.Where(p => p.Id == itemId && p.IsAddition != true && p.IsDeleted != true && p.Deleted != true && p.SysK == SysK).FirstOrDefaultAsync();

            if (item == null)
                return new List<ItemUnitPriceVM>();

            string ITemUnitId = item.UnitId;
            string itemPArentId = item.tbl_units.ParentUnitId;
            if (itemPArentId == null)
            {
                itemPArentId = ITemUnitId;
            }

            var unitsId = Db.tbl_units.Where(p => p.IsDeleted != true && (p.ParentUnitId == itemPArentId || p.Id == itemPArentId) && p.SysK == SysK).Select(x => x.Id).Distinct().ToList();
            var units = await Db.tbl_units.Where(p => p.IsDeleted != true && unitsId.Contains(p.Id) && p.SysK == SysK).Select(x => new { x.Id, x.Name, x.QuantityFromParent }).ToListAsync();
            var result = new List<ItemUnitPriceVM>();

            var currentUnit = item.tbl_units;

            // عامل الوحدة الحالية بالنسبة للأساسية
            var currentFactor = currentUnit.QuantityFromParent ?? 1m;

            var currentPrice = (isPurchasePrice ?? true ? item.PurchasePrice ?? 0 : item.PriceList) / currentFactor;

            foreach (var unit in units)
            {
                var factor = unit.QuantityFromParent ?? 1m;

                var price = currentPrice * factor;

                result.Add(new ItemUnitPriceVM
                {
                    Id = unit.Id,
                    Name = unit.Name,
                    Price = price
                });
            }
            return result;
        }

        public async Task<List<DropDownVM<string>>> GetComponentUnitsAsync(tbl_component component = null, string componentId = null)
        {
            component = component ?? await Db.tbl_component.Where(p => p.Id == componentId && p.IsDeleted != true && p.SysK == SysK).FirstOrDefaultAsync();

            if (component == null)
                return new List<DropDownVM<string>>();

            string ITemUnitId = component.UnitId;
            string itemPArentId = component.tbl_units.ParentUnitId;
            if (itemPArentId == null)
            {
                itemPArentId = ITemUnitId;
            }
            var unitsId = Db.tbl_units.Where(p => p.IsDeleted != true && (p.ParentUnitId == itemPArentId || p.Id == itemPArentId) && p.SysK == SysK).Select(x => x.Id).Distinct().ToList();
            return await Db.tbl_units.Where(p => p.IsDeleted != true && unitsId.Contains(p.Id) && p.SysK == SysK)
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.Name }).ToListAsync();
        }

        public async Task<List<ItemUnitPriceVM>> GetComponentUnitsWithPriceAsync(tbl_component component = null, string componentId = null, bool? isPurchasePrice = false)
        {
            component = component ?? await Db.tbl_component.Where(p => p.Id == componentId && p.IsDeleted != true && p.SysK == SysK).FirstOrDefaultAsync();

            if (component == null)
                return new List<ItemUnitPriceVM>();

            string ITemUnitId = component.UnitId;
            string itemPArentId = component.tbl_units.ParentUnitId;
            if (itemPArentId == null)
            {
                itemPArentId = ITemUnitId;
            }
            var unitsId = Db.tbl_units.Where(p => p.IsDeleted != true && (p.ParentUnitId == itemPArentId || p.Id == itemPArentId) && p.SysK == SysK).Select(x => x.Id).Distinct().ToList();
            var units = await Db.tbl_units.Where(p => p.IsDeleted != true && unitsId.Contains(p.Id) && p.SysK == SysK).Select(x => new { x.Id, x.Name, x.QuantityFromParent }).ToListAsync();
            var result = new List<ItemUnitPriceVM>();

            var currentUnit = component.tbl_units;

            // عامل الوحدة الحالية بالنسبة للأساسية
            var currentFactor = currentUnit.QuantityFromParent ?? 1m;

            // نحول السعر للوحدة الأساسية
            //var basePrice = component.Price.Value / currentFactor;
            var basePrice = (isPurchasePrice ?? true ? component.PurchasePrice.Value : component.Price ?? 0) / currentFactor;

            foreach (var unit in units)
            {
                var factor = unit.QuantityFromParent ?? 1m;

                var price = basePrice * factor;

                result.Add(new ItemUnitPriceVM
                {
                    Id = unit.Id,
                    Name = unit.Name,
                    Price = price
                });
            }

            return result;
        }

        public async Task<List<ItemUnitPriceVM>> GetComponentUnitsWithItemCostAsync(tbl_component component = null, string componentId = null)
        {
            component = component ?? await Db.tbl_component.Where(p => p.Id == componentId && p.IsDeleted != true && p.SysK == SysK).FirstOrDefaultAsync();

            if (component == null)
                return new List<ItemUnitPriceVM>();

            string ItemUnitId = component.UnitId;
            string itemParentId = component.tbl_units.ParentUnitId;
            if (itemParentId == null)
            {
                itemParentId = ItemUnitId;
            }
            var unitsId = (await Db.tbl_units.Where(p => p.IsDeleted != true && (p.ParentUnitId == itemParentId || p.Id == itemParentId) && p.SysK == SysK).Select(x => x.Id).ToListAsync()).Distinct();
            var units = await Db.tbl_units.Where(p => p.IsDeleted != true && unitsId.Contains(p.Id) && p.SysK == SysK).Select(x => new { x.Id, x.Name, x.QuantityFromParent }).ToListAsync();
            var result = new List<ItemUnitPriceVM>();

            var currentUnit = component.tbl_units;

            // عامل الوحدة الحالية بالنسبة للأساسية
            var currentFactor = currentUnit.QuantityFromParent ?? 1m;

            // نحول السعر للوحدة الأساسية

            var basePrice = (await _componentBusiness.CalculateComponentCostAsync(component.Id, SysK)) / currentFactor;

            foreach (var unit in units)
            {
                var factor = unit.QuantityFromParent ?? 1m;

                var price = basePrice * factor;

                result.Add(new ItemUnitPriceVM
                {
                    Id = unit.Id,
                    Name = unit.Name,
                    Price = price
                });
            }

            return result;
        }

        public List<DropDownVM<string>> LoadMoneySafes()
        {
            return Db.tbl_MoneySafes.Where(p =>
            p.SysK == SysK &&
            p.IsDeleted != true&& p.IsVisible == true)
                .OrderBy(p => p.Name)
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.Name })
                .ToList();
        }

        public List<DropDownVM<string>> LoadMoneySafesTrxsOperations()
        {
            return Db.tbl_MoneySafeConstraints.Where(p =>
            p.SysK == SysK &&
            p.IsDeleted != true &&
            p.Id != "3" &&
            p.Id != "4")
                .OrderBy(p => p.Name)
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.Name })
                .ToList();
        }

        public List<DropDownVM<int>> LoadBoxes()
        {
            return Db.tbl_cashier_machines.Where(p => p.SysK == SysK && p.IsDeleted != true).OrderBy(p => p.Name)
                .Select(x => new DropDownVM<int> { Id = x.Id, Name = x.Name })
                .ToList();
        }

        public List<DropDownVM<string>> LoadAllSessions(string casherId = null)
        {
            return Db.tbl_casher_sessions.Where(p => p.IsDeleted != true && p.SysK == SysK && (string.IsNullOrEmpty(casherId) || p.Casher_Id == casherId))
                .OrderByDescending(p => p.No)
                .Select(x => new { x.Id, x.DateFrom, x.DateTo, x.PreBalance, x.Status, x.tbl_users, x.No }).ToList()
                .Select(x => new { x.Id, Name = string.Format(Messages.SessionHeaderFormatSimple, x.No, x.tbl_users.user_name, x.DateFrom.Value.ToShortDateString()) })
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.Name })
                .ToList();
        }

        public List<DropDownVM<string>> LoadAllCaptainSessions(string captainId)
        {
            return Db.tbl_SaleBills
                .AsNoTracking()
                .Where(x =>
                    x.IsDeleted != true &&
                    x.SalaCaptinId == captainId &&
                    x.SysK == SysK &&
                    x.Session_Id != null)
                .GroupBy(x => x.Session_Id)
                .Select(g => g.FirstOrDefault().tbl_casher_sessions)
                .OrderByDescending(s => s.No)
                        .Select(u => new { u.Id, Name = string.Format(Messages.CashierSessionFrom, u.DateFrom, u.tbl_users.user_name) })
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.Name })
                .ToList();
        }

        public List<DropDownVM<string>> LoadEmployees(int? branchId = null)
        {
            var query = Db.tbl_employees.AsQueryable();

            query = query.Where(p => p.SysK == SysK && p.IsDeleted != true && p.NotActive != true);

            if (branchId.HasValue)
            {
                query = query.Where(p => p.BranchID == branchId.Value);
            }

            return query.OrderBy(p => p.EmpName)
                        .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.EmpName })
                        .ToList();
        }

        public List<DropDownVM<int>> LoadMachines()
        {
            return Db.tbl_cashier_machines.Where(p => p.SysK == SysK && p.IsDeleted != true).OrderBy(p => p.Name)
                .Select(x => new DropDownVM<int> { Id = x.Id, Name = x.Name })
                .ToList();
        }

        public List<DropDownVM<string>> LoadAllDeliverySessions(string deliveryId)
        {

            return Db.tbl_SaleBills
                .AsNoTracking()
                .Where(x =>
                    x.IsDeleted != true &&
                    x.DeliveryManId == deliveryId &&
                    x.SysK == SysK &&
                    x.Session_Id != null)
                .GroupBy(x => x.Session_Id)
                .Select(g => g.FirstOrDefault().tbl_casher_sessions)
                .OrderByDescending(s => s.No)
                        .Select(u => new { u.Id, Name = string.Format(Messages.CashierSessionFrom, u.DateFrom, u.tbl_users.user_name) })
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.Name })
                .ToList();
        }

        public List<DropDownVM<string>> LoadAllCaptains(bool? isSaleScreen = null, int? branchId = null)
        {
            var query = Db.tbl_SalaCaptain.Where(p => p.SysK == SysK && p.IsDeleted != true);

            if (isSaleScreen == true)
                query = query.Where(p => p.Availabe == true);

            if (branchId.HasValue && branchId > 0)
                query = query.Where(p => p.BranchId == branchId.Value);

            return query.OrderBy(p => p.sc_Name).Select(x => new DropDownVM<string> { Id = x.Id, Name = x.sc_Name }).ToList();
        }

        public List<DropDownVM<string>> LoadAllDeliveryArea()
        {
            return Db.DeliveryAreaCosts.Where(p => p.SysK == SysK && p.IsDeleted != true).OrderBy(p => p.AreaName)
                .Select(x => new DropDownVM<string> { Id = x.Id, Name = x.AreaName })
                .ToList();
        }

        public List<DropDownVM<string>> LoadAllTables(string HallId = null)
        {
            return Db.tbl_Tables
                .Where(p => p.SysK == SysK && p.IsDeleted != true && (string.IsNullOrEmpty(HallId) || p.TableCategoryId == HallId))
                .OrderBy(p => p.Name)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.No + " - " + x.Name
                })
                .ToList();
        }

        public List<TableAvailability> LoadAllTableStatus(string hallId = null)
        {
            var activeBills = Db.tbl_SaleBills.Where(s =>
                s.SysK == SysK &&
                s.IsDeleted != true &&
                s.IsDone != true &&
                s.is_refund != true &&
                s.type == "صالة");

            return Db.tbl_Tables
                .Where(t =>
                    t.SysK == SysK &&
                    t.IsDeleted != true &&
                    (string.IsNullOrEmpty(hallId) || t.TableCategoryId == hallId))
                .OrderBy(t => t.Name)
                .Select(t => new TableAvailability
                {
                    Id = t.Id,
                    Name = t.No + " - " + t.Name,
                    IsNotAvailable = activeBills.Any(b => b.TableId == t.Id),
                    IsPrinted = activeBills.Any(b => b.TableId == t.Id && b.Printed == true)
                })
                .ToList();
        }

        public List<DropDownVM<string>> LoadRooms(int? branchId = null)
        {
            var query = Db.Rooms.Where(p =>
                p.SysK == SysK &&
                p.IsDeleted != true
            );

            // فلترة اختيارية بالفرع
            if (branchId.HasValue && branchId > 0)
                query = query.Where(p => p.BranchId == branchId.Value);

            return query
                .OrderBy(p => p.Name)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToList();
        }

        public List<DropDownVM<string>> LoadAllVendors(int? branchId = null)
        {
            var query = Db.tbl_clients.Where(p =>
                p.SysK == SysK &&
                p.Is_Deleted != true &&
                p.IsDeleted != true &&
                p.Is_vendor == true
            );

            // فلترة اختيارية بالفرع
            if (branchId.HasValue && branchId > 0)
                query = query.Where(p => p.branch_id == branchId.Value);

            return query
                .OrderBy(p => p.client_name)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name = x.client_name
                })
                .ToList();
        }

        public List<DropDownVM<string>> LoadMoneySafeConstraints(bool forSearch = false)
        {
            var isArabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";

            var query = Db.tbl_MoneySafeConstraints
                .Where(p =>
                    p.SysK == SysK &&
                    p.IsDeleted != true &&
                    p.Id != "3" &&
                    p.Id != "4");

            // نفس الفلترة الأصلية
            if (forSearch)
                query = query.Where(p => p.Id != "3" && p.Id != "4" && p.Id != "8");
            else
                query = query.Where(p => p.Id != "3" && p.Id != "4" && p.Id != "8" && p.Id != "9");

            return query
                .OrderBy(p => p.Name)
                .Select(x => new DropDownVM<string>
                {
                    Id = x.Id,
                    Name =
                        x.Id == "1" ? Messages.MoneySafeTransferFromDrawerToMainSafe :
                        x.Id == "2" ? Messages.MoneySafeTransferFromMainSafeToDrawer :
                        x.Id == "5" ? Messages.MoneySafeTransferFromSafeToOutside :
                        x.Id == "6" ? Messages.MoneySafeTransferFromOutsideToSafe :
                        x.Id == "7" ? Messages.SafeToSafeTransfer :
                        x.Id == "8" ? Messages.SafeSettlement :
                        x.Id == "9" ? Messages.PostCashierSessionToMainSafe :
                        isArabic ? x.Name : x.NameEn
                })
                .ToList();
        }

        public async Task<List<SafesBalanceVM>> GetSafesBalanceAsync(DateTime dateTo)
        {
            var result = await _moneySafesBusiness.LoadAllSafesAsync(dateTo);
            return result.Select(x => new SafesBalanceVM
            {
                Id = x.SafeId,
                Name = x.SafeName,
                Balance = x.Balance
            }).ToList();

        }

        public async Task<List<ClientPhoneVM>> GetClientsByPhoneAsync(string phone)
        {
            var result = await Db.tbl_clients
                .Where(x => x.SysK == SysK && x.IsDeleted != true &&
                x.Is_Deleted != true &&
                (string.IsNullOrEmpty(phone) || x.client_phone.Contains(phone))).Select(x => new ClientPhoneVM
                {
                    Id = x.Id,
                    Name = x.client_name,
                    Phone = x.client_phone
                }).ToListAsync();

            return result;
        }

        public async Task<List<ItemDropDownVM>> LoadAllItems(string name = null, string barcode = null)
        {
            var products = Db.tbl_product
                .Where(p =>
                    p.SysK == SysK &&
                    (string.IsNullOrEmpty(name) || p.Name == name) &&
                    (string.IsNullOrEmpty(barcode) || p.Barcode.Contains(barcode)) &&
                    p.IsAddition != true &&
                    p.IsDeleted != true && p.Deleted != true)
                .Select(x => new ItemDropDownVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    Barcode = x.Barcode,
                    IsItem = true
                });

            var components = Db.tbl_component
                .Where(p =>
                    p.SysK == SysK &&
                    (string.IsNullOrEmpty(name) || p.Name == name) &&
                    (string.IsNullOrEmpty(barcode) || p.Barcode.Contains(barcode)) &&
                    p.IsDeleted != true)
                .Select(x => new ItemDropDownVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    Barcode = x.Barcode,
                    IsItem = false
                });

            return await products
                .Concat(components)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public List<DropDownVM<string>> GetEmployeeSalariesType()
        {
            var list = new List<DropDownVM<string>>
            {
                new DropDownVM<string>{Id ="0", Name= Messages.Daily } ,
                new DropDownVM<string>{Id ="1", Name= Messages.Weekly } ,
                new DropDownVM<string>{Id ="2", Name= Messages.Monthly } ,
            };
            return list;
        }

        public List<DropDownVM<string>> LoadAllTables()
        {
            var list = new List<DropDownVM<string>>
            {
                new DropDownVM<string>{Id ="0", Name= Messages.Daily } ,
                new DropDownVM<string>{Id ="1", Name= Messages.Weekly } ,
                new DropDownVM<string>{Id ="2", Name= Messages.Monthly } ,
            };
            return list;
        }

        public async Task<TablesStatusVM> GetTablesStatus(string sessionId, string hallId = null)
        {
            var sessionStatus = await Db.tbl_casher_sessions
                .Where(p => p.Id == sessionId && p.SysK == SysK)
                .Select(p => p.Status)
                .FirstOrDefaultAsync();

            var openedBills = Db.tbl_SaleBills
                .Where(p => p.IsDeleted != true && p.IsDone != true && p.SysK == SysK);

            var tables = await(
                from t in Db.tbl_Tables.Where(t => t.SysK == SysK && t.IsDeleted != true && (string.IsNullOrEmpty(hallId) || t.TableCategoryId == hallId))
                join b in openedBills
                    on t.Id equals b.TableId into bills
                from bill in bills.DefaultIfEmpty()
                orderby t.No
                select new TablesDashboardVM
                {
                    Id = t.Id,
                    No = t.No,
                    Name = t.Name,
                    HallId = t.TableCategoryId,
                    ChairsCount = bill != null ? bill.PersonsCount : t.ChairsCount,
                    IsAvailable = bill == null,
                    BillId = bill != null ? bill.Id : null,
                    BillDate = bill == null ? null : (DateTime?)bill.Date,
                }).ToListAsync();

            return new TablesStatusVM
            {
                SessionIsOpen = sessionStatus ?? false,
                Tables = tables
            };
        }
    }
}
