using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Auto_Mapper;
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
using System.Data;
using System;

namespace OneClickBusiness.Business
{
    public class CategoryBusiness : BaseService
    {
        Functions f;

        public CategoryBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public int GetNextNo()
        {
            return ((Db.tbl_categories
                .Where(p => p.SysK == SysK)
                .Max(p => (int?)p.category_no)) ?? 0) + 1;
        }

        public async Task<PagedResponse<CategoryVM>> GetAllAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query =
                from c in Db.tbl_categories
                join m in Db.ItemsMenus
                    .Where(x => x.IsDeleted != true && x.SysK == SysK)
                    on c.MenuId equals m.Id into mj
                from m in mj.DefaultIfEmpty()
                where c.IsDeleted != true && c.SysK == SysK
                select new CategoryVM
                {
                    Id = c.Id,
                    No = c.category_no,
                    CategoryName = c.category_name,
                    CategoryDescription = c.category_description,
                    IsAddition = c.Is_Additions,
                    MenuName = m != null ? m.Name : string.Empty,
                    MenuId = c.MenuId,
                    IsVisable = c.isVisable,
                    ImagePath = c.ImagePath,
                    DiscountPercent = c.DiscountPer,
                    EMenuSubCategoryId = c.EMenuSubCategoryId
                };

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(x => x.CategoryName.Contains(search));
            }

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                query = query.OrderByDescending(x => x.No);
            }

            var totalCounts = await query.CountAsync();

            var data = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            return PagedResponse<CategoryVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

    public async Task<CategoryVM> GetById(string id)
        {
            var category = await (
                                from c in Db.tbl_categories
                                join m in Db.ItemsMenus
                                    .Where(x => x.IsDeleted != true && x.SysK == SysK)
                                    on c.MenuId equals m.Id into mj
                                from m in mj.DefaultIfEmpty()
                                where c.IsDeleted != true
                                      && c.SysK == SysK
                                      && c.Id == id
                                select new CategoryVM
                                {
                                    Id = c.Id,
                                    No = c.category_no,
                                    CategoryName = c.category_name,
                                    CategoryDescription = c.category_description,
                                    IsAddition = c.Is_Additions,
                                    MenuName = m != null ? m.Name : string.Empty,
                                    MenuId = c.MenuId,
                                    IsVisable = c.isVisable,
                                    ImagePath = c.ImagePath,
                                    DiscountPercent = c.DiscountPer,
                                    EMenuSubCategoryId = c.EMenuSubCategoryId
                                }
                            ).FirstOrDefaultAsync();


            if (category == null)
                throw new NotFoundException(Messages.ItemNotFound);

            var result = AutoMapperConfig._mapper.Map<CategoryVM>(category);

            return result;
        }

        public async Task<CategoryVM> AddEditAsync(CategoryDTO dto, string Id = null)
        {
            if (dto.MenuId is null || dto.MenuId == 0)
            {
                throw new BadRequestException(Messages.DataRequired);
            }
            using (var tx = Db.Database.BeginTransaction())
            {
                try
                {
                    var serverChangeDTOs = new List<ServerChangeDTO>();

                    tbl_categories category;
                    bool isNew = string.IsNullOrWhiteSpace(Id);

                    if (isNew)
                    {
                        if (await ExistsByNameAsync(dto.CategoryName))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        category = new tbl_categories
                        {
                            Id = Guid.NewGuid().ToString(),
                            category_no = GetNextNo(),
                            SysK = SysK,
                            CreatedUserId = UserId,
                            CreatedDate = DateTime.Now,
                            IsDeleted = false,
                            Is_Additions = false
                        };

                        Db.tbl_categories.Add(category);
                    }
                    else
                    {
                        category = await Db.tbl_categories
                            .FirstOrDefaultAsync(p =>
                                p.Id == Id &&
                                p.SysK == SysK &&
                                p.IsDeleted != true);

                        if (category == null)
                            throw new NotFoundException(Messages.ItemNotFound);

                        if (await ExistsByNameAsync(dto.CategoryName, Id))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        category.LastActionUserId = UserId;
                        category.LastModifiedDate = DateTime.Now;
                        category.IsDeleted = false;
                    }

                    // =========================
                    // البيانات الأساسية
                    // =========================
                    category.category_name = dto.CategoryName;
                    category.category_description = dto.CategoryDescription;

                    category.branch_id = Db.tbl_users
                        .Where(u => u.SysK == SysK &&
                                    u.IsDeleted != true &&
                                    u.Id == UserId)
                        .Select(u => u.branch_id)
                        .FirstOrDefault();

                    category.isVisable = dto.IsVisable;
                    category.MenuId = dto.MenuId;
                    category.DiscountPer = dto.DiscountPer;
                    category.ImagePath = dto.ImagePath;

                    await Db.SaveChangesAsync();

                    // =========================
                    // إدارة الطابعة
                    // =========================
                    var printer = Db.tbl_CategoryPrinter.FirstOrDefault(p => p.CategoryId == category.Id && p.SysK == SysK && p.IsDeleted != true);

                    if (!dto.UseMainPrinter && !string.IsNullOrEmpty(dto.KitchenPrinterName))
                    {
                        if (printer != null)
                        {
                            printer.KitchenPrinterName = dto.KitchenPrinterName;

                            serverChangeDTOs.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_CategoryPrinter",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", printer.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                        else
                        {
                            printer = new tbl_CategoryPrinter
                            {
                                Id = Guid.NewGuid().ToString(),
                                CategoryId = category.Id,
                                KitchenPrinterName = dto.KitchenPrinterName,
                                SysK = SysK,
                                IsDeleted = false
                            };

                            Db.tbl_CategoryPrinter.Add(printer);

                            serverChangeDTOs.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_CategoryPrinter",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", printer.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                    }
                    else
                    {
                        if (printer != null)
                        {
                            printer.IsDeleted = true;
                            printer.LastModifiedDate = DateTime.Now;
                            printer.LastActionUserId = UserId;

                            serverChangeDTOs.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
                                tableName = "tbl_CategoryPrinter",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", printer.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                    }

                    await Db.SaveChangesAsync();

                    // =========================
                    // Commit
                    // =========================
                    tx.Commit();

                    // =========================
                    // ServerChanges (كلهم مرة واحدة)
                    // =========================
                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isNew ? ServerAction.Insert : ServerAction.Update,
                        tableName = "tbl_categories",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", category.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    foreach (var sc in serverChangeDTOs)
                    {
                        ServerChanges.SaveServerChanges(sc);
                    }

                    // =========================
                    // Log
                    // =========================
                    f.InsertIntoLog(
                        "tbl_categories",
                        "شاشة الأقسام",
                        isNew ? "إضافة" : "تعديل",
                        isNew
                            ? $"تم إضافة قسم: {category.category_name}"
                            : $"تم تعديل قسم: {category.category_name}",
                        null,
                        null,
                        category.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    return AutoMapperConfig._mapper.Map<CategoryVM>(category);
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public async Task<CategoryVM> DeleteAsync(string Id)
        {
            using (var tx = Db.Database.BeginTransaction())
            {
                try
                {
                    // البحث عن الكاتيجوري
                    var category = await Db.tbl_categories
                        .SingleOrDefaultAsync(p => p.Id == Id && p.SysK == SysK && p.IsDeleted != true);

                    if (category == null)
                        throw new NotFoundException(Messages.ItemNotFound);

                    // التحقق من وجود منتجات مرتبطة
                    bool existItems = Db.tbl_product.Any(p => p.Category_Id == Id && p.Deleted != true && p.IsDeleted != true && p.SysK == SysK);

                    if (existItems)
                        throw new NotFoundException(Messages.CategoryCannotBeDeleted);

                    var categoryPrinters = await Db.tbl_CategoryPrinter.Where(p => p.CategoryId == category.Id && p.SysK == SysK && p.IsDeleted != true).ToListAsync();

                    foreach (var printer in categoryPrinters)
                    {
                        printer.IsDeleted = true;
                    }

                    // تحديث الحقول للحذف
                    category.IsDeleted = true;
                    category.LastActionUserId = UserId;
                    category.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();

                    // Commit Transaction
                    tx.Commit();

                    // ServerChanges للطابعات
                    foreach (var printer in categoryPrinters)
                    {
                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_CategoryPrinter",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", printer.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // ServerChanges للقسم
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_categories",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", category.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };
                    ServerChanges.SaveServerChanges(serverChange);

                    // Insert Log بعد الحفظ
                    f.InsertIntoLog(
                        "tbl_categories",
                        "شاشة الفئات",
                        "حذف",
                        $"تم حذف الفئة: {category.category_name}",
                        null,
                        null,
                        category.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    // تحويل الكائن إلى DTO للارجاع
                    var result = AutoMapperConfig._mapper.Map<CategoryVM>(category);
                    return result;
                }
                catch (NotFoundException)
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> AssignAdditionCategory(string id)
        {
            if(await IsOfferCategory(id))
                throw new BadRequestException(Messages.OfferCategoryCannotBeAssignedAsAddition);
            
            using (var transaction = Db.Database.BeginTransaction())
            {
                var categories = Db.tbl_categories.Where(c => c.SysK == SysK && c.IsDeleted != true).ToList();
                foreach (var c in categories)
                {
                    c.Is_Additions = false;
                }

                var selectedCategory = Db.tbl_categories.FirstOrDefault(c => c.Id == id && c.SysK == SysK && c.IsDeleted != true);
                if (selectedCategory != null)
                {
                    selectedCategory.Is_Additions = true;
                    selectedCategory.LastModifiedDate = DateTime.Now;
                    selectedCategory.LastActionUserId = UserId;
                }

                var result = await Db.SaveChangesAsync();

                transaction.Commit();

                try
                {
                    if (result > 0)
                    {
                        ServerChanges.SaveServerChanges(new ServerChangeDTO()
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_categories",
                            keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", id.ToString()) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK

                        });
                        return true;
                    }
                    return false;
                }
                catch
                {
                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        public async Task<bool> UnassignAllAdditionCategories()
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                var serverChangeDTOs = new List<ServerChangeDTO>();

                var categories = Db.tbl_categories.Where(c => c.SysK == SysK && c.IsDeleted != true).ToList();
                foreach (var c in categories)
                {
                    if (c.Is_Additions ?? false) 
                    {
                        c.Is_Additions = false;
                        c.LastModifiedDate = DateTime.Now;
                        c.LastActionUserId = UserId;
                    }

                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_categories",
                        keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", c.Id.ToString()) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });
                }
                try
                {
                    if (await Db.SaveChangesAsync() > 0)
                    {
                        transaction.Commit();
                        foreach (var item in serverChangeDTOs)
                        {
                            ServerChanges.SaveServerChanges(item);
                        }
                        return true;
                    }
                    return false;
                }

                catch (Exception ex)
                {
                    throw new ServerException(Messages.ErrorWhileSaving, ex);
                }
            }
        }

        public async Task<bool> HasAdditionCategory()
        {
            return await Db.tbl_categories.AnyAsync(c => c.Is_Additions == true && c.SysK == SysK);
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_categories
                .AnyAsync(p => p.category_name == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

        public ReportDTO GetCategoriesReport(int? fromNo, int? toNo, int langIndex)
        {
            string where = "";

            if (fromNo != null)
                where += $" AND tbl_categories.category_no >= {fromNo}";

            if (toNo != null)
                where += $" AND tbl_categories.category_no <= {toNo}";

            string query = $@"
                             SELECT 
                                   tbl_categories.Id,
                                   tbl_categories.category_no,
                                   tbl_categories.category_name,
                                   tbl_categories.category_description,
                                   tbl_branches.branch_name,
                                   tbl_categories.IsDeleted

                             FROM     tbl_categories
                                      INNER JOIN tbl_branches ON tbl_categories.branch_id = tbl_branches.Id AND tbl_branches.SysK = tbl_categories.SysK
                             WHERE    tbl_categories.IsDeleted <> 1 AND tbl_categories.SysK = '{SysK}' {where}
                             ORDER BY tbl_categories.category_no";

            string reportName = "Categories_AR.rpt";
            string reportTitle = "تقرير الأقسام";

            if (langIndex == 1)
            {
                reportName = "Categories_EN.rpt";

                reportTitle = "Categories Report";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle
            };
        }

        private async Task<bool> IsOfferCategory(string id)
        {
            return await Db.tbl_Company.AnyAsync(c => c.SysK == SysK && c.DefaultCategoryId == id);
        }
    }
}