using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using OneClickData;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Vendors
{
    public partial class FrmPaymentVendorsManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        Functions f;

        int currentPageNumber = 1;
        int totalPagesNumber = 1;

        public FrmPaymentVendorsManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(uow.CS);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Dropdowns

            cmbCasher.DisplayMember = "Name";
            cmbCasher.ValueMember = "Id";
            cmbCasher.DataSource = dropDownBusiness.LoadUsers();

            #endregion

            ShowData(currentPageNumber);
        }

        private void FrmPaymentVendorsManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_client_payments", " سجل سداد الموردين", "عرض", "عرض سجل سداد الموردين", null, null, null);
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new FrmAddVendorsPayment().ShowDialog();
            ShowData(currentPageNumber);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow != null)
            {
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                FrmAddVendorsPayment f = new FrmAddVendorsPayment(s);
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
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string deleteMessage = "هل تريد حذف هذا السداد؟".GetLocalized("Do you want to delete this payment?");
            if (DevExpress.XtraEditors.XtraMessageBox.Show(deleteMessage, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string paymentId = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

            try
            {
                var bus = CreateVendorBusiness();
                await bus.DeleteVendorPaymentAsync(paymentId);
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowData(currentPageNumber);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmSuppliersPaymentsReport f = new FrmReports.frmSuppliersPaymentsReport();
            f.ShowDialog();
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

        #region Methods

        private async void ShowData(int pageNumber)
        {
            try
            {
                var bus = CreateVendorBusiness();

                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text
                };

                var sm = new PaymentCustomersSM();

                // فلترة رقم من - إلى
                if (CBNoFrom.Checked && !string.IsNullOrWhiteSpace(numNoFrom.Text))
                    sm.FromNum = int.Parse(numNoFrom.Text);

                if (CBNoTo.Checked && !string.IsNullOrWhiteSpace(numNoTo.Text))
                    sm.ToNum = int.Parse(numNoTo.Text);

                // فلترة الكاشير
                if (CBCasher.Checked && cmbCasher.SelectedValue != null)
                    sm.CasherId = cmbCasher.SelectedValue.ToString();

                var result = await bus.GetPaymentVendors(dto, sm);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.Data;

                // تنسيق الأرقام
                dataGridView1.Columns["Paidto"].DefaultCellStyle.Format = "0.0";
                dataGridView1.Columns["RecievedFrom"].DefaultCellStyle.Format = "0.0";

                // Pagination
                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

                // Summary (جاية جاهزة من البيزنس 🔥)
                lbltotalpayment.Text = result.Summary.TotalPaid;
                lblTotalReceived.Text = result.Summary.TotalReceived;

                // 🔹 Buttons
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

        private void lblState_Click(object sender, EventArgs e)
        {

        }

        private void CBNoFrom_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
