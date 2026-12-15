using OneClickBusiness.ReportMaker;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickPOS.Purchase;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmFindPurchaseManager : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;
        private ReportFunctions reportFunctions;

        private int currentPageNumber = 1;
        private int totalPagesNumber = 1;

        public FrmFindPurchaseManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            reportFunctions = new ReportFunctions(uow);

            #region Load DropDowns

            LoadBranches();

            #endregion

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            // أول اليوم 00:00:00
            dtpFrom.Value = DateTime.Today;

            // آخر اليوم 23:59:59
            dtpTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);

            ShowData(currentPageNumber);
        }

        #region Events

        private void FrmFindPurchaseManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_purchase_bills", "بحث مشتريات", "عرض", "عرض سجل بحث المشتريات", null, null, null);
        }

        private void dgvDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells[0].Value.ToString();
                FrmPurchaseBillDetail f = new FrmPurchaseBillDetail(s);
                f.ShowDialog();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoiceFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvDetails_SelectionChanged(object sender, EventArgs e)
        {
            string Id = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
            if (uow.db.tbl_purchase_bills.Any(p => p.Id == Id && p.Is_Refund == false && p.SysK == uow.SysK))
            {
                btnRefund.Visible = true;
            }
            else
            {
                btnRefund.Visible = false;
            }
        }

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void cbBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        #endregion

        #region Methods

        private int? GetSelectedBranchId()
        {
            if (cbBranch.Checked && cmbBranches.SelectedValue != null &&
                int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
            {
                return branchId;
            }
            return null;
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

                ConditionDropDownAndCheckBox();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private void LoadStoresForSelectedBranch()
        {
            try
            {
                if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
                {
                    var storesList = dropDownBusiness.LoadStores(branchId);

                    if (storesList != null && storesList.Any())
                    {
                        cmbStore.DisplayMember = "Name";
                        cmbStore.ValueMember = "Id";
                        cmbStore.DataSource = storesList;
                        cmbStore.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbStore.DataSource = null;
                        cmbStore.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbStore.DataSource = null;
                    cmbStore.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingStores, ex.Message));
            }
        }

        private void LoadSuppliersForSelectedBranch()
        {
            try
            {
                if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
                {
                    var suppliersList = dropDownBusiness.LoadAllSupplier(branchId)?.ToList();

                    if (suppliersList != null && suppliersList.Any())
                    {
                        cmbClient.DisplayMember = "Name";
                        cmbClient.ValueMember = "Id";
                        cmbClient.DataSource = suppliersList;
                        cmbClient.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbClient.DataSource = null;
                        cmbClient.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbClient.DataSource = null;
                    cmbClient.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingSuppliers, ex.Message));
            }
        }

        private void InitializeDropDowns()
        {
            var storesList = dropDownBusiness.LoadStores();
            if (storesList != null && storesList.Any())
            {
                cmbStore.DisplayMember = "Name";
                cmbStore.ValueMember = "Id";
                cmbStore.DataSource = storesList;
                cmbStore.SelectedIndex = 0;
            }
            else
            {
                cmbStore.DataSource = null;
                cmbStore.SelectedIndex = -1;
            }

            var vendorsList = dropDownBusiness.LoadAllVendors()?.ToList();
            if (vendorsList != null && vendorsList.Any())
            {
                cmbClient.DisplayMember = "Name";
                cmbClient.ValueMember = "Id";
                cmbClient.DataSource = vendorsList;
                cmbClient.SelectedIndex = 0;
            }
            else
            {
                cmbClient.DataSource = null;
                cmbClient.SelectedIndex = -1;
            }
        }

        private void ConditionDropDownAndCheckBox()
        {
            if (cbBranch.Checked && cmbBranches.SelectedValue != null)
            {
                LoadStoresForSelectedBranch();
                LoadSuppliersForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
            }
        }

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

                var sm = new PurchaseBillsSM();

                if (CBClient.Checked && cmbClient.SelectedIndex != -1 && cmbClient.SelectedValue != null)
                {
                    sm.VendorId = cmbClient.SelectedValue.ToString();
                }

                if (CBBillType.Checked)
                {
                    if (cmbBillType.Text == Messages.PurchaseReturnFilter)
                        sm.IsRefund = true;

                    else if (cmbBillType.Text == Messages.PurchaseInvoiceFilter)
                        sm.IsRefund = false;
                }

                if (CBNoFrom.Checked &&
                    !string.IsNullOrWhiteSpace(numNoFrom.Text))
                {
                    sm.FromNum = Convert.ToInt32(numNoFrom.Text);
                }

                if (CBNoTo.Checked &&
                    !string.IsNullOrWhiteSpace(numNoTo.Text))
                {
                    sm.ToNum = Convert.ToInt32(numNoTo.Text);
                }

                if (CBDateFrom.Checked)
                {
                    sm.FromDate = dtpFrom.Value.Date;
                }

                if (CBDateTo.Checked)
                {
                    sm.ToDate = dtpTo.Value.Date;
                }

                if (CBStore.Checked && cmbStore.SelectedIndex != -1 && cmbStore.SelectedValue != null)
                    sm.StoreId = cmbStore.SelectedValue.ToString();

                sm.BranchId = GetSelectedBranchId();

                var business = CreateBillBusiness();

                var result = await business.GetPurchaseBillsAsync(dto, sm);

                dgvDetails.AutoGenerateColumns = false;

                dgvDetails.DataSource = null;
                dgvDetails.DataSource = result.Data;

                // تنسيق الأرقام
                dgvDetails.Columns["Total"].DefaultCellStyle.Format = "0.00";
                dgvDetails.Columns["DiscountPercent"].DefaultCellStyle.Format = "0.00";
                dgvDetails.Columns["DiscountValue"].DefaultCellStyle.Format = "0.00";
                dgvDetails.Columns["TotalAfterDiscount"].DefaultCellStyle.Format = "0.00";
                dgvDetails.Columns["TaxPercent"].DefaultCellStyle.Format = "0.00";
                dgvDetails.Columns["TaxValue"].DefaultCellStyle.Format = "0.00";
                dgvDetails.Columns["TotalAfterTax"].DefaultCellStyle.Format = "0.00";
                dgvDetails.Columns["FinalValue"].DefaultCellStyle.Format = "0.00";
                dgvDetails.Columns["Paid"].DefaultCellStyle.Format = "0.00";
                dgvDetails.Columns["Rest"].DefaultCellStyle.Format = "0.00";

                // Pagination
                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;
                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

                // Summary
                lblTotalFinal.Text = result.Summary.TotalFinal;
                lblTotalPaid.Text = result.Summary.TotalPaid;
                lblTotalReset.Text = result.Summary.TotalReset;

                // Buttons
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

        private PurchasesBusiness CreatePurchasesBusiness()
        {
            return new PurchasesBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        private BillBusiness CreateBillBusiness()
        {
            return new BillBusiness(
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

        private void btnEditOrder_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells[0].Value.ToString();
                bool isRefund = (bool)uow.db.tbl_purchase_bills.Where(p => p.Id == s && p.SysK == uow.SysK).FirstOrDefault().Is_Refund;
                if (isRefund == false)
                {
                    new FrmNewPurchaseBill(s).ShowDialog();
                    ShowData(currentPageNumber);
                }
                else
                {
                    new FrmNewPurchaseBill(s, null, true).ShowDialog();
                    ShowData(currentPageNumber);
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoiceFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells[0].Value.ToString();
                FrmPurchaseBillDetail f = new FrmPurchaseBillDetail(s);
                f.ShowDialog();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoiceFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoiceToPrint, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string billId = dgvDetails.CurrentRow.Cells["Id"].Value?.ToString();
            if (string.IsNullOrEmpty(billId))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvalidInvoiceNumber, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var bill = uow.db.tbl_purchase_bills.FirstOrDefault(p => p.Id == billId && p.IsDeleted != true && p.SysK == uow.SysK);
            if (bill == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvoiceNotFoundOrDeleted, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string recieptPrinter = ImportantFunctions.GetDataTable(
                       $"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id} and SysK='{uow.SysK}'")
                       .Rows[0][0]
                       .ToString();
                var langIndex = POSLanguageHelper.IsEnglish ? 1 : 0;
                var data = await reportFunctions.PrintPurchaseBillReport(bill.Id, langIndex);

                if (data != null)
                {
                    FrmReports.PrepareReport.PrintAutomatic(
                        data.Query,
                        recieptPrinter,
                        data.ReportName,
                        data.ReportTitle,
                        data.Pairs,
                        null);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorDuringPrinting, ex.Message));
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dgvDetails.CurrentRow == null)
            {
                XtraMessageBox.Show(Messages.SelectInvoiceFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show(
                Messages.ConfirmDeleteInvoice,
                Messages.Confirm,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string billId = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();

                var business = CreatePurchasesBusiness();
                await business.DeletePurchaseBillAsync(billId);

                XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Info, MessageBoxButtons.OK, MessageBoxIcon.Information);

                ShowData(currentPageNumber);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            new FrmReports.frmPurchaseBillsReports().ShowDialog();
        }

        private void btnRefund_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow != null)
            {
                string Id = dgvDetails.CurrentRow.Cells[0].Value.ToString();
                new FrmNewPurchaseBill(Id, null, true).ShowDialog();
            }
            else
            {
                XtraMessageBox.Show(Messages.SelectInvoiceFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            ShowData(currentPageNumber);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
        }

        private void btnClientSearch_Click(object sender, EventArgs e)
        {
            new Customrs.frmAllClients(false).ShowDialog().ToString();
            if (Program.ClientId != null)
            {
                if (uow.db.tbl_clients.Any(p =>
                    p.Id == Program.ClientId &&
                    p.Is_vendor == true &&
                    p.Is_Deleted != true &&
                    p.branch_id == Program.currentBranch.Id &&
                    p.SysK == uow.SysK))
                {
                    cmbClient.SelectedValue = Program.ClientId;
                }

                Program.ClientId = null;
            }
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPageNumber = 1;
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

        private void btnLastPage_Click(object sender, EventArgs e)
        {
            currentPageNumber = totalPagesNumber;
            ShowData(currentPageNumber);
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

        private void btnBillHistory_Click(object sender, EventArgs e)
        {

            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoiceFirst);
                return;
            }

            string id = dgvDetails.CurrentRow.Cells["Id"].Value?.ToString();

            if (!string.IsNullOrEmpty(id))
            {
                frmPurchaseInvoiceDetailsVersions f = new frmPurchaseInvoiceDetailsVersions(id, false);
                f.ShowDialog();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvalidInvoiceId);
            }
        }

        private void dgvDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}