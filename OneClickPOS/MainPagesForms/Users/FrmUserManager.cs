using OneClickBusiness.Exceptions;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Users;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class FrmUserManager : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;
        private bool _isSelectedUserAdmin = false;
        private bool _isSelectedUserAuthorized = false;

        public FrmUserManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;
            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            ShowData();
        }

        private void FrmUserManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_users", " سجل المستخدمين", "عرض", "عرض سجل المستخدمين", null, null, null);
        }

        #region Methods

        private async void ShowData()
        {
            try
            {
                PaginationDTO dto = new PaginationDTO()
                {
                    Search = txtSearch.Text?.Trim(),
                    PageSize = 10000
                };

                var userBusiness = CreateUserBusiness();
                var lst = await userBusiness.GetAllAsync(dto);

                dgvDetails.AutoGenerateColumns = false;
                dgvDetails.DataSource = lst.Data;

                dgvDetails.ClearSelection();

                lblRowCount.Text = lst.Data.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private UserBusiness CreateUserBusiness()
        {
            return new UserBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        #endregion

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmAddUserEdit().ShowDialog();
            ShowData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                frmAddUserEdit f = new frmAddUserEdit((s));
                f.ShowDialog();
                ShowData();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteUser, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();

                    try
                    {
                        var userBusiness = CreateUserBusiness();
                        await userBusiness.DeleteUserAsync(s);
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ShowData();
                    }
                    catch (Exception ex)
                    {
                        GlobalExceptionHandler.Handle(ex);
                    }
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private async void btnSetAdmin_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string Id = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();

            if (!_isSelectedUserAdmin) // بدلاً من مقارنة النص
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmSetAsAdmin, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        var userBusiness = CreateUserBusiness();
                        await userBusiness.GrantAdmin(Id);
                        ShowData();
                    }
                    catch (Exception ex)
                    {
                        GlobalExceptionHandler.Handle(ex);
                    }
                }
            }
            else
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmUnsetAsAdmin, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        var userBusiness = CreateUserBusiness();
                        await userBusiness.RevokeAdmin(Id);
                        ShowData();
                    }
                    catch (Exception ex)
                    {
                        GlobalExceptionHandler.Handle(ex);
                    }
                }
            }
        }

        private async void btnSetAuthourized_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string Id = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();

            if (!_isSelectedUserAuthorized) 
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmEnableLogin, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        var userBusiness = CreateUserBusiness();
                        await userBusiness.GrantAccess(Id);
                        ShowData();
                    }
                    catch (Exception ex)
                    {
                        GlobalExceptionHandler.Handle(ex);
                    }
                }
            }
            else
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDisableLogin, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        var userBusiness = CreateUserBusiness();
                        await userBusiness.RevokeAccess(Id);
                        ShowData();
                    }
                    catch (Exception ex)
                    {
                        GlobalExceptionHandler.Handle(ex);
                    }
                }
            }
        }

        private async void btnEditCommandPassword_Click(object sender, EventArgs e)
        {
            var userBusiness = CreateUserBusiness();

            string Id = (string)dgvDetails.CurrentRow.Cells["Id"].Value;
            bool hasPassword = await userBusiness.HasCommandPassword(Id);
            new frmChangeCommandPassword(!hasPassword, Id).ShowDialog();
        }

        #endregion

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }

        #endregion

        #region DataGridView

        private async void dgvDetails_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow == null) return;

            string Id = (string)dgvDetails.CurrentRow.Cells["Id"].Value;

            try
            {
                var userBusiness = CreateUserBusiness();
                var us = await userBusiness.GetByIdAsync(Id);

                _isSelectedUserAuthorized = us.Authourized;
                _isSelectedUserAdmin = us.IsAdmin;

                btnSetAuthourized.Text = _isSelectedUserAuthorized
                ? Messages.DisableLogin     // "الغاء سماحية الدخول"
                : Messages.EnableLogin;     // "تفعيل سماحية الدخول"

                if (_isSelectedUserAdmin)
                {
                    btnSetAdmin.Text = Messages.UnsetAsAdmin; // "الغاء تعيين كمسئول"
                    btnEditCommandPassword.Visible = true;
                }
                else
                {
                    btnSetAdmin.Text = Messages.SetAsAdmin;   // "تعيين كمسئول"
                    btnEditCommandPassword.Visible = false;
                }
            }
            catch (NotFoundException)
            {
                return;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        #endregion

    }
}
