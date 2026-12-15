using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Vendors
{
    public partial class FrmAddVendorsPayment : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        decimal Credits = 0;
        private bool isEdit;
        private string id;

        public FrmAddVendorsPayment(string id = null)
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
            
            txtTotalCredits.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtPaidTo.KeyPress += ImportantFunctions.textBox1_KeyPress;

            LoadClients();

            #region LoadDropdowns

            cmbMoneySafe.DisplayMember = "Name";
            cmbMoneySafe.ValueMember = "Id";
            cmbMoneySafe.DataSource = dropDownBusiness.LoadMoneySafes();
            cmbMoneySafe.SelectedIndex = -1;

            #endregion

            this.id = id;
            this.isEdit = !string.IsNullOrEmpty(id);

            if (isEdit)
            {
                lblId.Text = id;
                lblState.Text = Messages.EditSupplierPayment;
                cmbClientName.Enabled = false;
                GetData();
            }
            else
            {
                lblState.Text = Messages.AddSupplierPayment;

                LoadNextPaymentNo();
            }
            txtPaidTo.Focus();

            this.Size = new System.Drawing.Size(509, 576);

            MustUseSafe();
        }
        
        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                decimal rawRecieved = string.IsNullOrWhiteSpace(txtReceviedFrom.Text)
                    ? 0
                    : decimal.Parse(txtReceviedFrom.Text).removeZeros();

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

                var dto = new VendorPaymentDTO
                {
                    Id = lblId.Text,
                    VendorId = cmbClientName.SelectedValue?.ToString(),
                    RecievedFrom = string.IsNullOrWhiteSpace(txtReceviedFrom.Text) ? 0 : decimal.Parse(txtReceviedFrom.Text).removeZeros(),
                    PaidTo = string.IsNullOrWhiteSpace(txtPaidTo.Text) ? 0 : decimal.Parse(txtPaidTo.Text).removeZeros(),
                    Notes = txtNotes.Text,
                    SessionId = (string)Program.Session_Id,
                    CreatedUserId = Program.Casher_Id,
                    Date = dtpDate.Value,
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

                bool isEdit = this.isEdit;

                var vendorBusiness = CreateVendorBusiness();

                await vendorBusiness.AddEditVendorPaymentAsync(dto, isEdit);

                // 🔹 MessageBox هنا فقط داخل الـ button
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    isEdit ? Messages.UpdatedSuccessfully : Messages.AddedSuccessfully,
                    Messages.Save,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // 🔹 سؤال الطباعة
                if (!isEdit && DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmPrintPaymentReceipt, Messages.Print, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ReportMaker.ReportFunctions.printPayment(dto.Id);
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
                // 🔹 عرض الخطأ داخل الـ button فقط
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
        
        #region Methods
        
        private async void Reset()
        {
            var vendorBusiness = CreateVendorBusiness();

            numNo.Value = await vendorBusiness.GetVendorPaymentNoAsync();

            d.zeroTextBoxes(panel2);
            txtNotes.Text = "";
            dtpDate.Value = DateTime.Now;
        }

        private async void GetData()
        {
            try
            {
                var vendorBusiness = CreateVendorBusiness();

                var dto = await vendorBusiness.GetPaymentVendorByIdAsync(lblId.Text);

                numNo.Value = dto.No ?? 0;

                Credits = d.GetSupplierCredits(dto.VendorId).removeZeros();
                Credits = Credits + dto.PaidTo - dto.RecievedFrom;

                txtReceviedFrom.Text = dto.RecievedFrom.removeZeros().ToString("G29");
                txtPaidTo.Text = dto.PaidTo.removeZeros().ToString("G29");
                txtNotes.Text = dto.Notes ?? "";

                cmbClientName.SelectedValue = dto.VendorId;

                dtpDate.Value = dto.Date;

                var trx = uow.db.tbl_MoneySafeTrxs
                                 .AsNoTracking()
                                 .FirstOrDefault(p =>
                                     p.ClientPaymentId == dto.Id &&
                                     p.SysK == uow.SysK &&
                                     p.IsDeleted != true
                                 );
                if (trx != null)
                {
                    cbUseMoneySafe.Checked = true;
                    cmbMoneySafe.Enabled = true;
                    cmbMoneySafe.SelectedValue = trx.SafeId;

                    if (Program.currentBranch.MustUseMoneySafeForTrx == true)
                    {
                        if (trx.SafeId == Program.Machine?.DefaultMainSafeId)
                        {
                            rdbMainSafe.Checked = true;
                            cmbMoneySafe.Enabled = false;
                        }
                        else if (trx.SafeId == Program.Machine?.DefaultInstaSafeId)
                        {
                            rdbInstaSafe.Checked = true;
                            cmbMoneySafe.Enabled = false;
                        }
                        else if (trx.SafeId == Program.Machine?.DefaultVodafoneCashSafeId)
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

        private void LoadClients()
        {
            ImportantFunctions.SetupAutoComplete(cmbClientName, dropDownBusiness.LoadAllSupplier(), "Name", "Id");
        }

        private async void LoadNextPaymentNo()
        {
            var vendorBusiness = CreateVendorBusiness();

            numNo.Value = await vendorBusiness.GetVendorPaymentNoAsync();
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
                label9.Hide();
                cbUseMoneySafe.Hide();

                this.Size = new System.Drawing.Size(509, 468);
            }
        }

        private VendorBusiness CreateVendorBusiness()
        {
            return new VendorBusiness(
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

        #region TextBoxes

        private void txtPaidTo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string text = txtPaidTo.Text;

                // لو المستخدم لسه بيكتب رقم عشري مثل "4." أو "."
                if (text.EndsWith(".") || text == ".")
                    return;

                // قراءة الرقم بشكل آمن بدون Exceptions
                if (!decimal.TryParse(text, out decimal paidValue))
                    paidValue = 0;

                if (txtPaidTo.Text.Trim() == "")
                {
                    txtPaidTo.Text = "0";
                }

                var TotalCredits = (Convert.ToDecimal(Credits) - decimal.Parse(txtPaidTo.Text.ToString()));
                if (paidValue > 0)
                {
                    txtReceviedFrom.Enabled = false;
                    txtTotalCredits.Text = TotalCredits.removeZeros().ToString();
                }
                else
                {
                    txtTotalCredits.Text = TotalCredits.removeZeros().ToString();
                    txtReceviedFrom.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingData, ex.Message));
            }
        }

        private void txtReceviedFrom_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // النص الحالي
                string text = txtReceviedFrom.Text;

                // لو المستخدم لسه بيكتب "4." أو "." → متحسبش دلوقتي
                if (text.EndsWith(".") || text == ".")
                    return;

                // نحول الرقم بشكل آمن (بدون Exceptions)
                if (!decimal.TryParse(text, out decimal recivedValue))
                    recivedValue = 0;

                // الشرط القديم كان يعتمد على int → نسيبه زي ما هو
                int RecievedFrom = (int)recivedValue;

                if (txtReceviedFrom.Text.Trim() == "")
                {
                    txtReceviedFrom.Text = "0";
                }

                var TotalCredits = (Convert.ToDecimal(Credits) + decimal.Parse(txtReceviedFrom.Text.ToString()));
                if (RecievedFrom > 0)
                {
                    txtPaidTo.Enabled = false;
                    txtTotalCredits.Text = TotalCredits.removeZeros().ToString();
                }
                else
                {
                    txtTotalCredits.Text = TotalCredits.removeZeros().ToString();
                    txtPaidTo.Enabled = true;
                }
            }
            catch
            {
                txtTotalCredits.Text = d.GetSupplierCredits(cmbClientName.SelectedValue.ToString()).removeZeros().ToString();
                txtReceviedFrom.Text = "0";
            }
        }

        #endregion

        #region Dropdowns

        private void cmbClientName_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbClientName.ValueMember = "Id";
            if (((ComboBox)sender).SelectedValue != null)
            {
                Credits = d.GetSupplierCredits(((ComboBox)sender).SelectedValue.ToString());
                txtTotalCredits.Text = Credits.removeZeros().ToString();
            }
        }

        #endregion

        #region Events

        private void FrmAddVendorsPayment_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_client_payments", "عرض سجل سداد الموردين", "عرض سجل سداد الموردين", "عرض سجل سداد الموردين", null, null, null);

            if (Program.Session_Id == null)
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmStartShift, Messages.Attention, MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    d.startNewSession(Program.currentBranch.Id, Program.Machine.Id);
                    if (Program.Session_Id == null)
                        this.Close();
                }
                else
                {
                    this.Close();
                }
            }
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
