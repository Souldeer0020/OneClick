using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickData;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickPOS.UsersOld
{
    public partial class frmChangePassword : Form
    {
        private UnitOfWork uow;
        Data.ImportantFunctions d;
        DropDownBusiness dropDownBusiness;

        bool ISNullPass = false;
        string Id = null;

        public frmChangePassword(bool? _IsNullPass = null, string _Id = null)
        {
            InitializeComponent();

            ISNullPass = _IsNullPass ?? false;
            Id = _Id;

            uow = new UnitOfWork(
                Program.CS,
                Program.SysK,
                Program.Machine?.Id ?? 0,
                Program.sync,
                Program.pos,
                Program.CurrentUser?.Id
            );

            dropDownBusiness = new DropDownBusiness(uow);
            d = new Data.ImportantFunctions(uow);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            tbl_users us = uow.db.tbl_users.FirstOrDefault(p => p.Id == Id);

            if (us == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.UserNotFound);
                return;
            }

            string oldPass = Functions.Encrypt(txtOld.Text);

            // التحقق من كلمة المرور القديمة
            // يتم تجاوزها إذا كان المستخدم يقوم بتعيين الباسورد لأول مرة
            if (ISNullPass != true && oldPass != us.user_password)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.OldPasswordIncorrect);
                return;
            }

            // التحقق من الباسورد الجديد والتأكيد
            if (txtPassword.Text != txtConfirmNEwPassword.Text || txtPassword.Text == "")
            {
                if (txtPassword.Text == "")
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterPassword);
                else
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PasswordsDoNotMatch);

                return;
            }

            // تشفير الباسورد الجديد
            us.user_password = Functions.Encrypt(txtPassword.Text);

            // حفظ التغيير في قاعدة البيانات
            uow.db.SaveChanges();

            // إضافة التغيير لنظام ServerChangeDTO
            serverChangeDTOs.Add(new ServerChangeDTO
            {
                connectionStr = uow.CS,
                action = ServerAction.Update,
                tableName = "tbl_users",
                keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", us.Id)
                },
                machineId = uow.MachineId,
                synchronization = uow.sync,
                pos = uow.pos,
                SysK = uow.SysK
            });

            // تسجيل العملية في اللوج فقط إذا كان تغيير الباسورد عادي
            // أما أول تعيين للباسورد فيتم قبل تسجيل الدخول
            if (ISNullPass != true)
            {
                d.InsertIntoLog(
                    "tbl_users",
                    "تغيير كلمة السر",
                    "تغيير كلمة سر المستخدم",
                    "تغيير كلمة سر المستخدم رقم " + us.No +
                    " اسم المستخدم هو " + us.user_name,
                    null,
                    null,
                    us.Id
                );
            }

            DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PasswordChanged);

            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}