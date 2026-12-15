using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using OneClickData.Extentions;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity;

namespace OneClickData
{
    public class Functions
    {
        private static Random random = new Random();
        private static byte[] key = { };
        private static byte[] IV = { 0x12, 0x34, 0x56, 0x78, 0x90, 0xab, 0xcd, 0xef };
        private static string CS;
        Entities Db;



        public Functions(string _CS)
        {
            CS = _CS;
            Db = new Entities(CS);
        }
        public Functions(Entities _Db)
        {
            Db = _Db;
        }
        public Functions() { }

        public string formatdecimals(decimal num)
        {
            return string.Format("{0:0.00}", num);
        }
        public string GenerateId(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        public static string Encrypt(string stringToEncrypt)
        {
            try
            {
                string SEncryptionKey = "m-z$$Key";
                key = System.Text.Encoding.UTF8.GetBytes(SEncryptionKey);
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                byte[] inputByteArray = Encoding.UTF8.GetBytes(stringToEncrypt);
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(key, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                return Convert.ToBase64String(ms.ToArray());
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
        public static string Decrypt(string stringToDecrypt)
        {
            string sEncryptionKey = "m-z$$Key";
            byte[] inputByteArray = new byte[stringToDecrypt.Length + 1];
            try
            {
                key = System.Text.Encoding.UTF8.GetBytes(sEncryptionKey);
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                inputByteArray = Convert.FromBase64String(stringToDecrypt);
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(key, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                System.Text.Encoding encoding = System.Text.Encoding.UTF8;
                return encoding.GetString(ms.ToArray());
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
        public static DateTime GetCurrentServerDate()
        {
            DateTime dt = new DateTime();
            dt = DateTime.UtcNow;
            dt = dt.AddHours(2);
            return dt;
        }

        public List<int> getUserPermissions(string userId)
        {
            using (var db = new Entities(CS))
            {
                try
                {
                    return db.UsersPermissions
                        .Where(p =>
                            p.UserId == userId &&
                            p.IsDeleted != true)
                        .Select(x => x.PermissionID)
                        .ToList();
                }
                catch
                {
                    return new List<int>();
                }
            }
        }

        public DataTable GetDataTable(string query, List<SqlParameter> parameters = null)
        {
            var dt = new DataTable();

            using (var connection = new SqlConnection(CS))
            using (var command = new SqlCommand(query, connection))
            {
                command.CommandTimeout = 30;

                // إضافة البراميترز لو موجودة
                if (parameters != null && parameters.Count > 0)
                    command.Parameters.AddRange(parameters.ToArray());

                connection.Open();

                using (var reader = command.ExecuteReader(
                    CommandBehavior.CloseConnection | CommandBehavior.SequentialAccess))
                {
                    dt.Load(reader);
                }
            }

            return dt;
        }
    
        public bool NonQuery(String Query)
        {
            var conn = new SqlConnection(CS);
            SqlCommand cmd = new SqlCommand(Query, conn);
            conn.Open();
            if (cmd.ExecuteNonQuery() > 0)
            {
                conn.Close();
                return true;
            }
            else
            {
                conn.Close();
                return false;
            }
        }
        public void Open()
        {
            var conn = new SqlConnection(CS);
            if (conn.State == ConnectionState.Closed)
                conn.Open();
        }
        public void Close()
        {
            var conn = new SqlConnection(CS);
            if (conn.State == ConnectionState.Open)
                conn.Close();
        }
        public void InsertIntoLog(string TableName, string Form, string Action, string Discription, string NewData, string OldData, string RecordID, string userId, string sessionId, string SysK)
        {
            if (Db == null)
                Db = new Entities(CS);

            tbl_Log log = new tbl_Log();
            log.SysK = SysK;
            log.CreatedDate = DateTime.Now;
            log.CreatedUserId = userId;
            log.Id = Guid.NewGuid().ToString();
            log.TableName = TableName;
            log.Form = Form;
            log.Action = Action;
            log.Discription = Discription;
            log.User_Id = userId;
            log.SessionId = sessionId;
            log.Date = DateTime.Now;
            log.NewData = NewData;
            log.OldData = OldData;
            log.RecordNumber = RecordID;
            Db.tbl_Log.Add(log);
            Db.SaveChanges();
        }

        public decimal GetCustomerDepits(string Id, string SysK)
        {
            string query = @"
        SELECT ISNULL(SUM(value), 0) FROM (
            -- 1. الرصيد الافتتاحي
            SELECT ISNULL(OpenBalance, 0) AS value 
            FROM tbl_clients 
            WHERE Id = @ClientId AND SysK = @SysK

            UNION ALL

            -- 2. متبقي فواتير البيع الآجل (تزيد الدين)
            SELECT ISNULL(Bill_Rest, 0) AS value 
            FROM tbl_SaleBills 
            WHERE ISNULL(is_refund, 0) <> 1 
              AND paymentTypeId = 2 
              AND ISNULL(IsDeleted, 0) <> 1 
              AND Client_Id = @ClientId 
              AND SysK = @SysK

            UNION ALL

            -- 3. متبقي مرتجع البيع الآجل (ينقص الدين)
            SELECT -ISNULL(Bill_Rest, 0) AS value 
            FROM tbl_SaleBills 
            WHERE is_refund = 1 
              AND paymentTypeId = 2 
              AND ISNULL(IsDeleted, 0) <> 1 
              AND Client_Id = @ClientId 
              AND SysK = @SysK

            UNION ALL

            -- 4. المقبوضات من العميل (سداد - ينقص الدين)
            SELECT -ISNULL(RecievedFrom, 0) AS value 
            FROM tbl_client_payments 
            WHERE ISNULL(IsDeleted, 0) <> 1 
              AND Client_Id = @ClientId 
              AND SysK = @SysK

            UNION ALL

            -- 5. المدفوعات للعميل (إرجاع نقدية - تزيد الدين)
            SELECT ISNULL(Paidto, 0) AS value 
            FROM tbl_client_payments 
            WHERE ISNULL(IsDeleted, 0) <> 1 
              AND Client_Id = @ClientId 
              AND SysK = @SysK

            UNION ALL

            -- 6. الخصومات (تنقص الدين)
            SELECT -ISNULL(Value, 0) AS value 
            FROM ClientsDiscounts 
            WHERE ISNULL(IsDeleted, 0) <> 1 
              AND ClientId = @ClientId 
              AND SysK = @SysK
        ) x";

            // تنفيذه باستخدام SqlConnection و SqlCommand بدلاً من ExecuteScalar العادية للـ string
            using (SqlConnection con = new SqlConnection(CS))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ClientId", Id ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@SysK", SysK ?? (object)DBNull.Value);

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    decimal billsBalance = result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0m;

                    return billsBalance.removeZeros();
                }
            }
        }

        public class SessionDetails
        {
            public decimal openBalance { get; set; }
            public decimal InMoney { get; set; }
            public decimal VisaInMoney { get; set; }
            public decimal OutMoney { get; set; }
            public decimal Balance { get; set; }
        }
        public DataTable GetItemsSoldQuantityAdo(string SysK,int? BranchId = null, string SessionId = null, string CategoryId = null, string type = null, DateTime? datefrom = null, DateTime? dateto = null, string search = "", int? menuId = null, DateTime? sessiondate = null, string SalaCaptainId = null)
        {
           string Query = $@"select  No, Barcode, Name, category_name,ProductUnitName, PriceList, Round((totalPBeforeDis/totalQ),2) as avgPrice, totalQ, totalPBeforeDis, DiscountValue, totalP, TotalCost
                             from(SELECT
No,
Barcode,
Name,
category_name,
                             CONVERT(float, PriceList) as PriceList,

                             CONVERT(float, SUM(Quantity * QuantityFromParentForSoldUnit) / MAX(QuantityFromParentForProductUnit)) AS totalQ ,

                             CONVERT(float, SUM(TotalPrice)   ) AS totalP ,
ProductUnitName ,  SUM(DiscountValue) AS DiscountValue ,
CONVERT(float, SUM(TotalPrice + DiscountValue)   ) AS totalPBeforeDis,
CONVERT(float, SUM( TotalCost)) as TotalCost
FROM            ViewSoldItemsCache where  1=1 And SysK = '{SysK}' ";

            if (SessionId != null)
            {
                Query += $" and Session_Id=N'{SessionId}' ";
            }

            if (CategoryId != null)
            {
                Query += $" and Category_Id =N'{CategoryId}' ";
            }

            if (SalaCaptainId != null)
            {
                Query += $" and SalaCaptinId =N'{SalaCaptainId}' ";
            }

            if (menuId != null)
            {
                Query += $" and MenuId = {menuId} ";
            }

            if (datefrom != null)
            {
                Query += " and Date>=N'" + datefrom.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
            }
            if (dateto != null)
            {
                Query += " and Date<N'" + dateto.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";

            }
            if (sessiondate != null)
            {

                Query += $" and StartSession > '{sessiondate.Value.ToString("yyyy-MM-dd")}' and  StartSession < '{sessiondate.Value.AddDays(1).ToString("yyyy-MM-dd")}'";

            }
            if (type != null)
            {
                Query += " and type=N'" + type + "' ";
            }
            if (BranchId != null)
            {
                Query += " and BranchId=" + BranchId + " ";
            }

            if (search.Trim() != "")
                Query += " and Name like N'%" + search + "%' ";

            Query += " GROUP BY No, Barcode, Name, category_name, ProductUnitName, PriceList)x where totalQ<>0  order by totalQ desc";



            return GetDataTable(Query);
        }
        public object ExecuteScaler(String Query)
        {
            using (SqlConnection connection = new SqlConnection(CS))
            {
                using (SqlCommand command = new SqlCommand(Query, connection))
                {
                    connection.Open();
                    var value = command.ExecuteScalar();
                    connection.Close();
                    if (value != System.DBNull.Value && value != null)
                    {
                        return value;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public void InsertStockOpenBalance(int No, string productId, string componentId, string unitId, string storeId, decimal quantity, string UserId, string SysK)
        {
            tbl_stock_open_balance OpenBalance = new tbl_stock_open_balance()
            {
                SysK = SysK,
                Id = Guid.NewGuid().ToString(),
                No = No,
                ComponentId = componentId,
                ProductId = productId,
                Quantity = quantity,
                StoreId = storeId,
                UnitId = unitId,
                CreatedDate = DateTime.Now,
                CreatedUserId = UserId
            };
            Db.tbl_stock_open_balance.Add(OpenBalance);
            Db.SaveChanges();
        }

        public int getMax(string tableName, string columnName, string where = null)
        {
            where = where == null ? "" : $"where {where}";
            string query = $"select max({columnName})  from {tableName} {where}";
            int max = Convert.ToInt32(ExcuteSingleValueQuery(query));
            return max;
        }

        public string ExcuteSingleValueQuery(string query)
        {
            object out_Execute = query.ExecuteScalar(CS);
            if (out_Execute != null)
            {
                decimal val = Convert.ToDecimal(out_Execute);
                return val.ToString();
            }
            else
            {
                return "0";
            }
        }
        public bool IsAdmin(string userId, string sysK)
        {
            if (Db == null)
                Db = new Entities(CS);

            string USerIdEncyripted = Encrypt(userId);
            bool admin = Db.tbl_admin.Any(p => p.IsDeleted != true && p.UserId == USerIdEncyripted && p.SysK == sysK);
            return admin;
        }

        public static string RandomString(int length)
        {
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public decimal GetLastPurchasePriceComponentBeforeDate(string componentId, DateTime date, int? branchId, string sysK)
        {
            try
            {
                var component = Db.tbl_component.FirstOrDefault(p => p.Id == componentId && p.IsDeleted != true && p.SysK == sysK);
                var purchase = component?.tbl_Purchase_Bill_Transactions.Where(p => p.tbl_purchase_bills.Date <= date && p.tbl_purchase_bills.IsDeleted != true).OrderByDescending(p => p.tbl_purchase_bills.Date).ToList();

                if (branchId != null)
                    purchase = purchase.Where(p => p.tbl_purchase_bills.Branch_Id == branchId).ToList();

                if (purchase?.Count > 0)
                {
                    if (purchase.FirstOrDefault().UnitId == component.UnitId)
                    {
                        return purchase.FirstOrDefault().UnitPrice.Value;
                    }
                    else
                    {
                        decimal ParentQuantity = (purchase.FirstOrDefault().Quantity ?? 0) * (purchase.FirstOrDefault().tbl_units.QuantityFromParent ?? 1);
                        decimal parentUnitPrice = (purchase.FirstOrDefault().TotalBeforeDiscont ?? 0) / ParentQuantity;
                        decimal unitPrice = parentUnitPrice * (component.tbl_units.QuantityFromParent ?? 1);
                        return unitPrice;
                    }
                }
                else
                {
                    return Db.tbl_component
                             .Where(p => p.Id == componentId && p.SysK == sysK)
                             .Select(p => p.PurchasePrice ?? 0)
                             .FirstOrDefault();
                }
            }
            catch
            {
                return 0;
            }
        }
        public decimal GetLastPurchasePriceProductBeforeDate(string productId, DateTime date, int? branchId, string sysK)
        {
            try
            {
                var product = Db.tbl_product.FirstOrDefault(p => p.Id == productId && p.SysK == sysK);
                var purchase = product.tbl_Purchase_Bill_Transactions.Where(p => p.tbl_purchase_bills.Date <= date && p.tbl_purchase_bills.IsDeleted != true).OrderByDescending(p => p.tbl_purchase_bills.Date).ToList();

                if (branchId != null)
                    purchase = purchase.Where(p => p.tbl_purchase_bills.Branch_Id == branchId).ToList();

                if (purchase.Count > 0)
                {
                    if (purchase.FirstOrDefault().UnitId == product.UnitId)
                    {
                        return purchase.FirstOrDefault().UnitPrice.Value;
                    }
                    else
                    {
                        decimal ParentQuantity = (purchase.FirstOrDefault().Quantity ?? 0) * (purchase.FirstOrDefault().tbl_units.QuantityFromParent ?? 1);
                        decimal parentUnitPrice = (purchase.FirstOrDefault().TotalBeforeDiscont ?? 0) / ParentQuantity;
                        decimal unitPrice = parentUnitPrice * (product.tbl_units.QuantityFromParent ?? 1);
                        return unitPrice;
                    }
                }
                else
                {
                    return Db.tbl_product.FirstOrDefault(p => p.Id == productId).PurchasePrice ?? 0;
                }
            }
            catch
            {
                return 0;
            }
        }

        public tbl_Inventory_adjustment insertInventoryAdjustment(int No, int ExternalNo, DateTime realDate, string BranchManager, string StoreManager, string StoreId, string Wittness1, string Wittness2, string UserId, string SysK)
        {
            tbl_Inventory_adjustment InvAdjustment = new tbl_Inventory_adjustment()
            {
                Id = Guid.NewGuid().ToString(),
                ExternalNumber = ExternalNo,
                branchManager = BranchManager,
                firstWittness = Wittness1,
                secondWitness = Wittness2,
                realDate = realDate,
                storeManager = StoreManager,
                date = DateTime.Now,
                storeId = StoreId,
                user_id = UserId,
                number = No,
                CreatedDate = DateTime.Now,
                CreatedUserId = UserId,
                IsDeleted = false,
                SysK = SysK
            };
            Db.tbl_Inventory_adjustment.Add(InvAdjustment);
            return InvAdjustment;
        }
        public tbl_inventory_details insertInventoryDetails(string InvId, int No, decimal currentBalance, decimal realBalance, decimal increse, decimal decrese, string productId, string componentId, string UserId, string SysK)
        {
            tbl_inventory_details InvDetails = new tbl_inventory_details()
            {
                Id = Guid.NewGuid().ToString(),
                inventory_Id = InvId,
                row_number = No,
                current_balance = currentBalance,
                real_balance = realBalance,
                increase = increse,
                decrease = decrese,
                ProductId = productId,
                ComponentId = componentId,
                CreatedDate = DateTime.Now,
                CreatedUserId = UserId,
                IsDeleted = false,
                SysK = SysK

            };
            Db.tbl_inventory_details.Add(InvDetails);
            return InvDetails;
        }
        public tbl_stock_permissions_info InsertStockPermissionInfo(string stockPermissionId, string component_Id, string item_id, int No, decimal InQuantity, decimal OutQuantity, string UnitId, string trxId, string UserId, string SysK)
        {
            var CurrentUnit = Db.tbl_units.FirstOrDefault(p => p.Id == UnitId && p.SysK == SysK);
            decimal newInQuant = InQuantity * CurrentUnit.QuantityFromParent.Value;
            decimal newOutQuant = OutQuantity * CurrentUnit.QuantityFromParent.Value;
            var info = new tbl_stock_permissions_info()
            {
                Id = Guid.NewGuid().ToString(),
                component_Id = component_Id,
                ItemId = item_id,
                No = No,
                stock_in = (double)newInQuant,
                stock_out = (double)newOutQuant,
                stock_permission_id = stockPermissionId,
                IsDeleted = false,
                TrxUnitId = UnitId,
                TransactionId = trxId,
                CreatedDate = DateTime.Now,
                CreatedUserId = UserId,
                SysK = SysK
            };
            Db.tbl_stock_permissions_info.Add(info);
            return info;
        }

        public void Backup(string backupPath)
        {
            using (var con = new SqlConnection(CS))
            {
                con.Open();

                string databaseName = con.Database;

                string path = Path.Combine(
                    backupPath,
                    $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.bak");

                string query = $"BACKUP DATABASE [{databaseName}] TO DISK = N'{path}'";

                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public async Task<DataTable> GetDataTableAsync(string query, Dictionary<string, object> parameters = null)
        {
            DataTable dt = new DataTable();

            using (var conn = new SqlConnection(Functions.CS)) // ضع هنا الـ connection string
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand(query, conn))
                {
                    // إضافة الباراميترات لو فيه
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                            cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        dt.Load(reader); // DataTable.Load يقبل DataReader sync، لكن ExecuteReaderAsync هو async
                    }
                }
            }

            return dt;
        }
    }
}
