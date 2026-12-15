using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickData;
using System.Management;
using System.Net;
using OneClickData.Extentions;
using System.Text.RegularExpressions;

namespace OneClickPOS.Data
{
    public class SyncManager
    {
        public readonly UnitOfWork uow;
        public SyncManager(UnitOfWork uow)
        {
            this.uow = uow;
        }
        private static string _csK = "data source=zahranit.ddns.net,5555;initial catalog=Central_OneClick;user id=admin_sys_oneclick;password=!_Hard_!;MultipleActiveResultSets=True;Max Pool Size=500;";
        private static string currentTable = null;

        public bool EnableInitialUpload { get; set; } = false;
        private static bool _isRunning = false;
        private static CancellationTokenSource _cts;
        private static bool _isInitialUploadDone = false;

        private static string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SyncLog.txt");
        private static readonly object _logLock = new object();
        private static HashSet<string> _identityTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ServerChanges", "Changes", "tbl_Log"
        };

        private static Dictionary<string, string> _tableIdentityColumns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private string GetIdentityColumnName(string tableName)
        {
            if (_tableIdentityColumns.TryGetValue(tableName, out string cachedCol))
                return cachedCol;

            try
            {
                using (SqlConnection conn = new SqlConnection(uow.CS))
                using (SqlCommand cmd = new SqlCommand("SELECT name FROM sys.identity_columns WHERE object_id = OBJECT_ID(@TableName)", conn))
                {
                    cmd.Parameters.AddWithValue("@TableName", tableName);
                    conn.Open();
                    var result = cmd.ExecuteScalar()?.ToString();
                    _tableIdentityColumns[tableName] = result;
                    return result;
                }
            }
            catch
            {
                return null;
            }
        }

        private static void WriteLog(string message)
        {
            lock (_logLock)
            {
                try
                {
                    string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}";
                    long maxFileSize = 100 * 1024 * 1024;

                    if (File.Exists(logPath))
                    {
                        FileInfo fi = new FileInfo(logPath);
                        if (fi.Length >= maxFileSize)
                        {
                            File.WriteAllText(logPath, string.Empty);
                            File.AppendAllText(logPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | 🗑️ Log cleared.{Environment.NewLine}");
                        }
                    }
                    File.AppendAllText(logPath, logEntry);
                }
                catch { }
            }
        }

        private static bool ExecuteCentral(string Query)
        {
            using (SqlConnection conn = new SqlConnection(_csK))
            using (SqlCommand cmd = new SqlCommand(Query, conn))
            {
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true; // أي تنفيذ ناجح بدون استثناء يعتبر نجاح (سواء أضاف صف جديد أو تخطاه بـ IF NOT EXISTS)
                }
                catch (Exception ex)
                {
                    WriteLog($"ExecuteCentral Error: {ex.Message}");
                    return false;
                }
            }
        }

        public bool NonQueryLocal(String Query)
        {
            using (SqlConnection conn = new SqlConnection(uow.CS))
            using (SqlCommand cmd = new SqlCommand(Query, conn))
            {
                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    WriteLog($"NonQueryLocal Error: {ex.Message}");
                    return false;
                }
            }
        }

        /// <summary>
        /// تنفيذ NonQuery على قاعدة البيانات المحلية داخل Transaction محدد.
        /// </summary>
        public bool NonQueryLocalWithTransaction(String Query, SqlTransaction tran)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand(Query, tran.Connection, tran))
                {
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                WriteLog($"NonQueryLocalWithTransaction Error: {ex.Message}");
                return false;
            }
        }

        public DataTable GetDataTableLocal(String Query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(uow.CS))
            using (SqlCommand cmd = new SqlCommand(Query, conn))
            {
                try
                {
                    conn.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dt); }
                }
                catch (Exception ex)
                {
                    WriteLog($"GetDataTableLocal Error: {ex.Message}");
                }
            }
            return dt;
        }

        public void Start()
        {
            if (_isRunning) return;
            _cts = new CancellationTokenSource();
            Task.Run(() => SyncLoop(_cts.Token));
            _isRunning = true;
            WriteLog("🔄 SyncService started with Timer.");
        }

        public static void Stop()
        {
            try
            {
                _cts?.Cancel();
                _isRunning = false;
                WriteLog("🛑 SyncService stopped.");
            }
            catch { }
        }

        private async Task SyncLoop(CancellationToken token)
        {
            Random rnd = new Random();
            int randomDelay = rnd.Next(0, 10);
            await Task.Delay(TimeSpan.FromSeconds(randomDelay), token);

            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (CheckForInternetConnection())
                    {
                        if (!_isInitialUploadDone)
                        {
                            if (EnableInitialUpload)
                            {
                                WriteLog("🕒 Initial Data Upload Started (For un-synced local data)...");
                                await SyncNowAsync();
                                WriteLog("✅ Initial Data Upload Finished.");
                            }
                            else
                            {
                                WriteLog("⏭️ Initial Data Upload skipped (EnableInitialUpload is false).");
                            }
                            _isInitialUploadDone = true;
                        }

                        await UploadLocalChangesAsync();
                        await DownloadServerChangesAsync();
                    }
                }
                catch (Exception ex)
                {
                    WriteLog($"❌ CRITICAL Sync Error: {ex.Message}");
                }

                await Task.Delay(TimeSpan.FromSeconds(10), token);
            }
        }

        #region Initial Upload

        private async Task SyncNowAsync()
        {
            var currentCompany = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK).tbl_Company;

            string hddinfo = Functions.Encrypt(getHDDInfo().Trim());
            string mbSerial = Functions.Encrypt(GetMotherBoardSerial().Trim());
            string processorId = Functions.Encrypt(getProcessorID().Trim());

            var DeviceLogoId = Convert.ToInt32($"select DeviceId from Logo where LOGO LIKE N'%{hddinfo}%' and LOGO LIKE N'%{processorId}%' and LOGO LIKE N'%{mbSerial}%'".ExecuteScalar(uow.CS));

            await Task.Run(() =>
            {
                long totalUploadedBytes = 0;
                try
                {
                    // 🌟 1. التحقق من وجود الشركة ورفعها إذا لم تكن موجودة
                    bool companyExistsInCentral = false;
                    if (currentCompany.SysK != null && DeviceLogoId != null)
                    {
                        try
                        {
                            using (SqlConnection centralCon = new SqlConnection(_csK))
                            {
                                string checkCompanySql = "SELECT COUNT(*) FROM tbl_Company WHERE SysK = @SysK";
                                using (SqlCommand checkCmd = new SqlCommand(checkCompanySql, centralCon))
                                {
                                    checkCmd.Parameters.AddWithValue("@SysK", currentCompany.SysK.ToString());
                                    centralCon.Open();
                                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                                    companyExistsInCentral = (count > 0);
                                }
                            }
                        }
                        catch (Exception exCheck)
                        {
                            WriteLog($"❌ Error checking Company in Central: {exCheck.Message}");
                        }
                    }

                    if (!companyExistsInCentral)
                    {
                        string sqlCompany = GenerateInsertScript(currentCompany, "tbl_Company");
                        if (ExecuteCentral(sqlCompany))
                        {
                            WriteLog($"✅ Company uploaded to Central with SysK: {currentCompany.SysK}");
                            NonQueryLocal(string.Format("Update tbl_Company set [SyssLd]='{0}' WHERE [SysK]='{1}'",
                                DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture), currentCompany.SysK));
                            currentCompany = uow.db.tbl_Company.FirstOrDefault();
                        }
                    }
                    else
                    {
                        WriteLog("ℹ️ Company already exists in Central. Continuing to check other tables...");
                    }

                    string mySysK = currentCompany.SysK.ToString();

                    // 🌟 2. جلب الجداول بالترتيب الهرمي الإجباري
                    var tablesHierarchy = GetSyncableTablesSortedByHierarchy();
                    int maxFkRetries = 5; // عدد محاولات إعادة اللوب الرئيسية

                    // 🌟 3. حلقة الرفع المستمرة
                    bool keepLooping = true;
                    while (keepLooping)
                    {
                        bool uploadedAnyBatch = false;
                        int currentRoundFailedCount = 0;

                        foreach (var table_name in tablesHierarchy)
                        {
                            currentTable = table_name;

                            var dt = GetDataTableLocal($@"
                SELECT * FROM [{table_name}] 
                WHERE [SyssLd] IS NULL
                ORDER BY 
                    CASE WHEN COL_LENGTH('{table_name}', 'CreatedDate') IS NOT NULL THEN 0 ELSE 1 END, 
                    CASE WHEN COL_LENGTH('{table_name}', 'CreatedDate') IS NOT NULL THEN [CreatedDate] END,
                    CASE WHEN COL_LENGTH('{table_name}', 'Id') IS NOT NULL THEN 0 ELSE 1 END,
                    CASE WHEN COL_LENGTH('{table_name}', 'Id') IS NOT NULL THEN [Id] END,
                    [SysK]");

                            if (dt == null || dt.Rows.Count == 0)
                            {
                                WriteLog($"✔️ Table: {table_name} | No new rows to upload (SyssLd is not NULL). Skipping...");
                                continue;
                            }

                            DateTime tableStartTime = DateTime.Now;
                            WriteLog($"📦 Table: {table_name} | Total Rows: {dt.Rows.Count} | Started at: {tableStartTime:HH:mm:ss}");
                            uploadedAnyBatch = true;

                            bool bulkSuccess = UploadTableUsingBulkCopy(table_name, dt, mySysK);

                            if (bulkSuccess)
                            {
                                TimeSpan tableDuration = DateTime.Now - tableStartTime;
                                WriteLog($"✅ Table: {table_name} Bulk Uploaded in {tableDuration.TotalSeconds:F2} seconds.");

                                string currentTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                                NonQueryLocal($"UPDATE [{table_name}] SET [SyssLd] = '{currentTime}' WHERE [SyssLd] IS NULL");
                            }
                            else
                            {
                                WriteLog($"⚠️ Bulk upload failed for [{table_name}]. Falling back to Row-by-Row upload...");

                                var successfulIds = new List<string>();
                                int rowCounter = 0;
                                int failedCounterInTable = 0;

                                foreach (DataRow row in dt.Rows)
                                {
                                    rowCounter++;
                                    string idValue = row.Table.Columns.Contains("Id") ? row["Id"].ToString() : "";
                                    bool success = false;
                                    int maxSingleRowRetries = 3;

                                    if (dt.Columns.Contains("SysK"))
                                    {
                                        if (row["SysK"] == DBNull.Value || string.IsNullOrEmpty(row["SysK"].ToString()))
                                            row["SysK"] = mySysK;
                                    }

                                    while (maxSingleRowRetries > 0)
                                    {
                                        try
                                        {
                                            string sql = GenerateInsertScript(table_name, row);
                                            success = TryUploadInsert(table_name, row, sql);

                                            if (success)
                                                break;
                                        }
                                        catch (Exception exInsert)
                                        {
                                            if (exInsert.Message.IndexOf("foreign key", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                exInsert.Message.IndexOf("reference", StringComparison.OrdinalIgnoreCase) >= 0)
                                            {
                                                WriteLog($"⚠️ FK Error on Row {rowCounter} (Id: {idValue}) in [{table_name}]. Error: {exInsert.Message.Split('\n')[0]}");

                                                string missingTable = ExtractTableNameFromSqlError(exInsert.Message);

                                                if (!string.IsNullOrEmpty(missingTable))
                                                {
                                                    WriteLog($"🔄 Missing dependency: [{missingTable}]. Forcing upload...");
                                                    bool parentUploaded = ForceUploadTable(missingTable, mySysK);

                                                    if (parentUploaded)
                                                    {
                                                        WriteLog($"✅ Dependency uploaded. Retrying Row {rowCounter}...");
                                                        maxSingleRowRetries--;
                                                    }
                                                    else
                                                    {
                                                        WriteLog($"❌ Failed to upload dependency [{missingTable}]. Skipping Row {rowCounter}.");
                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    WriteLog($"❌ Couldn't extract table name from error. Skipping Row {rowCounter}.");
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                WriteLog($"❌ General Error on Row {rowCounter} (Id: {idValue}) in [{table_name}]: {exInsert.Message.Split('\n')[0]}");
                                                break;
                                            }
                                        }
                                    }

                                    if (success)
                                    {
                                        successfulIds.Add(idValue);
                                    }
                                    else
                                    {
                                        failedCounterInTable++;
                                        currentRoundFailedCount++;
                                    }

                                    if (rowCounter % 100 == 0)
                                    {
                                        WriteLog($"⏳ [{table_name}] Progress: {rowCounter}/{dt.Rows.Count} rows processed...");
                                    }
                                }

                                TimeSpan tableDuration = DateTime.Now - tableStartTime;
                                WriteLog($"✅ Table: {table_name} Finished in {tableDuration.TotalSeconds:F2} seconds. Success: {successfulIds.Count} | Failed: {failedCounterInTable}");

                                if (successfulIds.Count > 0)
                                {
                                    string currentTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                                    int chunkSize = 1000;
                                    for (int i = 0; i < successfulIds.Count; i += chunkSize)
                                    {
                                        var chunk = successfulIds.Skip(i).Take(chunkSize);
                                        string idsInClause = string.Join(",", chunk.Select(id => $"'{id}'"));
                                        string updateSql = $"UPDATE [{table_name}] SET [SyssLd] = '{currentTime}' WHERE [Id] IN ({idsInClause})";
                                        NonQueryLocal(updateSql);
                                    }
                                }
                            }
                        }

                        if (uploadedAnyBatch)
                        {
                            maxFkRetries = 5;
                        }
                        else if (currentRoundFailedCount > 0 && maxFkRetries > 0)
                        {
                            maxFkRetries--;
                        }
                        else
                        {
                            keepLooping = false;
                        }
                    }
                    WriteLog($"✅ Initial Data Upload Finished. Total Data Uploaded: {FormatSize(totalUploadedBytes)}");
                }
                catch (Exception ex)
                {
                    WriteLog($"❌ Upload Inner Error: {ex.Message}");
                }
            });
        }

        private bool UploadTableUsingBulkCopy(string tableName, DataTable dt, string mySysK)
        {
            int maxDuplicateRetries = 5;

            while (maxDuplicateRetries > 0)
            {
                try
                {
                    if (dt.Columns.Contains("SysK"))
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row["SysK"] == DBNull.Value || string.IsNullOrEmpty(row["SysK"].ToString()))
                                row["SysK"] = mySysK;
                        }
                    }

                    if (dt.Rows.Count == 0) return true;

                    using (SqlConnection centralCon = new SqlConnection(_csK))
                    {
                        centralCon.Open();
                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(centralCon))
                        {
                            bulkCopy.DestinationTableName = tableName;
                            bulkCopy.BulkCopyTimeout = 300;

                            foreach (DataColumn col in dt.Columns)
                            {
                                bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                            }

                            bulkCopy.WriteToServer(dt);
                        }
                    }
                    return true;
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        WriteLog($"⚠️ [{tableName}] Duplicate keys detected in Central. Marking them as synced locally to skip...");

                        try
                        {
                            var allIds = dt.AsEnumerable()
                                           .Where(r => r["Id"] != DBNull.Value)
                                           .Select(r => r["Id"].ToString())
                                           .ToList();

                            if (allIds.Count == 0) return false;

                            string currentTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);

                            int chunkSize = 1000;
                            var existingIds = new List<string>();

                            using (SqlConnection centralCon = new SqlConnection(_csK))
                            {
                                centralCon.Open();
                                for (int i = 0; i < allIds.Count; i += chunkSize)
                                {
                                    var chunk = allIds.Skip(i).Take(chunkSize);
                                    string idsInClause = string.Join(",", chunk.Select(id => $"'{id}'"));

                                    string checkSql = $"SELECT Id FROM [{tableName}] WHERE Id IN ({idsInClause})";
                                    using (SqlCommand cmd = new SqlCommand(checkSql, centralCon))
                                    using (SqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            existingIds.Add(reader["Id"].ToString());
                                        }
                                    }
                                }
                            }

                            if (existingIds.Count > 0)
                            {
                                for (int i = 0; i < existingIds.Count; i += chunkSize)
                                {
                                    var chunk = existingIds.Skip(i).Take(chunkSize);
                                    string idsInClause = string.Join(",", chunk.Select(id => $"'{id}'"));
                                    string updateLocalSql = $"UPDATE [{tableName}] SET [SyssLd] = '{currentTime}' WHERE [Id] IN ({idsInClause})";
                                    NonQueryLocal(updateLocalSql);
                                }
                                WriteLog($"✅ [{tableName}] Marked {existingIds.Count} existing rows as synced.");
                            }

                            var idsHashSet = new HashSet<string>(existingIds);
                            for (int i = dt.Rows.Count - 1; i >= 0; i--)
                            {
                                if (dt.Rows[i]["Id"] != DBNull.Value && idsHashSet.Contains(dt.Rows[i]["Id"].ToString()))
                                {
                                    dt.Rows.RemoveAt(i);
                                }
                            }

                            WriteLog($"🔄 [{tableName}] Retrying Bulk Upload for remaining {dt.Rows.Count} rows...");
                            maxDuplicateRetries--;
                        }
                        catch (Exception innerEx)
                        {
                            WriteLog($"❌ Error handling duplicates for [{tableName}]: {innerEx.Message}");
                            return false;
                        }
                    }
                    else
                    {
                        WriteLog($"❌ BulkCopy SQL Error for [{tableName}]: {ex.Message}");
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    WriteLog($"❌ BulkCopy General Error for [{tableName}]: {ex.Message}");
                    return false;
                }
            }

            WriteLog($"❌ BulkCopy failed for [{tableName}] after multiple duplicate retries.");
            return false;
        }

        private string ExtractTableNameFromSqlError(string errorMessage)
        {
            try
            {
                var matchTable = Regex.Match(errorMessage, @"table\s+""?([a-zA-Z_0-9]+)""?", RegexOptions.IgnoreCase);
                if (matchTable.Success)
                    return matchTable.Groups[1].Value;

                var matchTable2 = Regex.Match(errorMessage, @"'([a-zA-Z_0-9]+)'\s+table", RegexOptions.IgnoreCase);
                if (matchTable2.Success)
                    return matchTable2.Groups[1].Value;

                var matchFk = Regex.Match(errorMessage, @"FK_([a-zA-Z_0-9]+)_([a-zA-Z_0-9]+)", RegexOptions.IgnoreCase);
                if (matchFk.Success)
                {
                    return matchFk.Groups[2].Value;
                }
            }
            catch { }
            return null;
        }

        private bool ForceUploadTable(string tableName, string mySysK)
        {
            bool uploadedAny = false;
            try
            {
                var dt = GetDataTableLocal($@"
            SELECT * FROM [{tableName}] 
            WHERE [SyssLd] IS NULL");

                if (dt == null || dt.Rows.Count == 0)
                {
                    WriteLog($"ℹ️ Force Upload: Table [{tableName}] has no pending rows. Parent might be already synced.");
                    return false;
                }

                WriteLog($"⚡ Force Upload Triggered for Table: {tableName} | Found {dt.Rows.Count} pending rows.");

                var successfulIds = new List<string>();

                foreach (DataRow row in dt.Rows)
                {
                    string idValue = row.Table.Columns.Contains("Id") ? row["Id"].ToString() : "";

                    if (dt.Columns.Contains("SysK"))
                    {
                        if (row["SysK"] == DBNull.Value || string.IsNullOrEmpty(row["SysK"].ToString()))
                            row["SysK"] = mySysK;
                    }

                    try
                    {
                        string sql = GenerateInsertScript(tableName, row);
                        if (TryUploadInsert(tableName, row, sql))
                        {
                            successfulIds.Add(idValue);
                            uploadedAny = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        WriteLog($"❌ Force Upload Error ({tableName}, Id: {idValue}): {ex.Message.Split('\n')[0]}");
                    }
                }

                if (successfulIds.Count > 0)
                {
                    string currentTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                    string idsInClause = string.Join(",", successfulIds.Select(id => $"'{id}'"));
                    string updateSql = $"UPDATE [{tableName}] SET [SyssLd] = '{currentTime}' WHERE [Id] IN ({idsInClause})";
                    NonQueryLocal(updateSql);
                }
            }
            catch (Exception ex)
            {
                WriteLog($"❌ Error in ForceUploadTable ({tableName}): {ex.Message}");
            }
            return uploadedAny;
        }

        private List<string> GetSyncableTablesSortedByHierarchy()
        {
            var hardcodedHierarchy = new List<string>
    {
        "tbl_Company",
        "tbl_branches",
        "tbl_stores",
        "tbl_users",
        "PermissionGroups",
        "Permissions",
        "UsersPermissions",
        "tbl_MoneySafeConstraints",
        "tbl_MoneySafes",
        "tbl_units",
        "tbl_cashier_machines",
        "tbl_casher_sessions",
        "ProductTypes",
        "tbl_sizes",
        "tbl_clients",
        "ClientPhones",
        "ClientAddresses",
        "tbl_client_payments",
        "ItemsMenus",
        "TablesCategories",
        "tbl_Tables",
        "tbl_SalaCaptain",
        "tbl_expences_sides",
        "tbl_categories",
        "tbl_products_parents",
        "tbl_product",
        "tbl_product_components",
        "tbl_ComponentCategories",
        "tbl_component",
        "tbl_constraint_types",
        "DeliveryAreaCosts",
        "Additions",
        "ProductAdditions",
        "Rooms",
        "RoomDevices",
        "tbl_deliverymen",
        "tbl_stock_open_balance",
        "tbl_expences_sides",
        "tbl_expences",
        "TempSaleBills",
        "TempTransactions",
        "tbl_SaleBills",
        "tbl_stock_permissions",
        "tbl_sale_bill_transactions",
        "tbl_stock_permissions_info",
        "Mortals",
        "MortalDetails",
        "tbl_purchase_bills",
        "tbl_Purchase_Bill_Transactions",
        "tbl_employees",
        "tbl_employees_consumptions",
        "tbl_employees_consumption_details",
        "tbl_employees_payments",
        "tbl_employee_advences",
        "tbl_prizes_punishments",
        "tbl_salary",
        "tbl_given_salaries",
        "tbl_employees_payments",
        "tbl_attendance",
        "tbl_CategoryPrinter",
        "tbl_CategoriesGroup",
        "tbl_CategoriesGroupItem",
        "tbl_Inventory_adjustment",
        "tbl_inventory_details",
        "tbl_CategoriesGroupItem",
        "tbl_CategoriesGroupItem",
        "tbl_stock_permissions_info",
        "tbl_box_inout",
        "tbl_manufactoring",
        "tbl_manufactoring_used_components",
        "tbl_manufactoring_produced_components",
         "VendorsDiscounts",
       "tbl_PurchaseBills_Versions",
        "tbl_PurchaseBill_Transactions_Versions",
         "tbl_SaleBill_Versions",
          "tbl_SaleBill_Transactions_Versions",
        "Assets",
        "AssetCategories",
        "AssetDisposals",
        "AssetDepreciationEntries",
        "Partners",
        "PartnerTransactions",

    };

            var existingTables = new List<string>();
            try
            {
                var dbTables = uow.db.Database.SqlQuery<string>(
                    "SELECT name FROM sys.tables WHERE is_ms_shipped = 0"
                ).ToList();

                var excludedTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                                     {
                                         "Changes",
                                         "ServerChanges"
                                     };

                foreach (var table in hardcodedHierarchy)
                {
                    if (excludedTables.Contains(table)) continue;
                    if (dbTables.Contains(table, StringComparer.OrdinalIgnoreCase))
                    {
                        existingTables.Add(table);
                    }
                }


            }
            catch (Exception ex)
            {
                WriteLog($"❌ Error fetching existing tables: {ex.Message}");
                return hardcodedHierarchy;
            }

            return existingTables;
        }

        private bool TryUploadInsert(string tableName, DataRow row, string sql, string pkValue = "", int retryCount = 0)
        {
            if (!string.IsNullOrEmpty(pkValue))
            {
                try
                {
                    using (SqlConnection centralCon = new SqlConnection(_csK))
                    {
                        string checkSql = $"SELECT COUNT(1) FROM [{tableName}] WHERE [Id] = @Id";
                        using (SqlCommand checkCmd = new SqlCommand(checkSql, centralCon))
                        {
                            checkCmd.Parameters.AddWithValue("@Id", pkValue);
                            centralCon.Open();
                            int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                            if (exists > 0)
                            {
                                WriteLog($"ℹ️ [{tableName}] Row already exists in Central (Id/PK1Value: {pkValue}). Treating as success to clear local Changes.");
                                return true;
                            }
                        }
                    }
                }
                catch
                {
                }
            }

            try
            {
                bool success = ExecuteCentral(sql);

                if (!success)
                {
                    WriteLog($"❌ ExecuteCentral returned false for ({tableName}, Id: {row["Id"]})");
                }

                return success;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    WriteLog($"ℹ️ [{tableName}] PK Violation caught (Id: {pkValue}). Treating as success.");
                    return true;
                }
                WriteLog($"❌ SQL Error uploading row ({tableName}, Id: {row["Id"]}): {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                WriteLog($"❌ General Error uploading row ({tableName}, Id: {row["Id"]}): {ex.Message}");
                return false;
            }
        }

        private bool TryUploadUpdate(string tableName, DataRow row, string pkValue = "", int retryCount = 0)
        {
            try
            {
                string idValue = !string.IsNullOrEmpty(pkValue) ? pkValue : (row.Table.Columns.Contains("Id") ? row["Id"].ToString() : "");
                string sysK = row.Table.Columns.Contains("SysK") ? row["SysK"].ToString() : "";

                DateTime localLastMod = DateTime.MinValue;
                DateTime centralLastMod = DateTime.MinValue;

                try
                {
                    using (SqlConnection localConCheck = new SqlConnection(uow.CS))
                    {
                        string checkLocalDateSql = $"SELECT [LastModifiedDate] FROM [{tableName}] WHERE [Id] = @Id AND [SysK] = @SysK";
                        using (SqlCommand cmdLocalCheck = new SqlCommand(checkLocalDateSql, localConCheck))
                        {
                            cmdLocalCheck.Parameters.AddWithValue("@Id", idValue);
                            cmdLocalCheck.Parameters.AddWithValue("@SysK", sysK);
                            localConCheck.Open();
                            var localResult = cmdLocalCheck.ExecuteScalar();
                            if (localResult != null && localResult != DBNull.Value)
                            {
                                localLastMod = Convert.ToDateTime(localResult);
                            }
                        }
                    }
                }
                catch { }

                using (SqlConnection centralCon = new SqlConnection(_csK))
                {
                    centralCon.Open();
                    string checkDateSql = $"SELECT [LastModifiedDate] FROM [{tableName}] WHERE [Id] = @Id AND [SysK] = @SysK";
                    using (SqlCommand cmdCheck = new SqlCommand(checkDateSql, centralCon))
                    {
                        cmdCheck.Parameters.AddWithValue("@Id", idValue);
                        cmdCheck.Parameters.AddWithValue("@SysK", sysK);
                        var centralResult = cmdCheck.ExecuteScalar();

                        if (centralResult != null && centralResult != DBNull.Value)
                        {
                            centralLastMod = Convert.ToDateTime(centralResult);
                        }
                    }
                }

                if (localLastMod > centralLastMod)
                {
                    WriteLog($"📤 [{tableName}] Local data is newer (Id: {idValue}). Updating Central...");
                    bool success = ExecuteGenericUpdate(tableName, row);
                    if (!success) WriteLog($"❌ ExecuteGenericUpdate returned false for ({tableName}, Id: {idValue})");
                    return success;
                }
                else
                {
                    WriteLog($"⏭️ [{tableName}] Central data is newer or identical (Id: {idValue}). Skipping Central Update & clearing local Change.");
                    return true;
                }
            }
            catch (SqlException ex)
            {
                WriteLog($"❌ SQL Error updating row ({tableName}, Id: {row["Id"]}): {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                WriteLog($"❌ General Error updating row ({tableName}, Id: {row["Id"]}): {ex.Message}");
                return false;
            }
        }

        #endregion

        #region Upload Changes (Transaction-Based)

        /// <summary>
        /// 🌟 رفع التغييرات المحلية للسنترال بنظام Transaction آمن.
        /// يتم إرسال ServerChanges فقط للأجهزة المفعّل عليها المزامنة (SyncEnabled = 1) باستثناء نفس الماكينة الحالية.
        /// </summary>
        private async Task UploadLocalChangesAsync()
        {
            var currentCompany = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK).tbl_Company;
            var currentMachine = uow.db.tbl_cashier_machines.Find(uow.MachineId, uow.SysK);

            await Task.Run(() =>
            {
                try
                {
                    string mySysK = currentCompany.SysK.ToString();
                    int myMachineId = currentMachine.Id;

                    DataTable dtChanges = GetDataTableLocal($"SELECT TOP (200) * FROM [Changes] WHERE [SysK] = N'{mySysK}' ORDER BY [No] ASC, [ActionDate] ASC");

                    if (dtChanges == null || dtChanges.Rows.Count == 0)
                    {
                        WriteLog("ℹ️ UploadLocalChanges: No local changes found.");
                        return;
                    }

                    long uploadSize = GetDataTableSizeInBytes(dtChanges);
                    WriteLog($"📤 Uploading {dtChanges.Rows.Count} local changes. Size: {FormatSize(uploadSize)}");

                    // 🌟 جلب الماكينات المفعّل عليها المزامنة (SyncEnabled = 1) مع استبعاد نفس الماكينة الحالية فقط
                    var targetMachines = new List<(int Id, string Name)>();
                    using (SqlConnection centralCon = new SqlConnection(_csK))
                    {
                        string getMachinesSql = @"
                            SELECT Id, Name 
                            FROM [tbl_cashier_machines] 
                            WHERE (IsDeleted = 0 OR IsDeleted IS NULL) 
                              AND [SysK] = @SysK 
                              AND [Id] <> @CurrentMachineId 
                              AND [SyncEnabled] = 1";

                        using (SqlCommand cmdMachines = new SqlCommand(getMachinesSql, centralCon))
                        {
                            cmdMachines.Parameters.AddWithValue("@SysK", mySysK);
                            cmdMachines.Parameters.AddWithValue("@CurrentMachineId", myMachineId);
                            centralCon.Open();
                            using (SqlDataReader reader = cmdMachines.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    targetMachines.Add((
                                        Id: Convert.ToInt32(reader["Id"]),
                                        Name: reader["Name"] != DBNull.Value ? reader["Name"].ToString() : ""
                                    ));
                                }
                            }
                        }
                    }

                    foreach (DataRow changeRow in dtChanges.Rows)
                    {
                        string changeId = changeRow["Id"].ToString();
                        string tableName = changeRow["TableName"].ToString();
                        string actionName = changeRow["ActionName"].ToString();

                        // 🌟 قراءة الراسل الفعلي من صف الـ Change (سواء كان السيرفر أو أي Client مربوط على نفس الداتابيز محلياً)
                        int senderMachineId = myMachineId;
                        if (dtChanges.Columns.Contains("MachineId") && changeRow["MachineId"] != DBNull.Value)
                        {
                            int.TryParse(changeRow["MachineId"].ToString(), out senderMachineId);
                        }

                        bool centralTransactionSuccess = false;

                        try
                        {
                            // 🌟 1. بناء الـ query لجلب الصف من الـ local بالاعتماد على PK1 فقط
                            var queryBuilder = new System.Text.StringBuilder($"SELECT * FROM [{tableName}] WHERE 1=1 ");
                            var parameters = new List<SqlParameter>();

                            if (dtChanges.Columns.Contains("PK1Name") && changeRow["PK1Name"] != DBNull.Value && !string.IsNullOrWhiteSpace(changeRow["PK1Name"].ToString()))
                            {
                                queryBuilder.Append($" AND [{changeRow["PK1Name"]}] = @p1");
                                parameters.Add(new SqlParameter("@p1", changeRow["PK1Value"]));
                            }

                            DataTable dtRowToUpload = new DataTable();
                            using (SqlConnection localCon = new SqlConnection(uow.CS))
                            using (SqlCommand cmd = new SqlCommand(queryBuilder.ToString(), localCon))
                            {
                                if (parameters.Count > 0) cmd.Parameters.AddRange(parameters.ToArray());
                                localCon.Open();
                                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dtRowToUpload); }
                            }

                            if (dtRowToUpload == null || dtRowToUpload.Rows.Count == 0)
                            {
                                WriteLog($"🗑️ Local row not found for ChangeId {changeId} in {tableName}. Removing orphaned Change.");
                                NonQueryLocal($"DELETE FROM [Changes] WHERE [Id] = N'{changeId}'");
                                continue;
                            }

                            DataRow dataRow = dtRowToUpload.Rows[0];

                            // 🌟 فحص إذا كان الصف مرفوع مسبقاً (SyssLd >= LastModifiedDate) ولم يعدل بعد الرفع
                            if ((actionName.Equals("Insert", StringComparison.OrdinalIgnoreCase) || actionName.Equals("Update", StringComparison.OrdinalIgnoreCase)) &&
                                dtRowToUpload.Columns.Contains("SyssLd") && dataRow["SyssLd"] != DBNull.Value &&
                                dtRowToUpload.Columns.Contains("LastModifiedDate") && dataRow["LastModifiedDate"] != DBNull.Value)
                            {
                                DateTime syssLd = Convert.ToDateTime(dataRow["SyssLd"]);
                                DateTime lastMod = Convert.ToDateTime(dataRow["LastModifiedDate"]);

                                if (syssLd >= lastMod)
                                {
                                    NonQueryLocal($"DELETE FROM [Changes] WHERE [Id] = N'{changeId}'");

                                    string cleanLocalScSql = $"DELETE FROM [ServerChanges] WHERE [TableName] = N'{tableName}' AND [ActionName] = N'{actionName}'";
                                    if (!string.IsNullOrEmpty(changeRow["PK1Name"]?.ToString()) && !string.IsNullOrEmpty(changeRow["PK1Value"]?.ToString()))
                                        cleanLocalScSql += $" AND [PK1Name] = N'{changeRow["PK1Name"]}' AND [PK1Value] = N'{changeRow["PK1Value"]}'";

                                    NonQueryLocal(cleanLocalScSql);

                                    WriteLog($"⏭️ ChangeId {changeId} ({tableName}) skipped & deleted locally because SyssLd ({syssLd}) >= LastModifiedDate ({lastMod}).");
                                    continue;
                                }
                            }

                            string rowId = dataRow["Id"].ToString();

                            string pk1Value = changeRow.Table.Columns.Contains("PK1Value") && changeRow["PK1Value"] != DBNull.Value
                                              ? changeRow["PK1Value"].ToString() : "";

                            // 🌟 2. Transaction واحد على الـ Central: رفع الـ change + إدخال ServerChanges للماكينات المستهدفة
                            using (SqlConnection centralCon = new SqlConnection(_csK))
                            {
                                centralCon.Open();
                                using (SqlTransaction centralTran = centralCon.BeginTransaction())
                                {
                                    try
                                    {
                                        bool uploadSuccess = false;

                                        if (actionName.Equals("Insert", StringComparison.OrdinalIgnoreCase))
                                        {
                                            string sql = GenerateInsertScript(tableName, dataRow);
                                            uploadSuccess = TryUploadInsertWithTransaction(tableName, dataRow, sql, pk1Value, centralCon, centralTran);

                                            if (!uploadSuccess)
                                            {
                                                WriteLog($"❌ Change Insert Failed! Table: {tableName}, Id: {rowId}.");
                                            }
                                        }
                                        else if (actionName.Equals("Update", StringComparison.OrdinalIgnoreCase))
                                        {
                                            uploadSuccess = TryUploadUpdateWithTransaction(tableName, dataRow, pk1Value, centralCon, centralTran);
                                        }
                                        else if (actionName.Equals("Delete", StringComparison.OrdinalIgnoreCase))
                                        {
                                            uploadSuccess = TryUploadUpdateWithTransaction(tableName, dataRow, pk1Value, centralCon, centralTran);
                                        }

                                        if (!uploadSuccess)
                                        {
                                            centralTran.Rollback();
                                            WriteLog($"⚠️ Upload failed for ChangeId {changeId}. Transaction rolled back. Will retry next cycle.");
                                            continue;
                                        }

                                        // 🌟 3. إدخال ServerChanges لماكينات الفروع المستهدفة فقط
                                        foreach (var machine in targetMachines)
                                        {
                                            if (machine.Name == "Web-Machine" || machine.Name == "Mobile-Machine") continue;

                                            string insertServerChangeSql = @"
                                                INSERT INTO [ServerChanges] 
                                                ([SysK], [MachineId], [SenderMachineId], [TableName], [Id], [ActionName], [ActionDate], [PK1Name], [PK1Value], [PK2Name], [PK2Value], [PK3Name], [PK3Value]) 
                                                VALUES 
                                                (@SysK, @MachineId, @SenderMachineId, @TableName, @Id, @ActionName, GETDATE(), @PK1Name, @PK1Value, @PK2Name, @PK2Value, @PK3Name, @PK3Value);";

                                            using (SqlCommand cmdInsertChange = new SqlCommand(insertServerChangeSql, centralCon, centralTran))
                                            {
                                                cmdInsertChange.Parameters.AddWithValue("@SysK", mySysK);
                                                cmdInsertChange.Parameters.AddWithValue("@MachineId", machine.Id);
                                                cmdInsertChange.Parameters.AddWithValue("@SenderMachineId", senderMachineId);
                                                cmdInsertChange.Parameters.AddWithValue("@TableName", tableName);
                                                cmdInsertChange.Parameters.AddWithValue("@Id", Guid.NewGuid().ToString());
                                                cmdInsertChange.Parameters.AddWithValue("@ActionName", actionName);

                                                cmdInsertChange.Parameters.AddWithValue("@PK1Name", changeRow["PK1Name"] != DBNull.Value ? changeRow["PK1Name"] : (object)DBNull.Value);
                                                cmdInsertChange.Parameters.AddWithValue("@PK1Value", changeRow["PK1Value"] != DBNull.Value ? changeRow["PK1Value"] : (object)DBNull.Value);
                                                cmdInsertChange.Parameters.AddWithValue("@PK2Name", DBNull.Value);
                                                cmdInsertChange.Parameters.AddWithValue("@PK2Value", DBNull.Value);
                                                cmdInsertChange.Parameters.AddWithValue("@PK3Name", DBNull.Value);
                                                cmdInsertChange.Parameters.AddWithValue("@PK3Value", DBNull.Value);

                                                cmdInsertChange.ExecuteNonQuery();
                                            }
                                        }

                                        // 🌟 4. Commit للـ Transaction كله
                                        centralTran.Commit();
                                        centralTransactionSuccess = true;
                                        WriteLog($"✅ Central Transaction committed (Upload + ServerChanges for {targetMachines.Count(m => m.Name != "Web-Machine" && m.Name != "Mobile-Machine")} machines) | ChangeId: {changeId} | Table: {tableName}");
                                    }
                                    catch (Exception exTran)
                                    {
                                        try
                                        {
                                            centralTran.Rollback();
                                            WriteLog($"🔄 Central Transaction rolled back for ChangeId {changeId} (network/error). Nothing committed.");
                                        }
                                        catch (Exception rollbackEx)
                                        {
                                            WriteLog($"❌ Rollback failed for ChangeId {changeId}: {rollbackEx.Message}");
                                        }
                                        WriteLog($"❌ Central Transaction failed for ChangeId {changeId}: {exTran.Message}");
                                        centralTransactionSuccess = false;
                                    }
                                }
                            }

                            // 🌟 5. حذف الـ Change محلياً بعد نجاح السنترال
                            if (centralTransactionSuccess)
                            {
                                string deleteSqlLocal = $"DELETE FROM [Changes] WHERE [Id] = N'{changeId}'";
                                bool localDeleteSuccess = NonQueryLocal(deleteSqlLocal);

                                if (!localDeleteSuccess)
                                {
                                    WriteLog($"⚠️ Local delete from Changes failed for ChangeId {changeId}. Central already committed. Will retry next cycle (PK violation will be treated as success).");
                                }

                                // 🌟 6. تنظيف أي ServerChanges محلياً لنفس الصف (بالاعتماد على PK1 فقط)
                                string deleteLocalServerChangeSql = $"DELETE FROM [ServerChanges] WHERE [TableName] = N'{tableName}' AND [ActionName] = N'{actionName}'";

                                if (!string.IsNullOrEmpty(changeRow["PK1Name"]?.ToString()) && !string.IsNullOrEmpty(changeRow["PK1Value"]?.ToString()))
                                    deleteLocalServerChangeSql += $" AND [PK1Name] = N'{changeRow["PK1Name"]}' AND [PK1Value] = N'{changeRow["PK1Value"]}'";

                                NonQueryLocal(deleteLocalServerChangeSql);

                                WriteLog($"[SUCCESS] Uploaded to Central & cleared local Changes & ServerChanges: {changeId} | Table: {tableName}");
                            }
                        }
                        catch (Exception ex)
                        {
                            WriteLog($"❌ Error processing ChangeId {changeId} for {tableName}: {ex.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    WriteLog($"❌ UploadLocalChanges Error: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// 🌟 نسخة من TryUploadInsert تعمل داخل Transaction محدد على الـ Central Connection.
        /// </summary>
        private bool TryUploadInsertWithTransaction(string tableName, DataRow row, string sql, string pkValue, SqlConnection conn, SqlTransaction tran, int retryCount = 0)
        {
            if (!string.IsNullOrEmpty(pkValue))
            {
                try
                {
                    string checkSql = $"SELECT COUNT(1) FROM [{tableName}] WHERE [Id] = @Id";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn, tran))
                    {
                        checkCmd.Parameters.AddWithValue("@Id", pkValue);
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (exists > 0)
                        {
                            WriteLog($"ℹ️ [{tableName}] Row already exists in Central (Id/PK1Value: {pkValue}). Treating as success to clear local Changes.");
                            return true;
                        }
                    }
                }
                catch
                {
                }
            }

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    WriteLog($"ℹ️ [{tableName}] PK Violation caught (Id: {pkValue}). Treating as success.");
                    return true;
                }
                WriteLog($"❌ SQL Error uploading row ({tableName}, Id: {row["Id"]}): {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                WriteLog($"❌ General Error uploading row ({tableName}, Id: {row["Id"]}): {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 🌟 نسخة من TryUploadUpdate تعمل داخل Transaction محدد على الـ Central Connection.
        /// </summary>
        private bool TryUploadUpdateWithTransaction(string tableName, DataRow row, string pkValue, SqlConnection conn, SqlTransaction tran, int retryCount = 0)
        {
            try
            {
                string idValue = !string.IsNullOrEmpty(pkValue) ? pkValue : (row.Table.Columns.Contains("Id") ? row["Id"].ToString() : "");
                string sysK = row.Table.Columns.Contains("SysK") ? row["SysK"].ToString() : "";

                DateTime localLastMod = DateTime.MinValue;
                DateTime centralLastMod = DateTime.MinValue;

                try
                {
                    using (SqlConnection localConCheck = new SqlConnection(uow.CS))
                    {
                        string checkLocalDateSql = $"SELECT [LastModifiedDate] FROM [{tableName}] WHERE [Id] = @Id AND [SysK] = @SysK";
                        using (SqlCommand cmdLocalCheck = new SqlCommand(checkLocalDateSql, localConCheck))
                        {
                            cmdLocalCheck.Parameters.AddWithValue("@Id", idValue);
                            cmdLocalCheck.Parameters.AddWithValue("@SysK", sysK);
                            localConCheck.Open();
                            var localResult = cmdLocalCheck.ExecuteScalar();
                            if (localResult != null && localResult != DBNull.Value)
                            {
                                localLastMod = Convert.ToDateTime(localResult);
                            }
                        }
                    }
                }
                catch { }

                string checkDateSql = $"SELECT [LastModifiedDate] FROM [{tableName}] WHERE [Id] = @Id AND [SysK] = @SysK";
                using (SqlCommand cmdCheck = new SqlCommand(checkDateSql, conn, tran))
                {
                    cmdCheck.Parameters.AddWithValue("@Id", idValue);
                    cmdCheck.Parameters.AddWithValue("@SysK", sysK);
                    var centralResult = cmdCheck.ExecuteScalar();

                    if (centralResult != null && centralResult != DBNull.Value)
                    {
                        centralLastMod = Convert.ToDateTime(centralResult);
                    }
                }

                if (localLastMod > centralLastMod)
                {
                    WriteLog($"📤 [{tableName}] Local data is newer (Id: {idValue}). Updating Central...");
                    bool success = ExecuteGenericUpdateWithTransaction(tableName, row, conn, tran);
                    if (!success) WriteLog($"❌ ExecuteGenericUpdate returned false for ({tableName}, Id: {idValue})");
                    return success;
                }
                else
                {
                    WriteLog($"⏭️ [{tableName}] Central data is newer or identical (Id: {idValue}). Skipping Central Update & clearing local Change.");
                    return true;
                }
            }
            catch (SqlException ex)
            {
                WriteLog($"❌ SQL Error updating row ({tableName}, Id: {row["Id"]}): {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                WriteLog($"❌ General Error updating row ({tableName}, Id: {row["Id"]}): {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 🌟 نسخة من ExecuteGenericUpdate تعمل داخل Transaction محدد على الـ Central Connection.
        /// </summary>
        private bool ExecuteGenericUpdateWithTransaction(string tableName, DataRow row, SqlConnection conn, SqlTransaction tran)
        {
            var currentCompany = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK).tbl_Company;

            string id = row["Id"].ToString();
            string sysK = currentCompany.SysK.ToString();
            var columnsAndValues = row.Table.Columns.Cast<DataColumn>()
                .Where(c => c.ColumnName != "Id" && c.ColumnName != "SysK" && c.ColumnName != "SyssLd" && c.DataType != typeof(byte[]))
                .Select(c => $"[{c.ColumnName}] = {FormatValueForSP(row[c], c.DataType)}").ToArray();
            if (columnsAndValues.Length == 0) return false;

            using (SqlCommand cmd = new SqlCommand("Generic_Update_Row", conn, tran))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TableName", tableName);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@SysK", sysK);
                cmd.Parameters.AddWithValue("@ColumnsAndValues", string.Join(", ", columnsAndValues));
                cmd.ExecuteNonQuery();
                return true;
            }
        }

        #endregion

        #region Download (Transaction-Based)

        private int GetTableFkCount(string tableName)
        {
            try
            {
                using (SqlConnection localCon = new SqlConnection(uow.CS))
                {
                    localCon.Open();
                    string query = "SELECT COUNT(*) FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(@t)";
                    using (SqlCommand cmd = new SqlCommand(query, localCon))
                    {
                        cmd.Parameters.AddWithValue("@t", tableName);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch { return 99; }
        }

        /// <summary>
        /// 🌟 تحميل التغييرات من السنترال وتطبيقها محلياً بنظام آمن (idempotent + retry).
        /// </summary>
        private async Task DownloadServerChangesAsync()
        {
            var currentCompany = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK).tbl_Company;
            var currentMachine = uow.db.tbl_cashier_machines.Find(uow.MachineId, uow.SysK);

            await Task.Run(() =>
            {
                long totalDownloadedBytes = 0;
                try
                {
                    string mySysK = currentCompany.SysK.ToString();
                    int myMachineId = currentMachine.Id;

                    string query = @"SELECT TOP (500) * FROM [ServerChanges] 
                                     WHERE [MachineId] = @MachineId 
                                     AND [SysK] = @SysK  
                                     AND [SenderMachineId] <> @MachineId 
                                     ORDER BY [No] ASC, [ActionDate] ASC;";

                    DataTable centralDt = new DataTable();
                    using (SqlConnection centralCon = new SqlConnection(_csK))
                    using (SqlCommand cmd = new SqlCommand(query, centralCon))
                    {
                        cmd.Parameters.AddWithValue("@MachineId", myMachineId);
                        cmd.Parameters.AddWithValue("@SysK", mySysK);
                        centralCon.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(centralDt); }
                    }

                    if (centralDt.Rows.Count == 0)
                    {
                        WriteLog("ℹ️ DownloadServerChanges: No server changes found.");
                        return;
                    }

                    long downloadedSize = GetDataTableSizeInBytes(centralDt);
                    totalDownloadedBytes += downloadedSize;
                    WriteLog($"📥 Found {centralDt.Rows.Count} ServerChanges. Size: {FormatSize(downloadedSize)}");

                    var sortedChanges = centralDt.AsEnumerable()
                        .OrderBy(r => GetTableFkCount(r["TableName"].ToString()))
                        .ThenBy(r => r["No"])
                        .ThenBy(r => r["ActionDate"])
                        .ToList();

                    foreach (DataRow changeRow in sortedChanges)
                    {
                        string changeId = changeRow["Id"].ToString();
                        string tableName = changeRow["TableName"].ToString();
                        string actionName = changeRow["ActionName"].ToString();

                        try
                        {
                            // 🌟 1. جلب الصف من السنترال بالاعتماد على PK1 فقط
                            var queryBuilder = new System.Text.StringBuilder($"SELECT * FROM [{tableName}] WHERE 1=1 ");
                            var parameters = new List<SqlParameter>();

                            if (centralDt.Columns.Contains("PK1Name") && changeRow["PK1Name"] != DBNull.Value && !string.IsNullOrWhiteSpace(changeRow["PK1Name"].ToString()))
                            {
                                queryBuilder.Append($" AND [{changeRow["PK1Name"]}] = @p1");
                                parameters.Add(new SqlParameter("@p1", changeRow["PK1Value"]));
                            }

                            DataTable dtRowToSync = new DataTable();
                            using (SqlConnection centralCon = new SqlConnection(_csK))
                            using (SqlCommand cmd = new SqlCommand(queryBuilder.ToString(), centralCon))
                            {
                                if (parameters.Count > 0) cmd.Parameters.AddRange(parameters.ToArray());
                                centralCon.Open();
                                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dtRowToSync); }
                            }

                            // 🌟 2. تطبيق الـ change على الـ local
                            bool applySuccess = false;

                            if (dtRowToSync.Rows.Count > 0)
                            {
                                if (actionName.Equals("Insert", StringComparison.OrdinalIgnoreCase))
                                {
                                    applySuccess = InsertCentralRowToLocal(tableName, dtRowToSync.Rows[0], 0);
                                }
                                else if (actionName.Equals("Update", StringComparison.OrdinalIgnoreCase))
                                {
                                    applySuccess = UpdateLocalRowFromCentral(tableName, dtRowToSync.Rows[0], dtRowToSync.Rows[0]["Id"].ToString(), mySysK, 0);
                                }
                                else if (actionName.Equals("Delete", StringComparison.OrdinalIgnoreCase))
                                {
                                    applySuccess = UpdateLocalRowFromCentral(tableName, dtRowToSync.Rows[0], dtRowToSync.Rows[0]["Id"].ToString(), mySysK, 0);
                                }
                            }
                            else
                            {
                                WriteLog($"ℹ️ Central row not found for ChangeId {changeId} (already deleted?). Treating as success to clear ServerChange.");
                                applySuccess = true;
                            }

                            if (!applySuccess)
                            {
                                WriteLog($"⚠️ Failed to apply ServerChange {changeId}. Will retry next cycle.");
                                continue;
                            }

                            // 🌟 3. حذف الـ ServerChange من السنترال بعد نجاح التطبيق محلياً
                            bool deleteSuccess = false;
                            try
                            {
                                string deleteChangeSql = "DELETE FROM [ServerChanges] WHERE [Id] = @Id AND [SysK] = @SysK";
                                using (SqlConnection centralCon = new SqlConnection(_csK))
                                using (SqlCommand cmd = new SqlCommand(deleteChangeSql, centralCon))
                                {
                                    cmd.Parameters.AddWithValue("@Id", changeId);
                                    cmd.Parameters.AddWithValue("@SysK", mySysK);
                                    centralCon.Open();
                                    int rowsAffected = cmd.ExecuteNonQuery();
                                    deleteSuccess = (rowsAffected > 0);
                                }
                            }
                            catch (Exception delEx)
                            {
                                WriteLog($"⚠️ Failed to delete ServerChange {changeId} from Central (network error, will retry next cycle). Error: {delEx.Message}");
                            }

                            if (deleteSuccess)
                            {
                                WriteLog($"[SUCCESS] Applied locally & Deleted ServerChange from Central: {changeId} | Table: {tableName}");
                            }
                            else
                            {
                                WriteLog($"⚠️ Applied locally but couldn't delete from Central. Will retry next cycle (apply is idempotent). ChangeId: {changeId}");
                            }
                        }
                        catch (Exception ex)
                        {
                            WriteLog($"❌ Error applying ChangeId {changeId} for {tableName}: {ex.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    WriteLog($"❌ Download ServerChanges Error: {ex.Message}");
                }
            });
        }

        private bool InsertCentralRowToLocal(string tableName, DataRow centralRow, int retryCount = 0)
        {
            bool isIdentity = _identityTables.Contains(tableName);
            string identityCol = GetIdentityColumnName(tableName);

            string sysKVal = centralRow.Table.Columns.Contains("SysK") ? centralRow["SysK"].ToString() : "";
            string idVal = centralRow.Table.Columns.Contains("Id") ? centralRow["Id"].ToString() : "";

            // 🚀 1. فحص مسبق: هل الصف موجود بالفعل في قاعدة البيانات المحلية؟
            try
            {
                using (SqlConnection localConCheck = new SqlConnection(uow.CS))
                {
                    string checkExistsSql = $"SELECT COUNT(1) FROM [{tableName}] WHERE [SysK] = N'{sysKVal}'";
                    if (!isIdentity)
                    {
                        checkExistsSql += $" AND [Id] = N'{idVal}'";
                    }

                    using (SqlCommand cmdCheck = new SqlCommand(checkExistsSql, localConCheck))
                    {
                        localConCheck.Open();
                        int exists = Convert.ToInt32(cmdCheck.ExecuteScalar());

                        if (exists > 0)
                        {
                            WriteLog($"ℹ️ [{tableName}] Row already exists Locally (Id: {idVal}). Treating as success to clear ServerChange.");
                            return true;
                        }
                    }
                }
            }
            catch
            {
            }

            // 🚀 2. تجهيز جملة الإدراج العادية إذا لم يكن الصف موجوداً
            var validCols = centralRow.Table.Columns.Cast<DataColumn>()
                .Where(c => c.DataType != typeof(byte[])
                         && !(isIdentity && c.ColumnName.Equals("Id", StringComparison.OrdinalIgnoreCase))
                         && !(identityCol != null && c.ColumnName.Equals(identityCol, StringComparison.OrdinalIgnoreCase)))
                .ToArray();

            var columns = validCols.Select(c => $"[{c.ColumnName}]").ToArray();
            var values = validCols.Select(c => FormatValueForLocal(centralRow[c], c.DataType)).ToArray();

            string checkSql = $"IF NOT EXISTS (SELECT 1 FROM [{tableName}] WHERE [SysK] = N'{sysKVal}'";
            if (!isIdentity)
            {
                checkSql += $" AND [Id] = N'{idVal}'";
            }
            checkSql += $") BEGIN INSERT INTO [{tableName}] ({string.Join(", ", columns)}) VALUES ({string.Join(", ", values)}); END";

            try
            {
                bool success = NonQueryLocal(checkSql);
                if (!success)
                {
                    WriteLog($"❌ NonQueryLocal returned false for Insert ({tableName}, Id: {idVal})");
                }
                return success;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    WriteLog($"ℹ️ [{tableName}] PK Violation caught locally (Id: {idVal}). Treating as success.");
                    return true;
                }

                if (ex.Number == 547 && retryCount < 3)
                {
                    WriteLog($"[FK VIOLATION] Insert failed for {tableName}. Attempting Auto-Fix... (Attempt {retryCount + 1}/3)");

                    using (SqlConnection localCon = new SqlConnection(uow.CS))
                    {
                        localCon.Open();
                        FkDetails fkDetails = ExtractFkDetailsFromSql(localCon, ex.Message);
                        object missingParentId = ExtractMissingParentIdFromData(centralRow, fkDetails.ChildColumn, fkDetails.ParentTable);

                        if (missingParentId != null)
                        {
                            FetchAndSyncSpecificRecordFromServer(fkDetails.ParentTable, missingParentId);
                            return InsertCentralRowToLocal(tableName, centralRow, retryCount + 1);
                        }
                    }
                    WriteLog($"❌ Failed to resolve FK for {tableName}. Error: {ex.Message}");
                }
                else
                {
                    WriteLog($"❌ SQL Error inserting row locally ({tableName}, Id: {idVal}): {ex.Message}");
                }
                return false;
            }
        }

        private bool UpdateLocalRowFromCentral(string tableName, DataRow centralRow, string idValue, string mySysK, int retryCount = 0)
        {
            DateTime localLastMod = DateTime.MinValue;
            DateTime centralLastMod = DateTime.MinValue;

            bool rowExistsLocally = false;

            try
            {
                using (SqlConnection localConCheck = new SqlConnection(uow.CS))
                {
                    string checkDateSql = $"SELECT [LastModifiedDate] FROM [{tableName}] WHERE [Id] = N'{idValue}' AND [SysK] = N'{mySysK}'";
                    using (SqlCommand cmdCheck = new SqlCommand(checkDateSql, localConCheck))
                    {
                        localConCheck.Open();
                        var localResult = cmdCheck.ExecuteScalar();

                        if (localResult != null && localResult != DBNull.Value)
                        {
                            localLastMod = Convert.ToDateTime(localResult);
                            rowExistsLocally = true;
                        }
                    }
                }
            }
            catch { }

            if (centralRow.Table.Columns.Contains("LastModifiedDate") && centralRow["LastModifiedDate"] != DBNull.Value)
                centralLastMod = Convert.ToDateTime(centralRow["LastModifiedDate"]);

            if (rowExistsLocally && localLastMod > centralLastMod)
            {
                WriteLog($"⏭️ Skipping Update for {tableName} (Id: {idValue}). Local data is newer (Local: {localLastMod} > Central: {centralLastMod}).");
                return true;
            }

            var setClause = centralRow.Table.Columns.Cast<DataColumn>()
                .Where(c => c.ColumnName != "Id" && c.ColumnName != "SysK" && c.ColumnName != "SyssLd" && c.DataType != typeof(byte[]))
                .Select(c => $"[{c.ColumnName}] = {FormatValueForLocal(centralRow[c], c.DataType)}");

            string setStr = string.Join(", ", setClause);
            string sql = $"UPDATE [{tableName}] SET {setStr}, [SyssLd] = GETDATE() WHERE [Id] = N'{idValue}' AND [SysK] = N'{mySysK}'";

            try
            {
                bool success = NonQueryLocal(sql);

                if (success)
                {
                    return true;
                }
                else
                {
                    if (rowExistsLocally)
                    {
                        WriteLog($"ℹ️ [{tableName}] Update skipped (Rows are identical). Treating as success to clear ServerChange.");
                        return true;
                    }

                    WriteLog($"⚠️ Update failed for {tableName} (Id: {idValue}). Row does not exist locally.");
                    return false;
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547 && retryCount < 3)
                {
                    WriteLog($"[FK VIOLATION] Update failed for {tableName}. Attempting Auto-Fix... (Attempt {retryCount + 1}/3)");

                    using (SqlConnection localCon = new SqlConnection(uow.CS))
                    {
                        localCon.Open();
                        FkDetails fkDetails = ExtractFkDetailsFromSql(localCon, ex.Message);
                        object missingParentId = ExtractMissingParentIdFromData(centralRow, fkDetails.ChildColumn, fkDetails.ParentTable);

                        if (missingParentId != null)
                        {
                            FetchAndSyncSpecificRecordFromServer(fkDetails.ParentTable, missingParentId);
                            return UpdateLocalRowFromCentral(tableName, centralRow, idValue, mySysK, retryCount + 1);
                        }
                    }
                    WriteLog($"❌ Failed to resolve FK for {tableName}. Error: {ex.Message}");
                }
                else
                {
                    WriteLog($"❌ SQL Error updating row locally ({tableName}, Id: {idValue}): {ex.Message}");
                }
                return false;
            }
        }

        private void FetchAndSyncSpecificRecordFromServer(string tableName, object parentId)
        {
            var currentCompany = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK).tbl_Company;

            if (parentId == null || string.IsNullOrEmpty(tableName)) return;

            try
            {
                DataTable dtRemote = new DataTable();
                using (var remoteCon = new SqlConnection(_csK))
                {
                    remoteCon.Open();
                    string query = $"SELECT * FROM [{tableName}] WHERE [Id] = @id AND [SysK] = @SysK";
                    using (var cmd = new SqlCommand(query, remoteCon))
                    {
                        cmd.Parameters.AddWithValue("@id", parentId);
                        cmd.Parameters.AddWithValue("@SysK", currentCompany.SysK.ToString());
                        using (var adapter = new SqlDataAdapter(cmd)) { adapter.Fill(dtRemote); }
                    }
                }

                if (dtRemote.Rows.Count > 0)
                {
                    InsertCentralRowToLocal(tableName, dtRemote.Rows[0], 0);
                    WriteLog($"✅ Dependency Resolved: Processed missing record {parentId} for table {tableName}.");
                }
            }
            catch (Exception ex)
            {
                WriteLog($"Failed to fix dependency for table {tableName}: {ex.Message}");
            }
        }

        #endregion

        #region Helpers & FK Extraction

        private static long GetDataTableSizeInBytes(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0) return 0;
            long totalBytes = 0;
            foreach (DataRow row in dt.Rows)
            {
                foreach (DataColumn col in dt.Columns)
                {
                    if (row[col] == DBNull.Value || row[col] == null) continue;
                    if (col.DataType == typeof(byte[])) totalBytes += ((byte[])row[col]).Length;
                    else totalBytes += System.Text.Encoding.UTF8.GetByteCount(row[col].ToString());
                }
            }
            return totalBytes;
        }

        private static string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} Bytes";
            if (bytes < 1024 * 1024) return $"{(bytes / 1024.0):F2} KB";
            return $"{(bytes / (1024.0 * 1024.0)):F2} MB";
        }

        public class FkDetails
        {
            public string ParentTable { get; set; }
            public string ChildColumn { get; set; }
        }

        private static FkDetails ExtractFkDetailsFromSql(SqlConnection localCon, string errorMessage)
        {
            var details = new FkDetails();
            try
            {
                var match = System.Text.RegularExpressions.Regex.Match(errorMessage, @"constraint\s+""([^""]+)""", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    string constraintName = match.Groups[1].Value;
                    string sqlQuery = @"
                        SELECT 
                            OBJECT_NAME(fk.referenced_object_id) AS ParentTableName,
                            col.name AS ChildColumnName
                        FROM sys.foreign_keys fk
                        INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
                        INNER JOIN sys.columns col ON fkc.parent_object_id = col.object_id AND fkc.parent_column_id = col.column_id
                        WHERE fk.name = @constraintName";

                    using (var cmd = new SqlCommand(sqlQuery, localCon))
                    {
                        cmd.Parameters.AddWithValue("@constraintName", constraintName);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                details.ParentTable = reader["ParentTableName"].ToString();
                                details.ChildColumn = reader["ChildColumnName"].ToString();
                                return details;
                            }
                        }
                    }
                }
            }
            catch { }
            return details;
        }

        private static object ExtractMissingParentIdFromData(DataRow row, string childColumnName, string parentTableName)
        {
            if (row == null) return null;

            if (!string.IsNullOrEmpty(childColumnName) && row.Table.Columns.Contains(childColumnName))
            {
                if (row[childColumnName] != DBNull.Value)
                    return row[childColumnName];
            }

            if (!string.IsNullOrEmpty(parentTableName))
            {
                string shortName = parentTableName.Replace("tbl_", "").Replace("tbl", "").TrimEnd('s').ToLower();
                var targetColumn = row.Table.Columns.Cast<DataColumn>()
                    .FirstOrDefault(c => c.ColumnName.ToLower().Contains(shortName) && c.ColumnName.EndsWith("Id", StringComparison.OrdinalIgnoreCase));

                if (targetColumn != null && row[targetColumn.ColumnName] != DBNull.Value)
                {
                    return row[targetColumn.ColumnName];
                }
            }

            return null;
        }

        private static string FormatValueForLocal(object val, Type type)
        {
            if (val == null || val == DBNull.Value) return "NULL";

            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;
            if (underlyingType == typeof(string)) { if (val.ToString() == "") return "''"; return $"N'{val.ToString().Replace("'", "''")}'"; }
            if (underlyingType == typeof(Guid)) { return $"N'{val.ToString().Replace("'", "''")}'"; }

            if (underlyingType == typeof(DateTime))
            {
                DateTime dt;
                if (val is DateTime)
                {
                    dt = (DateTime)val;
                }
                else
                {
                    string[] formats = { "dd/MM/yyyy hh:mm:ss tt", "dd/MM/yyyy h:mm:ss tt", "MM/dd/yyyy hh:mm:ss tt", "MM/dd/yyyy h:mm:ss tt", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-ddTHH:mm:ss" };
                    if (!DateTime.TryParseExact(val.ToString(), formats, new CultureInfo("ar-EG"), DateTimeStyles.None, out dt) &&
                        !DateTime.TryParse(val.ToString(), new CultureInfo("ar-EG"), DateTimeStyles.None, out dt) &&
                        !DateTime.TryParse(val.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                    {
                        return "NULL";
                    }
                }

                if (dt.Year < 1900) return "NULL";
                return $"CONVERT(DATETIME, '{dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}', 121)";
            }

            if (underlyingType == typeof(TimeSpan)) { TimeSpan ts; if (TimeSpan.TryParse(val.ToString(), out ts)) return $"'{ts.ToString(@"hh\:mm\:ss")}'"; return "NULL"; }
            if (underlyingType == typeof(bool)) return Convert.ToBoolean(val) ? "1" : "0";
            if (underlyingType == typeof(decimal) || underlyingType == typeof(double) || underlyingType == typeof(float)) return Convert.ToDecimal(val).ToString(CultureInfo.InvariantCulture);
            if (underlyingType == typeof(int) || underlyingType == typeof(long) || underlyingType == typeof(short)) return Convert.ToInt64(val).ToString(CultureInfo.InvariantCulture);

            return $"N'{val.ToString().Replace("'", "''")}'";
        }

        public static string GenerateInsertScript<T>(T obj, string tableName)
        {
            Type type = typeof(T);
            PropertyInfo[] props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var validProps = props.Where(p => IsSimpleType(p.PropertyType)).ToArray();
            string columns = string.Join(", ", validProps.Select(p => p.Name));
            string values = string.Join(", ", validProps.Select(p => FormatValue(p.GetValue(obj), p.PropertyType)));
            return $"INSERT INTO {tableName} ({columns}) VALUES ({values});";
        }

        private string GenerateInsertScript(string tableName, DataRow row)
        {
            bool isIdentity = _identityTables.Contains(tableName);
            string identityCol = GetIdentityColumnName(tableName);

            var validCols = row.Table.Columns.Cast<DataColumn>()
                .Where(c => c.DataType != typeof(byte[])
                         && !(isIdentity && c.ColumnName.Equals("Id", StringComparison.OrdinalIgnoreCase))
                         && !(identityCol != null && c.ColumnName.Equals(identityCol, StringComparison.OrdinalIgnoreCase)))
                .ToArray();

            var columns = validCols.Select(c => $"[{c.ColumnName}]").ToArray();
            var values = validCols.Select(c => FormatValue(row[c], c.DataType)).ToArray();

            string idVal = row.Table.Columns.Contains("Id") ? row["Id"].ToString() : "";
            string sysKVal = row.Table.Columns.Contains("SysK") ? row["SysK"].ToString() : "";
            string insertPart = $"INSERT INTO [{tableName}] ({string.Join(", ", columns)}) VALUES ({string.Join(", ", values)});";

            string checkExists = $"SELECT 1 FROM [{tableName}] WHERE [SysK] = N'{sysKVal}'";
            if (!isIdentity)
            {
                checkExists += $" AND [Id] = N'{idVal}'";
            }

            return $"IF NOT EXISTS ({checkExists}) BEGIN {insertPart} END";
        }

        private bool ExecuteGenericUpdate(string tableName, DataRow row)
        {
            var currentCompany = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK).tbl_Company;

            string id = row["Id"].ToString();
            string sysK = currentCompany.SysK.ToString();
            var columnsAndValues = row.Table.Columns.Cast<DataColumn>()
                .Where(c => c.ColumnName != "Id" && c.ColumnName != "SysK" && c.ColumnName != "SyssLd" && c.DataType != typeof(byte[]))
                .Select(c => $"[{c.ColumnName}] = {FormatValueForSP(row[c], c.DataType)}").ToArray();
            if (columnsAndValues.Length == 0) return false;

            using (SqlConnection conSP = new SqlConnection(_csK))
            using (SqlCommand cmd = new SqlCommand("Generic_Update_Row", conSP))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TableName", tableName);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@SysK", sysK);
                cmd.Parameters.AddWithValue("@ColumnsAndValues", string.Join(", ", columnsAndValues));
                conSP.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
        }

        private static string FormatValueForSP(object val, Type type)
        {
            if (val == null || val == DBNull.Value) return "NULL";

            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;
            if (underlyingType == typeof(string)) { if (val.ToString() == "") return "''"; return $"N'{val.ToString().Replace("'", "''")}'"; }
            if (underlyingType == typeof(Guid)) { return $"N'{val.ToString().Replace("'", "''")}'"; }

            if (underlyingType == typeof(DateTime))
            {
                DateTime dt;
                if (val is DateTime)
                {
                    dt = (DateTime)val;
                }
                else
                {
                    string[] formats = { "dd/MM/yyyy hh:mm:ss tt", "dd/MM/yyyy h:mm:ss tt", "MM/dd/yyyy hh:mm:ss tt", "MM/dd/yyyy h:mm:ss tt", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-ddTHH:mm:ss" };
                    if (!DateTime.TryParseExact(val.ToString(), formats, new CultureInfo("ar-EG"), DateTimeStyles.None, out dt) &&
                        !DateTime.TryParse(val.ToString(), new CultureInfo("ar-EG"), DateTimeStyles.None, out dt) &&
                        !DateTime.TryParse(val.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                    {
                        return "NULL";
                    }
                }

                if (dt.Year < 1900) return "NULL";
                return $"CONVERT(DATETIME, '{dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}', 121)";
            }

            if (underlyingType == typeof(bool)) return Convert.ToBoolean(val) ? "1" : "0";
            if (underlyingType == typeof(decimal) || underlyingType == typeof(double) || underlyingType == typeof(float)) return Convert.ToDecimal(val).ToString(CultureInfo.InvariantCulture);
            if (underlyingType == typeof(int) || underlyingType == typeof(long) || underlyingType == typeof(short)) return Convert.ToInt64(val).ToString(CultureInfo.InvariantCulture);

            return $"N'{val.ToString().Replace("'", "''")}'";
        }

        private static string FormatValue(object val, Type type)
        {
            if (val == null || val == DBNull.Value) return "NULL";

            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;
            if (underlyingType == typeof(string)) { if (val.ToString() == "") return "''"; return $"N'{val.ToString().Replace("'", "''")}'"; }
            if (underlyingType == typeof(Guid)) { return $"N'{val.ToString().Replace("'", "''")}'"; }

            if (underlyingType == typeof(DateTime))
            {
                DateTime dt;
                if (val is DateTime)
                {
                    dt = (DateTime)val;
                }
                else
                {
                    string[] formats = { "dd/MM/yyyy hh:mm:ss tt", "dd/MM/yyyy h:mm:ss tt", "MM/dd/yyyy hh:mm:ss tt", "MM/dd/yyyy h:mm:ss tt", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-ddTHH:mm:ss" };
                    if (!DateTime.TryParseExact(val.ToString(), formats, new CultureInfo("ar-EG"), DateTimeStyles.None, out dt) &&
                        !DateTime.TryParse(val.ToString(), new CultureInfo("ar-EG"), DateTimeStyles.None, out dt) &&
                        !DateTime.TryParse(val.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                    {
                        return "NULL";
                    }
                }

                if (dt.Year < 1900) return "NULL";
                return $"CONVERT(DATETIME, '{dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}', 121)";
            }

            if (underlyingType == typeof(bool)) return Convert.ToBoolean(val) ? "1" : "0";
            if (underlyingType == typeof(decimal) || underlyingType == typeof(double) || underlyingType == typeof(float)) return Convert.ToDecimal(val).ToString(CultureInfo.InvariantCulture);
            if (underlyingType == typeof(int) || underlyingType == typeof(long) || underlyingType == typeof(short)) return Convert.ToInt64(val).ToString(CultureInfo.InvariantCulture);

            return $"N'{val.ToString().Replace("'", "''")}'";
        }

        private static bool IsSimpleType(Type type)
        {
            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;
            return underlyingType.IsPrimitive || underlyingType.IsEnum || underlyingType == typeof(string) || underlyingType == typeof(decimal) || underlyingType == typeof(DateTime) || underlyingType == typeof(Guid);
        }

        #endregion

        #region Important Function
        public static string getHDDInfo()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_PhysicalMedia"))
                {
                    foreach (ManagementObject drive in searcher.Get())
                    {
                        string serial = drive["SerialNumber"]?.ToString()?.Trim();

                        if (!string.IsNullOrEmpty(serial) && serial.Length >= 5 && !serial.ToLower().Contains("vmware"))
                        {
                            return serial;
                        }
                    }
                }
            }
            catch
            {
            }

            return "";
        }
        public static string GetMotherBoardSerial()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard"))
                {
                    foreach (ManagementObject board in searcher.Get())
                    {
                        string serial = board["SerialNumber"]?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(serial) && serial.Length > 4)
                        {
                            return serial;
                        }
                    }
                }
            }
            catch
            {
            }

            return "";
        }
        public static string getProcessorID()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor"))
                {
                    foreach (ManagementObject proc in searcher.Get())
                    {
                        string id = proc["ProcessorId"]?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(id) && id.Length > 4)
                        {
                            return id;
                        }
                    }
                }
            }
            catch
            {
            }

            return "";
        }
        public static bool CheckForInternetConnection()
        {
            try
            {
                var request = (HttpWebRequest)WebRequest.Create("http://google.com/generate_204");
                request.Timeout = 5000;
                request.Method = "HEAD";

                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        #endregion
    }
}