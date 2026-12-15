using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickPOS.FrmReports;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmCollectionPurchasesComponentManager : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;

        public FrmCollectionPurchasesComponentManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(
                Program.CS,
                Program.SysK,
                Program.Machine.Id,
                Program.sync,
                Program.pos,
                Program.CurrentUser.Id,
                Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            #region Load DropDowns

            LoadBranches();

            cmbCategories.DisplayMember = "Name";
            cmbCategories.ValueMember = "Id";
            cmbCategories.DataSource = dropDownBusiness.LoadComponentCategories();

            #endregion

            TimeSpan tstart = (TimeSpan)(
                     ImportantFunctions.ExecuteScaler(
                         $"Select Top 1 DayStartTime from tbl_branches where Id={Program.currentBranch.Id} and SysK='{uow.SysK}'")
                     ?? new TimeSpan(00, 00, 00));

            DateTime startDate = DateTime.Now.Date;

            startDate = startDate.AddSeconds(tstart.TotalSeconds);

            TimeSpan tend = (TimeSpan)(
                     ImportantFunctions.ExecuteScaler(
                         $"Select Top 1 DayEndTime from tbl_branches where Id={Program.currentBranch.Id} and SysK='{uow.SysK}'")
                     ?? new TimeSpan(23, 59, 59));

            DateTime endDate = DateTime.Now.Date;

            dtpsession.Value = startDate;
            endDate = endDate.AddSeconds(tend.TotalSeconds);

            if (tend < tstart)
            {
                endDate = endDate.AddDays(1);
            }

            if (startDate > DateTime.Now)
            {
                startDate = startDate.AddDays(-1);
            }

            var differ = endDate - startDate;

            if (differ.Days == 1)
            {
                endDate = endDate.AddDays(-1);
            }

            dtpFrom.Value = startDate;
            dtpTo.Value = endDate;

            CBDateFrom.Checked = true;
            CBDateTo.Checked = true;

            ShowData();
        }

        #region Helpers

        private int? GetSelectedBranchId()
        {
            if (CBBranch.Checked && cmbBranch.SelectedValue != null &&
                int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
            {
                return branchId;
            }
            return null;
        }

        #endregion

        #region Methods

        private void LoadBranches()
        {
            try
            {
                cmbBranch.DisplayMember = "branch_name";
                cmbBranch.ValueMember = "Id";
                cmbBranch.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

                if (Program.currentBranch != null)
                {
                    cmbBranch.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranch.Enabled = hasAccess;
                CBBranch.Enabled = hasAccess;
                CBBranch.Checked = true;

                ConditionDropDownAndCheckBox();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private void LoadStoresForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var storesList = dropDownBusiness.LoadStores(branchId);

                    if (storesList != null && storesList.Any())
                    {
                        cmbStores.DisplayMember = "Name";
                        cmbStores.ValueMember = "Id";
                        cmbStores.DataSource = storesList;
                        cmbStores.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbStores.DataSource = null;
                        cmbStores.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbStores.DataSource = null;
                    cmbStores.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingStores, ex.Message));
            }
        }

        private void LoadSessionsForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var sessionsList = uow.db.tbl_casher_sessions
                        .Where(p =>
                            p.Branch_Id == branchId &&
                            p.SysK == uow.SysK &&
                            p.IsDeleted != true)
                        .OrderByDescending(p => p.No)
                        .Select(x => new
                        {
                            x.Id,
                            x.No,
                            UserName = x.tbl_users != null ? x.tbl_users.user_name : "",
                            x.DateFrom
                        })
                        .AsEnumerable()
                        .Select(x => new
                        {
                            x.Id,
                            Text = string.Format(Messages.SessionHeaderFormat, x.No, x.UserName, (x.DateFrom.HasValue ? x.DateFrom.Value.ToString("yyyy/MM/dd hh:mm tt") : ""))
                        })
                        .ToList();

                    if (sessionsList != null && sessionsList.Any())
                    {
                        cmbSessions.DisplayMember = "Text";
                        cmbSessions.ValueMember = "Id";
                        cmbSessions.DataSource = sessionsList;
                        cmbSessions.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbSessions.DataSource = null;
                        cmbSessions.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbSessions.DataSource = null;
                    cmbSessions.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingShifts, ex.Message));
            }
        }

        private void InitializeDropDowns()
        {
            var storesList = dropDownBusiness.LoadStores();
            if (storesList != null && storesList.Any())
            {
                cmbStores.DisplayMember = "Name";
                cmbStores.ValueMember = "Id";
                cmbStores.DataSource = storesList;
                cmbStores.SelectedIndex = 0;
            }
            else
            {
                cmbStores.DataSource = null;
                cmbStores.SelectedIndex = -1;
            }

            var sessionsList = uow.db.tbl_casher_sessions
                .Where(p =>
                    p.SysK == uow.SysK &&
                    p.IsDeleted != true)
                .OrderByDescending(p => p.No)
                .Select(x => new
                {
                    x.Id,
                    x.No,
                    UserName = x.tbl_users != null ? x.tbl_users.user_name : "",
                    x.DateFrom
                })
                .AsEnumerable()
                .Select(x => new
                {
                    x.Id,
                    Text = string.Format(Messages.SessionHeaderFormat, x.No, x.UserName, (x.DateFrom.HasValue ? x.DateFrom.Value.ToString("yyyy/MM/dd hh:mm tt") : ""))
                })
                .ToList();

            if (sessionsList != null && sessionsList.Any())
            {
                cmbSessions.DisplayMember = "Text";
                cmbSessions.ValueMember = "Id";
                cmbSessions.DataSource = sessionsList;
                cmbSessions.SelectedIndex = 0;
            }
            else
            {
                cmbSessions.DataSource = null;
                cmbSessions.SelectedIndex = -1;
            }
        }

        private void ConditionDropDownAndCheckBox()
        {
            if (CBBranch.Checked && cmbBranch.SelectedValue != null)
            {
                LoadStoresForSelectedBranch();
                LoadSessionsForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
            }
        }

        private async void ShowData()
        {
            try
            {
                var business = CreateCollectionComponentsBusiness();

                var dto = new PaginationDTO
                {
                    Page = 1,
                    PageSize = int.MaxValue,
                    Search = txtSearch.Text.Trim()
                };

                var sm = new CollectionPurchaseComponentsSM
                {
                    BranchId = GetSelectedBranchId(),

                    SessionId =
                        CBSession.Checked && cmbSessions.SelectedIndex != -1 && cmbSessions.SelectedValue != null
                            ? cmbSessions.SelectedValue.ToString()
                            : null,

                    CategoryId =
                        CBCategory.Checked && cmbCategories.SelectedIndex != -1 && cmbCategories.SelectedValue != null
                            ? cmbCategories.SelectedValue.ToString()
                            : null,

                    FromDate =
                        CBDateFrom.Checked
                            ? (DateTime?)dtpFrom.Value
                            : null,

                    ToDate =
                        CBDateTo.Checked
                            ? (DateTime?)dtpTo.Value
                            : null,

                    SessionDate =
                        cbdatesession.Checked
                            ? (DateTime?)dtpsession.Value
                            : null,

                    StoreId =
                        CBStore.Checked && cmbStores.SelectedIndex != -1 && cmbStores.SelectedValue != null
                            ? cmbStores.SelectedValue.ToString()
                            : null,
                };

                var result = await business.GetCollectionPurchaseComponents(dto, sm);
                var list = result.Data;

                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = list;

                // إخفاء أي أعمدة غير مطلوبة
                if (dataGridView1.Columns.Contains("Price"))
                    dataGridView1.Columns["Price"].Visible = false;

                // أسماء الأعمدة
                if (dataGridView1.Columns.Contains("No")) dataGridView1.Columns["No"].HeaderText = Messages.ComponentNumber;
                if (dataGridView1.Columns.Contains("Barcode")) dataGridView1.Columns["Barcode"].HeaderText = Messages.ComponentBarcode;
                if (dataGridView1.Columns.Contains("ComponentName")) dataGridView1.Columns["ComponentName"].HeaderText = Messages.ComponentName;
                if (dataGridView1.Columns.Contains("CategoryName")) dataGridView1.Columns["CategoryName"].HeaderText = Messages.CategoryName;
                if (dataGridView1.Columns.Contains("PurchasePrice")) dataGridView1.Columns["PurchasePrice"].HeaderText = Messages.CurrentComponentPrice;
                if (dataGridView1.Columns.Contains("TotalQ")) dataGridView1.Columns["TotalQ"].HeaderText = Messages.TotalPurchasedQuantity;
                if (dataGridView1.Columns.Contains("TotalP")) dataGridView1.Columns["TotalP"].HeaderText = Messages.TotalQuantityPrice;
                if (dataGridView1.Columns.Contains("UnitName")) dataGridView1.Columns["UnitName"].HeaderText = Messages.ComponentUnit;
                if (dataGridView1.Columns.Contains("DiscountValue")) dataGridView1.Columns["DiscountValue"].HeaderText = Messages.Discounts;
                if (dataGridView1.Columns.Contains("AvgPrice")) dataGridView1.Columns["AvgPrice"].HeaderText = Messages.AveragePurchasePrice;

                // ترتيب الأعمدة
                if (dataGridView1.Columns.Contains("No")) dataGridView1.Columns["No"].DisplayIndex = 0;
                if (dataGridView1.Columns.Contains("Barcode")) dataGridView1.Columns["Barcode"].DisplayIndex = 1;
                if (dataGridView1.Columns.Contains("ComponentName")) dataGridView1.Columns["ComponentName"].DisplayIndex = 2;
                if (dataGridView1.Columns.Contains("CategoryName")) dataGridView1.Columns["CategoryName"].DisplayIndex = 3;
                if (dataGridView1.Columns.Contains("PurchasePrice")) dataGridView1.Columns["PurchasePrice"].DisplayIndex = 4;
                if (dataGridView1.Columns.Contains("TotalQ")) dataGridView1.Columns["TotalQ"].DisplayIndex = 5;
                if (dataGridView1.Columns.Contains("TotalP")) dataGridView1.Columns["TotalP"].DisplayIndex = 6;
                if (dataGridView1.Columns.Contains("UnitName")) dataGridView1.Columns["UnitName"].DisplayIndex = 7;
                if (dataGridView1.Columns.Contains("DiscountValue")) dataGridView1.Columns["DiscountValue"].DisplayIndex = 8;
                if (dataGridView1.Columns.Contains("AvgPrice")) dataGridView1.Columns["AvgPrice"].DisplayIndex = 9;

                // حجم الأعمدة
                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    if (col.Visible)
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                dataGridView1.Refresh();

                txtInTotal.Text = result.Summary?.InTotal ?? "0";
                txtTotalQ.Text = result.Summary?.TotalQ ?? "0";
                txtTotalDiscount.Text = list != null ? list.Sum(x => x.DiscountValue ?? 0).ToString() : "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private CollectionComponentsBusiness CreateCollectionComponentsBusiness()
        {
            return new CollectionComponentsBusiness(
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
            ShowData();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                CollectionPurchaseComponentsSM sm = new CollectionPurchaseComponentsSM
                {
                    BranchId = GetSelectedBranchId(),

                    SessionId =
                        CBSession.Checked && cmbSessions.SelectedIndex != -1 && cmbSessions.SelectedValue != null
                            ? cmbSessions.SelectedValue.ToString()
                            : null,

                    CategoryId =
                        CBCategory.Checked && cmbCategories.SelectedIndex != -1 && cmbCategories.SelectedValue != null
                            ? cmbCategories.SelectedValue.ToString()
                            : null,

                    FromDate =
                        CBDateFrom.Checked
                            ? (DateTime?)dtpFrom.Value
                            : null,

                    ToDate =
                        CBDateTo.Checked
                            ? (DateTime?)dtpTo.Value
                            : null,

                    Search =
                        txtSearch.Text.Trim(),

                    SessionDate =
                        cbdatesession.Checked
                            ? (DateTime?)dtpsession.Value
                            : null,

                    StoreId =
                        CBStore.Checked && cmbStores.SelectedIndex != -1 && cmbStores.SelectedValue != null
                            ? cmbStores.SelectedValue.ToString()
                            : null,

                    UseSmallPaper = cbUseSmallPaper.Checked,

                    LangIndex = POSLanguageHelper.IsEnglish ? 1 : 0
                };

                var business = CreateCollectionComponentsBusiness();

                var report = business.GetPurchaseComponentsCollectionReport(sm);

                PrepareReport.ViewReport(
                    null,
                    report.ReportName,
                    report.ReportTitle,
                    report.Pairs,
                    report.DataTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        #endregion

        #region Events

        private void FrmCollectionPurchasesComponentManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog(
                "tbl_purchase_bills",
                "سجل تجميع بالخامات المشتراه",
                "عرض",
                "عرض سجل تجميع بالخامات المشتراه",
                null,
                null,
                null);
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void CBBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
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
    }
}