using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Auto_Mapper;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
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

namespace OneClickBusiness.Business
{
    public class ComponentCategoryBusiness : BaseService
    {
        Functions f;
        ValidateFunctions ValidateFunctions;
        public ComponentCategoryBusiness(UnitOfWork uow) : base(uow) { f = new Functions(uow.CS);  ValidateFunctions = new ValidateFunctions(uow); }

        public int GetNextNo()
        {
            var lastNo = Db.tbl_ComponentCategories
                .Where(p => p.IsDeleted != true && p.SysK == SysK)
                .Max(p => (int?)p.No) ?? 0;

            return lastNo + 1;
        }

        public async Task<PagedResponse<ComponentCategoryVM>> GetAllAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.tbl_ComponentCategories.Where(c => c.SysK == SysK && c.IsDeleted != true);

            if (!string.IsNullOrEmpty(dto.Search))
            {
                query = query.Where(p => p.No.ToString() == dto.Search || p.Name.Contains(dto.Search));
            }

            var totalCounts = await query.CountAsync();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                query = query.OrderByDescending(o => o.No);
            }

            var ComponentCategoryVM = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(item => new ComponentCategoryVM
                {
                    Id = item.Id,
                    No = item.No,
                    Name = item.Name,
                    Description = item.Description
                }).ToListAsync();

            return PagedResponse<ComponentCategoryVM>.Create(ComponentCategoryVM, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<ComponentCategoryVM> GetByIdAsync(string id)
        {
            var ComponentCategories = await Db.tbl_ComponentCategories.Where(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK)
                .Select(item => new ComponentCategoryVM
                {
                    Id = item.Id,
                    No = item.No,
                    Name = item.Name,
                    Description = item.Description,
                    ImagePath = item.ImagePath

                }).FirstOrDefaultAsync();

            if (ComponentCategories == null)
                throw new NotFoundException(Messages.ItemNotFound);

            var result = AutoMapperConfig._mapper.Map<ComponentCategoryVM>(ComponentCategories);

            return result;
        }

        public async Task<ComponentCategoryVM> AddEditAsync(ComponentCategoryDTO dto, string id = null)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new BadRequestException(Messages.DataRequired);

            using (var tx = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_ComponentCategories entity;

                    bool isEdit = !string.IsNullOrWhiteSpace(id);

                    if (isEdit)
                    {
                        entity = await Db.tbl_ComponentCategories.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);

                        if (entity == null)
                            throw new NotFoundException(Messages.ItemNotFound);

                        if (await ExistsByNameAsync(dto.Name, id))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        // تعديل البيانات
                        entity.Name = dto.Name;
                        entity.Description = dto.Description;
                        entity.ImagePath = string.IsNullOrEmpty(dto.ImagePath) ? entity.ImagePath : dto.ImagePath;
                        entity.LastModifiedDate = DateTime.Now;
                        entity.LastActionUserId = UserId;
                    }
                    else
                    {
                        if (await ExistsByNameAsync(dto.Name))
                            throw new ConflictException(Messages.NameAlreadyExists);
                        
                        // إضافة جديد
                        entity = new tbl_ComponentCategories
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = GetNextNo(),
                            Name = dto.Name,
                            Description = dto.Description,
                            ImagePath = dto.ImagePath,
                            SysK = SysK,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            IsDeleted = false,
                        };

                        Db.tbl_ComponentCategories.Add(entity);
                    }

                    // حفظ التغييرات داخل الـ Transaction
                    await Db.SaveChangesAsync();
                    tx.Commit();

                    // بعد commit: ServerChanges
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        tableName = "tbl_ComponentCategories",
                        keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", entity.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // تسجيل log
                    f.InsertIntoLog(
                        "tbl_ComponentCategories",
                        "شاشة تصنيفات المواد الخام",
                        isEdit ? "تعديل" : "إضافة",
                        isEdit ? $"تم تعديل تصنيف المادة الخام: {entity.Name}" : $"تم إضافة تصنيف مادة خام جديد: {entity.Name}",
                        null,
                        null,
                        entity.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    return AutoMapperConfig._mapper.Map<ComponentCategoryVM>(entity);
                }
                catch(Exception ex)
                {
                    tx.Rollback();

                    if (ex is ConflictException ||
                        ex is NotFoundException ||
                        ex is BadRequestException)
                        throw;

                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var obj = await Db.tbl_ComponentCategories
                .FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);

            if (obj == null)
                throw new BadRequestException(Messages.ItemNotFound);

            if (ValidateFunctions.IsExistComponent(obj.Id))
                throw new ConflictException(Messages.CategoryCannotBeDeleted);
           
            using (var tx = Db.Database.BeginTransaction())
            {
                try
                {
                    // تحديث بيانات الحذف
                    obj.LastActionUserId = Uow.UserId;
                    obj.LastModifiedDate = DateTime.Now;
                    obj.IsDeleted = true;

                    await Db.SaveChangesAsync();
                    tx.Commit();

                    // بعد commit: ServerChanges
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_ComponentCategories",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // Insert Log
                    f.InsertIntoLog(
                        "tbl_ComponentCategories",
                        "شاشة تصنيفات المواد الخام",
                        "حذف",
                        $"تم حذف تصنيف المادة الخام: {obj.Name}",
                        null,
                        null,
                        obj.Id,
                        Uow.UserId,
                        SessionId,
                        SysK
                    );

                    return true;
                }
                catch(Exception ex)
                {
                    tx.Rollback();

                    if (ex is ConflictException ||
                        ex is NotFoundException ||
                        ex is BadRequestException)
                        throw;

                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_ComponentCategories
                .AnyAsync(p => p.Name == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }
        
    }
}

