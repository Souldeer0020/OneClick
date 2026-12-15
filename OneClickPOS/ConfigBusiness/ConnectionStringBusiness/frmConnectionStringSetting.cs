using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.ConfigBusiness.ConnectionStringBusiness
{
    public partial class frmConnectionStringSetting : Form
    {
       
        public frmConnectionStringSetting()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var cs = PrepareConnectionString(rdbAccountAuth.Checked,
                  txtCustomServerName.Enabled == true ? txtCustomServerName.Text : null,
                  txtCustomDb.Enabled == true ? txtCustomDb.Text : null,
                  txtCustomUserID.Enabled == true ? txtCustomUserID.Text : null,
                  txtCustomPAssword.Enabled == true ? txtCustomPAssword.Text : null
                  );
            if (cs != null &&!rdbnewDb.Checked)
            {
                SqlConnection con = new SqlConnection(cs);
                try
                {
                    con.Open();
                    con.Close();
                    MessageBox.Show("Success");
                    Program.CS = cs;
                    CSHelper.Save(Program.CS);
                    this.Close();
                    button1.Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed:\n" + ex.Message);
                }
            }
            if (cs != null && rdbnewDb.Checked)
            {
                try
                {
                    // اختبر السيرفر فقط عن طريق master
                    var builder = new SqlConnectionStringBuilder(cs)
                    {
                        InitialCatalog = "master"
                    };

                    using (var con = new SqlConnection(builder.ToString().TrimEnd(';') + ";Connect Timeout=5;"))
                    {
                        con.Open();
                    }

                    MessageBox.Show("Server connection successful.\nDatabase will be created on start.");
                    Program.CS = cs;
                    Program.IsNewDatabase = true;
                    CSHelper.Save(Program.CS);
                    this.Close();
                    button1.Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed:\n" + ex.Message);
                }
            }

        }
        public static string PrepareConnectionString( bool? _AuthAccount, string _ServerName, string _DbName, string _UserId, string _Password)
        {
            string ServerName = _ServerName ?? ".";
            string DbName = _DbName ?? "OneClick";
            string UserId = _UserId;
            string Password = _Password;
            string AuthString = "integrated security=True;MultipleActiveResultSets=True;";
            if (_AuthAccount == true)
            {
                if (string.IsNullOrWhiteSpace(UserId) || string.IsNullOrWhiteSpace(Password))
                {
                    MessageBox.Show("Please enter SQL username and password.");
                    return null;
                }
                AuthString = $"user id={UserId};password={Password};";
            }
       
            string Con = $"data source={ServerName};initial catalog={DbName};{AuthString}";

            return Con;
        }

        #region Events
        private void rdpDefaultServer_CheckedChanged(object sender, EventArgs e)
        {
            txtCustomServerName.Enabled = RdbCustomServer.Checked;
        }

        private void rdbAccountAuth_CheckedChanged(object sender, EventArgs e)
        {
            pnlUserID.Enabled = rdbAccountAuth.Checked;
            pnlUserPassword.Enabled = rdbAccountAuth.Checked;
            rdbUserIdCustom_CheckedChanged(sender, e);
            rdbUserPasswordCustom_CheckedChanged(sender, e);
        }

        private void RdbCustomServer_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdbUserIdCustom_CheckedChanged(object sender, EventArgs e)
        {
            txtCustomUserID.Enabled = rdbUserIdCustom.Checked;
        }

        private void rdbUserPasswordCustom_CheckedChanged(object sender, EventArgs e)
        {
            txtCustomPAssword.Enabled = rdbUserPasswordCustom.Checked;

        }

        private void rdbDatabaseCustom_CheckedChanged(object sender, EventArgs e)
        {
            txtCustomDb.Enabled = rdbDatabaseCustom.Checked;

        }
        #endregion

        private void button2_Click(object sender, EventArgs e)
        {
            CSHelper.Save(Program.CS);
            Application.Restart();
        }

        private void rdbExisingDb_CheckedChanged(object sender, EventArgs e)
        {
            pnlDb.Enabled = rdbExisingDb.Checked;
        }
    }
}
