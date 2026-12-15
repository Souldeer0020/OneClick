using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Auto_Mapper;
using OneClickBusiness.SearchModel;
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
    public class DeliveryBusiness : BaseService
    {
        List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

        Functions f;
        public DeliveryBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public int GetMaxDeliveryNoAsync()
        {
            var max = Db.tbl_deliverymen
                     .Where(x => x.IsDeleted != true && x.SysK == SysK)
                     .Select(x => (int?)x.Number)
                     .Max();

            return (max ?? 0) + 1;
        }

        public async Task<PagedResponse<DeliveryVM>> GetAllAsync(PaginationDTO dto, DeliverSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new DeliverSM();

            var query = Db.tbl_deliverymen.Where(u => u.IsDeleted != true && u.SysK == SysK);

            #region Filter
            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.de_name.Contains(search) ||
                                         p.de_Phone1.Contains(search) ||
                                         p.de_Phone2.Contains(search) ||
                                         p.de_Address.Contains(search));
            }

            if (sm.NoFrom != null)
                query = query.Where(o => o.Number >= sm.NoFrom);

            if (sm.NoTo != null)
                query = query.Where(o => o.Number <= sm.NoTo);

            if (sm.BranchId.HasValue)
            {
                query = query.Where(p => p.BranchId == sm.BranchId.Value);
            }

            if (!string.IsNullOrEmpty(sm.Phone))
                query = query.Where(o => o.de_Phone1.Contains(sm.Phone) || o.de_Phone2.Contains(sm.Phone));

            #endregion

            var totalCounts = await query.CountAsync();

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Number", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("DeliverName", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("de_name", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Phone1", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("de_Phone1", sortingDto.Dir);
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
                query = query.OrderByDescending(p => p.Number);
            }

            var projectedQuery = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(p => new DeliveryVM
                {
                    Id = p.Id,
                    No = p.Number,
                    DeliverName = p.de_name,
                    Phone1 = p.de_Phone1,
                    Phone2 = p.de_Phone2,
                    Address = p.de_Address,
                    BirthDate = p.de_BirthDate.ToString(),
                    Available = p.Availabe ?? false,
                    Default = p.Default ?? false,
                    IdNumber = p.de_idNumber,
                    WarrantyIdNumber = p.de_warrantyidNumber,
                    IdImage = p.de_idImage,
                    Image = p.de_image,
                    BranchId = p.BranchId,
                    BranchName = p.tbl_branches.branch_name
                }).ToListAsync();

            return PagedResponse<DeliveryVM>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<DeliveryDetailsVM> GetByIdAsync(string id)
        {
            var query = await Db.tbl_deliverymen.Where(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK)
                .Select(p => new DeliveryDetailsVM
                {
                    Id = p.Id,
                    No = p.Number,
                    DeliverName = p.de_name,
                    Phone1 = p.de_Phone1,
                    Phone2 = p.de_Phone2,
                    Address = p.de_Address,
                    BirthDate = p.de_BirthDate.ToString(),
                    Available = p.Availabe ?? false,
                    Default = p.Default ?? false,
                    IdNumber = p.de_idNumber,
                    WarrantyIdNumber = p.de_warrantyidNumber,
                    BranchId = p.BranchId
                }).FirstOrDefaultAsync();

            if (query == null)
                throw new NotFoundException(Messages.ItemNotFound);

            var result = AutoMapperConfig._mapper.Map<DeliveryDetailsVM>(query);

            return result;
        }

        public async Task<bool> AddEditDeliverymanAsync(DeliveryDTO dto, bool isMobile = false)
        {
            serverChangeDTOs.Clear();

            // 🌟 Transaction داخل القوسين
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    bool isNew = string.IsNullOrEmpty(dto.Id);
                    tbl_deliverymen obj;

                    if (isNew)
                    {
                        if (string.IsNullOrWhiteSpace(dto.DeliverName))
                            throw new BadRequestException(Messages.DataRequired);

                        if (await ExistsByNameAsync(dto.DeliverName))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        int No = GetMaxDeliveryNoAsync();

                        obj = new tbl_deliverymen
                        {
                            Id = Guid.NewGuid().ToString(),
                            Number = No,
                            BranchId = dto.BranchId,
                            de_name = dto.DeliverName,
                            de_Phone1 = dto.Phone1,
                            de_Phone2 = dto.Phone2,
                            de_Address = dto.Address,
                            de_BirthDate = dto.BirthDate,
                            de_idNumber = dto.IdNumber,
                            de_warrantyidNumber = dto.WarrantyIdNumber,
                            de_idImage = dto.IdImage,
                            de_image = dto.Image,
                            Default = dto.Default ?? false,
                            Availabe = true,
                            IsDeleted = false,

                            CreatedUserId = UserId,
                            SysK = SysK,
                            CreatedDate = DateTime.Now
                        };

                        Db.tbl_deliverymen.Add(obj);
                    }
                    else
                    {
                        obj = await Db.tbl_deliverymen.FirstOrDefaultAsync(p => p.Id == dto.Id && p.SysK == SysK && p.IsDeleted != true);
                        if (obj == null)
                            throw new NotFoundException(Messages.ItemNotFound);

                        if (string.IsNullOrWhiteSpace(dto.DeliverName))
                            throw new BadRequestException(Messages.NameRequired);

                        if (await ExistsByNameAsync(dto.DeliverName, dto.Id))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        if (isMobile)
                            obj.Default = dto.Default ?? false;

                        obj.de_name = dto.DeliverName;
                        obj.de_Phone1 = dto.Phone1;
                        obj.de_Phone2 = dto.Phone2;
                        obj.de_Address = dto.Address;
                        obj.de_BirthDate = dto.BirthDate;
                        obj.de_idNumber = dto.IdNumber;
                        obj.de_warrantyidNumber = dto.WarrantyIdNumber;
                        obj.de_idImage = dto.IdImage;
                        obj.de_image = dto.Image;
                        obj.BranchId = dto.BranchId;
                        obj.LastActionUserId = UserId;
                        obj.LastModifiedDate = DateTime.Now;
                    }

                    await Db.SaveChangesAsync();
                    // 🌟 Commit قبل تنفيذ ServerChanges و InsertLog
                    tr.Commit();

                    // ===== ServerChanges بعد commit =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isNew ? ServerAction.Insert : ServerAction.Update,
                        tableName = "tbl_deliverymen",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };
                    ServerChanges.SaveServerChanges(serverChange);

                    // ===== Insert Log بعد commit =====
                    f.InsertIntoLog(
                        "tbl_deliverymen",
                        "شاشة الدليفري",
                        isNew ? "إضافة" : "تعديل",
                        isNew ? $"تم إضافة دليفري جديد: {obj.de_name}" : $"تم تعديل دليفري: {obj.de_name}",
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

        public async Task<bool> DeleteAsync(string id)
        {
            serverChangeDTOs.Clear();

            var obj = await Db.tbl_deliverymen
                .FirstOrDefaultAsync(p =>
                    p.Id == id &&
                    p.IsDeleted != true &&
                    p.SysK == SysK);

            if (obj == null)
                throw new BadRequestException(Messages.ItemNotFound);

            bool hasInvoices = await Db.tbl_SaleBills.AnyAsync(x => x.SysK == SysK && x.IsDeleted != true && x.DeliveryManId == obj.Id);
            if (hasInvoices)
                throw new ConflictException(Messages.DriverCannotDeleteHasInvoices);

            obj.IsDeleted = true;
            obj.LastModifiedDate = DateTime.Now;
            obj.LastActionUserId = UserId;
            try
            {
                await Db.SaveChangesAsync();

                // ===== ServerChanges بعد commit =====
                var serverChange = new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerAction.Delete,
                    tableName = "tbl_deliverymen",
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id) },
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = SysK
                };

                ServerChanges.SaveServerChanges(serverChange);

                f.InsertIntoLog(
                                "tbl_deliverymen",
                                "شاشة الدليفري",
                                "حذف",
                                $"تم حذف دليفري: {obj.de_name}",
                                null,
                                null,
                                obj.Id,
                                UserId,
                                SessionId,
                                SysK);

                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task SetAvailableByDeliveryId(string Id)
        {
            serverChangeDTOs.Clear();

            var deliveryman = await Db.tbl_deliverymen.FirstOrDefaultAsync(d => d.Id == Id && d.SysK == SysK && (d.IsDeleted != true));

            if (deliveryman != null)
            {
                if (deliveryman.Availabe == false)
                    deliveryman.Availabe = true;

                else
                    deliveryman.Availabe = false;

                deliveryman.LastActionUserId = UserId;
                deliveryman.LastModifiedDate = DateTime.Now;


                await Db.SaveChangesAsync();
                // ===== ServerChanges بعد commit =====
                var serverChange = new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerAction.Update,
                    tableName = "tbl_deliverymen",
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", deliveryman.Id) },
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = SysK
                };
                ServerChanges.SaveServerChanges(serverChange);
            }
        }

        public async Task ToggleDeliveryAvailabilityAsync(List<string> deliveryIds)
        {
            serverChangeDTOs.Clear();

            var deliveries = await Db.tbl_deliverymen
                .Where(d => deliveryIds.Contains(d.Id) && d.SysK == SysK && d.IsDeleted != true)
                .ToListAsync();

            foreach (var delivery in deliveries)
            {
                delivery.Availabe = !(delivery.Availabe ?? false);
                delivery.LastActionUserId = UserId;
                delivery.LastModifiedDate = DateTime.Now;

                serverChangeDTOs.Add(new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerAction.Update,
                    tableName = "tbl_deliverymen",
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", delivery.Id) },
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = SysK
                });
            }

            await Db.SaveChangesAsync();

            foreach (var sc in serverChangeDTOs)
                ServerChanges.SaveServerChanges(sc);
        }

        public async Task SetAvailable(string id, bool? value = null)
        {
            serverChangeDTOs.Clear();

            var deliveryman = await Db.tbl_deliverymen
                .FirstOrDefaultAsync(d => d.Id == id && d.SysK == SysK && d.IsDeleted != true);

            if (deliveryman != null)
            {
                deliveryman.Availabe = value;
                deliveryman.LastModifiedDate = DateTime.Now;
                deliveryman.LastActionUserId = UserId;

                await Db.SaveChangesAsync();

                ServerChanges.SaveServerChanges(new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerAction.Update,
                    tableName = "tbl_deliverymen",
                    keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", deliveryman.Id) },
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = SysK
                });
            }
        }

        public async Task SetAllAvailable()
        {
            serverChangeDTOs.Clear();

            var deliverymen = await Db.tbl_deliverymen.Where(d => d.SysK == SysK && (d.IsDeleted == false || d.IsDeleted == null)).ToListAsync();

            foreach (var d in deliverymen)
            {
                d.Availabe = true;
                d.LastModifiedDate = DateTime.Now;
                d.LastActionUserId = UserId;

                serverChangeDTOs.Add(new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerAction.Update,
                    tableName = "tbl_deliverymen",
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", d.Id) },
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = SysK
                });
            }

            await Db.SaveChangesAsync();

            foreach (var sc in serverChangeDTOs)
                ServerChanges.SaveServerChanges(sc);
        }

        public async Task SetAllNonAvailable()
        {
            serverChangeDTOs.Clear();

            var deliverymen = await Db.tbl_deliverymen.Where(d => d.SysK == SysK && (d.IsDeleted == false || d.IsDeleted == null)).ToListAsync();

            foreach (var d in deliverymen)
            {
                d.Availabe = false;
                d.LastModifiedDate = DateTime.Now;
                d.LastActionUserId = UserId;

                serverChangeDTOs.Add(new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerAction.Update,
                    tableName = "tbl_deliverymen",
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", d.Id) },
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = SysK
                });
            }

            await Db.SaveChangesAsync();

            foreach (var sc in serverChangeDTOs)
                ServerChanges.SaveServerChanges(sc);
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_deliverymen
                .AnyAsync(p => p.de_name == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

    }
}
