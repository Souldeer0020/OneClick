using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using OneClickData.Models;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System;

namespace OneClickBusiness.Business
{
    public class BranchBusiness : BaseService
    {
        Functions f;

        public BranchBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<tbl_branches> AddBranchAsync(BranchDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new BadRequestException(Messages.NameRequired);

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    // إنشاء الفرع الجديد
                    var newBranch = new tbl_branches
                    {
                        Id = (Db.tbl_branches.Where(b => b.SysK == SysK).Max(m => (int?)m.Id) ?? 0) + 1,
                        branch_name = dto.Name,
                        branch_manager = dto.Manager,
                        branch_address = dto.Address,
                        email = dto.Email,
                        branch_phone = dto.Phone,
                        branch_mobile = dto.Mobile1,
                        branch_mobile2 = dto.Mobile2,
                        SysK = SysK,
                        CreatedDate = DateTime.Now,
                        IsDeleted = false,
                        company_Id = dto.companyId
                    };

                    Db.tbl_branches.Add(newBranch);

                    // حفظ التغييرات داخل Transaction
                    await Db.SaveChangesAsync();

                    // Commit للـ Transaction
                    transaction.Commit();

                    // بعد Commit: تنفيذ ServerChanges
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Insert,
                        tableName = "tbl_branches",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", newBranch.Id.ToString()) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    ServerChanges.SaveServerChanges(serverChange);

                    // Insert Log

                    f.InsertIntoLog(
                        "tbl_branches",
                        "شاشة الفروع",
                        "إضافة",
                        $"تم إضافة فرع جديد: {newBranch.branch_name}",
                        null,
                        null,
                        newBranch.Id.ToString(),
                        UserId,
                        SessionId,
                        SysK
                    );

                    return newBranch;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ServerException(Messages.ErrorWhileSaving, ex);
                }
            }
        }

        public async Task AddEditBranchAsync(BranchDTO dto, bool isEdit)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_branches branch;
                    tbl_stores defaultStore = null;
                    string actionText;

                    if (isEdit)
                    {
                        branch = await Db.tbl_branches
                            .FirstOrDefaultAsync(x => x.Id == dto.Id && x.IsDeleted != true && x.SysK == SysK);

                        if (branch == null)
                            throw new Exception(Messages.ItemNotFound);

                        branch.branch_name = dto.Name;
                        branch.branch_manager = dto.Manager;
                        branch.branch_address = dto.Address;
                        branch.email = dto.Email;
                        branch.branch_mobile = dto.Mobile1;
                        branch.branch_mobile2 = dto.Mobile2;
                        branch.branch_phone = dto.Phone;
                        branch.UsingEMenu = dto.UseEMenu;
                        branch.LastModifiedDate = DateTime.Now;
                        branch.LastActionUserId = UserId;

                        actionText = "تعديل";
                    }
                    else
                    {
                        int newBranchId = (Db.tbl_branches.Where(b => b.SysK == SysK).Max(m => (int?)m.Id) ?? 0) + 1;

                        defaultStore = new tbl_stores
                        {
                            Id = "b" + newBranchId + "-" + f.GenerateId(6),
                            store_name = Messages.Main_Store_of_Branch + dto.Name,
                            store_address = dto.Address,
                            store_phone = dto.Phone,
                            store_resident = dto.Manager,
                            branch_id = newBranchId,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            IsDeleted = false,
                            SysK = SysK
                        };

                        branch = new tbl_branches
                        {
                            Id = newBranchId,
                            branch_name = dto.Name,
                            branch_manager = dto.Manager,
                            branch_address = dto.Address,
                            email = dto.Email,
                            branch_phone = dto.Phone,
                            branch_mobile = dto.Mobile1,
                            branch_mobile2 = dto.Mobile2,
                            UsingEMenu = dto.UseEMenu,
                            SaleStoreId = defaultStore.Id,
                            PurchaseStoreId = defaultStore.Id,
                            SysK = SysK,
                            CreatedDate = DateTime.Now,
                            IsDeleted = false,
                            company_Id = dto.companyId,
                            Locale = "مصري"
                        };

                        Db.tbl_branches.Add(branch);
                        Db.tbl_stores.Add(defaultStore);
                        actionText = "إضافة";
                    }

                    await Db.SaveChangesAsync();

                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_branches",
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", branch.Id.ToString())
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    if (defaultStore != null)
                    {
                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            tableName = "tbl_stores",
                            action = ServerAction.Insert,
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", defaultStore.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    tr.Commit();

                    f.InsertIntoLog(
                        "tbl_branches",
                        "شاشة الأعدادات",
                        actionText,
                        isEdit
                            ? $"تم تعديل بيانات فرع بإسم : {branch.branch_name}"
                            : $"تم إضافة فرع جديد بإسم : {branch.branch_name}",
                        null,
                        null,
                        branch.Id.ToString(),
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

                    if (defaultStore != null)
                    {
                        f.InsertIntoLog(
                            "tbl_stores",
                            "شاشة الأعدادات",
                            "إضافة",
                            $"تم إضافة مخزن جديد بإسم : {defaultStore.store_name}",
                            null,
                            null,
                            defaultStore.Id,
                            UserId,
                            SessionId,
                            Uow.SysK
                        );
                    }

                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task DeleteBranchAsync(int branchId)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var branch = await Db.tbl_branches.FirstOrDefaultAsync(p => p.Id == branchId && p.SysK == SysK && p.IsDeleted != true);
                    if (branch == null)
                        throw new NotFoundException(Messages.ItemNotFound);
                    if (await Db.tbl_stores.AnyAsync(s => s.branch_id == branch.Id && s.SysK == SysK && s.IsDeleted != true))
                        throw new ConflictException(Messages.BranchCannotDeleteHasStores);

                    if (await Db.tbl_users.AnyAsync(s => s.branch_id == branch.Id && s.SysK == SysK && s.IsDeleted != true))
                        throw new ConflictException(Messages.BranchCannotDeleteHasUsers);

                    if (await Db.tbl_clients.AnyAsync(s => s.branch_id == branch.Id && s.SysK == SysK && s.IsDeleted != true))
                        throw new ConflictException(Messages.BranchCannotDeleteHasClients);

                    if (await Db.tbl_employees.AnyAsync(s => s.BranchID == branch.Id && s.SysK == SysK && s.IsDeleted != true))
                        throw new ConflictException(Messages.BranchCannotDeleteHasEmployees);

                    branch.IsDeleted = true;
                    branch.LastActionUserId = UserId;
                    branch.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();

                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_branches",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", branch.Id.ToString()) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    transaction.Commit();

                    f.InsertIntoLog(
                        "tbl_branches",
                        "شاشة الأعدادات",
                        "حذف",
                        $"حذف فرع باسم : {branch.branch_name}",
                        null,
                        null,
                        branch.Id.ToString(),
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
