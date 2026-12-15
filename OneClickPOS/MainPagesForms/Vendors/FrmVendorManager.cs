using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Vendors
{
    public partial class FrmVendorManager : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;

        int currentPageNumber = 1;
        int totalPagesNumber = 1;

        public FrmVendorManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;
            panel1.BackColor = ImportantFunctions.color;

            txtPhone.KeyPress += ImportantFunctions.textBox1_KeyPress;

            #region Dropdowns
            
            LoadBranches();

            #endregion

            ShowData(currentPageNumber);
        }

        private void FrmVendorManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_clients", "عرض سجل العملاء", "عرض سجل العملاء", "عرض سجل العملاء", null, null, null);
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                var f = new FrmVendorsAddEdit().ShowDialog();
                ShowData(currentPageNumber);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow != null)
            {
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                Vendors.FrmVendorsAddEdit f = new Vendors.FrmVendorsAddEdit((s));
                f.ShowDialog();
                ShowData(currentPageNumber);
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

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmDeleteSupplier,
                Messages.Warning,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string vendorId = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

            try
            {
                var bus = CreateVendorBusiness();

                await bus.DeleteVendorAsync(vendorId);

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.DeletedSuccessfully,
                    Messages.Save,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ShowData(currentPageNumber);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmSuppliersReports frm = new FrmReports.frmSuppliersReports();
            frm.ShowDialog();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private void btnLastPage_Click(object sender, EventArgs e)
        {
            currentPageNumber = totalPagesNumber;
            ShowData(currentPageNumber);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentPageNumber > 1)
            {
                currentPageNumber--;
                ShowData(currentPageNumber);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPageNumber < totalPagesNumber)
            {
                currentPageNumber++;
                ShowData(currentPageNumber);
            }
        }

        #endregion

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData(currentPageNumber);
            }
        }

        #endregion

        #region Methods

        private async void ShowData(int pageNumber)
        {
            try
            {
                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text
                };

                var sm = new VendorSM();

                if (CBNoFrom.Checked && !string.IsNullOrWhiteSpace(numNoFrom.Text))
                    sm.FromNum = int.Parse(numNoFrom.Text);

                if (CBNoTo.Checked && !string.IsNullOrWhiteSpace(numNoTo.Text))
                    sm.ToNum = int.Parse(numNoTo.Text);

                if (CBPhone.Checked)
                    sm.Phone = txtPhone.Text;
                
                if (cbBranch.Checked && cmbBranches.SelectedValue != null)
                {
                    sm.BranchId = Convert.ToInt32(cmbBranches.SelectedValue);
                }
                else
                {
                    sm.BranchId = null;
                }

                var bus = CreateVendorBusiness();

                var result = await bus.GetAllAsync(dto, sm);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.Data;

                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

                btnFirst.Enabled = currentPageNumber > 1;
                btnPrevious.Enabled = currentPageNumber > 1;
                btnNext.Enabled = currentPageNumber < totalPagesNumber;
                btnLastPage.Enabled = currentPageNumber < totalPagesNumber;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranches.Enabled = hasAccess;
                cbBranch.Enabled = hasAccess;
                cbBranch.Checked = true;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private VendorBusiness CreateVendorBusiness()
        {
            return new VendorBusiness(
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

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void CBPhone_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
