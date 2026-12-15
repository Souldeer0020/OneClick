using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using OneClickPOS.FrmReports;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmCollectionPurchasesProductManager : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;

        public FrmCollectionPurchasesProductManager()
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

            // ربط حدث تنسيق الخلايا لحذف الأصفار الزائدة
            dataGridView1.CellFormatting += DataGridView1_CellFormatting;

            #region Load DropDowns

            LoadBranches();

            cmbMenu.DisplayMember = "Name";
            cmbMenu.ValueMember = "Id";
            cmbMenu.DataSource = dropDownBusiness.LoadItemMenues();

            cmbCategories.DisplayMember = "Name";
            cmbCategories.ValueMember = "Id";
            cmbCategories.DataSource = dropDownBusiness.LoadCategories();

            #endregion

            TimeSpan tstart =
                (TimeSpan)(
                    ImportantFunctions.ExecuteScaler(
                        $"Select Top 1 DayStartTime from tbl_branches where Id={Program.currentBranch.Id} and SysK='{uow.SysK}'")
                    ?? new TimeSpan(00, 00, 00));

            DateTime startDate = DateTime.Now.Date;
            startDate = startDate.AddSeconds(tstart.TotalSeconds);

            TimeSpan tend =
                (TimeSpan)(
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

        #region Events

        private void FrmCollectionProductManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog(
                "tbl_purchase_bills",
                "سجل تجميع بالاصناف المشتراه",
                "عرض",
                "عرض سجل تجميع بالاصناف المشتراه",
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
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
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

        private void ShowData()
        {
            try
            {
                var collectionProductsBusiness = CreateCollectionProductsBusiness();

                DataTable Data = collectionProductsBusiness.GetItemsPurchaseQuantityAdo(
                    GetSelectedBranchId(),

                    CBSession.Checked && cmbSessions.SelectedIndex != -1 && cmbSessions.SelectedValue != null
                        ? cmbSessions.SelectedValue.ToString()
                        : null,

                    CBCategory.Checked && cmbCategories.SelectedIndex != -1 && cmbCategories.SelectedValue != null
                        ? cmbCategories.SelectedValue.ToString()
                        : null,

                    CBDateFrom.Checked
                        ? (DateTime?)dtpFrom.Value
                        : null,

                    CBDateTo.Checked
                        ? (DateTime?)dtpTo.Value
                        : null,

                    !string.IsNullOrWhiteSpace(txtSearch.Text)
                        ? txtSearch.Text.Trim()
                        : "",

                    cbMenu.Checked && cmbMenu.SelectedIndex != -1 && cmbMenu.SelectedValue != null && int.TryParse(cmbMenu.SelectedValue.ToString(), out int menuId)
                        ? (int?)menuId
                        : null,

                    cbdatesession.Checked
                        ? (DateTime?)dtpsession.Value
                        : null,

                    CBStore.Checked && cmbStores.SelectedIndex != -1 && cmbStores.SelectedValue != null
                        ? cmbStores.SelectedValue.ToString()
                        : ""
                );

                decimal sumQuantity =
                    Data.Rows.Count > 0
                        ? Convert.ToDecimal(Data.Compute("SUM(totalQ)", string.Empty))
                        : 0;

                decimal sumTotal =
                    Data.Rows.Count > 0
                        ? Convert.ToDecimal(Data.Compute("SUM(totalP)", string.Empty))
                        : 0;

                decimal sumDiscount =
                    Data.Rows.Count > 0
                        ? Convert.ToDecimal(Data.Compute("SUM(DiscountValue)", string.Empty))
                        : 0;

                // إعادة تسمية الأعمدة
                string[] columnNames =
                {
                    Messages.ItemNumber,
                    Messages.ItemBarcode,
                    Messages.ItemName,
                    Messages.CategoryName,
                    Messages.CurrentItemPrice,
                    Messages.TotalPurchasedQuantity,
                    Messages.TotalQuantityPrice,
                    Messages.ItemUnit,
                    Messages.Discounts,
                    Messages.AveragePurchasePrice
                };

                for (int i = 0; i < columnNames.Length && i < Data.Columns.Count; i++)
                {
                    Data.Columns[i].ColumnName = columnNames[i];
                }

                dataGridView1.DataSource = Data;

                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    col.Name = col.HeaderText;
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                dataGridView1.Refresh();

                txtInTotal.Text = sumTotal.removeZerosToStr();
                txtTotalQ.Text = sumQuantity.removeZerosToStr();
                txtTotalDiscount.Text = sumDiscount.removeZerosToStr();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorDisplayingData, ex.Message));
            }
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.Value == DBNull.Value) return;

            string colName = dataGridView1.Columns[e.ColumnIndex].Name;

            string[] targetColumns = new string[]
            {
                Messages.CurrentItemPrice,
                Messages.AveragePurchasePrice,
                Messages.TotalPurchasedQuantity,
                Messages.TotalQuantityPrice,
                Messages.Discounts
            };

            if (targetColumns.Contains(colName))
            {
                if (decimal.TryParse(e.Value.ToString(), out decimal val))
                {
                    e.Value = val.removeZerosToStr();
                    e.FormattingApplied = true;
                }
            }
        }

        private CollectionProductsBusiness CreateCollectionProductsBusiness()
        {
            return new CollectionProductsBusiness(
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
                CollectionPurchaseProductsSM SM =
                    new CollectionPurchaseProductsSM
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

                        MenuId =
                            cbMenu.Checked && cmbMenu.SelectedIndex != -1 && cmbMenu.SelectedValue != null && int.TryParse(cmbMenu.SelectedValue.ToString(), out int menuId)
                                ? (int?)menuId
                                : null,

                        SessionDate =
                            cbdatesession.Checked
                                ? (DateTime?)dtpsession.Value
                                : null,

                        UseSmallPaper =
                            cbUseSmallPaper.Checked,

                        LangIndex = POSLanguageHelper.IsEnglish ? 1 : 0
                    };

                CollectionProductsBusiness business = new CollectionProductsBusiness(uow);

                var report = business.GetPurchaseProductCollectionReport(SM);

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