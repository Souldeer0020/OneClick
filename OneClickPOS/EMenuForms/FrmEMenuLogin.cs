using OneClickPOS.Data.EMenuData.Models;
using OneClickPOS.Data.EMenuData;
using OneClickBusiness.Base;
using System.Windows.Forms;
using System.Drawing;
using OneClickData;
using System;

namespace OneClickPOS.EMenuForms
{
    public partial class FrmEMenuLogin : Form
    {
        private UnitOfWork UnitOfWork;
       
        Functions d = new Functions();
        EMenuUser user = null;
        EMenu menu = null;
        public FrmEMenuLogin()
        {
            var uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            InitializeComponent();
            this.ActiveControl = UsernameTextBox;
        }

        #region Buttons

        private async void OK_Click(object sender, EventArgs e)
        {
            AuthServices auth = new AuthServices();
            user = await auth.Login(UsernameTextBox.Text, PasswordTextBox.Text) as EMenuUser;
            if (user?.token != null)
            {
                Program.EMenuUser = user;
                Program.EMenuToken = user.token;

                if (Program.currentBranch.tbl_Company.EMenuId != null)
                {
                    EMenuServices menuSer = new EMenuServices();
                    menu = await menuSer.GetMenu(Program.currentBranch.tbl_Company.EMenuId) as EMenu;
                    if (menu != null)
                    {
                        Program.EMenu = menu;
                        Program.EMenuSerial = menu.serial;
                    }
                }
                this.Close();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("رقم المحمول او كلمة المرور غير صحيح");
            }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Events

        private void UsernameTextBox_TextChanged(object sender, EventArgs e)
        {
            lblUserName.Visible = string.IsNullOrEmpty(UsernameTextBox.Text);
        }
        
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                PasswordTextBox.PasswordChar = '\0';

            else
                PasswordTextBox.PasswordChar = '*';
        }

        private void lblUserName_Click(object sender, EventArgs e)
        {
            UsernameTextBox.Focus();
        }

        private void lblPassword_Click(object sender, EventArgs e)
        {
            PasswordTextBox.Focus();
        }
        
        private void UsernameTextBox_Click(object sender, EventArgs e)
        {
            UsernameTextBox.BackColor = Color.White;
            panel3.BackColor = Color.White;
            panel4.BackColor = SystemColors.Control;
            PasswordTextBox.BackColor = SystemColors.Control;
        }

        private void PasswordTextBox_Click(object sender, EventArgs e)
        {
            panel4.BackColor = Color.White;
            PasswordTextBox.BackColor = Color.White;
            UsernameTextBox.BackColor = SystemColors.Control;
            panel3.BackColor = SystemColors.Control;
        }

        private void PasswordTextBox_TextChanged(object sender, EventArgs e)
        {
            lblPassword.Visible = string.IsNullOrEmpty(PasswordTextBox.Text);
        }

        #endregion

    }
}
