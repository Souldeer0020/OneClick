using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Drawing;
using System.Data;
using System.Linq;
using System;
using System.Collections.Generic;
using OneClickData;
using OneClickBusiness.Resources;

namespace OneClickPOS.Safes
{
    public partial class frmSafeTransacions : Form
    {
        #region Fields

        private readonly UnitOfWork _uow;
        private readonly DropDownBusiness _dropDownBusiness;
        private readonly ImportantFunctions _importantFunctions;

        private string _currentTrxId;
        private bool _isLoading;

        private const string CONSTRAINT_IN = "1";
        private const string CONSTRAINT_OUT = "2";
        private const string CONSTRAINT_EXPENSE = "5";
        private const string CONSTRAINT_TRANSFER = "7";
        private const string CONSTRAINT_IN_ALT = "6";

        #endregion

        #region Constructor

        public frmSafeTransacions()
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
            _importantFunctions = new ImportantFunctions(_uow);

            if (!_uow.db.tbl_MoneySafes.Any())
                return;

            InitializeUI();
            InitializeDropDowns();
            InitializeEvents();
        }

        // ✅ Business بـ DbContext منفصل
        private MoneySafeTransacionsBusiness CreateBusiness()
        {
            return new MoneySafeTransacionsBusiness(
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

        #region Initialization

        private void InitializeUI()
        {
            panel1.BackColor = ImportantFunctions.color;
            label1.ForeColor = ImportantFunctions.foreColor;

            txtMoneyIn.Visible = false;
            txtMoneyOut.Visible = false;
            label5.Visible = false;
            label9.Visible = false;

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
        }

        private void InitializeDropDowns()
        {
            BindSafeComboBox(cmbMainSafe);
            BindSafeComboBox(cmbSecondrySafe);
            BindSafeComboBox(cmbSafeName);

            var machines = _uow.db.tbl_cashier_machines
                .Where(p => p.IsDeleted != true)
                .Select(x => new { x.Id, x.Name })
                .ToList();

            cmbMAchineName.DisplayMember = "Name";
            cmbMAchineName.ValueMember = "Id";
            cmbMAchineName.DataSource = machines;

            if (machines.Any())
            {
                var currentMachine = machines.FirstOrDefault(m => m.Id == Program.Machine.Id);
                if (currentMachine != null)
                    cmbMAchineName.SelectedValue = currentMachine.Id;
            }

            BindConstraintComboBox(cmbConstraint, true);
            BindConstraintComboBox(cmbTrxType, false);
        }

        private void BindSafeComboBox(ComboBox combo)
        {
            var safes = _dropDownBusiness.LoadMoneySafes();
            combo.DisplayMember = "Name";
            combo.ValueMember = "Id";
            combo.DataSource = safes;
        }

        private void BindConstraintComboBox(ComboBox combo, bool includeTransfer)
        {
            var constraints = _dropDownBusiness.LoadMoneySafeConstraints(includeTransfer);
            combo.DisplayMember = "Name";
            combo.ValueMember = "Id";
            combo.DataSource = constraints;
            combo.SelectedIndex = -1;
        }

        private void InitializeEvents()
        {
            this.Load += frmSafeTransacions_Load;
            
            cmbConstraint.SelectedIndexChanged += cmbConstraint_SelectedIndexChanged;
            cmbMAchineName.SelectedIndexChanged += cmbMAchineName_SelectedIndexChanged;
            
            txtMoneyIn.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtMoneyOut.KeyPress += ImportantFunctions.textBox1_KeyPress;
        }

        #endregion

        #region Form Events

        private void frmSafeTransacions_Load(object sender, EventArgs e)
        {
            if (!_uow.db.tbl_MoneySafes.Any())
            {
                this.Close();
                return;
            }

            ResetForm();
            _ = LoadDataAsync();

            try
            {
                var logFunctions = new Functions(Program.CS);
                logFunctions.InsertIntoLog(
                    "tbl_MoneySafeTrxs",
                    "سجل عمليات علي الخزائن",
                    "عرض",
                    "عرض سجل عمليات علي الخزائن",
                    null, null, null, _uow.UserId, Program.Session_Id, Program.SysK);
            }
            catch { }
        }

        #endregion

        #region Button Events

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (!CheckPermission(sender))
                return;

            ResetForm();
        }

        private bool _isProcessing = false;

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // ✅ منع النقر المتكرر
            if (_isProcessing)
                return;

            _isProcessing = true;
            btnSave.Enabled = false;

            Application.DoEvents();

            try
            {
                if (!ValidateMoneyInput(out decimal money))
                    return;

                if (money <= 0)
                {
                    ShowError(Messages.AmountMustBeGreaterThanZero);
                    if (txtMoneyIn.Visible) txtMoneyIn.Focus();
                    else if (txtMoneyOut.Visible) txtMoneyOut.Focus();
                    return;
                }

                var dto = new MoneySafesTrxsDto
                {
                    SafeId = cmbMainSafe.SelectedValue?.ToString(),
                    SecondarySafeId = cmbSecondrySafe.SelectedValue?.ToString(),
                    BoxId = Convert.ToInt32(cmbMAchineName.SelectedValue),
                    BoxSessionId = cmbSession.SelectedValue?.ToString(),
                    Date = dtpDate.Value,
                    Money = money,
                    MoneySafeOperationId = cmbConstraint.SelectedValue?.ToString(),
                    Notes = txtNotes.Text
                };

                var business = CreateBusiness();
                bool result = await business.AddEditMoneySafesTrxsAsync(_currentTrxId, dto);

                if (result)
                {
                    ShowInfo(_currentTrxId == null ? Messages.AddedSuccessfully : Messages.UpdatedSuccessfully);
                    ResetForm();
                    await LoadDataAsync();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            finally
            {
                _isProcessing = false;
                btnSave.Enabled = true;
            }
        }
        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (!CheckPermission(sender))
                return;

            if (!ValidateRowSelected())
                return;

            string id = GetSelectedRowId();
            if (string.IsNullOrEmpty(id))
                return;

            try
            {
                // ✅ بدون using
                var business = CreateBusiness();
                bool canEdit = await business.CanEditTransactionAsync(id);
                if (!canEdit)
                {
                    ShowWarning(Messages.CannotEditLinkedTransactionShort);
                    return;
                }

                var safe = await Task.Run(() => business.GetByID(id));

                if (safe == null)
                {
                    ShowWarning(Messages.RecordNotFound);
                    return;
                }

                PopulateFormForEdit(safe);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!CheckPermission(sender))
                return;

            if (!ValidateRowSelected())
                return;

            string id = GetSelectedRowId();
            if (string.IsNullOrEmpty(id))
                return;

            try
            {
                // ✅ بدون using
                var business = CreateBusiness();
                bool canDelete = await business.CanModifyTransactionAsync(id);
                if (!canDelete)
                {
                    ShowWarning(Messages.CannotDeleteLinkedTransactionShort);
                    return;
                }

                if (!ConfirmAction(Messages.ConfirmDeleteTransaction))
                    return;

                bool result = await business.DeleteMoneySafeTransactionAsync(id);

                if (result)
                {
                    ShowInfo(Messages.DeletedSuccessfully);
                    ResetForm();
                    await LoadDataAsync();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private async Task LoadDataAsync()
        {
            if (_isLoading)
                return;

            try
            {
                _isLoading = true;

                var pagingDto = new PaginationDTO
                {
                    Page = 1,
                    PageSize = 10000000,
                    Search = txtSearch.Text.Trim()
                };

                var searchModel = new MoneySafeTRansactionSM
                {
                    SafeId = cbSafeName.Checked ? cmbSafeName.SelectedValue?.ToString() : null,
                    OperationId = cbTrxType.Checked ? cmbTrxType.SelectedValue?.ToString() : null,
                    FromDate = cbFromDate.Checked ? dtpfrom.Value : (DateTime?)null,
                    ToDate = cbToDate.Checked ? dtpto.Value : (DateTime?)null
                };

                // ✅ بدون using
                var business = CreateBusiness();
                var result = await business.GetAllAsync(pagingDto, searchModel);
                dataGridView1.DataSource = result.Data;
                HideIdColumn();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            finally
            {
                _isLoading = false;
            }
        }


        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        #endregion

        #region Dropdown Events

        private void cmbConstraint_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cmbConstraint.SelectedValue == null)
            {
                ResetMoneyFields();
                return;
            }

            string constraintId = cmbConstraint.SelectedValue.ToString();
            UpdateMoneyFieldsVisibility(constraintId);
        }

        private void cmbMAchineName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cmbMAchineName.SelectedValue == null)
                return;

            if (!int.TryParse(cmbMAchineName.SelectedValue.ToString(), out int machineId))
                return;

            LoadSessionsForMachine(machineId);
        }

        #endregion

        #region Text Events

        private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                await LoadDataAsync();
            }
        }

        #endregion

        #region Data Loading

      

        private void ResetForm()
        {
            txtNo.Text = GetNextNoSync().ToString();
            txtMoneyIn.Text = "0";
            txtMoneyOut.Text = "0";
            txtNotes.Text = string.Empty;
            _currentTrxId = null;
            btnEdit.Enabled = true;
            ResetMoneyFields();
            cmbConstraint_SelectedIndexChanged(null, null);
        }

        private int GetNextNoSync()
        {
            try
            {
                using (var db = new OneClickData.Models.Entities(Program.CS))
                {
                    var max = db.tbl_MoneySafeTrxs
                        .Where(x => x.SysK == Program.SysK)
                        .Max(x => (int?)x.No);
                    return (max ?? 0) + 1;
                }
            }
            catch
            {
                return 1;
            }
        }

        private void LoadSessionsForMachine(int machineId)
        {
            try
            {
                var data = _uow.db.tbl_casher_sessions
                    .Where(p => p.CacherMachineId == machineId)
                    .OrderByDescending(p => p.No)
                    .Select(x => new
                    {
                        x.Id,
                        x.No,
                        x.DateFrom,
                        UserName = x.tbl_users != null ? x.tbl_users.user_name : ""
                    })
                    .AsEnumerable()
                    .Select(x => new
                    {
                        x.Id,
                        Name = string.Format(Messages.SessionHeaderFormatSimple, x.No, x.UserName, x.DateFrom?.ToShortDateString())
            })
                    .ToList();

                cmbSession.DataSource = null;
                cmbSession.DisplayMember = "Name";
                cmbSession.ValueMember = "Id";
                cmbSession.DataSource = data;

                if (data.Any())
                    cmbSession.SelectedIndex = 0;
                else
                {
                    cmbSession.SelectedIndex = -1;
                    cmbSession.Text = string.Empty;
                }
            }
            catch
            {
                // Silent fail
            }
        }

        #endregion

        #region Form Population

        private void PopulateFormForEdit(dynamic safe)
        {
            _currentTrxId = safe.Id?.ToString();
            txtNo.Text = safe.No?.ToString();
            dtpDate.Value = DateTime.Parse($"{safe.Date} {safe.Time}");
            cmbMAchineName.Text = safe.MachineName;
            cmbConstraint.SelectedValue = safe.ConstraintId;
            cmbMainSafe.Text = safe.SafeName;
            txtMoneyIn.Text = safe.MoneyIn?.ToString("G29") ?? "0";
            txtMoneyOut.Text = safe.MoneyOut?.ToString("G29") ?? "0";
            txtNotes.Text = safe.Notes;
            btnEdit.Enabled = false;
        }

        #endregion

        #region UI Helpers

        private void UpdateMoneyFieldsVisibility(string constraintId)
        {
            bool showIn = constraintId == CONSTRAINT_IN || constraintId == CONSTRAINT_IN_ALT;
            bool showOut = constraintId == CONSTRAINT_OUT ||
                           constraintId == CONSTRAINT_EXPENSE ||
                           constraintId == CONSTRAINT_TRANSFER;
            bool showSecondary = constraintId == CONSTRAINT_TRANSFER;

            label5.Visible = showIn;
            txtMoneyIn.Visible = showIn;
            label9.Visible = showOut;
            txtMoneyOut.Visible = showOut;
            label10.Visible = showSecondary;
            cmbSecondrySafe.Visible = showSecondary;

            if (!showIn) txtMoneyIn.Text = "0";
            if (!showOut) txtMoneyOut.Text = "0";
        }

        private void ResetMoneyFields()
        {
            label5.Visible = true;
            txtMoneyIn.Visible = true;
            label9.Visible = false;
            txtMoneyOut.Visible = false;
            txtMoneyIn.Text = "0";
            txtMoneyOut.Text = "0";
            label10.Visible = false;
            cmbSecondrySafe.Visible = false;

           
        }

        private void HideIdColumn()
        {
            if (dataGridView1.Columns.Contains("Id"))
                dataGridView1.Columns["Id"].Visible = false;
        }

        #endregion

        #region Validation

        private bool ValidateMoneyInput(out decimal money)
        {
            money = 0;
            TextBox activeMoneyBox = txtMoneyIn.Visible ? txtMoneyIn : txtMoneyOut;

            if (!decimal.TryParse(activeMoneyBox.Text.Trim(), out money))
            {
                ShowWarning(Messages.CheckEnteredValue);
                activeMoneyBox.Focus();
                return false;
            }

            return true;
        }

        private bool ValidateRowSelected()
        {
            if (dataGridView1.CurrentRow == null)
            {
                ShowWarning(Messages.SelectRowFirst);
                return false;
            }
            return true;
        }

        private string GetSelectedRowId()
        {
            return dataGridView1.CurrentRow?.Cells[Id.Name].Value?.ToString();
        }
        
        #endregion

        #region Message Helpers

        private bool CheckPermission(object sender)
        {
            return ImportantFunctions.CheckPermission(sender);
        }

        private void ShowInfo(string message)
        {
            DevExpress.XtraEditors.XtraMessageBox.Show(message, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowWarning(string message)
        {
            DevExpress.XtraEditors.XtraMessageBox.Show(message, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(string message)
        {
            DevExpress.XtraEditors.XtraMessageBox.Show(message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private bool ConfirmAction(string message)
        {
            return DevExpress.XtraEditors.XtraMessageBox.Show(message, Messages.Confirm, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        #endregion

        private void groupBox1_Enter(object sender, EventArgs e) { }
    }
}