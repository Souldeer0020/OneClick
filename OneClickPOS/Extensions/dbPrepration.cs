using System;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Configuration;

namespace OneClickPOS
{
    public class dbPrepration
    {
        SqlConnection con = new SqlConnection($@"data source ={ ConfigurationManager.AppSettings["Server"].ToString() } ; { (ConfigurationManager.AppSettings["Same"].ToString() == "1" ? "AttachDbFilename=|DataDirectory|DB\\Restaurant.mdf" : "") }; initial catalog = Restaurant;{ (ConfigurationManager.AppSettings["Kind"].ToString() == "1" ? " integrated security=true" : " User Id = zahran; Password=Zahran_1234")}");
        public dbPrepration()
        {
            try
            { }
            catch (Exception ex)
            {
               
                DevExpress.XtraEditors.XtraMessageBox.Show(con.ConnectionString);
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        public void loadFonts()
        {
            try
            {
                string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), @"Fonts");
                var fontsnames = new DirectoryInfo(path).GetFiles().Select(d => d.Name);
                foreach (var item in fontsnames)
                {
                    if (!IsInstalledFont(item.ToLower().Split('.')[0]))
                    {
                    }
                }
            }
            catch { }
        }

        public void removeFonts()
        {
            try
            {
                string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), @"Fonts");
                System.IO.DirectoryInfo di = new DirectoryInfo(path);

                foreach (FileInfo file in di.GetFiles())
                {
                    file.Delete();
                }
                foreach (DirectoryInfo dir in di.GetDirectories())
                {
                    dir.Delete(true);
                }
            }
            catch { }
        }
        
        public static bool IsInstalledFont(string fontName)
        {

            Environment.SpecialFolder specialFolder = Environment.SpecialFolder.Fonts;
            string path = Environment.GetFolderPath(specialFolder);
            DirectoryInfo directoryInfo = new DirectoryInfo(path);
            FileInfo[] fontFiles = directoryInfo.GetFiles();
            return fontFiles.Any(x => x.Name.ToLower().Contains(fontName));
        }

        public void runBakup()
        {
            try
            {
                string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), @"mainDbBak.bak");
                RestoreDatabase("OneClick", path, ConfigurationManager.AppSettings["Server"].ToString());
            }
            catch { }
        }

        private static bool CheckDatabaseExists(SqlConnection tmpConn, string databaseName)
        {
            string sqlCreateDBQuery;
            bool result = false;
            try
            {
                sqlCreateDBQuery = string.Format(@"SELECT database_id FROM sys.databases WHERE Name = '{0}'", databaseName);
                using (tmpConn)
                {
                    using (SqlCommand sqlCmd = new SqlCommand(sqlCreateDBQuery, tmpConn))
                    {
                        tmpConn.Open();
                        object resultObj = sqlCmd.ExecuteScalar();
                        int databaseID = 0;
                        if (resultObj != null)
                        {
                            int.TryParse(resultObj.ToString(), out databaseID);
                        }
                        tmpConn.Close();
                        result = (databaseID > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
            }
            return result;
        }

        public void RestoreDatabase(String databaseName, String backUpFile, String serverName)
        {
            //try
            //{
            //    ServerConnection connection = new ServerConnection(serverName);
            //    Server sqlServer = new Server(connection);
            //    Restore rstDatabase = new Restore();
            //    rstDatabase.Action = RestoreActionType.Database;
            //    rstDatabase.Database = databaseName;
            //    BackupDeviceItem bkpDevice = new BackupDeviceItem(backUpFile, DeviceType.File);
            //    rstDatabase.Devices.Add(bkpDevice);
            //    rstDatabase.ReplaceDatabase = true;
            //    rstDatabase.SqlRestore(sqlServer);
            //}
            //catch (Exception ex) { }
        }
    }
}
