using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickData.Models;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System;
using System.Data.Entity.Migrations;

namespace OneClickBusiness.Business
{
    public class FirstInstallBusiness : BaseService
    {
        Functions d = new Functions();

        public FirstInstallBusiness(UnitOfWork uow) : base(uow) { }

        public async Task<tbl_Company> AddCompanyAsync(CompanyDTO dto, int? companyId, string Phone = null)
        {
            var company = await Db.tbl_Company.FirstOrDefaultAsync(p => p.Id == companyId || p.branch_phone == Phone);
            var isNew = company == null;

            if (isNew)
            {
                company = new tbl_Company
                {
                    Id = 1,
                    SysK = Guid.NewGuid().ToString(),
                    CreatedDate = DateTime.Now
                };

                Db.tbl_Company.Add(company);
            }
            else
            {
                company.LastModifiedDate = DateTime.Now;
            }

            company.branch_name = dto.Name;
            company.branch_manager = dto.Manager;
            company.branch_address = dto.Address;
            company.email = dto.Email;
            company.branch_phone = dto.Phone;
            company.branch_mobile = dto.Mobile1;
            company.branch_mobile2 = dto.Mobile2;
            company.LogoUrl = dto.LogoUrl;
            company.logo = dto.Logo;

            await Uow.db.SaveChangesAsync();

            return company;
        }

        public async Task<tbl_branches> AddBranchAsync(BranchDTO dto, string sysK, int? branchid)
        {
            var branch = Uow.db.tbl_branches.FirstOrDefault(b => (branchid == null|| b.Id==branchid) && b.SysK == sysK);

            if (string.IsNullOrWhiteSpace(dto.Mobile1))
            {
                throw new NotFoundException(Messages.MobileRequired);
            }

            if (branch == null)
            {
                branch = new tbl_branches
                {
                    Id = 1,
                    SysK = sysK,
                    CreatedDate = DateTime.Now,
                };

                Uow.db.tbl_branches.Add(branch);
            }
            else
            {
                branch.LastModifiedDate = DateTime.Now;
            }

            branch.Locale = "مصري";
            branch.branch_name = dto.Name;
            branch.branch_manager = dto.Manager;
            branch.branch_address = dto.Address;
            branch.email = dto.Email;
            branch.branch_phone = dto.Phone;
            branch.branch_mobile = dto.Mobile1;
            branch.branch_mobile2 = dto.Mobile2;
            branch.IsDeleted = false;
            branch.company_Id = dto.companyId;

            try
            {
                Uow.db.tbl_branches.AddOrUpdate(branch);
                await Uow.db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(Messages.ErrorWhileSaving, ex);
            }

            return branch;
        }

        public async Task<tbl_stores> AddStoreAsync(StoreDTO dto, string sysK, string storeid)
        {
            var existstore = await Uow.db.tbl_stores.FirstOrDefaultAsync(b => b.Id == storeid);
            if (existstore == null)
            {
                existstore = new tbl_stores
                {
                    Id = "b" + dto.branch_id + "-" + d.GenerateId(6),
                    CreatedDate = DateTime.Now,
                    SysK = sysK,
                };
                Uow.db.tbl_stores.Add(existstore);
            }
            else
            {
                existstore.LastModifiedDate = DateTime.Now;
            }
            existstore.store_name = dto.Name;
            existstore.store_address = dto.Address;
            existstore.store_phone = dto.Phone;
            existstore.store_resident = dto.StoreResident;
            existstore.branch_id = dto.branch_id;
            existstore.IsDeleted = false;


            try
            {
                await Uow.db.SaveChangesAsync();

                return existstore;
            }
            catch (Exception ex)
            {
                throw new Exception(Messages.ErrorWhileSaving, ex);
            }
        }

        public async Task<tbl_users> AddUserAsync(UserDTO dto, string sysK)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var user = new tbl_users
                    {
                        Id = $"b{dto.BranchId}-{d.GenerateId(6)}",
                        Authourized = true,
                        branch_id = dto.BranchId,
                        Is_Admin = true,
                        Is_SuperAdmin = true,
                        user_email = dto.Email,
                        user_name = dto.Name,
                        user_username = dto.username,
                        user_password = dto.Pass,
                        No = 1,
                        CreatedDate = DateTime.Now,
                        SysK = sysK
                    };

                    Db.tbl_users.Add(user);

                    if ((user.Is_Admin ?? false) || (user.Is_SuperAdmin ?? false))
                    {
                        var admin = new tbl_admin
                        {
                            Id = Guid.NewGuid().ToString(),
                            UserId = Functions.Encrypt(user.Id),
                            IsDeleted = false,
                            InsertDate = DateTime.Now,
                            CreatedDate = DateTime.Now,
                            SysK = sysK
                        };

                        Db.tbl_admin.Add(admin);
                    }

                    await Db.SaveChangesAsync();
                    transaction.Commit();

                    return user;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception(Messages.ErrorWhileSaving, ex);
                }
            }
        }

        public async Task SetDefaultData()
        {
            #region update default units
            List<tbl_units> units = new List<tbl_units>
{
    new tbl_units{Id = "1", Name = "قطعة", IsMainUnit = true, IsDeleted = false, QuantityFromParent = 1, SysK = SysK, CreatedDate = DateTime.Now},
    new tbl_units{Id = "2", Name = "جرام", IsMainUnit = true, IsDeleted = false, QuantityFromParent = 1, SysK = SysK, CreatedDate = DateTime.Now},
    new tbl_units{Id = "3", Name = "كيلو جرام", IsMainUnit = false, ParentUnitId = "2", IsDeleted = false, QuantityFromParent = 1000, SysK = SysK, CreatedDate = DateTime.Now},
    new tbl_units{Id = "4", Name = "ساعة", IsMainUnit = true, IsDeleted = false, QuantityFromParent = 1, SysK = SysK, CreatedDate = DateTime.Now}
};

            // 1. Get existing unit IDs from the database
            var existingUnitIds = await Db.tbl_units
                .Where(o => o.SysK == SysK && o.IsDeleted != true)
                .Select(x => x.Id)
                .ToListAsync();

            // 2. Filter out units that already exist in the DB
            var newUnits = units.Where(u => !existingUnitIds.Contains(u.Id)).ToList();

            // 3. Insert only the non-existing ones
            if (newUnits.Any())
            {
                try
                {
                    Db.tbl_units.AddRange(newUnits);
                    await Db.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            #endregion

            #region update default sizes
            List<tbl_sizes> sizes = new List<tbl_sizes>
            {
                new tbl_sizes{Id = "1", SizeName = "صغير", SysK = SysK, CreatedDate = DateTime.Now},
                new tbl_sizes{Id = "2", SizeName = "وسط", SysK = SysK, CreatedDate = DateTime.Now},
                new tbl_sizes{Id = "3", SizeName = "كبير", SysK = SysK, CreatedDate = DateTime.Now},
                new tbl_sizes{Id = "4", SizeName = "عائلي", SysK = SysK, CreatedDate = DateTime.Now}
            };
            try
            {
                Db.tbl_sizes.AddRange(sizes);
                await Db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
            #endregion

            #region update Constraints Types
            var constraintsIds = await Db.tbl_constraint_types.Where(c => c.SysK == SysK && c.IsDeleted != true).Select(x => x.Id).ToListAsync();

            List<tbl_constraint_types> stockTypes = new List<tbl_constraint_types>
            {
                    new tbl_constraint_types {
                        Id = "1",
                        Name = "فاتورة شراء",
                        Is_In = true,
                        SysK = SysK,
                        IsDeleted = false
                    },new tbl_constraint_types {
                        Id = "2",
                        Name = "فاتورة بيع",
                        Is_In = false,
                        SysK = SysK,
                        IsDeleted = false
                    },new tbl_constraint_types {
                        Id = "3",
                        Name = "مرتجع شراء",
                        Is_In = false,
                        SysK = SysK,
                        IsDeleted = false
                    },new tbl_constraint_types {
                        Id = "4",
                        Name = "مرتجع بيع",
                        Is_In = true,
                        SysK = SysK,
                        IsDeleted = false
                    },new tbl_constraint_types {
                        Id = "5",
                        Name = "امر تلف",
                        Is_In = false,
                        SysK = SysK,
                        IsDeleted = false
                    },new tbl_constraint_types {
                        Id = "6",
                        Name = "امر محروقات",
                        Is_In = false,
                        SysK = SysK,
                        IsDeleted = false
                    },new tbl_constraint_types {
                        Id = "7",
                        Name = "تحويل لمخزن",
                        Is_In = false,
                        SysK = SysK,
                        IsDeleted = false
                    },new tbl_constraint_types {
                        Id = "8",
                        Name = "محول من مخزن",
                        Is_In = true,
                        SysK = SysK,
                        IsDeleted = false
                    },new tbl_constraint_types {
                        Id = "9",
                        Name = "تسوية جرد",
                        Is_In = null,
                        SysK = SysK,
                        IsDeleted = false
                    },new tbl_constraint_types {
                        Id = "10",
                        Name = "رصيد افتتاحي",
                        Is_In = true,
                        SysK = SysK,
                        IsDeleted = false
                    },new tbl_constraint_types {
                        Id = "11",
                        Name = "إستهلاك عمال",
                        Is_In = false,
                        SysK = SysK,
                        IsDeleted = false
                    },new tbl_constraint_types {
                        Id = "12",
                        Name = "استهلاك تصنيع",
                        Is_In = false,
                        SysK = SysK,
                        IsDeleted = false
                    },new tbl_constraint_types {
                        Id = "13",
                        Name = "انتاج تصنيع",
                        Is_In = true,
                        SysK = SysK,
                        IsDeleted = false
                    }
            };

            try
            {
                Db.tbl_constraint_types.AddRange(stockTypes);
                await Db.SaveChangesAsync();
            }
            catch (Exception ex) { throw; }
            #endregion
            #region update Safe Money Constraints Types
            var moneySafesconstraintsIds = await Db.tbl_MoneySafeConstraints.Where(c => c.SysK == SysK && c.IsDeleted != true).Select(x => x.Id).ToListAsync();

            List<tbl_MoneySafeConstraints> consrianTypes = new List<tbl_MoneySafeConstraints>() {
                    new tbl_MoneySafeConstraints {
                        Id = "1",
                        Name = "تحويل من خزينة فرعية",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = SysK,
                    },
                    new tbl_MoneySafeConstraints {
                        Id = "2",
                        Name = "تحويل الي خزينة فرعية",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = SysK,
                    },
                    new tbl_MoneySafeConstraints {
                        Id = "3",
                        Name = "تحصيل فيزا من فاتورة بيع",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = SysK,
                    },
                    new tbl_MoneySafeConstraints {
                        Id = "4",
                        Name = "تحصيل تحويل بنكي من فاتورة بيع",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = SysK,
                    },
                    new tbl_MoneySafeConstraints {
                        Id = "5",
                        Name = "تحويل من الخزينة الي خارج السيستم",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = SysK,
                    },
                    new tbl_MoneySafeConstraints {
                        Id = "6",
                        Name = "تحويل من خارج السيستم الي الخزينة",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false,
                        SysK = SysK,
                    }
            };

            try
            {
                Db.tbl_MoneySafeConstraints.AddRange(consrianTypes);
                await Db.SaveChangesAsync();
            }
            catch (Exception ex) { }

            #endregion
            #region permissions Group
            List<PermissionGroup> permissionsGroup = new List<PermissionGroup>
            {
                       new PermissionGroup{Id = 1, Name = "المبيعات", BranchId = null, SysK = SysK, IsDeleted = false},
                       new PermissionGroup{Id = 2, Name = "المشتريات", BranchId = null, SysK = SysK, IsDeleted = false},
                       new PermissionGroup{Id = 3, Name = "المخازن", BranchId = null, SysK = SysK, IsDeleted = false},
                       new PermissionGroup{Id = 4, Name = "الاكواد الرئيسية", BranchId = null, SysK = SysK, IsDeleted = false},
                       new PermissionGroup{Id = 5, Name = "الاعدادات", BranchId = null, SysK = SysK, IsDeleted = false},
                       new PermissionGroup{Id = 6, Name = "المصروفات", BranchId = null, SysK = SysK, IsDeleted = false},
                       new PermissionGroup{Id = 7, Name = "المستخدمين", BranchId = null, SysK = SysK, IsDeleted = false},
                       new PermissionGroup{Id = 8, Name = "العملاء", BranchId = null, SysK = SysK, IsDeleted = false},
                       new PermissionGroup{Id = 9, Name = "الموردين", BranchId = null, SysK = SysK, IsDeleted = false},
                       new PermissionGroup{Id = 10, Name = "طباعة تقارير", BranchId = null, SysK = SysK, IsDeleted = false},
                       new PermissionGroup{Id = 11, Name = "شئون الموظفين", BranchId = null, SysK = SysK, IsDeleted = false},
            };
            foreach (var item in permissionsGroup)
            {
                try
                {
                    Db.PermissionGroups.Add(item);
                    await Db.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            #endregion
            #region permissions
            List<Permission> permissions = new List<Permission>
            {
                new Permission{Id = 16, Name = "تجميع المشتريات بالخامات", NameEn = "Collect Purchases by Components", GroupId = 2, SysK = SysK, IsDeleted = false},
                new Permission{Id = 17, Name = "رصيد الاصناف", NameEn = "Items Balance", GroupId = 3, SysK = SysK, IsDeleted = false},
                new Permission{Id = 18, Name = "رصيد الخامات", NameEn = "Components Balance", GroupId = 3, SysK = SysK, IsDeleted = false},
                new Permission{Id = 19, Name = "رصيد المخزن", NameEn = "Store Balance", GroupId = 3, SysK = SysK, IsDeleted = false},
                new Permission{Id = 20, Name = "جرد المخزون", NameEn = "Inventory Count", GroupId = 3, SysK = SysK, IsDeleted = false},
                new Permission{Id = 21, Name = "إذونات الصرف", NameEn = "Exchange Permissions", GroupId = 3, SysK = SysK, IsDeleted = false},
                new Permission{Id = 22, Name = "إذونات الإستلام", NameEn = "Receipt Permissions", GroupId = 3, SysK = SysK, IsDeleted = false},
                new Permission{Id = 23, Name = "عرض التحويلات المخزنية", NameEn = "View Stock Transfers", GroupId = 3, SysK = SysK, IsDeleted = false},
                new Permission{Id = 24, Name = "قيمة المخزن", NameEn = "Store Value", GroupId = 3, SysK = SysK, IsDeleted = false},
                new Permission{Id = 25, Name = "تسوية الجرد", NameEn = "Inventory Settlement", GroupId = 3, SysK = SysK, IsDeleted = false},

                new Permission{Id = 26, Name = "إضافة مورد", NameEn = "Add Vendor", GroupId = 9, SysK = SysK, IsDeleted = false},
                new Permission{Id = 27, Name = "عرض بيانات الموردين", NameEn = "View Vendors Data", GroupId = 9, SysK = SysK, IsDeleted = false},
                new Permission{Id = 28, Name = "سجل سداد الموردين", NameEn = "Vendors Payment Log", GroupId = 9, SysK = SysK, IsDeleted = false},
                new Permission{Id = 29, Name = "اضافة وتعديل سداد مورد", NameEn = "Add and Edit Vendor Payment", GroupId = 9, SysK = SysK, IsDeleted = false},
                new Permission{Id = 30, Name = "حذف سداد مورد", NameEn = "Delete Vendor Payment", GroupId = 9, SysK = SysK, IsDeleted = false},
                new Permission{Id = 31, Name = "سجل التحويلات البنكية للموردين", NameEn = "Bank Transfers Log for Vendors", GroupId = 9, SysK = SysK, IsDeleted = false},
                new Permission{Id = 32, Name = "سجل الشيكات للموردين", NameEn = "Cheques Log for Vendors", GroupId = 9, SysK = SysK, IsDeleted = false},
                new Permission{Id = 33, Name = "عرض كشف حساب مورد", NameEn = "View Vendor Account Statement", GroupId = 9, SysK = SysK, IsDeleted = false},

                new Permission{Id = 34, Name = "إضافة عميل", NameEn = "Add Client", GroupId = 8, SysK = SysK, IsDeleted = false},
                new Permission{Id = 35, Name = "عرض بيانات العملاء", NameEn = "View Clients Data", GroupId = 8, SysK = SysK, IsDeleted = false},
                new Permission{Id = 36, Name = "سجل سداد العملاء", NameEn = "Clients Payment Log", GroupId = 8, SysK = SysK, IsDeleted = false},
                new Permission{Id = 37, Name = "إضافة وتعديل سداد عميل", NameEn = "Add and Edit Client Payment", GroupId = 8, SysK = SysK, IsDeleted = false},
                new Permission{Id = 38, Name = "حذف سداد عميل", NameEn = "Delete Client Payment", GroupId = 8, SysK = SysK, IsDeleted = false},
                new Permission{Id = 39, Name = "سجل التحويلات البنكية للعملاء", NameEn = "Bank Transfers Log for Clients", GroupId = 8, SysK = SysK, IsDeleted = false},
                new Permission{Id = 40, Name = "سجل الشيكات للعملاء", NameEn = "Cheques Log for Clients", GroupId = 8, SysK = SysK, IsDeleted = false},
                new Permission{Id = 41, Name = "عرض كشف حساب عميل", NameEn = "View Client Account Statement", GroupId = 8, SysK = SysK, IsDeleted = false},
                new Permission{Id = 42, Name = "حذف زبون", NameEn = "Delete Client", GroupId = 8, SysK = SysK, IsDeleted = false},

                new Permission{Id = 43, Name = "حذف مورد", NameEn = "Delete Vendor", GroupId = 9, SysK = SysK, IsDeleted = false},
                new Permission{Id = 44, Name = "حذف مصروف", NameEn = "Delete Expense", GroupId = 6, SysK = SysK, IsDeleted = false},
                new Permission{Id = 45, Name = "عرض سجل القبض والصرف", NameEn = "View Receipts and Payments Log", GroupId = 6, SysK = SysK, IsDeleted = false},
                new Permission{Id = 46, Name = "اضافة عملية قبض وصرف", NameEn = "Add Receipt and Payment Transaction", GroupId = 6, SysK = SysK, IsDeleted = false},
                new Permission{Id = 47, Name = "حذف عملية قبض وصرف", NameEn = "Delete Receipt and Payment Transaction", GroupId = 6, SysK = SysK, IsDeleted = false},

                new Permission{Id = 48, Name = "عرض تقارير الخزينة", NameEn = "View Safe Reports", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 49, Name = "فتح الدرج", NameEn = "Open Cash Drawer", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 50, Name = "غلق الدرج", NameEn = "Close Cash Drawer", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 51, Name = "عرض سجل الارباح والخسائر", NameEn = "View Profit and Loss Log", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 52, Name = "عرض سجل المديونات", NameEn = "View Payables Log", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 53, Name = "عرض سجل المستحقات", NameEn = "View Receivables Log", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 54, Name = "عرض سجل النشاطات", NameEn = "View Activity Log", GroupId = 4, SysK = SysK, IsDeleted = false},

                new Permission{Id = 55, Name = "النسخ الإحتياطي", NameEn = "Backup", GroupId = 5, SysK = SysK, IsDeleted = false},
                new Permission{Id = 56, Name = "استعادة النسخة الإحتياطية", NameEn = "Restore Backup", GroupId = 5, SysK = SysK, IsDeleted = false},
                new Permission{Id = 57, Name = "استيراد وتصدير ملفات البيانات", NameEn = "Import and Export Data Files", GroupId = 5, SysK = SysK, IsDeleted = false},
                new Permission{Id = 58, Name = "عرض الأقسام", NameEn = "View Categories", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 59, Name = "إضافة وتعديل الأقسام", NameEn = "Add and Edit Categories", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 60, Name = "حذف قسم", NameEn = "Delete Category", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 61, Name = "عرض الخامات", NameEn = "View Components", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 62, Name = "إضافة وتعديل خامة", NameEn = "Add and Edit Component", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 63, Name = "حذف خامة", NameEn = "Delete Component", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 64, Name = "عرض الأصناف", NameEn = "View Items", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 65, Name = "إضافة وتعديل صنف", NameEn = "Add and Edit Item", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 66, Name = "حذف صنف", NameEn = "Delete Item", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 67, Name = "عرض الوحدات", NameEn = "View Units", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 68, Name = "إضافة وتعديل وحدة", NameEn = "Add and Edit Unit", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 69, Name = "حذف وحدة", NameEn = "Delete Unit", GroupId = 4, SysK = SysK, IsDeleted = false},

                new Permission{Id = 70, Name = "عرض سجل المستخدمين", NameEn = "View Users Log", GroupId = 7, SysK = SysK, IsDeleted = false},
                new Permission{Id = 71, Name = "تعين صلاحيات المستخدمين", NameEn = "Assign User Permissions", GroupId = 7, SysK = SysK, IsDeleted = false},
                new Permission{Id = 72, Name = "إضافة وتعديل مستخدم", NameEn = "Add and Edit User", GroupId = 7, SysK = SysK, IsDeleted = false},
                new Permission{Id = 73, Name = "إلغاء سماحية مستخدم", NameEn = "Revoke User Permission", GroupId = 7, SysK = SysK, IsDeleted = false},
                new Permission{Id = 74, Name = "عرض سجل الطيارين", NameEn = "View Drivers Log", GroupId = 7, SysK = SysK, IsDeleted = false},
                new Permission{Id = 75, Name = "إضافة وتعديل طيار", NameEn = "Add and Edit Driver", GroupId = 7, SysK = SysK, IsDeleted = false},
                new Permission{Id = 76, Name = "حذف طيار", NameEn = "Delete Driver", GroupId = 7, SysK = SysK, IsDeleted = false},
                new Permission{Id = 77, Name = "عرض سجل كابتن الصالة", NameEn = "View Hall Captains Log", GroupId = 7, SysK = SysK, IsDeleted = false},
                new Permission{Id = 78, Name = "إضافة وتعديل كابتن", NameEn = "Add and Edit Captain", GroupId = 7, SysK = SysK, IsDeleted = false},
                new Permission{Id = 79, Name = "حذف كابتن صالة", NameEn = "Delete Hall Captain", GroupId = 7, SysK = SysK, IsDeleted = false},
                new Permission{Id = 80, Name = "عرض سجل الورديات", NameEn = "View Sessions Log", GroupId = 7, SysK = SysK, IsDeleted = false},

                new Permission{Id = 81, Name = "عرض الطاولات", NameEn = "View Tables", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 82, Name = "إضافة وتعديل طاولة", NameEn = "Add and Edit Table", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 83, Name = "حذف طاولة", NameEn = "Delete Table", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 84, Name = "إضافة وتعديل حجز طاولة", NameEn = "Add and Edit Table Reservation", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 85, Name = "حذف حجز طاولة", NameEn = "Delete Table Reservation", GroupId = 4, SysK = SysK, IsDeleted = false},

                new Permission{Id = 86, Name = "إضافة جرد مخزني", NameEn = "Add Inventory Count", GroupId = 3, SysK = SysK, IsDeleted = false},
                new Permission{Id = 87, Name = "اضافة تحويل مخزني", NameEn = "Add Stock Transfer", GroupId = 3, SysK = SysK, IsDeleted = false},
                new Permission{Id = 88, Name = "حذف جرد مخزني", NameEn = "Delete Inventory Count", GroupId = 3, SysK = SysK, IsDeleted = false},

                new Permission{Id = 89, Name = "إضافة وتعديل جهة صرف", NameEn = "Add and Edit Expense Party", GroupId = 6, SysK = SysK, IsDeleted = false},
                new Permission{Id = 90, Name = "حذف جهة صرف", NameEn = "Delete Expense Party", GroupId = 6, SysK = SysK, IsDeleted = false},

                new Permission{Id = 91, Name = "الطلبات المحذوفة", NameEn = "Deleted Orders", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 92, Name = "اضافة وتسوية جرد", NameEn = "Add and Settle Inventory Count", GroupId = 3, SysK = SysK, IsDeleted = false},
                new Permission{Id = 93, Name = "الإعدادات", NameEn = "Settings", GroupId = 5, SysK = SysK, IsDeleted = false},
                new Permission{Id = 94, Name = "عرض الطلبات قيد التجهيز", NameEn = "View Orders in Progress", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 95, Name = "المطلوب توصيله", NameEn = "Pending Delivery Orders", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 96, Name = "عرض التيك اواي الحالي", NameEn = "View Current Takeaway Orders", GroupId = 1, SysK = SysK, IsDeleted = false},

                new Permission{Id = 97, Name = "إضافة وتعديل موظف", NameEn = "Add and Edit Employee", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 98, Name = "حذف موظف", NameEn = "Delete Employee", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 99, Name = "إضافة إستهلاك موظف", NameEn = "Add Employee Consumption", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 100, Name = "عرض استهلاك الموظفين", NameEn = "View Employee Consumption", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 101, Name = "حذف استهلاك موظف", NameEn = "Delete Employee Consumption", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 102, Name = "عرض سجل الموظفين", NameEn = "View Employees Log", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 103, Name = "عرض سجل السلف", NameEn = "View Advances Log", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 104, Name = "اضافة وتعديل السلفة", NameEn = "Add and Edit Advance", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 105, Name = "عرض سجل سداد الموظفين", NameEn = "View Employee Payments Log", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 106, Name = "اضافة وتعديل سداد الموظفين", NameEn = "Add and Edit Employee Payment", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 107, Name = "عرض سجل الحوافز والمكافآت", NameEn = "View Incentives and Rewards Log", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 108, Name = "اضافة وتعديل الحوافز والمكافآت", NameEn = "Add and Edit Incentives and Rewards", GroupId = 11, SysK = SysK, IsDeleted = false},

                new Permission{Id = 109, Name = "حفظ صلاحيات مستخدم", NameEn = "Save User Permissions", GroupId = 7, SysK = SysK, IsDeleted = false},
                new Permission{Id = 110, Name = "طباعة التقارير", NameEn = "Print Reports", GroupId = 10, SysK = SysK, IsDeleted = false},
                new Permission{Id = 111, Name = "حذف فاتورة مشتريات", NameEn = "Delete Purchase Invoice", GroupId = 2, SysK = SysK, IsDeleted = false},
                new Permission{Id = 112, Name = "تفاصيل طلب فاتورة شراء", NameEn = "Purchase Invoice Order Details", GroupId = 2, SysK = SysK, IsDeleted = false},
                new Permission{Id = 113, Name = "عرض فواتير مبيعات الوردية الحالية", NameEn = "View Current Session Sales Invoices", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 114, Name = "عرض سجل رواتب الموظفين", NameEn = "View Employee Salaries Log", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 115, Name = "سداد راتب موظف", NameEn = "Pay Employee Salary", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 116, Name = "تفاصيل الجلسة", NameEn = "Session Details", GroupId = 10, SysK = SysK, IsDeleted = false},
                new Permission{Id = 117, Name = "حذف سلفة", NameEn = "Delete Advance", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 118, Name = "اضافة وتعديل حضور", NameEn = "Add and Edit Attendance", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 119, Name = "حذف حضور", NameEn = "Delete Attendance", GroupId = 11, SysK = SysK, IsDeleted = false},
                new Permission{Id = 120, Name = "حذف حافز او مكافأة", NameEn = "Delete Incentive or Reward", GroupId = 11, SysK = SysK, IsDeleted = false},

                new Permission{Id = 121, Name = "استعادة الطلب المحذوف", NameEn = "Restore Deleted Order", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 122, Name = "تفاصيل اذونات الصرف والاستلام", NameEn = "Exchange and Receipt Permissions Details", GroupId = 3, SysK = SysK, IsDeleted = false},
                new Permission{Id = 123, Name = "سداد الديون", NameEn = "Pay Debts", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 124, Name = "تحصيل المستحقات", NameEn = "Collect Receivables", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 125, Name = "حذف نهائي للفاتورة", NameEn = "Permanent Invoice Deletion", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 126, Name = "اضافة خصم فاتورة بيع", NameEn = "Add Sale Invoice Discount", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 127, Name = "تعديل تام علي فاتورة بيع", NameEn = "Full Edit on Sale Invoice", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 128, Name = "نقل حساب الطاولة الي طاولة اخري", NameEn = "Transfer Table Account to Another Table", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 129, Name = "تقسيم الشيك الي شيكات متعددة", NameEn = "Split Bill into Multiple Bills", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 130, Name = "عرض فواتير الديليفري لليوم السابق", NameEn = "View Previous Day Delivery Invoices", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 131, Name = "تغير الطيار علي الفاتورة", NameEn = "Change Driver on Invoice", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 132, Name = "عرض سجل العملاء الغير نشطين", NameEn = "View Inactive Clients Log", GroupId = 8, SysK = SysK, IsDeleted = false},

                new Permission{Id = 200, Name = "عرض احصائيات الشاشة الرئيسية", NameEn = "View Dashboard Statistics", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 201, Name = "عرض طباعة تفاصيل اليومية", NameEn = "View Print Journal Details", GroupId = 4, SysK = SysK, IsDeleted = false},
                new Permission{Id = 202, Name = "تسجيل الدفع اجل خلال عملية البيع", NameEn = "Register Credit Payment During Sale", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 203, Name = "تغير قيمة الخدمة خلال عملية البيع", NameEn = "Change Service Fee During Sale", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 204, Name = "تغير قيمة الضريبة خلال عملية البيع", NameEn = "Change Tax Value During Sale", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 205, Name = "حذف صنف عند تعديل فاتورة", NameEn = "Delete Item When Editing Invoice", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 206, Name = "نقل صنف من فاتورة لفاتورة اخري", NameEn = "Transfer Item from Invoice to Another", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 207, Name = "عمل فاتورة بيع تيك اوي", NameEn = "Create Takeaway Sale Invoice", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 208, Name = "عمل فاتورة بيع ديليفيري", NameEn = "Create Delivery Sale Invoice", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 209, Name = "عمل فاتورة بيع صالة", NameEn = "Create Dine-in Sale Invoice", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 210, Name = "تغير سعر المنتج خلال عملية البيع", NameEn = "Change Product Price During Sale", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 211, Name = "تقليل الكمية عند التعديل علي فاتورة", NameEn = "Reduce Quantity When Editing Invoice", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 212, Name = "طباعة فاتورة البيع", NameEn = "Print Sale Invoice", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 213, Name = "انهاء فاتورة البيع", NameEn = "Finalize Sale Invoice", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 214, Name = "تعديل سداد عميل", NameEn = "Edit Client Payment", GroupId = 8, SysK = SysK, IsDeleted = false},
                new Permission{Id = 215, Name = "بحث عن فواتير", NameEn = "Search Invoices", GroupId = 1, SysK = SysK, IsDeleted = false},
                new Permission{Id = 216, Name = "تعديل سداد مورد", NameEn = "Edit Vendor Payment", GroupId = 9, SysK = SysK, IsDeleted = false},
                new Permission{Id = 217, Name = "عمل فاتورة بيع بالسيارة", NameEn = "Create Drive-Through Sale Invoice", GroupId = 1, SysK = SysK, IsDeleted = false}
                    };
            foreach (var item in permissions)
            {
                try
                {
                    Db.Permissions.Add(item);
                    await Db.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            #endregion

            await Db.SaveChangesAsync();
        }

        public async Task DeleteAllDataAsync()
        {
            using (var transaction = Uow.db.Database.BeginTransaction())
            {
                try
                {
                    Uow.db.tbl_stores.RemoveRange(Uow.db.tbl_stores);
                    Uow.db.tbl_branches.RemoveRange(Uow.db.tbl_branches);
                    Uow.db.tbl_Company.RemoveRange(Uow.db.tbl_Company);
                    Uow.db.tbl_users.RemoveRange(Uow.db.tbl_users);

                    await Uow.db.SaveChangesAsync();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception(Messages.ErrorWhileSaving, ex);
                }
            }
        }
        public async Task DeleteSystemSetupAsync(string sysK)
        {
            if (string.IsNullOrWhiteSpace(sysK)) return;
            var branches = Uow.db.tbl_branches
                .Where(b => b.SysK == sysK)
                .ToList();

            var branchIds = branches.Select(b => b.Id).ToList();

            var stores = Uow.db.tbl_stores
                .Where(s => s.SysK == sysK)
                .ToList();
            var users = Uow.db.tbl_users
                .Where(u => u.SysK == sysK)
                .ToList();
            var company = Uow.db.tbl_Company
                .FirstOrDefault(c => c.SysK == sysK);
            if (stores.Any())
                Uow.db.tbl_stores.RemoveRange(stores);

            if (users.Any())
                Uow.db.tbl_users.RemoveRange(users);

            if (branches.Any())
                Uow.db.tbl_branches.RemoveRange(branches);

            if (company != null)
                Uow.db.tbl_Company.Remove(company);

            await Uow.db.SaveChangesAsync();
        }

    }
}
