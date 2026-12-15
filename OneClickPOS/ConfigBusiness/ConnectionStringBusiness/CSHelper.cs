using OneClickPOS.ConfigBusiness.NewDatabaseBusiness;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace OneClickPOS.ConfigBusiness.ConnectionStringBusiness
{
    public static class CSHelper
    {
        private const string CsKey = "CS";
        private const string IsNewDbKey = "IsNewDb";

        // غيّرها لـ LocalMachine لو عايزها لكل مستخدمين الجهاز
        private const DataProtectionScope Scope = DataProtectionScope.CurrentUser;

        public static void EnsureConfigKeys()
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            if (config.AppSettings.Settings[CsKey] == null)
                config.AppSettings.Settings.Add(CsKey, "");

            if (config.AppSettings.Settings[IsNewDbKey] == null)
                config.AppSettings.Settings.Add(IsNewDbKey, "0");

            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        private static string Encrypt(string text)
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            var enc = ProtectedData.Protect(bytes, null, Scope);
            return Convert.ToBase64String(enc);
        }

        private static string Decrypt(string encrypted)
        {
            var bytes = Convert.FromBase64String(encrypted);
            var dec = ProtectedData.Unprotect(bytes, null, Scope);
            return Encoding.UTF8.GetString(dec);
        }

        public static void Save(string plainCs)
        {
            EnsureConfigKeys();

            if (string.IsNullOrWhiteSpace(plainCs))
                throw new ArgumentException("Connection string is empty.");

            var encrypted = Encrypt(plainCs);

            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.AppSettings.Settings[CsKey].Value = encrypted;

            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        public static string Load()
        {
            EnsureConfigKeys();

            var encrypted = ConfigurationManager.AppSettings[CsKey];
            if (string.IsNullOrWhiteSpace(encrypted))
                return null;

            try { return Decrypt(encrypted); }
            catch { return null; }
        }

        public static void Clear()
        {
            EnsureConfigKeys();

            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.AppSettings.Settings[CsKey].Value = "";

            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        public static void SaveIsNewDb(bool isNew)
        {
            EnsureConfigKeys();

            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.AppSettings.Settings[IsNewDbKey].Value = isNew ? "1" : "0";

            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        public static bool LoadIsNewDb()
        {
            EnsureConfigKeys();

            var v = ConfigurationManager.AppSettings[IsNewDbKey];
            return v == "1";
        }

        // اتصال على الداتابيز نفسها (Existing DB)
        public static bool CanConnect(string cs)
        {
            if (string.IsNullOrWhiteSpace(cs)) return false;

            try
            {
                var testCs = cs.TrimEnd(';') + ";Connect Timeout=5;";
                using (var con = new SqlConnection(testCs))
                {
                    con.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool EnsureDatabaseExists()
        {

            var creator = new CreatingDatabaseBusiness(Program.CS);

            if (creator.DatabaseExists())
                return true;

            var ok = MessageBox.Show(
                "Database not found on this server.\nCreate it now?",
                "Initialize Database",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ok != DialogResult.Yes)
                return false;

            try
            {
                // 1) Create DB
                creator.CreateDatabase();

                new frmCreatingNewDb().ShowDialog();
                // بعد الإنشاء جرّب اتصال تاني
                if (!CSHelper.CanConnect(Program.CS))
                {
                    MessageBox.Show("Database was created but connection still fails.");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to create database:\n" + ex.Message);
                return false;
            }
        }


        // اتصال على السيرفر فقط عن طريق master (New DB)
        public static bool CanConnectToServer(string cs)
        {
            if (string.IsNullOrWhiteSpace(cs)) return false;

            try
            {
                var b = new SqlConnectionStringBuilder(cs) { InitialCatalog = "master" };
                var testCs = b.ToString().TrimEnd(';') + ";Connect Timeout=5;";

                using (var con = new SqlConnection(testCs))
                {
                    con.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static string GetDatabaseName(string cs)
        {
            var b = new SqlConnectionStringBuilder(cs);
            return b.InitialCatalog;
        }

        public static string ToMasterConnectionString(string cs)
        {
            var b = new SqlConnectionStringBuilder(cs) { InitialCatalog = "master" };
            return b.ToString();
        }
    }
}
