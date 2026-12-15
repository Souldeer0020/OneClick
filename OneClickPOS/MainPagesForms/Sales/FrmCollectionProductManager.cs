using OneClickBusiness.SearchModel;
using System.Collections.Generic;
using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmCollectionProductManager : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;

        private string locale = Program.currentBranch.Locale;

        public FrmCollectionProductManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            #region Load DropDowns

            LoadBranches();

            var itemMenus = dropDownBusiness.LoadItemMenues();
            if (itemMenus != null && itemMenus.Any())
            {
                cmbMenu.DisplayMember = "Name";
                cmbMenu.ValueMember = "Id";
                cmbMenu.DataSource = itemMenus;
                cmbMenu.SelectedIndex = 0;
            }
            else
            {
                cmbMenu.DataSource = null;
                cmbMenu.SelectedIndex = -1;
            }

            var categories = dropDownBusiness.LoadCategories();
            if (categories != null && categories.Any())
            {
                cmbCategories.DisplayMember = "Name";
                cmbCategories.ValueMember = "Id";
                cmbCategories.DataSource = categories;
                cmbCategories.SelectedIndex = 0;
            }
            else
            {
                cmbCategories.DataSource = null;
                cmbCategories.SelectedIndex = -1;
            }

            cmbType.SelectedIndex = 0;

            #endregion

            if (locale == "مصري")
                cbSalaCaptain.Text = "كابتن الصالة";
            else
                cbSalaCaptain.Text = Messages.LocalCaptain;

            // أول اليوم 00:00:00
            dtpFrom.Value = DateTime.Today;

            // آخر اليوم 23:59:59
            dtpTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
            dtpsession.Value = DateTime.Today;

            CBDateFrom.Checked = true;
            CBDateTo.Checked = true;

            ShowData();
        }

        private void FrmCollectionProductManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_SaleBills", "سجل التجميع بالأصناف", "عرض", "عرض سجل التجميع بالأصناف", null, null, null);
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

        private async void ShowData()
        {
            try
            {
                var business = CreateCollectionProductsBusiness();

                var response = await business.GetCollectionSaleProducts(
                    new PaginationDTO
                    {
                        Page = 1,
                        PageSize = int.MaxValue,
                        Search = txtSearch.Text.Trim()
                    },
                    new CollectionSaleProductsSM
                    {
                        BranchId = GetSelectedBranchId(),

                        SessionId = CBSession.Checked && cmbSessions.SelectedIndex != -1 && cmbSessions.SelectedValue != null
                            ? cmbSessions.SelectedValue.ToString()
                            : null,

                        CategoryId = CBCategory.Checked && cmbCategories.SelectedIndex != -1 && cmbCategories.SelectedValue != null
                            ? cmbCategories.SelectedValue.ToString()
                            : null,

                        BillType = cbType.Checked
                            ? cmbType.Text
                            : null,

                        FromDate = CBDateFrom.Checked
                            ? (DateTime?)dtpFrom.Value
                            : null,

                        ToDate = CBDateTo.Checked
                            ? (DateTime?)dtpTo.Value
                            : null,

                        MenuId = cbMenu.Checked && cmbMenu.SelectedIndex != -1 && cmbMenu.SelectedValue != null && int.TryParse(cmbMenu.SelectedValue.ToString(), out int menuId)
                            ? (int?)menuId
                            : null,

                        SessionDate = cbdatesession.Checked
                            ? (DateTime?)dtpsession.Value
                            : null,

                        CaptainId = cbSalaCaptain.Checked && cmbSalaCaptin.SelectedIndex != -1 && cmbSalaCaptin.SelectedValue != null
                            ? cmbSalaCaptin.SelectedValue.ToString()
                            : null,

                        StoreId = CBStore.Checked && cmbStores.SelectedIndex != -1 && cmbStores.SelectedValue != null
                            ? cmbStores.SelectedValue.ToString()
                            : null
                    });

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = response.Data;

                txtInTotal.Text = response.Summary.InTotal;
                txtTotalQ.Text = response.Summary.TotalQ;
                txtCost.Text = response.Summary.Cost;
                txtTotalDiscount.Text = response.Summary.TotalDiscount;
                txtProfit.Text = response.Summary.Profit;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async Task btnCacheDataClick()
        {
            btnCustomSearch.Enabled = false;

            DevExpress.XtraSplashScreen.SplashScreenManager
                .ShowDefaultWaitForm(
                    Messages.LoadingData,
                    Messages.PleaseWait);   

            try
            {
                CollectionProductsBusiness business = new CollectionProductsBusiness(uow);

                await business.RefreshSoldItemsCache();

                ShowData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(Messages.ErrorDuringOperation, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (DevExpress.XtraSplashScreen.SplashScreenManager.Default != null)
                {
                    DevExpress.XtraSplashScreen.SplashScreenManager.CloseDefaultWaitForm();
                }

                btnCustomSearch.Enabled = true;
            }
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranch.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();
                cmbBranch.DisplayMember = "branch_name";
                cmbBranch.ValueMember = "Id";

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

        private void LoadSalaCaptinsForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var captainsList = dropDownBusiness.LoadAllCaptains(false, branchId)?.ToList();

                    if (captainsList != null && captainsList.Any())
                    {
                        cmbSalaCaptin.DisplayMember = "Name";
                        cmbSalaCaptin.ValueMember = "Id";
                        cmbSalaCaptin.DataSource = captainsList;
                        cmbSalaCaptin.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbSalaCaptin.DataSource = null;
                        cmbSalaCaptin.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbSalaCaptin.DataSource = null;
                    cmbSalaCaptin.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingHallCaptains, ex.Message));
            }
        }

        private void LoadSessionsForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var sessions = uow.db.tbl_casher_sessions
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
                            Text = string.Format(Messages.SessionHeaderWithDateTime, x.No, x.UserName, x.DateFrom?.ToShortDateString(), x.DateFrom?.ToShortTimeString())
                })
                        .ToList();

                    if (sessions != null && sessions.Any())
                    {
                        cmbSessions.DisplayMember = "Text";
                        cmbSessions.ValueMember = "Id";
                        cmbSessions.DataSource = sessions;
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

            var captainsList = dropDownBusiness.LoadAllCaptains()?.ToList();
            if (captainsList != null && captainsList.Any())
            {
                cmbSalaCaptin.DisplayMember = "Name";
                cmbSalaCaptin.ValueMember = "Id";
                cmbSalaCaptin.DataSource = captainsList;
                cmbSalaCaptin.SelectedIndex = 0;
            }
            else
            {
                cmbSalaCaptin.DataSource = null;
                cmbSalaCaptin.SelectedIndex = -1;
            }

            var sessions = uow.db.tbl_casher_sessions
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
                    Text = string.Format(Messages.SessionHeaderWithDateTime, x.No, x.UserName, x.DateFrom?.ToShortDateString(), x.DateFrom?.ToShortTimeString())
        })
                .ToList();

            if (sessions != null && sessions.Any())
            {
                cmbSessions.DisplayMember = "Text";
                cmbSessions.ValueMember = "Id";
                cmbSessions.DataSource = sessions;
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
                LoadSalaCaptinsForSelectedBranch();
                LoadSessionsForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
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

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await btnCacheDataClick();
            ShowData();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                CollectionProductsBusiness business = new CollectionProductsBusiness(uow);

                string reportName = POSLanguageHelper.IsEnglish? "ProductCollection_EN.rpt" : "ProductCollection.rpt";
                Dictionary<string, object> pairs = new Dictionary<string, object>();

                DataTable Data = business.GetItemsSoldQuantityAdo(
                    GetSelectedBranchId(),

                    CBSession.Checked && cmbSessions.SelectedIndex != -1 && cmbSessions.SelectedValue != null
                        ? cmbSessions.SelectedValue.ToString()
                        : null,

                    CBCategory.Checked && cmbCategories.SelectedIndex != -1 && cmbCategories.SelectedValue != null
                        ? cmbCategories.SelectedValue.ToString()
                        : null,

                    cbType.Checked
                        ? cmbType.Text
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

                    cbSalaCaptain.Checked && cmbSalaCaptin.SelectedIndex != -1 && cmbSalaCaptin.SelectedValue != null
                        ? cmbSalaCaptin.SelectedValue.ToString()
                        : null
                );

                if (cbUseSmallPaper.Checked)
                {
                    string sessionId = CBSession.Checked && cmbSessions.SelectedIndex != -1 && cmbSessions.SelectedValue != null
                        ? cmbSessions.SelectedValue.ToString()
                        : null;

                    var summary = business.GetSessionCollectionSummary(sessionId, Program.CurrentUser.user_name);

                    pairs.Add("CasherName", summary.CasherName);
                    pairs.Add("startDate", CBDateFrom.Checked ? (object)dtpFrom.Value : DBNull.Value);
                    pairs.Add("endDate", CBDateTo.Checked ? (object)dtpTo.Value : DBNull.Value);
                    pairs.Add("TotalItems", summary.TotalItems);
                    pairs.Add("ItemsCount", summary.ItemsCount);
                    pairs.Add("TotalDis", summary.TotalDis);
                    pairs.Add("TotalVat", summary.TotalVat);
                    pairs.Add("TotalService", summary.TotalService);
                    pairs.Add("TotalDeliveryService", summary.TotalDeliveryService);
                    pairs.Add("NetValue", summary.NetValue);
                    pairs.Add("CashPaid", summary.CashPaid);
                    pairs.Add("VisaPaid", summary.VisaPaid);
                    pairs.Add("RefundCount", summary.RefundCount);
                    pairs.Add("TotalRefundItems", summary.TotalRefundItems);

                    reportName = POSLanguageHelper.IsEnglish ? "ProductCollection_80mm_EN.rpt" : "ProductCollection_80mm.rpt";
                }

                ReportMaker.PrepareReport.ViewReport(
                    null,
                    reportName,
                    Messages.ItemsSummary,
                    pairs,
                    Data);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        #endregion

        #region Events

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void CBBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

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