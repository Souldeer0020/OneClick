using OneClickBusiness.Business;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.IO;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.PlayStation
{
    public partial class FrmImageAdd : DevExpress.XtraEditors.XtraForm
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        public string path = Directory.GetCurrentDirectory() + "/Images/";
        string _id;

        public FrmImageAdd(string id)
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            _id = id;

            GetData(id);
        }

        private void btnAddImage_Click(object sender, EventArgs e)
        {
            ImportantFunctions.UploadImage(pictureBox1);
        }

        #region Methods

        private async void GetData(string _id)
        {

            var bus = CreatePlayStatyionBusiness();

            var imagePath = await bus.GetDeviceImagePathAsync(_id);

            if (!string.IsNullOrEmpty(imagePath))
                pictureBox1.ImageLocation = path + imagePath;
        }
        
        private PlayStatyionBusiness CreatePlayStatyionBusiness()
        {
            return new PlayStatyionBusiness(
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

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null || string.IsNullOrEmpty(pictureBox1.ImageLocation))
            {
                XtraMessageBox.Show(
                    Messages.selectImageFirst,
                    Messages.Warning,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                var bus = CreatePlayStatyionBusiness();

                bool result = await bus.SaveDeviceImageAsync(
                    _id,
                    pictureBox1.Image,
                    pictureBox1.ImageLocation);

                if (result)
                {
                    XtraMessageBox.Show(
                        Messages.imageSavedSuccessfully,
                        Messages.Save,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnDeleteImage_Click(object sender, EventArgs e)
        {
            try
            {
                var bus = CreatePlayStatyionBusiness();

                bool result = await bus.DeleteDeviceImageAsync(_id);

                if (result)
                {
                    pictureBox1.Image = null;
                    pictureBox1.ImageLocation = null;

                    XtraMessageBox.Show(
                        Messages.imageDeletedSuccessfully,
                        Messages.Delete,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        #endregion

        private void FrmImageAdd_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}