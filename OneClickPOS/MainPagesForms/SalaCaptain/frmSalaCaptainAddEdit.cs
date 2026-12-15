using OneClickBusiness.Business;
using DevExpress.XtraEditors;
using System.Threading.Tasks;
using OneClickBusiness.DTOS;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms.SalaCaptain
{
    public partial class frmSalaCaptainAddEdit : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        private ImportantFunctions d;

        private bool isEdit = false;

        public frmSalaCaptainAddEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            txtIdNo.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtIdNo2.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtPhone1.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtPhone2.KeyPress += ImportantFunctions.textBox1_KeyPress;

            #region Load DropDowns

            LoadBranches();

            cmbTableCategory.ValueMember = "Id";
            cmbTableCategory.DisplayMember = "Name";
            cmbTableCategory.DataSource = dropDownBusiness.LoadTableCategoryAsync();

            #endregion

            if (!string.IsNullOrEmpty(id))
            {
                lblId.Text = id;
                isEdit = true;
            }

            this.Load += async (s, e) =>
            {
                if (isEdit)
                    await LoadData();
                else
                    SetNextNumber();
            };
        }

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtIdNo.Text))
            {
                XtraMessageBox.Show(Messages.PleaseEnterData, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new SalaCaptainDTO
            {
                SalaCaptainName = txtName.Text,
                Phone1 = txtPhone1.Text,
                Phone2 = txtPhone2.Text,
                Address = txtAddress.Text,
                BirthDate = dtpOfBirth.Value,
                IdNumber = txtIdNo.Text,
                TableCategoryId = cmbTableCategory.SelectedValue?.ToString(),
                WarrantyIdNumber = txtIdNo2.Text,
                Image = imgProfile.Image != null ? ImageToByteArray(imgProfile.Image) : null,
                IdImage = ImgId.Image != null ? ImageToByteArray(ImgId.Image) : null,
                BranchId = (int)cmbBranches.SelectedValue
            };

            string id = isEdit ? lblId.Text : null;

            btnSave.Enabled = false;

            try
            {
                var bus = CreateSalaCaptainBusiness();

                bool success = await bus.AddEditSalaCaptainAsync(id, dto);

                if (success)
                {
                    XtraMessageBox.Show(isEdit ? Messages.DataUpdatedSuccessfully : Messages.CaptainAddedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (isEdit)
                        this.Close();
                    else
                        Reset();
                }
                else
                {
                    XtraMessageBox.Show(Messages.ErrorDuringSaving, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            ImportantFunctions.UploadImage(imgProfile);
        }

        private void btnImageId_Click(object sender, EventArgs e)
        {
            ImportantFunctions.UploadImage(ImgId);
        }

        #endregion

        #region Methods

        private async Task LoadData()
        {
            try
            {
                var bus = CreateSalaCaptainBusiness();

                var data = await bus.GetByIdAsync(lblId.Text);

                numNo.Value = Convert.ToDecimal(data.No);
                txtName.Text = data.SalaCaptainName;
                txtPhone1.Text = data.Phone1;
                txtPhone2.Text = data.Phone2;
                txtAddress.Text = data.Address;
                txtIdNo.Text = data.IdNumber;
                txtIdNo2.Text = data.WarrantyIdNumber;

                cmbBranches.SelectedValue = data.BranchId;

                if (!string.IsNullOrEmpty(data.BirthDate))
                    dtpOfBirth.Value = DateTime.Parse(data.BirthDate);
                
                var cl = uow.db.tbl_SalaCaptain.FirstOrDefault(p => p.Id == lblId.Text && p.SysK == uow.SysK && p.IsDeleted != true);

                if (cl != null)
                {
                    ImgId.Image = byteArrayToImage(cl.sc_idImage);
                    imgProfile.Image = byteArrayToImage(cl.sc_image);
                }

                cmbTableCategory.SelectedValue = data.HallId;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
        }

        private void SetNextNumber()
        {
            var bus = CreateSalaCaptainBusiness();
            numNo.Value = bus.GetNextCaptainNo();
        }

        public void Reset()
        {
            ImportantFunctions.emptyTextBoxes(panel2);

            txtAddress.Text = "";
            txtName.Focus();

            imgProfile.Image = null;
            ImgId.Image = null;

            SetNextNumber();
        }

        public byte[] ImageToByteArray(Image img)
        {
            using (var ms = new MemoryStream())
            {
                try { img.Save(ms, img.RawFormat); }
                catch { }
                return ms.ToArray();
            }
        }

        public Image byteArrayToImage(byte[] arr)
        {
            if (arr == null || arr.Length == 0)
                return null;

            using (var ms = new MemoryStream(arr))
            {
                try { return Image.FromStream(ms); }
                catch { return null; }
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

        private SalaCaptainBusiness CreateSalaCaptainBusiness()
        {
            return new SalaCaptainBusiness(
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
}