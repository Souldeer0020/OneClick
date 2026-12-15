using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickData.Extentions;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using OneClickPOS.FrmReports;


namespace OneClickPOS.Customrs
{
    public partial class FrmCustomerDepitor : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;

        int currentPageNumber = 1;
        int totalPagesNumber = 1;

        public FrmCustomerDepitor()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            userBusiness = new UserBusiness(uow);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            
            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region LoadDropDowns

            LoadBranches();

            #endregion

        }

        private void FrmCustomerDepitor_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_clients", " سجل المستحقات", "عرض", "عرض سجل المستحقات", null, null, null);
            ShowData(currentPageNumber);
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {
                var defaultSafeId = Program.Machine?.DefaultMainSafeId;

                if (defaultSafeId == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("يرجي تحديد الخزائن الرئيسية للماكينة");
                    return;
                }
                else
                {
                    var f = new frmAddCustomersPayment().ShowDialog();
                    ShowData(currentPageNumber);
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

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

        #region Methods

        private void ShowData(int pageNumber)
        {
            try
            {
                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text
                };

                var sm = new NumberSm();

                if (CBNoFrom.Checked && !string.IsNullOrWhiteSpace(numNoFrom.Text))
                    sm.FromNum = int.Parse(numNoFrom.Text);

                if (CBNoTo.Checked && !string.IsNullOrWhiteSpace(numNoTo.Text))
                    sm.ToNum = int.Parse(numNoTo.Text);

                if (cbBranch.Checked && cmbBranches.SelectedValue != null)
                {
                    if (int.TryParse(cmbBranches.SelectedValue.ToString(), out int bId))
                    {
                        sm.BranchId = bId;
                    }
                }
                else
                {
                    sm.BranchId = null;
                }

                var business = CreateAccountsBusiness();
                var result = business.GetDues(dto, sm);

                // ===== Data =====
                dataGridView1.Rows.Clear();

                decimal total = 0;

                foreach (var item in result.Data)
                {
                    dataGridView1.Rows.Add(
                        item.No,
                        item.ClientName,
                        item.ClientPhone,
                        item.Debit
                    );

                    total += item.Debit ?? 0;
                }

                dataGridView1.Refresh();

                // ===== Totals =====
                lblTotal.Text = total.removeZeros().ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

                // ===== Pagination =====
                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();

                // ===== Buttons =====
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
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private AccountsBusiness CreateAccountsBusiness()
        {
            return new AccountsBusiness(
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

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                bool hasAllBranchesAccess =
                    userBusiness.IsAdmin(Program.Casher_Id) ||
                    Program.CurrentUserPermissions.Contains(286);

                var sm = new NumberSm();

                if (CBNoFrom.Checked && !string.IsNullOrWhiteSpace(numNoFrom.Text))
                {
                    if (int.TryParse(numNoFrom.Text.Trim(), out int fromNo))
                        sm.FromNum = fromNo;
                }

                if (CBNoTo.Checked && !string.IsNullOrWhiteSpace(numNoTo.Text))
                {
                    if (int.TryParse(numNoTo.Text.Trim(), out int toNo))
                        sm.ToNum = toNo;
                }

                if (hasAllBranchesAccess)
                {
                    if (cbBranch.Checked && cmbBranches.SelectedValue != null &&
                        int.TryParse(cmbBranches.SelectedValue.ToString(), out int bId))
                    {
                        sm.BranchId = bId;
                    }
                    else
                    {
                        sm.BranchId = null;
                    }
                }
                else
                {
                    sm.BranchId = Program.currentBranch?.Id;
                }

                string search = txtSearch?.Text?.Trim() ?? "";
                SortingDto sortingDto = null;
                bool isArabic = true;

                var business = CreateAccountsBusiness();
                var data = business.GetCustomerDepitorReport(sm, search, sortingDto, isArabic);

                PrepareReport.ViewReport(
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
