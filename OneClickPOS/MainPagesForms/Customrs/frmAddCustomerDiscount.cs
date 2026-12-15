using OneClickBusiness.Business;
using OneClickData.Extentions;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Customrs
{
    public partial class frmAddCustomerDiscount : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        private bool IsEdit = false;
        private decimal Depits = 0;
        private bool isBindingData = false; 

        public frmAddCustomerDiscount(string id = null)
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

            txtTotalDebits.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtRecievedFrom.KeyPress += ImportantFunctions.textBox1_KeyPress;

            IsEdit = !string.IsNullOrEmpty(id);

            #region Load DropDowns
            
            cmbClientName.DisplayMember = "Name";
            cmbClientName.ValueMember = "Id";
            cmbClientName.DataSource = dropDownBusiness.LoadAllClients();
            
            LoadBranches();

            #endregion

            if (IsEdit)
            {
                lblId.Text = id;
                lblState.Text = Messages.EditClientDiscount;
                cmbClientName.Enabled = false;
                GetData();
            }
            else
            {
                lblState.Text = Messages.AddClientDiscount;
                LoadMaxNo();

                if (cmbClientName.SelectedValue != null)
                {
                    cmbClientName_SelectedIndexChanged(cmbClientName, EventArgs.Empty);
                }
            }

            txtRecievedFrom.Focus();
        }

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtRecievedFrom.Text, out decimal discountValue) || discountValue <= 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterValidDiscountValue, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ClientDiscountDTO dto = new ClientDiscountDTO
                {
                    Id = IsEdit ? lblId.Text : null,
                    ClientId = cmbClientName.SelectedValue?.ToString(),
                    Value = discountValue,
                    SessionId = Program.Session_Id,
                    BranchId = (int)cmbBranches.SelectedValue,
                    UserId = Program.Casher_Id,
                    Notes = txtNotes.Text,
                };

                var bus = CreateClientsBusiness();
                var result = await bus.SaveClientDiscountAsync(dto);

                if (IsEdit)
                {
                    d.InsertIntoLog(
                        "ClientDiscounts",
                        "تعديل خصم للعميل",
                        "تعديل",
                        "تعديل بيان خصم العميل رقم " + result.No,
                        null, null, result.Id);

                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.UpdatedSuccessfully);
                    this.Close();
                }
                else
                {
                    d.InsertIntoLog(
                        "ClientDiscounts",
                        "اضافة خصم للعميل",
                        "اضافة",
                        "اضافة خصم عميل جديد برقم " + result.No,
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
                var bus = CreateClientsBusiness();
                var data = bus.GetClientDiscountDataById(lblId.Text);

                numNo.Value = data.No;
                cmbBranches.SelectedValue = data.BranchId;
                cmbClientName.SelectedValue = data.ClientId;

                txtNotes.Text = data.Notes;

                decimal currentCustomerDebits = await bus.GetCustomerDepits(data.ClientId);
                
                Depits = currentCustomerDebits + data.Value;

                txtRecievedFrom.Text = data.Value.removeZeros().ToString();

                decimal remainingDebits = Depits - data.Value;
                txtTotalDebits.Text = remainingDebits > 0 ? remainingDebits.removeZeros().ToString() : "0";

                txtRecievedFrom.ReadOnly = false;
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
                var bus = CreateClientsBusiness();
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

                LoadClientsForSelectedBranch();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranches, ex.Message));
            }
        }

        private void LoadClientsForSelectedBranch()
        {
            isBindingData = true;
            try
            {
                if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
                {
                    var clientsList = dropDownBusiness.LoadAllClients(branchId)?.ToList();

                    if (clientsList != null && clientsList.Any())
                    {
                        cmbClientName.DisplayMember = "Name";
                        cmbClientName.ValueMember = "Id";
                        cmbClientName.DataSource = clientsList;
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
                
                Depits = 0;
                txtTotalDebits.Text = "0";
                txtRecievedFrom.Text = "0";
                txtRecievedFrom.ReadOnly = true;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingClients, ex.Message));
            }
            finally
            {
                isBindingData = false;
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

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            //LoadClientsForSelectedBranch();
        }

        private async void cmbClientName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isBindingData) return;

            if (cmbClientName.SelectedValue != null && Guid.TryParse(cmbClientName.SelectedValue.ToString(), out _))
            {
                isBindingData = true;

                var bus = CreateClientsBusiness();
                string clientId = cmbClientName.SelectedValue.ToString();

                Depits = await bus.GetCustomerDepits(clientId);

                if (Depits <= 0)
                {
                    Depits = 0;
                    txtTotalDebits.Text = "0";
                    txtRecievedFrom.Text = "0";
                    txtRecievedFrom.ReadOnly = true;
                }
                else
                {
                    txtTotalDebits.Text = Depits.removeZeros().ToString();
                    txtRecievedFrom.Text = "0";
                    txtRecievedFrom.ReadOnly = false;
                }

                isBindingData = false;
            }
        }

        private void txtRecievedFrom_TextChanged(object sender, EventArgs e)
        {
            // تجنب التنفيذ أثناء ملء البيانات برمجياً
            if (isBindingData) return;

            string rawText = txtRecievedFrom.Text.Trim();

            // إذا كان الحقل فارغاً يتم وضع المديونية الكلية دون تصفير الحقل برمجياً لتجنب إرباك المستخدم
            if (string.IsNullOrEmpty(rawText))
            {
                txtTotalDebits.Text = Depits.removeZeros().ToString();
                return;
            }

            if (!decimal.TryParse(rawText, out decimal discountValue))
            {
                txtTotalDebits.Text = Depits.removeZeros().ToString();
                return;
            }

            decimal remainingDebits = Depits - discountValue;

            if (remainingDebits < 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.AmountExceedsTotalDebt, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                isBindingData = true;
                txtRecievedFrom.Text = Depits.removeZeros().ToString();
                txtTotalDebits.Text = "0";
                isBindingData = false;
            }
            else
            {
                txtTotalDebits.Text = remainingDebits.removeZeros().ToString();
            }
        }

        #endregion

    }
}