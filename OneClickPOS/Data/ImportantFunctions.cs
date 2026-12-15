using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickData;
using OneClickData.Extentions;
using OneClickData.Models;
using OneClickPOS.Users;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.Data
{
    public class ImportantFunctions : BaseService
    {
        private static Entities db;
        private static Functions d;
        private static Functions f;
        InventoryBusiness inventoryBusiness;

        public ImportantFunctions(UnitOfWork uow) : base(uow)
        {
            db = new Entities(uow.CS);
            d = new Functions(uow.CS);
            f = new Functions(uow.CS); // أو Program.CS لو فعلاً مقصود
            inventoryBusiness = new InventoryBusiness(uow);

        }
    
       

        private void RoundButton(Button btn, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
        
            btn.Region = new Region(path);
        }

        public int pageRowsCount = 50;
  
        public static Color color = SystemColors.GradientInactiveCaption;
        public static Color foreColor = Color.Black;

        public   decimal GetItemBalanceFromDate(DateTime fromDate, string Id)
        {
           
            var Item = Db.tbl_product.FirstOrDefault(p => p.Id == Id);
            if (Item != null)
            {
                if (Item.StockTypeIndex == 0)
                {
                    decimal OpenBalance = Item.tbl_stock_open_balance.Sum(p => p.Quantity ?? 0);
                    decimal InQuantity = Item.tbl_stock_permissions_info.Where(p => p.tbl_stock_permissions.IsDeleted != true && p.tbl_stock_permissions.date.Value < fromDate && p.IsDeleted != true).ToList().Sum(p => Convert.ToDecimal(p.stock_in)) / (Item.tbl_units.QuantityFromParent.Value);
                    decimal OutQuantity = Item.tbl_stock_permissions_info.Where(p => p.tbl_stock_permissions.IsDeleted != true && p.tbl_stock_permissions.date.Value < fromDate && p.IsDeleted != true).ToList().Sum(p => Convert.ToDecimal(p.stock_out)) / (Item.tbl_units.QuantityFromParent.Value);

                    return OpenBalance + InQuantity - OutQuantity;
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 0;
            }
        }

        // في ملف helper أو في نفس الفورم
        public static void SetupAutoComplete<T>(System.Windows.Forms.ComboBox cmb, List<DropDownVM<T>> data, string displayMember, string valueMember)
        {
            cmb.DisplayMember = displayMember;
            cmb.ValueMember = valueMember;
            cmb.DataSource = data;

            var source = new AutoCompleteStringCollection();
            source.AddRange(data.Select(x => x.Name).ToArray());

            cmb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmb.AutoCompleteCustomSource = source;
            cmb.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

   

        public decimal CalculateItemCost(string ItemId)
        {
            try
            {
                db = new Entities(Uow.CS);

                var Item = db.tbl_product.FirstOrDefault(p => p.Id == ItemId);
                if (Item != null)
                {
                    if (Item.StockTypeIndex == 0)
                    {

                        // نجيب بيانات المشتريات
                        var purchases = db.Database.SqlQuery<PurchaseDto>(@"
                                                                          SELECT 
                                                                              t.No,
                                                                              t.Quantity,
                                                                              ISNULL(u.QuantityFromParent,1) AS QuantityFromParent,
                                                                              t.UnitPrice,
                                                                              t.TotalPrice
                                                                          FROM tbl_Purchase_Bill_Transactions t
                                                                          INNER JOIN tbl_purchase_bills b ON t.Bill_Id = b.Id
                                                                          INNER JOIN tbl_units u ON t.UnitId = u.Id
                                                                          WHERE  (t.IsDeleted <> 1 or t.IsDeleted is null) AND (b.IsDeleted <> 1 or b.IsDeleted is null)   AND t.ItemId = @p0
                                                                          ORDER BY t.No DESC", ItemId).ToList();

                        if (purchases.Count > 0)
                        {
                            var totalQFromParent = purchases.Sum(x => x.Quantity * x.QuantityFromParent);
                            var totalTotalPrice = purchases.Sum(x => x.TotalPrice);

                            if (totalQFromParent == 0) return Item.PurchasePrice ?? 0;

                            var costForParentUnit = totalTotalPrice / totalQFromParent;

                            return Item.tbl_units.QuantityFromParent * costForParentUnit ?? 0;
                        }
                        else
                        {
                            return Item.PurchasePrice ?? 0;
                        }

                    }
                    else if (Item.StockTypeIndex == 1)
                    {
                        var itemComponents = Item.tbl_product_components.Where(p => p.IsDeleted != true).ToList();
                        if (itemComponents.Count > 0)
                        {
                            decimal Cost = 0;
                            foreach (var com in itemComponents)
                            {
                                decimal QFP = (com.Quantity ?? 0) * (com.tbl_units.QuantityFromParent ?? 0);
                                decimal ComponentCostForParentUnit = CalculateComponentCost(com.Component_Id) / (com.tbl_component.tbl_units.QuantityFromParent ?? 0);
                                decimal FinalCost = QFP * ComponentCostForParentUnit;
                                Cost += Math.Round(FinalCost, 2); ;
                            }
                            return Cost;
                        }
                        else
                            return Item.PurchasePrice ?? 0;
                    }
                    else
                    {
                        return 0;
                    }
                }
                return 0;
            }
            catch
            {
                return 0;
            }
        }

        public decimal CalculateComponentCost(string ComponentId)
        {
            if (string.IsNullOrEmpty(ComponentId)) return 0;

            try
            {
                // 1) نجيب بيانات الـ Component
                var component = db.Database.SqlQuery<ComponentDto>(@"
            SELECT TOP 1 
                c.Id,
                ISNULL(c.PurchasePrice, 0) AS PurchasePrice,
                ISNULL(u.QuantityFromParent, 1) AS QuantityFromParent
            FROM tbl_component c
            INNER JOIN tbl_units u ON c.UnitId = u.Id
            WHERE c.Id = @p0", ComponentId).FirstOrDefault();

                if (component == null) return 0;
                
                // 2) نجيب الـ Balance (ممكن يكون Function خارجي زي عندك)
                decimal balance = inventoryBusiness.GetComponentStockInfo(ComponentId).Balance;

                // 3) نجيب الحركات من المشتريات
                var purchases = db.Database.SqlQuery<PurchasesDto>(@"
            SELECT 
                t.No,
                ISNULL(t.Quantity, 0) AS Quantity,
                ISNULL(t.UnitPrice, 0) AS UnitPrice,
                ISNULL(t.TotalPrice, 0) AS TotalPrice,
                ISNULL(u.QuantityFromParent, 1) AS QuantityFromParent,
                b.Date
            FROM tbl_Purchase_Bill_Transactions t
            INNER JOIN tbl_purchase_bills b ON t.Bill_Id = b.Id
            INNER JOIN tbl_units u ON t.UnitId = u.Id
            WHERE (t.IsDeleted <> 1 or t.IsDeleted is null ) AND (b.IsDeleted <> 1 or b.IsDeleted is null ) AND t.Component_Id = @p0
            ORDER BY b.Date DESC", ComponentId).ToList();

                decimal qua = 0;
                decimal total = 0;

                foreach (var trx in purchases)
                {
                    if (balance >= qua)
                    {
                        qua += (trx.Quantity * trx.QuantityFromParent) / component.QuantityFromParent;
                        total += trx.TotalPrice;
                    }
                    else
                    {
                        break;
                    }
                }

                if (qua != 0 && total != 0)
                {
                    return total / qua;
                }
                else
                {
                    return component.PurchasePrice;
                }
            }

            catch (Exception ex)
            {
                return 0;
            }
        }

        public void MoneySafes(ref System.Windows.Forms.ComboBox cmb)
        {
            var safesQuery = Db.tbl_MoneySafes
                .Where(s => s.IsDeleted != true);

            //if (!(Program.CurrentUserPermissions.Contains(239)
            //    || d.IsSuperAdmin(Program.Casher_Id)
            //    || d.IsAdmin(Program.Casher_Id)))
            //{
                // فلترة حسب الفرع لو مفيش صلاحيات
                safesQuery = safesQuery.Where(s => s.BranchId == Program.currentBranch.Id);
            //}

            var safes = safesQuery
                .Join(Db.tbl_branches,
                      s => s.BranchId,
                      b => b.Id,
                      (s, b) => new
                      {
                          s.Id,
                          s.No,
                          DisplayName = s.Name + " - " + b.branch_name

                      })
                .OrderBy(s => s.No)
                .ToList(); // ❌ لا تستخدم ToList<object>()

            cmb.DataSource = safes;
            cmb.ValueMember = "Id";
            cmb.DisplayMember = "DisplayName";

            if (safes.Count == 0)
                cmb.SelectedIndex = -1;
        }


        public static void btnCompanyClick(object sender, EventArgs e)
        {
            string strUrl = "http://zahran4it.com/";
            Process proc = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo(strUrl);
            proc.StartInfo = startInfo;
            proc.Start();
        }

        public static void textBox2_Leave(Object sender, EventArgs e)
        {
            if (sender is TextBox txt)
            {
                if (txt.Text == ".")
                {
                    txt.Text = "0";

                }
            }
            else if (sender is Guna.UI.WinForms.GunaTextBox gtxt)
            {
                if (gtxt.Text == ".")
                {
                    gtxt.Text = "0";

                }
            }
            else if (sender is DevExpress.XtraEditors.TextEdit dxtxt)
            {
                // dxtxt جاهز
                if (dxtxt.Text == ".")
                {
                    dxtxt.Text = "0";

                }
            }
           

        }

        public static class LookUps
        {
            public static string[] DaysInWeek = new string[] { "السبت", "الاحد", "الاثنين", "الثلاثاء", "الاربعاء", "الخميس", "الجمعة" };
            public static string[] DaysInWeekEN = new string[] { "Saturday", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };
            public static string[] DaysInMonth = new string[] {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11",
            "12","13","14","15","16","17","18","19","20","21","22","23","24","25","26","27","28","29","30"/*,"31"*/
            };
        }

        public string getTableName(int No, string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                return name;
            }

            return No.ToString();
        }

        public void zeroTextBoxes(Control Container)
        {
            foreach (var textBoxes in Container.Controls.OfType<TextBox>().ToArray())
            {
                textBoxes.Text = "0";
            }
        }



        public static void setAutoCompleteTextBox(TextBox control, string Column, string TableName, string whereCondition = null, string orderColumn = null)
        {
            try
            {
                string where = whereCondition != null ? $" and {whereCondition }" : "";
                string order = orderColumn != null ? $" order by {orderColumn }" : "";
                string Query = $"Select {Column} from {TableName} where 1=1   {where}  {order} ";
                DataTable dt = GetDataTable(Query);
                var data = new AutoCompleteStringCollection();
                foreach (DataRow item in dt.Rows)
                {
                    if (item[0] != DBNull.Value && !string.IsNullOrWhiteSpace(item[0].ToString()))
                    {
                        data.Add(item[0].ToString());
                    }
                }

                if (control is TextBox)
                {
                    TextBox txtbox = (TextBox)control;
                    txtbox.Invoke(new Action(() =>
                    {
                        txtbox.Multiline = false;
                        txtbox.AutoCompleteCustomSource = data;
                        txtbox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        txtbox.AutoCompleteMode = AutoCompleteMode.Suggest;
                    }));
                }
            }
            catch (Exception ex) { }
        }

        public async Task StartNewSessionAsync()
        {
            if (DevExpress.XtraEditors.XtraMessageBox.Show(
                "هل تريد فتح الصندوق",
                "سؤال",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            while (true)
            {
                bool hasOpenSessions = Uow.db.tbl_casher_sessions.Any(p =>
                    p.Branch_Id == Program.currentBranch.Id &&
                    p.Status == true &&
                    p.CacherMachineId == Program.Machine.Id &&
                    p.SysK == Program.SysK);

                if (!hasOpenSessions)
                {
                    new Casher.FrmOpenBox().ShowDialog();
                    return;
                }

                var result = DevExpress.XtraEditors.XtraMessageBox.Show(
                    "توجد جلسات مفتوحة، هل تريد اغلاقها؟",
                    "انتبه",
                    MessageBoxButtons.YesNo);

                if (result != DialogResult.Yes)
                    return;

                var sessions = Uow.db.tbl_casher_sessions
                    .Where(p =>
                        p.Branch_Id == Program.currentBranch.Id &&
                        p.Status == true &&
                        p.CacherMachineId == Program.Machine.Id &&
                        p.SysK == Program.SysK)
                    .ToList();

                foreach (var session in sessions)
                {
                    var totals = await new SessionBusiness(Uow)
                        .GetSessionTotalAsync(session.Id, Program.SysK);

                    session.Status = false;
                    session.CasherFinalValue = 0;
                    session.DateTo = DateTime.Now;
                    session.FinalBalance = totals.Balance;
                }

                await Uow.db.SaveChangesAsync();

                DevExpress.XtraEditors.XtraMessageBox.Show("تم انهاء الوردية السابقة");
            }
        }

        public  void InsertIntoLog(string TableName, string Form, string Action, string Discription, string NewData, string OldData, string RecordID)
        {
            
            tbl_Log log = new tbl_Log();
            log.Id = GenerateIDByBranch(12);
            log.TableName = TableName;
            log.Form = Form;
            log.Action = Action;
            log.Discription = Discription;
            log.User_Id = Program.Casher_Id;
            log.SessionId = Program.Session_Id;
            log.Date = DateTime.Now;
            log.NewData = NewData;
            log.OldData = OldData;
            log.RecordNumber = RecordID;
            log.SysK = Program.SysK;
            Db.tbl_Log.Add(log);
            Db.SaveChanges();
        }


        public static DataTable GetDataTable(string query, params SqlParameter[] parameters)
        {
            var dt = new DataTable();

            using (var connection = new SqlConnection(Program.CS))
            using (var command = new SqlCommand(query, connection))
            {
                command.CommandTimeout = 1000;

                if (parameters != null && parameters.Length > 0)
                    command.Parameters.AddRange(parameters);

                connection.Open();

                using (var reader = command.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    dt.Load(reader);
                }
            }

            return dt;
        }


        public DataTable GetItemsSoldQuantityAdo(int? BranchId = null, string SessionId = null, string CategoryId = null, string type = null, DateTime? datefrom = null, DateTime? dateto = null, string search = "", int? menuId = null, DateTime? sessiondate = null, string SalaCaptainId = null)
        {
            string Query = @"select  No, Barcode, Name, category_name,ProductUnitName, PriceList, Round((totalPBeforeDis/totalQ),2) as avgPrice, totalQ, totalPBeforeDis, DiscountValue, totalP, TotalCost
                             from(SELECT        No, Barcode, Name, category_name,
                             CONVERT(float, PriceList) as PriceList,
                             CONVERT(float, SUM(Quantity * QuantityFromParentForSoldUnit) /
                             MAX(QuantityFromParentForProductUnit)) AS totalQ ,
                             CONVERT(float, SUM(TotalPrice)   ) AS totalP ,ProductUnitName ,  SUM(DiscountValue) AS DiscountValue , CONVERT(float, SUM(TotalPrice + DiscountValue)   ) AS totalPBeforeDis, CONVERT(float, SUM( TotalCost)) as TotalCost
                             FROM            ViewSoldItemsCache where  1=1 ";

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



        public static string GenerateIDByBranch(int length)
        {
            string Id = "b" + Program.currentBranch.Id.ToString() + "_" + f.GenerateId(length);
            return Id;
        }

        public string formatdecimals(decimal num)
        {
            return String.Format("{0:0.00}", num);
        }


        public List<tbl_units> GetItemUnits(tbl_product item = null, string itemId = null)
        {
            item = item ?? Db.tbl_product.Find(itemId);

            string ITemUnitId = item.UnitId;
            string itemPArentId = item.tbl_units.ParentUnitId;
            if (itemPArentId == null)
            {
                itemPArentId = ITemUnitId;
            }
            var unitsId = Db.tbl_units.Where(p => p.IsDeleted != true && (p.ParentUnitId == itemPArentId || p.Id == itemPArentId)).Select(x => x.Id).ToList().Distinct();
            return Db.tbl_units.ToList().Where(p => p.IsDeleted != true && unitsId.Contains(p.Id)).ToList();
        }

       
        


        private static byte[] key = { };
        private static byte[] IV = { 0x12, 0x34, 0x56, 0x78, 0x90, 0xab, 0xcd, 0xef };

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

        public async Task<decimal> CalculateItemCostAsync(string ItemId)
        {
            try
            {
                var item = await Db.tbl_product
                                   .FirstOrDefaultAsync(p => p.Id == ItemId);

                if (item == null)
                    return 0;

                // ==== StockTypeIndex = 0 ====
                if (item.StockTypeIndex == 0)
                {
                    var purchases = await Db.tbl_Purchase_Bill_Transactions
                                            .Where(t => t.ItemId == ItemId
                                                    && (t.IsDeleted != true || t.IsDeleted == null)
                                                    && (t.tbl_purchase_bills.IsDeleted != true || t.tbl_purchase_bills.IsDeleted == null))
                                            .Select(t => new
                                            {
                                                t.Quantity,
                                                QuantityFromParent = t.tbl_units.QuantityFromParent ?? 1,
                                                t.TotalPrice
                                            })
                                            .ToListAsync();

                    if (!purchases.Any())
                        return item.PurchasePrice ?? 0;

                    var totalQFromParent = purchases.Sum(x => x.Quantity * x.QuantityFromParent);
                    var totalTotalPrice = purchases.Sum(x => x.TotalPrice);

                    if (totalQFromParent == 0)
                        return item.PurchasePrice ?? 0;

                    var costForParentUnit = totalTotalPrice / totalQFromParent;
                    return (item.tbl_units.QuantityFromParent * costForParentUnit) ?? 0;
                }

                // ==== StockTypeIndex = 1 ====
                if (item.StockTypeIndex == 1)
                {
                    var itemComponents = await Db.tbl_product_components
                                                 .Where(c => c.Product_Id == ItemId && c.IsDeleted != true)
                                                 .ToListAsync();

                    if (!itemComponents.Any())
                        return item.PurchasePrice ?? 0;

                    decimal cost = 0;

                    foreach (var com in itemComponents)
                    {
                        decimal qfp = (com.Quantity ?? 0) * (com.tbl_units.QuantityFromParent ?? 0);
                        decimal componentCostPerParentUnit =(await CalculateComponentCostAsync(com.Component_Id)) ?? 1 / (com.tbl_component.tbl_units.QuantityFromParent ?? 1);

                        decimal finalCost = qfp * componentCostPerParentUnit;
                        cost += Math.Round(finalCost, 2);
                    }

                    return cost;
                }

                return 0;
            }
            catch
            {
                return 0;
            }
        }



        class PurchaseDto
        {
            public int No { get; set; }
            public decimal Quantity { get; set; }
            public decimal QuantityFromParent { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal TotalPrice { get; set; }
        }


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
                // تجاهل الخطأ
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
                // تجاهل الأخطاء بصمت أو سجلها إذا لزم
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
                // تجاهل الأخطاء بصمت
            }

            return "";
        }

        public static bool isTrailExPaired()
        {
            string result = Path.GetTempPath();
            var di = new DirectoryInfo(result);

            List<DateTime> dates = new List<DateTime>();

            foreach (var file in di.GetFiles())
            {
                try
                {
                    dates.Add(file.LastWriteTime);
                }
                catch
                {
                    // لو الملف فيه مشكلة في التاريخ، نتجاهله
                }
            }

            DateTime currentDate = dates.Any() ? dates.Max() : DateTime.Now;

            if (currentDate < DateTime.Now)
                currentDate = DateTime.Now;

            var exePath = Path.Combine(Directory.GetCurrentDirectory(), "OneClick.exe");

            DateTime installationDate;
            try
            {
                installationDate = File.Exists(exePath) ? File.GetLastWriteTime(exePath) : DateTime.Now;
            }
            catch
            {
                installationDate = DateTime.Now;
            }

            using (var db = new Entities(Program.CS))
            {
                if (db.tbl_SaleBills.Count() >= 50)
                    return true;
            }

            return false;
        }

        public static deviceInfo decSerial(string key)
        {
            // كائن افتراضي فارغ لنعيده في حال فشل النص لتجنب إغلاق البرنامج
            var fallbackInfo = new deviceInfo { hdd = "", mb = "", processor = "" };

            if (string.IsNullOrWhiteSpace(key))
                return fallbackInfo;

            var cc = key.Split(new[] { "$$$$" }, StringSplitOptions.None);

            // إذا لم يحتوي النص على الأجزاء الثلاثة المشفرة، نخرج بأمان دون Crash
            if (cc.Length < 3)
                return fallbackInfo;

            string hddenc = cc[0].Length > 15 ? cc[0].Substring(15) : "";
            string processorEnc = cc[1].Length > 15 ? cc[1].Substring(15) : "";
            string mbEnc = cc[2].Length > 15 ? cc[2].Substring(15) : "";

            try
            {
                return new deviceInfo
                {
                    hdd = string.IsNullOrEmpty(hddenc) ? "" : Functions.Decrypt(hddenc),
                    mb = string.IsNullOrEmpty(mbEnc) ? "" : Functions.Decrypt(mbEnc),
                    processor = string.IsNullOrEmpty(processorEnc) ? "" : Functions.Decrypt(processorEnc)
                };
            }
            catch
            {
                // في حال فشل فك التشفير لأي سبب (نص تالف مثلاً)
                return fallbackInfo;
            }
        }

        //public static deviceInfo decSerial(string key)
        //{
        //    var cc = (key ?? string.Empty)
        //        .Split(new[] { "$$$$" }, StringSplitOptions.None);

        //    if (cc.Length < 3)
        //        throw new Exception("Invalid key format");

        //    string hddenc = cc[0].Length > 15 ? cc[0].Substring(15) : "";
        //    string processorEnc = cc[1].Length > 15 ? cc[1].Substring(15) : "";
        //    string mbEnc = cc[2].Length > 15 ? cc[2].Substring(15) : "";

        //    return new deviceInfo
        //    {
        //        hdd = string.IsNullOrEmpty(hddenc) ? "" : Functions.Decrypt(hddenc),
        //        mb = string.IsNullOrEmpty(mbEnc) ? "" : Functions.Decrypt(mbEnc),
        //        processor = string.IsNullOrEmpty(processorEnc) ? "" : Functions.Decrypt(processorEnc)
        //    };
        //}

        public class deviceInfo
        {
            public string hdd { get; set; }
            public string processor { get; set; }
            public string mb { get; set; }
        }

        public static bool CheckPermissionById(string PermId)
        {
            if (IsAdmin() == true)
            {
                return true;
            }

            int id = 0;
            if (PermId.Trim() == "" || int.TryParse(PermId, out id) == false)
                return true;
            if (Program.CurrentUserPermissions.Contains(id))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool IsAdmin(string userId = null)
        {
            
            if (userId == null) userId = Program.Casher_Id;
            string USerIdEncyripted = Functions.Encrypt(userId);
            bool admin = db.tbl_admin.Any(p => p.IsDeleted != true && p.UserId == USerIdEncyripted);
            return admin;
        }

        public static bool CheckPermission(object sender, bool showDialog = true, bool showPassword = true)
        {
            Program.Authourized = false;

            if (IsAdmin() == true)
                return true;

            string ButtonPermissionId = null;
            try
            {
                if (sender is int)
                {
                    ButtonPermissionId = sender.ToString();
                }
                else if (sender is Button)
                {
                    ButtonPermissionId = ((Button)sender).AccessibleName ?? "";
                }
                else if (sender is Guna.UI.WinForms.GunaAdvenceButton)
                {
                    ButtonPermissionId = ((Guna.UI.WinForms.GunaAdvenceButton)sender).AccessibleName ?? "";
                }
                else if (sender is Guna.UI.WinForms.GunaAdvenceTileButton)
                {
                    ButtonPermissionId = ((Guna.UI.WinForms.GunaAdvenceTileButton)sender).AccessibleName ?? "";
                }
                else if (sender is TextBox)
                {
                    ButtonPermissionId = ((TextBox)sender).AccessibleName ?? "";
                }
            }
            catch
            {
                ButtonPermissionId = ((TextBox)sender).AccessibleName;
            }

            int id = 0;
            if (string.IsNullOrWhiteSpace(ButtonPermissionId) || !int.TryParse(ButtonPermissionId, out id))
                return true;

            if (Program.CurrentUserPermissions.Contains(id))
            {
                return true;
            }
            else
            {
                if (showDialog)
                    DevExpress.XtraEditors.XtraMessageBox.Show("غير مسموح لك بتنفيذ هذا الامر");

                if (showPassword)
                    new frmCommandAuth().ShowDialog();

                if (Program.Authourized)
                    return true;
                else
                    return false;
            }
        }

        public static byte[] ImageToByteArray(System.Drawing.Image imgIn)
        {
            using (var ms = new MemoryStream())
            {
                try
                {
                    imgIn.Save(ms, imgIn.RawFormat);
                }
                catch { }
                return ms.ToArray();
            }
        }

        public static void UploadImage(PictureBox pB)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.ShowDialog();
            if (string.IsNullOrEmpty(openFileDialog1.FileName))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PleaseSelectFile, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }
            else
            {
                pB.Image = null;
                pB.ImageLocation = null;
                string imagePath = openFileDialog1.FileName;
                pB.ImageLocation = imagePath;
            }

        }

        public static void btnFaceBookClick(object sender, EventArgs e)
        {
            string strUrl = "https://www.facebook.com/Zahran4it";
            Process proc = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo(strUrl);
            proc.StartInfo = startInfo;
            proc.Start();
        }

        public static void btnInstagramClick(object sender, EventArgs e)
        {
            string strUrl = "https://www.instagram.com/zahran.it/";
            Process proc = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo(strUrl);
            proc.StartInfo = startInfo;
            proc.Start();
        }

        public static void btnTwitterClick(object sender, EventArgs e)
        {
            string strUrl = "https://twitter.com/zahran_it";
            Process proc = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo(strUrl);
            proc.StartInfo = startInfo;
            proc.Start();
        }

        public static void textBox1_KeyPress(Object sender, KeyPressEventArgs e)
        {
            // اسمح بالأرقام + backspace + النقطة
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            string text = "";

            if (sender is TextBox txt1)
                text = txt1.Text;

            else if (sender is DevExpress.XtraEditors.TextEdit txt2)
                text = txt2.Text;

            else if (sender is Guna.UI.WinForms.GunaTextBox txt3)
                text = txt3.Text;

            // منع تكرار النقطة
            if (e.KeyChar == '.' && text.Contains("."))
            {
                e.Handled = true;
            }
        }

        public static object ExecuteScaler(String Query)
        {
            using (SqlConnection connection = new SqlConnection(Program.CS))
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

        public static bool CheckValid(Control container)
        {
            foreach (TextBox item in container.Controls.OfType<TextBox>().Where(P => P.CausesValidation == true).ToList())
            {
                if (item.Text.Trim() == "")
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterTheData);
                    return false;
                }
            }

            foreach (DevExpress.XtraEditors.TimeSpanEdit item in container.Controls.OfType<DevExpress.XtraEditors.TimeSpanEdit>().Where(P => P.CausesValidation == true).ToList())
            {
                if (item.TimeSpan == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterTheData);
                    return false;
                }
            }
            return true;
        }
        public static void emptyTextBoxes(Control Container)
        {
            foreach (var textBoxes in Container.Controls.OfType<TextBox>().ToArray())
            {
                textBoxes.Clear();
            }
        }
        public static bool ValidateTexts(Control container, ErrorProvider errorProvider = null)
        {
            bool allValid = true;

            foreach (var box in container.Controls.OfType<TextBox>())
            {
                if (string.IsNullOrWhiteSpace(box.Text))
                {
                    allValid = false;
                    if (errorProvider != null)
                        errorProvider.SetError(box, "ادخل هذا الحقل");
                }
                else
                {
                    if (errorProvider != null)
                        errorProvider.SetError(box, ""); // إزالة الخطأ السابق
                }
            }

            return allValid;
        }

        public static void setDefaultsS(LookUpEdit cmb, string displayMember, string valueMember)
        {
            cmb.Properties.Columns.Clear(); // مهم عشان مايحصلش تعارض

            cmb.Properties.Columns.Add(new LookUpColumnInfo(valueMember) { Visible = false });
            cmb.Properties.Columns.Add(new LookUpColumnInfo(displayMember));

            cmb.Properties.DisplayMember = displayMember;
            cmb.Properties.ValueMember = valueMember;

            cmb.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            cmb.Properties.NullText = Messages.SelectPlaceholder;
            cmb.Properties.ShowHeader = false;
            cmb.Properties.TextEditStyle = TextEditStyles.Standard;

            cmb.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Calibri", 12.75F);
        }

        public static void setDefaults(LookUpEdit cmb)
        {
            if (cmb.Properties.Columns.Count == 0)
            {
                cmb.Properties.Columns.Add(new LookUpColumnInfo("Value") { Visible = false });
                cmb.Properties.Columns.Add(new LookUpColumnInfo("Text"));
                cmb.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
                cmb.Properties.NullText = Messages.SelectPlaceholder;
                cmb.Properties.ShowHeader = false;
                cmb.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Calibri", 12.75F);
                cmb.Properties.TextEditStyle = TextEditStyles.Standard;
            }
        }
        
        public static void MapObjToContainerControls(Object obj, Control container)
        {
            foreach (var txt in container.Controls.OfType<System.Windows.Forms.ComboBox>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                if (txt.DataSource != null)
                {
                    string PropName = txt.Tag.ToString();
                    var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                    if (val == null)
                    {
                        txt.SelectedIndex = 0;
                    }
                    else
                    {
                        txt.SelectedValue = val;
                    }
                }
            }


            foreach (var txt in container.Controls.OfType<TextEdit>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                if (txt is LookUpEdit) { }
                else
                {
                    string PropName = txt.Tag.ToString();
                    var val = obj.GetType().GetProperty(PropName)?.GetValue(obj, null);
                    txt.Text = val == null ? "0" : val.ToString();
                }
            }
            foreach (var cmb in container.Controls.OfType<LookUpEdit>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                if (cmb.Properties.DataSource != null)
                {
                    string PropName = cmb.Tag.ToString();
                    var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                    if (val == null)
                    {
                        cmb.EditValue = null;
                    }
                    else
                    {
                        cmb.EditValue = val;


                    }
                }
            }
            foreach (var txt in container.Controls.OfType<NumericUpDown>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                string PropName = txt.Tag.ToString();
                var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                txt.Value = val == null ? 0 : Decimal.Parse(val.ToString());
            }

            foreach (var txt in container.Controls.OfType<TextBox>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                string PropName = txt.Tag.ToString();
                var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                txt.Text = val == null ? "" : val.ToString();
            }

            foreach (var txt in container.Controls.OfType<DateTimePicker>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                string PropName = txt.Tag.ToString();
                var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                txt.Value = val == null ? DateTime.Now : Convert.ToDateTime(val);
            }

            foreach (var txt in container.Controls.OfType<TimeEdit>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                string PropName = txt.Tag.ToString();
                var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                if (val != null)
                {
                    TimeSpan time = (TimeSpan)val;
                    var date = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, time.Hours, time.Minutes, time.Seconds);
                    txt.Time = date;
                }
            }

            foreach (var tp in container.Controls.OfType<TimeEdit>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                string PropName = tp.Tag.ToString();
                var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                tp.Text = val == null ? "" : val.ToString();
            }

            foreach (var txt in container.Controls.OfType<RichTextBox>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                string PropName = txt.Tag.ToString();
                var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                txt.Text = val == null ? "" : val.ToString();
            }

            foreach (var dtp in container.Controls.OfType<DateTimePicker>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                string PropName = dtp.Tag.ToString();
                var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                dtp.Value = val == null ? DateTime.Now : Convert.ToDateTime(val);
            }

            foreach (var cb in container.Controls.OfType<CheckEdit>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                if (cb.Tag != null)
                {
                    if (cb.Tag.ToString() == "")
                        continue;
                    string PropName = cb.Tag.ToString();
                    var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                    cb.Checked = Convert.ToBoolean(val);
                }
            }

            foreach (var cb in container.Controls.OfType<CheckBox>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                if (cb.Tag != null)
                {
                    if (cb.Tag.ToString() == "")
                        continue;
                    string PropName = cb.Tag.ToString();
                    var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                    cb.Checked = Convert.ToBoolean(val);
                }
            }

            foreach (var cb in container.Controls.OfType<CheckButton>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                if (cb.Tag != null)
                {
                    if (cb.Tag.ToString() == "")
                        continue;
                    string PropName = cb.Tag.ToString();
                    var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                    cb.Checked = Convert.ToBoolean(val);
                }
            }

            foreach (var gb in container.Controls.OfType<GroupBox>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                if (gb.Tag != null)
                {
                    if (gb.Tag.ToString() == "")
                        continue;
                    string PropName = gb.Tag.ToString();
                    var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                    if (val != null)
                    {
                        foreach (var rdb in gb.Controls.OfType<RadioButton>())
                        {
                            if (rdb.AccessibleName == val.ToString())
                            {
                                rdb.Checked = true;
                                break;
                            }
                        }


                    }
                }
            }

            foreach (var gb in container.Controls.OfType<TabControl>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                if (gb.Tag != null)
                {
                    if (gb.Tag.ToString() == "")
                        continue;
                    foreach (var txt in gb.Controls.OfType<NumericUpDown>().Where(p => p.Tag != null && p.Tag != (object)""))
                    {
                        string PropName = txt.Tag.ToString();
                        var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                        txt.Value = val == null ? 0 : Decimal.Parse(val.ToString());
                    }
                    foreach (var cb in gb.Controls.OfType<CheckBox>().Where(p => p.Tag != null && p.Tag != (object)""))
                    {
                        if (cb.Tag != null)
                        {
                            if (cb.Tag.ToString() == "")
                                continue;
                            string PropName = cb.Tag.ToString();
                            var val = obj.GetType().GetProperty(PropName).GetValue(obj, null);
                            cb.Checked = Convert.ToBoolean(val);
                        }
                    }
                }
            }

            foreach (var rdb in container.Controls.OfType<RadioButton>().Where(p => p.Tag != null && p.Tag != (object)""))
            {
                if (rdb.Tag != null)
                {
                    if (rdb.Tag.ToString() == "")
                        continue;
                    string PropName = rdb.Tag.ToString();
                    var val = obj.GetType().GetProperty(PropName)?.GetValue(obj, null);
                    rdb.Checked = Convert.ToBoolean(val);
                }
            }
        }
        public static string SaveImage(Image img, string Location)
        {
            try
            {
                string imagePath = System.IO.Directory.GetCurrentDirectory() + "/Images/";
                if (!Directory.Exists(imagePath))
                {
                    Directory.CreateDirectory(imagePath);
                }

                string imageType = Location.Split('.')[1];
                string imageName = Guid.NewGuid().ToString();
                string NewPath = imagePath + imageName + "." + imageType;
                img.Save(NewPath);


                return imageName + "." + imageType;
            }
            catch
            {
                return "";
            }
        }

        public async Task<info> GetItemStockInfoAsync(string Id, string StoreId = null, DateTime? beforeDate = null)
        {
            try
            {
                if (string.IsNullOrEmpty(Id))
                    return new info { Balance = 0, OpenBalance = 0, StockIn = 0, StockOut = 0 };

                // 1) جلب الصنف
                var item = await Db.tbl_product
                                   .Include(p => p.tbl_units)
                                   .FirstOrDefaultAsync(p => p.Id == Id && p.SysK == SysK);

                if (item == null || item.StockTypeIndex != 0)
                    return new info { Balance = 0, OpenBalance = 0, StockIn = 0, StockOut = 0 };

                var unitQuantity = (decimal)(item.tbl_units?.QuantityFromParent ?? 1);

                // 2) Open Balance
                var openBalanceQuery = Db.tbl_stock_open_balance
                                         .Where(p => p.ProductId == Id && (p.IsDeleted != true || p.IsDeleted == null) && p.SysK == SysK);

                if (!string.IsNullOrEmpty(StoreId))
                    openBalanceQuery = openBalanceQuery.Where(p => p.StoreId == StoreId);

                var openBalance = await openBalanceQuery.SumAsync(p => (decimal?)p.Quantity) ?? 0;

                // 3) Stock In
                var stockInQuery = Db.tbl_stock_permissions_info
                                     .Where(p => p.ItemId == Id
                                             && (p.IsDeleted != true || p.IsDeleted == null)
                                             && (p.tbl_stock_permissions.IsDeleted != true || p.tbl_stock_permissions.IsDeleted == null)
                                             && p.SysK == SysK
                                             && p.tbl_stock_permissions.SysK == SysK);

                if (!string.IsNullOrEmpty(StoreId))
                    stockInQuery = stockInQuery.Where(p => p.tbl_stock_permissions.store_id == StoreId);

                if (beforeDate.HasValue)
                    stockInQuery = stockInQuery.Where(p => p.tbl_stock_permissions.date <= beforeDate.Value);

                var inQuantity = (decimal)((await stockInQuery.SumAsync(p => p.stock_in)) ?? 0);

                // 4) Stock Out
                var stockOutQuery = Db.tbl_stock_permissions_info
                                      .Where(p => p.ItemId == Id
                                              && (p.IsDeleted != true || p.IsDeleted == null)
                                              && (p.tbl_stock_permissions.IsDeleted != true || p.tbl_stock_permissions.IsDeleted == null)
                                              && p.SysK == SysK
                                              && p.tbl_stock_permissions.SysK == SysK);

                if (!string.IsNullOrEmpty(StoreId))
                    stockOutQuery = stockOutQuery.Where(p => p.tbl_stock_permissions.store_id == StoreId);

                if (beforeDate.HasValue)
                    stockOutQuery = stockOutQuery.Where(p => p.tbl_stock_permissions.date <= beforeDate.Value);

                var outQuantity = (decimal)((await stockOutQuery.SumAsync(p => p.stock_out)) ?? 0);

                // 5) الحساب النهائي
                return new info
                {
                    OpenBalance = openBalance,
                    Balance = openBalance + ((inQuantity - outQuantity) / unitQuantity),
                    StockIn = inQuantity / unitQuantity,
                    StockOut = outQuantity / unitQuantity
                };
            }
            catch(Exception ex) { return new info { Balance = 0, OpenBalance = 0, StockIn = 0, StockOut = 0 }; }
        }

        public class weightBarcode
        {
            public string ItemBarcode { get; set; }
            public Nullable<decimal> TotalValue { get; set; }
            public Nullable<decimal> Quantity { get; set; }
        }

        public weightBarcode CheckIfBarcodeWeightBarcode(string barcode)
        {
            var machine = Db.tbl_cashier_machines.FirstOrDefault(p => p.Id == Program.Machine.Id);
            if (barcode.Length == 13 && barcode.StartsWith(machine?.WeighBalanceStartCode ?? "99"))
            {
                string bar = barcode.Substring(2);
                string itemCode = bar.Substring(0, 5);
                decimal? price = null;
                decimal? weight = null;
                if (machine.WeightBarcodeUsingTotal == true || machine.WeightBarcodeUsingTotal == null)
                {
                    string PriceString = bar.Substring(5, 5);
                    price = decimal.Parse(PriceString.Substring(0, 3)) + decimal.Parse("0." + PriceString.Substring(3, 2));
                }
                else
                {
                    string WeightString = bar.Substring(5, 5);

                    weight = decimal.Parse(WeightString.Substring(0, 2)) + decimal.Parse("0." + WeightString.Substring(2, 3));

                }
                return new weightBarcode { ItemBarcode = itemCode, Quantity = weight, TotalValue = price };
            }
            else { return null; }
        }


        public decimal GetCustomerDepits(string Id)
        {
            string query = $@"declare @ClientId nvarchar(50) = N'{Id}'
                            select sum(value) from (
                            select OpenBalance As value from tbl_clients where Id = @ClientId
                            union All
                            select RestPaid As value from tbl_SaleBills where is_refund <>1 and  FinalValue > CashPaid  and IsDeleted <>1 and Client_Id = @ClientId
                            union All
                            select -RestPaid As value from tbl_SaleBills where is_refund = 1 and IsDeleted <>1 and Client_Id = @ClientId
                            union All
                            select -RecievedFrom As value from tbl_client_payments where IsDeleted <>1 and Client_Id = @ClientId
	                    	union All
                            select Paidto As value from tbl_client_payments where IsDeleted <>1 and Client_Id = @ClientId
                            union All
                            select -Value As value from ClientsDiscounts where IsDeleted <>1 and ClientId = @ClientId
                            )x";
            decimal billsBalance = Convert.ToDecimal(query.ExecuteScalar(Program.CS));


            var customer = Db.tbl_clients.FirstOrDefault(p => p.Id == Id);
            decimal openBalance = customer.OpenBalance ?? 0;
           
            decimal DepitsValue = billsBalance.removeZeros();
            return DepitsValue;
        }
        
        public decimal GetSupplierCredits(string Id)
        {
            string query = $@"declare @ClientId nvarchar(50) = N'{Id}'
                            select sum(value) from(
                            select OpenBalance as value from tbl_clients where Id = @ClientId
                            union All
                            select Rest as value from tbl_purchase_bills where Is_Refund <>1 and (IsDeleted <>1 or IsDeleted is null) and Client_Id = @ClientId
                            union All
                            select -Rest as value from tbl_purchase_bills where Is_Refund = 1 and (IsDeleted <>1 or IsDeleted is null) and Client_Id = @ClientId
                            union All
                            select -Paidto as value from tbl_client_payments where (IsDeleted <>1 or IsDeleted is null) and Client_Id = @ClientId
                            union All
                            select RecievedFrom as value from tbl_client_payments where (IsDeleted <>1 or IsDeleted is null) and Client_Id = @ClientId
                            union All
                            select -Value as value from VendorsDiscounts where (IsDeleted <> 1 or IsDeleted is null) and VendorId = @ClientId
                            )x"; 
            decimal billsBalance = Convert.ToDecimal(query.ExecuteScalar(Program.CS));


            var customer = Uow.db.tbl_clients.FirstOrDefault(p => p.Id == Id);
            decimal openBalance = customer.OpenBalance ?? 0;
            decimal DepitsValue = billsBalance.removeZeros();
            return DepitsValue;
        }

        public class info
        {
            public decimal Balance { get; set; }
            public decimal StockIn { get; set; }
            public decimal StockOut { get; set; }
            public decimal OpenBalance { get; set; }
        }

        public async Task<info> GetComponentStockInfoAsync(string Id, string StoreId = null, DateTime? beforeDate = null)
        {
            if (string.IsNullOrEmpty(Id))
                return new info { Balance = 0, StockIn = 0, StockOut = 0, OpenBalance = 0 };

            // 1) نجيب بيانات الـ Component ووحدة القياس
            var component = await Db.tbl_component
                                    .Where(c => c.Id == Id)
                                    .Select(c => new
                                    {
                                        c.Id,
                                        QuantityFromParent = c.tbl_units.QuantityFromParent ?? 1
                                    })
                                    .FirstOrDefaultAsync();

            if (component == null)
                return new info { Balance = 0, StockIn = 0, StockOut = 0, OpenBalance = 0 };

            // 2) Open Balance
            var openBalanceQuery = Db.tbl_stock_open_balance
                                     .Where(s => s.ComponentId == Id && (s.IsDeleted != true || s.IsDeleted == null));

            if (!string.IsNullOrEmpty(StoreId))
                openBalanceQuery = openBalanceQuery.Where(s => s.StoreId == StoreId);

            var openBalance = await openBalanceQuery.SumAsync(s => (decimal?)s.Quantity) ?? 0;

            // 3) Stock In
            var stockInQuery = Db.tbl_stock_permissions_info
                                 .Where(spi => spi.component_Id == Id && (spi.IsDeleted != true || spi.IsDeleted == null)
                                           && (spi.tbl_stock_permissions.IsDeleted != true || spi.tbl_stock_permissions.IsDeleted == null));

            if (!string.IsNullOrEmpty(StoreId))
                stockInQuery = stockInQuery.Where(spi => spi.tbl_stock_permissions.store_id == StoreId);

            if (beforeDate.HasValue)
                stockInQuery = stockInQuery.Where(spi => spi.tbl_stock_permissions.date <= beforeDate.Value);

            var inQuantity = await stockInQuery
    .Select(spi => spi.stock_in)
    .DefaultIfEmpty(0)
    .SumAsync();

            // 4) Stock Out
            var stockOutQuery = Db.tbl_stock_permissions_info
                                  .Where(spi => spi.component_Id == Id && (spi.IsDeleted != true || spi.IsDeleted == null)
                                            && (spi.tbl_stock_permissions.IsDeleted != true || spi.tbl_stock_permissions.IsDeleted == null));

            if (!string.IsNullOrEmpty(StoreId))
                stockOutQuery = stockOutQuery.Where(spi => spi.tbl_stock_permissions.store_id == StoreId);

            if (beforeDate.HasValue)
                stockOutQuery = stockOutQuery.Where(spi => spi.tbl_stock_permissions.date <= beforeDate.Value);

            var outQuantity = await stockOutQuery
    .Select(spi => spi.stock_out)
    .DefaultIfEmpty(0)
    .SumAsync();
            
            decimal inQty = Convert.ToDecimal(inQuantity ?? 0);
            decimal outQty = Convert.ToDecimal(outQuantity ?? 0);
            decimal factor = component.QuantityFromParent;

            // 5) الحساب النهائي
            return new info
            {
                OpenBalance = openBalance,
                Balance = openBalance + ((inQty - outQty) / factor),
                StockIn = inQty / factor,
                StockOut = outQty / factor
            };
        }



        class ComponentsDto
        {
            public string Id { get; set; }
            public decimal QuantityFromParent { get; set; }
        }


        public async Task<decimal?> CalculateComponentCostAsync(string ComponentId)
        {
            if (string.IsNullOrEmpty(ComponentId))
                return 0;

            try
            {
                // 1) نجيب بيانات الـ Component
                var component = await Db.tbl_component
                                        .Where(c => c.Id == ComponentId)
                                        .Select(c => new
                                        {
                                            c.Id,
                                            PurchasePrice = c.PurchasePrice ?? 0,
                                            QuantityFromParent = c.tbl_units.QuantityFromParent ?? 1
                                        })
                                        .FirstOrDefaultAsync();

                if (component == null)
                    return 0;

                // 2) نجيب الـ Balance
                decimal balance = (await GetComponentStockInfoAsync(ComponentId)).Balance;


                // 3) نجيب الحركات من المشتريات
                var purchases = await Db.tbl_Purchase_Bill_Transactions
                                        .Where(t => t.Component_Id == ComponentId
                                                   && (t.IsDeleted != true || t.IsDeleted == null)
                                                   && (t.tbl_purchase_bills.IsDeleted != true || t.tbl_purchase_bills.IsDeleted == null))
                                        .Select(t => new
                                        {
                                            t.Quantity,
                                            t.UnitPrice,
                                            t.TotalPrice,
                                            QuantityFromParent = t.tbl_units.QuantityFromParent ?? 1,
                                            BillDate = t.tbl_purchase_bills.Date
                                        })
                                        .OrderByDescending(t => t.BillDate)
                                        .ToListAsync();

                decimal? qua = 0;
                decimal? total = 0;

                foreach (var trx in purchases)
                {
                    if (balance >= qua)
                    {
                        qua += (trx.Quantity * trx.QuantityFromParent) / component.QuantityFromParent;
                        total += trx.TotalPrice;
                    }
                    else
                    {
                        break;
                    }
                }

                if (qua != 0 && total != 0)
                    return total / qua;

                return component.PurchasePrice;
            }
            catch
            {
                return 0;
            }
        }



        class ComponentDto
        {
            public string Id { get; set; }
            public decimal PurchasePrice { get; set; }
            public decimal QuantityFromParent { get; set; }
        }

        class PurchasesDto
        {
            public int No { get; set; }
            public decimal Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal TotalPrice { get; set; }
            public decimal QuantityFromParent { get; set; }
            public DateTime Date { get; set; }
        }

        public List<ComponentSoldWithQuantity> GetComponentsSoldQuantity(int? BranchId = null,string SessionId = null, DateTime? datefrom = null,DateTime? dateto = null, string search = "")
        {
            var stockQuery = Db.tbl_stock_permissions_info
                .Where(p => p.component_Id != null
                            && p.tbl_stock_permissions.IsDeleted != true
                            && p.IsDeleted != true
                            && (p.tbl_stock_permissions.ConstraintTypeId == 1
                                || p.tbl_stock_permissions.ConstraintTypeId == 2
                                || p.tbl_stock_permissions.ConstraintTypeId == 3
                                || p.tbl_stock_permissions.ConstraintTypeId == 4));

            var saleQuery = Db.tbl_sale_bill_transactions
                .Where(p => p.IsDeleted != true
                            && p.ComponentId != null
                            && p.tbl_SaleBills.IsDeleted != true);

            var purchaseQuery = Db.tbl_Purchase_Bill_Transactions
                .Where(p => p.Component_Id != null
                            && p.tbl_purchase_bills.IsDeleted != true);

            // ===== Filters =====

            if (!string.IsNullOrEmpty(SessionId))
            {
                stockQuery = stockQuery.Where(p => p.tbl_stock_permissions.SessionId == SessionId);
                saleQuery = saleQuery.Where(p => p.tbl_SaleBills.Session_Id == SessionId);
                purchaseQuery = purchaseQuery.Where(p => p.tbl_purchase_bills.Session_Id == SessionId);
            }

            if (datefrom.HasValue)
            {
                stockQuery = stockQuery.Where(p => p.tbl_stock_permissions.date >= datefrom);
                saleQuery = saleQuery.Where(p => p.tbl_SaleBills.Date >= datefrom);
                purchaseQuery = purchaseQuery.Where(p => p.tbl_purchase_bills.Date >= datefrom);
            }

            if (dateto.HasValue)
            {
                stockQuery = stockQuery.Where(p => p.tbl_stock_permissions.date <= dateto);
                saleQuery = saleQuery.Where(p => p.tbl_SaleBills.Date <= dateto);
                purchaseQuery = purchaseQuery.Where(p => p.tbl_purchase_bills.Date <= dateto);
            }

            if (BranchId.HasValue)
            {
                stockQuery = stockQuery.Where(p => p.tbl_stock_permissions.branch_id == BranchId);
                saleQuery = saleQuery.Where(p => p.tbl_SaleBills.BranchId == BranchId);
                purchaseQuery = purchaseQuery.Where(p => p.tbl_purchase_bills.Branch_Id == BranchId);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                stockQuery = stockQuery.Where(p => p.tbl_component.Name.Contains(search));
            }

            // ===== تجميع المخزون =====
            var stockData = stockQuery
                .GroupBy(p => p.component_Id)
                .Select(g => new
                {
                    ComponentId = g.Key,
                    ComponentName = g.Select(x => x.tbl_component.Name).FirstOrDefault(),
                    Unit = g.Select(x => x.tbl_component.tbl_units).FirstOrDefault(),
                    InQty = g.Sum(x => (decimal?)x.stock_in) ?? 0,
                    OutQty = g.Sum(x => (decimal?)x.stock_out) ?? 0
                })
                .ToList();

            // ===== تجميع المبيعات مرة واحدة =====
            var saleTotals = saleQuery
                .GroupBy(p => p.ComponentId)
                .Select(g => new
                {
                    ComponentId = g.Key,
                    Total = g.Sum(x => (decimal?)x.TotalCost) ?? 0
                })
                .ToDictionary(x => x.ComponentId, x => x.Total);

            // ===== تجميع المشتريات مرة واحدة =====
            var purchaseTotals = purchaseQuery
                .GroupBy(p => p.Component_Id)
                .Select(g => new
                {
                    ComponentId = g.Key,
                    Total = g.Sum(x => (decimal?)x.TotalPrice) ?? 0
                })
                .ToDictionary(x => x.ComponentId, x => x.Total);

            // ===== الدمج النهائي =====
            var result = stockData.Select(x => new ComponentSoldWithQuantity
            {
                ComponentId = x.ComponentId,
                ComponentName = x.ComponentName,
                Unit = x.Unit,
                CategoryId = "0",
                CategoryName = "خامة",
                InQuantity = x.InQty,
                OutQuantity = x.OutQty,
                BalanceQuantity = x.InQty - x.OutQty,
                InTotal = purchaseTotals.ContainsKey(x.ComponentId) ? purchaseTotals[x.ComponentId] : 0,
                OutTotal = saleTotals.ContainsKey(x.ComponentId) ? saleTotals[x.ComponentId] : 0
            }).ToList();

            return result;
        }

        public class ComponentSoldWithQuantity
        {
            public string ComponentId { get; set; }
            public string ComponentName { get; set; }
            public string CategoryId { get; set; }
            public string CategoryName { get; set; }
            public decimal InQuantity { get; set; }
            public decimal InTotal { get; set; }
            public decimal OutQuantity { get; set; }
            public decimal OutTotal { get; set; }
            public decimal BalanceQuantity { get; set; }
            public tbl_units Unit { get; set; }
        }

        public void FillCmbEdit(
            DevExpress.XtraEditors.ComboBoxEdit cmb,
            string displayMemberColumn,
            string valueMemberColumn,
            string tableName,
            string whereCondition = null,
            string orderColumn = null)
        {
            if (cmb == null) return;

            string query = $"SELECT {valueMemberColumn}, {displayMemberColumn} FROM {tableName}";

            if (!string.IsNullOrWhiteSpace(whereCondition))
                query += $" WHERE {whereCondition}";

            if (!string.IsNullOrWhiteSpace(orderColumn))
                query += $" ORDER BY {orderColumn}";

            DataTable dt = ExecuteQuery(query);

            cmb.Properties.BeginUpdate();
            try
            {
                cmb.Properties.Items.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    object val = row[valueMemberColumn];
                    string text = row[displayMemberColumn]?.ToString();

                    // إضافة الكائن المخصص
                    cmb.Properties.Items.Add(new ComboItem(text, val));
                }
            }
            finally
            {
                cmb.Properties.EndUpdate();
            }
        }

        private DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(Uow.CS))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public DataTable GetComponentsPurchaseQuantityAdo(
     int? BranchId = null,
     string SessionId = null,
     string CategoryId = null,
     DateTime? datefrom = null,
     DateTime? dateto = null,
     string search = "",
     DateTime? sessiondate = null)
        {
            var sql = @"
    SELECT *, ROUND((totalP / totalQ), 2) AS avgPrice
    FROM (
        SELECT
            No,
            Barcode,
            Name,
            CategoryName,
            CONVERT(float, PurchasePrice) AS PurchasePrice,
            CONVERT(float,
                SUM(Quantity * QuantityFromParentForPurchaseUnit) /
                MAX(QuantityFromParentForProductUnit)
            ) AS totalQ,
            CONVERT(float, SUM(TotalPrice)) AS totalP,
            ProductUnitName,
            SUM(DiscountValue) AS DiscountValue
        FROM View_PurchasedComponets
        WHERE (IsDeletedComponentsBills <> 1 OR IsDeletedComponentsBills IS NULL)
    ";

            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(SessionId))
            {
                sql += " AND Session_Id = @SessionId";
                parameters.Add(new SqlParameter("@SessionId", SessionId));
            }

            if (!string.IsNullOrEmpty(CategoryId))
            {
                sql += " AND CategoryId = @CategoryId";
                parameters.Add(new SqlParameter("@CategoryId", CategoryId));
            }

            if (datefrom.HasValue)
            {
                sql += " AND Date >= @DateFrom";
                parameters.Add(new SqlParameter("@DateFrom", datefrom.Value));
            }

            if (dateto.HasValue)
            {
                sql += " AND Date < @DateTo";
                parameters.Add(new SqlParameter("@DateTo", dateto.Value));
            }

            if (sessiondate.HasValue)
            {
                sql += " AND StartSession >= @SessionStart AND StartSession < @SessionEnd";
                parameters.Add(new SqlParameter("@SessionStart", sessiondate.Value.Date));
                parameters.Add(new SqlParameter("@SessionEnd", sessiondate.Value.Date.AddDays(1)));
            }

            if (BranchId.HasValue)
            {
                sql += " AND BranchId = @BranchId";
                parameters.Add(new SqlParameter("@BranchId", BranchId.Value));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += " AND Name LIKE @Search";
                parameters.Add(new SqlParameter("@Search", "%" + search.Trim() + "%"));
            }

            sql += @"
        GROUP BY No, Barcode, Name, CategoryName,
                 ProductUnitName, PurchasePrice
    ) x
    WHERE totalQ <> 0
    ORDER BY totalQ DESC";

            return GetDataTable(sql, parameters.ToArray());
        }


        public DataTable GetItemsPurchaseQuantityAdo(int? BranchId = null, string SessionId = null, string CategoryId = null, DateTime? datefrom = null, DateTime? dateto = null, string search = "",int? menuId = null, DateTime? sessiondate = null)
        {
            var sb = new StringBuilder();

            sb.Append(@"
        SELECT *, ROUND((totalP/totalQ),2) AS avgPrice
        FROM (
            SELECT 
                No, 
                Barcode, 
                Name, 
                category_name,
                CONVERT(float, PurchasePrice) AS PurchasePrice,
                CONVERT(float, SUM(Quantity * QuantityFromParentForPurchaseUnit) /
                        MAX(QuantityFromParentForProductUnit)) AS totalQ,
                CONVERT(float, SUM(TotalPrice)) AS totalP,
                ProductUnitName,
                SUM(DiscountValue) AS DiscountValue
            FROM View_PurchaseItems
            WHERE (DeletedPurchaseBills <> 1 OR DeletedPurchaseBills IS NULL)
    ");

            // فلترة حسب السيشن
            if (!string.IsNullOrEmpty(SessionId))
                sb.Append($" AND Session_Id = N'{SessionId}' ");

            // فلترة حسب الكاتيجوري
            if (!string.IsNullOrEmpty(CategoryId))
                sb.Append($" AND Category_Id = N'{CategoryId}' ");

            // فلترة حسب المينيو
            if (menuId != null)
                sb.Append($" AND MenuId = {menuId} ");

            // فلترة حسب التاريخ
            if (datefrom != null)
                sb.Append($" AND Date >= N'{datefrom.Value:yyyy-MM-dd HH:mm:ss}' ");
            if (dateto != null)
                sb.Append($" AND Date < N'{dateto.Value:yyyy-MM-dd HH:mm:ss}' ");

            // فلترة حسب تاريخ السيشن
            if (sessiondate != null)
                sb.Append($" AND StartSession > '{sessiondate.Value:yyyy-MM-dd}' AND StartSession < '{sessiondate.Value.AddDays(1):yyyy-MM-dd}' ");

            // فلترة حسب الفرع
            if (BranchId != null)
                sb.Append($" AND BranchId = {BranchId} ");

            // فلترة حسب البحث
            if (!string.IsNullOrWhiteSpace(search))
                sb.Append($" AND Name LIKE N'%{search}%' ");

            sb.Append(@"
            GROUP BY No, Barcode, Name, category_name, ProductUnitName, PurchasePrice
        ) x
        WHERE totalQ <> 0
        ORDER BY totalQ DESC
    ");

            return GetDataTable(sb.ToString());
        }

        public decimal GetLastPurchasePriceForComponentBeforeDate(string componentId, DateTime date, int? branchId)
        {
            try
            {
                var component = Db.tbl_component.FirstOrDefault(p => p.Id == componentId);
                if (component == null)
                    return 0;

                // جلب الفواتير قبل التاريخ وترتيبها تنازلياً حسب التاريخ
                var purchasesQuery = component.tbl_Purchase_Bill_Transactions
                    .Where(p => p.tbl_purchase_bills.Date <= date && p.tbl_purchase_bills.IsDeleted != true);

                if (branchId != null)
                    purchasesQuery = purchasesQuery.Where(p => p.tbl_purchase_bills.Branch_Id == branchId);

                var lastPurchase = purchasesQuery
                    .OrderByDescending(p => p.tbl_purchase_bills.Date)
                    .FirstOrDefault();

                if (lastPurchase != null)
                {
                    // إذا وحدة الفاتورة هي نفس وحدة الصنف
                    if (lastPurchase.UnitId == component.UnitId)
                    {
                        return lastPurchase.UnitPrice ?? 0;
                    }
                    else
                    {
                        // تحويل السعر لوحدة الصنف الأساسية
                        decimal parentQuantity = (lastPurchase.Quantity ?? 0) * (lastPurchase.tbl_units?.QuantityFromParent ?? 1);
                        if (parentQuantity == 0)
                            return 0;

                        decimal parentUnitPrice = (lastPurchase.TotalBeforeDiscont ?? 0) / parentQuantity;
                        decimal unitPrice = parentUnitPrice * (component.tbl_units?.QuantityFromParent ?? 1);
                        return unitPrice;
                    }
                }
                else
                {
                    // إذا لا توجد مشتريات سابقة نرجع سعر الشراء الأساسي
                    return component.PurchasePrice ?? 0;
                }
            }
            catch
            {
                return 0;
            }
        }

        public decimal GetLastPurchasePriceForProductBeforeDate(string productId, DateTime date, int? branchId)
        {
            try
            {
                var product = Db.tbl_product.FirstOrDefault(p => p.Id == productId);
                if (product == null)
                    return 0;

                // جلب المشتريات قبل التاريخ وترتيبها تنازلياً حسب التاريخ
                var purchasesQuery = product.tbl_Purchase_Bill_Transactions
                    .Where(p => p.tbl_purchase_bills.Date <= date && p.tbl_purchase_bills.IsDeleted != true);

                if (branchId != null)
                    purchasesQuery = purchasesQuery.Where(p => p.tbl_purchase_bills.Branch_Id == branchId);

                var lastPurchase = purchasesQuery
                    .OrderByDescending(p => p.tbl_purchase_bills.Date)
                    .FirstOrDefault();

                if (lastPurchase != null)
                {
                    // إذا وحدة الفاتورة هي نفس وحدة المنتج
                    if (lastPurchase.UnitId == product.UnitId)
                    {
                        return lastPurchase.UnitPrice ?? 0;
                    }
                    else
                    {
                        // تحويل السعر لوحدة المنتج الأساسية
                        decimal parentQuantity = (lastPurchase.Quantity ?? 0) * (lastPurchase.tbl_units?.QuantityFromParent ?? 1);
                        if (parentQuantity == 0)
                            return 0;

                        decimal parentUnitPrice = (lastPurchase.TotalBeforeDiscont ?? 0) / parentQuantity;
                        decimal unitPrice = parentUnitPrice * (product.tbl_units?.QuantityFromParent ?? 1);
                        return unitPrice;
                    }
                }
                else
                {
                    // إذا لا توجد مشتريات سابقة نرجع سعر الشراء الأساسي
                    return product.PurchasePrice ?? 0;
                }
            }
            catch
            {
                return 0;
            }


        }

        // 1. دالة جلب نوع الصنف (خدمة، عادي، مركب)
        public int GetStockTypeIndex(string productId ,string Sysk)
        {
            try
            {
                using (var connection = new SqlConnection(Program.CS))
                using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(StockTypeIndex, 0) FROM tbl_product WHERE Id = @Id AND IsDeleted = 0", connection))
                {
                    cmd.Parameters.AddWithValue("@Id", productId);
                    if (connection.State == ConnectionState.Closed) connection.Open();
                    object res = cmd.ExecuteScalar();
                    return res != null ? Convert.ToInt32(res) : 0;
                }
            }
            catch { return 0; }
        }

        // 2. دالة جلب مكونات الصنف من جدول المكونات
        public DataTable GetProductComponents(string productId, string Sysk)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var connection = new SqlConnection(Program.CS))
                using (SqlCommand cmd = new SqlCommand("SELECT Component_Id, Quantity FROM tbl_product_components WHERE Product_Id = @ProductId AND (IsDeleted = 0 or IsDeleted is null)", connection))
                {
                    cmd.Parameters.AddWithValue("@ProductId", productId);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            catch { }
            return dt;
        }

        // 3. دالة جلب اسم الخامة من جدول الخامات عند حدوث عجز
        public string GetComponentName(string componentId, string Sysk)
        {
            try
            {
                using (var connection = new SqlConnection(Program.CS))
                using (SqlCommand cmd = new SqlCommand("SELECT Name FROM tbl_component WHERE Id = @Id AND (IsDeleted = 0 or IsDeleted is null)", connection))
                {
                    cmd.Parameters.AddWithValue("@Id", componentId);
                    if (connection.State == ConnectionState.Closed) connection.Open();
                    object res = cmd.ExecuteScalar();
                    return res != null ? res.ToString() : "";
                }
            }
            catch { return ""; }
        }

        public void startNewSession(int branchId, int machineId)
        {
            if (DevExpress.XtraEditors.XtraMessageBox.Show("هل تريد فتح الصندوق", "سؤال", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                p:
                if (db.tbl_casher_sessions.Any(p => p.Branch_Id == branchId && p.Status == true && p.CacherMachineId == machineId) == false)
                {
                    new Casher.FrmOpenBox().ShowDialog();
                }
                else
                {
                    if (DevExpress.XtraEditors.XtraMessageBox.Show("توجد جلسات مفتوحة تاكد من اغلاق الصناديق لباقي المستخدمين .. ولاغلاق الصناديق لباقي المستخدمين اضغط نعم ", "انتبه", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        var Sessions = db.tbl_casher_sessions.Where(p => p.Branch_Id == branchId && p.Status == true && p.CacherMachineId == machineId);
                        foreach (var item in Sessions.ToList())
                        {
                            var Se = db.tbl_casher_sessions.FirstOrDefault(P => P.Id == item.Id);
                            Se.Status = false;
                            Se.CasherFinalValue = 0;
                            Se.DateTo = DateTime.Now;
                            Se.FinalBalance = getSessionTotal(Se.Id).Balance;
                            db.SaveChanges();
                        }

                        DevExpress.XtraEditors.XtraMessageBox.Show("تم انهاء الوردية السابقة");
                        goto p;
                    }
                }
            }
        }

        public SessionDetails getSessionTotal(string SessionId)
        {
            decimal InMoney = 0;
            //decimal InboxTotals = db.tbl_box_inout.Where(p => p.Is_In == true && p.IsDeleted != true && p.Session_Id == SessionId).ToList().Sum(p => p.Value);
            decimal InboxTotals = db.Database.SqlQuery<decimal>(@"
    SELECT 
        ISNULL(SUM(Value), 0) 
    FROM tbl_box_inout 
    WHERE Is_In = 1 
      AND ISNULL(IsDeleted, 0) <> 1 
      AND Session_Id = @p0",
    SessionId
).FirstOrDefault();

            //decimal OpenBalance = db.tbl_casher_sessions.SingleOrDefault(p => p.Id == SessionId).PreBalance ?? 0;
            decimal OpenBalance = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(PreBalance, 0)
    FROM tbl_casher_sessions
    WHERE Id = @p0",
    SessionId
).FirstOrDefault();

            //decimal SaleBillTotals = db.tbl_SaleBills.Where(p => p.is_refund != true /*&&p.Is_Cash==true*/ && p.CashPaid > 0 && p.IsDone == true).Where(p => p.IsDeleted != true && p.Session_Id == SessionId).ToList().Sum(p => p.CashPaid) ?? 0;
            decimal SaleBillTotals = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(SUM(CashPaid), 0)
    FROM tbl_SaleBills
    WHERE (is_refund <> 1 OR is_refund IS NULL)
      AND CashPaid > 0
      AND IsDone = 1
      AND (IsDeleted <> 1 OR IsDeleted IS NULL)
      AND Session_Id = @p0",
    SessionId
).FirstOrDefault();

            //decimal SaleBillVisaTotals = db.tbl_SaleBills.Where(p => p.is_refund != true && p.VisaPaid > 0 && p.IsDone == true).Where(p => p.IsDeleted != true && p.Session_Id == SessionId).ToList().Sum(p => p.VisaPaid) ?? 0;
            decimal SaleBillVisaTotals = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(SUM(VisaPaid), 0)
    FROM tbl_SaleBills
    WHERE (is_refund <> 1 OR is_refund IS NULL)
      AND VisaPaid > 0
      AND IsDone = 1
      AND (IsDeleted <> 1 OR IsDeleted IS NULL)
      AND Session_Id = @p0",
    SessionId
).FirstOrDefault();

            //decimal PurchaseRefundBillTotals = db.tbl_purchase_bills.Where(p => p.Is_Refund == true).Where(p => p.IsDeleted != true && p.Session_Id == SessionId).ToList().Sum(p => p.Paid) ?? 0;
            decimal PurchaseRefundBillTotals = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(SUM(Paid), 0)
    FROM tbl_purchase_bills
    WHERE Is_Refund = 1
      AND (IsDeleted <> 1 OR IsDeleted IS NULL)
      AND Session_Id = @p0",
    SessionId
).FirstOrDefault();

            //decimal InPayments = db.tbl_client_payments.Where(p => p.Session_Id == SessionId && p.IsDeleted != true).ToList().Sum(p => p.RecievedFrom);
            decimal InPayments = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(SUM(RecievedFrom), 0)
    FROM tbl_client_payments
    WHERE Session_Id = @p0
      AND (IsDeleted <> 1 OR IsDeleted IS NULL)",
    SessionId
).FirstOrDefault();

            //decimal EmployeesPayments = db.tbl_employees_payments.Where(p => p.SessionId == SessionId && p.IsDeleted != true).ToList().Sum(p => p.Value) ?? 0;
            decimal EmployeesPayments = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(SUM(Value), 0)
    FROM tbl_employees_payments
    WHERE SessionId = @p0
      AND (IsDeleted <> 1 OR IsDeleted IS NULL)",
    SessionId
).FirstOrDefault();


            InMoney = InboxTotals + SaleBillTotals + PurchaseRefundBillTotals + InPayments + EmployeesPayments;

            decimal OutMoney = 0;
            //decimal SaleRefundBillTotals = db.tbl_SaleBills.Where(p=>p.is_refund== true && p.IsDone == true).Where(p =>p.IsDeleted !=true && p.Session_Id == SessionId).ToList().Sum(p => p.CashPaid)??0;
            decimal SaleRefundBillTotals = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(SUM(CashPaid), 0)
    FROM tbl_SaleBills
    WHERE is_refund = 1
      AND IsDone = 1
      AND (IsDeleted <> 1 OR IsDeleted IS NULL)
      AND Session_Id = @p0",
    SessionId
).FirstOrDefault();

            //decimal PurchaseBillTotals = db.tbl_purchase_bills.Where(p=>p.Is_Refund!= true).Where(p =>p.IsDeleted !=true && p.Session_Id == SessionId).ToList().Sum(p => p.Paid)??0;
            decimal PurchaseBillTotals = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(SUM(Paid), 0)
    FROM tbl_purchase_bills
    WHERE (Is_Refund <> 1 OR Is_Refund IS NULL)
      AND (IsDeleted <> 1 OR IsDeleted IS NULL)
      AND Session_Id = @p0",
    SessionId
).FirstOrDefault();

            //decimal OutboxTotals = db.tbl_box_inout.Where(p=>p.Is_In==false && p.IsDeleted != true && p.Session_Id==SessionId).ToList().Sum(p => p.Value) ;
            decimal OutboxTotals = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(SUM(Value), 0)
    FROM tbl_box_inout
    WHERE Is_In = 0 
      AND (IsDeleted <> 1 OR IsDeleted IS NULL)
      AND Session_Id = @p0",
    SessionId
).FirstOrDefault();

            //decimal OutPayments = db.tbl_client_payments.Where(p => p.Session_Id == SessionId && p.IsDeleted != true).ToList().Sum(p => p.Paidto);
            decimal OutPayments = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(SUM(Paidto), 0)
    FROM tbl_client_payments
    WHERE (IsDeleted <> 1 OR IsDeleted IS NULL)
      AND Session_Id = @p0",
    SessionId
).FirstOrDefault();

            //decimal ExpencesTotals = db.tbl_expences.Where(p =>p.IsDeleted !=true && p.Session_Id == SessionId).ToList().Sum(p => p.Value);
            decimal ExpencesTotals = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(SUM(Value), 0)
    FROM tbl_expences
    WHERE (IsDeleted <> 1 OR IsDeleted IS NULL)
      AND Session_Id = @p0",
    SessionId
).FirstOrDefault();

            //decimal EmployeeAdvance = db.tbl_employee_advences.Where(p => p.IsDeleted != true && p.SessionId == SessionId).ToList().Sum(p => p.Value) ?? 0;
            decimal EmployeeAdvance = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(SUM(Value), 0)
    FROM tbl_employee_advences
    WHERE (IsDeleted <> 1 OR IsDeleted IS NULL)
      AND SessionId = @p0",
    SessionId
).FirstOrDefault();

            //decimal EmployeePrizes = db.tbl_prizes_punishments.Where(p => p.IsDeleted != true && p.SessionId == SessionId).ToList().Sum(p => p.Value) ?? 0;
            //decimal EmployeeSalaries = db.tbl_salary.Where(p => p.SessionId == SessionId).ToList().Sum(p => p.ReceveValue) ?? 0;
            decimal EmployeeSalaries = db.Database.SqlQuery<decimal>(@"
    SELECT ISNULL(SUM(tbl_salary.NetSalary), 0)
    FROM tbl_given_salaries INNER JOIN tbl_salary ON tbl_salary.Id = tbl_given_salaries.SalaryId
	where (tbl_given_salaries.IsDeleted <> 1 or tbl_given_salaries.IsDeleted is null) and  (tbl_salary.IsDeleted <> 1 or tbl_salary.IsDeleted is null) 
    AND tbl_given_salaries.SessionId = @p0",
    SessionId
).FirstOrDefault();


            OutMoney = SaleRefundBillTotals + PurchaseBillTotals + OutboxTotals + OutPayments + ExpencesTotals + EmployeeAdvance /* + EmployeePrizes*/ + EmployeeSalaries;

            return new SessionDetails { openBalance = OpenBalance, InMoney = InMoney, VisaInMoney = SaleBillVisaTotals, OutMoney = OutMoney, Balance = OpenBalance + InMoney - OutMoney };
        }

        public class itemComplete
        {
            public string barcode { get; set; }
            public string Name { get; set; }
        }
    }
}
