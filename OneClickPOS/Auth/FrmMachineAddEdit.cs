using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickData.Models;
using OneClickPOS.Data;

namespace OneClickPOS.Auth
{
    public partial class FrmMachineAddEdit : Form
    {
        private UnitOfWork uow;
        private ImportantFunctions d;
        AuthBusiness authBusiness;
        private int? machineId = null;
        private bool isEditMode => machineId.HasValue;

        public FrmMachineAddEdit()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            authBusiness = new AuthBusiness(uow);
        }

        public FrmMachineAddEdit(int id) : this()
        {
            this.machineId = id;
            lblHeaderTitle.Text = "تعديل بيانات الجهاز";
            lblHeaderSubtitle.Text = $"تعديل الجهاز رقم ({id})";
            this.Text = "تعديل جهاز كاشير";
        }

        private async void FrmMachineAddEdit_Load(object sender, EventArgs e)
        {
            LoadBranches();

            if (isEditMode)
            {
                await LoadMachineDataAsync();
            }
        }

        #region Methods
        
        private void LoadBranches()
        {
            try
            {
                var branches = uow.db.tbl_branches
                    .Select(b => new { b.Id, b.branch_name })
                    .ToList();

                cmbBranches.DataSource = branches;
                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("حدث خطأ أثناء تحميل الفروع: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadMachineDataAsync()
        {
            try
            {
                var machine = await Task.Run(() =>
                    uow.db.tbl_cashier_machines
                       .AsNoTracking()
                       .FirstOrDefault(m => m.Id == machineId.Value && m.SysK == Program.SysK)
                );

                if (machine != null)
                {
                    txtMachineName.Text = machine.Name;
                    cmbBranches.SelectedValue = machine.BranchId;
                }
                else
                {
                    XtraMessageBox.Show("لم يتم العثور على الجهاز المطلوب!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("حدث خطأ أثناء قراءة بيانات الجهاز: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private AuthBusiness CreateMachineBusiness()
        {
            return new AuthBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id
                )
            );
        }

        #endregion

        #region Buttons

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            string name = txtMachineName.Text.Trim();
            
            if (string.IsNullOrEmpty(name))
            {
                XtraMessageBox.Show(Messages.EnterDeviceName, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMachineName.Focus();
                return;
            }
            
            if (cmbBranches.SelectedValue == null)
            {
                XtraMessageBox.Show(Messages.PleaseSelectBranch, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbBranches.Focus();
                return;
            }

            int selectedBranchId = Convert.ToInt32(cmbBranches.SelectedValue);
            var machineBus = CreateMachineBusiness();

            try
            {
                bool isNameExists = await machineBus.IsNameExistsAsync(name, machineId);
                if (isNameExists)
                {
                    XtraMessageBox.Show(Messages.DeviceNameRegisteredBeforeSelectNewName, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMachineName.Focus();
                    txtMachineName.SelectAll();
                    return;
                }

                bool result = await machineBus.AddEditMachineAsync(name, selectedBranchId, isEditMode, machineId);

                if (result)
                {
                    XtraMessageBox.Show(
                        isEditMode ? Messages.DataUpdatedSuccessfully : Messages.DeviceAddedSuccessfully,
                        Messages.Save,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    XtraMessageBox.Show(Messages.ErrorSaving, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.ErrorSavingData,ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}