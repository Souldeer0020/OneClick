using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Accounts
{
    public partial class FrmCaptinsAccount : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;

        private string SessionId = null;
        private string CaptinId = null;

        public FrmCaptinsAccount()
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

            #endregion
        }

        private void FrmCaptinsAccount_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_SaleBills", "حساب كابتن الصالة", "عرض", "عرض سجل حسابات كابتن الصالة", null, null, null);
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
                // 🔹 Session
                if (rdbCurrentSession.Checked)
                {
                    if (Program.Session_Id == null)
                    {
                        rdbSelectSession.Checked = true;
                        return;
                    }
                    else
                    {
                        SessionId = Program.Session_Id;
                    }
                }
                else
                {
                    if (cmbSessions.SelectedIndex == -1 || cmbSessions.SelectedValue == null)
                        return;

                    SessionId = cmbSessions.SelectedValue.ToString();
                }

                // 🔹 Captain
                if (cmbCaptin.SelectedIndex == -1 || cmbCaptin.SelectedValue == null)
                    return;

                CaptinId = cmbCaptin.SelectedValue.ToString();

                // 🔹 Search Model
                var sm = new CaptainAccountsSM
                {
                    CaptainId = CaptinId
                };

                // 🔹 Filters
                if (tabControl1.SelectedIndex == 1)
                {
                    if (chFromDate.Checked)
                        sm.FromDate = dtpFrom.Value;

                    if (chToDate.Checked)
                        sm.ToDate = dtpTo.Value;
                }
                else if (tabControl1.SelectedIndex == 0 && SessionId != null)
                {
                    sm.SessionId = SessionId;
                }

                sm.BranchId = GetSelectedBranchId();

                var pagination = new PaginationDTO
                {
                    Page = 1,
                    PageSize = 10000000
                };

                // 🔹 Call Business
                var business = CreateAccountsBusiness();
                var result = await business.GetCaptainAccountsAsync(pagination, sm);

                // 🔹 Bind Grid
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.Data;

                // 🔹 Summary
                lblBillTotal.Text = result.Summary.BillTotal;
                lblDeliveryCost.Text = result.Summary.ServiceValue;
                lblRowCount.Text = result.TotalCounts.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void InitializeDropDowns()
        {
            var captains = dropDownBusiness.LoadAllCaptains()?.ToList();
            if (captains != null && captains.Any())
            {
                cmbCaptin.DisplayMember = "Name";
                cmbCaptin.ValueMember = "Id";
                cmbCaptin.DataSource = captains;
                cmbCaptin.SelectedIndex = 0;
            }
            else
            {
                cmbCaptin.DataSource = null;
                cmbCaptin.SelectedIndex = -1;
            }

            var sessions = dropDownBusiness.LoadAllSessions()?.ToList();
            if (sessions != null && sessions.Any())
            {
                cmbSessions.DisplayMember = "Name";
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
                LoadSalaCaptinsForSelectedBranch();
                LoadSessionsForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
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
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private void LoadSalaCaptinsForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var captains = dropDownBusiness.LoadAllCaptains(false, branchId)?.ToList();

                    if (captains != null && captains.Any())
                    {
                        cmbCaptin.DisplayMember = "Name";
                        cmbCaptin.ValueMember = "Id";
                        cmbCaptin.DataSource = captains;
                        cmbCaptin.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbCaptin.DataSource = null;
                        cmbCaptin.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbCaptin.DataSource = null;
                    cmbCaptin.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingSalaCaptains,ex.Message));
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
                            x.DateFrom,
                            UserName = x.tbl_users != null ? x.tbl_users.user_name : ""
                        })
                        .AsEnumerable()
                        .Select(x => new
                        {
                            x.Id,
                            Text = string.Format(Messages.ShiftHeaderText, x.DateFrom, x.UserName)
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
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingSessions,ex.Message));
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

        #region Buttons

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count != 0)
            {
                var lang = POSLanguageHelper.IsEnglish ? "en" : "ar";
                ReportMaker.ReportFunctions.printCaptainAccountReport(SessionId, CaptinId, lang);
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoDataToPrint);
            }
        }

        #endregion

        #region DropDowns

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }
        
        private void cmbSessions_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowData();
        }

        private void cmbCaptin_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowData();
        }

        #endregion

        #region Events

        private void rdbCurrentSession_CheckedChanged(object sender, EventArgs e)
        {
            ShowData();
        }

        private void CBBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowData();
        }

        #endregion

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}