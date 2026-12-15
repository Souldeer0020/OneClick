using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OneClickPOS.Data;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmCashierMachineSafes : Form
    {
        #region Variables

        private UnitOfWork uow;
        private ImportantFunctions d;
        private MoneySafesBusiness cashierMachineBusiness;
        private bool isLoaded = false;
        private int? selectedMachineId = null;

        private List<CashierMachineDTO> cashierMachinesList;
        private List<MoneySafeDTO> moneySafesList;

        // Colors
        private readonly Color PrimaryColor = Color.FromArgb(37, 99, 235);
        private readonly Color SuccessColor = Color.FromArgb(34, 197, 94);
        private readonly Color WarningColor = Color.FromArgb(234, 88, 12);
        private readonly Color PurpleColor = Color.FromArgb(139, 92, 246);
        private readonly Color CardSelectedBorder = Color.FromArgb(37, 99, 235);
        private readonly Color CardNormalBorder = Color.FromArgb(229, 231, 235);

        #endregion

        #region Constructor

        public frmCashierMachineSafes()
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

            d = new ImportantFunctions(uow);
            cashierMachineBusiness = new MoneySafesBusiness(uow);

            // Social Links Events
            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            // Apply Modern Styling
            ApplyModernStyling();

            // ToolTips
            toolTip1.SetToolTip(cmbCashierMachine, Messages.SelectPOSForDefaultSafesTooltip);
            toolTip1.SetToolTip(cmbMainSafe, Messages.MainSafeForCashAndCollectionTooltip);
            toolTip1.SetToolTip(cmbInstaSafe, Messages.InstaPaySafeTooltip);
            toolTip1.SetToolTip(cmbVodafoneSafe, Messages.VodafoneCashSafeTooltip);
        }

        #endregion

        #region Form Events

        private async void frmCashierMachineSafes_Load(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                await LoadCashierMachinesAsync();
                await LoadMoneySafesAsync();

                isLoaded = true;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorLoadingData, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        #endregion

        #region Data Loading Methods

        private async Task LoadCashierMachinesAsync()
        {
            try
            {
                cashierMachinesList = await cashierMachineBusiness.GetCashierMachinesAsync();

                // إنشاء DataTable للـ ComboBox
                var dt = new DataTable();
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("Name", typeof(string));

                // إضافة صف فارغ
                dt.Rows.Add(DBNull.Value, Messages.SelectPOSPlaceholder);

                // إضافة البيانات
                foreach (var item in cashierMachinesList)
                {
                    dt.Rows.Add(item.Id, item.Name);
                }

                cmbCashierMachine.DisplayMember = "Name";
                cmbCashierMachine.ValueMember = "Id";
                cmbCashierMachine.DataSource = dt;
                cmbCashierMachine.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(Messages.ErrorLoadingPOS, ex.Message));
            }
        }

        private async Task LoadMoneySafesAsync()
        {
            try
            {
                moneySafesList = await cashierMachineBusiness.GetAvailableSafesAsync();

                // إنشاء DataTable للـ ComboBoxes
                var dt = new DataTable();
                dt.Columns.Add("Id", typeof(string));
                dt.Columns.Add("Name", typeof(string));

                foreach (var item in moneySafesList)
                {
                    dt.Rows.Add(item.Id, item.Name);
                }

                cmbMainSafe.DisplayMember = "Name";
                cmbMainSafe.ValueMember = "Id";
                cmbMainSafe.DataSource = dt.Copy();

                cmbInstaSafe.DisplayMember = "Name";
                cmbInstaSafe.ValueMember = "Id";
                cmbInstaSafe.DataSource = dt.Copy();

                cmbVodafoneSafe.DisplayMember = "Name";
                cmbVodafoneSafe.ValueMember = "Id";
                cmbVodafoneSafe.DataSource = dt.Copy();
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(Messages.ErrorLoadingSafes, ex.Message));
            }
        }

        private async void LoadMachineSafes(int machineId)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                var machine = await cashierMachineBusiness.GetCashierMachineWithSafesAsync(machineId);

                if (machine != null)
                {
                    SetComboBoxValue(cmbMainSafe, machine.DefaultMainSafeId);
                    SetComboBoxValue(cmbInstaSafe, machine.DefaultInstaSafeId);
                    SetComboBoxValue(cmbVodafoneSafe, machine.DefaultVodafoneCashSafeId);

                    UpdateCardIndicators();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorLoadingSafesData, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void SetComboBoxValue(ComboBox cmb, object value)
        {
            if (value != null && !string.IsNullOrEmpty(value.ToString()))
            {
                cmb.SelectedValue = value.ToString();
            }
            else
            {
                cmb.SelectedIndex = -1;
            }
        }

        #endregion

        #region ComboBox Events

        private void cmbCashierMachine_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;

            if (cmbCashierMachine.SelectedValue != null &&
                cmbCashierMachine.SelectedValue != DBNull.Value &&
                int.TryParse(cmbCashierMachine.SelectedValue.ToString(), out int machineId))
            {
                selectedMachineId = machineId;
                LoadMachineSafes(machineId);

                cmbMainSafe.Enabled = true;
                cmbInstaSafe.Enabled = true;
                cmbVodafoneSafe.Enabled = true;

                UpdateCardStyles(true);
            }
            else
            {
                selectedMachineId = null;
                cmbMainSafe.SelectedIndex = -1;
                cmbInstaSafe.SelectedIndex = -1;
                cmbVodafoneSafe.SelectedIndex = -1;

                cmbMainSafe.Enabled = false;
                cmbInstaSafe.Enabled = false;
                cmbVodafoneSafe.Enabled = false;

                UpdateCardStyles(false);
                UpdateCardIndicators();
            }
        }

        private void cmbMainSafe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;
            UpdateCardIndicators();
        }

        private void cmbInstaSafe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;
            UpdateCardIndicators();
        }

        private void cmbVodafoneSafe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;
            UpdateCardIndicators();
        }

        #endregion

        #region Button Events

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // التحقق من اختيار نقطة البيع
            if (!selectedMachineId.HasValue)
            {
                errorProvider1.SetError(cmbCashierMachine, Messages.MustSelectPOS);
                cmbCashierMachine.Focus();
                return;
            }
            else
            {
                errorProvider1.SetError(cmbCashierMachine, "");
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnSave.Enabled = false;

                var dto = new CashierMachineSafesDTO
                {
                    MachineId = selectedMachineId.Value,
                    DefaultMainSafeId = cmbMainSafe.SelectedValue?.ToString(),
                    DefaultInstaSafeId = cmbInstaSafe.SelectedValue?.ToString(),
                    DefaultVodafoneCashSafeId = cmbVodafoneSafe.SelectedValue?.ToString()
                };

                // استدعاء الـ Business
                await cashierMachineBusiness.UpdateMachineDefaultSafesAsync(dto);

                // ✅ تحديث Program.Machine بالبيانات الجديدة عشان FinishOrder تاخدها صح
                if (Program.Machine != null && Program.Machine.Id == selectedMachineId.Value)
                {
                    Program.Machine.DefaultMainSafeId = dto.DefaultMainSafeId;
                    Program.Machine.DefaultInstaSafeId = dto.DefaultInstaSafeId;
                    Program.Machine.DefaultVodafoneCashSafeId = dto.DefaultVodafoneCashSafeId;
                 
                }

                // رسالة نجاح
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.DefaultSafesSavedSuccessfully,
                    Messages.Success,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // تأثير بصري
                AnimateSaveSuccess();
            }
            catch (BadRequestException ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    Messages.Warning,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (NotFoundException ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    Messages.NotFoundTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorSavingData, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnSave.Enabled = true;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (selectedMachineId.HasValue)
            {
                var result = DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.ConfirmResetDefaultSafes,
                    Messages.Confirm,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    cmbMainSafe.SelectedIndex = -1;
                    cmbInstaSafe.SelectedIndex = -1;
                    cmbVodafoneSafe.SelectedIndex = -1;
                    UpdateCardIndicators();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region UI Styling Methods

        private void ApplyModernStyling()
        {
            this.BackColor = Color.FromArgb(241, 245, 249);
            panelHeader.BackColor = PrimaryColor;

            StyleComboBox(cmbCashierMachine);
            StyleComboBox(cmbMainSafe);
            StyleComboBox(cmbInstaSafe);
            StyleComboBox(cmbVodafoneSafe);

            StyleCard(panelMachineCard, CardNormalBorder);
            StyleCard(panelMainSafeCard, CardNormalBorder);
            StyleCard(panelInstaSafeCard, CardNormalBorder);
            StyleCard(panelVodafoneSafeCard, CardNormalBorder);

            cmbMainSafe.Enabled = false;
            cmbInstaSafe.Enabled = false;
            cmbVodafoneSafe.Enabled = false;

            btnSave.MouseEnter += (s, e) => btnSave.BackColor = Color.FromArgb(29, 78, 216);
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = PrimaryColor;

            btnReset.MouseEnter += (s, e) => btnReset.BackColor = Color.FromArgb(209, 213, 219);
            btnReset.MouseLeave += (s, e) => btnReset.BackColor = Color.FromArgb(229, 231, 235);

            btnClose.MouseEnter += (s, e) => btnClose.BackColor = Color.FromArgb(255, 255, 255);
            btnClose.MouseLeave += (s, e) => btnClose.BackColor = Color.Transparent;
        }

        private void StyleComboBox(ComboBox cmb)
        {
            cmb.Font = new Font("Segoe UI", 10F);
            cmb.BackColor = Color.White;
            cmb.ForeColor = Color.FromArgb(30, 41, 59);
            cmb.FlatStyle = FlatStyle.Flat;
        }

        private void StyleCard(Panel card, Color borderColor)
        {
            card.BackColor = Color.White;

            card.Paint += (s, e) =>
            {
                Panel p = (Panel)s;
                ControlPaint.DrawBorder(e.Graphics, p.ClientRectangle,
                    borderColor, 1, ButtonBorderStyle.Solid,
                    borderColor, 1, ButtonBorderStyle.Solid,
                    borderColor, 1, ButtonBorderStyle.Solid,
                    borderColor, 1, ButtonBorderStyle.Solid);
            };

            card.Invalidate();
        }

        private void UpdateCardStyles(bool enabled)
        {
            Color borderColor = enabled ? CardSelectedBorder : CardNormalBorder;

            StyleCard(panelMainSafeCard, borderColor);
            StyleCard(panelInstaSafeCard, borderColor);
            StyleCard(panelVodafoneSafeCard, borderColor);
        }

        private void UpdateCardIndicators()
        {
            panelMainSafeIndicator.BackColor = cmbMainSafe.SelectedIndex >= 0 ? SuccessColor : Color.FromArgb(200, 200, 200);
            panelInstaSafeIndicator.BackColor = cmbInstaSafe.SelectedIndex >= 0 ? PurpleColor : Color.FromArgb(200, 200, 200);
            panelVodafoneSafeIndicator.BackColor = cmbVodafoneSafe.SelectedIndex >= 0 ? WarningColor : Color.FromArgb(200, 200, 200);
        }

        private void AnimateSaveSuccess()
        {
            var originalColor = btnSave.BackColor;
            btnSave.BackColor = SuccessColor;

            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 500;
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                timer.Dispose();
                if (IsHandleCreated)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        btnSave.BackColor = originalColor;
                    });
                }
            };
            timer.Start();
        }

        #endregion

        #region Drag Form

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            const int WM_NCHITTEST = 0x84;
            const int HTCLIENT = 0x1;
            const int HTCAPTION = 0x2;

            if (m.Msg == WM_NCHITTEST)
            {
                if (m.Result.ToInt32() == HTCLIENT &&
                    panelHeader.ClientRectangle.Contains(
                        panelHeader.PointToClient(new Point(m.LParam.ToInt32() & 0xffff, m.LParam.ToInt32() >> 16 & 0xffff))))
                {
                    m.Result = (IntPtr)HTCAPTION;
                }
            }
        }

        #endregion
    }
}