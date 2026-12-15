using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class FrmCompnentCategoryManager : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;

        public FrmCompnentCategoryManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            d = new ImportantFunctions(uow);

            panel1.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;

            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;
            
            ShowData();
        }

        private void FrmCategoryManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_ComponentCategories", "سجل اقسام الخامات", "عرض", "عرض سجل اقسام الخامات", null, null, null);
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmComponentCategoryAddEdit().ShowDialog();
            ShowData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();

                frmComponentCategoryAddEdit f = new frmComponentCategoryAddEdit(s);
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
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteRow, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in dgvDetails.SelectedRows)
                    {
                        string s = row.Cells["Id"].Value.ToString();
                        try
                        {
                            var componentCategoryBusiness = CreateComponentCategoryBusiness();
                            await componentCategoryBusiness.DeleteAsync(s);
                            DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ShowData();
                        }
                        catch (Exception ex)
                        {
                            GlobalExceptionHandler.Handle(ex);
                        }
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

        #endregion

        #region Methods

        private async void ShowData()
        {
            try
            {
                PaginationDTO paginationDTO = new PaginationDTO()
                {
                    Search = txtSearch.Text?.Trim() ?? "",
                    PageSize = 10000
                };

                var componentCategoryBusiness = CreateComponentCategoryBusiness();
                var lst = await componentCategoryBusiness.GetAllAsync(paginationDTO);

                dgvDetails.AutoGenerateColumns = false;
                dgvDetails.DataSource = null;
                dgvDetails.DataSource = lst.Data;

                lblRowCount.Text = lst.Data.Count.ToString();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private ComponentCategoryBusiness CreateComponentCategoryBusiness()
        {
            return new ComponentCategoryBusiness(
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

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }

        #endregion
        
    }
}
