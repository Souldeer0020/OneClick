using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickPOS.Data;
using System;
using System.Windows.Forms;

namespace OneClickPOS.Auth
{
    public partial class FrmActivity : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        private int currentPageNumber = 1;
        private int totalPagesNumber = 1;

        public FrmActivity()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region LoadDropDowns

            cmbUsers.DisplayMember = "Name";
            cmbUsers.ValueMember = "Id";
            cmbUsers.DataSource = dropDownBusiness.LoadUsers();
            cmbUsers.SelectedIndex = -1; // ليكون البحث اختيارياً في البداية

            #endregion
            
            ShowData(currentPageNumber);
        }

        private void FrmActivity_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_Log", " سجل النشاطات", "فتح", "فتح سجل النشاطات", null, null, null);
        }

        #region Methods

        private async void ShowData(int pageNumber)
        {
            try
            {
                // تغيير مؤشر الماوس للتنبيه بالتحميل
                this.Cursor = Cursors.WaitCursor;

                var sm = new LogSM
                {
                    UserId = (CBUser.Checked && cmbUsers.SelectedValue != null) ? cmbUsers.SelectedValue.ToString() : null,
                    FromDate = CBDateFrom.Checked ? dtpFrom.Value : (DateTime?)null,
                    ToDate = CBDateTo.Checked ? dtpTo.Value : (DateTime?)null
                };

                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text.Trim()
                };

                var business = CreateLogBusiness();
                var response = await business.GetAllAsync(dto, sm);
                
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = response.Data;
                
                currentPageNumber = response.PageNumber;
                totalPagesNumber = response.TotalPages;
                
                lblCurrentPage.Text = response.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = response.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblRowCount.Text = response.TotalCounts.ToString();
                
                btnFirst.Enabled = currentPageNumber > 1;
                btnPrevious.Enabled = currentPageNumber > 1;
                btnNext.Enabled = currentPageNumber < totalPagesNumber;
                btnLast.Enabled = currentPageNumber < totalPagesNumber;
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.GeneralError, ex.Message), Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }
        
        private LogBusiness CreateLogBusiness()
        {
            return new LogBusiness(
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            currentPageNumber = 1; // البحث دائماً يبدأ من الصفحة الأولى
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

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                currentPageNumber = 1;
                ShowData(currentPageNumber);
            }
        }

        #endregion
    }
}