using System;
using System.Collections.Generic;
using System.Data.Entity.Core.EntityClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickOldFix
{
    public static class Program
    {
        public static string CS;
        public static string NewCS;
        public static string ServerName;
        public static string AuthSection;
        public static string SysK = null;

        public static string Con = "";
        public static OldModels.OldEntities db;
        public static bool Logined = false;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmHome());
        }



        public static string GetEntityConnectionString()
        {

            var entityBuilder = new EntityConnectionStringBuilder();

            // WARNING
            // Check app config and set the appropriate DBModel
            entityBuilder.Provider = "System.Data.SqlClient";
            entityBuilder.ProviderConnectionString = CS + ";MultipleActiveResultSets=True;App=EntityFramework;";
            entityBuilder.Metadata = @"res://*/OldModels.OldModel.csdl|res://*/OldModels.OldModel.ssdl|res://*/OldModels.OldModel.msl;";

            return entityBuilder.ToString();
        }
        public static string PrepareConnectionString(bool? _AuthAccount, string _ServerName, string _DbName, string _UserId, string _Password)
        {
            string ServerName = _ServerName ?? ".";
            string DbName = _DbName ?? "Restaurant";
            string UserId = _UserId;
            string Password = _Password;
            string AuthString = "integrated security=True;MultipleActiveResultSets=True;";
            if (_AuthAccount == true)
            {
                if (UserId == null || Password == null)
                {
                    AuthString = "user id=zahran;password=Zahran_1234;";
                }
                else
                {
                    AuthString = $"user id={UserId};password={Password};";
                }
            }
            string Con = $"data source={ServerName};initial catalog={DbName};{AuthString}";
            string NewCon = $"data source={ServerName};initial catalog=OneClick;{AuthString}";
            Program.ServerName = ServerName;
            Program.CS = Con;
            Program.NewCS = NewCon;
            Program.AuthSection = AuthString;
            return Con;
        }
    }
}
