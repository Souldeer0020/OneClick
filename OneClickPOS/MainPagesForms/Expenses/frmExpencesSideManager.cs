using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using OneClickPOS.MainPagesForms;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.Expences
{
    public partial class frmExpencesSideManager : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;

        int currentPageNumber = 1;
        int totalPagesNumber = 1;
        
        public frmExpencesSideManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            d = new ImportantFunctions(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            dataGridView1.AutoGenerateColumns = false;
            this.Load += async (s, e) => await ShowData();
        }

        private void frmExpencesSideManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_expences_sides", " سجل جهات الصرف", "عرض", "عرض سجل جهات الصرف", null, null, null);
        }

        #region Buttons

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmAddExpanceSide().ShowDialog();
            await ShowData();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow != null)
            {
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                var f = new frmAddExpanceSide(s).ShowDialog();
                await ShowData();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.sureDeleteRow, Messages.Warning, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string sideId = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                
                var bus = CreateExpensesBusiness();
                bool deleted = await bus.DeleteExpenceSideAsync(sideId);
                if (deleted)
                {
                    string sideName = dataGridView1.CurrentRow.Cells["side_name"].Value.ToString();
                    d.InsertIntoLog("tbl_expences_sides", "سجل جهات الصرف", "حذف", $"حذف جهة صرف باسم {sideName}", null, null, sideId);

                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);

                    await ShowData();
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeleteError, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            currentPageNumber = 1;
            await ShowData();
        }

        private async void btnFirst_Click(object sender, EventArgs e)
        {
            if (currentPageNumber != 1)
            {
                currentPageNumber = 1;
                await ShowData();
            }
        }

        private async void btnLastPage_Click(object sender, EventArgs e)
        {
            if (currentPageNumber != totalPagesNumber)
            {
                currentPageNumber = totalPagesNumber;
                await ShowData();
            }
        }

        private async void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentPageNumber > 1)
            {
                currentPageNumber--;
                await ShowData();
            }
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPageNumber < totalPagesNumber)
            {
                currentPageNumber++;
                await ShowData();
            }
        }

        #endregion

        #region TextBoxes

        private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
               await ShowData();
            }
        }

        #endregion

        #region Methods

        private async Task ShowData()
        {
            try
            {
                var bus = CreateExpensesBusiness();
                var result = await bus.GetAllExpensesSideAsync(new PaginationDTO
                {
                    Page = currentPageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text
                });

                // 🔥 Pagination من البيزنس مباشرة
                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                var lst = result.Data.Select((x, index) => new
                {
                    x.Id,
                    Index = ((currentPageNumber - 1) * d.pageRowsCount) + index + 1,
                    Name = x.Name
                }).ToList();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = lst;

                // 🔹 إخفاء الأعمدة
                if (dataGridView1.Columns.Contains("Id"))
                    dataGridView1.Columns["Id"].Visible = false;

                // 🔹 Labels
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
                MessageBox.Show(Messages.SomethingWentWrong + $" : {ex.Message}");
            }
        }

        private ExpensesBusiness CreateExpensesBusiness()
        {
            return new ExpensesBusiness(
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
