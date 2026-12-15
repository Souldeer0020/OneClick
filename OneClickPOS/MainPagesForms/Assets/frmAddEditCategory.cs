using System;
using System.Windows.Forms;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickPOS.Data;

namespace OneClickPOS.Assets
{
    public partial class frmAddEditCategory : Form
    {
        private UnitOfWork uow;
        private AssetsBusiness assetsBusiness;
        private string categoryId = null;
        private bool isEdit = false;

        public frmAddEditCategory(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            assetsBusiness = new AssetsBusiness(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblTitle.ForeColor = ImportantFunctions.foreColor;

            // السماح بالأرقام فقط في خانة نسبة الإهلاك
            txtDepRate.KeyPress += ImportantFunctions.textBox1_KeyPress;

            categoryId = id;
            isEdit = !string.IsNullOrEmpty(id);

            if (isEdit)
            {
                lblTitle.Text = Messages.editAssetClassification;
                LoadCategoryData();
            }
            else
            {
                lblTitle.Text = Messages.addAssetClassification;
                txtCategoryCode.Text = "CAT-01";
            }
        }

        private async void LoadCategoryData()
        {
            try
            {
                var cat = await assetsBusiness.GetCategoryByIdAsync(categoryId);
                if (cat != null)
                {
                    txtCategoryCode.Text = cat.CategoryCode;
                    txtCategoryName.Text = cat.CategoryName;
                    txtDepRate.Text = cat.DefaultDepreciationRate.ToString("G29");
                    numLifeMonths.Value = cat.DefaultLifeMonths;
                    txtNotes.Text = cat.Notes;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.errorOccuredRetrievingClassificationdata + ex.Message, Messages.Warning , MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.enterClassificationName, Messages.Warning   , MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoryName.Focus();
                return;
            }

            decimal.TryParse(txtDepRate.Text.Trim(), out decimal depRate);

            var dto = new AssetCategoryDTO
            {
                Id = categoryId,
                CategoryCode = txtCategoryCode.Text.Trim(),
                CategoryName = txtCategoryName.Text.Trim(),
                DefaultDepreciationRate = depRate,
                DefaultLifeMonths = (int)numLifeMonths.Value,
                Notes = txtNotes.Text.Trim(),
                UserId = Program.CurrentUser.Id
            };

            try
            {
                await assetsBusiness.AddEditCategoryAsync(dto);

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SavedSuccessfully, Messages.Done, MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddEditCategory_Load(object sender, EventArgs e)
        {

        }
    }
}