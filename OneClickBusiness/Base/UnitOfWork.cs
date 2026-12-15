using System;
using System.Data.Entity.Core.EntityClient;
using OneClickData.Models;

namespace OneClickBusiness.Base
{
    public class UnitOfWork : IDisposable
    {
        public Entities db { get; }
        public string SysK { get; }
        public int MachineId { get; }
        public string UserId { get; }
        public string SessionId { get; }
        public string CS { get;  }
        public bool sync { get; set; }
        public bool pos { get; set; }
        public int? BranchId { get; set; }


        public UnitOfWork(
            string connectionString,
            string sysK,
            int machineId,
            bool sync,
            bool pos,
            string userId = null,
            int? BranchId = null,
            string sessionId = null
           )
        {
            db = new Entities(connectionString);
            SysK = sysK;
            MachineId = machineId;
            UserId = userId;
            CS = connectionString;
            this.sync = sync;
            this.pos = pos;
            this.BranchId = BranchId;
            SessionId = sessionId;
        }

        public string GetEntityConnectionString(string CS)
        {

            var entityBuilder = new EntityConnectionStringBuilder();

            // WARNING
            // Check app config and set the appropriate DBModel
            entityBuilder.Provider = "System.Data.SqlClient";
            entityBuilder.ProviderConnectionString = CS + ";MultipleActiveResultSets=True;App=EntityFramework;";
            entityBuilder.Metadata = @"res://*/OldModels.OldModel.csdl|res://*/OldModels.OldModel.ssdl|res://*/OldModels.OldModel.msl;";

            return entityBuilder.ToString();
        }
        public void Save()
        {
            db.SaveChanges();
        }
        public void Dispose()
        {
            db.Dispose();
        }

    }
}
