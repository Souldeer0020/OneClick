using OneClickBusiness;
using OneClickData.Models;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickUpdate
{
    public partial class FrmOneClickUpdate : Form
    {
        public static string Con = "";

        public FrmOneClickUpdate()
        {
            InitializeComponent();

            var appSet = ConfigurationManager.AppSettings;
            txtServerName.Text = string.IsNullOrEmpty(appSet["Server"]) ? "." : appSet["Server"];
            rbKindTrue.Checked = appSet["Kind"] == "1";
            rbKindFalse.Checked = !rbKindTrue.Checked;
            rbSameTrue.Checked = appSet["Same"] == "1";
            rbSameFalse.Checked = !rbSameTrue.Checked;

            // تعطيل المجموعات الداخلية فقط مع إبقاء زر التحديث فعالاً
         
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            SetLoadingState(true, "جاري تحضير الاتصال...");

            try
            {
                refreshConnectionString();

                if (rbDatabase.Checked)
                {
                    lblStatus.Text = "جاري تحديث قاعدة البيانات (Schema)...";
                    await Task.Run(() => updateDatabase());
                    MessageBox.Show("تم تحديث قاعدة البيانات بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblStatus.Text = "جاري تعيين البيانات الافتراضية...";
                    await Task.Run(() => updaeDefaultData());
                    MessageBox.Show("تم تعيين البيانات الافتراضية بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                string innerMsg = ex.InnerException != null ? $"\nالتفاصيل: {ex.InnerException.Message}" : "";
                MessageBox.Show($"{ex.Message}{innerMsg}", "خطأ أثناء التحديث", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetLoadingState(false, "جاهز");
            }
        }

        private void SetLoadingState(bool isLoading, string statusText)
        {
            progressBar.Visible = isLoading;
            progressBar.Style = isLoading ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;
            lblStatus.Text = statusText;
            btnUpdate.Enabled = !isLoading;
            pnlDatabase.Enabled = !isLoading && rbDatabase.Checked;
            rbDatabase.Enabled = !isLoading;
            rbDefault.Enabled = !isLoading;
        }

        private void refreshConnectionString()
        {
            string server = txtServerName.Text;
            bool same = rbSameTrue.Checked;
            bool kind = rbKindTrue.Checked;

            // استرجاع القيم مع معالجة الـ null والـ Empty string كما في الكود الأصلي
            string customDbName = ConfigurationManager.AppSettings["CustomDbName"] ?? "";
            string customUserId = ConfigurationManager.AppSettings["CustomUserId"] ?? "";
            string customPassword = ConfigurationManager.AppSettings["CustomPassword"] ?? "";

            customDbName = string.IsNullOrWhiteSpace(customDbName) ? "OneClick" : customDbName;
            customUserId = string.IsNullOrWhiteSpace(customUserId) ? "zahran" : customUserId;
            customPassword = string.IsNullOrWhiteSpace(customPassword) ? "Zahran_1234" : customPassword;

            string user = kind ? "integrated security=True;" : $"User Id = {customUserId}; Password = {customPassword};";

            // إرجاع المسار الأصلي تماماً بدون السلاش الزائد بعد DataDirectory
            string sameFolder = same ? " AttachDbFilename=|DataDirectory|DB\\SmartPOS.mdf;" : "";

            Con = $"data source={server};{sameFolder} initial catalog={customDbName}; {user}";

            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.AppSettings.Settings["Server"].Value = server;
            config.AppSettings.Settings["Kind"].Value = kind ? "1" : "0";
            config.AppSettings.Settings["Same"].Value = same ? "1" : "0";
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        private void updateDatabase()
        {
            if (Program.onlinecon != null)
                Con = Program.onlinecon;

            // تمرير الـ Connection بدون using كما في النسخة الأصلية 
            // لأن SchemaFix و ExcuteNonQuery تدير فتح وغلق الاتصال داخلياً
            SchemaFix fix = new SchemaFix(new SqlConnection(Con));
        }

        private void updaeDefaultData()
        {
            using (Entities db = new Entities(Program.GetEntityConnectionString()))
            {
                var sysK = db.tbl_Company.Select(c => c.SysK).FirstOrDefault();
                DataSeed.UpdateDataSeed(Program.GetEntityConnectionString(), sysK);
            }
        }
    }
}