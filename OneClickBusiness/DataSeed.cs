using Newtonsoft.Json;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Data.Entity.Validation;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace OneClickBusiness
{
    public static class DataSeed
    {
        public static void UpdateDataSeed(string cs, string sysK)
        {
            try
            {
                Entities dbase = new Entities(cs);


                #region update default units
                List<tbl_units> units = new List<tbl_units>
                {
                    new tbl_units{Id = "1", Name = "قطعة", IsMainUnit = true, IsDeleted = false, QuantityFromParent = 1, SysK = sysK},
                    new tbl_units{Id = "2", Name = "جرام", IsMainUnit = true, IsDeleted = false, QuantityFromParent = 1, SysK = sysK},
                    new tbl_units{Id = "3", Name = "كيلو جرام", IsMainUnit = false, ParentUnitId = "2", IsDeleted = false, QuantityFromParent = 1000, SysK = sysK},
                    new tbl_units{Id = "4", Name = "ساعة", IsMainUnit = true, IsDeleted = false, QuantityFromParent = 1, SysK = sysK},
                };

                foreach (var item in units)
                {
                    try
                    {
                        if (!dbase.tbl_units.Any(u => u.Id == item.Id && u.SysK == sysK && u.IsDeleted != true))
                        {
                            dbase.tbl_units.Add(item);
                            dbase.SaveChanges();
                        }

                    }
                    catch (Exception ex)
                    {
                        dbase = new Entities(cs);
                    }
                }
                #endregion

                #region update default sizes
                List<tbl_sizes> sizes = new List<tbl_sizes>
                {
                    new tbl_sizes{Id = "1", SizeName = "صغير", SysK = sysK},
                    new tbl_sizes{Id = "2", SizeName = "وسط", SysK = sysK},
                    new tbl_sizes{Id = "3", SizeName = "كبير", SysK = sysK},
                    new tbl_sizes{Id = "4", SizeName = "عائلي", SysK = sysK}
                };

                foreach (var item in sizes)
                {
                    try
                    {
                        if (!dbase.tbl_sizes.Any(u => u.Id == item.Id && u.SysK == sysK && u.IsDeleted != true))
                        {
                            dbase.tbl_sizes.Add(item);
                            dbase.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        dbase = new Entities(cs);
                    }
                }
                #endregion

                #region update ProductTypes
                List<ProductType> productTypes = new List<ProductType>
                {
                    new ProductType{Id = "1", Name = "صنف", IsDeleted = false, SysK = sysK},
                    new ProductType{Id = "2", Name = "عرض مكون من اقسام", IsDeleted = false,  SysK = sysK}
                };

                foreach (var item in productTypes)
                {
                    try
                    {
                        if (!dbase.ProductTypes.Any(u => u.Id == item.Id && u.SysK == sysK && u.IsDeleted != true))
                        {
                            dbase.ProductTypes.Add(item);
                            dbase.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        dbase = new Entities(cs);
                    }
                }
                #endregion

                #region update MainMenu
                List<ItemsMenu> itemsMenus = new List<ItemsMenu>
                {
                    new ItemsMenu{Id = 1, Name = "المنيو الرئيسية", IsDeleted = false, SysK = sysK},
                };

                foreach (var item in itemsMenus)
                {
                    try
                    {
                        if (!dbase.ItemsMenus.Any(u => u.Id == item.Id && u.SysK == sysK && u.IsDeleted != true))
                        {
                            dbase.ItemsMenus.Add(item);
                            dbase.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        dbase = new Entities(cs);
                    }
                }
                #endregion

                #region update Constraints Types
                var constraintsIds = dbase.tbl_constraint_types.Select(x => x.Id).ToList();
                List<tbl_constraint_types> stockTypes = new List<tbl_constraint_types>
                {
                    new tbl_constraint_types
                    {
                        Id = "1",
                        Name = "فاتورة شراء",
                        NameEn = "Purchase Invoice",
                        Is_In = true,
                        SysK = sysK
                    },
                    new tbl_constraint_types
                    {
                        Id = "2",
                        Name = "فاتورة بيع",
                        NameEn = "Sales Invoice",
                        Is_In = false,
                        SysK = sysK
                    },
                    new tbl_constraint_types
                    {
                        Id = "3",
                        Name = "مرتجع شراء",
                        NameEn = "Purchase Return",
                        Is_In = false,
                        SysK = sysK
                    },
                    new tbl_constraint_types
                    {
                        Id = "4",
                        Name = "مرتجع بيع",
                        NameEn = "Sales Return",
                        Is_In = true,
                        SysK = sysK
                    },
                    new tbl_constraint_types
                    {
                        Id = "5",
                        Name = "امر تلف",
                        NameEn = "Damage Order",
                        Is_In = false,
                        SysK = sysK
                    },
                    new tbl_constraint_types
                    {
                        Id = "6",
                        Name = "امر محروقات",
                        NameEn = "Consumption Order",
                        Is_In = false,
                        SysK = sysK
                    },
                    new tbl_constraint_types
                    {
                        Id = "7",
                        Name = "تحويل لمخزن",
                        NameEn = "Transfer to Warehouse",
                        Is_In = false,
                        SysK = sysK
                    },
                    new tbl_constraint_types
                    {
                        Id = "8",
                        Name = "محول من مخزن",
                        NameEn = "Transfer from Warehouse",
                        Is_In = true,
                        SysK = sysK
                    },
                    new tbl_constraint_types
                    {
                        Id = "9",
                        Name = "تسوية جرد",
                        NameEn = "Inventory Adjustment",
                        Is_In = null,
                        SysK = sysK
                    },
                    new tbl_constraint_types
                    {
                        Id = "10",
                        Name = "رصيد افتتاحي",
                        NameEn = "Opening Balance",
                        Is_In = true,
                        SysK = sysK
                    },
                    new tbl_constraint_types
                    {
                        Id = "11",
                        Name = "إستهلاك عمال",
                        NameEn = "Staff Consumption",
                        Is_In = false,
                        SysK = sysK
                    },
                    new tbl_constraint_types
                    {
                        Id = "12",
                        Name = "استهلاك تصنيع",
                        NameEn = "Manufacturing Consumption",
                        Is_In = false,
                        SysK = sysK
                    },
                    new tbl_constraint_types
                    {
                        Id = "13",
                        Name = "انتاج تصنيع",
                        NameEn = "Manufacturing Production",
                        Is_In = true,
                        SysK = sysK
                    }
                };
                foreach (var item in stockTypes)
                {
                    if (!dbase.tbl_constraint_types.Any(u => u.Id == item.Id && u.SysK == sysK && u.IsDeleted != true))
                    {
                        dbase.tbl_constraint_types.Add(item);
                        dbase.SaveChanges();
                    }
                }
                #endregion

                #region Default Money Safe
                if (dbase.tbl_branches.Count() > 0)
                {
                    int branchId = dbase.tbl_branches.OrderBy(p => p.Id).FirstOrDefault().Id;
                    List<tbl_MoneySafes> safes = new List<tbl_MoneySafes>();
                    safes.Add(new tbl_MoneySafes() { Id = "11111111", No = 1, Name = "مبيعات فيزا", OpenBalance = 0, BranchId = branchId, IsDeleted = false, InsertDate = DateTime.Now, IsVisa = true, SysK = sysK });


                    foreach (var safe in safes)
                    {
                        if (!dbase.tbl_MoneySafes.Any(u => u.Id == safe.Id && u.SysK == sysK && u.IsDeleted != true))
                        {
                            dbase.tbl_MoneySafes.Add(safe);
                            dbase.SaveChanges();
                        }
                    }
                }
                #endregion

                #region update Safe Money Constraints Types
                var moneySafesconstraintsIds = dbase.tbl_MoneySafeConstraints.Select(x => x.Id).ToList();
                List<tbl_MoneySafeConstraints> consrianTypes = new List<tbl_MoneySafeConstraints>() {
                    new tbl_MoneySafeConstraints {
                        Id = "1",
                        Name = " تحويل من الصندوق للخزنة الرئيسية",
                        NameEn = "Transfer from cash drawer to main safe",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = sysK
                    },
                    new tbl_MoneySafeConstraints {
                        Id = "2",
                        Name = "تحويل من الخزنة الرئيسية للصندوق",
                        NameEn ="Transfer from main safe to cash drawer",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = sysK
                    },
                    new tbl_MoneySafeConstraints {
                        Id = "3",
                        Name = "تحصيل فيزا من فاتورة بيع",
                        NameEn = "Visa collection from sales invoice",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = sysK
                    },
                    new tbl_MoneySafeConstraints {
                        Id = "4",
                        Name = "تحصيل تحويل بنكي من فاتورة بيع",
                        NameEn = "Bank transfer collection from sales invoice",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = sysK
                    },
                    new tbl_MoneySafeConstraints {
                        Id = "5",
                        Name = "تحويل من الخزينة الي خارج السيستم",
                        NameEn = "Transfer from safe to outside system",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = sysK
                    },
                    new tbl_MoneySafeConstraints {
                        Id = "6",
                        Name = "تحويل من خارج السيستم الي الخزينة",
                        NameEn = "Transfer from outside system to safe",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = sysK
                    },
                    new tbl_MoneySafeConstraints {
                        Id = "7",
                        Name = "تحويل من خزنة الي خزنة",
                        NameEn = "Transfer from safe to safe",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = sysK
                    },
                    new tbl_MoneySafeConstraints {
                        Id = "8",
                        Name = " تسوية الخزنة",
                        NameEn = "Safe Settlement",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = sysK
                    }};
                foreach (var item in consrianTypes)
                {
                    if (!dbase.tbl_MoneySafeConstraints.Any(u => u.Id == item.Id && u.SysK == sysK && u.IsDeleted != true))
                    {
                        dbase.tbl_MoneySafeConstraints.Add(item);
                        dbase.SaveChanges();
                    }
                }
                #endregion

                #region update tbl_CategoriesGroup
                if (dbase.tbl_CategoriesGroup.Count() == 0 && dbase.tbl_CategoryPrinter.Count() > 0)
                {
                    var printers = dbase.tbl_CategoryPrinter.GroupBy(p => p.KitchenPrinterName).ToList();
                    foreach (var printer in printers)
                    {
                        var group = new tbl_CategoriesGroup();
                        group.Id = Guid.NewGuid().ToString();
                        group.Name = printer.First().KitchenPrinterName;
                        group.PrinterName = printer.First().KitchenPrinterName;
                        dbase.tbl_CategoriesGroup.Add(group);
                        dbase.SaveChanges();
                        foreach (var cat in printer.ToArray())
                        {
                            var groupItem = new tbl_CategoriesGroupItem()
                            {
                                Id = Guid.NewGuid().ToString(),
                                CategoryId = cat.CategoryId,
                                GroupId = group.Id
                            };
                            if (!dbase.tbl_CategoriesGroupItem.Any(u => u.Id == cat.Id && u.SysK == sysK && u.IsDeleted != true))
                            {
                                dbase.tbl_CategoriesGroupItem.Add(groupItem);
                                dbase.SaveChanges();
                            }
                            dbase.tbl_CategoriesGroupItem.Add(groupItem);
                            dbase.SaveChanges();
                        }
                    }
                }
                #endregion

                #region update Permission Group
                List<PermissionGroup> permissionGroups = new List<PermissionGroup>
                {
                    new PermissionGroup{Id = 1, Name = "المبيعات",        NameEn = "Sales",               BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                    new PermissionGroup{Id = 2, Name = "المشتريات",       NameEn = "Purchases",           BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                    new PermissionGroup{Id = 3, Name = "المخازن",         NameEn = "Inventory",           BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                    new PermissionGroup{Id = 4, Name = "الاكواد الرئيسية", NameEn = "Master Data",         BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                    new PermissionGroup{Id = 5, Name = "الاعدادات",        NameEn = "Settings",            BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                    new PermissionGroup{Id = 6, Name = "المصروفات",       NameEn = "Expenses",            BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                    new PermissionGroup{Id = 7, Name = "المستخدمين",      NameEn = "Users",               BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                    new PermissionGroup{Id = 8, Name = "العملاء",          NameEn = "Customers",           BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                    new PermissionGroup{Id = 9, Name = "الموردين",        NameEn = "Vendors",           BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                    new PermissionGroup{Id = 10, Name = "طباعة تقارير",   NameEn = "Print Reports",       BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                    new PermissionGroup{Id = 11, Name = "شئون الموظفين",  NameEn = "Human Resources",     BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                    new PermissionGroup{Id = 12, Name = "الحسابات",       NameEn = "Accounts",            BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                    new PermissionGroup{Id = 13, Name = "البلايستيشن",       NameEn = "PlayStation",            BranchId = null, IsDeleted = false, CreatedDate = DateTime.Now, SysK = sysK},
                };

                foreach (var item in permissionGroups)
                {
                    try
                    {
                        if (!dbase.PermissionGroups.Any(u => u.Id == item.Id && u.SysK == sysK && u.IsDeleted != true))
                        {
                            dbase.PermissionGroups.AddOrUpdate(item);
                            dbase.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        dbase = new Entities(cs);
                    }
                }
                #endregion

                #region permissions
                List<Permission> permissions = new List<Permission>
                {
                    new Permission{Id = 1, Name = "عمل فاتورة بيع", NameEn = "Create Sale Invoice", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 2, Name = "حذف فاتورة بيع", NameEn = "Delete Sale Invoice", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 26},
                    new Permission{Id = 3, Name = "تفاصيل فواتير البيع", NameEn = "View Sale Invoice Details", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 25},
                    new Permission{Id = 4, Name = "حساب الدليفري", NameEn = "Calculate Delivery", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 34},
                    new Permission{Id = 5, Name = "حساب الكابتن", NameEn = "Calculate Captain", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 33},
                    new Permission{Id = 6, Name = "تجميع المبيعات بالاصناف", NameEn = "Group Sales by Items", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 39},
                    new Permission{Id = 7, Name = "تجميع المبيعات بالخامات", NameEn = "Group Sales by Components", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 38},
                    new Permission{Id = 8, Name = "اضافة وتعديل مصروف", NameEn = "Add and Edit Expense", GroupId = 6, SysK = sysK, IsDeleted = false, OrderNo = 2},
                    new Permission{Id = 9, Name = "عرض قائمة المصروفات", NameEn = "View Expense List", GroupId = 6, SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 10, Name = "عرض احصائيات المصروفات", NameEn = "View Expense Statistics", GroupId = 6, SysK = sysK, IsDeleted = false, OrderNo = 7},
                    new Permission{Id = 11, Name = "عمل فاتورة شراء", NameEn = "Create Purchase Invoice", GroupId = 2, SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 12, Name = "مرتجع فاتورة شراء", NameEn = "Purchase Invoice Return", GroupId = 2, SysK = sysK, IsDeleted = false, OrderNo = 2},
                    new Permission{Id = 13, Name = "مرتجع فاتورة بيع", NameEn = "Sale Invoice Return", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 14, Name = "بحث في فواتير الشراء", NameEn = "Search Purchase Invoices", GroupId = 2, SysK = sysK, IsDeleted = false, OrderNo = 3},
                    new Permission{Id = 15, Name = "تجميع المشتريات بالاصناف", NameEn = "Group Purchases by Items", GroupId = 2, SysK = sysK, IsDeleted = false, OrderNo = 6},
                    new Permission{Id = 16, Name = "تجميع المشتريات بالخامات", NameEn = "Group Purchases by Components", GroupId = 2, SysK = sysK, IsDeleted = false, OrderNo = 7},
                    new Permission{Id = 17, Name = "رصيد الاصناف", NameEn = "Items Balance", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 18, Name = "رصيد الخامات", NameEn = "Components Balance", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 2},
                    new Permission{Id = 19, Name = "رصيد المخزن", NameEn = "Store Balance", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 3},
                    new Permission{Id = 20, Name = "جرد المخزون", NameEn = "Inventory Stocktaking", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 8},
                    new Permission{Id = 21, Name = "إذونات الصرف", NameEn = "Issue Permissions", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 11},
                    new Permission{Id = 22, Name = "إذونات الإستلام", NameEn = "Receive Permissions", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 12},
                    new Permission{Id = 23, Name = "عرض التحويلات المخزنية", NameEn = "View Stock Transfers", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 14},
                    new Permission{Id = 24, Name = "قيمة المخزن", NameEn = "Store Value", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 4},
                    new Permission{Id = 26, Name = "إضافة مورد", NameEn = "Add Supplier", GroupId = 9, SysK = sysK, IsDeleted = false, OrderNo = 2},
                    new Permission{Id = 27, Name = "عرض سجل الموردين", NameEn = "View Suppliers Log", GroupId = 9, SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 28, Name = "سجل سداد الموردين", NameEn = "Suppliers Payment Log", GroupId = 9, SysK = sysK, IsDeleted = false, OrderNo = 4},
                    new Permission{Id = 29, Name = "اضافة وتعديل سداد مورد", NameEn = "Add and Edit Supplier Payment", GroupId = 9, SysK = sysK, IsDeleted = false, OrderNo = 5},
                    new Permission{Id = 30, Name = "حذف سداد مورد", NameEn = "Delete Supplier Payment", GroupId = 9, SysK = sysK, IsDeleted = false, OrderNo = 6},
                    new Permission{Id = 33, Name = "عرض كشف حساب مورد", NameEn = "View Supplier Statement", GroupId = 9, SysK = sysK, IsDeleted = false, OrderNo = 8},
                    new Permission{Id = 34, Name = "إضافة وتعديل عميل", NameEn = "Add Client", GroupId = 8, SysK = sysK, IsDeleted = false, OrderNo = 2},
                    new Permission{Id = 35, Name = "عرض سجل العملاء", NameEn = "View Clients Log", GroupId = 8, SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 36, Name = "سجل سداد العملاء", NameEn = "Clients Payment Log", GroupId = 8, SysK = sysK, IsDeleted = false, OrderNo = 5},
                    new Permission{Id = 37, Name = "إضافة وتعديل سداد عميل", NameEn = "Add and Edit Client Payment", GroupId = 8, SysK = sysK, IsDeleted = false, OrderNo = 6},
                    new Permission{Id = 38, Name = "حذف سداد عميل", NameEn = "Delete Client Payment", GroupId = 8, SysK = sysK, IsDeleted = false, OrderNo = 7},
                    new Permission{Id = 41, Name = "عرض كشف حساب عميل", NameEn = "View Client Statement", GroupId = 8, SysK = sysK, IsDeleted = false, OrderNo = 15},
                    new Permission{Id = 42, Name = "حذف عميل", NameEn = "Delete Client", GroupId = 8, SysK = sysK, IsDeleted = false, OrderNo = 3},
                    new Permission{Id = 43, Name = "حذف مورد", NameEn = "Delete Supplier", GroupId = 9, SysK = sysK, IsDeleted = false, OrderNo = 3},
                    new Permission{Id = 44, Name = "حذف مصروف", NameEn = "Delete Expense", GroupId = 6, SysK = sysK, IsDeleted = false, OrderNo = 3},
                    new Permission{Id = 45, Name = "عرض سجل القبض والصرف", NameEn = "View Cash In/Out Log", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 15},
                    new Permission{Id = 46, Name = "اضافة عملية قبض وصرف", NameEn = "Add Cash In/Out Transaction", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 16},
                    new Permission{Id = 47, Name = "حذف عملية قبض وصرف", NameEn = "Delete Cash In/Out Transaction", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 17},
                    new Permission{Id = 48, Name = "عرض تقارير الخزينة", NameEn = "View Treasury Reports", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 18},
                    new Permission{Id = 49, Name = "فتح الدرج", NameEn = "Open Drawer", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 50, Name = "غلق الدرج", NameEn = "Close Drawer", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 2},
                    new Permission{Id = 51, Name = "عرض سجل الارباح والخسائر", NameEn = "View Profit and Loss Log", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 14},
                    new Permission{Id = 52, Name = "عرض سجل المديونات", NameEn = "View Debts Log", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 12},
                    new Permission{Id = 53, Name = "عرض سجل المستحقات", NameEn = "View Receivables Log", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 13},
                    new Permission{Id = 54, Name = "عرض سجل النشاطات", NameEn = "View Activities Log", GroupId = 7, SysK = sysK, IsDeleted = false, OrderNo = 8},
                    new Permission{Id = 55, Name = "النسخ الإحتياطي", NameEn = "Backup", GroupId = 5, SysK = sysK, IsDeleted = false},
                    new Permission{Id = 56, Name = "استعادة النسخة الإحتياطية", NameEn = "Restore Backup", GroupId = 5, SysK = sysK, IsDeleted = false},
                    new Permission{Id = 57, Name = "استيراد وتصدير ملفات البيانات", NameEn = "Import/Export Data Files", GroupId = 5, SysK = sysK, IsDeleted = false},
                    new Permission{Id = 58, Name = "عرض الأقسام", NameEn = "View Categories", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 16},
                    new Permission{Id = 59, Name = "إضافة وتعديل الأقسام", NameEn = "Add and Edit Categories", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 17},
                    new Permission{Id = 60, Name = "حذف قسم", NameEn = "Delete Category", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 18},
                    new Permission{Id = 61, Name = "عرض الخامات", NameEn = "View Components", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 25},
                    new Permission{Id = 62, Name = "إضافة وتعديل خامة", NameEn = "Add and Edit Component", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 26},
                    new Permission{Id = 63, Name = "حذف خامة", NameEn = "Delete Component", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 27},
                    new Permission{Id = 64, Name = "عرض الأصناف", NameEn = "View Items", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 19},
                    new Permission{Id = 65, Name = "إضافة وتعديل صنف", NameEn = "Add and Edit Item", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 20},
                    new Permission{Id = 66, Name = "حذف صنف", NameEn = "Delete Item", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 21},
                    new Permission{Id = 67, Name = "عرض الوحدات", NameEn = "View Units", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 3},
                    new Permission{Id = 68, Name = "إضافة وتعديل وحدة", NameEn = "Add and Edit Unit", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 4},
                    new Permission{Id = 69, Name = "حذف وحدة", NameEn = "Delete Unit", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 5},
                    new Permission{Id = 70, Name = "عرض سجل المستخدمين", NameEn = "View Users Log", GroupId = 7, SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 71, Name = "تعين صلاحيات المستخدمين", NameEn = "Assign User Permissions", GroupId = 7, SysK = sysK, IsDeleted = false, OrderNo = 6},
                    new Permission{Id = 72, Name = "إضافة وتعديل مستخدم", NameEn = "Add and Edit User", GroupId = 7, SysK = sysK, IsDeleted = false, OrderNo = 2},
                    new Permission{Id = 73, Name = "إلغاء سماحية مستخدم", NameEn = "Deactivate User Permission", GroupId = 7, SysK = sysK, IsDeleted = false, OrderNo = 3},
                    new Permission{Id = 74, Name = "عرض سجل الطيارين", NameEn = "View Drivers Log", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 28},
                    new Permission{Id = 75, Name = "إضافة وتعديل طيار", NameEn = "Add and Edit Driver", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 29},
                    new Permission{Id = 76, Name = "حذف طيار", NameEn = "Delete Driver", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 30},
                    new Permission{Id = 77, Name = "عرض سجل كابتن الصالة", NameEn = "View Hall Captain Log", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 31},
                    new Permission{Id = 78, Name = "إضافة وتعديل كابتن", NameEn = "Add and Edit Captain", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 32},
                    new Permission{Id = 79, Name = "حذف كابتن صالة", NameEn = "Delete Hall Captain", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 33},
                    new Permission{Id = 80, Name = "عرض سجل الورديات", NameEn = "View Shifts Log", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 10},
                    new Permission{Id = 81, Name = "عرض الطاولات", NameEn = "View Tables", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 38},
                    new Permission{Id = 82, Name = "إضافة وتعديل طاولة", NameEn = "Add and Edit Table", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 39},
                    new Permission{Id = 83, Name = "حذف طاولة", NameEn = "Delete Table", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 40},
                    new Permission{Id = 84, Name = "إضافة وتعديل حجز طاولة", NameEn = "Add and Edit Table Reservation", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 41},
                    new Permission{Id = 85, Name = "حذف حجز طاولة", NameEn = "Delete Table Reservation", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 42},
                    new Permission{Id = 87, Name = "اضافة وتعديل تحويل مخوني", NameEn = "Add and Edit Stock Transfer", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 15},
                    new Permission{Id = 88, Name = "حذف جرد مخزني", NameEn = "Delete Inventory Count", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 10},
                    new Permission{Id = 89, Name = "إضافة وتعديل جهة صرف", NameEn = "Add and Edit Expense Entity", GroupId = 6, SysK = sysK, IsDeleted = false, OrderNo = 5},
                    new Permission{Id = 90, Name = "حذف جهة صرف", NameEn = "Delete Expense Entity", GroupId = 6, SysK = sysK, IsDeleted = false, OrderNo = 6},
                    new Permission{Id = 91, Name = "الطلبات المحذوفة", NameEn = "Deleted Orders", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 32},
                    new Permission{Id = 92, Name = "اضافة وتسوية جرد", NameEn = "Add and Adjust Inventory", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 9},
                    new Permission{Id = 93, Name = "الأعدادات", NameEn = "Settings", GroupId = 5, SysK = sysK, IsDeleted = false},
                    new Permission{Id = 94, Name = "عرض الطلبات قيد التجهيز", NameEn = "View Orders in Preparation", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 6},
                    new Permission{Id = 95, Name = "المطلوب توصيله", NameEn = "Orders to Deliver", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 7},
                    new Permission{Id = 96, Name = "عرض التيك اواي الحالي", NameEn = "View Current Takeaway", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 8},
                    new Permission{Id = 97, Name = "إضافة وتعديل موظف", NameEn = "Add and Edit Employee", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 2},
                    new Permission{Id = 98, Name = "حذف موظف", NameEn = "Delete Employee", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 3},
                    new Permission{Id = 99, Name = "إضافة إستهلاك موظف", NameEn = "Add Employee Consumption", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 11},
                    new Permission{Id = 100, Name = "عرض استهلاك الموظفين", NameEn = "View Employees Consumption", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 10},
                    new Permission{Id = 101, Name = "حذف استهلاك موظف", NameEn = "Delete Employee Consumption", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 12},
                    new Permission{Id = 102, Name = "عرض سجل الموظفين", NameEn = "View Employees Log", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 103, Name = "عرض سجل السلف", NameEn = "View Advances Log", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 4},
                    new Permission{Id = 104, Name = "اضافة وتعديل السلفة", NameEn = "Add and Edit Advance", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 5},
                    new Permission{Id = 105, Name = "عرض سجل سداد الموظفين", NameEn = "View Employee Payments Log", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 7},
                    new Permission{Id = 106, Name = "اضافة وتعديل سداد موظف", NameEn = "Add and Edit Employee Payment", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 8},
                    new Permission{Id = 107, Name = "عرض سجل الحوافز والجزاءات", NameEn = "View Incentives and Rewards Log", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 13},
                    new Permission{Id = 108, Name = "اضافة وتعديل الحوافز والجزاءات", NameEn = "Add and Edit Incentives and Rewards", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 14},
                    new Permission{Id = 109, Name = "حفظ صلاحيات مستخدم", NameEn = "Save User Permissions", GroupId = 7, SysK = sysK, IsDeleted = false, OrderNo = 7},
                    new Permission{Id = 110, Name = "طباعة التقارير", NameEn = "Print Reports", GroupId = 10, SysK = sysK, IsDeleted = false},
                    new Permission{Id = 111, Name = "حذف فاتورة مشتريات", NameEn = "Delete Purchase Invoice", GroupId = 2, SysK = sysK, IsDeleted = false, OrderNo = 4},
                    new Permission{Id = 112, Name = "تفاصيل طلب فاتورة شراء", NameEn = "Purchase Invoice Details", GroupId = 2, SysK = sysK, IsDeleted = false, OrderNo = 5},
                    new Permission{Id = 113, Name = "عرض فواتير مبيعات الوردية الحالية", NameEn = "View Current Shift Sales Invoices", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 27},
                    new Permission{Id = 114, Name = "عرض سجل رواتب الموظفين", NameEn = "View Employees Salaries Log", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 19},
                    new Permission{Id = 115, Name = "سداد راتب موظف", NameEn = "Pay Employee Salary", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 20},
                    new Permission{Id = 116, Name = "تفاصيل الجلسة", NameEn = "Session Details", GroupId = 10, SysK = sysK, IsDeleted = false},
                    new Permission{Id = 117, Name = "حذف سلفة", NameEn = "Delete Advance", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 6},
                    new Permission{Id = 118, Name = "اضافة وتعديل حضور", NameEn = "Add and Edit Attendance", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 17},
                    new Permission{Id = 119, Name = "حذف حضور", NameEn = "Delete Attendance", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 18},
                    new Permission{Id = 120, Name = "حذف حافز او جزاء", NameEn = "Delete Incentive or Reward", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 15},
                    new Permission{Id = 122, Name = "تفاصيل اذونات الصرف والأستلام", NameEn = "Issue and Receive Permissions Details", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 13},
                    new Permission{Id = 124, Name = "تحصيل المستحقات", NameEn = "Collect Receivables", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 14},
                    new Permission{Id = 126, Name = "اضافة خصم فاتورة بيع", NameEn = "Add Discount to Sale Invoice", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 13},
                    new Permission{Id = 127, Name = "تعديل تام علي فاتورة بيع", NameEn = "Full Edit of Sale Invoice", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 9},
                    new Permission{Id = 128, Name = "نقل حساب الطاولة الي طاولة اخري", NameEn = "Transfer Table Bill to Another Table", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 21},
                    new Permission{Id = 129, Name = "تقسيم الشيك الي شيكات متعددة", NameEn = "Split Bill into Multiple Bills", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 22},
                    new Permission{Id = 130, Name = "عرض فواتير الديليفري لليوم السابق", NameEn = "View Previous Day Delivery Invoices", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 28},
                    new Permission{Id = 131, Name = "تغير الطيار علي الفاتورة", NameEn = "Change Driver on Invoice", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 20},
                    new Permission{Id = 132, Name = "عرض سجل العملاء الغير نشطين", NameEn = "View Inactive Clients Log", GroupId = 8, SysK = sysK, IsDeleted = false, OrderNo = 14},
                    new Permission{Id = 200, Name = "عرض احصائيات الشاشة الرئيسية", NameEn = "View Dashboard Statistics", GroupId = 12 , SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 201, Name = "عرض طباعه تفاصيل اليومية", NameEn = "View Print Journal Details", GroupId = 12 , SysK = sysK, IsDeleted = false, OrderNo = 10},
                    new Permission{Id = 202, Name = "تسجيل الدفع اجل خلال عملية البيع", NameEn = "Register Credit Payment During Sale", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 19},
                    new Permission{Id = 203, Name = "تغير قيمة الخدمة خلال عملية البيع", NameEn = "Change Service Fee During Sale", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 14},
                    new Permission{Id = 204, Name = "تغير قيمة الضريبة خلال عملية البيع", NameEn = "Change Tax Value During Sale", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 15},
                    new Permission{Id = 205, Name = "حذف صنف عند تعديل فاتورة", NameEn = "Delete Item When Editing Invoice", GroupId = 1, SysK = sysK,  IsDeleted = false,OrderNo = 10},
                    new Permission{Id = 206, Name = "نقل صنف من فاتورة لفاتورة اخري", NameEn = "Transfer Item from Invoice to Another", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 23},
                    new Permission{Id = 207, Name = "عمل فاتورة بيع تيك اوي", NameEn = "Create Takeaway Sale Invoice", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 2},
                    new Permission{Id = 208, Name = "عمل فاتورة بيع ديليفيري", NameEn = "Create Delivery Sale Invoice", GroupId = 1, SysK = sysK,  IsDeleted = false,OrderNo = 3},
                    new Permission{Id = 209, Name = "عمل فاتورة بيع صالة", NameEn = "Create Dine-in Sale Invoice", GroupId = 1, SysK = sysK,  IsDeleted = false,OrderNo = 4},
                    new Permission{Id = 210, Name = "تغير سعر المنتج خلال عملية البيع", NameEn = "Change Product Price During Sale", GroupId = 1, SysK = sysK,  IsDeleted = false,OrderNo = 11},
                    new Permission{Id = 211, Name = "تقليل الكمية عند التعديل علي فاتورة", NameEn = "Reduce Quantity When Editing Invoice", GroupId = 1, SysK = sysK,  IsDeleted = false,OrderNo = 12},
                    new Permission{Id = 212, Name = "طباعة فاتوره البيع", NameEn = "Print Sale Invoice", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 30},
                    new Permission{Id = 213, Name = "انهاء فاتوره البيع", NameEn = "Finalize Sale Invoice", GroupId = 1, SysK = sysK,  IsDeleted = false,OrderNo = 31},
                    new Permission{Id = 215, Name = "بحث عن فواتير", NameEn = "Search Invoices", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 24},
                    new Permission{Id = 217, Name = "عمل فاتورة بيع بالسيارة", NameEn = "Create Drive-Through Sale Invoice", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 5},
                    new Permission{Id = 218, Name = "فتح درج الكاشير", NameEn = "Open Cash Drawer", GroupId = 1, SysK = sysK, OrderNo = 29},
                    new Permission{Id = 219, Name = "عرض تقارير المبيعات", NameEn = "View Sales Reports", GroupId = 10,  IsDeleted = false,SysK = sysK},
                    new Permission{Id = 220, Name = "التعديل في سداد العميل في المدفوع له", NameEn = "Edit Client Payment in Paid To Field", GroupId = 8, SysK = sysK,  IsDeleted = false,OrderNo = 8},
                    new Permission{Id = 221, Name = "السماح بادخال مبلغ اكبر من المستحق في السداد", NameEn = "Allow Entering Amount Exceeding Due in Payment", GroupId = 8, SysK = sysK, IsDeleted = false, OrderNo = 9},
                    new Permission{Id = 222, Name = "تغيير في قمية خدمة التوصيل", NameEn = "Change Delivery Service Fee", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 16},
                    new Permission{Id = 223, Name = "استخدام مناطق التوصيل لتحديد قيمة خدمة التوصيل", NameEn = "Use Delivery Zones to Determine Delivery Fee", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 17},
                    new Permission{Id = 224, Name = "تعديل منطقه التوصيل عند تعديل الفاتوره", NameEn = "Edit Delivery Zone When Editing Invoice", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 18},
                    new Permission{Id = 225, Name = "عرض الطلبات السابقة للعميل", NameEn = "View Customer Previous Orders", GroupId = 8, SysK = sysK, IsDeleted = false, OrderNo = 13},
                    new Permission{Id = 226, Name = "استيراد ملف اكسيل العملاء", NameEn = "Import Customer Excel File", GroupId = 8, SysK = sysK,  IsDeleted = false,OrderNo = 4},
                    new Permission{Id = 227, Name = "عرض سجل خصومات العملاء", NameEn = "View Customer Discount History", GroupId = 8, SysK = sysK,  IsDeleted = false,OrderNo = 10},
                    new Permission{Id = 228, Name = "اضافة وتعديل خصم لعميل", NameEn = "Add and Edit Customer Discount", GroupId = 8, SysK = sysK,  IsDeleted = false,OrderNo = 11},
                    new Permission{Id = 229, Name = "حذف خصم عميل", NameEn = "Delete Customer Discount", GroupId = 8, SysK = sysK, IsDeleted = false, OrderNo = 12},
                    new Permission{Id = 230, Name = "حذف سداد سلفة موظف", NameEn = "Delete Employee Advance Payment", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 9},
                    new Permission{Id = 231, Name = "عرض سجل المنيوهات", NameEn = "View Menus Log", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 6},
                    new Permission{Id = 232, Name = "إضافة وتعديل منيو", NameEn = "Add and Edit Menu", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 7},
                    new Permission{Id = 233, Name = "حذف منيو", NameEn = "Delete Menu", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 8},
                    new Permission{Id = 234, Name = "تعين قسم إضافات", NameEn = "Assign Additions Section", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 12},
                    new Permission{Id = 235, Name = "الغاء تعين قسم الأضافات", NameEn = "Unassign Additions Section", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 13},
                    new Permission{Id = 236, Name = "عرض سجل الأضافات", NameEn = "View Additions Log", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 9},
                    new Permission{Id = 237, Name = "اضافة وتعديل إضافة", NameEn = "Add and Edit Addition", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 10},
                    new Permission{Id = 238, Name = "حذف إضافة", NameEn = "Delete Addition", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 11},
                    new Permission{Id = 239, Name = "عرض سجل مجموعات الأقسام", NameEn = "View Category Groups Log", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 13},
                    new Permission{Id = 240, Name = "اضافة وتعديل مجموعة قسم", NameEn = "Add and Edit Category Group", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 14},
                    new Permission{Id = 241, Name = "حذف مجموعة قسم", NameEn = "Delete Category Group", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 15},
                    new Permission{Id = 242, Name = "عرض سجل اقسام الخامات", NameEn = "View Components Categories Log", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 22},
                    new Permission{Id = 243, Name = "اضافة وتعديل قسم خامة", NameEn = "Add and Edit Component Category", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 23},
                    new Permission{Id = 244, Name = "حذف قسم خامة", NameEn = "Delete Component Category", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 24},
                    new Permission{Id = 245, Name = "تعديل كلمة مرور الأوامر", NameEn = "Change Orders Password", GroupId = 7, SysK = sysK,  IsDeleted = false,OrderNo = 5},
                    new Permission{Id = 246, Name = "تعين والغاء تعين المسئول", NameEn = "Assign and Unassign Admin", GroupId = 7, SysK = sysK,  IsDeleted = false,OrderNo = 4},
                    new Permission{Id = 247, Name = "عرض سجل الصالات", NameEn = "View Halls Log", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 34},
                    new Permission{Id = 248, Name = "اضافة وتعديل صالة", NameEn = "Add and Edit Hall", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 35},
                    new Permission{Id = 249, Name = "حذف صالة", NameEn = "Delete Hall", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 36},
                    new Permission{Id = 250, Name = "عرض سجل الأحجام والمقاسات", NameEn = "View Sizes Log", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 43},
                    new Permission{Id = 251, Name = "اضافة وتعديل حجم او مقاس", NameEn = "Add and Edit Size", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 44},
                    new Permission{Id = 252, Name = "حذف حجم او مقاس", NameEn = "Delete Size", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 45},
                    new Permission{Id = 253, Name = "عرض سجل مناطق التوصيل", NameEn = "View Delivery Zones Log", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 46},
                    new Permission{Id = 254, Name = "اضافة وتعديل منطقة توصيل", NameEn = "Add and Edit Delivery Zone", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 47},
                    new Permission{Id = 255, Name = "حذف منطقة توصيل", NameEn = "Delete Delivery Zone", GroupId = 4, SysK = sysK,  IsDeleted = false,OrderNo = 48},
                    new Permission{Id = 256, Name = "اضافة وتعديل شرائح اسعار", NameEn = "Add and Edit Price Segments", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 49},
                    new Permission{Id = 257, Name = "عرض الخزائن", NameEn = "View Safes", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 258, Name = "اضافة وتعديل خزينة", NameEn = "Add and Edit Safe", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 2},
                    new Permission{Id = 259, Name = "حذف خزينة", NameEn = "Delete Safe", GroupId = 12, SysK = sysK,  IsDeleted = false,OrderNo = 3},
                    new Permission{Id = 260, Name = "عرض سجل الحركات علي الخزائن", NameEn = "View Safe Transaction", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 4},
                    new Permission{Id = 261, Name = "اضافة وتعديل حركة خزينة", NameEn = "Add and Edit Safe Transaction", GroupId = 12, SysK = sysK,  IsDeleted = false,OrderNo = 5},
                    new Permission{Id = 262, Name = "حذف حركة خزينة", NameEn = "Delete Safe Transaction", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 6},
                    new Permission{Id = 263, Name = "عرض تقرير الخزينة", NameEn = "View Safe Report", GroupId = 12, SysK = sysK,  IsDeleted = false,OrderNo = 7},
                    new Permission{Id = 264, Name = "تسوية الخزائن", NameEn = "Safes Reconciliation", GroupId = 12, SysK = sysK,  IsDeleted = false,OrderNo = 8},
                    new Permission{Id = 265, Name = "كشف الخزائن", NameEn = "Safe Statement", GroupId = 12, SysK = sysK, OrderNo = 9},
                    new Permission{Id = 266, Name = "تقرير الأيرادات والمصروفات", NameEn = "Revenues and Expenses Report", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 11},
                    new Permission{Id = 267, Name = "عرض اوامر التصنيع", NameEn = "View Manufacturing Orders", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 5},
                    new Permission{Id = 268, Name = "اضافة وتعديل امر تصنيع", NameEn = "Add and Edit Manufacturing Orders", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 6},
                    new Permission{Id = 269, Name = "حذف امر تصنيع", NameEn = "Delete Manufacturing Orders", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 7},
                    new Permission{Id = 270, Name = "حذف تحويل مخزني", NameEn = "Delete Stock Transfer", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 16},
                    new Permission{Id = 271, Name = "عرض حركة خامة", NameEn = "View Raw Material Movements", GroupId = 3, SysK = sysK,  IsDeleted = false,OrderNo = 18},
                    new Permission{Id = 272, Name = "عرض حركة صنف", NameEn = "View Raw Item Movements", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 17},
                    new Permission{Id = 273, Name = "تحصيل الفاتورة المحددة في حساب الدليفري", NameEn = "Collect the selected invoice in the delivery account.", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 35},
                    new Permission{Id = 274, Name = "تحصيل الكل في حساب الدليفري", NameEn = "Collect all in the delivery account.", GroupId = 1, SysK = sysK,  IsDeleted = false,OrderNo = 36},
                    new Permission{Id = 275, Name = "الغاء تحصيل الفاتورة المحددة في حساب الدليفري", NameEn = "Cancel collecting the selected invoice in the delivery account.", GroupId = 1, SysK = sysK, IsDeleted = false, OrderNo = 37},
                    new Permission{Id = 276, Name = "عرض سجل الهالك", NameEn = "View Damaged Items Log", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 19},
                    new Permission{Id = 277, Name = "اضافة وتعديل هالك", NameEn = "Add/Edit Damaged Item", GroupId = 3, SysK = sysK,  IsDeleted = false,OrderNo = 20},
                    new Permission{Id = 278, Name = "حذف هالك", NameEn = "Delete Damaged Item", GroupId = 3, SysK = sysK, IsDeleted = false, OrderNo = 21},
                    new Permission{Id = 279, Name = "اضافة وتعديل قاعة", NameEn = "Add/Edit Hall", GroupId = 13, SysK = sysK,  IsDeleted = false,OrderNo = 2},
                    new Permission{Id = 280, Name = "حذف قاعة", NameEn = "Delete Hall", GroupId = 13, SysK = sysK,  IsDeleted = false,OrderNo = 3},
                    new Permission{Id = 281, Name = "اضافة وتعديل جهاز", NameEn = "Add/Edit Device", GroupId = 13, SysK = sysK, IsDeleted = false, OrderNo = 4},
                    new Permission{Id = 282, Name = "حذف جهاز", NameEn = "Delete Device", GroupId = 13, SysK = sysK,  IsDeleted = false,OrderNo = 5},
                    new Permission{Id = 283, Name = "عرض القاعات والأجهزة", NameEn = "View Halls & Devices", GroupId = 13, SysK = sysK, IsDeleted = false, OrderNo = 1},
                    new Permission{Id = 284, Name = "عرض سجل جهات الصرف", NameEn = "View Expense Entity", GroupId = 6, SysK = sysK, IsDeleted = false, OrderNo = 4},
                    new Permission{Id = 285, Name = "عرض سجل الحضور والأنصراف", NameEn = "View Attendanc Log", GroupId = 11, SysK = sysK, IsDeleted = false, OrderNo = 16},
                    new Permission{Id = 286, Name = "استخدام كل الفروع", NameEn = "Use All Branches", GroupId = 4, SysK = sysK, IsDeleted = false, OrderNo = 50},
                    new Permission{Id = 287, Name = "عرض هامش الربح", NameEn = "View Profit Margin", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 19},
                    new Permission{Id = 288, Name = "عرض التقرير الشهري", NameEn = "View Monthly Report", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 20},
                    new Permission{Id = 289, Name = "عرض حسابات الشركاء", NameEn = "View Partners Manager", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 21},
                    new Permission{Id = 290, Name = "عرض سجل الأصول الثابتة", NameEn = "View Assets Manager", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 22},
                    new Permission{Id = 291, Name = "عرض تصنيفات الأصول الثابتة", NameEn = "View Asset Categories Manager", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 23},
                    new Permission{Id = 292, Name = "اضافه و تعديل حساب شركاء", NameEn = "Add/Edit Partner's Account", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 23},
                    new Permission{Id = 293, Name = "حذف حساب شركاء", NameEn = "Delete Partner's Account", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 23},
                    new Permission{Id = 294, Name = "اضافه وتعديل الاصول الثابتة", NameEn = "Add/Edit Asset", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 23},
                    new Permission{Id = 295, Name = "حذف الاصول الثابتة", NameEn = "Delete Asset", GroupId = 12, SysK = sysK, IsDeleted = false, OrderNo = 23},
                };
                var existingPermissions = dbase.Permissions
                                           .Where(p => p.SysK == sysK && p.IsDeleted != true)
                                           .ToList();

                dbase = new Entities(cs);
                foreach (var item in permissions)
                {
                    var oldPermission = dbase.Permissions
                        .FirstOrDefault(x => x.Id == item.Id && x.SysK == sysK);

                    if (oldPermission == null)
                    {
                        dbase.Permissions.Add(item);
                    }
                    else
                    {
                        oldPermission.Name = item.Name;
                        oldPermission.NameEn = item.NameEn;
                        oldPermission.GroupId = item.GroupId;
                        oldPermission.OrderNo = item.OrderNo;
                        oldPermission.IsDeleted = false;
                    }
                }

                var seedIds = permissions.Select(x => x.Id).ToList();

                var permissionsToDelete = dbase.Permissions
                    .Where(x => x.SysK == sysK
                             && x.IsDeleted != true
                             && !seedIds.Contains(x.Id))
                    .ToList();

                foreach (var item in permissionsToDelete)
                {
                    item.IsDeleted = true;
                }

                try
                {
                    dbase.SaveChanges();
                }
                catch (Exception ex)
                {
                    dbase = new Entities(cs);
                }
                #endregion


            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage);
                    }
                }
                throw;
            }
        }
    }
}
