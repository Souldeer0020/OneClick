using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickPOS.Data;
using System;
using System.Windows.Forms;

namespace OneClickPOS.Accounts
{
    public partial class FrmBoxInOutManager : Form
    {
        private UnitOfWork uow;
        private BoxInOutBusiness boxInOutBusiness;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        int currentPageNumber = 1;
        int totalPagesNumber = 1;

        public FrmBoxInOutManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            boxInOutBusiness = new BoxInOutBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            ShowData(currentPageNumber);
        }

        private void FrmBoxInOutManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_box_inout", " سجل القبض والصرف", "عرض", "عرض سجل القبض والصرف", null, null, null);
        }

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

                var sm = new BoxInOuSM();

                // فلترة رقم
                if (CBNoFrom.Checked && !string.IsNullOrWhiteSpace(numNoFrom.Text))
                    sm.FromNum = int.Parse(numNoFrom.Text);

                if (CBNoTo.Checked && !string.IsNullOrWhiteSpace(numNoTo.Text))
                    sm.ToNum = int.Parse(numNoTo.Text);

                // فلترة تاريخ
                if (CBFrom.Checked)
                    sm.FromDate = dtpFrom.Value;

                if (CBTo.Checked)
                    sm.ToDate = dtpTo.Value;

                var boxInOutBusiness = CreateBoxInOutBusiness();
                var result = await boxInOutBusiness.GetBoxInOut(dto, sm);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.Data;

                // Pagination
                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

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

        private BoxInOutBusiness CreateBoxInOutBusiness()
        {
            return new BoxInOutBusiness(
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

            if (Program.Session_Id == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartShiftFirst);
            }
            else
            {
                new frmBoxInOutAddEdit().ShowDialog();
            }
            ShowData(currentPageNumber);
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(Messages.ConfirmDeleteRow, Messages.Attention, MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            string id = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

            try
            {
                var boxInOutBusiness = CreateBoxInOutBusiness();
                await boxInOutBusiness.DeleteBoxInOutAsync(id);

                MessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowData(currentPageNumber);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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

            //FrmReports.frmBox_InOutReport f = new FrmReports.frmBox_InOutReport();
            //f.ShowDialog();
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
        
    }
}
