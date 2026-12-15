using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class frmDeliverAddEdit : Form
    {
        private UnitOfWork uow;
        UserBusiness userBusiness;
        private ImportantFunctions d;

        string locale = Program.currentBranch.Locale;

        public frmDeliverAddEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            d = new ImportantFunctions(uow);
            userBusiness = new UserBusiness(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            if (id != null)
                lblId.Text = id;

            this.Text = locale == "مصري" ? Messages.PilotStatus : Messages.DeliveryDriverStatus;

            if (!string.IsNullOrEmpty(lblId.Text))
            {
                lblState.Text = locale == "مصري" ? Messages.EditPilotData : Messages.EditDeliveryDriverData;
                this.Load += async (s, e) => await LoadData();
            }
            else
            {
                lblState.Text = locale == "مصري" ? Messages.AddPilotData : Messages.AddDeliveryDriverData;
                GetMaxNo();
            }

            // Validation
            txtIdNo.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtIdNo2.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtPhone1.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtPhone2.KeyPress += ImportantFunctions.textBox1_KeyPress;

            #region Load DropDowns

            LoadBranches();

            #endregion

        }
        
        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtIdNo.Text))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PleaseEnterData, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPhone1.Text.Length < 11)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvalidPhoneNumber, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new DeliveryDTO
            {
                Id = lblState.Text.Contains(Messages.EditKeyword) ? lblId.Text : null,
                DeliverName = txtName.Text,
                Phone1 = txtPhone1.Text,
                Phone2 = txtPhone2.Text,
                Address = txtAddress.Text,
                IdNumber = txtIdNo.Text,
                BirthDate = dtpOfBirth.Value,
                WarrantyIdNumber = txtIdNo2.Text,
                IdImage = ImgId.Image != null ? ImageToByteArray(ImgId.Image) : null,
                Image = imgProfile.Image != null ? ImageToByteArray(imgProfile.Image) : null,
                BranchId = (int)cmbBranches.SelectedValue
            };

            bool isEdit = !string.IsNullOrEmpty(dto.Id);

            btnSave.Enabled = false;

            try
            {
                var deliveryBusiness = CreateDeliveryBusiness();
                await deliveryBusiness.AddEditDeliverymanAsync(dto);
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    isEdit ? Messages.DataUpdatedSuccessfully
                           : (locale == "مصري" ? Messages.PilotAddedSuccessfully : Messages.DeliveryDriverAddedSuccessfully), Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information); 

                if (!isEdit)
                {
                    Reset();
                }
                else
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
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
                var deliveryBusiness = CreateDeliveryBusiness();
                var data = await deliveryBusiness.GetByIdAsync(lblId.Text);

                numNo.Value = data.No ?? 0;
                txtName.Text = data.DeliverName;
                txtPhone1.Text = data.Phone1;
                txtPhone2.Text = data.Phone2;
                txtAddress.Text = data.Address;
                txtIdNo.Text = data.IdNumber;
                txtIdNo2.Text = data.WarrantyIdNumber;

                cmbBranches.SelectedValue = data.BranchId;

                // تحويل التاريخ
                if (!string.IsNullOrEmpty(data.BirthDate))
                    dtpOfBirth.Value = DateTime.Parse(data.BirthDate);

                // الصور (من Db مباشرة لأن البيزنس مش بيرجعها)
                var cl = uow.db.tbl_deliverymen.FirstOrDefault(p => p.Id == lblId.Text);

                if (cl != null)
                {
                    ImgId.Image = byteArrayToImage(cl.de_idImage);
                    imgProfile.Image = byteArrayToImage(cl.de_image);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        public void Reset()
        {
            var deliveryBusiness = CreateDeliveryBusiness();

            deliveryBusiness.GetMaxDeliveryNoAsync();

            ImportantFunctions.emptyTextBoxes(panel2);

            txtAddress.Text = "";
            txtName.Focus();
            
            imgProfile.Image = null;
            ImgId.Image = null;
        }

        private void GetMaxNo()
        {
            var deliveryBusiness = CreateDeliveryBusiness();
            numNo.Value = deliveryBusiness.GetMaxDeliveryNoAsync();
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

        private DeliveryBusiness CreateDeliveryBusiness()
        {
            return new DeliveryBusiness(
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