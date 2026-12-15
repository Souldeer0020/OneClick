using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Services;
using OneClickBusiness.VM;
using OneClickPOS.Data;
using OneClickPOS.Sessions;
using System;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmSessionsManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;

        public FrmSessionsManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            userBusiness = new UserBusiness(uow);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            #region Load DropDowns

            LoadBranches();

            cmbCasher.DisplayMember = "Name";
            cmbCasher.ValueMember = "Id";
            cmbCasher.DataSource = dropDownBusiness.LoadUsers();

            #endregion

            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.SessionNumber,
                Width = 100,
                Name = "No",
                DataPropertyName = "No",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Day,
                Width = 150,
                Name = "DayInWeek",
                DataPropertyName = "DayInWeek",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.StartDate,
                Width = 150,
                Name = "SessionStartDateString",
                DataPropertyName = "DateFrom",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.EndDate,
                Width = 150,
                Name = "SessionEndDateString",
                DataPropertyName = "DateTo",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.StartTime,
                Width = 100,
                Name = "SessionStartTime",
                DataPropertyName = "SessionStartTime",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.EndTime,
                Width = 100,
                Name = "SessionEndTime",
                DataPropertyName = "SessionEndTime",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.CashierName,
                Width = 100,
                Name = "user_name",
                DataPropertyName = "UserName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.OpeningAmount,
                Width = 100,
                Name = "PreBalance",
                DataPropertyName = "PreBalance",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.FinalAmount,
                Width = 100,
                Name = "FinalBalance",
                DataPropertyName = "FinalBalance",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ActualAmount,
                Width = 100,
                Name = "FinalBalance", // ملاحظة: الاسم مكرر في الكود الأصلي
                DataPropertyName = "CasherFinalValue",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ShortageOrExcess,
                Width = 100,
                Name = "FinalBalance", // ملاحظة: الاسم مكرر في الكود الأصلي
                DataPropertyName = "Difference",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            // أول اليوم 00:00:00
            dtpFrom.Value = DateTime.Today;

            // آخر اليوم 23:59:59
            dtpTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);

            LoadInitialData();
        }

        private void FrmSessionsManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_casher_sessions", "سجل الجلسات", "عرض", "عرض سجل الجلسات", null, null, null);
        }

        #region Buttons

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await ShowData();
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            new FrmReports.frmSessionsReport().ShowDialog();
        }

        private async void btnEditOpenBalance_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells[0].Value.ToString();
                frmEditOpenBalance f = new frmEditOpenBalance(s);

                f.ShowDialog();
                await ShowData();
            }
        }

        private void btnSessionDetails_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow?.DataBoundItem is CasherSessionsVM row)
            {
                new Casher_Report(row.CasherSessionId).ShowDialog();
            }
        }
        private async void btnSalesSession_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow != null)
            {
                var sessionBusiness = CreateSessionBusiness();
                var langIndex = POSLanguageHelper.IsEnglish ? 1 : 0;
                string sessionId = dgvDetails.CurrentRow.Cells["Id"]?.Value?.ToString();
                var data = await sessionBusiness.GetDailySalesReport(sessionId, langIndex);

                ReportMaker.PrepareReport.ViewReport(null, data.ReportName, data.ReportTitle, data.Pairs, data.Items);
            }
        }

        private void btnPrintSelectedSession_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDetails.CurrentRow != null)
                {
                    var EmailsBus = CreateReportsEmailService();

                    string ID = dgvDetails.CurrentRow.Cells[0].Value.ToString();
                    var langIndex = POSLanguageHelper.IsEnglish ? 1 : 0;
                    var data = EmailsBus.getSessionReport(ID, langIndex);

                    string path = EmailsBus.GetPdf(data.Query, data.ReportName, data.ReportTitle, data.Pairs);
                    if (path != null)
                    {
                        System.Diagnostics.Process.Start(path);
                    }
                    else
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoDataToPrint, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralErrorWithSpace, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEditActualValue_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells[0].Value.ToString();
                frmEditActualBalance f = new frmEditActualBalance(s);
                f.ShowDialog();

                await ShowData();
            }
        }

        private async void btnRecalculateFinalValue_Click(object sender, EventArgs e)
        {
            try
            {
                var bus = CreateSessionBusiness();
                bool result = await bus.RecalculateFinalBalanceForAllShift();

                if (result)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.AllShiftsUpdatedSuccessfully,
                        Messages.Done,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.ErrorUpdatingShifts,
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        #endregion

        #region Methods

        private async Task ShowData()
        {
            try
            {
                var pagination = new PaginationDTO
                {
                    Page = 1,
                    PageSize = 10000000
                };

                var searchModel = new SessionSM();

                if (cbBranch.Checked && cmbBranches.SelectedValue != null)
                {
                    if (int.TryParse(cmbBranches.SelectedValue.ToString(), out int bId))
                    {
                        searchModel.BranchId = bId;
                    }
                }
                else
                {
                    searchModel.BranchId = null;
                }

                if (CBDateFrom.Checked)
                    searchModel.FromDate = dtpFrom.Value;

                if (CBDateTo.Checked)
                    searchModel.ToDate = dtpTo.Value;

                if (CBCasher.Checked && cmbCasher.SelectedValue != null)
                    searchModel.CashierId = cmbCasher.SelectedValue.ToString();

                if (CBNoFrom.Checked && !string.IsNullOrWhiteSpace(numNoFrom.Text))
                    searchModel.FromNum = int.Parse(numNoFrom.Text);

                if (CBNoTo.Checked && !string.IsNullOrWhiteSpace(numNoTo.Text))
                    searchModel.ToNum = int.Parse(numNoTo.Text);

                var sessionBusiness = CreateSessionBusiness();
                var result = await sessionBusiness.GetCasherSessions(pagination, searchModel);

                dgvDetails.AutoGenerateColumns = false;
                dgvDetails.DataSource = result.Data;

                lblState.Text = string.Format(Messages.SessionsCount, result.TotalCounts);
                lblRowCount.Text = result.TotalCounts.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorLoadingData, ex.Message));
            }
        }

        private async void LoadInitialData()
        {
            cmbCasher.DisplayMember = "Name";
            cmbCasher.ValueMember = "Id";
            cmbCasher.DataSource = dropDownBusiness.LoadUsers();

            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);

            await ShowData();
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

        private SessionBusiness CreateSessionBusiness()
        {
            return new SessionBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        private ReportsEmailService CreateReportsEmailService()
        {
            return new ReportsEmailService(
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

    }
}
