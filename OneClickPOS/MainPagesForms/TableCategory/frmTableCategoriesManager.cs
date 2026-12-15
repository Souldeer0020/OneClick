using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmTableCategoriesManager : Form
    {
        UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        TableCategoriesBusiness TableCategoriesBusiness;
        ImportantFunctions d;

        public frmTableCategoriesManager()
        {
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            userBusiness = new UserBusiness(uow);
            dropDownBusiness = new DropDownBusiness(uow);
            TableCategoriesBusiness = new TableCategoriesBusiness(uow);
            d = new ImportantFunctions(uow);

            InitializeComponent();

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            LoadBranches();

            #endregion
        }

        private void frmTableCategoriesManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("TablesCategories", "سجل الصالات", "عرض", "عرض سجل الصالات", null, null, null);
            ShowData();
        }

        #region Methods

        private async void ShowData()
        {
            try
            {
                if (cmbBranches.SelectedValue == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectBranchFirst);
                    dataGridView1.DataSource = null;
                    lblRowCount.Text = "0";
                    return;
                }

                PaginationDTO dto = new PaginationDTO()
                {
                    Search = txtSearch.Text,
                    PageSize = 10000
                };

                var TableCategoriesBusiness = CreateTableCategoriesBusiness();

                var lst = await TableCategoriesBusiness.GetAllAsync(dto, Convert.ToInt32(cmbBranches.SelectedValue));

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = lst.Data;

                lblRowCount.Text = lst.Data.Count.ToString();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";
                
                cmbBranches.DataSource = uow.db.tbl_branches
                    .Select(p => new { p.Id, p.branch_name })
                    .ToList();

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranches.Enabled = hasAccess;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private TableCategoriesBusiness CreateTableCategoriesBusiness()
        {
            return new TableCategoriesBusiness(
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

            var f = new frmTableCatgoriesAddEdit().ShowDialog();
            ShowData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow != null)
            {
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                frmTableCatgoriesAddEdit f = new frmTableCatgoriesAddEdit((s));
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

            if (dataGridView1.CurrentRow != null)
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteRow, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

                    try
                    {
                        var TableCategoriesBusiness = CreateTableCategoriesBusiness();
                        await TableCategoriesBusiness.DeleteAsync(s);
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

        #region DropDonws

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowData();
        }

        #endregion
    }
}
