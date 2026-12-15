using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using OneClickPOS.ReportMaker;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Customrs
{
    public partial class frmAddCustomersPayment : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        decimal Depits = 0;
        bool Edit = false;

        public frmAddCustomersPayment(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            cmbClientName.DisplayMember = "Name";
            cmbClientName.ValueMember = "Id";
            cmbClientName.DataSource = dropDownBusiness.LoadAllClients();

            cmbMoneySafe.DisplayMember = "Name";
            cmbMoneySafe.ValueMember = "Id";
            cmbMoneySafe.DataSource = dropDownBusiness.LoadMoneySafes();
            cmbMoneySafe.SelectedIndex = -1;

            #endregion

            txtTotalDebits.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtRecievedFrom.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtPaidTo.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtDiscPer.KeyPress += ImportantFunctions.textBox1_KeyPress;

            txtTotalDebits.Leave += ImportantFunctions.textBox2_Leave;
            txtRecievedFrom.Leave += ImportantFunctions.textBox2_Leave;
            txtPaidTo.Leave += ImportantFunctions.textBox2_Leave;
            txtDiscPer.Leave += ImportantFunctions.textBox2_Leave;

            Edit = !string.IsNullOrEmpty(id);
       
            if (Edit)
            {
                lblId.Text = id;
                lblState.Text = Messages.EditClientPayment;
                cmbClientName.Enabled = false;

                GetData();
            }
            else
            {
                lblState.Text = Messages.AddClientPayment;

                LoadNextPaymentNo();
            }

            txtRecievedFrom.Focus();
            this.Size = new System.Drawing.Size(549, 662);
            MustUseSafe();
        }
       
        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                decimal rawRecieved = string.IsNullOrWhiteSpace(txtRecievedFrom.Text)
                    ? 0
                    : decimal.Parse(txtRecievedFrom.Text).removeZeros();

                decimal rawPaidTo = string.IsNullOrWhiteSpace(txtPaidTo.Text)
                    ? 0
                    : decimal.Parse(txtPaidTo.Text).removeZeros();

                if (rawRecieved == 0 && rawPaidTo == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.AmountMustBeGreaterThanZero,
                        Messages.Warning,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                var dto = new ClientPaymentDTO
                {
                    Id = string.IsNullOrEmpty(lblId.Text) ? null : lblId.Text,
                    Date = dtpDate.Value,
                    ClientId = cmbClientName.SelectedValue?.ToString(),
                    RecievedFrom = string.IsNullOrWhiteSpace(txtReceviedAfterDis.Text) ? 0 : decimal.Parse(txtReceviedAfterDis.Text).removeZeros(),
                    PaidTo = string.IsNullOrWhiteSpace(txtPaidTo.Text) ? 0 : decimal.Parse(txtPaidTo.Text).removeZeros(),
                    Notes = txtNotes.Text,
                    SessionId = (string)Program.Session_Id,
                    DiscountValue = string.IsNullOrWhiteSpace(txtDisValue.Text) ? 0 : decimal.Parse(txtDisValue.Text).removeZeros(),
                    CreatedUserId = Program.Casher_Id,
                    BranchId = Program.currentBranch.Id
                };

                if (cbUseMoneySafe.Checked && cmbMoneySafe.SelectedValue != null && (dto.RecievedFrom > 0 || dto.PaidTo > 0))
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

                bool isEdit = this.Edit;

                var clientsBusiness = CreateClientsBusiness();

                string paymentId = await clientsBusiness.AddEditClientPaymentAsync(dto, isEdit);

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    isEdit ? Messages.UpdatedSuccessfully : Messages.AddedSuccessfully,
                    Messages.Save,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                if (!isEdit && DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmPrintPaymentReceipt, Messages.Print, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    PrintBoon(paymentId);
                }

                if (isEdit)
                {
                    this.Close();
                }
                else
                {
                    Reset();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var f = new frmAllClients(true);
            f.ShowDialog();

            if (f.selectedId != null)
            {
                cmbClientName.SelectedValue = f.selectedId;
            }
            f.Dispose();
        }

        #endregion

        #region Methods

        private void Reset()
        {
            Edit = false;
            LoadNextPaymentNo();
            txtNotes.Text = "";
            d.zeroTextBoxes(panel2);
            dtpDate.Value = DateTime.Now;
        }

        private async void GetData()
        {
            try
            {
                Edit = true;
                string id = lblId.Text;

                var clientsBusiness = CreateClientsBusiness();

                var payment = clientsBusiness.GetClientPaymentById(id);

                numericUpDown1.Value = payment.No;
                cmbClientName.SelectedValue = payment.ClientId;

                decimal recievedFromAfterDisc = payment.RecievedFrom.removeZeros();
                decimal paidTo = payment.PaidTo.removeZeros();
                decimal discountValue = payment.DiscountValue.removeZeros();

                decimal totalReceivedOld = recievedFromAfterDisc + discountValue;

                Depits = (await clientsBusiness.GetCustomerDepits(payment.ClientId)).removeZeros();
                Depits = Depits + totalReceivedOld - paidTo;

                txtPaidTo.Text = paidTo.ToString("G29");
                txtDisValue.Text = discountValue.ToString("G29");
                txtRecievedFrom.Text = totalReceivedOld.ToString("G29");
                txtReceviedAfterDis.Text = recievedFromAfterDisc.ToString("G29");
                txtNotes.Text = payment.Notes;

                if (discountValue > 0 && totalReceivedOld > 0)
                {
                    txtDiscPer.Text = (discountValue / totalReceivedOld * 100).ToString("G29");
                }
                else
                {
                    txtDiscPer.Text = "0";
                }

                decimal currentTotalDebits = Depits - totalReceivedOld + paidTo;
                txtTotalDebits.Text = currentTotalDebits.removeZeros().ToString();

                dtpDate.Value = payment.Date;

                var safe = payment.safes?.FirstOrDefault();
                if (safe != null)
                {
                    cbUseMoneySafe.Checked = true;
                    cmbMoneySafe.Enabled = true;
                    cmbMoneySafe.SelectedValue = safe.SafeId;

                    if (Program.currentBranch.MustUseMoneySafeForTrx == true)
                    {
                        if (safe.SafeId == Program.Machine?.DefaultMainSafeId)
                        {
                            rdbMainSafe.Checked = true;
                            cmbMoneySafe.Enabled = false;
                        }
                        else if (safe.SafeId == Program.Machine?.DefaultInstaSafeId)
                        {
                            rdbInstaSafe.Checked = true;
                            cmbMoneySafe.Enabled = false;
                        }
                        else if (safe.SafeId == Program.Machine?.DefaultVodafoneCashSafeId)
                        {
                            rdbVodafoneCashSafe.Checked = true;
                            cmbMoneySafe.Enabled = false;
                        }
                        else
                        {
                            rdbOther.Checked = true;
                            cmbMoneySafe.Enabled = true;
                        }
                    }
                    else
                    {
                        cmbMoneySafe.Enabled = true;
                    }
                }
                else
                {
                    cbUseMoneySafe.Checked = false;
                    cmbMoneySafe.SelectedIndex = -1;
                    cmbMoneySafe.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingData, ex.Message));
            }
        }

        private async void LoadNextPaymentNo()
        {
            var clientsBusiness = CreateClientsBusiness();

            numericUpDown1.Value = await clientsBusiness.GetPaymentNoAsync();
        }

        private void PrintBoon(string paymentId)
        {
            try
            {
                var clientsBusiness = CreateClientsBusiness();

                var data = clientsBusiness.GetClientPaymentBoonReport(paymentId);
                string reportName = "PaymentBoon.rpt";

                if (POSLanguageHelper.IsEnglish) 
                {
                    reportName = "PaymentBoon_EN.rpt";
                }

                var pairs = new Dictionary<string, object>
                {
                    { "CustomerName", data.CustomerName },
                    { "No", data.No },
                    { "Date", data.Date },
                    { "RecievedFrom", data.RecievedFrom },
                    { "PaidTo", data.PaidTo },
                    { "BalanceBefore", data.BalanceBefore },
                    { "Balance", data.Balance },
                    { "DisPer", data.DisPer }
                };

                PrepareReport.ViewReport(null, reportName, "", pairs, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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
                label11.Hide();
                cbUseMoneySafe.Hide();

                this.Size = new System.Drawing.Size(549, 556);
            }
        }

        private ClientsBusiness CreateClientsBusiness()
        {
            return new ClientsBusiness(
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

        #region Events

        private void txtRecievedFrom_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string text = txtRecievedFrom.Text;

                if (string.IsNullOrWhiteSpace(text))
                {
                    text = "0";
                }

                if (text.EndsWith(".") || text == ".")
                    return;

                if (!decimal.TryParse(text, out decimal recievedValue))
                    return;

                // جلب قيمة الخصم الحالية المكتوبة بشكل آمن لتسويتها من الحساب المتبقي
                decimal.TryParse(txtDisValue.Text, out decimal discountValue);

                // المديونية المتبقية = المديونية الأصلية قبل العملية - (المستلم + الخصم)
                decimal TotalDebits = Depits - recievedValue;

                if (recievedValue > 0)
                {
                    txtPaidTo.Enabled = false;

                    // تطبيق شروط التحقق من تخطي المدفوع (فقط إذا لم نكن في وضع التعديل)
                    if (!Edit)
                    {
                        if (Program.CurrentUserPermissions.Contains(221) || ImportantFunctions.IsAdmin(Program.Casher_Id))
                        {
                            txtTotalDebits.Text = TotalDebits.removeZeros().ToString();
                        }
                        else
                        {
                            if (TotalDebits < 0)
                            {
                                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.AmountExceedsRequired);
                                txtRecievedFrom.Text = Depits.removeZeros().ToString();
                                txtRecievedFrom.SelectionStart = txtRecievedFrom.Text.Length;
                                txtTotalDebits.Text = "0";
                                return;
                            }
                            txtTotalDebits.Text = TotalDebits.removeZeros().ToString();
                        }
                    }
                    else
                    {
                        // في حالة التعديل، يتم تحديث المديونية المتبقية مباشرة بالمعادلة اللحظية
                        txtTotalDebits.Text = TotalDebits.removeZeros().ToString();
                    }

                    // استدعاء دالة تحديث الخصم لتقوم بإعادة حساب الصافي بعد الخصم
                    txtDiscPer_TextChanged(null, null);
                }
                else
                {
                    txtTotalDebits.Text = Depits.removeZeros().ToString();
                    txtPaidTo.Enabled = true;
                    txtReceviedAfterDis.Text = "0";
                    txtDiscPer.Text = "0";
                    txtDisValue.Text = "0";
                }
            }
            catch
            {
                txtTotalDebits.Text = d.GetCustomerDepits(cmbClientName.SelectedValue.ToString()).removeZeros().ToString();
                txtRecievedFrom.Text = "0";
            }
        }

        private void txtPaidTo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string text = txtPaidTo.Text;

                if (string.IsNullOrWhiteSpace(text))
                {
                    text = "0";
                }

                if (text.EndsWith(".") || text == ".")
                    return;

                if (!decimal.TryParse(text, out decimal paidTo))
                    paidTo = 0;

                bool hasValue = paidTo > 0;

                // المديونية المتبقية للمصرف للعميل = المديونية الحالية + المدفوع له
                var TotalDebits = Depits + paidTo;

                if (hasValue)
                {
                    txtRecievedFrom.Enabled = false;

                    if (!Edit)
                    {
                        if (ImportantFunctions.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(220))
                        {
                            txtTotalDebits.Text = TotalDebits.removeZeros().ToString();
                        }
                        else
                        {
                            if (TotalDebits > 0)
                            {
                                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.AmountExceedsRequired);
                                txtPaidTo.Text = Math.Abs(Depits).removeZeros().ToString();
                                txtTotalDebits.Text = "0";
                            }
                            else
                            {
                                txtTotalDebits.Text = TotalDebits.removeZeros().ToString();
                            }
                        }
                    }
                    else
                    {
                        txtTotalDebits.Text = TotalDebits.removeZeros().ToString();
                    }
                }
                else
                {
                    txtTotalDebits.Text = TotalDebits.removeZeros().ToString();
                    txtRecievedFrom.Enabled = true;
                }
            }
            catch
            {
                txtTotalDebits.Text = d.GetCustomerDepits(cmbClientName.SelectedValue.ToString()).removeZeros().ToString();
                txtPaidTo.Text = "0";
            }
        }

        private void txtDiscPer_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDiscPer.Text))
            {
                txtDiscPer.Text = "0";
                txtDiscPer.SelectionStart = txtDiscPer.Text.Length;
            }

            decimal Recevied = 0;
            decimal DisPer = 0;

            decimal.TryParse(txtDiscPer.Text, out DisPer);
            decimal.TryParse(txtRecievedFrom.Text, out Recevied);

            decimal discountValue = Math.Round(DisPer * Recevied / 100, 3);
            txtDisValue.Text = discountValue.ToString();

            decimal afterDiscount = Recevied - discountValue;
            txtReceviedAfterDis.Text = afterDiscount.removeZerosToStr();

            // تحديث التكست بوكس الخاص بالمديونية الإجمالية المتبقية ليكون معتمداً على إجمالي المبلغ المخصوم من حساب العميل (المستلم الأصلي)
            decimal TotalDebits = Depits - Recevied;
            txtTotalDebits.Text = TotalDebits.removeZeros().ToString();
        }

        private void cmbClientName_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbClientName.ValueMember = "Id";

            var combo = (ComboBox)sender;
            if (combo.SelectedValue == null) return;

            Depits = d.GetCustomerDepits(combo.SelectedValue.ToString());

            if (Depits == 0)
            {
                txtTotalDebits.Text = "0";
                txtRecievedFrom.Text = "0";
                txtReceviedAfterDis.Text = "0";
                txtRecievedFrom.ReadOnly = false;
            }
            else
            {
                txtTotalDebits.Text = Depits.removeZeros().ToString();
                txtRecievedFrom.ReadOnly = false;
            }

            //if (Depits < 0)
            //{
            //    txtRecievedFrom.Enabled = false;
            //    txtPaidTo.Enabled = true;
            //}
            //else
            //{
            //    txtRecievedFrom.Enabled = true;
            //    txtPaidTo.Enabled = false;
            //}

            txtPaidTo.Text = "0";
            txtRecievedFrom.Text = "0";
        }

        private void cbUseMoneySafe_CheckedChanged(object sender, EventArgs e)
        {
            if (cbUseMoneySafe.Checked == false)
            {
                cmbMoneySafe.SelectedIndex = -1;
            }
            cmbMoneySafe.Enabled = cbUseMoneySafe.Checked;
        }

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

        private void rdpOther_CheckedChanged(object sender, EventArgs e)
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