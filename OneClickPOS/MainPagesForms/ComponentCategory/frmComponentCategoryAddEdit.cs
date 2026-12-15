using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace OneClickPOS.MainCodes
{
    public partial class frmComponentCategoryAddEdit : Form
    {
        private UnitOfWork uow;
        private string _id;

        public frmComponentCategoryAddEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            _id = id;

            panel1.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;

            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;

            if (!string.IsNullOrEmpty(_id))
            {
                lblState.Text = Messages.EditCategoryData;
                LoadData();
            }
            else
            {
                lblState.Text = Messages.AddCategoryData;
                GetMaxNo();
            }
        }

        #region Methods

        private async void LoadData()
        {
            try
            {
                var componentCategoryBusiness = CreateComponentCategoryBusiness();
                var item = await componentCategoryBusiness.GetByIdAsync(_id);

                numNo.Value = item.No ?? 0;
                txtName.Text = item.Name;
                txtDiscription.Text = item.Description;

                if (!string.IsNullOrWhiteSpace(item.ImagePath))
                {
                    var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", item.ImagePath);

                    if (File.Exists(path))
                    {
                        try
                        {
                            using (var img = System.Drawing.Image.FromFile(path))
                            {
                                pictureBox3.Image = new Bitmap(img);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(string.Format(Messages.errorLoadingImage,ex.Message));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
                this.Close();
            }
        }

        private void Reset()
        {
            var componentCategoryBusiness = CreateComponentCategoryBusiness();
            numNo.Value = componentCategoryBusiness.GetNextNo();

            ImportantFunctions.emptyTextBoxes(panel2);

            txtName.Clear();
            txtDiscription.Clear();
            pictureBox3.Image = null;

            txtName.Focus();
        }

        private void GetMaxNo()
        {
            var componentCategoryBusiness = CreateComponentCategoryBusiness();
            numNo.Value = componentCategoryBusiness.GetNextNo();
        }

        private ComponentCategoryBusiness CreateComponentCategoryBusiness()
        {
            return new ComponentCategoryBusiness(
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
            if (!ImportantFunctions.CheckValid(panel2))
                return;

            ImportantFunctions.ValidateTexts(this, errorProvider1);

            var dto = new ComponentCategoryDTO
            {
                Name = txtName.Text,
                Description = txtDiscription.Text
            };

            if (pictureBox3.Image != null && !string.IsNullOrEmpty(pictureBox3.ImageLocation))
            {
                dto.ImagePath = ImportantFunctions.SaveImage(pictureBox3.Image, pictureBox3.ImageLocation);
            }

            try
            {
                bool isEdit = !string.IsNullOrEmpty(_id);

                var componentCategoryBusiness = CreateComponentCategoryBusiness();
                await componentCategoryBusiness.AddEditAsync(dto, _id);

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    isEdit ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully,
                    Messages.Save,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                if (isEdit)
                    this.Close();
                else
                    Reset();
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

        private void btnAddPicture_Click(object sender, EventArgs e)
        {
            ImportantFunctions.UploadImage(pictureBox3);
        }

        #endregion

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
