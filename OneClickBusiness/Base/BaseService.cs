using OneClickData.Models;

namespace OneClickBusiness.Base
{
    public abstract class BaseService
    {
        protected UnitOfWork Uow { get; }
        protected Entities Db => Uow.db;
        protected string SysK => Uow.SysK;
        protected  int MachineId => Uow.MachineId;
        protected string UserId => Uow.UserId;
        protected string SessionId => Uow.SessionId;
        protected int? BranchId => Uow.BranchId;
        protected string CS => Uow.CS;

        protected BaseService(UnitOfWork uow)
        {
            Uow = uow;
        }
    }
}
