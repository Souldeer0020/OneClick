using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickPOS.Data;
using System;
using System.Windows.Forms;

namespace OneClickPOS.Users
{
    public partial class frmChangeCommandPassword : Form
    {
        private readonly UnitOfWork uow;
        private readonly UserBusiness userBusiness;

        private readonly bool isNullPass;
        private readonly string userId;

        public frmChangeCommandPassword(bool? _IsNullPass = null, string _Id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            userBusiness = new UserBusiness(uow);

            isNullPass = _IsNullPass ?? false;
            userId = _Id;

            if (isNullPass)
            {
                txtOld.Visible = false;

                if (lblOldPassword != null)
                    lblOldPassword.Visible = false;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    MessageBox.Show("المستخدم غير موجود", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("ادخل كلمة المرور الجديدة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    txtPassword.Focus();
                    return;
                }

                if (txtPassword.Text != txtConfirmNEwPassword.Text)
                {
                    MessageBox.Show("تأكيد كلمة المرور غير مطابق", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    txtConfirmNEwPassword.Focus();
                    return;
                }

                var dto = new CommandPasswordDTO
                {
                    OldPassword = txtOld.Text,
                    Password = txtPassword.Text,
                    ConfirmPassword = txtConfirmNEwPassword.Text
                };

                await userBusiness.ChangeCommandsPasswordAsync(userId, dto);

                DevExpress.XtraEditors.XtraMessageBox.Show("تم تغيير كلمة السر بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}