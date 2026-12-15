using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using OneClickData;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class FrmCategoryGroupManager : Form
    {
        private UnitOfWork uow;
        Functions f = new Functions(Program.CS);

        DropDownBusiness dropDownBusiness;
        CategoryGroupBusiness categoryGroupBusiness;
        public FrmCategoryGroupManager()
        {
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            categoryGroupBusiness = new CategoryGroupBusiness(uow);

            InitializeComponent();

            panel1.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;

            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;
            
            ShowData();
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmCategoryGroupItemAddEdit().ShowDialog();
            ShowData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();

                frmCategoryGroupItemAddEdit f = new frmCategoryGroupItemAddEdit((s));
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
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteGroup, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                    try
                    {
                        var categoryGroupBusiness = CreateCategoryGroupBusiness();
                        await categoryGroupBusiness.DeleteAsync(s);
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.Deleted, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmCategoriesREPORT f = new FrmReports.frmCategoriesREPORT();
            f.ShowDialog();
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

        #region Methods

        private async void ShowData()
        {
            try
            {
                try
                {
                    string filter = txtSearch.Text?.Trim();
                    PaginationDTO dto = new PaginationDTO()
                    {
                        Search = filter,
                        PageSize = 10000
                    };

                    var categoryGroupBusiness = CreateCategoryGroupBusiness();
                    var lst = await categoryGroupBusiness.GetAllAsync(dto);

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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private CategoryGroupBusiness CreateCategoryGroupBusiness()
        {
            return new CategoryGroupBusiness(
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

    }
}
