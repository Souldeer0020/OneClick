using Extension;
using OneClickData;
using OneClickData.Models;
using OneClickWebApi.Data.ImportantFunctions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

using System.Threading.Tasks;
using System.Web;
using System.Web.Hosting;

namespace OneClickWebAndApi.Data.ImportantFunctions
{
    public class Functions
    {
        public static int GetPageSize() => 10;

        public static string cs = ConfigurationManager.ConnectionStrings["Entities"].ConnectionString;
        private readonly Entities db;
        public int pageRowsCount = 20;
        public string path = Directory.GetCurrentDirectory() + "/Upload/";

        public Functions()
        {
            db = new Entities(GetEntitiesConnectionString());
        }

        // Web => Web-Machine
        // Mobile => Mobile-Machine 
        public static async Task<int> GetMachineIdOfServerMachine(string sysK, string MachineName) 
        {
            using (var db = new Entities(GetEntitiesConnectionString()))
            {
                return await db.tbl_cashier_machines
                    .Where(x => x.SysK == sysK &&
                                x.IsDeleted != true &&
                                x.Name == MachineName)
                    .Select(x => x.Id)
                    .FirstOrDefaultAsync();
            }
        }
        public static string GetEntitiesConnectionString() => cs;

        public static DataTable GetDataTableStatic(
            string query,
            string connectionString,
            params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                if (parameters != null && parameters.Length > 0)
                    command.Parameters.AddRange(parameters);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(reader);
                    return dt;
                }
            }
        }
        public DataTable GetDataTable(string query)
        {
            using (var connection = new SqlConnection(cs))
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(reader);
                    return dt;
                }
            }
        }
        public static object ExecuteScalar(
        string query,
        string connectionString,
        params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                if (parameters != null && parameters.Length > 0)
                    command.Parameters.AddRange(parameters);

                connection.Open();

                var value = command.ExecuteScalar();

                return value == DBNull.Value ? null : value;
            }
        }
        
    }
}

