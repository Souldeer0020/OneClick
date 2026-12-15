using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickOldFix
{
    public partial class Form1 : Form
    {
       
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          var cs=Program.PrepareConnectionString(rdbAccountAuth.Checked,
                txtCustomServerName.Enabled == true ? txtCustomServerName.Text : null,
                txtCustomDb.Enabled == true ? txtCustomDb.Text : null,
                txtCustomUserID.Enabled == true ? txtCustomUserID.Text : null,
                txtCustomPAssword.Enabled == true ? txtCustomPAssword.Text : null
                );

            SqlConnection con = new SqlConnection(cs);
            
            try
            {
                con.Open();
                con.Close();
                MessageBox.Show("Success");
                Program.CS = cs;
                Program.db = new OldModels.OldEntities();
                button2.Visible = true;
                button1.Visible = false;
            }
            catch
            {
                MessageBox.Show("Failed");
            }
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
            this.Close();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
