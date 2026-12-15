using OneClickBusiness.SearchModel;
using OneClickBusiness.ReportMaker;
using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickBusiness.VM;
using System.Threading;
using OneClickPOS.Data;
using System.Drawing;
using System.Linq;
using System.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmDelieversAccount : Form
    {
        #region Fields

        private readonly UnitOfWork _uow;
        private readonly DropDownBusiness _dropDownBusiness;
        private readonly UserBusiness userBusiness;
        private readonly ReportFunctions _reportFunctions;
        private readonly ImportantFunctions _importantFunctions;
        private readonly DeliveryAccountBusiness _deliveryAccountBusiness;

        private string _sessionId;
        private string _deliverId;
        private int? _branchId;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private readonly string _locale;
        private readonly bool _isEgyptian;

        // ✅ منع التحميل المتكرر
        private bool _isLoading;
        private CancellationTokenSource _cts;

        #endregion

        #region Constructor

        public FrmDelieversAccount()
        {
            InitializeComponent();

            _uow = new UnitOfWork(
                Program.CS,
                Program.SysK,
                Program.Machine.Id,
                Program.sync,
                Program.pos,
                Program.CurrentUser.Id,
                Program.currentBranch.Id);

            _dropDownBusiness = new DropDownBusiness(_uow);
            _reportFunctions = new ReportFunctions(_uow);
            _importantFunctions = new ImportantFunctions(_uow);
            _deliveryAccountBusiness = new DeliveryAccountBusiness(_uow);
            userBusiness = new UserBusiness(_uow);

            _locale = Program.currentBranch.Locale;
            _isEgyptian = _locale == "مصري";

            InitializeUI();
            InitializeDates();
            InitializeEvents();

            LoadBranches();
        }

        #endregion

        #region Initialization

        private void InitializeUI()
        {
            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            if (_isEgyptian)
            {
                cbDeliveryman.Text = "اسم الدليفري";
                lblState.Text = "حساب الدليفري";
                this.Text = "حساب الدليفري";
            }
            else
            {
                cbDeliveryman.Text = Messages.DeliveryDriver;
                lblState.Text = Messages.DeliveryDriverAccount;
                this.Text = Messages.DeliveryDriverAccount;
            }

            dgvDetails.Columns["colDeliveryName"].HeaderText = _isEgyptian
                ? "اسم الدليفري"
                : Messages.DeliveryDriverName;

            dgvDetails.CellFormatting += dgvDetails_CellFormatting;
            dgvDetails.AutoGenerateColumns = false;
        }

        private void InitializeDropDowns()
        {
            // Delivery men
            var deliveries = _dropDownBusiness.LoadDeliveryMen()?.ToList();
            if (deliveries != null && deliveries.Any())
            {
                cmbDeliver.DisplayMember = "Name";
                cmbDeliver.ValueMember = "Id";
                cmbDeliver.DataSource = deliveries;
                cmbDeliver.SelectedIndex = 0;
            }
            else
            {
                cmbDeliver.DataSource = null;
                cmbDeliver.SelectedIndex = -1;
            }

            // Sessions
            var sessions = _uow.db.tbl_casher_sessions
                .Where(p =>
                    p.SysK == _uow.SysK &&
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
                    Text = string.Format(Messages.SessionHeaderFormat, x.DateFrom, x.UserName)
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

        private void InitializeDates()
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
        }

        private void InitializeEvents()
        {
            this.Load += FrmDelieversAccount_Load;
            this.FormClosing += FrmDelieversAccount_FormClosing;
            cmbDeliver.SelectedIndexChanged += cmbDeliver_SelectedIndexChanged;
            cmbSessions.SelectedIndexChanged += cmbSessions_SelectedIndexChanged;
            rdbCurrentSession.CheckedChanged += rdbCurrentSession_CheckedChanged;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            btnSearch.Click += btnSearch_Click;
            btnPrint.Click += btnPrint_Click;
            btnCollectSelected.Click += btnCollectSelected_Click;
            btnCollectAll.Click += btnCollectAll_Click;
            btnUndoAllCollections.Click += btnUndoAllCollections_Click;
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

        #region Form Events

        private void FrmDelieversAccount_Load(object sender, EventArgs e)
        {
            _importantFunctions.InsertIntoLog(
                "tbl_SaleBills",
                "سجل حساب الديلفري",
                "فتح",
                "فتح سجل حساب الديلفري",
                null, null, null);

            // تأخير بسيط لضمان اكتمال تهيئة عناصر التحكم
            Task.Delay(200).ContinueWith(t =>
            {
                if (IsHandleCreated && !IsDisposed)
                {
                    BeginInvoke(new Action(async () => await LoadDataAsync()));
                }
            });
        }

        private void FrmDelieversAccount_FormClosing(object sender, FormClosingEventArgs e)
        {
            CancelLoading();
        }

        #endregion

        #region Data Loading

        private async Task LoadDataAsync()
        {
            if (_isLoading)
            {
                CancelLoading();
                await Task.Delay(50);
            }

            if (_isLoading)
                return;

            CancellationToken token = CancellationToken.None;

            try
            {
                _isLoading = true;
                _cts = new CancellationTokenSource();
                token = _cts.Token;

                if (!ValidateSelection())
                    return;

                SetFilterParameters();

                var dto = new PaginationDTO { Page = 1, PageSize = 10000000 };

                var sm = new DeliveryAccountsSM
                {
                    DeliveryId = _deliverId,
                    SessionId = _sessionId,
                    FromDate = _startDate,
                    ToDate = _endDate,
                    BranchId = _branchId
                };

                if (_deliveryAccountBusiness == null)
                    return;

                var result = await _deliveryAccountBusiness.GetDeliveryAccountsAsync(dto, sm);

                if (token.IsCancellationRequested)
                    return;

                if (result != null)
                {
                    BindDataToGrid(result.Data);
                    BindSummary(result.Summary);
                }
            }
            catch (OperationCanceledException)
            {
                // تم الإلغاء بشكل طبيعي
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                {
                    MessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void CancelLoading()
        {
            try
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = null;
            }
            catch { }
        }

        private bool ValidateSelection()
        {
            if (cmbDeliver.SelectedIndex == -1 || cmbDeliver.SelectedValue == null)
                return false;

            if (tabControl1.SelectedTab == tabPage1)
            {
                if (rdbSelectSession.Checked && (cmbSessions.SelectedIndex == -1 || cmbSessions.SelectedValue == null))
                    return false;

                if (rdbCurrentSession.Checked && Program.Session_Id == null)
                {
                    rdbSelectSession.Checked = true;
                    return false;
                }
            }

            return true;
        }

        private void SetFilterParameters()
        {
            _deliverId = cmbDeliver.SelectedValue?.ToString();
            _branchId = GetSelectedBranchId();
            _sessionId = null;
            _startDate = null;
            _endDate = null;

            if (tabControl1.SelectedTab == tabPage1)
            {
                chFromDate.Checked = false;
                chToDate.Checked = false;

                _sessionId = rdbCurrentSession.Checked
                    ? Program.Session_Id
                    : cmbSessions.SelectedValue?.ToString();
            }
            else
            {
                _startDate = chFromDate.Checked ? dtpFrom.Value : (DateTime?)null;
                _endDate = chToDate.Checked ? dtpTo.Value : (DateTime?)null;
            }
        }

        private void BindDataToGrid(object data)
        {
            dgvDetails.DataSource = data;
        }

        private void BindSummary(DeliveryAccountsSummaryVM summary)
        {
            if (summary == null) return;

            txtBillTotals.Text = summary.BillTotals;
            txttotalwithoutdelivery.Text = summary.TotalWithoutDelivery;
            txtCollected.Text = summary.Collected;
            txtUnCollected.Text = summary.UnCollected;
            txtDeliveryTotals.Text = summary.DeliveryTotals;
            txtRowCount.Text = summary.RowCount;
        }

        #endregion

        #region Button Events

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            CancelLoading();
            await Task.Delay(50);
            await LoadDataAsync();
        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (!ValidateGridHasData())
                return;

            SetFilterParameters();

            var sm = new DateSM
            {
                FromDate = chFromDate.Checked ? dtpFrom.Value : (DateTime?)null,
                ToDate = chToDate.Checked ? dtpTo.Value : (DateTime?)null
            };

            if (tabControl1.SelectedTab != tabPage1 && sm.FromDate == null && sm.ToDate == null)
            {
                ShowWarning(Messages.SelectStartOrEndDate);
                return;
            }

            string printSessionId = tabControl1.SelectedTab == tabPage1 ? _sessionId : null;

            try
            {
                var langIndex = POSLanguageHelper.IsEnglish ? 1 : 0;
                var data = await _reportFunctions.DeliveryAccountReport(_deliverId, sm, printSessionId, langIndex);

                if (data != null)
                {
                    string printerName = GetReceiptPrinterName();
                    OneClickPOS.FrmReports.PrepareReport.PrintAutomatic(
                        data.Query,
                        printerName,
                        data.ReportName,
                        data.ReportTitle,
                        data.Pairs,
                        null);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private async void btnCollectSelected_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            try
            {
                if (!ValidateRowSelection())
                    return;

                if (!ValidateNotCollected())
                    return;

                if (!ValidateSessionForCollection())
                    return;

                string billId = dgvDetails.CurrentRow.Cells[0].Value.ToString();
                bool takeCost = chDeliveryTakeCost.Checked;

                bool success = await _deliveryAccountBusiness.CollectSelectedBill(billId, takeCost);

                if (success)
                {
                    ShowInfo(Messages.CollectedSuccessfully);

                    if (ConfirmPrint(Messages.ConfirmPrintReport))
                    {
                        ReportMaker.ReportFunctions.PrintBillCollecting(billId);
                    }

                    await LoadDataAsync();
                }
                else
                {
                    ShowWarning(Messages.NotCollectedYet);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private async void btnCollectAll_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            try
            {
                if (string.IsNullOrEmpty(_deliverId))
                {
                    ShowWarning(Messages.SelectDeliveryDriverFirst);
                    return;
                }

                if (!ValidateSessionForCollection())
                    return;

                bool takeCost = chDeliveryTakeCost.Checked;
                bool success = await _deliveryAccountBusiness.CollectAllBills(_deliverId, takeCost);

                if (success)
                {
                    ShowInfo(Messages.AllCollectedSuccessfully);
                    await LoadDataAsync();
                }
                else
                {
                    ShowWarning(Messages.ErrorDuringCollection);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private async void btnUndoAllCollections_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            try
            {
                if (!ValidateRowSelection())
                    return;

                string billId = dgvDetails.CurrentRow.Cells[0].Value.ToString();
                bool success = await _deliveryAccountBusiness.CancelBillsCollection(billId);

                if (success)
                {
                    ShowInfo(Messages.CollectionCancelledSuccessfully);
                    await LoadDataAsync();
                }
                else
                {
                    ShowWarning(Messages.ErrorDuringCancellation);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        #endregion

        #region Dropdown & Branch Methods

        private void ConditionDropDownAndCheckBox()
        {
            if (CBBranch.Checked && cmbBranch.SelectedValue != null)
            {
                LoadDeliveriesForSelectedBranch();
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
                cmbBranch.DataSource = _uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();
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

        private void LoadSessionsForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var sessions = _uow.db.tbl_casher_sessions
                        .Where(p =>
                            p.Branch_Id == branchId &&
                            p.SysK == _uow.SysK &&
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
                DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ أثناء تحميل الورديات: " + ex.Message);
            }
        }

        private void LoadDeliveriesForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var deliveries = _dropDownBusiness.LoadDeliveryMen(false, branchId)?.ToList();

                    if (deliveries != null && deliveries.Any())
                    {
                        cmbDeliver.DisplayMember = "Name";
                        cmbDeliver.ValueMember = "Id";
                        cmbDeliver.DataSource = deliveries;
                        cmbDeliver.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbDeliver.DataSource = null;
                        cmbDeliver.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbDeliver.DataSource = null;
                    cmbDeliver.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingDeliveryDrivers, ex.Message));
            }
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void CBBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private async void cmbDeliver_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;
            if (!cbDeliveryman.Checked || cmbDeliver.SelectedIndex == -1 || cmbDeliver.SelectedValue == null) return;

            CancelLoading();
            await Task.Delay(100);
            await LoadDataAsync();
        }

        private async void cmbSessions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;
            if (cmbSessions.SelectedIndex == -1 || cmbSessions.SelectedValue == null) return;

            CancelLoading();
            await Task.Delay(100);
            await LoadDataAsync();
        }

        #endregion

        #region Other Control Events

        private async void rdbCurrentSession_CheckedChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;

            CancelLoading();
            await Task.Delay(100);
            await LoadDataAsync();
        }

        private async void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;

            CancelLoading();
            await Task.Delay(100);
            await LoadDataAsync();
        }

        #endregion

        #region DataGridView Events

        private void dgvDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDetails.Columns[e.ColumnIndex].Name != "Status")
                return;

            var dto = dgvDetails.Rows[e.RowIndex].DataBoundItem as DeliveryAccountsVM;
            if (dto == null)
                return;

            bool isCollected = dto.CollectedFromDeliver == true;

            e.Value = isCollected ? Messages.StatusCollected : Messages.StatusNotCollected;


            dgvDetails.Rows[e.RowIndex].Cells["Status"].Style.BackColor =
                isCollected ? Color.LightGreen : Color.LightCoral;
        }

        #endregion

        #region Message Helpers

        private string GetReceiptPrinterName()
        {
            try
            {
                var dt = ImportantFunctions.GetDataTable(
                    $"SELECT TOP 1 Reciept_Printer_Name FROM tbl_cashier_machines WHERE Id={Program.Machine.Id} AND SysK='{_uow.SysK}'");

                return dt.Rows.Count > 0 ? dt.Rows[0][0].ToString() : string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private bool ValidateGridHasData()
        {
            if (dgvDetails.Rows.Count == 0)
            {
                ShowWarning(Messages.NoDataToPrint);
                return false;
            }
            return true;
        }

        private bool ValidateRowSelection()
        {
            if (dgvDetails.CurrentRow == null)
            {
                ShowWarning(Messages.SelectRowFirst);
                return false;
            }
            return true;
        }

        private bool ValidateNotCollected()
        {
            var dto = dgvDetails.CurrentRow?.DataBoundItem as DeliveryAccountsVM;

            if (dto?.CollectedFromDeliver == true)
            {
                ShowWarning(Messages.AlreadyCollected);
                return false;
            }

            return true;
        }

        private bool ValidateSessionForCollection()
        {
            if (chDeliveryTakeCost.Checked && Program.Session_Id == null)
            {
                ShowWarning(Messages.NoOpenShift);
                return false;
            }
            return true;
        }

        private void ShowInfo(string message)
        {
            DevExpress.XtraEditors.XtraMessageBox.Show(
                message, "",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowWarning(string message)
        {
            DevExpress.XtraEditors.XtraMessageBox.Show(
                message, Messages.Attention,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void ShowError(string message)
        {
            DevExpress.XtraEditors.XtraMessageBox.Show(
                message, Messages.Error,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private bool ConfirmPrint(string message)
        {
            return DevExpress.XtraEditors.XtraMessageBox.Show(
                message, "",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        #endregion
    }
}