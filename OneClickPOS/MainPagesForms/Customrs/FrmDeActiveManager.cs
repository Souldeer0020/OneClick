using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using OneClickData;
using System;
using System.Collections.Generic;
using OneClickPOS.FrmReports;

namespace OneClickPOS.Customrs
{
    public partial class FrmDeActiveManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        Functions f;

        int currentPageNumber = 1;
        int totalPagesNumber = 1;

        public FrmDeActiveManager()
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
            
            ShowData(currentPageNumber);
        }

        private void FrmDeActiveManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_clients", " سجل العملاء الغير نشيطين", "عرض", "عرض سجل العملاء الغير نشيطين", null, null, null);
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

                var bus = CreateClientsBusiness();
                var result = await bus.GetDeActiveClients(dto);

                // Binding
                dgvDetails.AutoGenerateColumns = false;
                dgvDetails.DataSource = null;
                dgvDetails.DataSource = result.Data;

                // Pagination
                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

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

        private ClientsBusiness CreateClientsBusiness()
        {
            return new ClientsBusiness(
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
                ShowData(currentPageNumber);
            }
        }

        #endregion

        #region Buttons

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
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

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearch?.Text?.Trim() ?? "";
                SortingDto sortingDto = null;
                bool isArabic = true;

                var bus = CreateClientsBusiness();
                var data = await bus.GetDeActiveClientsReportAsync(search, sortingDto, isArabic);

                OneClickPOS.FrmReports.PrepareReport.ViewReport(
                    null,
                    data.ReportName,
                    data.ReportTitle,
                    data.Pairs ?? new Dictionary<string, object>(),
                    data.DataTable
                );
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }
    }
}
