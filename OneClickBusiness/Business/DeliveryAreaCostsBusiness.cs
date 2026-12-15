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
using System.Data.Entity.Validation;
using System.Linq;
using System.Threading.Tasks;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickBusiness.Business
{
    public class DeliveryAreaCostsBusiness : BaseService
    {
        Functions f;

        public DeliveryAreaCostsBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<DeliveryAreaCostVM>> GetAllAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.DeliveryAreaCosts.Where(u => u.IsDeleted != true && u.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.AreaName.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("AreaName", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Cost", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("DeliveryCost", sortingDto.Dir);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.No);
            }

            var projectedQuery = query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(p => new DeliveryAreaCostVM
                {
                    Id = p.Id,
                    No = p.No,
                    Name = p.AreaName,
                    Cost = p.DeliveryCost
                });

            var data = await projectedQuery.ToListAsync();

            return PagedResponse<DeliveryAreaCostVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<DeliveryAreaCostVM> GetByIdAsync(string id)
        {
            var p = await Db.DeliveryAreaCosts.FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted != true && u.SysK == SysK);

            if (p == null)
                return null;

            DeliveryAreaCostVM deliveryAreaCostVM = new DeliveryAreaCostVM()
            {
                Id = p.Id,
                No = p.No,
                Name = p.AreaName,
                Cost = p.DeliveryCost
            };
            return deliveryAreaCostVM;

        }

        public int GetNextDeliveryAreaNo()
        {
            var max = Db.DeliveryAreaCosts
                .Where(x => x.IsDeleted != true && x.SysK == SysK)
                .Select(x => (int?)x.No)
                .Max();

            return (max ?? 0) + 1;
        }

        public async Task<bool> AddEditDeliveryAreaAsync(DeliveryAreaCostDTO dto)
        {
            using (var tr = Db.Database.BeginTransaction())  // 🌟 استخدام Transaction داخل القوسين
            {
                try
                {
                    bool isNew = string.IsNullOrEmpty(dto.Id);
                    DeliveryAreaCost obj;

                    if (isNew)
                    {
                        if (await ExistsByNameAsync(dto.AreaName))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        obj = new DeliveryAreaCost
                        {
                            Id = Guid.NewGuid().ToString(),
                            InsertDate = DateTime.Now,
                            IsDeleted = false,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            SysK = SysK
                        };
                    }
                    else
                    {
                        if (await ExistsByNameAsync(dto.AreaName,dto.Id))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        obj = Db.DeliveryAreaCosts.FirstOrDefault(p => p.Id == dto.Id && p.IsDeleted != true && p.SysK == SysK);
                        if (obj == null)
                            return false;

                        obj.LastModifiedDate = DateTime.Now;
                        obj.LastActionUserId = UserId;
                    }

                    // تعيين القيم
                    obj.AreaName = dto.AreaName;
                    obj.DeliveryCost = dto.DeliveryCost;

                    if (isNew)
                    {
                        obj.No = GetNextDeliveryAreaNo();
                        Db.DeliveryAreaCosts.Add(obj);
                    }

                    await Db.SaveChangesAsync();
                      tr.Commit(); // 🌟 Commit قبل تنفيذ ServerChanges و InsertLog

                    // ===== ServerChanges بعد commit =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isNew ? ServerAction.Insert : ServerAction.Update,
                        tableName = "DeliveryAreaCosts",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };
                    ServerChanges.SaveServerChanges(serverChange);

                    // ===== Insert Log بعد commit =====
                    f.InsertIntoLog(
                        "DeliveryAreaCosts",
                        "شاشة مناطق التوصيل",
                        isNew ? "إضافة" : "تعديل",
                        isNew ? $"تم إضافة منطقة توصيل جديدة: {obj.AreaName}" : $"تم تعديل منطقة توصيل: {obj.AreaName}",
                        null,
                        null,
                        obj.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    return true;
                }
                catch (DbEntityValidationException ex)
                {
                    var errors = ex.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => $"{x.PropertyName}: {x.ErrorMessage}")
                        .ToList();

                    throw new Exception(string.Join(" | ", errors));
                }
            }
        }
        
        public async Task<bool> DeleteDeliveryAreaAsync(string id)
        {
            using (var tr = Db.Database.BeginTransaction()) // 🌟 Transaction داخل أقواس
            {
                try
                {
                    var obj = await Db.DeliveryAreaCosts.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);
                    if (obj == null)
                        return false;

                    obj.IsDeleted = true;
                    obj.LastActionUserId = UserId;
                    obj.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();

                    // ===== ServerChanges =====
                    var serverChanges = new List<ServerChangeDTO>
                    {
                        new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "DeliveryAreaCosts",
                            keysValues = new List<KeyValuePair<string,string>> { new KeyValuePair<string,string>("Id", obj.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos, 
                            SysK = SysK

                        }
                    };
                    
                    tr.Commit();
                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    f.InsertIntoLog(
                                    "DeliveryAreaCosts",
                                    "شاشة مناطق التوصيل",
                                    "حذف",
                                    $"تم حذف منطقة توصيل: {obj.AreaName}",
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
                    tr.Rollback();
                    throw;
                }
            }
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.DeliveryAreaCosts
                .AnyAsync(p => p.AreaName == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

    }
}
