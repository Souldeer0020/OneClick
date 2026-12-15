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
    public partial class frmAddVendorDiscount : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        private bool IsEdit = false;
        private decimal Credits = 0;
        private bool isBindingData = false; 

        public frmAddVendorDiscount(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            userBusiness = new UserBusiness(uow);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            txtTotalCredits.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtValue.KeyPress += ImportantFunctions.textBox1_KeyPress;

            IsEdit = !string.IsNullOrEmpty(id);

            #region Load DropDowns

            isBindingData = true; 

            cmbClientName.DisplayMember = "Name";
            cmbClientName.ValueMember = "Id";
            cmbClientName.DataSource = dropDownBusiness.LoadAllVendors();

            isBindingData = false;

            LoadBranches();

            #endregion

            if (IsEdit)
            {
                lblId.Text = id;
                lblState.Text = Messages.EditSupplierDiscount;
                cmbClientName.Enabled = false;
                GetData();
            }
            else
            {
                lblState.Text = Messages.AddSupplierDiscount;
                LoadMaxNo();

                if (cmbClientName.SelectedValue != null)
                {
                    cmbClientName_SelectedIndexChanged(cmbClientName, EventArgs.Empty);
                }
            }

            txtValue.Focus();
        }

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtValue.Text, out decimal discountValue) || discountValue <= 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterValidDiscountValue, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                VendorDiscountDTO dto = new VendorDiscountDTO
                {
                    Id = IsEdit ? lblId.Text : null,
                    VendorId = cmbClientName.SelectedValue?.ToString(),
                    Value = discountValue,
                    SessionId = Program.Session_Id,
                    BranchId = (int)cmbBranches.SelectedValue,
                    UserId = Program.Casher_Id,
                    Notes = txtNotes.Text
                };

                var bus = CreateVendorBusiness();
                var result = await bus.SaveVendorDiscountAsync(dto);

                if (IsEdit)
                {
                    d.InsertIntoLog(
                        "VendorsDiscounts",
                        "تعديل خصم للمورد",
                        "تعديل",
                        "تعديل بيان خصم المورد رقم " + result.No,
                        null, null, result.Id);

                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.UpdatedSuccessfully);
                    this.Close();
                }
                else
                {
                    d.InsertIntoLog(
                        "VendorsDiscounts",
                        "اضافة خصم للمورد",
                        "اضافة",
                        "اضافة خصم مورد جديد برقم " + result.No,
                        null, null, result.Id);

                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.AddedSuccessfully);
                    ImportantFunctions.emptyTextBoxes(this);
                    Reset();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Methods

        private void Reset()
        {
            LoadMaxNo();
            d.zeroTextBoxes(panel2);
            if (cmbClientName.SelectedValue != null)
            {
                cmbClientName_SelectedIndexChanged(cmbClientName, EventArgs.Empty);
            }
            txtNotes.Text = "";
        }

        private async void GetData()
        {
            try
            {
                isBindingData = true;
                var bus = CreateVendorBusiness();
                var data = await bus.GetClientDiscountDataByIdAsync(lblId.Text);

                numNo.Value = data.No;
                cmbBranches.SelectedValue = data.BranchId;
                cmbClientName.SelectedValue = data.VendorId;

                decimal currentVendorCredits = await bus.GetSupplierCredits(data.VendorId);
                
                Credits = currentVendorCredits + data.Value;

                txtValue.Text = data.Value.removeZeros().ToString();

                decimal remainingCredits = Credits - data.Value;
                txtTotalCredits.Text = remainingCredits > 0 ? remainingCredits.removeZeros().ToString() : "0";

                txtNotes.Text = data.Notes;

                txtValue.ReadOnly = false;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isBindingData = false;
            }
        }

        private async void LoadMaxNo()
        {
            try
            {
                var bus = CreateVendorBusiness();
                numNo.Value = await bus.GetDiscounNoAsync();
            }
            catch
            {
                numNo.Value = 1;
            }
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranches.SelectedIndexChanged -= cmbBranches_SelectedIndexChanged;

                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";
                cmbBranches.DataSource = uow.db.tbl_branches
                    .Select(p => new { p.Id, p.branch_name })
                    .ToList();

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);
                cmbBranches.Enabled = hasAccess;

                cmbBranches.SelectedIndexChanged += cmbBranches_SelectedIndexChanged;

                LoadSuppliersForSelectedBranch();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranches, ex.Message));
            }
        }

        private void LoadSuppliersForSelectedBranch()
        {
            isBindingData = true; 
            try
            {
                if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
                {
                    var suppliersList = dropDownBusiness.LoadAllSupplier(branchId)?.ToList();

                    if (suppliersList != null && suppliersList.Any())
                    {
                        cmbClientName.DisplayMember = "Name";
                        cmbClientName.ValueMember = "Id";
                        cmbClientName.DataSource = suppliersList;
                        cmbClientName.SelectedIndex = -1;
                    }
                    else
                    {
                        cmbClientName.DataSource = null;
                        cmbClientName.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbClientName.DataSource = null;
                    cmbClientName.SelectedIndex = -1;
                }
                
                Credits = 0;
                txtTotalCredits.Text = "0";
                txtValue.Text = "0";
                txtValue.ReadOnly = true;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingSuppliers, ex.Message));
            }
            finally
            {
                isBindingData = false; 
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

        #region Events

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            //LoadSuppliersForSelectedBranch();
        }

        private async void cmbClientName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isBindingData) return;

            if (cmbClientName.SelectedValue != null && Guid.TryParse(cmbClientName.SelectedValue.ToString(), out _))
            {
                isBindingData = true;

                var bus = CreateVendorBusiness();
                string vendorId = cmbClientName.SelectedValue.ToString();

                Credits = await bus.GetSupplierCredits(vendorId);

                if (Credits <= 0)
                {
                    Credits = 0;
                    txtTotalCredits.Text = "0";
                    txtValue.Text = "0";
                    txtValue.ReadOnly = true;
                }
                else
                {
                    txtTotalCredits.Text = Credits.removeZeros().ToString();
                    txtValue.Text = "0";
                    txtValue.ReadOnly = false;
                }

                isBindingData = false;
            }
        }

        private void txtValue_TextChanged(object sender, EventArgs e)
        {
            // تجنب التنفيذ أثناء ملء البيانات برمجياً
            if (isBindingData) return;

            string rawText = txtValue.Text.Trim();

            // إذا كان الحقل فارغاً يتم وضع المستحقات الكلية دون تصفير الحقل برمجياً
            if (string.IsNullOrEmpty(rawText))
            {
                txtTotalCredits.Text = Credits.removeZeros().ToString();
                return;
            }

            if (!decimal.TryParse(rawText, out decimal discountValue))
            {
                txtTotalCredits.Text = Credits.removeZeros().ToString();
                return;
            }

            decimal remainingCredits = Credits - discountValue;

            if (remainingCredits < 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.AmountExceedsTotalReceivables, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                isBindingData = true;
                txtValue.Text = Credits.removeZeros().ToString();
                txtTotalCredits.Text = "0";
                isBindingData = false;
            }
            else
            {
                txtTotalCredits.Text = remainingCredits.removeZeros().ToString();
            }
        }

        #endregion
        
    }
}