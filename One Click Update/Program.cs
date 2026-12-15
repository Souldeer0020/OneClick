using System;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace One_Click_Update
{
    static class Program
    {
        public static string onlinecon = null;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            PrepareCon();
            Application.Run(new FrmOneClickUpdate());
        }

        public static string GetEntityConnectionString()
        {
            var entityBuilder = new EntityConnectionStringBuilder();
            // WARNING
            // Check app config and set the appropriate DBModel
            entityBuilder.Provider = "System.Data.SqlClient";
            entityBuilder.ProviderConnectionString = (onlinecon == null ? FrmOneClickUpdate.Con : onlinecon) + ";MultipleActiveResultSets=True;App=EntityFramework;";
            entityBuilder.Metadata = @"res://*/Model.Model.csdl|res://*/Model.Model.ssdl|res://*/Model.Model.msl";
            return entityBuilder.ProviderConnectionString.ToString();
        }

        public static void PrepareCon()
        {
            if (ConfigurationManager.AppSettings["OnlineClient"].ToString() == "1")
            {
                if (Program.onlinecon == null)
                {
                    string Phone = ConfigurationManager.AppSettings["Phone"].ToString();
                    string Username = ConfigurationManager.AppSettings["Username"].ToString();
                    string Password = ConfigurationManager.AppSettings["Password"].ToString();
                    string Port = ConfigurationManager.AppSettings["Port"].ToString();
                    string CustomDbName = ConfigurationManager.AppSettings["CustomDbName"].ToString();
                    string CustomUserId = ConfigurationManager.AppSettings["CustomUserId"].ToString();
                    string CustomPassword = ConfigurationManager.AppSettings["CustomPassword"].ToString();
                    {
                        CustomDbName = "Restaurant";
                    }
                    if (CustomUserId == "")
                    {
                        CustomUserId = "zahran";
                    }
                    if (CustomPassword == "")
                    {
                        CustomPassword = "Zahran_1234";
                    }
                    SqlConnection sqlConnection = new SqlConnection("data source = SQL5098.site4now.net; initial catalog = db_a634e5_customers;User Id = db_a634e5_customers_admin; Password=Zahran_1234;");
                    sqlConnection.Open();
                    SqlCommand cmd = new SqlCommand($@"SELECT        CustomersServers.Id, CustomersServers.ComputerName, CustomersServers.CPUId,
                                                       CustomersServers.MbId, CustomersServers.HddId, CustomersServers.PublicIpAddress, CustomersServers.Username, 
                                                       CustomersServers.Password, Customers.Phone
                                                       FROM            CustomersServers INNER JOIN
                                                       Customers ON CustomersServers.CustomerId = Customers.Id
                                                       where Phone = '{Phone}' and Username = '{Username}' and Password = '{Password}'", sqlConnection);
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    sqlConnection.Close();
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show(" حدث خطأ في الاتصال بالسيرفر يرجي الاتصال بالشركة بالمطورة");
                        Application.Exit();
                    }
                    else
                    {
                        var publicIp = dt.Rows[0]["PublicIpAddress"].ToString();
                        string datasource = publicIp + "," + Port;
                        string cs = $@"data source ={datasource}; initial catalog = {CustomDbName}; User Id = {CustomUserId}; Password={CustomPassword};";
                        Program.onlinecon = cs;
                        p:;
                        try
                        {
                            SqlConnection con = new SqlConnection(Program.onlinecon);
                            con.Open();
                            con.Close();
                            con = new SqlConnection(Program.onlinecon);
                        }
                        catch
                        {
                            if (MessageBox.Show("حدث خطا في الاتصال اعادة المحاوله ؟", "خطأ", MessageBoxButtons.RetryCancel) == DialogResult.Retry)
                            {
                                goto p;
                            }
                            else
                            {
                                Application.Exit();
                            }
                        }
                    }
                }
            }
        }
    }
}
