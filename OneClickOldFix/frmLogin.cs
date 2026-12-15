using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickOldFix
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Pass = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString()+"zits";
           if( true)
                //if ( txtCustomUserID.Text.ToLower()=="eng" &&txtCustomPAssword.Text==Pass)
            {
                MessageBox.Show("Welcome");
                Program.Logined = true;

            }
            else
            {

                MessageBox.Show("Login Failed");
                Program.Logined = false;
            }
            this.Close();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
          

        }
    }
}
