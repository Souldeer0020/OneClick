using OneClickBusiness.Business;
using OneClickData.Extentions;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Drawing;
using OneClickData;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices 
{
    public partial class frmPrizePunishmentData : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        Functions f;
        private string _type;

        public frmPrizePunishmentData(string id = null, string type = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            panel3.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            txtValue.KeyPress += ImportantFunctions.textBox1_KeyPress;

            #region Load DropDowns

            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();

            LoadBranches();

            #endregion

            _type = type;

            if (id != null)
            {
                lblId.Text = id.ToString();
            }

            if (lblId.Text != "" && type != null)
            {
                if (type.Contains(Messages.EditKeyword))
                {
                    lblState.Text = Messages.EditIncentivePenaltyData;
                    GetData();
                }
            }
            else
            {
                lblState.Text = Messages.AddNewIncentivePenalty;

                if (uow.db.tbl_prizes_punishments.Count() > 0)
                {
                    numNo.Value = uow.db.tbl_prizes_punishments.Max(p => p.No).Value + 1;
                }
            }
        }

        #region Methods

        private async void GetMaxNo()
        {
            var bus = CreateEmployeesBusiness();

            numNo.Value = await bus.GetEmployeePrizePunishmentNoAsync();
        }

        private async void GetData()
        {
            var bus = CreateEmployeesBusiness();

            var data = await bus.GetEmployeePrizePunishmentByIdAsync(lblId.Text);

            if (data == null)
                return;

            cmbBranches.SelectedValue = data.BranchId;
            cmbEmployees.SelectedValue = data.EmployeeId;
            txtValue.Text = data.Value?.removeZeros().ToString();
            txtNotes.Text = data.Notes;
            dtpDate.Value = data.Date ?? DateTime.Now;
            txtReason.Text = data.Reason;

            rdbIncentives.Checked = data.Type == "حافز";
            rdbPenalties.Checked = data.Type == "جزاء";

            numNo.Value = data.No ?? 0;
        }

        private void Reset()
        {
            ImportantFunctions.emptyTextBoxes(panel1);

            GetMaxNo();

            txtValue.Text = "0";
            txtReason.Text = "";
            txtNotes.Text = "";
            txtValue.Focus();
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

                //LoadEmployeesForSelectedBranch();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private void LoadEmployeesForSelectedBranch()
        {
            try
            {
                if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
                {
                    var employeesList = dropDownBusiness.LoadEmployessAsync(branchId);

                    if (employeesList != null && employeesList.Any())
                    {
                        cmbEmployees.DisplayMember = "Name";
                        cmbEmployees.ValueMember = "Id";
                        cmbEmployees.DataSource = employeesList;
                        cmbEmployees.SelectedIndex = -1;
                    }
                    else
                    {
                        cmbEmployees.DataSource = null;
                        cmbEmployees.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbEmployees.DataSource = null;
                    cmbEmployees.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingEmployees, ex.Message));
            }
        }

        private EmployeesBusiness CreateEmployeesBusiness()
        {
            return new EmployeesBusiness(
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

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtValue.Text) || decimal.Parse(txtValue.Text) <= 0)
                {
                    XtraMessageBox.Show(Messages.SpecifyIncentiveOrPenaltyValue, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (rdbIncentives.Checked != true && rdbPenalties.Checked != true)
                {
                    XtraMessageBox.Show(Messages.SpecifyIncentiveOrPenaltyType, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new PrizePunishmentDto
                {
                    Id = lblId.Text,
                    EmployeeId = cmbEmployees.SelectedValue.ToString(),
                    Value = decimal.Parse(txtValue.Text).removeZeros(),
                    Notes = txtNotes.Text,
                    Date = dtpDate.Value,
                    Reason = txtReason.Text,
                    IsPrize = rdbIncentives.Checked,
                    BranchId = (int)cmbBranches.SelectedValue
                };

                bool isEdit = lblState.Text.Contains(Messages.EditKeyword);
                var bus = CreateEmployeesBusiness();
                bool success = await bus.AddEditPrizePunishmentAsync(dto, isEdit);

                if (success)
                {
                    XtraMessageBox.Show(isEdit ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    if (!isEdit)
                        Reset();
                    else
                        this.Close();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.ErrorSavingDataWithNewline, ex.Message));
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var f = new frmAllEmployees();
            f.ShowDialog();

            if (f.selectedId != null)
            {
                cmbEmployees.SelectedValue = f.selectedId;
            }
            f.Dispose();
        }

        #endregion

        #region Events

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            //LoadEmployeesForSelectedBranch();
        }

        private void rdbIncentives_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbIncentives.Checked)
            {
                if (!string.IsNullOrEmpty(_type) && _type.Contains(Messages.EditKeyword))
                    lblState.Text = Messages.EditIncentiveData;
                else
                    lblState.Text = Messages.AddIncentiveData;

                panel3.BackColor = Color.SeaGreen;
            }
        }

        private void rdbPenalties_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPenalties.Checked)
            {
                if (!string.IsNullOrEmpty(_type) && _type.Contains(Messages.EditKeyword))
                    lblState.Text = Messages.EditPenaltyData;
                else
                    lblState.Text = Messages.AddPenaltyData;

                panel3.BackColor = Color.Brown;
            }
        }

        #endregion
        
    }
}
