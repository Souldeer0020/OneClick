using OneClickBusiness.Base;
using OneClickData;
using OneClickData.Models;
using OneClickPOS;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.Users
{
    public partial class frmCommandAuth : Form
    {
        Functions d = new Functions();
       

        public static UnitOfWork uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
        Data.ImportantFunctions f = new Data.ImportantFunctions(uow);

        public frmCommandAuth()
        {
            InitializeComponent();
            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Pass = textBox1.Text;
            string EncreptedPass = Functions.Encrypt(Pass);
            var authUsers = uow.db.tbl_users.Where(p => p.CommandsPassword != null && p.CommandsPassword == EncreptedPass).Select(x => new { x.Id }).ToList();
            bool Auth = false;
            foreach (var item in authUsers)
            {
                bool isAdmin = Data.ImportantFunctions.IsAdmin(item.Id);
                if (isAdmin)
                {
                    Auth = true;

                    break;
                }
            }
            if (Auth == true)
            {
                Program.Authourized = Auth;
                f.InsertIntoLog("CommandAuth", "كلمة مرور الاومر", "تم اضافة كلمة المرور بنجاح", "عرض كلمة مرور الاوامر", null, null, null);
                this.Close();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("كلمة مرور خاطئة");
                f.InsertIntoLog("CommandAuth", "كلمة مرور الاومر", "تم اضافة كلمة المرور خاطئة", "عرض كلمة مرور الاوامر", null, null, null);
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1_Click(null, null);
            }
        }
    }
}
