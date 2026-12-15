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
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickBusiness.Business
{
    public class AuthBusiness : BaseService
    {
        Functions f = new Functions();

        public AuthBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<(tbl_users User, tbl_Company Company)> Login(string companyPhone, string username, string password)
        {
            string encryptedPassword = Functions.Encrypt(password);

            var Companies = await Db.tbl_Company.Where(p => p.branch_mobile == companyPhone).ToListAsync();

            tbl_users currentUser = null;
            tbl_Company currentCompany = null;

            foreach (var company in Companies)
            {
                var obj = await Db.tbl_users.Where(p =>
                p.SysK == company.SysK &&
                //p.Is_Admin == true &&
                p.Authourized == true &&
                p.IsDeleted != true &&
                p.user_username == username &&
                p.user_password == encryptedPassword)
                    .Include(t => t.tbl_branches)
                    .FirstOrDefaultAsync();
                if (obj != null)
                {

                    currentUser = obj;
                    currentCompany = company;

                    break;
                }
            }
            if (currentUser == null)
            {
                return (null, null);
            }
            return (currentUser, currentCompany);

        }

        public async Task<tbl_Company> GetCompany(string sysK)
        {
            var company = await Db.tbl_Company.FirstOrDefaultAsync(p => p.SysK == sysK);

            if (company == null)
            {
                throw new BadRequestException(Messages.CompanyNotFound);
            }

            return company;
        }
        public async Task<LocalLoginResult> LocalLogin(string Username, string Password, int POSMachineId)
        {
            string encryptedPassword = Functions.Encrypt(Password);

            var user = await Db.tbl_users.FirstOrDefaultAsync(p => p.user_username == Username && p.user_password == encryptedPassword);
            if (user == null)
            {
                throw new BadRequestException(Messages.InvalidUsernameOrPassword);
            }

            var branch = await Db.tbl_branches.FindAsync(user.branch_id, user.SysK);
            tbl_casher_sessions openSession;

            if (branch?.UseOneSession ?? false)
            {
                openSession = await Db.tbl_casher_sessions.Include(x=>x.tbl_cashier_machines).FirstOrDefaultAsync(x =>
                    x.SysK == SysK &&
                    x.Status == true);
            }
            else
            {
                openSession = await Db.tbl_casher_sessions.Include(x => x.tbl_cashier_machines).FirstOrDefaultAsync(x =>
                    x.Branch_Id == branch.Id &&
                    x.CacherMachineId == POSMachineId &&
                    x.SysK == branch.SysK &&
                    x.DateTo == null &&
                    x.Status == true);
            }
            if (openSession == null)
            {
                throw new BadRequestException(Messages.ShiftMustBeOpened);
            }

            return new LocalLoginResult
            {
                User = user,
                SessionId = openSession.Id,
                MachineName = openSession.tbl_cashier_machines.Name
            };
        }
        public async Task<string> GetCurrentSessionId(int branchId, string casherId, int machineId, string sysK)
        {
            var branch = await Db.tbl_branches.FindAsync(branchId, sysK);

            if (branch.UseOneSession ?? false)
            {
                return await Db.tbl_casher_sessions.Where(p => p.SysK == sysK && p.Status == true).Select(p => p.Id).FirstOrDefaultAsync();
            }
            return await Db.tbl_casher_sessions.Where(p =>
          p.Branch_Id == branchId &&
          p.Casher_Id == casherId &&
          p.Status == true &&
          p.SysK == sysK &&
          p.CacherMachineId == machineId).Select(p => p.Id).FirstOrDefaultAsync();
        }
        public async Task<List<LoggedInMachineVM>> LoadAllLoggedInMachines()
        {
            return await Db.tbl_casher_sessions
                .Where(p => p.DateTo == null && p.Status == true)
                .Select(x => new LoggedInMachineVM
                {
                    CasherId = x.Casher_Id,
                    CacherMachineId = x.CacherMachineId,
                    UserName = x.tbl_users.user_name + " (" + x.tbl_cashier_machines.Name + ")",
                    MachineName = x.tbl_cashier_machines.Name,
                    BranchId = x.Branch_Id,
                    BranchName = x.tbl_branches.branch_name
                })
                .ToListAsync();
        }

        public async Task<int> GetNextMachineIdAsync()
        {
            int maxId = await Uow.db.tbl_cashier_machines
                .Where(m => m.SysK == SysK)
                .MaxAsync(m => (int?)m.Id) ?? 0;

            return maxId + 1;
        }

        public async Task<bool> IsNameExistsAsync(string name, int? id = null)
        {
            return await Uow.db.tbl_cashier_machines
                .AnyAsync(m => m.SysK == SysK
                            && m.IsDeleted != true
                            && m.Name.Trim().ToLower() == name.Trim().ToLower()
                            && (!id.HasValue || m.Id != id.Value));
        }

        public async Task<bool> AddEditMachineAsync(string name, int branchId, bool isEdit, int? editMachineId = null)
        {
            using (var trans = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_cashier_machines machine;
                    DateTime now = DateTime.Now;

                    if (isEdit)
                    {
                        if (!editMachineId.HasValue)
                        {
                            throw new Exception(Messages.DeviceCodeNotPassed);
                        }
                        
                        machine = await Uow.db.tbl_cashier_machines.FirstOrDefaultAsync(m =>
                            m.Id == editMachineId.Value &&
                            m.SysK == SysK &&
                            m.IsDeleted != true);

                        if (machine == null)
                        {
                            throw new Exception(string.Format(Messages.DeviceNotFoundOrDeleted, editMachineId.Value));
                        }

                        machine.Name = name;
                        machine.BranchId = branchId;
                        machine.LastModifiedDate = now;
                        machine.LastActionUserId = UserId;
                        machine.SyssLd = now;
                    }
                    else
                    {
                        int nextId = await GetNextMachineIdAsync();

                        machine = new tbl_cashier_machines
                        {
                            Id = nextId,
                            SysK = SysK,
                            Name = name,
                            BranchId = branchId,
                            IsDeleted = false,
                            CreatedDate = now,
                            LastModifiedDate = now,
                            CreatedUserId = UserId,
                            LastActionUserId = UserId,
                            SyssLd = now
                        };

                        Uow.db.tbl_cashier_machines.Add(machine);
                    }

                    await Db.SaveChangesAsync();

                    trans.Commit();

                    ServerChangeDTO serverDto = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        tableName = "tbl_cashier_machines",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", machine.Id.ToString())
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    ServerChanges.SaveServerChanges(serverDto);
                    
                    f.InsertIntoLog(
                        "tbl_cashier_machines",
                        "شاشة الأجهزة",
                        isEdit ? "تعديل" : "إضافة",
                        isEdit ? $"تم تعديل بيانات الجهاز: {machine.Name} (كود {machine.Id})"
                               : $"تم إضافة جهاز جديد: {machine.Name} (كود {machine.Id})",
                        null,
                        null,
                        machine.Id.ToString(),
                        UserId,
                        null,
                        SysK
                    );

                    return true;
                }
                catch (Exception)
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteMachineAsync(int machineId)
        {
            using (var trans = Db.Database.BeginTransaction())
            {
                try
                {
                    var machine = await Uow.db.tbl_cashier_machines.FirstOrDefaultAsync(m =>
                        m.Id == machineId &&
                        m.SysK == SysK &&
                        m.IsDeleted != true);

                    if (machine == null)
                        return false;

                    DateTime now = DateTime.Now;

                    machine.IsDeleted = true;
                    machine.LastModifiedDate = now;
                    machine.LastActionUserId = UserId;
                    machine.SyssLd = now;

                    await Db.SaveChangesAsync();

                    trans.Commit();

                    ServerChangeDTO serverDto = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_cashier_machines",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", machine.Id.ToString())
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    ServerChanges.SaveServerChanges(serverDto);
                    
                    f.InsertIntoLog(
                        "tbl_cashier_machines",
                        "شاشة الأجهزة",
                        "حذف",
                        $"تم حذف جهاز كاشير باسم {machine.Name} (كود {machine.Id})",
                        null,
                        null,
                        machine.Id.ToString(),
                        UserId,
                        null,
                        SysK
                    );

                    return true;
                }
                catch (Exception)
                {
                    trans.Rollback();
                    throw;
                }
            }
        }
    }

    public class LocalLoginResult
    {
        public tbl_users User { get; set; }
        public string SessionId { get; set; }
        public string MachineName { get; set; }
    }
}
