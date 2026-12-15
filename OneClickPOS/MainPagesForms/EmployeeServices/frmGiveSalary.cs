using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickBusiness.VM;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices
{
    public partial class frmGiveSalary : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        
        string SalaryId = null;
       
        public frmGiveSalary(string SalaryId)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            txtAbsencePrice.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtLatePrice.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtOvertimePrice.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtabsenceDays.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtLateHoursCount.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtOvertime.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtDis.KeyPress += ImportantFunctions.textBox1_KeyPress;

            txtAbsencePrice.KeyPress += ImportantFunctions.textBox2_Leave;
            txtLatePrice.KeyPress += ImportantFunctions.textBox2_Leave;
            txtOvertimePrice.KeyPress += ImportantFunctions.textBox2_Leave;
            txtabsenceDays.KeyPress += ImportantFunctions.textBox2_Leave;
            txtLateHoursCount.KeyPress += ImportantFunctions.textBox2_Leave;
            txtOvertime.KeyPress += ImportantFunctions.textBox2_Leave;
            txtDis.KeyPress += ImportantFunctions.textBox2_Leave;

            lblStandardvalue.KeyPress += ImportantFunctions.textBox2_Leave;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            cmbMoneySafe.DisplayMember = "Name";
            cmbMoneySafe.ValueMember = "Id";
            cmbMoneySafe.DataSource = dropDownBusiness.LoadMoneySafes();
            cmbMoneySafe.SelectedIndex = -1;

            LoadBranches();

            #endregion

            this.SalaryId = SalaryId;

            MustUseSafe();
        }

        bool IsChanged = false;
        bool PaymentChanged = false;

        private async void frmGiveSalary_Load(object sender, EventArgs e)
        {
            try
            {
                var bus = CreateEmployeesBusiness();

                var data = await bus.GetSalaryFullDetails(SalaryId);

                BindData(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        #region Methods
        
        private void BindData(SalaryDetailsVM data)
        {
            // ================== Basic ==================
            lblEmpName.Text = data.EmployeeName;
            lblSalaryType.Text = data.SalaryType;

            lblStandardvalue.Text = data.StandardValue.ToString("0.00");

            // ================== Counts ==================
            txtCount.Text = data.DaysCount.ToString();
            txtTotalWorkHours.Text = data.TotalWorkHours.ToString("0.00");

            // ================== Time ==================
            txtOver.Text = data.OvertimeHours.ToString("0.00");
            txtOvertime.Text = data.OvertimeHours.ToString("0.00");

            txtLatency.Text = data.LateHours.ToString("0.00");
            txtLateHoursCount.Text = data.LateHours.ToString("0.00");

            txtabsenceDays.Text = data.AbsenceDays.ToString("0.00");

            // ================== Financial ==================
            txtPrizes.Text = data.Prizes.ToString("0.00");
            txtPunishments.Text = data.Punishments.ToString("0.00");

            txtAdvencesTotal.Text = data.Advances.ToString("0.00");

            txtNetSalary.Text = data.NetSalary.ToString("0.00");
            txtRecieved.Text = data.ReceivedSalary.ToString("0.00");

            lblNo.Text = data.No.ToString();
            lblDueDate.Text = data.DueDate?.ToString("yyyy/MM/dd");

            txtAbsencePrice.Text = data.AbsencePrice.ToString("0.00");
            txtLatePrice.Text = data.LatePrice.ToString("0.00");
            txtOvertimePrice.Text = data.OvertimePrice.ToString("0.00");

            txtabsenceResult.Text = data.AbsenceResult.ToString("0.00");
            txtLateResult.Text = data.LateResult.ToString("0.00");
            txtOvertimeResult.Text = data.OvertimeResult.ToString("0.00");

            txtVacations.Text = data.Vacations.ToString();

            txtRealValue.Text = data.RealWorkHours.ToString("0.00");

            // ================== Details Grid ==================
            dgDetails.Rows.Clear();

            foreach (var item in data.Details)
            {
                dgDetails.Rows.Add(
                   item.Id,
                   item.No,
                   item.Date?.ToString("yyyy/MM/dd"),
                   item.AttendTime?.ToString(@"hh\:mm"),
                   item.LeaveTime?.ToString(@"hh\:mm")
                );
            }
        }

        public void print()
        {
            if (Program.Machine.Reciept_Printer_Name != null)
            {
                try
                {
                    System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings();
                    p.PrinterName = Program.Machine.Reciept_Printer_Name;
                    p.Copies = 1;
                    System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings()
                    {
                        PrinterSettings = p

                    };
                }
                catch(Exception ex) { }
            }
            this.Close();
        }

        private void ApplySalaryCalculation()
        {
            var result = EmployeesBusiness.CalculateSalary(CreateSalaryCalculationDto());

            txtabsenceResult.Text = result.AbsenceResult.ToString("0.00");
            txtLateResult.Text = result.LateResult.ToString("0.00");
            txtOvertimeResult.Text = result.OvertimeResult.ToString("0.00");
            txtNetSalary.Text = result.NetSalary.ToString("0.00");
            txtRecieved.Text = result.ReceivedSalary.ToString("0.00");
        }

        private decimal GetDecimal(Control control)
        {
            decimal value;
            return decimal.TryParse(control.Text, out value) ? value : 0;
        }

        private SalaryCalculationDto CreateSalaryCalculationDto()
        {
            return new SalaryCalculationDto
            {
                StandardValue = GetDecimal(lblStandardvalue),
                AbsencePrice = GetDecimal(txtAbsencePrice),
                AbsenceDays = GetDecimal(txtabsenceDays),
                UseAbsentDays = cbUseAbsentDays.Checked,
                LatePrice = GetDecimal(txtLatePrice),
                LateHours = GetDecimal(txtLateHoursCount),
                UseLateDays = cbUseLateDays.Checked,
                OvertimePrice = GetDecimal(txtOvertimePrice),
                OvertimeHours = GetDecimal(txtOvertime),
                UseOverTime = cbUseOverTime.Checked,
                Prizes = GetDecimal(txtPrizes),
                Punishments = GetDecimal(txtPunishments),
                DisAmount = GetDecimal(txtDis)
            };
        }

        private List<AttendanceDTO> GetAttendanceDetailsFromGrid()
        {
            var result = new List<AttendanceDTO>();

            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                if (row.Cells["Date"].Value == null ||
                    row.Cells["timeIn"].Value == null ||
                    row.Cells["TimeOut"].Value == null)
                    continue;

                DateTime date;
                TimeSpan attendTime;
                TimeSpan leaveTime;

                if (!DateTime.TryParse(row.Cells["Date"].Value.ToString(), out date) ||
                    !TimeSpan.TryParse(row.Cells["timeIn"].Value.ToString(), out attendTime) ||
                    !TimeSpan.TryParse(row.Cells["TimeOut"].Value.ToString(), out leaveTime))
                    continue;

                result.Add(new AttendanceDTO
                {
                    Id = row.Cells["Id"].Value?.ToString(),
                    Date = date,
                    AttendTime = attendTime,
                    LeaveTime = leaveTime,
                    IsLeaveInNextDay = leaveTime < attendTime
                });
            }

            return result;
        }

        private void MustUseSafe()
        {
            d.MoneySafes(ref cmbMoneySafe);

            if (cmbMoneySafe.Items.Count > 0)
                cmbMoneySafe.SelectedIndex = 0;

            if (uow.db.tbl_branches.Find(Program.currentBranch.Id, Program.SysK).UseMoneySafeWhileSaleing ?? false)
            {
                if (uow.db.tbl_branches.Find(Program.currentBranch.Id, Program.SysK).MustUseMoneySafeForTrx ?? false)
                {
                    gbSafesType.Visible = true;
                    rdbMainSafe.Checked = true;

                    cbUseMoneySafe.Enabled = false;
                    cbUseMoneySafe.Checked = true;

                    cmbMoneySafe.Enabled = false;

                    if (cmbMoneySafe.Items.Count > 0)
                        cmbMoneySafe.SelectedIndex = 0;

                    cmbMoneySafe.DropDownStyle = ComboBoxStyle.DropDownList;
                    rdbMainSafe_CheckedChanged(null, null);
                }
                else
                {
                    gbSafesType.Hide();
                }
            }
            else
            {
                gbSafesType.Hide();
                cmbMoneySafe.Hide();
                cbUseMoneySafe.Hide();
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
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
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

        #region Texts

        private void txtabsenceDays_TextChanged(object sender, EventArgs e)
        {
            if (txtabsenceDays.Text.Trim() == "")
                txtabsenceDays.Text = "0";

            if (txtAbsencePrice.Text.Trim() == "")
                txtAbsencePrice.Text = "0";

            ApplySalaryCalculation();
        }

        private void txtLateHoursCount_TextChanged(object sender, EventArgs e)
        {
            if (txtLatePrice.Text.Trim() == "")
                txtLatePrice.Text = "0";

            if (txtLateHoursCount.Text.Trim() == "")
                txtLateHoursCount.Text = "0";

            ApplySalaryCalculation();
        }

        private void txtOvertime_TextChanged(object sender, EventArgs e)
        {
            if (txtOvertimePrice.Text.Trim() == "")
                txtOvertimePrice.Text = "0";

            if (txtOvertime.Text.Trim() == "")
                txtOvertime.Text = "0";

            ApplySalaryCalculation();
        }

        private void txtDis_TextChanged(object sender, EventArgs e)
        {
            PaymentChanged = true;
            if (txtDis.Text.Trim() == "")
                txtDis.Text = "0";

            ApplySalaryCalculation();
        }

        #endregion

        #region Buttons

        private void btnStatus_Click(object sender, EventArgs e)
        {
            var dto = new SalaryStatusCalculationDto
            {
                StandardValue = GetDecimal(lblStandardvalue),
                AbsencePrice = GetDecimal(txtAbsencePrice),
                AbsenceDays = GetDecimal(txtabsenceDays),
                UseAbsentDays = cbUseAbsentDays.Checked,
                LatePrice = GetDecimal(txtLatePrice),
                UseLateDays = cbUseLateDays.Checked,
                OvertimePrice = GetDecimal(txtOvertimePrice),
                UseOverTime = cbUseOverTime.Checked,
                Prizes = GetDecimal(txtPrizes),
                Punishments = GetDecimal(txtPunishments),
                DisAmount = GetDecimal(txtDis),
                WorkTimeFrom = dtpTimeFrom.Value.TimeOfDay,
                WorkTimeTo = dtpTimeTo.Value.TimeOfDay,
                Details = GetAttendanceDetailsFromGrid()
            };

            var result = EmployeesBusiness.CalculateSalaryStatus(dto);

            txtCount.Text = result.DaysCount.ToString();
            txtTotalWorkHours.Text = result.TotalWorkHours.ToString("0.00");
            txtRealValue.Text = result.RealWorkHours.ToString("0.00");
            txtLatency.Text = result.LateHours.ToString("0.00");
            txtOver.Text = result.OvertimeHours.ToString("0.00");
            txtOvertime.Text = txtOver.Text;
            txtLateHoursCount.Text = txtLatency.Text;

            txtabsenceResult.Text = result.AbsenceResult.ToString("0.00");
            txtLateResult.Text = result.LateResult.ToString("0.00");
            txtOvertimeResult.Text = result.OvertimeResult.ToString("0.00");
            txtNetSalary.Text = result.NetSalary.ToString("0.00");
            txtRecieved.Text = result.ReceivedSalary.ToString("0.00");
        }

        private void btnIncentiveList_Click(object sender, EventArgs e)
        {
            frmPrizesPunishmentManage f = new frmPrizesPunishmentManage();
            f.Show();
        }

        private void btnAdvanceList_Click(object sender, EventArgs e)
        {
            frmAdvenceManager f = new frmAdvenceManager();
            f.Show();
        }

        private void btnPaymentList_Click(object sender, EventArgs e)
        {
            frmEmpPaymentsManager f = new frmEmpPaymentsManager();
            f.Show();
        }

        private async void btnGiveSalary_Click(object sender, EventArgs e)
        {
            try
            {
                btnGiveSalary.Visible = false;
                btnGiveSalary.Enabled = false;

                var dto = new GiveSalaryDto
                {
                    SalaryId = SalaryId,
                    ReceiveDate = dateTimePicker1.Value,
                    ReceiveValue = decimal.Parse(txtRecieved.Text).removeZeros(),
                    DiscountValue = (decimal.Parse(txtabsenceResult.Text) + decimal.Parse(txtLateResult.Text)).removeZeros(),
                    ExtraValue = decimal.Parse(txtOvertimeResult.Text).removeZeros(),
                    NetSalary = decimal.Parse(txtNetSalary.Text).removeZeros(),
                    DisAmount = string.IsNullOrWhiteSpace(txtDis.Text) ? 0 : decimal.Parse(txtDis.Text).removeZeros(),
                    BranchId = (int)cmbBranches.SelectedValue
                };

                if (cbUseMoneySafe.Checked && cmbMoneySafe.SelectedValue != null)
                {
                    dto.safes = new List<SafesDTO>()
                    {
                        new SafesDTO()
                        {
                            SafeId = cmbMoneySafe.SelectedValue.ToString(),
                        }
                    };
                }
                else
                {
                    dto.safes = new List<SafesDTO>();
                }

                var bus = CreateEmployeesBusiness();
                bool success = await bus.GiveSalaryAsync(dto);

                if (success)
                {
                    XtraMessageBox.Show(Messages.SalaryDeliveredSuccessfully);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.ErrorDuringSalaryDelivery, ex.Message,Environment.NewLine));
            }
            finally
            {
                btnGiveSalary.Visible = true;
                btnGiveSalary.Enabled = true;
            }
        }

        #endregion

        #region Labels

        private void lblStandardvalue_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
            ApplySalaryCalculation();
        }

        #endregion

        #region CheckBoxes

        private void cbUseAbsentDays_CheckedChanged(object sender, EventArgs e)
        {
            ApplySalaryCalculation();
        }

        private void cbUseLateDays_CheckedChanged(object sender, EventArgs e)
        {
            ApplySalaryCalculation();
        }

        private void cbUseOverTime_CheckedChanged(object sender, EventArgs e)
        {
            ApplySalaryCalculation();
        }

        private void cbUseMoneySafe_CheckedChanged(object sender, EventArgs e)
        {
            if (cbUseMoneySafe.Checked == false)
            {
                cmbMoneySafe.SelectedIndex = -1;
            }
            cmbMoneySafe.Enabled = cbUseMoneySafe.Checked;
        }

        #endregion

        #region Events

        private void rdbMainSafe_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMainSafe.Checked)
            {
                cmbMoneySafe.SelectedValue = Program.Machine?.DefaultMainSafeId;
                cmbMoneySafe.Enabled = false;
            }
        }

        private void rdbInstaSafe_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbInstaSafe.Checked)
            {
                cmbMoneySafe.SelectedValue = Program.Machine?.DefaultInstaSafeId;
                cmbMoneySafe.Enabled = false;
            }
        }

        private void rdbVodafoneCashSafe_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbVodafoneCashSafe.Checked)
            {
                cmbMoneySafe.SelectedValue = Program.Machine?.DefaultVodafoneCashSafeId;
                cmbMoneySafe.Enabled = false;
            }
        }

        private void rdbOther_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbOther.Checked)
            {
                cmbMoneySafe.Enabled = true;
                cmbMoneySafe.Focus();
            }
            else
                cmbMoneySafe.Enabled = false;
        }

        #endregion

    }
}
