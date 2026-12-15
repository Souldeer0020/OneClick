using OneClickBusiness.Base;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Models;
using System;
using System.Web.Mvc;

namespace OneClickWebAndApi.Helpers
{
    public static class UnitOfWorkHelper
    {
        private static readonly string ConnectionString = Data.ImportantFunctions.Functions.GetEntitiesConnectionString();

        public static UnitOfWork Create(Controller controller)
        {
            return Create(controller?.User as CustomPrincipal);
        }

        public static UnitOfWork Create(CustomPrincipal user)
        {
            return new UnitOfWork(
                ConnectionString,
                user?.SK ?? null,
                machineId: user?.MachineId ?? 0,
                sync: true,
                pos: false,
                userId: user?.UserId ?? "0",
                BranchId: user?.BranchId ?? 0
            );
        }
    }
}