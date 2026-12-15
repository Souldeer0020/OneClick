using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Auto_Mapper;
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
    public class MenuBusiness : BaseService
    {
        Functions f;

        public MenuBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<MenuVM>> GetAllAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.ItemsMenus
                .Where(u => u.IsDeleted != true && u.SysK == SysK);

            var projectedQuery = query.Select(p => new MenuVM
            {
                Id = p.Id,
                Name = p.Name,
            });

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                projectedQuery = projectedQuery.Where(p => p.Name.Contains(search));
            }

            // الترتيب بالـ Id أو Name أو الافتراضي CreatedDate
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                projectedQuery = projectedQuery.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                projectedQuery = projectedQuery.OrderByDescending(p => p.Id);
            }

            var totalCounts = await projectedQuery.CountAsync();
            var data = await projectedQuery.Skip((dto.Page - 1) * dto.PageSize).Take(dto.PageSize).ToListAsync();

            return PagedResponse<MenuVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

    public async Task<MenuVM> GetByIdAsync(int id)
        {
            try
            {
                var menu = await Db.ItemsMenus.FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

                if (menu == null)
                    throw new BadRequestException(Messages.ItemNotFound);

                var result = AutoMapperConfig._mapper.Map<MenuVM>(menu);

                return result;
            }
            catch (BadRequestException)
            {
                throw;
            }

        }

        public async Task<bool> AddEditMenuAsync(MenuDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new BadRequestException(Messages.DataRequired);

            using (var tr =   Db.Database.BeginTransaction()) // 🌟 Transaction داخل القوسين
            {
                try
                {
                    bool isNew = dto.Id == 0;
                    ItemsMenu menu;

                    if (isNew)
                    {
                        if (await ExistsByNameAsync(dto.Name))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        menu = new ItemsMenu
                        {
                            Id = (Db.ItemsMenus.Where(p => p.SysK == SysK).Select(c => (int?)c.Id).Max() ?? 0) + 1,
                            Name = dto.Name,
                            IsDeleted = false,
                            CreatedUserId = UserId,
                            SysK = SysK,
                            CreatedDate = DateTime.Now,
                        };
                        Db.ItemsMenus.Add(menu);
                    }
                    else
                    {
                        menu = await Db.ItemsMenus.FirstOrDefaultAsync(p => p.Id == dto.Id && p.SysK == SysK && p.IsDeleted != true);
                        if (menu == null)
                            throw new BadRequestException(Messages.ItemNotFound);

                        if (await ExistsByNameAsync(dto.Name, dto.Id))
                            throw new BadRequestException(Messages.NameAlreadyExists);

                        menu.Name = dto.Name;
                        menu.LastActionUserId = UserId;
                        menu.LastModifiedDate = DateTime.Now;
                    }

                    await Db.SaveChangesAsync();
                      tr.Commit(); 

                    // ===== ServerChanges =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isNew ? ServerAction.Insert : ServerAction.Update,
                        tableName = "ItemsMenus",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", menu.Id.ToString()) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };
                    ServerChanges.SaveServerChanges(serverChange);

                    // ===== Insert Log =====
                    f.InsertIntoLog(
                        "ItemsMenus",
                        "شاشة المنيو",
                        isNew ? "إضافة" : "تعديل",
                        isNew ? $"تم إضافة منيو {menu.Name}" : $"تم تعديل منيو {menu.Name}",
                        null,
                        null,
                        menu.Id.ToString(),
                        UserId,
                        null,
                        SysK
                    );

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }
        
        public async Task<bool> DeleteAsync(int id)
        {
            if(string.IsNullOrEmpty(id.ToString()))
                throw new BadRequestException(Messages.ItemSelectionRequired);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var menu = await Db.ItemsMenus
                        .FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

                    if (menu == null)
                        throw new BadRequestException(Messages.ItemNotFound);

                    if (await IsMenuHasCategoryAsync(id))
                        throw new BadRequestException(Messages.MenuCannotDeleteLinkedCategories);

                    // ===== حذف منطقي =====
                    menu.LastActionUserId = UserId;
                    menu.LastModifiedDate = DateTime.Now;
                    menu.IsDeleted = true;

                    // ===== ServerChange =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "ItemsMenus",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", menu.Id.ToString()) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // بعد الـ commit: إرسال ServerChanges
                    ServerChanges.SaveServerChanges(serverChange);

                    // بعد الـ commit: تسجيل اللوج
                    f.InsertIntoLog(
                        "ItemsMenus",
                        "سجل المنيوهات",
                        "حذف",
                        "حذف منيو باسم " + menu.Name,
                        null,
                        null,
                        menu.Id.ToString(),
                        UserId,
                        null,
                        SysK
                    );

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        private async Task<bool> IsMenuHasCategoryAsync(int menuId)
        {
            return await Db.tbl_categories.AnyAsync(p => p.MenuId == menuId && p.IsDeleted != true && p.SysK == SysK);
        }

        private async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.ItemsMenus
                .AnyAsync(p => p.Name == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

    }
}
