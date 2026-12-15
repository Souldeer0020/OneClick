using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Threading;
using System.Threading.Tasks;
using System.Reflection;
using System.Globalization;
using System.Linq;
using System.Data;

namespace One_Click.Data.SyncBusiness
{
    public class SyncManager
    {
        private static string _csK= "rRyaw/erLaPCqZaiD6AZzsUU2QJwU5BPT6m1R1Y7xIb3rzu+bdOgzFyvliKB7TekuWczNmudx45J3PVWJmxg47kzf5dxp7wt5Qpir2XzZ2HOuC6yStLn8DNyttJDCQn3X/EwYtFeF5ivXJ+yEw2DJ9emigJUMaYdJub4nP5waD5vWLJtiIXHq43n7P+3V6sLcg3HHipvk1g=";
        private static string currentTable = null; 
            private static string[] tablesHierarchy = new string[]
                             {
                                "Additions",
                                "Deleted_Rows",
                                "DeliveryAreaCosts",
                                "EmailList",
                                "Get",
                                "ItemsMenus",
                                "Logo",
                                "ProductTypes",
                                "Rooms",
                                "SendReports",
                                "tbl_admin",
                                "tbl_CategoriesGroup",
                                "tbl_Company",
                                "tbl_ComponentCategories",
                                "tbl_constraint_types",
                                "tbl_deliverymen",
                                "tbl_expences_sides",
                                "tbl_MoneySafeConstraints",
                                "tbl_permissions",
                                "tbl_SalaCaptain",
                                "tbl_sizes",
                                "tbl_units",
                                "RoomDevices",
                                "tbl_branches",
                                "tbl_component",
                                "DeliveryManSessions",
                                "PermissionGroups",
                                "TablesCategories",
                                "tbl_cashier_machines",
                                "tbl_categories",
                                "tbl_clients",
                                "tbl_employees",
                                "tbl_MoneySafes",
                                "tbl_stores",
                                "tbl_users",
                                "ClientAddresses",
                                "ClientPhones",
                                "Permissions",
                                "tbl_attendance",
                                "tbl_casher_sessions",
                                "tbl_CategoriesGroupItem",
                                "tbl_CategoryPrinter",
                                "tbl_Inventory_adjustment",
                                "tbl_manufactoring",
                                "tbl_products_parents",
                                "tbl_Reservations",
                                "tbl_stock_permissions",
                                "tbl_Tables",
                                "tbl_user_permissions",
                                "tble_stock_transfers",
                                "TempSaleBills",
                                "tbl_box_inout",
                                "tbl_client_payments",
                                "tbl_employee_advences",
                                "tbl_employees_consumptions",
                                "tbl_employees_payments",
                                "tbl_expences",
                                "tbl_manufactoring_produced_components",
                                "tbl_manufactoring_used_components",
                                "tbl_MoneySafeTrxs",
                                "tbl_prizes_punishments",
                                "tbl_product",
                                "tbl_purchase_bills",
                                "tbl_salary",
                                "tbl_SaleBills",
                                "tbl_session_info",
                                "tbl_TablesReservations",
                                "UsersPermissions",
                                "BankChecks",
                                "BankTrxs",
                                "ClientsDiscounts",
                                "ProductAdditions",
                                "tbl_employees_consumption_details",
                                "tbl_inventory_details",
                                "tbl_product_components",
                                "tbl_productsPriceSegment",
                                "tbl_Purchase_Bill_Transactions",
                                "tbl_sale_bill_transactions",
                                "tbl_stock_open_balance",
                                "tbl_stock_permissions_info",
                                "TempTransactions"
                             };

        private static bool _isRunning = false;
        private static CancellationTokenSource _cts;
        private static SqlConnection con;
        private static ImportantFunctions.Functions d = new ImportantFunctions.Functions();
        private static OneClickData.Model.Entities db = new OneClickData.Model.Entities(Program.Con);
        /// <summary>
        /// يبدأ عملية المزامنة في الخلفية بدون التأثير على الواجهة
        /// </summary>
        public static void Start()
        {
            if (_isRunning) return;
            _cts = new CancellationTokenSource();
            Task.Run(() => SyncLoop(_cts.Token)); // يشغلها في الخلفية
            _isRunning = true;
            con = new SqlConnection(ImportantFunctions.Functions.Decrypt(_csK));
            Console.WriteLine("🔄 SyncService started in background.");
        }

        /// <summary>
        /// إيقاف المزامنة تمامًا
        /// </summary>
        public static void Stop()
        {
            try
            {
                _cts?.Cancel();
                _isRunning = false;
                Console.WriteLine("🛑 SyncService stopped.");
            }
            catch { }
        }

        /// <summary>
        /// حلقة المزامنة الدورية
        /// </summary>
        private static async Task SyncLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await SyncNowAsync(); // تنفيذ المزامنة الفعلية
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Sync Error: {ex.Message}");
                }

                // انتظر 30 دقيقة (تقدر تغيرها)
                await Task.Delay(TimeSpan.FromMinutes(3), token);
            }
        }

        /// <summary>
        /// تنفيذ المزامنة الفعلية
        /// </summary>
        /// 
        private static async Task SyncNowAsync()
        {
            Console.WriteLine($"🕒 Sync started at {DateTime.Now}");

            // هنا تحط كود المزامنة الحقيقي
            await Task.Run(() =>
            {
                try
                {
                    string devMode = ConfigurationManager.AppSettings["DevMode"];

                    if (Program.CheckForInternetConnection() == false)
                        goto p;

                    if (Program.IsDeveloper == true && devMode == "0")
                    {
                        return;
                    }

                    if (Program.currentCompany.SysK == null &&Program.DeviceLogoId!=null)
                    {
                        string SysK = "new_"+Guid.NewGuid().ToString();
                        Program.currentCompany.SysK = SysK;
                        Program.currentCompany.SyssLd = DateTime.Now;
                        string sql = GenerateInsertScript(Program.currentCompany, "tbl_Company");
                        if (NonQuery(sql))
                        {
                            d.NonQuery(string.Format("Update tbl_Company set [SysK]='{0}' ,[SyssLd]='{1}'",
                                SysK, Program.currentCompany.SyssLd.Value.ToString("yyyy-MM-dd HH:mm:ss",
                                CultureInfo.InvariantCulture)));
                            Program.currentCompany = db.tbl_Company.FirstOrDefault();
                        
                        }
                    }

                    // الاضافة اولا
                    foreach (var table_name in tablesHierarchy)
                    {
                        currentTable = table_name;
                        var dt = ImportantFunctions.Functions.GetDataTable
                        ($"select * from {table_name} where SyssLd is null");
                        if (dt.Rows.Count > 0)
                        {
                            // تعديل SysK لكل صف قبل الـ loop
                            if (dt.Columns.Contains("SysK"))
                            {
                                foreach (DataRow row in dt.Rows)
                                {
                                    // لو SysK فارغ أو NULL، نولّد قيمة جديدة
                                    if (row["SysK"] == DBNull.Value || string.IsNullOrEmpty(row["SysK"].ToString()))
                                    {
                                        row["SysK"] = Program.currentCompany.SysK.ToString();
                                        row["SyssLd"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                                    }
                                }
                            }
                            foreach (DataRow row in dt.Rows)
                            {
                                string sql = GenerateInsertScript(table_name, row);
                                bool success = NonQuery(sql); // تنفيذ الـ INSERT
                                if (success)
                                {
                                    // تحديث SyssLd و SysK للصف اللي تم إدخاله فقط
                                    d.NonQuery(string.Format(
                                        "UPDATE [{0}] SET [SyssLd] = '{1}', [SysK] = N'{2}' WHERE [Id] = N'{3}'",
                                        table_name,
                                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                                        Program.currentCompany.SysK.ToString(),
                                        row["Id"]
                                    ));
                                }
                            }
                        }
                    }

                    // التعديل ثانيا
                    foreach (var table_name in tablesHierarchy)
                    {
                        currentTable = table_name;
                        var dt = ImportantFunctions.Functions.GetDataTable
                                ($@"SELECT * FROM {table_name} 
                                  WHERE LastModifiedDate IS NOT NULL 
                                  AND SyssLd IS NOT NULL 
                                  AND SyssLd < LastModifiedDate");

                        foreach (DataRow row in dt.Rows)
                        {
                            bool success = ExecuteGenericUpdate(table_name, row); // تنفيذ الـ Update

                            if (success)
                            {
                                d.NonQuery(string.Format(
     "UPDATE [{0}] SET [SyssLd] = '{1}', [SysK] = N'{2}' WHERE [Id] = N'{3}' ",
     table_name,
     DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
     Program.currentCompany.SysK.ToString(),
     row["Id"]));      // أو القيمة القديمة للـ SysK قبل التحديث

                            }
                        }
                    }

                }
                catch(Exception ex) {
                };
                p:;
                Thread.Sleep(2000);
            });

            Console.WriteLine($"✅ Sync finished at {DateTime.Now}");
        }
        public static bool NonQuery(String Query)
        {
            SqlCommand cmd = new SqlCommand(Query, con);
            Open();
            try
            {
                if (cmd.ExecuteNonQuery() > 0)
                {
                    Close();
                    return true;
                }
                else
                {
                    Close();
                    return false;
                }
            }
            catch(Exception ex) { Close(); return false; }
        }
        public static void Open()
        {
            if (con.State == ConnectionState.Closed)
                con.Open();
        }

        public static void Close()
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }

        public static string GenerateInsertScript<T>(T obj, string tableName)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentNullException(nameof(tableName));

            Type type = typeof(T);
            PropertyInfo[] props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // استبعاد الخصائص اللي تمثل علاقات أو كائنات مركبة
            var validProps = props
                .Where(p => IsSimpleType(p.PropertyType))
                .ToArray();

            string columns = string.Join(", ", validProps.Select(p => p.Name));
            string values = string.Join(", ", validProps.Select(p => FormatValue(p.GetValue(obj), p.PropertyType)));

            string script = $"INSERT INTO {tableName} ({columns}) VALUES ({values});";
            return script;
        }
        private static string GenerateInsertScript(string tableName, DataRow row)
        {
            var columns = row.Table.Columns.Cast<DataColumn>()
                .Where(c => c.DataType != typeof(byte[])) // تجاهل byte[] و varbinary
                .Select(c => $"[{c.ColumnName}]")        // إضافة الأقواس تلقائيًا
                .ToArray();

            var values = row.Table.Columns.Cast<DataColumn>()
                .Where(c => c.DataType != typeof(byte[]))
                .Select(c =>
                {
                    var val = row[c];
                    if (val == null || val == DBNull.Value) return "NULL";

                    var type = c.DataType;

                    if (type == typeof(string) || type == typeof(Guid))
                        return $"N'{val.ToString().Replace("'", "''")}'";

                    if (type == typeof(DateTime))
                    {
                        var dt = (DateTime)val;
                        return $"'{dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}'";
                    }

                    if (type == typeof(TimeSpan))
                    {
                        var ts = (TimeSpan)val;
                        return $"'{ts.ToString(@"hh\:mm\:ss")}'"; // تنسيق الوقت فقط
            }

                    if (type == typeof(bool))
                        return (bool)val ? "1" : "0";

                    return Convert.ToString(val, CultureInfo.InvariantCulture);
                }).ToArray();

            string script = $"INSERT INTO [{tableName}] ({string.Join(", ", columns)}) VALUES ({string.Join(", ", values)});";
            return script;
        }
        private static bool ExecuteGenericUpdate(string tableName, DataRow row)
        {
            if (!row.Table.Columns.Contains("Id") || !row.Table.Columns.Contains("SysK"))
                throw new Exception("Row must contain Id and SysK columns.");

            string id = row["Id"].ToString();
            string sysK = Program.currentCompany.SysK.ToString();

            // استثناء أعمدة الـ Id و SysK و SyssLd و varbinary من التحديث
            var columnsAndValues = row.Table.Columns.Cast<DataColumn>()
                .Where(c => c.ColumnName != "Id" && c.ColumnName != "SysK" && c.ColumnName != "SyssLd" && c.DataType != typeof(byte[]))
                .Select(c => $"[{c.ColumnName}] = {FormatValueForSP(row[c], c.DataType)}")
                .ToArray();

            if (columnsAndValues.Length == 0)
                return false;

            string columnsAndValuesStr = string.Join(", ", columnsAndValues);

            using (SqlConnection con = new SqlConnection(ImportantFunctions.Functions.Decrypt(_csK)))
            using (SqlCommand cmd = new SqlCommand("Generic_Update_Row", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TableName", tableName);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@SysK", sysK);
                cmd.Parameters.AddWithValue("@ColumnsAndValues", columnsAndValuesStr);

                con.Open();
                int affected = cmd.ExecuteNonQuery();
                return affected > 0;
            }
        }

        // نسخة FormatValue خاصة بالـ SP تضاعف '
        private static string FormatValueForSP(object val, Type type)
        {
            if (val == null || val == DBNull.Value) return "NULL";

            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;

            if (underlyingType == typeof(string) || underlyingType == typeof(Guid))
                return $"N'{val.ToString().Replace("'", "''")}'"; // << المهم هنا تضاعف ' 

            if (underlyingType == typeof(DateTime))
                return $"'{Convert.ToDateTime(val).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}'";

            if (underlyingType == typeof(TimeSpan))
                return $"'{((TimeSpan)val).ToString(@"hh\:mm\:ss")}'";

            if (underlyingType == typeof(bool))
                return Convert.ToBoolean(val) ? "1" : "0";

            if (underlyingType.IsEnum)
                return Convert.ToInt32(val).ToString();

            if (underlyingType == typeof(decimal) || underlyingType == typeof(double) || underlyingType == typeof(float))
                return Convert.ToDecimal(val).ToString(CultureInfo.InvariantCulture);

            if (underlyingType == typeof(int) || underlyingType == typeof(long) || underlyingType == typeof(short))
                return Convert.ToInt64(val).ToString(CultureInfo.InvariantCulture);

            return $"N'{val.ToString().Replace("'", "''")}'";
        }
        private static string FormatValue(object val, Type type)
        {
            if (val == null || val == DBNull.Value) return "NULL";

            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;

            if (underlyingType == typeof(string) || underlyingType == typeof(Guid))
                return $"N'{val.ToString().Replace("'", "''")}'";

            if (underlyingType == typeof(DateTime))
                return $"'{Convert.ToDateTime(val).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}'";

            if (underlyingType == typeof(TimeSpan))
                return $"'{((TimeSpan)val).ToString(@"hh\:mm\:ss")}'";

            if (underlyingType == typeof(bool))
                return Convert.ToBoolean(val) ? "1" : "0";

            if (underlyingType.IsEnum)
                return Convert.ToInt32(val).ToString();

            if (underlyingType == typeof(decimal) || underlyingType == typeof(double) || underlyingType == typeof(float))
                return Convert.ToDecimal(val).ToString(CultureInfo.InvariantCulture);

            if (underlyingType == typeof(int) || underlyingType == typeof(long) || underlyingType == typeof(short))
                return Convert.ToInt64(val).ToString(CultureInfo.InvariantCulture);

            return $"N'{val.ToString().Replace("'", "''")}'";
        }

        private static bool IsSimpleType(Type type)
        {
            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;

            return underlyingType.IsPrimitive
                || underlyingType.IsEnum
                || underlyingType == typeof(string)
                || underlyingType == typeof(decimal)
                || underlyingType == typeof(DateTime)
                || underlyingType == typeof(Guid);
        }
    }
}
