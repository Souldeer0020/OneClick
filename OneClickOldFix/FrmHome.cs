using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickOldFix
{
    public partial class FrmHome : Form
    {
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
                                "TempTransactions",
                                "tbl_log",
                                "Mortals",
                                "MortalDetails"
                         };

        public FrmHome()
        {
            InitializeComponent();
        }

        private void FrmHome_Load(object sender, EventArgs e)
        {
            new frmLogin().ShowDialog();
            if (!Program.Logined)
                Application.Exit();

            new Form1().ShowDialog();

        }
        private async void button2_Click(object sender, EventArgs e)
        {
             lblPreparing.Visible = true;

            await Task.Run(() =>
            {
                //CreatingDatabase
                CreatingDatabase(); 

                //Add Tables
                CreatingTables();

                SqlConnection con = new SqlConnection(Program.NewCS);
                new OneClickUpdate.SchemaFix(con);

                FormattingOldData();

                AddAction("🔄 Copying Data started To New Db....");

                // الاضافة اولا
                foreach (var table_name in tablesHierarchy)
                {
                    currentTable = table_name;
                    var dt = GetDataTable ($"select * from {table_name}",Program.CS);
                    int RowInserted = 0;
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            string sql = GenerateInsertScript(table_name, row);
                            bool success = NonQuery(sql); // تنفيذ الـ INSERT
                            if (success)
                                RowInserted += 1;
                        }
                    }
                    AddAction($" {RowInserted.ToString()} Row Inserted From Table {table_name} to New Db  ✔ ");
                }
            });


            MessageBox.Show("Succeeded");
            lblPreparing.Visible = false;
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
                    if (type == typeof(int)||type==typeof(Int32))
                    {
                        return $"'{val}'";
                    }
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
        public static bool NonQuery(String Query, bool? isOld = false)
        {
            SqlConnection con = new SqlConnection(isOld == false ? (Program.NewCS) : (Program.CS));
            SqlCommand cmd = new SqlCommand(Query, con);
            Open( con);
            try
            {
                if (cmd.ExecuteNonQuery() > 0)
                {
                    Close(con);
                    return true;
                }
                else
                {
                    Close(con);
                    return false;
                }
            }
            catch (Exception ex) { Close(con); return false; }
        }
        public static void Open(SqlConnection con)
        {
            if (con.State == ConnectionState.Closed)
                con.Open();
        }
        public static void Close(SqlConnection con)
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }
        private void FormattingOldData()
        {
            AddAction("🔄 Formatting old data started ....");


            //Set Old Data SysK 
            Program.SysK = Guid.NewGuid().ToString();
            string Query = $@"-- هنا القيمة اللي عايز تحطها لكل الجداول
                                 DECLARE @NewSysK NVARCHAR(50) = '{Program.SysK}'  -- غير الرقم ده حسب المطلوب
                                 DECLARE @TableName NVARCHAR(256)
                                 DECLARE @SQL NVARCHAR(MAX)
                                 
                                 DECLARE table_cursor CURSOR FOR
                                 SELECT TABLE_SCHEMA + '.' + TABLE_NAME
                                 FROM INFORMATION_SCHEMA.COLUMNS
                                 WHERE COLUMN_NAME = 'SysK'
                                 
                                 OPEN table_cursor
                                 FETCH NEXT FROM table_cursor INTO @TableName
                                 
                                 WHILE @@FETCH_STATUS = 0
                                 BEGIN
                                     -- بناء الجملة الديناميكية لكل جدول
                                     SET @SQL = 'UPDATE ' + @TableName + ' SET SysK = @NewValue ;'
                                     
                                     -- تنفيذ الجملة مع تمرير البرامتر
                                     EXEC sp_executesql @SQL, N'@NewValue NVARCHAR(50)', @NewValue = @NewSysK
                                 
                                     FETCH NEXT FROM table_cursor INTO @TableName
                                 END
                                 
                                 CLOSE table_cursor
                                 DEALLOCATE table_cursor
                                 ";

            CallCmd(Query, true);
        }
        private void CreatingDatabase()
        {
            string ServerCS =
                $"Server={Program.ServerName};Database=master;{Program.AuthSection}";
            string sqlScript = @"USE master;
                                     IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'OneClick')
                                     BEGIN
                                         CREATE DATABASE [OneClick];
                                     END";
            using (SqlConnection con = new SqlConnection(ServerCS))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sqlScript, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            AddAction("Database created successfully ✔");
        }
        private void AddAction(string text)
        {
            if (listBox1.InvokeRequired)
            {
                listBox1.Invoke(new Action(() =>
                {
                    listBox1.Items.Add(text);
                    listBox1.TopIndex = listBox1.Items.Count - 1;

                }));
            }
            else
            {
                listBox1.Items.Add(text);
            }
        }
        private void CreatingTables()
        {

            string sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Additions]') AND type in (N'U'))
                           BEGIN
                           CREATE TABLE [dbo].[Additions](
                           	[Id] [nvarchar](50) NOT NULL,
                           	[SysK] [nvarchar](50) NOT NULL,
                           	[No] [int] NULL,
                           	[Name] [nvarchar](100) NULL,
                           	[Price] [decimal](18, 2) NULL,
                           	[ParentId] [nvarchar](50) NULL,
                           	[IsDeleted] [bit] NULL,
                           	[CreatedDate] [datetime] NULL,
                           	[LastModifiedDate] [datetime] NULL,
                           	[LastActionUserId] [nvarchar](50) NULL,
                           	[CreatedUserId] [nvarchar](50) NULL,
                           	[SyssLd] [datetime] NULL,
                            CONSTRAINT [PK_Additions] PRIMARY KEY CLUSTERED 
                           (
                           	[Id] ASC,
                           	[SysK] ASC
                           )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                           ) ON [PRIMARY]
                           END";

            CallCmd(sql);
            AddAction("Additions table created ✔");

            sql = @"
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[BankChecks]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[BankChecks](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[No] [int] NOT NULL,
	[ClientId] [nvarchar](50) NULL,
	[Number] [nvarchar](100) NULL,
	[BankName] [nvarchar](100) NULL,
	[Type] [nvarchar](100) NULL,
	[Value] [decimal](18, 2) NULL,
	[Date] [datetime] NULL,
	[AlarmDate] [datetime] NULL,
	[Alarmed] [bit] NULL,
	[PaymentId] [nvarchar](50) NULL,
	[Session_Id] [nvarchar](50) NULL,
	[BranchId] [int] NULL,
	[CasherID] [nvarchar](50) NULL,
	[Ended] [bit] NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_BankChecks] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END

";
            CallCmd(sql);
            AddAction("BankChecks table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[BankTrxs]') AND type in (N'U'))
    BEGIN
    CREATE TABLE [dbo].[BankTrxs](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[No] [int] NOT NULL,
	[ClientId] [nvarchar](50) NULL,
	[OpNumber] [nvarchar](100) NULL,
	[AccountNumber] [nvarchar](100) NULL,
	[BankName] [nvarchar](100) NULL,
	[Type] [nvarchar](100) NULL,
	[Value] [decimal](18, 2) NULL,
	[Date] [datetime] NULL,
	[PaymentId] [nvarchar](50) NULL,
	[Session_Id] [nvarchar](50) NULL,
	[BranchId] [int] NULL,
	[CasherID] [nvarchar](50) NULL,
	[Ended] [bit] NULL,
	[Paid] [decimal](18, 2) NULL,
	[Rest] [decimal](18, 2) NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_BankTrxs] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("BankTrxs table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ClientAddresses]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[ClientAddresses](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[ClientId] [nvarchar](50) NOT NULL,
	[Address] [nvarchar](max) NULL,
	[IsDeleted] [bit] NULL,
	[InsertDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[CreatedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
 CONSTRAINT [PK_ClientAddresses] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("ClientAddresses table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ClientPhones]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[ClientPhones](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[ClientId] [nvarchar](50) NOT NULL,
	[PhoneNo] [nvarchar](50) NULL,
	[IsDeleted] [bit] NULL,
	[InsertDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[CreatedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
 CONSTRAINT [PK_ClientPhones] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("ClientPhones table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[ClientsDiscounts](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[No] [int] NULL,
	[ClientId] [nvarchar](50) NOT NULL,
	[Date] [datetime] NOT NULL,
	[Notes] [nvarchar](max) NULL,
	[Value] [decimal](18, 2) NOT NULL,
	[SessionId] [nvarchar](50) NOT NULL,
	[BranchId] [int] NOT NULL,
	[UserId] [nvarchar](50) NOT NULL,
	[InsertDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[IsDeleted] [bit] NULL,
	[ClientPaymentId] [nvarchar](50) NULL,
	[CreatedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
 CONSTRAINT [PK_ClientsDiscounts] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END
";
            CallCmd(sql);
            AddAction("ClientsDiscounts table created ✔");

            sql = @"
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Deleted_Rows]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[Deleted_Rows](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[row_id] [nvarchar](50) NULL,
	[table_name] [nvarchar](50) NULL,
	[table_order] [int] NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_Deleted_Rows] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("Deleted_Rows table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryAreaCosts]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[DeliveryAreaCosts](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[No] [int] NULL,
	[AreaName] [nvarchar](max) NOT NULL,
	[DeliveryCost] [decimal](18, 2) NULL,
	[InsertDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[IsDeleted] [bit] NULL,
	[CreatedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
 CONSTRAINT [PK_DeliveryAreaCosts] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("DeliveryAreaCosts table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryManSessions]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[DeliveryManSessions](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[No] [int] NOT NULL,
	[BranchId] [int] NOT NULL,
	[DeliveryManId] [nvarchar](50) NOT NULL,
	[StartDate] [datetime] NOT NULL,
	[EndTime] [datetime] NULL,
	[OpenMoney] [decimal](18, 2) NOT NULL,
	[FinalBalance] [decimal](18, 2) NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_DeliveryManSessions] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("DeliveryManSessions table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EmailList]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[EmailList](
	[Id] [int] NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[Email] [nvarchar](max) NULL,
	[Active] [bit] NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_EmailList] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("EmailList table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Get]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[Get](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[internal] [nvarchar](50) NULL,
	[cost] [decimal](18, 3) NULL,
	[Price] [decimal](18, 3) NULL,
	[actualCost] [decimal](18, 3) NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_Get] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("Get table created ✔");

            sql = @"
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ItemsMenus]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[ItemsMenus](
	[Id] [int] NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	[EMenuMainCategoryId] [int] NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_ItemsMenus] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END
";
            CallCmd(sql);
            AddAction("ItemsMenus table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Logo]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[Logo](
	[Id] [int] NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[LOGO] [nvarchar](max) NULL,
	[DeviceId] [int] NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_Logo] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("Logo table created ✔");

            sql = @"
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[PermissionGroups]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[PermissionGroups](
	[Id] [int] NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[Name] [nvarchar](50) NULL,
	[BranchId] [int] NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_PermissionGroups] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END
";
            CallCmd(sql);
            AddAction("PermissionGroups table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Permissions]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[Permissions](
	[Id] [int] NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	[GroupId] [int] NOT NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_Permissions] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("Permissions table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProductAdditions]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[ProductAdditions](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[ProductId] [nvarchar](50) NULL,
	[AdditionId] [nvarchar](50) NULL,
	[IsDeleted] [bit] NULL,
	[ProductAdditionId] [nvarchar](50) NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
 CONSTRAINT [PK_ProductAdditions] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("ProductAdditions table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProductTypes]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[ProductTypes](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_ProductTypes] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("ProductTypes table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RoomDevices]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[RoomDevices](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[Name] [nvarchar](50) NULL,
	[RoomId] [nvarchar](50) NOT NULL,
	[IsDeleted] [bit] NULL,
	[BranchId] [int] NOT NULL,
	[No] [int] NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
 CONSTRAINT [PK_RoomDevices] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("RoomDevices table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Rooms]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[Rooms](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[Name] [nvarchar](100) NULL,
	[IsDeleted] [bit] NULL,
	[BranchId] [int] NOT NULL,
	[No] [int] NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
 CONSTRAINT [PK_Rooms] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("Rooms table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[SendReports]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SendReports](
        [Id] NVARCHAR(50) NOT NULL,
        [SysK] NVARCHAR(50) NOT NULL,
        [ReportId] INT NULL,
        [EmailId] INT NULL,
        [LastSendDate] DATETIME NULL,
        [SessionNo] INT NULL,
        [BranchID] INT NULL,
        [CreatedDate] DATETIME NULL,
        [LastModifiedDate] DATETIME NULL,
        [LastActionUserId] NVARCHAR(50) NULL,
        [CreatedUserId] NVARCHAR(50) NULL,
        [SyssLd] DATETIME NULL,
        [IsDeleted] BIT NULL,
        CONSTRAINT [PK_SendReports] PRIMARY KEY CLUSTERED ([Id],[SysK])
    );
END";
            CallCmd(sql);
            AddAction("SendReports table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[TablesCategories]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TablesCategories](
        [Id] NVARCHAR(50) NOT NULL,
        [SysK] NVARCHAR(50) NOT NULL,
        [No] INT NOT NULL,
        [Name] NVARCHAR(50) NULL,
        [IsAvailable] BIT NULL,
        [BranchId] INT NULL,
        [CreatedDate] DATETIME NULL,
        [LastModifiedDate] DATETIME NULL,
        [LastActionUserId] NVARCHAR(50) NULL,
        [CreatedUserId] NVARCHAR(50) NULL,
        [SyssLd] DATETIME NULL,
        [IsDeleted] BIT NULL,
        CONSTRAINT [PK_TablesCategories] PRIMARY KEY CLUSTERED ([Id],[SysK])
    );
END";
            CallCmd(sql);
            AddAction("TablesCategories table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_admin]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[tbl_admin](
        [Id] NVARCHAR(50) NOT NULL,
        [SysK] NVARCHAR(50) NOT NULL,
        [UserId] NVARCHAR(MAX) NOT NULL,
        [InsertDate] DATETIME NULL,
        [LastModifiedDate] DATETIME NULL,
        [IsDeleted] BIT NULL,
        [CreatedDate] DATETIME NULL,
        [LastActionUserId] NVARCHAR(50) NULL,
        [CreatedUserId] NVARCHAR(50) NULL,
        [SyssLd] DATETIME NULL,
        CONSTRAINT [PK_tbl_admin] PRIMARY KEY CLUSTERED ([Id],[SysK])
    );
END";
            CallCmd(sql);
            AddAction("tbl_admin table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_attendance]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[tbl_attendance](
        [Id] NVARCHAR(50) NOT NULL,
        [SysK] NVARCHAR(50) NOT NULL,
        [No] INT NOT NULL,
        [Date] DATE NULL,
        [AttendTime] TIME(7) NOT NULL,
        [LeaveTime] TIME(7) NULL,
        [UserId] NVARCHAR(50) NULL,
        [EmployeeId] NVARCHAR(50) NULL,
        [BranchId] INT NULL,
        [IsDeleted] BIT NULL,
        [IsLeaveInNextDay] BIT NULL,
        [CreatedDate] DATETIME NULL,
        [LastModifiedDate] DATETIME NULL,
        [LastActionUserId] NVARCHAR(50) NULL,
        [CreatedUserId] NVARCHAR(50) NULL,
        [SyssLd] DATETIME NULL,
        CONSTRAINT [PK_tbl_attendance] PRIMARY KEY CLUSTERED ([Id],[SysK])
    );
END";
            CallCmd(sql);
            AddAction("tbl_attendance table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_box_inout]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[tbl_box_inout](
        [Id] NVARCHAR(50) NOT NULL,
        [SysK] NVARCHAR(50) NOT NULL,
        [Side] NVARCHAR(MAX) NOT NULL,
        [Value] MONEY NOT NULL,
        [Date] DATETIME NOT NULL,
        [Is_In] BIT NOT NULL,
        [Session_Id] NVARCHAR(50) NOT NULL,
        [No] INT NULL,
        [IsDeleted] BIT NULL,
        [SafeTrxID] NVARCHAR(50) NULL,
        [CreatedDate] DATETIME NULL,
        [LastModifiedDate] DATETIME NULL,
        [LastActionUserId] NVARCHAR(50) NULL,
        [CreatedUserId] NVARCHAR(50) NULL,
        [SyssLd] DATETIME NULL,
        CONSTRAINT [PK_tbl_box_inout] PRIMARY KEY CLUSTERED ([Id],[SysK])
    );
END";
            CallCmd(sql);
            AddAction("tbl_box_inout table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_branches]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_branches](
    [Id] INT NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [branch_name] NVARCHAR(50) NOT NULL,
    [branch_manager] NVARCHAR(50) NULL,
    [branch_address] NVARCHAR(MAX) NULL,
    [logo] IMAGE NULL,
    [branch_phone] NVARCHAR(50) NULL,
    [branch_mobile] NVARCHAR(50) NULL,
    [branch_mobile2] NVARCHAR(50) NULL,
    [email] NVARCHAR(90) NULL,
    [LogoUrl] NVARCHAR(MAX) NULL,
    [company_Id] INT NULL,
    [IsDeleted] BIT NULL,
    [VatPercent] DECIMAL(18, 2) NULL,
    [ServecePercent] DECIMAL(18, 2) NULL,
    [ChargingCost] DECIMAL(18, 2) NULL,
    [DiscountPercent] DECIMAL(18, 2) NULL,
    [ServerMainPrinter] NVARCHAR(50) NULL,
    [ServerKitchenPrinter] NVARCHAR(50) NULL,
    [ServerImagesPath] NVARCHAR(MAX) NULL,
    [IsCountPerSession] BIT NULL,
    [DayStartTime] TIME(7) NULL,
    [DayEndTime] TIME(7) NULL,
    [ShowPaymentScreen] BIT NULL,
    [ShowSessionTotal] BIT NULL,
    [ShowVisaPayment] BIT NULL,
    [ShowPaymentType] BIT NULL,
    [CountIsSessionNotTimes] BIT NULL,
    [PointsActive] BIT NULL,
    [CaptinOrderNotRecieveBoon] BIT NULL,
    [SalesBySession] BIT NULL,
    [WhatsappActive] BIT NULL,
    [WhatsappNo] NVARCHAR(50) NULL,
    [IsSaleCash] BIT NULL,
    [IsKidsArea] BIT NULL,
    [UsingEMenu] BIT NULL,
    [MinimumChargeItemId] NVARCHAR(50) NULL,
    [MinimumChargePrice1] DECIMAL(18, 2) NULL,
    [MinimumChargePrice2] DECIMAL(18, 2) NULL,
    [MinimumChargePrice3] DECIMAL(18, 2) NULL,
    [SaleStoreId] NVARCHAR(50) NULL,
    [PurchaseStoreId] NVARCHAR(50) NULL,
    [EMenuUsername] NVARCHAR(MAX) NULL,
    [EMenuPassword] NVARCHAR(MAX) NULL,
    [AlwaysShowCategoriesinSaleScreen] BIT NULL,
    [UseSameProductMultiTimsInSaleBill] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
	[Locale] [nvarchar](50) NULL,
	[ShowPriceAfterVat] [bit] NULL,
	[HavePayRoll] [bit] NULL,
 CONSTRAINT [PK_tbl_branches] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_branches table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_casher_sessions]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_casher_sessions](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Casher_Id] NVARCHAR(50) NOT NULL,
    [Status] BIT NULL,
    [DateFrom] DATETIME NULL,
    [DateTo] DATETIME NULL,
    [PreBalance] MONEY NULL,
    [Branch_Id] INT NULL,
    [FinalBalance] MONEY NULL,
    [CacherMachineId] INT NULL,
    [No] INT NULL,
    [CasherFinalValue] DECIMAL(18, 3) NULL,
    [Difference] DECIMAL(18, 2) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_casher_sessions] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_casher_sessions table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_cashier_machines]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_cashier_machines](
    [Id] INT NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [BranchId] INT NOT NULL,
    [Name] NVARCHAR(50) NOT NULL,
    [Barcode_Printer_Name] NVARCHAR(50) NULL,
    [Reciept_Printer_Name] NVARCHAR(50) NULL,
    [Usage_Printer_Name] NVARCHAR(50) NULL,
    [Print_Usage] BIT NULL,
    [CopiesNum] INT NULL,
    [KitchenPrinter] NVARCHAR(50) NULL,
    [PrintKitchen] BIT NULL,
    [BillCopies] INT NULL,
    [ItemsImagesBath] NVARCHAR(MAX) NULL,
    [BackupIndex] INT NULL,
    [ShowTikwayClient] BIT NULL,
    [ProductBigPicture] BIT NULL,
    [ShowProductPicture] BIT NULL,
    [ShowCategoryImage] BIT NULL,
    [AutoFinishTakeaway] BIT NULL,
    [AutoPrintTakeaway] BIT NULL,
    [AutoFinishDelivery] BIT NULL,
    [ShowItemDiscountInSaleScreen] BIT NULL,
    [BackupPath] NVARCHAR(MAX) NULL,
    [SaleByStoreBalance] BIT NULL,
    [UseBillTypeInDailyCounts] BIT NULL,
    [WeightBarcodeUsingTotal] BIT NULL,
    [WeighBalanceStartCode] NVARCHAR(50) NULL,
    [UseSmallTableView] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
	[BarcodeSize] [int] NULL,
	[BillNotes] [nvarchar](max) NULL,
	[IsDeliveryPrinter] [bit] NULL,
	[AutoFinshSalaOreder] [bit] NULL,
	[Delivery_Printer_Name] [nvarchar](50) NULL,
 CONSTRAINT [PK_tbl_cashier_machines] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_cashier_machines table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_categories]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_categories](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [category_no] INT NULL,
    [category_name] NVARCHAR(50) NOT NULL,
    [category_description] NVARCHAR(MAX) NULL,
    [branch_id] INT NOT NULL,
    [IsDeleted] BIT NULL,
    [ImagePath] NVARCHAR(MAX) NULL,
    [thumbnailImage] IMAGE NULL,
    [isVisable] BIT NULL,
    [MenuId] INT NULL,
    [Is_Additions] BIT NULL,
    [EMenuSubCategoryId] INT NULL,
    [DiscountPer] DECIMAL(18, 2) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_categories] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_categories table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_CategoriesGroup]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_CategoriesGroup](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Name] NVARCHAR(100) NOT NULL,
    [PrinterName] NVARCHAR(50) NULL,
    [KitchenScreenIndex] INT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_CategoriesGroup] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_CategoriesGroup table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_CategoriesGroupItem]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_CategoriesGroupItem](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [GroupId] NVARCHAR(50) NOT NULL,
    [CategoryId] NVARCHAR(50) NOT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_CategoriesGroupItem] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_CategoriesGroupItem table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_CategoryPrinter]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_CategoryPrinter](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [CategoryId] NVARCHAR(50) NULL,
    [KitchenPrinterName] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_CategoryPrinter] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_CategoryPrinter table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_client_payments]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_client_payments](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Client_Id] NVARCHAR(50) NOT NULL,
    [Date_Time] DATETIME NOT NULL,
    [Session_Id] NVARCHAR(50) NOT NULL,
    [Paidto] MONEY NOT NULL,
    [RecievedFrom] MONEY NOT NULL,
    [Casher_Id] NVARCHAR(50) NOT NULL,
    [Is_Cash] BIT NOT NULL,
    [No] INT NULL,
    [IsDeleted] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_client_payments] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_client_payments table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_clients]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_clients](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [client_name] NVARCHAR(50) NOT NULL,
    [client_phone] NVARCHAR(50) NOT NULL,
    [client_email] NVARCHAR(90) NOT NULL,
    [client_address] NVARCHAR(MAX) NULL,
    [client_resident] NVARCHAR(50) NULL,
    [Is_customer] BIT NULL,
    [Is_vendor] BIT NULL,
    [trade_no] NVARCHAR(50) NULL,
    [description] NVARCHAR(MAX) NULL,
    [branch_id] INT NOT NULL,
    [Is_Deleted] BIT NULL,
    [client_no] INT NULL,
    [AddDate] DATETIME NULL,
    [OpenBalance] DECIMAL(18, 2) NULL,
    [SeeYou] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_clients] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_clients table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_Company]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_Company](
    [Id] INT NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [branch_name] NVARCHAR(50) NOT NULL,
    [branch_manager] NVARCHAR(50) NULL,
    [branch_address] NVARCHAR(MAX) NULL,
    [logo] IMAGE NULL,
    [branch_phone] NVARCHAR(50) NULL,
    [branch_mobile] NVARCHAR(50) NULL,
    [branch_mobile2] NVARCHAR(50) NULL,
    [email] NVARCHAR(90) NULL,
    [LogoUrl] NVARCHAR(MAX) NULL,
    [tax_percent] DECIMAL(18, 0) NULL,
    [HeaderSlideUrl] NVARCHAR(MAX) NULL,
    [ItemsImagesBath] NVARCHAR(MAX) NULL,
    [EMenuUserId] INT NULL,
    [EMenuId] NVARCHAR(50) NULL,
    [DefaultCategoryId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_Company] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_Company table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_component]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_component](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Name] NVARCHAR(80) NOT NULL,
    [Price] DECIMAL(18, 2) NULL,
    [UnitId] NVARCHAR(50) NULL,
    [No] INT NULL,
    [OpenBalance] DECIMAL(18, 2) NULL,
    [IsDeleted] BIT NULL,
    [Barcode] NVARCHAR(50) NULL,
    [ImagePath] NVARCHAR(MAX) NULL,
    [PurchasePrice] DECIMAL(18, 2) NULL,
    [MinQuantity] DECIMAL(18, 2) NULL,
    [CategoryId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_component] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_component table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_ComponentCategories]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_ComponentCategories](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [No] INT NULL,
    [Name] NVARCHAR(50) NOT NULL,
    [Description] NVARCHAR(MAX) NULL,
    [ImagePath] NVARCHAR(MAX) NULL,
    [IsDeleted] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_ComponentCategories] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_ComponentCategories table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_constraint_types]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_constraint_types](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Name] NVARCHAR(50) NOT NULL,
    [Is_In] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_constraint_types] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_constraint_types table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_deliverymen]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_deliverymen](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [de_name] NVARCHAR(50) NOT NULL,
    [de_Phone1] NVARCHAR(50) NULL,
    [de_Phone2] NVARCHAR(50) NULL,
    [de_BirthDate] DATE NULL,
    [de_Address] NVARCHAR(MAX) NULL,
    [de_idNumber] NVARCHAR(50) NULL,
    [de_warrantyidNumber] NVARCHAR(50) NULL,
    [de_image] IMAGE NULL,
    [Number] INT NULL,
    [de_idImage] IMAGE NULL,
    [Availabe] BIT NULL,
    [Default] BIT NULL,
    [BranchId] INT NULL,
    [IsDeleted] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_deliverymen] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_deliverymen table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_employee_advences]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_employee_advences](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [EmployeeId] NVARCHAR(50) NULL,
    [Value] DECIMAL(18, 2) NULL,
    [DueDate] DATE NULL,
    [UserId] NVARCHAR(50) NULL,
    [BranchId] INT NULL,
    [Notes] NVARCHAR(MAX) NULL,
    [Date] DATETIME NULL,
    [IsDeleted] BIT NULL,
    [No] INT NULL,
    [SessionId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_employee_advences] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_employee_advences table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_employees]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_employees](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [No] INT NULL,
    [EmpName] NVARCHAR(100) NULL,
    [BirthDate] DATETIME NULL,
    [BirthPlace] NVARCHAR(100) NULL,
    [Religion] NVARCHAR(100) NULL,
    [SocialState] NVARCHAR(100) NULL,
    [IDNumber] NVARCHAR(100) NULL,
    [Job] NVARCHAR(100) NULL,
    [NotActive] BIT NOT NULL,
    [Notes] NVARCHAR(500) NULL,
    [EmployeeImage] IMAGE NULL,
    [Phone] NVARCHAR(100) NULL,
    [IsDriver] BIT NOT NULL,
    [Mobile] NVARCHAR(100) NULL,
    [Address] NVARCHAR(100) NULL,
    [Email] NVARCHAR(100) NULL,
    [BranchID] INT NULL,
    [Salary_Type_id] INT NULL,
    [Salary_Value] DECIMAL(18, 2) NULL,
    [HourOverPrice] DECIMAL(18, 2) NULL,
    [UnAttendDayPrice] DECIMAL(18, 2) NULL,
    [UnAttendHourPrice] DECIMAL(18, 2) NULL,
    [SalaryDayInMonth] INT NULL,
    [SalaryDayInWeek] INT NULL,
    [SalaryDayOnYear] DATE NULL,
    [WeeklyVacationCount] INT NULL,
    [Is_Supervisor] BIT NULL,
    [Is_Representative] BIT NULL,
    [Is_SalesManager] BIT NULL,
    [Deleted] BIT NULL,
    [WorkHoursPerDay] INT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_employees] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_employees table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_employees_consumption_details]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_employees_consumption_details](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [No] INT NOT NULL,
    [ConsumptionId] NVARCHAR(50) NULL,
    [ProductId] NVARCHAR(50) NULL,
    [ComponentId] NVARCHAR(50) NULL,
    [UnitId] NVARCHAR(50) NULL,
    [Quantity] DECIMAL(18, 2) NULL,
    [Price] DECIMAL(18, 2) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_employees_consumption_details] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_employees_consumption_details table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_employees_consumptions]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_employees_consumptions](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [No] INT NOT NULL,
    [BranchId] INT NOT NULL,
    [CasherId] NVARCHAR(50) NOT NULL,
    [SessionId] NVARCHAR(50) NOT NULL,
    [EmployeeId] NVARCHAR(50) NULL,
    [Date] DATETIME NULL,
    [Notes] NVARCHAR(MAX) NULL,
    [IsDeleted] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_employees_consumptions] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_employees_consumptions table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_employees_payments]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_employees_payments](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [EmployeeId] NVARCHAR(50) NULL,
    [Value] DECIMAL(18, 2) NULL,
    [UserId] NVARCHAR(50) NULL,
    [BranchId] INT NULL,
    [Notes] NVARCHAR(MAX) NULL,
    [Date] DATE NULL,
    [IsDeleted] BIT NULL,
    [No] INT NULL,
    [SessionId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_employees_payments] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_employees_payments table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_expences]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_expences](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Name] NVARCHAR(MAX) NOT NULL,
    [Value] MONEY NOT NULL,
    [Date_Time] DATETIME NOT NULL,
    [Session_Id] NVARCHAR(50) NOT NULL,
    [Casher_Id] NVARCHAR(50) NOT NULL,
    [SideName] NVARCHAR(50) NULL,
    [SideId] NVARCHAR(50) NULL,
    [No] INT NULL,
    [IsDeleted] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_expences] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_expences table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_expences_sides]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_expences_sides](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [side_name] NVARCHAR(50) NULL,
    [IsDeleted] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_expences_sides] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_expences_sides table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_Inventory_adjustment]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_Inventory_adjustment](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [number] INT NOT NULL,
    [storeId] NVARCHAR(50) NOT NULL,
    [date] DATETIME NOT NULL,
    [storeManager] NVARCHAR(100) NULL,
    [branchManager] NVARCHAR(100) NULL,
    [firstWittness] NVARCHAR(100) NULL,
    [secondWitness] NVARCHAR(100) NULL,
    [user_id] NVARCHAR(50) NULL,
    [realDate] DATE NULL,
    [ExternalNumber] INT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_Inventory_adjustment] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_Inventory_adjustment table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_inventory_details]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_inventory_details](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [inventory_Id] NVARCHAR(50) NOT NULL,
    [row_number] INT NOT NULL,
    [current_balance] DECIMAL(18,0) NULL,
    [real_balance] DECIMAL(18,0) NULL,
    [increase] DECIMAL(18,0) NULL,
    [decrease] DECIMAL(18,0) NULL,
    [ComponentId] NVARCHAR(50) NULL,
    [ProductId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_inventory_details] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_inventory_details table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_Log]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_Log](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Form] NVARCHAR(100) NULL,
    [Action] NVARCHAR(100) NULL,
    [Date] DATETIME NULL,
    [Discription] NVARCHAR(4000) NULL,
    [SessionId] NVARCHAR(100) NULL,
    [TableName] NVARCHAR(100) NULL,
    [RecordNumber] NVARCHAR(100) NULL,
    [OldData] NVARCHAR(100) NULL,
    [NewData] NVARCHAR(100) NULL,
    [User_Id] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_Log] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_Log table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_manufactoring]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_manufactoring](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [No] INT NOT NULL,
    [Date] DATETIME NOT NULL,
    [ManufactoringDate] DATETIME NULL,
    [EmployeeId] NVARCHAR(50) NULL,
    [UserId] NVARCHAR(50) NULL,
    [BranchId] INT NULL,
    [Is_Deleted] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_manufactoring] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_manufactoring table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_manufactoring_produced_components](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [No] INT NOT NULL,
    [ManufactoringId] NVARCHAR(50) NULL,
    [ComponentId] NVARCHAR(50) NULL,
    [UnitId] NVARCHAR(50) NULL,
    [Quantity] DECIMAL(18,3) NULL,
    [Is_Deleted] BIT NULL,
    [Cost] DECIMAL(18,4) NULL,
    [TotalCost] DECIMAL(18,4) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_manufactoring_produced_components] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_manufactoring_produced_components table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_manufactoring_used_components](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [No] INT NOT NULL,
    [ManufactoringId] NVARCHAR(50) NULL,
    [ComponentId] NVARCHAR(50) NULL,
    [UnitId] NVARCHAR(50) NULL,
    [Quantity] DECIMAL(18,3) NULL,
    [Is_Deleted] BIT NULL,
    [Cost] DECIMAL(18,4) NULL,
    [TotalCost] DECIMAL(18,4) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_manufactoring_used_components] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_manufactoring_used_components table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_MoneySafeConstraints]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_MoneySafeConstraints](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Name] NVARCHAR(50) NULL,
    [InsertDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [IsDeleted] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_MoneySafeConstraints] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_MoneySafeConstraints table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_MoneySafes]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_MoneySafes](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [BranchId] INT NOT NULL,
    [Name] NVARCHAR(50) NULL,
    [OpenBalance] DECIMAL(18,2) NULL,
    [InsertDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [IsDeleted] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_MoneySafes] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_MoneySafes table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_MoneySafeTrxs](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [No] INT NOT NULL,
    [Notes] NVARCHAR(250) NULL,
    [Date] DATETIME NOT NULL,
    [MoneyIn] DECIMAL(18,2) NULL,
    [MoneyOut] DECIMAL(18,2) NULL,
    [ConstraintId] NVARCHAR(50) NOT NULL,
    [SafeId] NVARCHAR(50) NULL,
    [CasherMachineId] INT NULL,
    [SessionId] NVARCHAR(50) NULL,
    [InsertDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [IsDeleted] BIT NULL,
    [BillId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_MoneySafeTrxs] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_MoneySafeTrxs table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_permissions]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_permissions](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Name] NVARCHAR(220) NOT NULL,
    [GroupName] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_permissions] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_permissions table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_prizes_punishments]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_prizes_punishments](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [EmployeeId] NVARCHAR(50) NULL,
    [Value] DECIMAL(18,2) NULL,
    [Reason] NVARCHAR(MAX) NULL,
    [IsPrize] BIT NULL,
    [UserId] NVARCHAR(50) NULL,
    [BranchId] INT NULL,
    [Notes] NVARCHAR(MAX) NULL,
    [Date] DATE NULL,
    [IsDeleted] BIT NULL,
    [No] INT NULL,
    [SessionId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_prizes_punishments] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_prizes_punishments table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_product]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_product](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Name] NVARCHAR(MAX) NOT NULL,
    [PriceList] DECIMAL(18,2) NOT NULL,
    [Category_Id] NVARCHAR(50) NOT NULL,
    [arrange] INT NULL,
    [No] INT NULL,
    [Barcode] NVARCHAR(50) NULL,
    [Deleted] BIT NULL,
    [UnitId] NVARCHAR(50) NULL,
    [OpenBalance] DECIMAL(18,2) NULL,
    [ImagePath] NVARCHAR(MAX) NULL,
    [StockTypeIndex] INT NULL,
    [thumbnailImage] IMAGE NULL,
    [parent_Id] NVARCHAR(50) NULL,
    [size_Id] NVARCHAR(50) NULL,
    [PurchasePrice] DECIMAL(18,2) NULL,
    [PointsCount] INT NULL,
    [MinQuantity] DECIMAL(18,2) NULL,
    [Description] NVARCHAR(500) NULL,
    [IsAddition] BIT NULL,
    [AdditionParentId] NVARCHAR(50) NULL,
    [EMenuProductId] INT NULL,
    [PartsCount] INT NULL,
    [SpicyNormalPopUp] BIT NULL,
    [IsNotVisible] BIT NULL,
    [Notes] NVARCHAR(MAX) NULL,
    [TypeId] INT NULL,
    [IfOfferSupportedCats] NVARCHAR(MAX) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_product] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_product table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_product_components]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_product_components](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Product_Id] NVARCHAR(50) NOT NULL,
    [Component_Id] NVARCHAR(50) NOT NULL,
    [Quantity] DECIMAL(18,2) NULL,
    [UnitId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_product_components] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_product_components table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_products_parents]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_products_parents](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Name] NVARCHAR(50) NOT NULL,
    [CategoryId] NVARCHAR(50) NULL,
    [IsDeleted] BIT NULL,
    [EMenuProductId] INT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_products_parents] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_products_parents table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_productsPriceSegment](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [ProductId] NVARCHAR(50) NOT NULL,
    [UnitId] NVARCHAR(50) NOT NULL,
    [MinQ] DECIMAL(18,2) NOT NULL,
    [MaxQ] DECIMAL(18,2) NOT NULL,
    [Price] DECIMAL(18,2) NOT NULL,
    [IsDeleted] BIT NOT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_productsPriceSegment] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_productsPriceSegment table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_Purchase_Bill_Transactions]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_Purchase_Bill_Transactions](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Component_Id] NVARCHAR(50) NULL,
    [Bill_Id] NVARCHAR(50) NOT NULL,
    [Quantity] DECIMAL(18,4) NULL,
    [No] INT NULL,
    [UnitPrice] DECIMAL(18,4) NULL,
    [TotalBeforeDiscont] DECIMAL(18,4) NULL,
    [DiscountPercent] DECIMAL(18,4) NULL,
    [DiscountValue] DECIMAL(18,4) NULL,
    [TotalPrice] DECIMAL(18,4) NULL,
    [ItemId] NVARCHAR(50) NULL,
    [ExternalBillNo] NVARCHAR(50) NULL,
    [UnitId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_Purchase_Bill_Transactions] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_Purchase_Bill_Transactions table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_purchase_bills]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_purchase_bills](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Date] DATETIME NOT NULL,
    [Session_Id] NVARCHAR(50) NULL,
    [casher_Id] NVARCHAR(50) NULL,
    [Client_Id] NVARCHAR(50) NULL,
    [Is_Refund] BIT NULL,
    [No] INT NULL,
    [Branch_Id] INT NULL,
    [Store_Id] NVARCHAR(50) NULL,
    [Total] DECIMAL(18,2) NULL,
    [DiscountPercent] DECIMAL(18,2) NULL,
    [DiscountValue] DECIMAL(18,2) NULL,
    [TotalAfterDiscount] DECIMAL(18,2) NULL,
    [VatPercent] DECIMAL(18,2) NULL,
    [VatValue] DECIMAL(18,2) NULL,
    [TotalAfterVat] DECIMAL(18,2) NULL,
    [ChargingCost] DECIMAL(18,2) NULL,
    [FinalValue] DECIMAL(18,2) NULL,
    [Paid] DECIMAL(18,2) NULL,
    [Rest] DECIMAL(18,2) NULL,
    [ExternalBillNo] NVARCHAR(50) NULL,
    [IsDeleted] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_purchase_bills] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_purchase_bills table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_Reservations]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_Reservations](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [branchId] INT NOT NULL,
    [ClientId] NVARCHAR(50) NULL,
    [Discription] NVARCHAR(MAX) NULL,
    [Date] DATETIME NULL,
    [DueDate] DATETIME NULL,
    [DueTime] TIME(7) NULL,
    [MoneyPaid] DECIMAL(18,2) NULL,
    [IsAlarmed] BIT NULL,
    [AlarmTime] TIME(7) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_Reservations] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_Reservations table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_SalaCaptain]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_SalaCaptain](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [sc_Name] NVARCHAR(50) NOT NULL,
    [sc_Phone1] NCHAR(15) NULL,
    [sc_Phone2] NCHAR(15) NULL,
    [sc_BirthDate] DATE NULL,
    [sc_Address] NVARCHAR(MAX) NULL,
    [sc_idNumber] NVARCHAR(50) NULL,
    [sc_warrantyidNumber] NVARCHAR(50) NULL,
    [sc_image] IMAGE NULL,
    [Number] INT NULL,
    [sc_idImage] IMAGE NULL,
    [Availabe] BIT NULL,
    [Default] BIT NULL,
    [IsDeleted] BIT NULL,
    [BranchId] INT NULL,
    [RelatedSalaId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_SalaCaptain] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_SalaCaptain table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_salary]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_salary](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [No] INT NULL,
    [EmployeeId] NVARCHAR(50) NOT NULL,
    [ReceveDate] DATETIME NULL,
    [ReceveValue] DECIMAL(18,2) NULL,
    [RegesterDate] DATETIME NULL,
    [SessionId] NVARCHAR(50) NULL,
    [CacherId] NVARCHAR(50) NULL,
    [BranchId] INT NULL,
    [SalaryTypeId] INT NULL,
    [StandardValue] DECIMAL(18,2) NULL,
    [ExtraValue] DECIMAL(18,2) NULL,
    [DiscountValue] DECIMAL(18,2) NULL,
    [NetSalary] DECIMAL(18,2) NULL,
    [Month] INT NULL,
    [Year] INT NULL,
    [DueDate] DATETIME NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_salary] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_salary table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_sale_bill_transactions](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [sale_bill_Id] NVARCHAR(50) NOT NULL,
    [Product_Id] NVARCHAR(50) NULL,
    [Name] NVARCHAR(90) NULL,
    [No] INT NULL,
    [ComponentId] NVARCHAR(50) NULL,
    [UnitPrice] DECIMAL(18,2) NULL,
    [TotalBeforeDiscont] DECIMAL(18,2) NULL,
    [DiscountPercent] DECIMAL(18,2) NULL,
    [DiscountValue] DECIMAL(18,2) NULL,
    [TotalPrice] DECIMAL(18,2) NULL,
    [Quantity] DECIMAL(18,3) NULL,
    [UnitId] NVARCHAR(50) NULL,
    [Notes] NVARCHAR(MAX) NULL,
    [KitchenPrinded] BIT NULL,
    [QuantityPrinted] DECIMAL(18,2) NULL,
    [QuantityToPrint] DECIMAL(18,2) NULL,
    [RelatedTransactionId] NVARCHAR(50) NULL,
    [UnitCost] DECIMAL(18,2) NULL,
    [TotalCost] DECIMAL(18,2) NULL,
    [IsDeleted] BIT NULL,
    [EMenuTransactionId] INT NULL,
    [IsTimeStop] BIT NULL,
    [AddedDate] DATETIME NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_sale_bill_transactions] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_sale_bill_transactions table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_SaleBills]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_SaleBills](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Date] DATETIME NOT NULL,
    [Count] INT NOT NULL,
    [Client_Id] NVARCHAR(50) NULL,
    [Client_Name] NVARCHAR(50) NULL,
    [Client_Address] NVARCHAR(MAX) NULL,
    [Client_Phone] NVARCHAR(50) NULL,
    [Session_Id] NVARCHAR(50) NOT NULL,
    [User_Id] NVARCHAR(50) NULL,
    [Is_Cash] BIT NULL,
    [is_refund] BIT NULL,
    [type] NVARCHAR(50) NULL,
    [SalaCaptinId] NVARCHAR(50) NULL,
    [IsDone] BIT NULL,
    [DeliveryManId] NVARCHAR(50) NULL,
    [IsDeleted] BIT NULL,
    [BranchId] INT NULL,
    [DailyCount] INT NULL,
    [YearCount] INT NULL,
    [TableId] NVARCHAR(50) NULL,
    [Total] DECIMAL(18,2) NULL,
    [DiscountPercent] DECIMAL(18,2) NULL,
    [DiscountValue] DECIMAL(18,2) NULL,
    [TotalAfterDiscount] DECIMAL(18,2) NULL,
    [Service] DECIMAL(18,2) NULL,
    [TotalAfterService] DECIMAL(18,2) NULL,
    [VatPercent] DECIMAL(18,2) NULL,
    [VatValue] DECIMAL(18,2) NULL,
    [TotalAfterVat] DECIMAL(18,2) NULL,
    [ChargingCost] DECIMAL(18,2) NULL,
    [FinalValue] DECIMAL(18,2) NULL,
    [Paid] DECIMAL(18,2) NULL,
    [Rest] DECIMAL(18,2) NULL,
    [Printed] BIT NULL,
    [KitchenPrinted] BIT NULL,
    [CountPerSession] INT NULL,
    [CashPaid] DECIMAL(18,3) NULL,
    [CollectedFromDeliver] BIT NULL,
    [KitchenDone] BIT NULL,
    [VisaPaid] DECIMAL(18,3) NULL,
    [PersonsCount] INT NULL,
    [TableTime] NVARCHAR(50) NULL,
    [RoomId] NVARCHAR(50) NULL,
    [DeviceId] NVARCHAR(50) NULL,
    [EMenuBillId] INT NULL,
    [paymentTypeId] INT NULL,
    [RestPaid] DECIMAL(18,3) NULL,
    [DeliveryAreaCostId] NVARCHAR(50) NULL,
    [Notes] NVARCHAR(MAX) NULL,
    [InKitchen] BIT NULL,
    [CarType] NVARCHAR(100) NULL,
    [CarColor] NVARCHAR(100) NULL,
    [CarPlateNo] NVARCHAR(100) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsPermanentlyDeleted] [bit] NULL,
 CONSTRAINT [PK_tbl_SaleBills] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_SaleBills table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_session_info]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_session_info](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Session_Id] NVARCHAR(50) NOT NULL,
    [Operation_type] NVARCHAR(100) NULL,
    [Date_Time] DATETIME NOT NULL,
    [Value] MONEY NULL,
    [Notes] NVARCHAR(4000) NULL,
    [Is_Cash] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_session_info] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
);
END";
            CallCmd(sql);
            AddAction("tbl_session_info table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_sizes]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_sizes](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [SizeName] NVARCHAR(50) NOT NULL,
    [OrderNo] INT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_sizes] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_sizes table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_stock_open_balance]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_stock_open_balance](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [No] INT NULL,
    [StoreId] NVARCHAR(50) NULL,
    [ProductId] NVARCHAR(50) NULL,
    [ComponentId] NVARCHAR(50) NULL,
    [UnitId] NVARCHAR(50) NULL,
    [Quantity] DECIMAL(18,2) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_stock_open_balance] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_stock_open_balance table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_stock_permissions]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_stock_permissions](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [type] NVARCHAR(50) NOT NULL,
    [store_id] NVARCHAR(50) NOT NULL,
    [branch_id] INT NOT NULL,
    [store_manager] NVARCHAR(50) NULL,
    [date] DATETIME NULL,
    [No] INT NULL,
    [ConstraintTypeId] INT NULL,
    [ConstraintRowId] NVARCHAR(50) NULL,
    [IsDeleted] BIT NULL,
    [SessionId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_stock_permissions] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_stock_permissions table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_stock_permissions_info](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [component_Id] NVARCHAR(50) NULL,
    [stock_in] FLOAT NULL,
    [stock_out] FLOAT NULL,
    [stock_permission_id] NVARCHAR(50) NOT NULL,
    [No] INT NULL,
    [ItemId] NVARCHAR(50) NULL,
    [IsDeleted] BIT NULL,
    [TransactionId] NVARCHAR(50) NULL,
    [TrxUnitId] NVARCHAR(50) NULL,
    [UnitId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_stock_permissions_info] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_stock_permissions_info table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_stores]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_stores](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [store_name] NVARCHAR(50) NOT NULL,
    [store_resident] NVARCHAR(50) NOT NULL,
    [store_phone] NVARCHAR(50) NULL,
    [store_address] NVARCHAR(MAX) NULL,
    [branch_id] INT NOT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_stores] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_stores table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_Tables]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_Tables](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [No] INT NOT NULL,
    [ChairsCount] INT NULL,
    [IsAvailable] BIT NULL,
    [BranchId] INT NULL,
    [Name] NVARCHAR(50) NULL,
    [TableCategoryId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_Tables] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_Tables table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_TablesReservations]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_TablesReservations](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [BranchId] INT NULL,
    [TableId] NVARCHAR(50) NULL,
    [FromDate] DATETIME NULL,
    [FromTime] TIME(7) NULL,
    [ClientId] NVARCHAR(50) NOT NULL,
    [No] INT NULL,
    [MoneyPaid] DECIMAL(18,2) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_TablesReservations] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_TablesReservations table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_units]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_units](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Name] NVARCHAR(50) NULL,
    [ParentUnitId] NVARCHAR(50) NULL,
    [QuantityFromParent] DECIMAL(18,2) NULL,
    [IsDeleted] BIT NULL,
    [DeletedDate] DATETIME NULL,
    [IsMainUnit] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_tbl_units] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_units table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_user_permissions]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_user_permissions](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [User_Id] NVARCHAR(50) NOT NULL,
    [Permission_Id] NVARCHAR(50) NOT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_user_permissions] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_user_permissions table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tbl_users]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tbl_users](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [No] INT NULL,
    [user_name] NVARCHAR(50) NULL,
    [user_username] NVARCHAR(50) NOT NULL,
    [user_password] NVARCHAR(MAX) NULL,
    [user_email] NVARCHAR(90) NOT NULL,
    [branch_id] INT NOT NULL,
    [Authourized] BIT NULL,
    [Is_Admin] BIT NULL,
    [Is_SuperAdmin] BIT NULL,
    [CommandsPassword] NVARCHAR(MAX) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tbl_users] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tbl_users table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[tble_stock_transfers]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[tble_stock_transfers](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [store_from_id] NVARCHAR(50) NOT NULL,
    [store_to_id] NVARCHAR(50) NOT NULL,
    [store_from_manager] NVARCHAR(50) NULL,
    [store_to_manager] NVARCHAR(50) NULL,
    [Date_Time] DATETIME NULL,
    [user_id] NVARCHAR(50) NOT NULL,
    [branch_id] INT NOT NULL,
    [Notes] NVARCHAR(MAX) NULL,
    [No] INT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_tble_stock_transfers] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("tble_stock_transfers table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[TempSaleBills]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[TempSaleBills](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [Date] DATETIME NOT NULL,
    [Count] INT NOT NULL,
    [Client_Id] NVARCHAR(50) NULL,
    [Client_Name] NVARCHAR(50) NULL,
    [Client_Address] NVARCHAR(MAX) NULL,
    [Client_Phone] NVARCHAR(50) NULL,
    [User_Id] NVARCHAR(50) NULL,
    [type] NVARCHAR(50) NULL,
    [IsDeleted] BIT NULL,
    [BranchId] INT NULL,
    [Total] DECIMAL(18,2) NULL,
    [DiscountPercent] DECIMAL(18,2) NULL,
    [DiscountValue] DECIMAL(18,2) NULL,
    [TotalAfterDiscount] DECIMAL(18,2) NULL,
    [Service] DECIMAL(18,2) NULL,
    [TotalAfterService] DECIMAL(18,2) NULL,
    [VatPercent] DECIMAL(18,2) NULL,
    [VatValue] DECIMAL(18,2) NULL,
    [TotalAfterVat] DECIMAL(18,2) NULL,
    [ChargingCost] DECIMAL(18,2) NULL,
    [FinalValue] DECIMAL(18,2) NULL,
    [IsAccepted] BIT NULL,
    [BillId] NVARCHAR(50) NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_TempSaleBills] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("TempSaleBills table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[TempTransactions]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[TempTransactions](
    [Id] NVARCHAR(50) NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [tempsale_bill_Id] NVARCHAR(50) NOT NULL,
    [Product_Id] NVARCHAR(50) NULL,
    [Name] NVARCHAR(90) NULL,
    [No] INT NULL,
    [ComponentId] NVARCHAR(50) NULL,
    [UnitPrice] DECIMAL(18,2) NULL,
    [TotalBeforeDiscont] DECIMAL(18,2) NULL,
    [DiscountPercent] DECIMAL(18,2) NULL,
    [DiscountValue] DECIMAL(18,2) NULL,
    [TotalPrice] DECIMAL(18,2) NULL,
    [Quantity] DECIMAL(18,3) NULL,
    [UnitId] NVARCHAR(50) NULL,
    [Notes] NVARCHAR(MAX) NULL,
    [RelatedTransactionId] NVARCHAR(50) NULL,
    [UnitCost] DECIMAL(18,2) NULL,
    [TotalCost] DECIMAL(18,2) NULL,
    [IsDeleted] BIT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
 CONSTRAINT [PK_TempTransactions] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("TempTransactions table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[UsersPermissions]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[UsersPermissions](
    [Id] INT NOT NULL,
    [SysK] NVARCHAR(50) NOT NULL,
    [PermissionID] INT NOT NULL,
    [UserId] NVARCHAR(50) NOT NULL,
    [CreatedDate] DATETIME NULL,
    [LastModifiedDate] DATETIME NULL,
    [LastActionUserId] NVARCHAR(50) NULL,
    [CreatedUserId] NVARCHAR(50) NULL,
    [SyssLd] DATETIME NULL,
    [IsDeleted] BIT NULL,
 CONSTRAINT [PK_UsersPermissions] PRIMARY KEY CLUSTERED ([Id] ASC, [SysK] ASC)
) ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("UsersPermissions table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[ViewSoldItemsCache]', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[ViewSoldItemsCache](
    [Id] NVARCHAR(50) NOT NULL,
    [No] INT NULL,
    [Barcode] NVARCHAR(50) NULL,
    [Name] NVARCHAR(MAX) NOT NULL,
    [PriceList] DECIMAL(18,2) NOT NULL,
    [Category_Id] NVARCHAR(50) NOT NULL,
    [category_name] NVARCHAR(50) NULL,
    [Quantity] DECIMAL(20,3) NULL,
    [TotalPrice] DECIMAL(20,2) NULL,
    [Count] INT NOT NULL,
    [Client_Id] NVARCHAR(50) NULL,
    [type] NVARCHAR(50) NULL,
    [is_refund] BIT NULL,
    [Session_Id] NVARCHAR(50) NOT NULL,
    [User_Id] NVARCHAR(50) NULL,
    [SalaCaptinId] NVARCHAR(50) NULL,
    [DeliveryManId] NVARCHAR(50) NULL,
    [BranchId] INT NULL,
    [IsDeleted] BIT NULL,
    [TableId] NVARCHAR(50) NULL,
    [DailyCount] INT NULL,
    [YearCount] INT NULL,
    [Is_Cash] BIT NULL,
    [Date] DATETIME NOT NULL,
    [UnitId] NVARCHAR(50) NULL,
    [ProductUnitName] NVARCHAR(50) NULL,
    [QuantityFromParentForProductUnit] DECIMAL(18,2) NULL,
    [SoldUnitName] NVARCHAR(50) NULL,
    [QuantityFromParentForSoldUnit] DECIMAL(18,2) NULL,
    [TotalCost] DECIMAL(18,2) NULL,
    [UnitCost] DECIMAL(18,2) NULL,
    [MenuId] INT NULL,
    [IsDone] BIT NULL,
    [DiscountValue] DECIMAL(18,2) NULL,
    [StartSession] DATETIME NULL,
    [SysK] NVARCHAR(50) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
END";
            CallCmd(sql);
            AddAction("ViewSoldItemsCache table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[Mortals]', N'U') IS NULL
                                BEGIN
                                CREATE TABLE [dbo].[Mortals](
	                                [Id] [nvarchar](50) NOT NULL,
	                                [number] [int] NOT NULL,
	                                [storeId] [nvarchar](50) NOT NULL,
	                                [date] [datetime] NOT NULL,
	                                [storeManager] [nvarchar](100) NULL,
	                                [branchManager] [nvarchar](100) NULL,
	                                [firstWittness] [nvarchar](100) NULL,
	                                [secondWitness] [nvarchar](100) NULL,
	                                [user_id] [nvarchar](50) NULL,
	                                [realDate] [date] NULL,
	                                [ExternalNumber] [int] NULL,
	                                [CreatedDate] [datetime] NULL,
	                                [LastModifiedDate] [datetime] NULL,
	                                [LastActionUserId] [nvarchar](50) NULL,
	                                [CreatedUserId] [nvarchar](50) NULL,
	                                [SysK] [nvarchar](50) NOT NULL,
	                                [SyssLd] [datetime] NULL,
	                                [IsDeleted] [bit] NULL,
                                 CONSTRAINT [PK_Mortals] PRIMARY KEY CLUSTERED 
                                (
	                                [Id] ASC,									
									[SysK] ASC
                                )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                ) ON [PRIMARY]
                                END";
            CallCmd(sql);
            AddAction("Mortals table created ✔");

            sql = @"
IF OBJECT_ID(N'[dbo].[MortalDetails]', N'U') IS NULL
                                BEGIN
                                CREATE TABLE [dbo].[MortalDetails](
	                                [Id] [nvarchar](50) NOT NULL,
	                                [MortalId] [nvarchar](50) NOT NULL,
	                                [row_number] [int] NOT NULL,
	                                [current_balance] [decimal](18, 4) NULL,
	                                [MortalCount] [decimal](18, 4) NULL,
	                                [ComponentId] [nvarchar](50) NULL,
	                                [ProductId] [nvarchar](50) NULL,
	                                [CreatedDate] [datetime] NULL,
	                                [LastModifiedDate] [datetime] NULL,
	                                [LastActionUserId] [nvarchar](50) NULL,
	                                [CreatedUserId] [nvarchar](50) NULL,
	                                [SysK] [nvarchar](50) NOT NULL,
	                                [SyssLd] [datetime] NULL,
	                                [IsDeleted] [bit] NULL,
	                                [ItemPrice] [decimal](18, 4) NULL,
	                                [TotalPrice] [decimal](18, 4) NULL,
	                                [LastBalance] [decimal](18, 4) NULL,
                                 CONSTRAINT [PK_MortalDetails] PRIMARY KEY CLUSTERED 
                                (
	                                [Id] ASC,
									[SysK] ASC

                                )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                ) ON [PRIMARY]
                                END";
            CallCmd(sql);
            AddAction("MortalDetails table created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Changes]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[Changes](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[No] [int] NOT NULL,
	[TableName] [nvarchar](50) NOT NULL,
	[PK1Name] [nvarchar](50) NULL,
	[PK1Value] [nvarchar](50) NULL,
	[PK2Name] [nvarchar](50) NULL,
	[PK2Value] [nvarchar](50) NULL,
	[PK3Name] [nvarchar](50) NULL,
	[PK3Value] [nvarchar](50) NULL,
	[ActionName] [nvarchar](50) NULL,
	[ActionDate] [datetime] NULL,
	[MachineId] [int] NULL,
	[IsClosed] [bit] NULL,
	[IsDeleted] [bit] NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
 CONSTRAINT [PK_Changes] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("Changes table created ✔");
            
            sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ServerChanges]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[ServerChanges](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[No] [int] IDENTITY(1,1) NOT NULL,
	[TableName] [nvarchar](50) NOT NULL,
	[PK1Name] [nvarchar](50) NULL,
	[PK1Value] [nvarchar](50) NULL,
	[PK2Name] [nvarchar](50) NULL,
	[PK2Value] [nvarchar](50) NULL,
	[PK3Name] [nvarchar](50) NULL,
	[PK3Value] [nvarchar](50) NULL,
	[ActionName] [nvarchar](50) NULL,
	[ActionDate] [datetime] NULL,
	[MachineId] [int] NULL,
	[SenderMachineId] [int] NULL,
	[IsClosed] [bit] NULL,
	[IsDeleted] [bit] NULL,
	[CreatedDate] [datetime] NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
 CONSTRAINT [PK_ServerChanges] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            CallCmd(sql);
            AddAction("ServerChanges table created ✔");

            sql = @"
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[dbo].[DF_tbl_attendance_IsDeleted]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[tbl_attendance] ADD  CONSTRAINT [DF_tbl_attendance_IsDeleted]  DEFAULT ((0)) FOR [IsDeleted]
END


IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[dbo].[DF_tbl_component_IsDeleted]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[tbl_component] ADD  CONSTRAINT [DF_tbl_component_IsDeleted]  DEFAULT ((0)) FOR [IsDeleted]
END


IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[dbo].[DF__tbl_compo__MinQu__31B762FC]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[tbl_component] ADD  DEFAULT ((0)) FOR [MinQuantity]
END


IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[dbo].[DF_tbl_employees_consumptions_IsDeleted]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[tbl_employees_consumptions] ADD  CONSTRAINT [DF_tbl_employees_consumptions_IsDeleted]  DEFAULT ((0)) FOR [IsDeleted]
END


IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[dbo].[DF_tbl_SalaCaptain_IsDeleted]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[tbl_SalaCaptain] ADD  CONSTRAINT [DF_tbl_SalaCaptain_IsDeleted]  DEFAULT ((0)) FOR [IsDeleted]
END";
            CallCmd(sql);
            AddAction("Part 1 Relations  created ✔");


            sql = @"

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankChecks_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankChecks]'))
ALTER TABLE [dbo].[BankChecks]  WITH NOCHECK ADD  CONSTRAINT [FK_BankChecks_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankChecks_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankChecks]'))
ALTER TABLE [dbo].[BankChecks] CHECK CONSTRAINT [FK_BankChecks_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankChecks_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankChecks]'))
ALTER TABLE [dbo].[BankChecks]  WITH NOCHECK ADD  CONSTRAINT [FK_BankChecks_tbl_casher_sessions] FOREIGN KEY([Session_Id], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankChecks_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankChecks]'))
ALTER TABLE [dbo].[BankChecks] CHECK CONSTRAINT [FK_BankChecks_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankChecks_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankChecks]'))
ALTER TABLE [dbo].[BankChecks]  WITH NOCHECK ADD  CONSTRAINT [FK_BankChecks_tbl_client_payments] FOREIGN KEY([PaymentId], [SysK])
REFERENCES [dbo].[tbl_client_payments] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankChecks_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankChecks]'))
ALTER TABLE [dbo].[BankChecks] CHECK CONSTRAINT [FK_BankChecks_tbl_client_payments]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankChecks_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankChecks]'))
ALTER TABLE [dbo].[BankChecks]  WITH NOCHECK ADD  CONSTRAINT [FK_BankChecks_tbl_clients] FOREIGN KEY([ClientId], [SysK])
REFERENCES [dbo].[tbl_clients] ([Id], [SysK])
";
            CallCmd(sql);
            AddAction("Part 2 Relations  created ✔");
            sql = @"

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankChecks_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankChecks]'))
ALTER TABLE [dbo].[BankChecks] CHECK CONSTRAINT [FK_BankChecks_tbl_clients]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankChecks_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankChecks]'))
ALTER TABLE [dbo].[BankChecks]  WITH NOCHECK ADD  CONSTRAINT [FK_BankChecks_tbl_users] FOREIGN KEY([CasherID], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankChecks_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankChecks]'))
ALTER TABLE [dbo].[BankChecks] CHECK CONSTRAINT [FK_BankChecks_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankTrxs_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankTrxs]'))
ALTER TABLE [dbo].[BankTrxs]  WITH NOCHECK ADD  CONSTRAINT [FK_BankTrxs_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankTrxs_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankTrxs]'))
ALTER TABLE [dbo].[BankTrxs] CHECK CONSTRAINT [FK_BankTrxs_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankTrxs_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankTrxs]'))
ALTER TABLE [dbo].[BankTrxs]  WITH NOCHECK ADD  CONSTRAINT [FK_BankTrxs_tbl_casher_sessions] FOREIGN KEY([Session_Id], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankTrxs_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankTrxs]'))
ALTER TABLE [dbo].[BankTrxs] CHECK CONSTRAINT [FK_BankTrxs_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankTrxs_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankTrxs]'))
ALTER TABLE [dbo].[BankTrxs]  WITH NOCHECK ADD  CONSTRAINT [FK_BankTrxs_tbl_client_payments] FOREIGN KEY([PaymentId], [SysK])
REFERENCES [dbo].[tbl_client_payments] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankTrxs_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankTrxs]'))
ALTER TABLE [dbo].[BankTrxs] CHECK CONSTRAINT [FK_BankTrxs_tbl_client_payments]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankTrxs_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankTrxs]'))
ALTER TABLE [dbo].[BankTrxs]  WITH NOCHECK ADD  CONSTRAINT [FK_BankTrxs_tbl_clients] FOREIGN KEY([ClientId], [SysK])
REFERENCES [dbo].[tbl_clients] ([Id], [SysK])";
            CallCmd(sql);
            AddAction("Part 3 Relations  created ✔");
            sql = @"
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankTrxs_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankTrxs]'))
ALTER TABLE [dbo].[BankTrxs] CHECK CONSTRAINT [FK_BankTrxs_tbl_clients]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankTrxs_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankTrxs]'))
ALTER TABLE [dbo].[BankTrxs]  WITH NOCHECK ADD  CONSTRAINT [FK_BankTrxs_tbl_users] FOREIGN KEY([CasherID], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_BankTrxs_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[BankTrxs]'))
ALTER TABLE [dbo].[BankTrxs] CHECK CONSTRAINT [FK_BankTrxs_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientAddresses_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientAddresses]'))
ALTER TABLE [dbo].[ClientAddresses]  WITH NOCHECK ADD  CONSTRAINT [FK_ClientAddresses_tbl_clients] FOREIGN KEY([ClientId], [SysK])
REFERENCES [dbo].[tbl_clients] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientAddresses_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientAddresses]'))
ALTER TABLE [dbo].[ClientAddresses] CHECK CONSTRAINT [FK_ClientAddresses_tbl_clients]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientPhones_ClientPhones]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientPhones]'))
ALTER TABLE [dbo].[ClientPhones]  WITH NOCHECK ADD  CONSTRAINT [FK_ClientPhones_ClientPhones] FOREIGN KEY([ClientId], [SysK])
REFERENCES [dbo].[tbl_clients] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientPhones_ClientPhones]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientPhones]'))
ALTER TABLE [dbo].[ClientPhones] CHECK CONSTRAINT [FK_ClientPhones_ClientPhones]
";
            CallCmd(sql);
            AddAction("Part 4 Relations  created ✔");
            sql = @"


IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts]  WITH NOCHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts]  WITH NOCHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_casher_sessions] FOREIGN KEY([SessionId], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts]  WITH NOCHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_client_payments] FOREIGN KEY([ClientPaymentId], [SysK])
REFERENCES [dbo].[tbl_client_payments] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_client_payments]
";
            CallCmd(sql);
            AddAction("Part 5 Relations  created ✔");
            sql = @"
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts]  WITH NOCHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_clients] FOREIGN KEY([ClientId], [SysK])
REFERENCES [dbo].[tbl_clients] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_clients]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts]  WITH NOCHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_users] FOREIGN KEY([UserId], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_DeliveryManSessions_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[DeliveryManSessions]'))
ALTER TABLE [dbo].[DeliveryManSessions]  WITH NOCHECK ADD  CONSTRAINT [FK_DeliveryManSessions_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_DeliveryManSessions_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[DeliveryManSessions]'))
ALTER TABLE [dbo].[DeliveryManSessions] CHECK CONSTRAINT [FK_DeliveryManSessions_tbl_branches]
";
            CallCmd(sql);
            AddAction("Part 6 Relations  created ✔");
            sql = @"
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_DeliveryManSessions_tbl_deliverymen]') AND parent_object_id = OBJECT_ID(N'[dbo].[DeliveryManSessions]'))
ALTER TABLE [dbo].[DeliveryManSessions]  WITH NOCHECK ADD  CONSTRAINT [FK_DeliveryManSessions_tbl_deliverymen] FOREIGN KEY([DeliveryManId], [SysK])
REFERENCES [dbo].[tbl_deliverymen] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_DeliveryManSessions_tbl_deliverymen]') AND parent_object_id = OBJECT_ID(N'[dbo].[DeliveryManSessions]'))
ALTER TABLE [dbo].[DeliveryManSessions] CHECK CONSTRAINT [FK_DeliveryManSessions_tbl_deliverymen]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_PermissionGroups_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[PermissionGroups]'))
ALTER TABLE [dbo].[PermissionGroups]  WITH NOCHECK ADD  CONSTRAINT [FK_PermissionGroups_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_PermissionGroups_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[PermissionGroups]'))
ALTER TABLE [dbo].[PermissionGroups] CHECK CONSTRAINT [FK_PermissionGroups_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Permissions_PermissionGroups]') AND parent_object_id = OBJECT_ID(N'[dbo].[Permissions]'))
ALTER TABLE [dbo].[Permissions]  WITH NOCHECK ADD  CONSTRAINT [FK_Permissions_PermissionGroups] FOREIGN KEY([GroupId], [SysK])
REFERENCES [dbo].[PermissionGroups] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Permissions_PermissionGroups]') AND parent_object_id = OBJECT_ID(N'[dbo].[Permissions]'))
ALTER TABLE [dbo].[Permissions] CHECK CONSTRAINT [FK_Permissions_PermissionGroups]
";
            CallCmd(sql);
            AddAction("Part 7 Relations  created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_Additions1]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
ALTER TABLE [dbo].[ProductAdditions]  WITH NOCHECK ADD  CONSTRAINT [FK_ProductAdditions_Additions1] FOREIGN KEY([AdditionId], [SysK])
REFERENCES [dbo].[tbl_product] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_Additions1]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
ALTER TABLE [dbo].[ProductAdditions] CHECK CONSTRAINT [FK_ProductAdditions_Additions1]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
ALTER TABLE [dbo].[ProductAdditions]  WITH NOCHECK ADD  CONSTRAINT [FK_ProductAdditions_tbl_product] FOREIGN KEY([ProductId], [SysK])
REFERENCES [dbo].[tbl_product] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
ALTER TABLE [dbo].[ProductAdditions] CHECK CONSTRAINT [FK_ProductAdditions_tbl_product]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_tbl_productAddition]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
ALTER TABLE [dbo].[ProductAdditions]  WITH NOCHECK ADD  CONSTRAINT [FK_ProductAdditions_tbl_productAddition] FOREIGN KEY([ProductAdditionId], [SysK])
REFERENCES [dbo].[tbl_product] ([Id], [SysK])";
            CallCmd(sql);
            AddAction("Part 8 Relations  created ✔");

            sql = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_tbl_productAddition]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
ALTER TABLE [dbo].[ProductAdditions] CHECK CONSTRAINT [FK_ProductAdditions_tbl_productAddition]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_RoomDevices_Rooms]') AND parent_object_id = OBJECT_ID(N'[dbo].[RoomDevices]'))
ALTER TABLE [dbo].[RoomDevices]  WITH NOCHECK ADD  CONSTRAINT [FK_RoomDevices_Rooms] FOREIGN KEY([RoomId], [SysK])
REFERENCES [dbo].[Rooms] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_RoomDevices_Rooms]') AND parent_object_id = OBJECT_ID(N'[dbo].[RoomDevices]'))
ALTER TABLE [dbo].[RoomDevices] CHECK CONSTRAINT [FK_RoomDevices_Rooms]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TablesCategories_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[TablesCategories]'))
ALTER TABLE [dbo].[TablesCategories]  WITH NOCHECK ADD  CONSTRAINT [FK_TablesCategories_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TablesCategories_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[TablesCategories]'))
ALTER TABLE [dbo].[TablesCategories] CHECK CONSTRAINT [FK_TablesCategories_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_attendance_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_attendance]'))
ALTER TABLE [dbo].[tbl_attendance]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_attendance_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_attendance_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_attendance]'))
ALTER TABLE [dbo].[tbl_attendance] CHECK CONSTRAINT [FK_tbl_attendance_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_attendance_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_attendance]'))
ALTER TABLE [dbo].[tbl_attendance]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_attendance_tbl_employees] FOREIGN KEY([EmployeeId], [SysK])
REFERENCES [dbo].[tbl_employees] ([Id], [SysK])
";
            CallCmd(sql);
            AddAction("Part 9 Relations  created ✔");

            sql = @"
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_attendance_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_attendance]'))
ALTER TABLE [dbo].[tbl_attendance] CHECK CONSTRAINT [FK_tbl_attendance_tbl_employees]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_attendance_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_attendance]'))
ALTER TABLE [dbo].[tbl_attendance]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_attendance_tbl_users] FOREIGN KEY([UserId], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_attendance_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_attendance]'))
ALTER TABLE [dbo].[tbl_attendance] CHECK CONSTRAINT [FK_tbl_attendance_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_box_inout_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_box_inout]'))
ALTER TABLE [dbo].[tbl_box_inout]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_box_inout_tbl_casher_sessions] FOREIGN KEY([Session_Id], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_box_inout_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_box_inout]'))
ALTER TABLE [dbo].[tbl_box_inout] CHECK CONSTRAINT [FK_tbl_box_inout_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_branches_tbl_Company]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_branches]'))
ALTER TABLE [dbo].[tbl_branches]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_branches_tbl_Company] FOREIGN KEY([company_Id], [SysK])
REFERENCES [dbo].[tbl_Company] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_branches_tbl_Company]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_branches]'))
ALTER TABLE [dbo].[tbl_branches] CHECK CONSTRAINT [FK_tbl_branches_tbl_Company]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_casher_sessions_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]'))
ALTER TABLE [dbo].[tbl_casher_sessions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_casher_sessions_tbl_branches] FOREIGN KEY([Branch_Id], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_casher_sessions_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]'))
ALTER TABLE [dbo].[tbl_casher_sessions] CHECK CONSTRAINT [FK_tbl_casher_sessions_tbl_branches]
";
            CallCmd(sql);
            AddAction("Part 10 Relations  created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_casher_sessions_tbl_cashier_machines]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]'))
ALTER TABLE [dbo].[tbl_casher_sessions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_casher_sessions_tbl_cashier_machines] FOREIGN KEY([CacherMachineId], [SysK])
REFERENCES [dbo].[tbl_cashier_machines] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_casher_sessions_tbl_cashier_machines]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]'))
ALTER TABLE [dbo].[tbl_casher_sessions] CHECK CONSTRAINT [FK_tbl_casher_sessions_tbl_cashier_machines]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_casher_sessions_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]'))
ALTER TABLE [dbo].[tbl_casher_sessions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_casher_sessions_tbl_users] FOREIGN KEY([Casher_Id], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_casher_sessions_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]'))
ALTER TABLE [dbo].[tbl_casher_sessions] CHECK CONSTRAINT [FK_tbl_casher_sessions_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_cashier_machines_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]'))
ALTER TABLE [dbo].[tbl_cashier_machines]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_cashier_machines_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_cashier_machines_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]'))
ALTER TABLE [dbo].[tbl_cashier_machines] CHECK CONSTRAINT [FK_tbl_cashier_machines_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_categories_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_categories]'))
ALTER TABLE [dbo].[tbl_categories]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_categories_tbl_branches] FOREIGN KEY([branch_id], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_categories_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_categories]'))
ALTER TABLE [dbo].[tbl_categories] CHECK CONSTRAINT [FK_tbl_categories_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_CategoriesGroupItem_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_CategoriesGroupItem]'))
ALTER TABLE [dbo].[tbl_CategoriesGroupItem]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_CategoriesGroupItem_tbl_categories] FOREIGN KEY([CategoryId], [SysK])
REFERENCES [dbo].[tbl_categories] ([Id], [SysK])
";
            CallCmd(sql);
            AddAction("Part 11 Relations  created ✔");

            sql = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_CategoriesGroupItem_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_CategoriesGroupItem]'))
ALTER TABLE [dbo].[tbl_CategoriesGroupItem] CHECK CONSTRAINT [FK_tbl_CategoriesGroupItem_tbl_categories]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_CategoriesGroupItem_tbl_CategoriesGroup]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_CategoriesGroupItem]'))
ALTER TABLE [dbo].[tbl_CategoriesGroupItem]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_CategoriesGroupItem_tbl_CategoriesGroup] FOREIGN KEY([GroupId], [SysK])
REFERENCES [dbo].[tbl_CategoriesGroup] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_CategoriesGroupItem_tbl_CategoriesGroup]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_CategoriesGroupItem]'))
ALTER TABLE [dbo].[tbl_CategoriesGroupItem] CHECK CONSTRAINT [FK_tbl_CategoriesGroupItem_tbl_CategoriesGroup]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_CategoryPrinter_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_CategoryPrinter]'))
ALTER TABLE [dbo].[tbl_CategoryPrinter]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_CategoryPrinter_tbl_categories] FOREIGN KEY([CategoryId], [SysK])
REFERENCES [dbo].[tbl_categories] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_CategoryPrinter_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_CategoryPrinter]'))
ALTER TABLE [dbo].[tbl_CategoryPrinter] CHECK CONSTRAINT [FK_tbl_CategoryPrinter_tbl_categories]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_client_payments_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_client_payments]'))
ALTER TABLE [dbo].[tbl_client_payments]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_client_payments_tbl_casher_sessions] FOREIGN KEY([Session_Id], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_client_payments_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_client_payments]'))
ALTER TABLE [dbo].[tbl_client_payments] CHECK CONSTRAINT [FK_tbl_client_payments_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_client_payments_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_client_payments]'))
ALTER TABLE [dbo].[tbl_client_payments]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_client_payments_tbl_clients] FOREIGN KEY([Client_Id], [SysK])
REFERENCES [dbo].[tbl_clients] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_client_payments_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_client_payments]'))
ALTER TABLE [dbo].[tbl_client_payments] CHECK CONSTRAINT [FK_tbl_client_payments_tbl_clients]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_client_payments_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_client_payments]'))
ALTER TABLE [dbo].[tbl_client_payments]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_client_payments_tbl_users] FOREIGN KEY([Casher_Id], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])
";
            CallCmd(sql);
            AddAction("Part 12 Relations  created ✔");

            sql = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_client_payments_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_client_payments]'))
ALTER TABLE [dbo].[tbl_client_payments] CHECK CONSTRAINT [FK_tbl_client_payments_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_clients_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_clients]'))
ALTER TABLE [dbo].[tbl_clients]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_clients_tbl_branches] FOREIGN KEY([branch_id], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_clients_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_clients]'))
ALTER TABLE [dbo].[tbl_clients] CHECK CONSTRAINT [FK_tbl_clients_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_component_tbl_ComponentCategories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_component]'))
ALTER TABLE [dbo].[tbl_component]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_component_tbl_ComponentCategories] FOREIGN KEY([CategoryId], [SysK])
REFERENCES [dbo].[tbl_ComponentCategories] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_component_tbl_ComponentCategories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_component]'))
ALTER TABLE [dbo].[tbl_component] CHECK CONSTRAINT [FK_tbl_component_tbl_ComponentCategories]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_component_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_component]'))
ALTER TABLE [dbo].[tbl_component]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_component_tbl_units] FOREIGN KEY([UnitId], [SysK])
REFERENCES [dbo].[tbl_units] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_component_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_component]'))
ALTER TABLE [dbo].[tbl_component] CHECK CONSTRAINT [FK_tbl_component_tbl_units]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employee_advences_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employee_advences]'))
ALTER TABLE [dbo].[tbl_employee_advences]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employee_advences_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employee_advences_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employee_advences]'))
ALTER TABLE [dbo].[tbl_employee_advences] CHECK CONSTRAINT [FK_tbl_employee_advences_tbl_branches]
";
            CallCmd(sql);
            AddAction("Part 13 Relations  created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employee_advences_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employee_advences]'))
ALTER TABLE [dbo].[tbl_employee_advences]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employee_advences_tbl_casher_sessions] FOREIGN KEY([SessionId], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employee_advences_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employee_advences]'))
ALTER TABLE [dbo].[tbl_employee_advences] CHECK CONSTRAINT [FK_tbl_employee_advences_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employee_advences_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employee_advences]'))
ALTER TABLE [dbo].[tbl_employee_advences]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employee_advences_tbl_employees] FOREIGN KEY([EmployeeId], [SysK])
REFERENCES [dbo].[tbl_employees] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employee_advences_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employee_advences]'))
ALTER TABLE [dbo].[tbl_employee_advences] CHECK CONSTRAINT [FK_tbl_employee_advences_tbl_employees]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employee_advences_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employee_advences]'))
ALTER TABLE [dbo].[tbl_employee_advences]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employee_advences_tbl_users] FOREIGN KEY([UserId], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employee_advences_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employee_advences]'))
ALTER TABLE [dbo].[tbl_employee_advences] CHECK CONSTRAINT [FK_tbl_employee_advences_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees]'))
ALTER TABLE [dbo].[tbl_employees]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_tbl_branches] FOREIGN KEY([BranchID], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees]'))
ALTER TABLE [dbo].[tbl_employees] CHECK CONSTRAINT [FK_tbl_employees_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumption_details_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumption_details]'))
ALTER TABLE [dbo].[tbl_employees_consumption_details]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_consumption_details_tbl_component] FOREIGN KEY([ComponentId], [SysK])
REFERENCES [dbo].[tbl_component] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumption_details_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumption_details]'))
ALTER TABLE [dbo].[tbl_employees_consumption_details] CHECK CONSTRAINT [FK_tbl_employees_consumption_details_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumption_details_tbl_employees_consumptions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumption_details]'))
ALTER TABLE [dbo].[tbl_employees_consumption_details]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_consumption_details_tbl_employees_consumptions] FOREIGN KEY([ConsumptionId], [SysK])
REFERENCES [dbo].[tbl_employees_consumptions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumption_details_tbl_employees_consumptions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumption_details]'))
ALTER TABLE [dbo].[tbl_employees_consumption_details] CHECK CONSTRAINT [FK_tbl_employees_consumption_details_tbl_employees_consumptions]
";
            CallCmd(sql);
            AddAction("Part 14 Relations  created ✔");

            sql = @"
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumption_details_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumption_details]'))
ALTER TABLE [dbo].[tbl_employees_consumption_details]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_consumption_details_tbl_product] FOREIGN KEY([ProductId], [SysK])
REFERENCES [dbo].[tbl_product] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumption_details_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumption_details]'))
ALTER TABLE [dbo].[tbl_employees_consumption_details] CHECK CONSTRAINT [FK_tbl_employees_consumption_details_tbl_product]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumption_details_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumption_details]'))
ALTER TABLE [dbo].[tbl_employees_consumption_details]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_consumption_details_tbl_units] FOREIGN KEY([UnitId], [SysK])
REFERENCES [dbo].[tbl_units] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumption_details_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumption_details]'))
ALTER TABLE [dbo].[tbl_employees_consumption_details] CHECK CONSTRAINT [FK_tbl_employees_consumption_details_tbl_units]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumptions_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumptions]'))
ALTER TABLE [dbo].[tbl_employees_consumptions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_consumptions_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumptions_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumptions]'))
ALTER TABLE [dbo].[tbl_employees_consumptions] CHECK CONSTRAINT [FK_tbl_employees_consumptions_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumptions_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumptions]'))
ALTER TABLE [dbo].[tbl_employees_consumptions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_consumptions_tbl_casher_sessions] FOREIGN KEY([SessionId], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumptions_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumptions]'))
ALTER TABLE [dbo].[tbl_employees_consumptions] CHECK CONSTRAINT [FK_tbl_employees_consumptions_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumptions_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumptions]'))
ALTER TABLE [dbo].[tbl_employees_consumptions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_consumptions_tbl_employees] FOREIGN KEY([EmployeeId], [SysK])
REFERENCES [dbo].[tbl_employees] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumptions_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumptions]'))
ALTER TABLE [dbo].[tbl_employees_consumptions] CHECK CONSTRAINT [FK_tbl_employees_consumptions_tbl_employees]


IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumptions_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumptions]'))
ALTER TABLE [dbo].[tbl_employees_consumptions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_consumptions_tbl_users] FOREIGN KEY([CasherId], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])
";
            CallCmd(sql);
            AddAction("Part 15 Relations  created ✔");

            sql = @"
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_consumptions_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumptions]'))
ALTER TABLE [dbo].[tbl_employees_consumptions] CHECK CONSTRAINT [FK_tbl_employees_consumptions_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_payments_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]'))
ALTER TABLE [dbo].[tbl_employees_payments]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_payments_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_payments_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]'))
ALTER TABLE [dbo].[tbl_employees_payments] CHECK CONSTRAINT [FK_tbl_employees_payments_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_payments_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]'))
ALTER TABLE [dbo].[tbl_employees_payments]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_payments_tbl_casher_sessions] FOREIGN KEY([SessionId], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_payments_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]'))
ALTER TABLE [dbo].[tbl_employees_payments] CHECK CONSTRAINT [FK_tbl_employees_payments_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_payments_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]'))
ALTER TABLE [dbo].[tbl_employees_payments]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_payments_tbl_employees] FOREIGN KEY([EmployeeId], [SysK])
REFERENCES [dbo].[tbl_employees] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_payments_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]'))
ALTER TABLE [dbo].[tbl_employees_payments] CHECK CONSTRAINT [FK_tbl_employees_payments_tbl_employees]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_payments_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]'))
ALTER TABLE [dbo].[tbl_employees_payments]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_employees_payments_tbl_users] FOREIGN KEY([UserId], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_payments_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]'))
ALTER TABLE [dbo].[tbl_employees_payments] CHECK CONSTRAINT [FK_tbl_employees_payments_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_expences_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_expences]'))
ALTER TABLE [dbo].[tbl_expences]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_expences_tbl_casher_sessions] FOREIGN KEY([Session_Id], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_expences_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_expences]'))
ALTER TABLE [dbo].[tbl_expences] CHECK CONSTRAINT [FK_tbl_expences_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_expences_tbl_expences_sides]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_expences]'))
ALTER TABLE [dbo].[tbl_expences]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_expences_tbl_expences_sides] FOREIGN KEY([SideId], [SysK])
REFERENCES [dbo].[tbl_expences_sides] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_expences_tbl_expences_sides]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_expences]'))
ALTER TABLE [dbo].[tbl_expences] CHECK CONSTRAINT [FK_tbl_expences_tbl_expences_sides]
";
            CallCmd(sql);
            AddAction("Part 16 Relations  created ✔");

            sql = @"
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_expences_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_expences]'))
ALTER TABLE [dbo].[tbl_expences]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_expences_tbl_users] FOREIGN KEY([Casher_Id], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_expences_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_expences]'))
ALTER TABLE [dbo].[tbl_expences] CHECK CONSTRAINT [FK_tbl_expences_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Inventory_adjustment_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Inventory_adjustment]'))
ALTER TABLE [dbo].[tbl_Inventory_adjustment]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_Inventory_adjustment_tbl_stores] FOREIGN KEY([storeId], [SysK])
REFERENCES [dbo].[tbl_stores] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Inventory_adjustment_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Inventory_adjustment]'))
ALTER TABLE [dbo].[tbl_Inventory_adjustment] CHECK CONSTRAINT [FK_tbl_Inventory_adjustment_tbl_stores]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Inventory_adjustment_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Inventory_adjustment]'))
ALTER TABLE [dbo].[tbl_Inventory_adjustment]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_Inventory_adjustment_tbl_users] FOREIGN KEY([user_id], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Inventory_adjustment_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Inventory_adjustment]'))
ALTER TABLE [dbo].[tbl_Inventory_adjustment] CHECK CONSTRAINT [FK_tbl_Inventory_adjustment_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_inventory_details_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_inventory_details]'))
ALTER TABLE [dbo].[tbl_inventory_details]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_inventory_details_tbl_component] FOREIGN KEY([ComponentId], [SysK])
REFERENCES [dbo].[tbl_component] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_inventory_details_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_inventory_details]'))
ALTER TABLE [dbo].[tbl_inventory_details] CHECK CONSTRAINT [FK_tbl_inventory_details_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_inventory_details_tbl_Inventory_adjustment]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_inventory_details]'))
ALTER TABLE [dbo].[tbl_inventory_details]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_inventory_details_tbl_Inventory_adjustment] FOREIGN KEY([inventory_Id], [SysK])
REFERENCES [dbo].[tbl_Inventory_adjustment] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_inventory_details_tbl_Inventory_adjustment]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_inventory_details]'))
ALTER TABLE [dbo].[tbl_inventory_details] CHECK CONSTRAINT [FK_tbl_inventory_details_tbl_Inventory_adjustment]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_inventory_details_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_inventory_details]'))
ALTER TABLE [dbo].[tbl_inventory_details]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_inventory_details_tbl_product] FOREIGN KEY([ProductId], [SysK])
REFERENCES [dbo].[tbl_product] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_inventory_details_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_inventory_details]'))
ALTER TABLE [dbo].[tbl_inventory_details] CHECK CONSTRAINT [FK_tbl_inventory_details_tbl_product]
";
            CallCmd(sql);
            AddAction("Part 17 Relations  created ✔");


            sql = @"
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Log_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Log]'))
ALTER TABLE [dbo].[tbl_Log]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_Log_tbl_users] FOREIGN KEY([User_Id], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Log_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Log]'))
ALTER TABLE [dbo].[tbl_Log] CHECK CONSTRAINT [FK_tbl_Log_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_manufactoring_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring] CHECK CONSTRAINT [FK_tbl_manufactoring_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_manufactoring_tbl_employees] FOREIGN KEY([EmployeeId], [SysK])
REFERENCES [dbo].[tbl_employees] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring] CHECK CONSTRAINT [FK_tbl_manufactoring_tbl_employees]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_manufactoring_tbl_users] FOREIGN KEY([UserId], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring] CHECK CONSTRAINT [FK_tbl_manufactoring_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_component] FOREIGN KEY([ComponentId], [SysK])
REFERENCES [dbo].[tbl_component] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components] CHECK CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_component]
";
            CallCmd(sql);
            AddAction("Part 18 Relations  created ✔");

            sql = @"
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_manufactoring]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_manufactoring] FOREIGN KEY([ManufactoringId], [SysK])
REFERENCES [dbo].[tbl_manufactoring] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_manufactoring]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components] CHECK CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_manufactoring]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_units] FOREIGN KEY([UnitId], [SysK])
REFERENCES [dbo].[tbl_units] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components] CHECK CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_units]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_component] FOREIGN KEY([ComponentId], [SysK])
REFERENCES [dbo].[tbl_component] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components] CHECK CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_manufactoring]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_manufactoring] FOREIGN KEY([ManufactoringId], [SysK])
REFERENCES [dbo].[tbl_manufactoring] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_manufactoring]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components] CHECK CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_manufactoring]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_units] FOREIGN KEY([UnitId], [SysK])
REFERENCES [dbo].[tbl_units] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components] CHECK CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_units]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafes_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]'))
ALTER TABLE [dbo].[tbl_MoneySafes]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_MoneySafes_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])
";
            CallCmd(sql);
            AddAction("Part 19 Relations  created ✔");

            sql = @"
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafes_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]'))
ALTER TABLE [dbo].[tbl_MoneySafes] CHECK CONSTRAINT [FK_tbl_MoneySafes_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_casher_sessions] FOREIGN KEY([SessionId], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_cashier_machines]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_cashier_machines] FOREIGN KEY([CasherMachineId], [SysK])
REFERENCES [dbo].[tbl_cashier_machines] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_cashier_machines]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_cashier_machines]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints] FOREIGN KEY([ConstraintId], [SysK])
REFERENCES [dbo].[tbl_MoneySafeConstraints] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_MoneySafes] FOREIGN KEY([SafeId], [SysK])
REFERENCES [dbo].[tbl_MoneySafes] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_MoneySafes]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_prizes_punishments_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_prizes_punishments]'))
ALTER TABLE [dbo].[tbl_prizes_punishments]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_prizes_punishments_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_prizes_punishments_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_prizes_punishments]'))
ALTER TABLE [dbo].[tbl_prizes_punishments] CHECK CONSTRAINT [FK_tbl_prizes_punishments_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_prizes_punishments_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_prizes_punishments]'))
ALTER TABLE [dbo].[tbl_prizes_punishments]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_prizes_punishments_tbl_casher_sessions] FOREIGN KEY([SessionId], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])
";
            CallCmd(sql);
            AddAction("Part 20 Relations  created ✔");

            sql = @"
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_prizes_punishments_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_prizes_punishments]'))
ALTER TABLE [dbo].[tbl_prizes_punishments] CHECK CONSTRAINT [FK_tbl_prizes_punishments_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_prizes_punishments_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_prizes_punishments]'))
ALTER TABLE [dbo].[tbl_prizes_punishments]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_prizes_punishments_tbl_employees] FOREIGN KEY([EmployeeId], [SysK])
REFERENCES [dbo].[tbl_employees] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_prizes_punishments_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_prizes_punishments]'))
ALTER TABLE [dbo].[tbl_prizes_punishments] CHECK CONSTRAINT [FK_tbl_prizes_punishments_tbl_employees]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_prizes_punishments_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_prizes_punishments]'))
ALTER TABLE [dbo].[tbl_prizes_punishments]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_prizes_punishments_tbl_users] FOREIGN KEY([UserId], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_prizes_punishments_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_prizes_punishments]'))
ALTER TABLE [dbo].[tbl_prizes_punishments] CHECK CONSTRAINT [FK_tbl_prizes_punishments_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
ALTER TABLE [dbo].[tbl_product]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_product_tbl_categories] FOREIGN KEY([Category_Id], [SysK])
REFERENCES [dbo].[tbl_categories] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
ALTER TABLE [dbo].[tbl_product] CHECK CONSTRAINT [FK_tbl_product_tbl_categories]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_products_parents]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
ALTER TABLE [dbo].[tbl_product]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_product_tbl_products_parents] FOREIGN KEY([parent_Id], [SysK])
REFERENCES [dbo].[tbl_products_parents] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_products_parents]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
ALTER TABLE [dbo].[tbl_product] CHECK CONSTRAINT [FK_tbl_product_tbl_products_parents]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_sizes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
ALTER TABLE [dbo].[tbl_product]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_product_tbl_sizes] FOREIGN KEY([size_Id], [SysK])
REFERENCES [dbo].[tbl_sizes] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_sizes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
ALTER TABLE [dbo].[tbl_product] CHECK CONSTRAINT [FK_tbl_product_tbl_sizes]";
            CallCmd(sql);
            AddAction("new Relations  created ✔");

            sql = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
ALTER TABLE [dbo].[tbl_product]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_product_tbl_units] FOREIGN KEY([UnitId], [SysK])
REFERENCES [dbo].[tbl_units] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
ALTER TABLE [dbo].[tbl_product] CHECK CONSTRAINT [FK_tbl_product_tbl_units]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product_components]'))
ALTER TABLE [dbo].[tbl_product_components]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_product_components_tbl_component] FOREIGN KEY([Component_Id], [SysK])
REFERENCES [dbo].[tbl_component] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product_components]'))
ALTER TABLE [dbo].[tbl_product_components] CHECK CONSTRAINT [FK_tbl_product_components_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_components_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product_components]'))
ALTER TABLE [dbo].[tbl_product_components]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_product_components_tbl_product] FOREIGN KEY([Product_Id], [SysK])
REFERENCES [dbo].[tbl_product] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_components_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product_components]'))
ALTER TABLE [dbo].[tbl_product_components] CHECK CONSTRAINT [FK_tbl_product_components_tbl_product]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product_components]'))
ALTER TABLE [dbo].[tbl_product_components]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_product_components_tbl_units] FOREIGN KEY([UnitId], [SysK])
REFERENCES [dbo].[tbl_units] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product_components]'))
ALTER TABLE [dbo].[tbl_product_components] CHECK CONSTRAINT [FK_tbl_product_components_tbl_units]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_products_parents_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_products_parents]'))
ALTER TABLE [dbo].[tbl_products_parents]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_products_parents_tbl_categories] FOREIGN KEY([CategoryId], [SysK])
REFERENCES [dbo].[tbl_categories] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_products_parents_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_products_parents]'))
ALTER TABLE [dbo].[tbl_products_parents] CHECK CONSTRAINT [FK_tbl_products_parents_tbl_categories]
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;

            sql = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_productsPriceSegment_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]'))
ALTER TABLE [dbo].[tbl_productsPriceSegment]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_productsPriceSegment_tbl_product] FOREIGN KEY([ProductId], [SysK])
REFERENCES [dbo].[tbl_product] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_productsPriceSegment_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]'))
ALTER TABLE [dbo].[tbl_productsPriceSegment] CHECK CONSTRAINT [FK_tbl_productsPriceSegment_tbl_product]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_productsPriceSegment_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]'))
ALTER TABLE [dbo].[tbl_productsPriceSegment]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_productsPriceSegment_tbl_units] FOREIGN KEY([UnitId], [SysK])
REFERENCES [dbo].[tbl_units] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_productsPriceSegment_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]'))
ALTER TABLE [dbo].[tbl_productsPriceSegment] CHECK CONSTRAINT [FK_tbl_productsPriceSegment_tbl_units]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Purchase_Bill_Transactions_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Purchase_Bill_Transactions]'))
ALTER TABLE [dbo].[tbl_Purchase_Bill_Transactions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_Purchase_Bill_Transactions_tbl_component] FOREIGN KEY([Component_Id], [SysK])
REFERENCES [dbo].[tbl_component] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Purchase_Bill_Transactions_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Purchase_Bill_Transactions]'))
ALTER TABLE [dbo].[tbl_Purchase_Bill_Transactions] CHECK CONSTRAINT [FK_tbl_Purchase_Bill_Transactions_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Purchase_Bill_Transactions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Purchase_Bill_Transactions]'))
ALTER TABLE [dbo].[tbl_Purchase_Bill_Transactions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_Purchase_Bill_Transactions_tbl_product] FOREIGN KEY([ItemId], [SysK])
REFERENCES [dbo].[tbl_product] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Purchase_Bill_Transactions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Purchase_Bill_Transactions]'))
ALTER TABLE [dbo].[tbl_Purchase_Bill_Transactions] CHECK CONSTRAINT [FK_tbl_Purchase_Bill_Transactions_tbl_product]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Purchase_Bill_Transactions_tbl_purchase_bills]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Purchase_Bill_Transactions]'))
ALTER TABLE [dbo].[tbl_Purchase_Bill_Transactions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_Purchase_Bill_Transactions_tbl_purchase_bills] FOREIGN KEY([Bill_Id], [SysK])
REFERENCES [dbo].[tbl_purchase_bills] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Purchase_Bill_Transactions_tbl_purchase_bills]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Purchase_Bill_Transactions]'))
ALTER TABLE [dbo].[tbl_Purchase_Bill_Transactions] CHECK CONSTRAINT [FK_tbl_Purchase_Bill_Transactions_tbl_purchase_bills]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Purchase_Bill_Transactions_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Purchase_Bill_Transactions]'))
ALTER TABLE [dbo].[tbl_Purchase_Bill_Transactions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_Purchase_Bill_Transactions_tbl_units] FOREIGN KEY([UnitId], [SysK])
REFERENCES [dbo].[tbl_units] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Purchase_Bill_Transactions_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Purchase_Bill_Transactions]'))
ALTER TABLE [dbo].[tbl_Purchase_Bill_Transactions] CHECK CONSTRAINT [FK_tbl_Purchase_Bill_Transactions_tbl_units]
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;

            sql = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_purchase_bills_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_purchase_bills]'))
ALTER TABLE [dbo].[tbl_purchase_bills]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_purchase_bills_tbl_branches] FOREIGN KEY([Branch_Id], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_purchase_bills_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_purchase_bills]'))
ALTER TABLE [dbo].[tbl_purchase_bills] CHECK CONSTRAINT [FK_tbl_purchase_bills_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_purchase_bills_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_purchase_bills]'))
ALTER TABLE [dbo].[tbl_purchase_bills]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_purchase_bills_tbl_casher_sessions] FOREIGN KEY([Session_Id], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_purchase_bills_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_purchase_bills]'))
ALTER TABLE [dbo].[tbl_purchase_bills] CHECK CONSTRAINT [FK_tbl_purchase_bills_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_purchase_bills_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_purchase_bills]'))
ALTER TABLE [dbo].[tbl_purchase_bills]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_purchase_bills_tbl_clients] FOREIGN KEY([Client_Id], [SysK])
REFERENCES [dbo].[tbl_clients] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_purchase_bills_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_purchase_bills]'))
ALTER TABLE [dbo].[tbl_purchase_bills] CHECK CONSTRAINT [FK_tbl_purchase_bills_tbl_clients]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_purchase_bills_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_purchase_bills]'))
ALTER TABLE [dbo].[tbl_purchase_bills]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_purchase_bills_tbl_stores] FOREIGN KEY([Store_Id], [SysK])
REFERENCES [dbo].[tbl_stores] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_purchase_bills_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_purchase_bills]'))
ALTER TABLE [dbo].[tbl_purchase_bills] CHECK CONSTRAINT [FK_tbl_purchase_bills_tbl_stores]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_purchase_bills_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_purchase_bills]'))
ALTER TABLE [dbo].[tbl_purchase_bills]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_purchase_bills_tbl_users] FOREIGN KEY([casher_Id], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_purchase_bills_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_purchase_bills]'))
ALTER TABLE [dbo].[tbl_purchase_bills] CHECK CONSTRAINT [FK_tbl_purchase_bills_tbl_users]
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;

            sql = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Reservations_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Reservations]'))
ALTER TABLE [dbo].[tbl_Reservations]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_Reservations_tbl_branches] FOREIGN KEY([branchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Reservations_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Reservations]'))
ALTER TABLE [dbo].[tbl_Reservations] CHECK CONSTRAINT [FK_tbl_Reservations_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Reservations_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Reservations]'))
ALTER TABLE [dbo].[tbl_Reservations]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_Reservations_tbl_clients] FOREIGN KEY([ClientId], [SysK])
REFERENCES [dbo].[tbl_clients] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Reservations_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Reservations]'))
ALTER TABLE [dbo].[tbl_Reservations] CHECK CONSTRAINT [FK_tbl_Reservations_tbl_clients]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_salary_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_salary]'))
ALTER TABLE [dbo].[tbl_salary]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_salary_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_salary_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_salary]'))
ALTER TABLE [dbo].[tbl_salary] CHECK CONSTRAINT [FK_tbl_salary_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_salary_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_salary]'))
ALTER TABLE [dbo].[tbl_salary]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_salary_tbl_casher_sessions] FOREIGN KEY([SessionId], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_salary_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_salary]'))
ALTER TABLE [dbo].[tbl_salary] CHECK CONSTRAINT [FK_tbl_salary_tbl_casher_sessions]
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;

            sql = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_salary_tbl_expences]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_salary]'))
ALTER TABLE [dbo].[tbl_salary]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_salary_tbl_expences] FOREIGN KEY([EmployeeId], [SysK])
REFERENCES [dbo].[tbl_employees] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_salary_tbl_expences]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_salary]'))
ALTER TABLE [dbo].[tbl_salary] CHECK CONSTRAINT [FK_tbl_salary_tbl_expences]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_salary_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_salary]'))
ALTER TABLE [dbo].[tbl_salary]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_salary_tbl_users] FOREIGN KEY([CacherId], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_salary_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_salary]'))
ALTER TABLE [dbo].[tbl_salary] CHECK CONSTRAINT [FK_tbl_salary_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_sale_bill_transactions_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]'))
ALTER TABLE [dbo].[tbl_sale_bill_transactions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_sale_bill_transactions_tbl_component] FOREIGN KEY([UnitId], [SysK])
REFERENCES [dbo].[tbl_units] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_sale_bill_transactions_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]'))
ALTER TABLE [dbo].[tbl_sale_bill_transactions] CHECK CONSTRAINT [FK_tbl_sale_bill_transactions_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_sale_bill_transactions_tbl_component1]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]'))
ALTER TABLE [dbo].[tbl_sale_bill_transactions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_sale_bill_transactions_tbl_component1] FOREIGN KEY([ComponentId], [SysK])
REFERENCES [dbo].[tbl_component] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_sale_bill_transactions_tbl_component1]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]'))
ALTER TABLE [dbo].[tbl_sale_bill_transactions] CHECK CONSTRAINT [FK_tbl_sale_bill_transactions_tbl_component1]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_sale_bill_transactions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]'))
ALTER TABLE [dbo].[tbl_sale_bill_transactions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_sale_bill_transactions_tbl_product] FOREIGN KEY([Product_Id], [SysK])
REFERENCES [dbo].[tbl_product] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_sale_bill_transactions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]'))
ALTER TABLE [dbo].[tbl_sale_bill_transactions] CHECK CONSTRAINT [FK_tbl_sale_bill_transactions_tbl_product]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_sale_bill_transactions_tbl_SaleBills]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]'))
ALTER TABLE [dbo].[tbl_sale_bill_transactions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_sale_bill_transactions_tbl_SaleBills] FOREIGN KEY([sale_bill_Id], [SysK])
REFERENCES [dbo].[tbl_SaleBills] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_sale_bill_transactions_tbl_SaleBills]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]'))
ALTER TABLE [dbo].[tbl_sale_bill_transactions] CHECK CONSTRAINT [FK_tbl_sale_bill_transactions_tbl_SaleBills]
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;

            sql = @"
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_RoomDevices]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_SaleBills_RoomDevices] FOREIGN KEY([DeviceId], [SysK])
REFERENCES [dbo].[RoomDevices] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_RoomDevices]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills] CHECK CONSTRAINT [FK_tbl_SaleBills_RoomDevices]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_SaleBills_tbl_casher_sessions] FOREIGN KEY([Session_Id], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills] CHECK CONSTRAINT [FK_tbl_SaleBills_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_SaleBills_tbl_clients] FOREIGN KEY([Client_Id], [SysK])
REFERENCES [dbo].[tbl_clients] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills] CHECK CONSTRAINT [FK_tbl_SaleBills_tbl_clients]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_deliverymen]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_SaleBills_tbl_deliverymen] FOREIGN KEY([DeliveryManId], [SysK])
REFERENCES [dbo].[tbl_deliverymen] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_deliverymen]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills] CHECK CONSTRAINT [FK_tbl_SaleBills_tbl_deliverymen]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_SalaCaptain]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_SaleBills_tbl_SalaCaptain] FOREIGN KEY([SalaCaptinId], [SysK])
REFERENCES [dbo].[tbl_SalaCaptain] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_SalaCaptain]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills] CHECK CONSTRAINT [FK_tbl_SaleBills_tbl_SalaCaptain]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_Tables]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_SaleBills_tbl_Tables] FOREIGN KEY([TableId], [SysK])
REFERENCES [dbo].[tbl_Tables] ([Id], [SysK])
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;
            sql = @"
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_Tables]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills] CHECK CONSTRAINT [FK_tbl_SaleBills_tbl_Tables]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_SaleBills_tbl_users] FOREIGN KEY([User_Id], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills] CHECK CONSTRAINT [FK_tbl_SaleBills_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_session_info_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_session_info]'))
ALTER TABLE [dbo].[tbl_session_info]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_session_info_tbl_casher_sessions] FOREIGN KEY([Session_Id], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_session_info_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_session_info]'))
ALTER TABLE [dbo].[tbl_session_info] CHECK CONSTRAINT [FK_tbl_session_info_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_open_balance_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_open_balance]'))
ALTER TABLE [dbo].[tbl_stock_open_balance]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_stock_open_balance_tbl_component] FOREIGN KEY([ComponentId], [SysK])
REFERENCES [dbo].[tbl_component] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_open_balance_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_open_balance]'))
ALTER TABLE [dbo].[tbl_stock_open_balance] CHECK CONSTRAINT [FK_tbl_stock_open_balance_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_open_balance_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_open_balance]'))
ALTER TABLE [dbo].[tbl_stock_open_balance]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_stock_open_balance_tbl_product] FOREIGN KEY([ProductId], [SysK])
REFERENCES [dbo].[tbl_product] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_open_balance_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_open_balance]'))
ALTER TABLE [dbo].[tbl_stock_open_balance] CHECK CONSTRAINT [FK_tbl_stock_open_balance_tbl_product]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_open_balance_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_open_balance]'))
ALTER TABLE [dbo].[tbl_stock_open_balance]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_stock_open_balance_tbl_stores] FOREIGN KEY([StoreId], [SysK])
REFERENCES [dbo].[tbl_stores] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_open_balance_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_open_balance]'))
ALTER TABLE [dbo].[tbl_stock_open_balance] CHECK CONSTRAINT [FK_tbl_stock_open_balance_tbl_stores]
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;
            sql = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_open_balance_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_open_balance]'))
ALTER TABLE [dbo].[tbl_stock_open_balance]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_stock_open_balance_tbl_units] FOREIGN KEY([UnitId], [SysK])
REFERENCES [dbo].[tbl_units] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_open_balance_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_open_balance]'))
ALTER TABLE [dbo].[tbl_stock_open_balance] CHECK CONSTRAINT [FK_tbl_stock_open_balance_tbl_units]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions]'))
ALTER TABLE [dbo].[tbl_stock_permissions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_tbl_branches] FOREIGN KEY([branch_id], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions]'))
ALTER TABLE [dbo].[tbl_stock_permissions] CHECK CONSTRAINT [FK_tbl_stock_permissions_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions]'))
ALTER TABLE [dbo].[tbl_stock_permissions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_tbl_stores] FOREIGN KEY([store_id], [SysK])
REFERENCES [dbo].[tbl_stores] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions]'))
ALTER TABLE [dbo].[tbl_stock_permissions] CHECK CONSTRAINT [FK_tbl_stock_permissions_tbl_stores]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_info_tbl_component] FOREIGN KEY([component_Id], [SysK])
REFERENCES [dbo].[tbl_component] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
ALTER TABLE [dbo].[tbl_stock_permissions_info] CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_info_tbl_product] FOREIGN KEY([ItemId], [SysK])
REFERENCES [dbo].[tbl_product] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
ALTER TABLE [dbo].[tbl_stock_permissions_info] CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_product]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_stock_permissions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_info_tbl_stock_permissions] FOREIGN KEY([stock_permission_id], [SysK])
REFERENCES [dbo].[tbl_stock_permissions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_stock_permissions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
ALTER TABLE [dbo].[tbl_stock_permissions_info] CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_stock_permissions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_info_tbl_units] FOREIGN KEY([TrxUnitId], [SysK])
REFERENCES [dbo].[tbl_units] ([Id], [SysK])
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;

            sql = @"
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
ALTER TABLE [dbo].[tbl_stock_permissions_info] CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_units]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stores_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stores]'))
ALTER TABLE [dbo].[tbl_stores]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_stores_tbl_branches] FOREIGN KEY([branch_id], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stores_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stores]'))
ALTER TABLE [dbo].[tbl_stores] CHECK CONSTRAINT [FK_tbl_stores_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Tables_TablesCategories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Tables]'))
ALTER TABLE [dbo].[tbl_Tables]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_Tables_TablesCategories] FOREIGN KEY([TableCategoryId], [SysK])
REFERENCES [dbo].[TablesCategories] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Tables_TablesCategories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Tables]'))
ALTER TABLE [dbo].[tbl_Tables] CHECK CONSTRAINT [FK_tbl_Tables_TablesCategories]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Tables_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Tables]'))
ALTER TABLE [dbo].[tbl_Tables]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_Tables_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Tables_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Tables]'))
ALTER TABLE [dbo].[tbl_Tables] CHECK CONSTRAINT [FK_tbl_Tables_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_TablesReservations_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_TablesReservations]'))
ALTER TABLE [dbo].[tbl_TablesReservations]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_TablesReservations_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_TablesReservations_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_TablesReservations]'))
ALTER TABLE [dbo].[tbl_TablesReservations] CHECK CONSTRAINT [FK_tbl_TablesReservations_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_TablesReservations_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_TablesReservations]'))
ALTER TABLE [dbo].[tbl_TablesReservations]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_TablesReservations_tbl_clients] FOREIGN KEY([ClientId], [SysK])
REFERENCES [dbo].[tbl_clients] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_TablesReservations_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_TablesReservations]'))
ALTER TABLE [dbo].[tbl_TablesReservations] CHECK CONSTRAINT [FK_tbl_TablesReservations_tbl_clients]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_TablesReservations_tbl_Tables]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_TablesReservations]'))
ALTER TABLE [dbo].[tbl_TablesReservations]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_TablesReservations_tbl_Tables] FOREIGN KEY([TableId], [SysK])
REFERENCES [dbo].[tbl_Tables] ([Id], [SysK])
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;
            sql = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_TablesReservations_tbl_Tables]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_TablesReservations]'))
ALTER TABLE [dbo].[tbl_TablesReservations] CHECK CONSTRAINT [FK_tbl_TablesReservations_tbl_Tables]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_user_permissions_tbl_permissions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_user_permissions]'))
ALTER TABLE [dbo].[tbl_user_permissions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_user_permissions_tbl_permissions] FOREIGN KEY([Permission_Id], [SysK])
REFERENCES [dbo].[tbl_permissions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_user_permissions_tbl_permissions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_user_permissions]'))
ALTER TABLE [dbo].[tbl_user_permissions] CHECK CONSTRAINT [FK_tbl_user_permissions_tbl_permissions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_user_permissions_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_user_permissions]'))
ALTER TABLE [dbo].[tbl_user_permissions]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_user_permissions_tbl_users] FOREIGN KEY([User_Id], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_user_permissions_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_user_permissions]'))
ALTER TABLE [dbo].[tbl_user_permissions] CHECK CONSTRAINT [FK_tbl_user_permissions_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_users_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_users]'))
ALTER TABLE [dbo].[tbl_users]  WITH NOCHECK ADD  CONSTRAINT [FK_tbl_users_tbl_branches] FOREIGN KEY([branch_id], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_users_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_users]'))
ALTER TABLE [dbo].[tbl_users] CHECK CONSTRAINT [FK_tbl_users_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tble_stock_transfers_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tble_stock_transfers]'))
ALTER TABLE [dbo].[tble_stock_transfers]  WITH NOCHECK ADD  CONSTRAINT [FK_tble_stock_transfers_tbl_branches] FOREIGN KEY([branch_id], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tble_stock_transfers_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tble_stock_transfers]'))
ALTER TABLE [dbo].[tble_stock_transfers] CHECK CONSTRAINT [FK_tble_stock_transfers_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tble_stock_transfers_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[tble_stock_transfers]'))
ALTER TABLE [dbo].[tble_stock_transfers]  WITH NOCHECK ADD  CONSTRAINT [FK_tble_stock_transfers_tbl_stores] FOREIGN KEY([store_from_id], [SysK])
REFERENCES [dbo].[tbl_stores] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tble_stock_transfers_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[tble_stock_transfers]'))
ALTER TABLE [dbo].[tble_stock_transfers] CHECK CONSTRAINT [FK_tble_stock_transfers_tbl_stores]
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;

            sql = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tble_stock_transfers_tbl_stores1]') AND parent_object_id = OBJECT_ID(N'[dbo].[tble_stock_transfers]'))
ALTER TABLE [dbo].[tble_stock_transfers]  WITH NOCHECK ADD  CONSTRAINT [FK_tble_stock_transfers_tbl_stores1] FOREIGN KEY([store_to_id], [SysK])
REFERENCES [dbo].[tbl_stores] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tble_stock_transfers_tbl_stores1]') AND parent_object_id = OBJECT_ID(N'[dbo].[tble_stock_transfers]'))
ALTER TABLE [dbo].[tble_stock_transfers] CHECK CONSTRAINT [FK_tble_stock_transfers_tbl_stores1]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tble_stock_transfers_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tble_stock_transfers]'))
ALTER TABLE [dbo].[tble_stock_transfers]  WITH NOCHECK ADD  CONSTRAINT [FK_tble_stock_transfers_tbl_users] FOREIGN KEY([user_id], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tble_stock_transfers_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tble_stock_transfers]'))
ALTER TABLE [dbo].[tble_stock_transfers] CHECK CONSTRAINT [FK_tble_stock_transfers_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempSaleBills_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempSaleBills]'))
ALTER TABLE [dbo].[TempSaleBills]  WITH NOCHECK ADD  CONSTRAINT [FK_TempSaleBills_tbl_clients] FOREIGN KEY([Client_Id], [SysK])
REFERENCES [dbo].[tbl_clients] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempSaleBills_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempSaleBills]'))
ALTER TABLE [dbo].[TempSaleBills] CHECK CONSTRAINT [FK_TempSaleBills_tbl_clients]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempSaleBills_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempSaleBills]'))
ALTER TABLE [dbo].[TempSaleBills]  WITH NOCHECK ADD  CONSTRAINT [FK_TempSaleBills_tbl_users] FOREIGN KEY([User_Id], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempSaleBills_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempSaleBills]'))
ALTER TABLE [dbo].[TempSaleBills] CHECK CONSTRAINT [FK_TempSaleBills_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
ALTER TABLE [dbo].[TempTransactions]  WITH NOCHECK ADD  CONSTRAINT [FK_TempTransactions_tbl_component] FOREIGN KEY([ComponentId], [SysK])
REFERENCES [dbo].[tbl_component] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
ALTER TABLE [dbo].[TempTransactions] CHECK CONSTRAINT [FK_TempTransactions_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
ALTER TABLE [dbo].[TempTransactions]  WITH NOCHECK ADD  CONSTRAINT [FK_TempTransactions_tbl_product] FOREIGN KEY([Product_Id], [SysK])
REFERENCES [dbo].[tbl_product] ([Id], [SysK])
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;


            sql = @"
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
ALTER TABLE [dbo].[TempTransactions] CHECK CONSTRAINT [FK_TempTransactions_tbl_product]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
ALTER TABLE [dbo].[TempTransactions]  WITH NOCHECK ADD  CONSTRAINT [FK_TempTransactions_tbl_units] FOREIGN KEY([UnitId], [SysK])
REFERENCES [dbo].[tbl_units] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
ALTER TABLE [dbo].[TempTransactions] CHECK CONSTRAINT [FK_TempTransactions_tbl_units]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_TempSaleBills]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
ALTER TABLE [dbo].[TempTransactions]  WITH NOCHECK ADD  CONSTRAINT [FK_TempTransactions_TempSaleBills] FOREIGN KEY([tempsale_bill_Id], [SysK])
REFERENCES [dbo].[TempSaleBills] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_TempSaleBills]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
ALTER TABLE [dbo].[TempTransactions] CHECK CONSTRAINT [FK_TempTransactions_TempSaleBills]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_UsersPermissions_Permissions]') AND parent_object_id = OBJECT_ID(N'[dbo].[UsersPermissions]'))
ALTER TABLE [dbo].[UsersPermissions]  WITH NOCHECK ADD  CONSTRAINT [FK_UsersPermissions_Permissions] FOREIGN KEY([PermissionID], [SysK])
REFERENCES [dbo].[Permissions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_UsersPermissions_Permissions]') AND parent_object_id = OBJECT_ID(N'[dbo].[UsersPermissions]'))
ALTER TABLE [dbo].[UsersPermissions] CHECK CONSTRAINT [FK_UsersPermissions_Permissions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_UsersPermissions_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[UsersPermissions]'))
ALTER TABLE [dbo].[UsersPermissions]  WITH NOCHECK ADD  CONSTRAINT [FK_UsersPermissions_tbl_users] FOREIGN KEY([UserId], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_UsersPermissions_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[UsersPermissions]'))
ALTER TABLE [dbo].[UsersPermissions] CHECK CONSTRAINT [FK_UsersPermissions_tbl_users]";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;

            sql = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafes_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]'))
ALTER TABLE[dbo].[tbl_MoneySafes] WITH CHECK ADD CONSTRAINT[FK_tbl_MoneySafes_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES[dbo].[tbl_branches]
        ([Id], [SysK])

IF  EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafes_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]'))
ALTER TABLE[dbo].[tbl_MoneySafes]
        CHECK CONSTRAINT[FK_tbl_MoneySafes_tbl_branches]

IF NOT EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE[dbo].[tbl_MoneySafeTrxs] WITH CHECK ADD CONSTRAINT[FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints] FOREIGN KEY([ConstraintId], [SysK])
REFERENCES[dbo].[tbl_MoneySafeConstraints]
        ([Id], [SysK])

IF  EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE[dbo].[tbl_MoneySafeTrxs]
        CHECK CONSTRAINT[FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints]

IF NOT EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE[dbo].[tbl_MoneySafeTrxs] WITH CHECK ADD CONSTRAINT[FK_tbl_MoneySafeTrxs_tbl_MoneySafes] FOREIGN KEY([SafeId], [SysK])
REFERENCES[dbo].[tbl_MoneySafes]
        ([Id], [SysK])

IF  EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE[dbo].[tbl_MoneySafeTrxs]
        CHECK CONSTRAINT[FK_tbl_MoneySafeTrxs_tbl_MoneySafes]

IF NOT EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_box_inout]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE[dbo].[tbl_MoneySafeTrxs] WITH CHECK ADD CONSTRAINT[FK_tbl_MoneySafeTrxs_tbl_box_inout] FOREIGN KEY([BoxInOutId], [SysK])
REFERENCES[dbo].[tbl_box_inout]
        ([Id], [SysK])

IF  EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_box_inout]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE[dbo].[tbl_MoneySafeTrxs]
        CHECK CONSTRAINT[FK_MoneySafeTrx_tbl_box_inout]

IF NOT EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE[dbo].[tbl_MoneySafeTrxs] WITH CHECK ADD CONSTRAINT[FK_tbl_MoneySafeTrxs_tbl_casher_sessions] FOREIGN KEY([SessionId], [SysK])
REFERENCES[dbo].[tbl_casher_sessions] ([Id], [SysK])
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;

            sql = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_cashier_machines]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_cashier_machines] FOREIGN KEY([CasherMachineId], [SysK])
REFERENCES [dbo].[tbl_cashier_machines] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_cashier_machines]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_cashier_machines]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_client_payments] FOREIGN KEY([ClientPaymentId], [SysK])
REFERENCES [dbo].[tbl_client_payments] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_client_payments]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_expences]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_expences] FOREIGN KEY([ExpencesId], [SysK])
REFERENCES [dbo].[tbl_expences] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_expences]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_expences]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_purchase_bills]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_purchase_bills] FOREIGN KEY([PurchaseBillId], [SysK])
REFERENCES [dbo].[tbl_purchase_bills] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_purchase_bills]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_purchase_bills]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MoneySafeTrx_tbl_SaleBills]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_SaleBills] FOREIGN KEY([SaleBillId], [SysK])
REFERENCES [dbo].[tbl_SaleBills] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_SaleBills]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_SaleBills]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_users] FOREIGN KEY([UserId], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_users]

";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;

            sql = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MortalDetails_Mortals]') AND parent_object_id = OBJECT_ID(N'[dbo].[MortalDetails]'))
                            ALTER TABLE [dbo].[MortalDetails]  WITH CHECK ADD  CONSTRAINT [FK_MortalDetails_Mortals] FOREIGN KEY([MortalId], [SysK])
                            REFERENCES [dbo].[Mortals] ([Id], [SysK])

                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MortalDetails_Mortals]') AND parent_object_id = OBJECT_ID(N'[dbo].[MortalDetails]'))
                            ALTER TABLE [dbo].[MortalDetails] CHECK CONSTRAINT [FK_MortalDetails_Mortals]

                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MortalDetails_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[MortalDetails]'))
                            ALTER TABLE [dbo].[MortalDetails]  WITH CHECK ADD  CONSTRAINT [FK_MortalDetails_tbl_component] FOREIGN KEY([ComponentId], [SysK])
                            REFERENCES [dbo].[tbl_component] ([Id], [SysK])

                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MortalDetails_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[MortalDetails]'))
                            ALTER TABLE [dbo].[MortalDetails] CHECK CONSTRAINT [FK_MortalDetails_tbl_component]

                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MortalDetails_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[MortalDetails]'))
                            ALTER TABLE [dbo].[MortalDetails]  WITH CHECK ADD  CONSTRAINT [FK_MortalDetails_tbl_product] FOREIGN KEY([ProductId], [SysK])
                            REFERENCES [dbo].[tbl_product] ([Id], [SysK])

                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MortalDetails_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[MortalDetails]'))
                            ALTER TABLE [dbo].[MortalDetails] CHECK CONSTRAINT [FK_MortalDetails_tbl_product]

                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Mortals_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[Mortals]'))
                            ALTER TABLE [dbo].[Mortals]  WITH CHECK ADD  CONSTRAINT [FK_Mortals_tbl_stores] FOREIGN KEY([storeId], [SysK])
                            REFERENCES [dbo].[tbl_stores] ([Id], [SysK])

                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Mortals_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[Mortals]'))
                            ALTER TABLE [dbo].[Mortals] CHECK CONSTRAINT [FK_Mortals_tbl_stores]

                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Mortals_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[Mortals]'))
                            ALTER TABLE [dbo].[Mortals]  WITH CHECK ADD  CONSTRAINT [FK_Mortals_tbl_users] FOREIGN KEY([user_id], [SysK])
                            REFERENCES [dbo].[tbl_users] ([Id], [SysK])

                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Mortals_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[Mortals]'))
                            ALTER TABLE [dbo].[Mortals] CHECK CONSTRAINT [FK_Mortals_tbl_users]
";
            CallCmd(sql);
            AddAction("new Relations  created ✔"); ;

        }
        private void CallCmd(string sql,bool? isOld=false)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(isOld == false ? (Program.NewCS) : (Program.CS)))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                AddAction("Skipped Duo To Error.. X");
            }
        }
        public static DataTable GetDataTable(string query,string CS)
        {
            var dt = new DataTable();

            using (var connection = new SqlConnection(CS))
            using (var command = new SqlCommand(query, connection))
            {
                // تحديد وقت أقصى للتنفيذ
                command.CommandTimeout = 30; // ثواني

                connection.Open();

                // استخدام CommandBehavior لتحسين الأداء
                using (var reader = command.ExecuteReader(CommandBehavior.CloseConnection | CommandBehavior.SequentialAccess))
                {
                    dt.Load(reader);
                }
            }

            return dt;
        }
    }
}
