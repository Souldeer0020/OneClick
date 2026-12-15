using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickPOS.Data;

namespace OneClickPOS.Assets
{
    public partial class frmAddEditAsset : Form
    {
        private UnitOfWork uow;
        private AssetsBusiness assetsBusiness;
        private ImportantFunctions d;

        private string assetId = null;
        private bool isEdit = false;
        private bool isInitialized = false; // لمنع تشغيل الأحداث أثناء التحميل الأولي

        public frmAddEditAsset(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            assetsBusiness = new AssetsBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblTitle.ForeColor = ImportantFunctions.foreColor;

            txtPurchaseCost.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtAdditionalCosts.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtSalvageValue.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtDepRate.KeyPress += ImportantFunctions.textBox1_KeyPress;

            assetId = id;
            isEdit = !string.IsNullOrEmpty(id);

            // استدعاء التحميل كـ async Task في حدث الـ Load لمنع تداخل الـ DbContext
            this.Load += FrmAddEditAsset_Load;
        }

        private async void FrmAddEditAsset_Load(object sender, EventArgs e)
        {
            await LoadLookupsAsync();

            if (isEdit)
            {
                lblTitle.Text = Messages.editFixedAsset;
                await LoadAssetDataAsync();
            }
            else
            {
                lblTitle.Text = Messages.addNewAsset;
                await LoadNextCodeAsync();
            }

            isInitialized = true; // السماح بعمل الأحداث بعد اكتمال التحميل تماماً
        }

        private async Task LoadLookupsAsync()
        {
            try
            {
                var categories = await assetsBusiness.GetAllCategoriesAsync(new PaginationDTO { Page = 1, PageSize = 1000 });

                // التأكد من ضبط DisplayMember و ValueMember قبل الـ DataSource
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "Id";
                cmbCategory.DataSource = categories.Data;
                cmbCategory.SelectedIndex = -1;

                cmbBranch.DisplayMember = "branch_name";
                cmbBranch.ValueMember = "Id";
                cmbBranch.DataSource = uow.db.tbl_branches.Where(p => p.SysK == Program.SysK).Select(p => new { p.Id, p.branch_name }).ToList();

                if (Program.currentBranch != null)
                    cmbBranch.SelectedValue = Program.currentBranch.Id;

                d.MoneySafes(ref cmbMoneySafe);

                var statuses = new[]
                {
                    new { Id = 1, Name = Messages.Working },
                    new { Id = 2, Name = Messages.underMaintainance },
                    new { Id = 3, Name = Messages.excludedSold },
                    new { Id = 4, Name = Messages.malfunctioned }
                };
                cmbStatus.DisplayMember = "Name";
                cmbStatus.ValueMember = "Id";
                cmbStatus.DataSource = statuses;
                cmbStatus.SelectedValue = 1;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.errorLoadingLists + ": " + ex.Message);
            }
        }

        private async Task LoadNextCodeAsync()
        {
            try
            {
                txtAssetCode.Text = await assetsBusiness.GetNextAssetCodeAsync();
            }
            catch
            {
                txtAssetCode.Text = "FA-0001";
            }
        }

        private async Task LoadAssetDataAsync()
        {
            try
            {
                var asset = await assetsBusiness.GetById(assetId);
                if (asset != null)
                {
                    txtAssetCode.Text = asset.AssetCode;
                    txtAssetName.Text = asset.AssetName;
                    cmbCategory.SelectedValue = asset.CategoryId;
                    cmbBranch.SelectedValue = asset.BranchId ?? 0;
                    dtpPurchaseDate.Value = asset.PurchaseDate;
                    dtpServiceStartDate.Value = asset.ServiceStartDate;

                    txtPurchaseCost.Text = asset.PurchaseCost.ToString("G29");
                    txtAdditionalCosts.Text = asset.AdditionalCosts.ToString("G29");
                    txtTotalCost.Text = asset.TotalCost.ToString("G29");
                    txtSalvageValue.Text = asset.SalvageValue.ToString("G29");

                    numLifeMonths.Value = asset.LifeMonths;
                    txtDepRate.Text = asset.DepreciationRate.ToString("G29");
                    cmbStatus.SelectedValue = asset.Status;
                    txtNotes.Text = asset.Notes;

                    if (!string.IsNullOrEmpty(asset.SafeId))
                    {
                        cbUseSafe.Checked = true;
                        cmbMoneySafe.SelectedValue = asset.SafeId;
                    }
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"{Messages.errorRetreivingAssetsData}: " + ex.Message);
            }
        }

        private void Cost_TextChanged(object sender, EventArgs e)
        {
            decimal.TryParse(txtPurchaseCost.Text.Trim(), out decimal purchase);
            decimal.TryParse(txtAdditionalCosts.Text.Trim(), out decimal additional);
            txtTotalCost.Text = (purchase + additional).ToString("G29");
        }

        private void numLifeMonths_ValueChanged(object sender, EventArgs e)
        {
            if (numLifeMonths.Value > 0)
            {
                decimal annualRate = (12m / numLifeMonths.Value) * 100m;
                txtDepRate.Text = Math.Round(annualRate, 2).ToString("G29");
            }
        }

        private async void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            // التحقق من أن الشاشة انتهت من التحميل وأنه ليس وضع تعديل وأن القيمة صالحة
            if (isInitialized && !isEdit && cmbCategory.SelectedValue != null)
            {
                string catId = cmbCategory.SelectedValue.ToString();
                var cat = await assetsBusiness.GetCategoryByIdAsync(catId);
                if (cat != null)
                {
                    if (cat.DefaultLifeMonths > 0)
                        numLifeMonths.Value = cat.DefaultLifeMonths;
                    if (cat.DefaultDepreciationRate > 0)
                        txtDepRate.Text = cat.DefaultDepreciationRate.ToString("G29");
                }
            }
        }

        private void cbUseSafe_CheckedChanged(object sender, EventArgs e)
        {
            cmbMoneySafe.Enabled = cbUseSafe.Checked;
            if (!cbUseSafe.Checked) cmbMoneySafe.SelectedIndex = -1;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAssetCode.Text))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.enterAssetCode, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAssetCode.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAssetName.Text))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.enterAssetName, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAssetName.Focus();
                return;
            }

            if (cmbCategory.SelectedValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.chooseClassification, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal.TryParse(txtPurchaseCost.Text.Trim(), out decimal purchaseCost);
            decimal.TryParse(txtAdditionalCosts.Text.Trim(), out decimal addCosts);
            decimal.TryParse(txtSalvageValue.Text.Trim(), out decimal salvage);
            decimal.TryParse(txtDepRate.Text.Trim(), out decimal depRate);

            var dto = new AssetDTO
            {
                Id = assetId,
                AssetCode = txtAssetCode.Text.Trim(),
                AssetName = txtAssetName.Text.Trim(),
                CategoryId = cmbCategory.SelectedValue.ToString(),
                BranchId = cmbBranch.SelectedValue != null ? (int?)Convert.ToInt32(cmbBranch.SelectedValue) : null,
                PurchaseDate = dtpPurchaseDate.Value.Date,
                ServiceStartDate = dtpServiceStartDate.Value.Date,
                PurchaseCost = purchaseCost,
                AdditionalCosts = addCosts,
                SalvageValue = salvage,
                DepreciationRate = depRate,
                LifeMonths = (int)numLifeMonths.Value,
                Status = Convert.ToInt32(cmbStatus.SelectedValue ?? 1),
                Notes = txtNotes.Text.Trim(),
                Session_Id = (string)Program.Session_Id,
                CreatedUserId = Program.CurrentUser.Id,
                LastActionUserId = Program.CurrentUser.Id
            };

            if (cbUseSafe.Checked && cmbMoneySafe.SelectedValue != null)
            {
                dto.safes = new System.Collections.Generic.List<SafesDTO>
                {
                    new SafesDTO { SafeId = cmbMoneySafe.SelectedValue.ToString() }
                };
            }

            try
            {
                await assetsBusiness.AddEditAssetAsync(dto, isEdit);

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SavedSuccessfully, Messages.Done, MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void frmAddEditAsset_Load_1(object sender, EventArgs e)
        {

        }

        private void panelBody_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}