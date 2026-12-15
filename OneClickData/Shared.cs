using System;
using System.Collections.Generic;
using System.Data.Entity.Core.EntityClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickData
{
    public class Shared
    {
        public static string GetEntityConnectionString(string CS)
        {

            var entityBuilder = new EntityConnectionStringBuilder();

            // WARNING
            // Check app config and set the appropriate DBModel
            entityBuilder.Provider = "System.Data.SqlClient";
            entityBuilder.ProviderConnectionString = CS + "MultipleActiveResultSets=True;App=EntityFramework;";
            // entityBuilder.Metadata = @"res://*/Models.csdl|res://*/Models.ssdl|res://*/Models.msl;";
            entityBuilder.Metadata = @"res://OneClickData/Models.Model.csdl|res://OneClickData/Models.Model.ssdl|res://OneClickData/Models.Model.msl";

            return entityBuilder.ToString();
        }


    }
}
