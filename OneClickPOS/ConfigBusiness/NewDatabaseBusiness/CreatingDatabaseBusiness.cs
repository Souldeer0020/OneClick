using System;
using System.Data.SqlClient;
using OneClickPOS.ConfigBusiness.ConnectionStringBusiness;

namespace OneClickPOS.ConfigBusiness.NewDatabaseBusiness
{
    public class CreatingDatabaseBusiness
    {
        private readonly string _cs;
        private readonly string _dbName;

        public CreatingDatabaseBusiness(string providerConnectionString)
        {
            _cs = providerConnectionString ?? throw new ArgumentNullException(nameof(providerConnectionString));
            _dbName = CSHelper.GetDatabaseName(_cs);
        }

        public bool DatabaseExists()
        {
            var masterCs = CSHelper.ToMasterConnectionString(_cs);

            using (var con = new SqlConnection(masterCs.TrimEnd(';') + ";Connect Timeout=5;"))
            using (var cmd = new SqlCommand("SELECT DB_ID(@db)", con))
            {
                cmd.Parameters.AddWithValue("@db", _dbName);
                con.Open();
                var result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value;
            }
        }

        public void CreateDatabase()
        {
            var masterCs = CSHelper.ToMasterConnectionString(_cs);

            using (var con = new SqlConnection(masterCs.TrimEnd(';') + ";Connect Timeout=5;"))
            using (var cmd = new SqlCommand($"CREATE DATABASE [{_dbName}]", con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void RunSchemaScript(string sqlScript)
        {
            if (string.IsNullOrWhiteSpace(sqlScript))
                throw new ArgumentException("SQL script is empty.");

            using (var con = new SqlConnection(_cs.TrimEnd(';') + ";Connect Timeout=5;"))
            {
                con.Open();

                foreach (var batch in SplitByGo(sqlScript))
                {
                    using (var cmd = new SqlCommand(batch, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private static string[] SplitByGo(string sql)
        {
            // تقسيم بسيط مناسب لسكربتات SSMS المعتادة
            return sql.Split(
                new[] { "\r\nGO\r\n", "\nGO\n", "\r\nGO\n", "\nGO\r\n" },
                StringSplitOptions.RemoveEmptyEntries
            );
        }
    }
}
