using OneClickBusiness.Auto_Mapper;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using OneClickBusiness.Sync;
using OneClickBusiness.VM;
using OneClickData;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using static OneClickBusiness.Sync.ServerChanges;
namespace OneClickBusiness.Business
{
    public class AdditionsBusiness : BaseService
    {
        Functions f;
        List<ServerChangeDTO> serverChangesToSend = new List<ServerChangeDTO>();
        public AdditionsBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<AdditionVM>> GetAllAsync(PaginationDTO dto, bool? isBasic = null, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var baseQuery = Db.tbl_product
                .Where(u => u.IsDeleted != true &&
                            u.Deleted != true &&
                            u.IsAddition == true &&
                            u.SysK == SysK);

            var productsWithAdditions = Db.ProductAdditions
                .Where(a => a.IsDeleted != true && a.SysK == SysK)
                .Select(a => a.ProductId);

            if (isBasic != null)
            {
                baseQuery = baseQuery.Where(p =>
                    isBasic.Value
                        ? !productsWithAdditions.Contains(p.Id)
                        : productsWithAdditions.Contains(p.Id));
            }

            var projectedQuery = baseQuery
                .Select(p => new AdditionVM
                {
                    Id = p.Id,
                    No = p.No,
                    Name = p.Name,
                    Price = p.PriceList,
                    IsBasic = !productsWithAdditions.Contains(p.Id)
                });

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                projectedQuery = projectedQuery.Where(p => p.Name.Contains(search));
            }

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                projectedQuery = projectedQuery.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                projectedQuery = projectedQuery.OrderByDescending(p => p.No);
            }

            var totalCounts = await projectedQuery.CountAsync();

            var data = await projectedQuery
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            return PagedResponse<AdditionVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

    public int GetNextNo()
        {
            return ((Db.tbl_product
                .Where(p => p.IsAddition == true &&
                            p.IsDeleted != true &&
                            p.Deleted != true &&
                            p.SysK == SysK)
                .Max(p => (int?)p.No)) ?? 0) + 1;
        }

        public async Task<AdditionParentsVM> GetByIdAsync(string id)
        {
            var addition = await Db.tbl_product.Where(p => p.Id == id && p.IsDeleted != true && p.Deleted != true && p.IsAddition == true && p.SysK == SysK)
                .Select(x => new AdditionParentsVM
                {
                    Id = x.Id,
                    No = x.No,
                    Name = x.Name,
                    Price = x.PriceList,
                    ParentIds = Db.ProductAdditions.Where(p => p.ProductId == id && p.IsDeleted != true && p.SysK == SysK).Select(p => p.AdditionId).ToList(),
                    IsBasic = !Db.ProductAdditions.Any(p => p.ProductId == x.Id && p.IsDeleted != true && p.SysK == SysK)
                }).FirstOrDefaultAsync();

            if (addition == null)
                throw new NotFoundException(Messages.AddonNotFound);

            var result = AutoMapperConfig._mapper.Map<AdditionParentsVM>(addition);

            return result;
        }

        public async Task<bool> AddEditAsync(AddtionDTO dto)
        {
            using (var tx = Db.Database.BeginTransaction())
            {
                try
                {
                    bool isEdit = !string.IsNullOrWhiteSpace(dto.Id);
                    tbl_product obj;

                    if (isEdit)
                    {
                        obj = await Db.tbl_product
                            .FirstOrDefaultAsync(p => p.Id == dto.Id && p.IsDeleted != true && p.SysK == SysK);

                        if (obj == null)
                            throw new BadRequestException(Messages.ItemNotFound);

                        if (await ExistsByNameAsync(dto.Name, dto.Id))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        obj.LastModifiedDate = DateTime.Now;
                        obj.LastActionUserId = UserId;
                    }
                    else
                    {
                        if (!ISExistAdditionCategory())
                            throw new BadRequestException(Messages.AddonCategoryRequired);

                        if (await ExistsByNameAsync(dto.Name))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        obj = new tbl_product
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = GetNextNo(),
                            Category_Id = Db.tbl_categories.FirstOrDefault(p => p.Is_Additions == true && p.IsDeleted != true && p.SysK == SysK)?.Id,
                            UnitId = "1",
                            StockTypeIndex = 2,
                            IsAddition = true,
                            IsDeleted = false,
                            CreatedUserId = UserId,
                            CreatedDate = DateTime.Now,
                            SysK = SysK
                        };

                        if (obj.Category_Id is null)
                            throw new BadRequestException(Messages.AdditionsSectionMustBeSelectedFirst);

                        Db.tbl_product.Add(obj);
                    }

                    // تحديث بيانات المنتج الأساسية
                    obj.Name = dto.Name;
                    obj.PriceList = dto.Price;
                    obj.ImagePath = dto.ImagePath;
                    obj.AdditionParentId = null; 
                    
                    await Db.SaveChangesAsync();

                    // ==========================
                    // ServerChange للمنتج
                    // ==========================
                    serverChangesToSend.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        tableName = "tbl_product",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });
                    
                    // 1. جلب العلاقات القديمة للمنتج الحالي وحذفها (في حال التعديل)
                    if (isEdit)
                    {
                        var oldRelations = await Db.ProductAdditions
                            .Where(p => p.ProductId == obj.Id && p.IsDeleted != true && p.SysK == SysK)
                            .ToListAsync();

                        foreach (var rel in oldRelations)
                        {
                            rel.IsDeleted = true;
                            rel.LastModifiedDate = DateTime.Now;
                            rel.LastActionUserId = UserId;

                            serverChangesToSend.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
                                tableName = "ProductAdditions",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", rel.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }

                        // حفظ التغييرات الحذف فوراً لتجنب الـ Conflicts
                        await Db.SaveChangesAsync();
                    }

                    // 2. إضافة العلاقات الجديدة فقط لو المنتج "فرعي" (أي يحتوي على AddtionIds)
                    if (dto.AddtionIds?.Any() == true)
                    {
                        foreach (var parentId in dto.AddtionIds)
                        {
                            var pa = new ProductAddition
                            {
                                Id = Guid.NewGuid().ToString(),
                                ProductId = obj.Id,
                                AdditionId = parentId,
                                CreatedDate = DateTime.Now,
                                CreatedUserId = UserId,
                                SysK = SysK,
                                IsDeleted = false
                            };

                            Db.ProductAdditions.Add(pa);

                            serverChangesToSend.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "ProductAdditions",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", pa.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }

                        // حفظ الإضافات الجديدة
                        await Db.SaveChangesAsync();
                    }

                    // إتمام العملية بنجاح
                    tx.Commit();

                    // إرسال التغييرات للسيرفر بعد الـ Commit لضمان عدم إرسال بيانات فشل حفظها
                    foreach (var sc in serverChangesToSend)
                        ServerChanges.SaveServerChanges(sc);

                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        //public async Task<bool> AddEditAsync(AddtionDTO dto)
        //{
        //    using (var tx =  Db.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            tbl_product obj;
        //            bool isEdit = !string.IsNullOrWhiteSpace(dto.Id);

        //            if (isEdit)
        //            {
        //                obj = await Db.tbl_product.FirstOrDefaultAsync(p => p.Id == dto.Id && p.IsDeleted != true && p.SysK == SysK);
        //                if (obj == null)
        //                    throw new BadRequestException("العنصر غير موجود");

        //                if (await ExistsByNameAsync(dto.Name, dto.Id))
        //                    throw new BadRequestException("الإسم مسجل من قبل");
        //            }
        //            else
        //            {
        //                if (await ExistsByNameAsync(dto.Name))
        //                    throw new BadRequestException("الإسم مسجل من قبل");

        //               if(!ISExistAdditionCategory())
        //                    throw new BadRequestException("يجب اضافه قسم اضافات اولا");

        //                obj = new tbl_product
        //                {
        //                    Id = Guid.NewGuid().ToString(),
        //                    No = ((Db.tbl_product.Where(p => p.IsAddition == true && p.IsDeleted != true && p.SysK == SysK)?.Max(p => (int?)p.No)) ?? 0) + 1,
        //                    Category_Id = Db.tbl_categories.FirstOrDefault(p => p.Is_Additions == true && p.IsDeleted != true && p.SysK == SysK)?.Id,
        //                    UnitId = "1",
        //                    StockTypeIndex = 2,
        //                    IsAddition = true,
        //                    IsDeleted = false,
        //                    CreatedUserId = UserId,
        //                    CreatedDate = DateTime.Now,
        //                    SysK = SysK
        //                };
        //                Db.tbl_product.Add(obj);
        //            }

        //            obj.Name = dto.Name;
        //            obj.PriceList = dto.Price;
        //            obj.ImagePath = dto.ImagePath;
        //            obj.LastModifiedDate = DateTime.Now;
        //            obj.LastActionUserId = UserId;

        //            var oldAdditions = await Db.ProductAdditions
        //                .Where(p => p.ProductId == obj.Id && p.IsDeleted != true && p.SysK == SysK)
        //                .ToListAsync();

        //            foreach (var addition in oldAdditions)
        //            {
        //                addition.IsDeleted = true;
        //                addition.LastModifiedDate = DateTime.Now;
        //                addition.LastActionUserId = UserId;

        //                serverChangesToSend.Add(new ServerChangeDTO
        //                {
        //                    connectionStr = Uow.CS,
        //                    action = ServerAction.Update,
        //                    tableName = "ProductAdditions",
        //                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", addition.Id) },
        //                    machineId = Uow.MachineId,
        //                    synchronization = Uow.sync,
        //                    pos = Uow.pos,
        //                    SysK = SysK
        //                });
        //            }

        //            if (dto.AddtionIds?.Any() == true)
        //            {
        //                foreach (var item in dto.AddtionIds)
        //                {
        //                    var pa = new ProductAddition
        //                    {
        //                        Id = Guid.NewGuid().ToString(),
        //                        ProductId = obj.Id,
        //                        AdditionId = item,
        //                        CreatedDate = DateTime.Now,
        //                        CreatedUserId = UserId,
        //                        SysK = SysK,
        //                        IsDeleted = false
        //                    };
        //                    Db.ProductAdditions.Add(pa);
        //                    obj.AdditionParentId = item;

        //                    serverChangesToSend.Add(new ServerChangeDTO
        //                    {
        //                        connectionStr = Uow.CS,
        //                        action = ServerAction.Insert,
        //                        tableName = "ProductAdditions",
        //                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", pa.Id) },
        //                        machineId = Uow.MachineId,
        //                        synchronization = Uow.sync,
        //                        pos = Uow.pos,
        //                        SysK = SysK
        //                    });
        //                }
        //            }
        //            else
        //            {
        //                obj.AdditionParentId = null;
        //            }

        //            serverChangesToSend.Add(new ServerChangeDTO
        //            {
        //                connectionStr = Uow.CS,
        //                action = isEdit ? ServerAction.Update : ServerAction.Insert,
        //                tableName = "tbl_product",
        //                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id) },
        //                machineId = Uow.MachineId,
        //                synchronization = Uow.sync,
        //                pos = Uow.pos,
        //                SysK = SysK
        //            });

        //            await Db.SaveChangesAsync();

        //             tx.Commit();

        //            foreach (var sc in serverChangesToSend)
        //                ServerChanges.SaveServerChanges(sc);

        //            f.InsertIntoLog(
        //                "tbl_product",
        //                "شاشة الإضافات",
        //                isEdit ? "تعديل" : "إضافة",
        //                isEdit ? $"تم تعديل الإضافة: {obj.Name}" : $"تم إضافة إضافة جديدة: {obj.Name}",
        //                null,
        //                null,
        //                obj.Id,
        //                UserId,
        //                SessionId,
        //                SysK
        //            );

        //            return true;
        //        }
        //        catch(BadRequestException)
        //        {
        //            tx.Rollback();
        //            throw;
        //        }
        //        catch(Exception ex)
        //        {
        //            tx.Rollback();
        //            throw ex;
        //        }

        //    }
        //}

        public async Task<bool> DeleteAsync(string id)
        {
            using (var tx = Db.Database.BeginTransaction())
            {
                try
                {
                    var obj = await Db.tbl_product
                        .FirstOrDefaultAsync(p =>
                            p.Id == id &&
                            p.Deleted != true &&
                            p.IsAddition == true &&
                            p.IsDeleted != true &&
                            p.SysK == SysK);

                    if (obj == null)
                        throw new BadRequestException(Messages.ItemNotFound);

                    // ❌ منع الحذف لو داخل في فواتير
                    bool hasTransactions = Db.tbl_sale_bill_transactions
                        .Any(p => p.Product_Id == id && p.IsDeleted != true && p.SysK == SysK);

                    if (hasTransactions)
                        throw new ConflictException(Messages.CannotDeleteLinkedInvoices);

                    // ❌ منع الحذف لو الإضافة مستخدمة في منتجات تانية
                    bool hasAdditions = Db.ProductAdditions
                        .Any(p => p.AdditionId == id && p.IsDeleted != true && p.SysK == SysK);

                    if (hasAdditions)
                        throw new ConflictException(Messages.CannotDeleteParentAddon);

                    // ==============================
                    // ✅ حذف العلاقات (لو الإضافة Parent لغيرها)
                    // ==============================
                    var relatedRelations = Db.ProductAdditions
                        .Where(p => p.ProductId == id && p.IsDeleted != true && p.SysK == SysK)
                        .ToList();

                    foreach (var rel in relatedRelations)
                    {
                        rel.IsDeleted = true;
                        rel.LastActionUserId = UserId;
                        rel.LastModifiedDate = DateTime.Now;
                    }

                    // ==============================
                    // ✅ حذف المنتج نفسه (Soft Delete)
                    // ==============================
                    obj.IsDeleted = true;
                    obj.Deleted = true;
                    obj.LastActionUserId = UserId;
                    obj.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();

                    tx.Commit();

                    // ==============================
                    // ✅ ServerChanges - العلاقات
                    // ==============================
                    foreach (var rel in relatedRelations)
                    {
                        ServerChanges.SaveServerChanges(new ServerChangeDTO()
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "ProductAdditions",
                            keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", rel.Id.ToString()) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // ==============================
                    // ✅ ServerChanges - المنتج
                    // ==============================
                    ServerChanges.SaveServerChanges(new ServerChangeDTO()
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_product",
                        keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", obj.Id.ToString()) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // ==============================
                    // ✅ Log
                    // ==============================
                    f.InsertIntoLog(
                        "tbl_product",
                        "شاشة الإضافات",
                        "حذف",
                        $"تم حذف الإضافة: {obj.Name}",
                        null,
                        null,
                        obj.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_product
                .AnyAsync(p => p.Name == name &&
                p.IsDeleted != true &&
                p.Deleted != true &&
                p.IsAddition == true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

        public bool ISExistAdditionCategory()
        {
            return Db.tbl_categories.Any(p => p.Is_Additions == true && p.IsDeleted != true && p.SysK == SysK);
        }

        public async Task<tbl_product> GetFirst()
        {
            return await Db.tbl_product.Where(p => p.Deleted != true && p.IsAddition == true && p.SysK == SysK).OrderBy(p => p.No)?.FirstOrDefaultAsync();
        }

        public async Task<tbl_product> GetLast()
        {
            return await Db.tbl_product.Where(p => p.Deleted != true && p.IsAddition == true && p.SysK == SysK).OrderByDescending(p => p.No)?.FirstOrDefaultAsync();
        }

        public async Task<tbl_product> GetNext(int? No)
        {
            return await Db.tbl_product.Where(p => p.No > No && p.Deleted != true && p.IsAddition == true && p.SysK == SysK).OrderBy(p => p.No).FirstOrDefaultAsync();
        }

        public async Task<tbl_product> GetPrev(int? No)
        {
            return await Db.tbl_product.Where(p => p.Deleted != true && p.IsAddition == true && p.SysK == SysK).Where(p => (No != null && p.No < No) || No == null).OrderByDescending(p => p.No).FirstOrDefaultAsync();
        }
    }
}

