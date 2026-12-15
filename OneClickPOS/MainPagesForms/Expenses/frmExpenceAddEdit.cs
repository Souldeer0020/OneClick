using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickData;
using OneClickData.Models;
using OneClickData.Extentions;
using OneClickBusiness.DTOS;
using OneClickPOS.Data;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmExpenceAddEdit : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;

        private bool isEdit;

        public frmExpenceAddEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            panelHeader.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;
            panelFooter.BackColor = ImportantFunctions.color;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            txtValue.KeyPress += ImportantFunctions.textBox1_KeyPress;

            #region Load DropDowns

            LoadBranches();

            cmbMoneySafe.DisplayMember = "Name";
            cmbMoneySafe.ValueMember = "Id";
            cmbMoneySafe.DataSource = dropDownBusiness.LoadMoneySafes();
            cmbMoneySafe.SelectedIndex = -1;

            ImportantFunctions.SetupAutoComplete(cmbSides, dropDownBusiness.LoadExpensesSide(), "Name", "Id");

            #endregion

            this.isEdit = !string.IsNullOrEmpty(id);

            if (isEdit)
            {
                lblId.Text = id;
                lblState.Text = Messages.EditExpenseData;
                _ = GetData();
            }
            else
            {
                lblState.Text = Messages.AddExpenseData;

                this.Load += async (s, e) =>
                {
                    await MaxNo();
                };
            }
            MustUseSafe();
            MakeDraggable();
        }

        private void frmExpenceAddEdit_Load(object sender, EventArgs e)
        {
            if (Program.Session_Id == null)
            {
                XtraMessageBox.Show(
                    Messages.StartDailySessionFirst,
                    Messages.Warning,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                this.Close();
                return;
            }
        }

        #region Move Form (Borderless)

        private void MakeDraggable()
        {
            panelHeader.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    NativeMethods.ReleaseCapture();
                    NativeMethods.SendMessage(this.Handle, NativeMethods.WM_NCLBUTTONDOWN, NativeMethods.HTCAPTION, 0);
                }
            };
        }

        #endregion

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Program.Session_Id == null)
                {
                    XtraMessageBox.Show(Messages.StartSessionFirst);
                    return;
                }

                if (!ImportantFunctions.CheckValid(pnlData))
                    return;

                bool isEdit = this.isEdit;

                var dto = new ExpenceDTO
                {
                    Id = isEdit ? lblId.Text : Guid.NewGuid().ToString(),
                    Name = txtName.Text,
                    Value = decimal.Parse(txtValue.Text).removeZeros(),
                    Date_Time = dateTimePicker1.Value,
                    Session_Id = Program.Session_Id,
                    No = (int)numNo.Value,
                    Casher_Id = Program.Casher_Id,
                    BranchId = (int)cmbBranches.SelectedValue,
                    SideId = cmbSides.SelectedValue?.ToString(),
                };

                // ✅ لو MustUseMoneySafeForTrx = true
                if (Program.currentBranch.MustUseMoneySafeForTrx == true)
                {
                    if (cmbMoneySafe.SelectedValue == null)
                    {
                        XtraMessageBox.Show(Messages.SelectSafe, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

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
                    // ✅ لو MustUseMoneySafeForTrx = false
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
                }

                var expBusiness = CreateExpensesBusiness();
                bool result = await expBusiness.AddEditExpencesAsync(dto, isEdit);

                if (!result)
                {
                    XtraMessageBox.Show(Messages.ErrorDuringSaving, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                d.InsertIntoLog(
                     "tbl_expences",
                     isEdit ? "تعديل بيانات مصروف" : "إضافة بيانات مصروف",
                     isEdit ? "تعديل" : "إضافة",
                     $"{(isEdit ? "تعديل" : "إضافة")} بيان المصروف رقم {dto.No} اسم المصروف {dto.Name}",
                     null, null, dto.Id
                 );

                XtraMessageBox.Show(isEdit ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (isEdit)
                    this.Close();
                else
                {
                    ImportantFunctions.emptyTextBoxes(pnlData);
                    Reset();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.ErrorSavingData, ex.Message));
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddExpencesSide_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            new frmAddExpanceSide().ShowDialog();

            cmbSides.DisplayMember = "Name";
            cmbSides.ValueMember = "Id";
            cmbSides.DataSource = dropDownBusiness.LoadExpensesSide();
        }

        #endregion

        #region CheckBox & Radio Buttons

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
                cmbMoneySafe.Enabled = false;
                cmbMoneySafe.SelectedValue = Program.Machine?.DefaultMainSafeId;
            }
        }

        private void rdbInstaSafe_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbInstaSafe.Checked)
            {
                cmbMoneySafe.Enabled = false;
                cmbMoneySafe.SelectedValue = Program.Machine?.DefaultInstaSafeId;
            }
        }

        private void rdbVodafoneCashSafe_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbVodafoneCashSafe.Checked)
            {
                cmbMoneySafe.Enabled = false;
                cmbMoneySafe.SelectedValue = Program.Machine?.DefaultVodafoneCashSafeId;
            }
        }

        private void rdbOther_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbOther.Checked)
            {
                cmbMoneySafe.Enabled = true;
                cmbMoneySafe.Focus();
            }
        }

        #endregion

        #region Methods

        private async Task MaxNo()
        {
            var expBusiness = CreateExpensesBusiness();
            numNo.Value = await expBusiness.GetNoAsync();
        }

        private async Task GetData()
        {
            try
            {
                if (!isEdit)
                    return;

                var expBusiness = CreateExpensesBusiness();
                var exp = await expBusiness.GetById(lblId.Text);

                txtName.Text = exp.Name;
                cmbSides.SelectedIndex = -1;

                if (!string.IsNullOrWhiteSpace(exp.SideId))
                    cmbSides.SelectedValue = exp.SideId;

                txtValue.Text = exp.Value.removeZeros().ToString();
                dateTimePicker1.Value = exp.Date_Time;
                numNo.Value = exp.No ?? 1;
                cmbBranches.SelectedValue = exp.BranchId;

                var trx = uow.db.tbl_MoneySafeTrxs
                    .AsNoTracking()
                    .FirstOrDefault(p =>
                        p.ExpencesId == exp.Id &&
                        p.SysK == uow.SysK &&
                        p.IsDeleted != true
                    );

                if (trx != null)
                {
                    cbUseMoneySafe.Checked = true;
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
                XtraMessageBox.Show(string.Format(Messages.ErrorFetchingData, ex.Message));
            }
        }

        private async void Reset()
        {
            try
            {
                await MaxNo();

                ImportantFunctions.emptyTextBoxes(pnlData);
                txtName.Focus();
                txtValue.Text = "0";

                if (Program.currentBranch.MustUseMoneySafeForTrx == true)
                {
                    rdbMainSafe.Checked = true;
                    cmbMoneySafe.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.GeneralErrorWithSpace, ex.Message));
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

        private ExpensesBusiness CreateExpensesBusiness()
        {
            return new ExpensesBusiness(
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

    #region NativeMethods (لتحريك الفورم Borderless)

    internal static class NativeMethods
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    }

    #endregion
}