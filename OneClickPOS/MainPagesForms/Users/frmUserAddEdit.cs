using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using OneClickData;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class frmAddUserEdit : Form
    {
        UnitOfWork uow;
        DropDownBusiness downBusiness;

        public frmAddUserEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            downBusiness = new DropDownBusiness(uow);
            
            panel1.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;

            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;

            cmbBranch.DisplayMember = "Name";
            cmbBranch.ValueMember = "Id";
            cmbBranch.DataSource = downBusiness.LoadBranches();

            if (id != null)
            {
                lblId.Text = id.ToString();
            }
            if (lblId.Text != "")
            {
                lblState.Text = Messages.EditUserData;
            }
            else
            {
                lblState.Text = Messages.AddUserData;
                GetMaxNo();
            }
            if (lblState.Text.Contains(Messages.EditKeyword))
            {
                GetData();
            }
        }

        #region Buttons

        private async void butnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Data.ImportantFunctions.CheckValid(panel2))
                    return;

                if (!Data.ImportantFunctions.ValidateTexts(panel2))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterAllFields, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // تجهيز DTO
                var dto = new UserDTO
                {
                    Name = txtFullName.Text,
                    username = txtUserName.Text,
                    Email = txtEmail.Text,
                    Pass = txtPassword.Text,
                    BranchId = Convert.ToInt32(cmbBranch.SelectedValue),
                    IsNewPassword = true
                };

                string id = lblState.Text.Contains(Messages.EditKeyword) ? lblId.Text : null;

                // استدعاء الدالة الموحدة

                var userBusiness = CreateUserBusiness();
                bool success = await userBusiness.AddEditUserAsync(dto, id);

                if (success)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        id != null ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully,
                        Messages.Save,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    if (id != null)
                        this.Close();
                    else
                        Reset();
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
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
            GetMaxNo();

            ImportantFunctions.emptyTextBoxes(panel2);
            txtFullName.Focus();
        }

        private async void GetData()
        {
            var userBusiness = CreateUserBusiness();

            var user = await userBusiness.GetByIdAsync(lblId.Text);

            numNo.Value = user.No ?? 0;
            txtFullName.Text = user.Name;
            txtEmail.Text = user.Email;
            txtUserName.Text = user.UserName;
            txtPassword.Text = Functions.Decrypt(user.Password);
            cmbBranch.SelectedValue = user.BranchId;
        }

        private void GetMaxNo()
        {
            var userBusiness = CreateUserBusiness();
            numNo.Value = userBusiness.GetNextNo();
        }
        
        private UserBusiness CreateUserBusiness()
        {
            return new UserBusiness(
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
