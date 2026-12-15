using Extension;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickWebAndApi.Data.Const;
using System;
using System.Configuration;
using System.Security.Claims;
using System.Web;
using System.Web.Http;
using Unity;
using Unity.Lifetime;
using Unity.WebApi;

namespace OneClickWebAndApi.App_Start
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
            var container = new UnityContainer();

            container.RegisterFactory<UnitOfWork>(c =>
            {
                var currentUser = (HttpContext.Current?.User as ClaimsPrincipal)?
                    .GetCurrentUser();

                string sysK = currentUser?.SysK;
                string userId = currentUser?.UserId;
                int branchId = currentUser?.BranchId ?? 0;
                int machineId = currentUser?.MachineId ?? 0;

                var dataSource = HttpContext.Current?.Request?.Headers["X-Data-Source"];

                string connectionString =
                    string.Equals(dataSource, DataSources.Local, StringComparison.OrdinalIgnoreCase)
                        ? ConfigurationManager.ConnectionStrings["WaiterEntities"].ConnectionString
                        : ConfigurationManager.ConnectionStrings["Entities"].ConnectionString;
                return new UnitOfWork(
                    connectionString,
                    sysK,
                    machineId,
                    sync: true,
                    pos: false,
                    userId: userId,
                    BranchId: branchId
                );
            }, new HierarchicalLifetimeManager());

            container.RegisterType<AuthBusiness>();


            GlobalConfiguration.Configuration.DependencyResolver =
                new UnityDependencyResolver(container);
        }
    }
}
