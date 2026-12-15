using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using Guna.UI.WinForms;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickData.Models;
using OneClickPOS.Auth;
using OneClickPOS.Data;

namespace OneClickPOS
{
    public partial class FrmSetting : XtraForm
    {
        #region Colors & Styling Constants

        private readonly Color activeTextColor = Color.FromArgb(66, 58, 170);
        private readonly Color normalTextColor = Color.FromArgb(90, 106, 133);
        private readonly Color customBorderColor = Color.FromArgb(220, 224, 235);
        private const float customBorderWidth = 1.2f;

        private const string ImagesFolderName = "Images";
        private const string LogoFileName = "logo";
        private const string HeaderFileName = "header";
        private static readonly string[] ImageExtensions = { ".png", ".jpg", ".jpeg", ".bmp" };

        #endregion

        #region Fields

        private int Company_Id = 0;
        private UnitOfWork _uow;
        private DropDownBusiness _dropDownBusiness;
        private ImportantFunctions _importantFunctions;

        private bool isNewBranch = false;
        private bool isNewStore = false;

        private bool isLogoDeleted = false;
        private bool isLogoUploaded = false;
        private bool isHeaderDeleted = false;
        private bool isHeaderUploaded = false;

        private bool _isLoadingGeneralData = false;

        #endregion

        #region Constructor

        public FrmSetting()
        {
            InitializeComponent();

            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.LookAndFeel.SetSkinStyle("DevExpress Style");

            this.Load += FrmSetting_Load;

            MustUseNumbersInText();
        }

        #endregion

        #region Factory Methods

        private static UnitOfWork CreateUnitOfWork()
        {
            return new UnitOfWork(
                Program.CS,
                Program.SysK,
                Program.Machine.Id,
                Program.sync,
                Program.pos,
                Program.CurrentUser != null ? Program.CurrentUser.Id : null,
                Program.currentBranch != null ? Program.currentBranch.Id : 0);
        }

        private TBusiness CreateBusiness<TBusiness>() where TBusiness : class
        {
            var uow = CreateUnitOfWork();
            var type = typeof(TBusiness);

            if (type == typeof(StoreBusiness))
                return new StoreBusiness(uow) as TBusiness;
            if (type == typeof(CompanyBusiness))
                return new CompanyBusiness(uow) as TBusiness;
            if (type == typeof(BranchBusiness))
                return new BranchBusiness(uow) as TBusiness;
            if (type == typeof(MachineSettingBusiness))
                return new MachineSettingBusiness(uow) as TBusiness;

            throw new InvalidOperationException($"Unknown business type: {type.Name}");
        }

        private void RefreshUnitOfWork()
        {
            _uow?.Dispose();
            _uow = CreateUnitOfWork();
            _dropDownBusiness = new DropDownBusiness(_uow);
            _importantFunctions = new ImportantFunctions(_uow);
        }

        #endregion

        #region Form Lifecycle Events

        private void FrmSetting_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyBorders();

                RefreshUnitOfWork();

                if (Program.currentCompany != null)
                {
                    Company_Id = Program.currentCompany.Id;
                }
                else
                {
                    var comp = _uow.db.tbl_Company.FirstOrDefault(x => x.IsDeleted != true && x.SysK == _uow.SysK)
                            ?? _uow.db.tbl_Company.FirstOrDefault();
                    if (comp != null)
                    {
                        Company_Id = comp.Id;
                        Program.currentCompany = comp;
                    }
                }

                if (Program.currentBranch == null && Company_Id > 0)
                {
                    Program.currentBranch = _uow.db.tbl_branches.FirstOrDefault(x => x.company_Id == Company_Id && x.IsDeleted != true);
                }

                CheckAndGet();

                EmptyBranchFields();
                EnableBranchFields(false);

                EmptyStoreFields();
                EnableStoreFields(false);

                //if (ConfigurationManager.AppSettings["Pos"]?.ToString() == "1")
                //{
                //    btnCompany.Visible = false;
                //    btnBranch.Visible = false;
                //    btnStore.Visible = false;
                //    btnGeneralSettings.Visible = false;
                //    btnSafeSettings.Checked = true;
                //    navigationFrame1.SelectedPage = pageSafeSettings;
                //}
            }
            catch (Exception ex)
            {
                ShowErrorMessage(Messages.ErrorLoadingSettings, ex);
            }
        }

        private void FrmSetting_FormClosing(object sender, FormClosingEventArgs e)
        {
            _uow?.Dispose();
        }

        private void CheckAndGet()
        {
            RefreshUnitOfWork();
            LoadCompanyData();
            LoadBranchesGrid();
            LoadBranchesForGeneralSettings();
            LoadOfferCategoriesDropdown();
            LoadLanguageDropdown();
            LoadGeneralBranchData(GetSelectedGeneralBranchId()); 
            LoadMachineSettings();
            LoadPrinterSettings();
        }

        #endregion

        #region Appearance & Styling

        private void ApplyBorders()
        {
            List<string> targetPanels = new List<string>
            {
                // المخازن
                "pnlStoreInfoHeader", "pnlStoreListHeader", "pnlStoreInfoCard", "pnlStoreListCard", "gunaElipsePanel5",
                // الفروع
                "pnlBranchInfoHeader", "pnlBranchListHeader", "pnlBranchInfoCard", "pnlBranchListCard", "gunaElipsePanel2",
                // الشركة
                "pnlCompanyInfoHeader", "pnlLogoHeader",
                "pnlCompanyInfoCard", "pnlLogoCard",
                "gunaElipsePanel1", "gunaElipsePanel6", "gunaElipsePanel14", "gunaElipsePanel15",
                // الإعدادات العامة
                "gunaElipsePanel7", "gunaElipsePanel9", "gunaElipsePanel10", "gunaElipsePanel11","gunaElipsePanel13",
                "gunaElipsePanel18", "gunaElipsePanel21", "gunaElipsePanel22", "gunaElipsePanel23", "gunaElipsePanel24",
                "gunaElipsePanel25", "gunaElipsePanel27", "gunaElipsePanel28", "gunaElipsePanel29", "gunaElipsePanel30",
                "gunaElipsePanel31", "gunaElipsePanel32", "gunaElipsePanel34", "gunaElipsePanel35", "gunaElipsePanel36",
                "gunaElipsePanel37", "gunaElipsePanel38", "gunaElipsePanel39", "gunaElipsePanel40", "gunaElipsePanel41",
                "gunaElipsePanel43", "gunaElipsePanel55", "gunaElipsePanel12", "gunaElipsePanel33", "gunaElipsePanel44",
                "gunaElipsePanel20", "panel1", "panel9"

            };

            ApplyBorderToPanels(this, targetPanels);
        }

        private void ApplyBorderToPanels(Control parent, List<string> panelNames)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (panelNames.Contains(ctrl.Name))
                {
                    ctrl.Paint -= CustomPanel_Paint;
                    ctrl.Paint += CustomPanel_Paint;
                    ctrl.Invalidate();
                }

                if (ctrl.HasChildren)
                {
                    ApplyBorderToPanels(ctrl, panelNames);
                }
            }
        }

        private void CustomPanel_Paint(object sender, PaintEventArgs e)
        {
            Control pnl = sender as Control;
            if (pnl == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int radius = 10;
            if (pnl is GunaElipsePanel gunaPanel)
            {
                radius = gunaPanel.Radius > 0 ? gunaPanel.Radius : 10;
            }

            Rectangle rect = new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1);

            using (GraphicsPath path = GetRoundedRectanglePath(rect, radius))
            using (Pen pen = new Pen(customBorderColor, customBorderWidth))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private GraphicsPath GetRoundedRectanglePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            if (diameter > rect.Width) diameter = rect.Width;
            if (diameter > rect.Height) diameter = rect.Height;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);

            path.CloseFigure();
            return path;
        }

        private void NavigationButton_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is CheckButton btn && btn.Checked)
            {
                btn.Appearance.BackColor = Color.FromArgb(232, 230, 255);
                btn.Appearance.ForeColor = activeTextColor;

                if (btn == btnCompany)
                {
                    navigationFrame1.SelectedPage = pageCompany;
                }
                else if (btn == btnBranch)
                {
                    navigationFrame1.SelectedPage = pageBranch;
                }
                else if (btn == btnStore)
                {
                    navigationFrame1.SelectedPage = pageStore;
                }
                else if (btn == btnGeneralSettings)
                {
                    navigationFrame1.SelectedPage = pageGeneralSettings;
                }
                else if (btn == btnSafeSettings)
                {
                    navigationFrame1.SelectedPage = pageSafeSettings;
                }
            }
            else if (sender is CheckButton uncheckBtn)
            {
                uncheckBtn.Appearance.BackColor = Color.Transparent;
                uncheckBtn.Appearance.ForeColor = normalTextColor;
            }
        }

        private void MustUseNumbersInText()
        {
            var numericTextBoxes = new[]
            {
                txtPhone, txtMobile, txtMobile2, txtBranchPhone,
                txtBranchMobile1, txtBranchMobile2, txtStorePhone, txtBillCopies,
                txtVatPercent, txtDiscountPercent, txtChargingCost, txtServicePercent,
                txtStartCodeOfWeightBarcode
            };

            foreach (var tb in numericTextBoxes)
            {
                if (tb != null)
                {
                    tb.KeyPress += ImportantFunctions.textBox1_KeyPress;
                }
            }
        }

        #endregion

        #region Main Save & Cancel

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (navigationFrame1.SelectedPage == pageCompany)
            {
                await SaveCompanyData();
            }
            else if (navigationFrame1.SelectedPage == pageBranch)
            {
                await SaveBranchData();
            }
            else if (navigationFrame1.SelectedPage == pageStore)
            {
                await SaveStoreData();
            }
            else if (navigationFrame1.SelectedPage == pageGeneralSettings || navigationFrame1.SelectedPage == pageSafeSettings)
            {
                await SaveGeneralAndMachineSettings();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Company Tab Operations

        private void LoadCompanyData()
        {
            var company = _uow.db.tbl_Company.FirstOrDefault(x => x.IsDeleted != true && x.SysK == _uow.SysK)
                       ?? _uow.db.tbl_Company.FirstOrDefault();
            if (company == null) return;

            Company_Id = company.Id;

            txtCompanyName.Text = company.branch_name ?? "";
            txtAddress.Text = company.branch_address ?? "";
            txtPhone.Text = company.branch_phone ?? "";
            txtMobile.Text = company.branch_mobile ?? "";
            txtMobile2.Text = company.branch_mobile2 ?? "";
            txtEmail.Text = company.email ?? "";
            txtManager.Text = company.branch_manager ?? "";

            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ImagesFolderName);

            string logoPath = GetImagePath(company.LogoUrl, imagesFolder, LogoFileName);
            picLogo.Image = LoadImageSafely(logoPath);

            string headerPath = GetImagePath(company.HeaderSlideUrl, imagesFolder, HeaderFileName);
            picHeader.Image = LoadImageSafely(headerPath);

            SetComboEditValue(cmbCatOffers, company.DefaultCategoryId);

            isLogoDeleted = false;
            isLogoUploaded = false;
            isHeaderDeleted = false;
            isHeaderUploaded = false;
        }

        private async Task SaveCompanyData()
        {
            if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                XtraMessageBox.Show(Messages.EnterCompanyName, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string relativeLogoPath = null;
                string relativeHeaderPath = null;

                if (isLogoUploaded && picLogo.Image != null)
                {
                    relativeLogoPath = await SaveLogoImageAsync();
                }
                else if (!isLogoDeleted && picLogo.Image != null)
                {
                    var currentComp = _uow.db.tbl_Company.AsNoTracking().FirstOrDefault(x => x.Id == Company_Id);
                    relativeLogoPath = currentComp?.LogoUrl;
                }

                if (isHeaderUploaded && picHeader.Image != null)
                {
                    relativeHeaderPath = await SaveHeaderImageAsync();
                }
                else if (!isHeaderDeleted && picHeader.Image != null)
                {
                    var currentComp = _uow.db.tbl_Company.AsNoTracking().FirstOrDefault(x => x.Id == Company_Id);
                    relativeHeaderPath = currentComp?.HeaderSlideUrl;
                }

                var dto = new CompanyDTO
                {
                    Name = txtCompanyName.Text,
                    Address = txtAddress.Text,
                    Phone = txtPhone.Text,
                    Mobile1 = txtMobile.Text,
                    Mobile2 = txtMobile2.Text,
                    Email = txtEmail.Text,
                    Manager = txtManager.Text,
                    LogoUrl = relativeLogoPath,
                    HeaderSlideUrl = relativeHeaderPath,
                    DefaultCategoryId = GetComboEditValue(cmbCatOffers)
                };

                var companyBusiness = CreateBusiness<CompanyBusiness>();
                await companyBusiness.AddOrUpdateCompanyAsync(dto);

                var comp = await _uow.db.tbl_Company.FirstOrDefaultAsync(x => x.Id == Company_Id);
                if (comp != null)
                {
                    if (isLogoDeleted)
                    {
                        comp.logo = null;
                        comp.LogoUrl = null;

                        string imagesFolder = EnsureImagesFolderExists();
                        string logoPath = Path.Combine(imagesFolder, $"{LogoFileName}.png");
                        if (File.Exists(logoPath))
                        {
                            try { File.Delete(logoPath); } catch { }
                        }
                    }
                    else if (!string.IsNullOrEmpty(relativeLogoPath))
                    {
                        comp.LogoUrl = relativeLogoPath;
                    }
                    if (isHeaderDeleted)
                    {
                        comp.HeaderSlideUrl = null;

                        string imagesFolder = EnsureImagesFolderExists();
                        string headerPath = Path.Combine(imagesFolder, $"{HeaderFileName}.png");
                        if (File.Exists(headerPath))
                        {
                            try { File.Delete(headerPath); } catch { }
                        }
                    }
                    else if (!string.IsNullOrEmpty(relativeHeaderPath))
                    {
                        comp.HeaderSlideUrl = relativeHeaderPath;
                    }

                    await _uow.db.SaveChangesAsync();
                }

                isLogoDeleted = false;
                isLogoUploaded = false;
                isHeaderDeleted = false;
                isHeaderUploaded = false;

                Program.currentCompany = _uow.db.tbl_Company.FirstOrDefault(x => x.IsDeleted != true);

                ShowSuccessMessage(Messages.CompanyDataSavedSuccessfully);
                CheckAndGet();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(Messages.ErrorSavingCompanyData, ex);
            }
        }

        private void btnUploadLogo_Click(object sender, EventArgs e)
        {
            if (UploadImage(picLogo, openFileDialog1))
            {
                isLogoUploaded = true;
                isLogoDeleted = false;
            }
        }

        private void btnUploadHeader_Click(object sender, EventArgs e)
        {
            if (UploadImage(picHeader, openFileDialog2))
            {
                isHeaderUploaded = true;
                isHeaderDeleted = false;
            }
        }

        private bool UploadImage(PictureBox pictureBox, OpenFileDialog dialog)
        {
            if (dialog.ShowDialog() != DialogResult.OK || string.IsNullOrEmpty(dialog.FileName))
            {
                XtraMessageBox.Show(Messages.PleaseSelectFile, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            pictureBox.Image?.Dispose();
            using (var temp = Image.FromFile(dialog.FileName))
            {
                pictureBox.Image = new Bitmap(temp);
            }
            return true;
        }

        private void btnDeleteLogo_Click(object sender, EventArgs e)
        {
            if (picLogo.Image != null)
            {
                picLogo.Image?.Dispose();
                picLogo.Image = null;
                isLogoDeleted = true;
                isLogoUploaded = false;
            }
        }

        private void btnDeleteHeader_Click(object sender, EventArgs e)
        {
            if (picHeader.Image != null)
            {
                picHeader.Image?.Dispose();
                picHeader.Image = null;
                isHeaderDeleted = true;
                isHeaderUploaded = false;
            }
        }

        private async Task<string> SaveLogoImageAsync()
        {
            if (picLogo.Image == null)
                return null;

            string imagesFolder = EnsureImagesFolderExists();
            string logoPath = Path.Combine(imagesFolder, $"{LogoFileName}.png");

            byte[] logoData = ConvertImageToBytes(picLogo.Image);
            await Task.Run(() => File.WriteAllBytes(logoPath, logoData));

            return Path.Combine(ImagesFolderName, $"{LogoFileName}.png");
        }

        private async Task<string> SaveHeaderImageAsync()
        {
            if (picHeader.Image == null)
                return null;

            string imagesFolder = EnsureImagesFolderExists();
            string headerPath = Path.Combine(imagesFolder, $"{HeaderFileName}.png");

            byte[] headerData = ConvertImageToBytes(picHeader.Image);
            await Task.Run(() => File.WriteAllBytes(headerPath, headerData));

            return Path.Combine(ImagesFolderName, $"{HeaderFileName}.png");
        }

        #endregion

        #region Branch Tab Operations

        private void LoadBranchesGrid()
        {
            RefreshUnitOfWork();
            dgvBranchesInfo.AutoGenerateColumns = false;
            var list = _uow.db.tbl_branches
                .Where(p => p.company_Id == Company_Id && p.SysK == _uow.SysK && p.IsDeleted != true)
                .Select(x => new { x.Id, x.branch_name, x.branch_manager })
                .ToList();

            dgvBranchesInfo.DataSource = list;

            LoadBranchDropdownForStores();
        }

        private void txtSearchBranches_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearchBranches.Text.Trim().ToLower();
            var list = _uow.db.tbl_branches
                .Where(p => p.company_Id == Company_Id && p.SysK == _uow.SysK && p.IsDeleted != true &&
                            (p.branch_name.ToLower().Contains(search) || p.branch_manager.ToLower().Contains(search)))
                .Select(x => new { x.Id, x.branch_name, x.branch_manager })
                .ToList();

            dgvBranchesInfo.DataSource = list;
        }

        private void btnNewBranch_Click(object sender, EventArgs e)
        {
            isNewBranch = true;
            EmptyBranchFields();
            EnableBranchFields(true);
            txtBranchName.Focus();
        }

        private void btnEditBranch_Click(object sender, EventArgs e)
        {
            if (dgvBranchesInfo.CurrentRow == null) return;
            isNewBranch = false;
            EnableBranchFields(true);
            dgvBranchesInfo_SelectionChanged(null, null);
        }

        private async void btnDeleteBranch_Click(object sender, EventArgs e)
        {
            if (dgvBranchesInfo.CurrentRow == null) return;
            if (!ConfirmDelete(Messages.BranchLabel)) return;

            try
            {
                int branchId = GetSelectedBranchId();
                var branchBusiness = CreateBusiness<BranchBusiness>();
                await branchBusiness.DeleteBranchAsync(branchId);
                LoadBranchesGrid();
                EmptyBranchFields();
                EnableBranchFields(false);
                ShowSuccessMessage(Messages.BranchDeletedSuccessfully);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(Messages.ErrorDeletingBranch, ex);
            }
        }

        private void dgvBranchesInfo_SelectionChanged(object sender, EventArgs e)
        {
            if (isNewBranch || dgvBranchesInfo.CurrentRow == null || dgvBranchesInfo.CurrentRow.Index < 0) return;

            try
            {
                var cellVal = dgvBranchesInfo.CurrentRow.Cells[0].Value;
                if (cellVal == null || !int.TryParse(cellVal.ToString(), out int branchId)) return;

                var branch = _uow.db.tbl_branches.FirstOrDefault(p => p.Id == branchId);
                if (branch == null) return;

                txtBranchName.Text = branch.branch_name ?? "";
                txtBranchAddress.Text = branch.branch_address ?? "";
                txtBranchPhone.Text = branch.branch_phone ?? "";
                txtBranchMobile1.Text = branch.branch_mobile ?? "";
                txtBranchMobile2.Text = branch.branch_mobile2 ?? "";
                txtBranchEmail.Text = branch.email ?? "";
                txtBranchManager.Text = branch.branch_manager ?? "";
            }
            catch (Exception ex)
            {
                LogError("Error selecting branch", ex);
            }
        }

        private async Task SaveBranchData()
        {
            if (string.IsNullOrWhiteSpace(txtBranchName.Text))
            {
                XtraMessageBox.Show(Messages.EnterBranchName, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool isEdit = !isNewBranch;
                int currentId = isEdit ? GetSelectedBranchId() : 0;

                var dto = new BranchDTO
                {
                    Id = currentId,
                    Name = txtBranchName.Text,
                    Address = txtBranchAddress.Text,
                    Email = txtBranchEmail.Text,
                    Mobile1 = txtBranchMobile1.Text,
                    Mobile2 = txtBranchMobile2.Text,
                    Phone = txtBranchPhone.Text,
                    Manager = txtBranchManager.Text,
                    UseEMenu = false,
                    companyId = Company_Id
                };

                var branchBusiness = CreateBusiness<BranchBusiness>();
                await branchBusiness.AddEditBranchAsync(dto, isEdit);

                isNewBranch = false;
                LoadBranchesGrid();
                UpdateCurrentBranch(dto.Id, isEdit);
                EnableBranchFields(false);

                int targetId = isEdit ? currentId : (Program.currentBranch?.Id ?? 0);
                SelectRowById(dgvBranchesInfo, targetId.ToString());
                dgvBranchesInfo_SelectionChanged(null, null);

                ShowSuccessMessage(Messages.BranchSavedSuccessfully);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(Messages.ErrorSavingBranch, ex);
            }
        }

        private int GetSelectedBranchId()
        {
            if (dgvBranchesInfo.CurrentRow == null || dgvBranchesInfo.CurrentRow.Cells[0].Value == null)
                throw new InvalidOperationException(Messages.BranchNotSelected);
            return Convert.ToInt32(dgvBranchesInfo.CurrentRow.Cells[0].Value);
        }

        private void EmptyBranchFields()
        {
            txtBranchName.Text = "";
            txtBranchAddress.Text = "";
            txtBranchPhone.Text = "";
            txtBranchMobile1.Text = "";
            txtBranchMobile2.Text = "";
            txtBranchEmail.Text = "";
            txtBranchManager.Text = "";
        }

        private void EnableBranchFields(bool enable)
        {
            txtBranchName.Enabled = enable;
            txtBranchAddress.Enabled = enable;
            txtBranchPhone.Enabled = enable;
            txtBranchMobile1.Enabled = enable;
            txtBranchMobile2.Enabled = enable;
            txtBranchEmail.Enabled = enable;
            txtBranchManager.Enabled = enable;
        }

        private void UpdateCurrentBranch(int branchId, bool isEdit)
        {
            RefreshUnitOfWork();
            Program.currentBranch = isEdit
                ? _uow.db.tbl_branches.FirstOrDefault(x => x.Id == branchId)
                : _uow.db.tbl_branches.OrderByDescending(x => x.CreatedDate)
                    .FirstOrDefault(x => x.company_Id == Company_Id);
        }

        private void RefreshCurrentBranch(int branchId)
        {
            using (var refreshUow = CreateUnitOfWork())
            {
                Program.currentBranch = refreshUow.db.tbl_branches
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Id == branchId);
            }
        }

        #endregion

        #region Store Tab Operations

        private void LoadBranchDropdownForStores()
        {
            cmbBranchName.Properties.Items.Clear();
            var branches = _uow.db.tbl_branches
                .Where(p => p.company_Id == Company_Id && p.SysK == _uow.SysK && p.IsDeleted != true)
                .Select(x => new { x.Id, x.branch_name })
                .ToList();

            foreach (var b in branches)
            {
                cmbBranchName.Properties.Items.Add(new ComboItem(b.branch_name, b.Id));
            }

            if (cmbBranchName.Properties.Items.Count > 0)
            {
                int defaultBranchId = Program.currentBranch != null ? Program.currentBranch.Id : branches[0].Id;
                SetComboEditValue(cmbBranchName, defaultBranchId);
                LoadStoresForSelectedBranch();
            }
        }

        private void cmbBranchName_Properties_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStoresForSelectedBranch();
        }

        private void LoadStoresForSelectedBranch()
        {
            RefreshUnitOfWork();
            dgvStoresInfo.AutoGenerateColumns = false;
            string branchIdVal = GetComboEditValue(cmbBranchName);
            if (int.TryParse(branchIdVal, out int branchId))
            {
                var stores = _uow.db.tbl_stores
                    .Where(p => p.branch_id == branchId && p.IsDeleted != true)
                    .Select(x => new { x.Id, x.store_name, x.store_resident })
                    .ToList();

                dgvStoresInfo.DataSource = stores;
            }
            else
            {
                dgvStoresInfo.DataSource = null;
            }
        }

        private void txtSearchStores_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearchStores.Text.Trim().ToLower();
            string branchIdVal = GetComboEditValue(cmbBranchName);
            if (int.TryParse(branchIdVal, out int branchId))
            {
                var stores = _uow.db.tbl_stores
                    .Where(p => p.branch_id == branchId && p.IsDeleted != true &&
                                (p.store_name.ToLower().Contains(search) || p.store_resident.ToLower().Contains(search)))
                    .Select(x => new { x.Id, x.store_name, x.store_resident })
                    .ToList();

                dgvStoresInfo.DataSource = stores;
            }
        }

        private void btnNewStore_Click(object sender, EventArgs e)
        {
            isNewStore = true;
            EmptyStoreFields();
            EnableStoreFields(true);
            txtStoreName.Focus();
        }

        private void btnEditStore_Click(object sender, EventArgs e)
        {
            if (dgvStoresInfo.CurrentRow == null) return;
            isNewStore = false;
            EnableStoreFields(true);
            dgvStoresInfo_SelectionChanged(null, null);
        }

        private async void btnDeleteStore_Click(object sender, EventArgs e)
        {
            if (dgvStoresInfo.CurrentRow == null) return;
            if (!ConfirmDelete(Messages.Store)) return;

            try
            {
                string storeId = dgvStoresInfo.CurrentRow.Cells[0].Value?.ToString();
                if (string.IsNullOrEmpty(storeId)) return;

                var storeBusiness = CreateBusiness<StoreBusiness>();
                await storeBusiness.DeleteStoreAsync(storeId);
                LoadStoresForSelectedBranch();
                EmptyStoreFields();
                EnableStoreFields(false);
                ShowSuccessMessage(Messages.StoreDeletedSuccessfully);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(Messages.ErrorDeletingStore, ex);
            }
        }

        private void dgvStoresInfo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvStoresInfo_SelectionChanged(sender, e);
        }

        private void dgvStoresInfo_SelectionChanged(object sender, EventArgs e)
        {
            if (isNewStore || dgvStoresInfo.CurrentRow == null || dgvStoresInfo.CurrentRow.Index < 0) return;

            try
            {
                var cellVal = dgvStoresInfo.CurrentRow.Cells[0].Value;
                if (cellVal == null) return;
                string storeId = cellVal.ToString();

                var store = _uow.db.tbl_stores.FirstOrDefault(p => p.Id == storeId);
                if (store == null) return;

                txtStoreName.Text = store.store_name ?? "";
                txtStoreAddress.Text = store.store_address ?? "";
                txtStorePhone.Text = store.store_phone ?? "";
                txtStoreResident.Text = store.store_resident ?? "";
            }
            catch (Exception ex)
            {
                LogError("Error selecting store", ex);
            }
        }

        private async Task SaveStoreData()
        {
            if (string.IsNullOrWhiteSpace(txtStoreName.Text))
            {
                XtraMessageBox.Show(Messages.EnterStoreName, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string branchIdVal = GetComboEditValue(cmbBranchName);
            if (!int.TryParse(branchIdVal, out int branchId))
            {
                XtraMessageBox.Show(Messages.SelectStoreBranch, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool isEdit = !isNewStore;
                string currentStoreId = isEdit && dgvStoresInfo.CurrentRow != null
                    ? dgvStoresInfo.CurrentRow.Cells[0].Value?.ToString()
                    : null;

                var dto = new StoreDTO
                {
                    Id = currentStoreId,
                    Name = txtStoreName.Text,
                    Address = txtStoreAddress.Text,
                    Phone = txtStorePhone.Text,
                    StoreResident = txtStoreResident.Text,
                    branch_id = branchId
                };

                var storeBusiness = CreateBusiness<StoreBusiness>();
                await storeBusiness.AddEditStoreAsync(dto, isEdit);

                isNewStore = false;
                LoadStoresForSelectedBranch();
                EnableStoreFields(false);

                if (isEdit && !string.IsNullOrEmpty(currentStoreId))
                {
                    SelectRowById(dgvStoresInfo, currentStoreId);
                }
                else if (dgvStoresInfo.Rows.Count > 0)
                {
                    int lastIndex = dgvStoresInfo.Rows.Count - 1;
                    dgvStoresInfo.ClearSelection();
                    dgvStoresInfo.Rows[lastIndex].Selected = true;
                    dgvStoresInfo.CurrentCell = dgvStoresInfo.Rows[lastIndex].Cells[1];
                }
                dgvStoresInfo_SelectionChanged(null, null);

                ShowSuccessMessage(Messages.StoreSavedSuccessfully);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(Messages.ErrorSavingStore, ex);
            }
        }

        private void EmptyStoreFields()
        {
            txtStoreName.Text = "";
            txtStoreAddress.Text = "";
            txtStorePhone.Text = "";
            txtStoreResident.Text = "";
        }

        private void EnableStoreFields(bool enable)
        {
            txtStoreName.Enabled = enable;
            txtStoreAddress.Enabled = enable;
            txtStorePhone.Enabled = enable;
            txtStoreResident.Enabled = enable;
        }

        private static void SelectRowById(DataGridView dgv, string id)
        {
            if (string.IsNullOrEmpty(id) || dgv.Rows.Count == 0) return;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[0].Value?.ToString() == id)
                {
                    dgv.ClearSelection();
                    row.Selected = true;

                    var firstVisibleCell = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
                    if (firstVisibleCell != null)
                    {
                        dgv.CurrentCell = firstVisibleCell;
                    }
                    break;
                }
            }
        }

        #endregion

        #region General & Machine/Safe Settings Operations

        private void LoadStoreDropdownsForGeneralSettings()
        {
            cmbSaleStores.Properties.Items.Clear();
            cmbPurchaseStore.Properties.Items.Clear();

            if (Program.currentBranch == null) return;

            var stores = _uow.db.tbl_stores
                .Where(p => p.branch_id == Program.currentBranch.Id && p.IsDeleted != true)
                .Select(x => new { x.Id, x.store_name })
                .ToList();

            foreach (var st in stores)
            {
                cmbSaleStores.Properties.Items.Add(new ComboItem(st.store_name, st.Id));
                cmbPurchaseStore.Properties.Items.Add(new ComboItem(st.store_name, st.Id));
            }
        }

        private void LoadOfferCategoriesDropdown()
        {
            cmbCatOffers.Properties.Items.Clear();
            var categories = _dropDownBusiness.LoadCategories();
            foreach (var cat in categories)
            {
                cmbCatOffers.Properties.Items.Add(new ComboItem(cat.Name, cat.Id));
            }
        }

        private void LoadLanguageDropdown()
        {
            if (cmbLang.Properties.Items.Count == 0)
            {
                cmbLang.Properties.Items.AddRange(new object[] { "ar-EG", "en-US" });
            }
        }

        private void LoadBranchSettings()
        {
            if (Program.currentBranch == null) return;
            var branch = _uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);
            if (branch == null) return;

            txtVatPercent.Text = (branch.VatPercent ?? 0).ToString();
            txtDiscountPercent.Text = (branch.DiscountPercent ?? 0).ToString();
            txtChargingCost.Text = (branch.ChargingCost ?? 0).ToString();
            txtServicePercent.Text = (branch.ServecePercent ?? 0).ToString();
            txtCurruncy.Text = branch.LogoUrl ?? Messages.EgyptianPound;
            txtWhatsNo.Text = branch.WhatsappNo ?? "";
            cmbLang.Text = branch.Locale ?? "ar-EG";

            BindBranchCheckBoxes(branch);
            SetTimeControls(branch);
            LoadProfitCostMethodRadio(branch.Id);

            SetComboEditValue(cmbSaleStores, branch.SaleStoreId);
            SetComboEditValue(cmbPurchaseStore, branch.PurchaseStoreId);
        }

        private void LoadProfitCostMethodRadio(int branchId)
        {
            try
            {
                int method = _uow.db.Database.SqlQuery<int?>(
                    "SELECT ISNULL(ProfitCostMethod, 1) FROM tbl_branches WHERE Id = @p0 AND SysK = @p1",
                    branchId, _uow.SysK).FirstOrDefault() ?? 1;

                if (method == 2)
                    rdbProfitFIFO.Checked = true;
                else if (method == 3)
                    rdbLIFO.Checked = true;
                else
                    rdbAverageProfit.Checked = true;
            }
            catch
            {
                rdbAverageProfit.Checked = true;
            }
        }

        private int GetSelectedProfitCostMethod()
        {
            if (rdbProfitFIFO.Checked) return 2;
            if (rdbLIFO.Checked) return 3;
            return 1; // rdbAverageProfit
        }

        private void BindBranchCheckBoxes(tbl_branches branch)
        {
            cbIsCountPerSession.Checked = branch.IsCountPerSession ?? false;
            cbAlwaysShowCategoriesinSaleScreen.Checked = branch.AlwaysShowCategoriesinSaleScreen ?? false;
            cbUseSameProductMultiTimsInSaleBill.Checked = branch.UseSameProductMultiTimsInSaleBill ?? false;
            CBCountBySessionOnly.Checked = branch.CountIsSessionNotTimes ?? false;
            cbShowPaymentScreen.Checked = branch.ShowPaymentScreen ?? true;
            cbShowVisa.Checked = branch.ShowVisaPayment ?? false;
            cbShowPaymentType.Checked = branch.ShowPaymentType ?? false;
            cbShowTotalSession.Checked = branch.ShowSessionTotal ?? false;
            cbPointsActive.Checked = branch.PointsActive ?? false;
            cbCaptinOrderNotRecieveBoon.Checked = branch.CaptinOrderNotRecieveBoon ?? false;
            cbSaleBySession.Checked = branch.SalesBySession ?? false;
            cbIsSaleCash.Checked = !branch.IsSaleCash ?? false;
            cbShowPriceAfterVat.Checked = branch.ShowPriceAfterVat ?? false;
            CbNoSessions.Checked = branch.UseOneSession ?? false;
            cbUseMoneySafesWhileSalling.Checked = branch.UseMoneySafeWhileSaleing ?? false;
            cbNoTrxWithOutMoneySafe.Checked = branch.MustUseMoneySafeForTrx ?? false;
            cbNoTrxWithOutMoneySafe.Enabled = cbUseMoneySafesWhileSalling.Checked;
            cbUseNumbersForNotes.Checked = branch.UseNumbersForNotes ?? false;
        }

        private void SetTimeControls(tbl_branches branch)
        {
            dtpTimeStart.Value = branch.DayStartTime.HasValue
                ? CreateDateTimeFromTimeSpan(branch.DayStartTime.Value)
                : DateTime.Now.Date;

            dtpTimeENd.Value = branch.DayEndTime.HasValue
                ? CreateDateTimeFromTimeSpan(branch.DayEndTime.Value)
                : DateTime.Now.Date.AddSeconds(-1);
        }

        private static DateTime CreateDateTimeFromTimeSpan(TimeSpan time)
        {
            return new DateTime(2021, 1, 1, time.Hours, time.Minutes, time.Seconds);
        }

        private void LoadMachineSettings()
        {
            var machine = _uow.db.tbl_cashier_machines.FirstOrDefault(p => p.Id == Program.Machine.Id);
            if (machine == null) return;

            txtBillCopies.Text = (Program.Machine.BillCopies ?? 1).ToString();

            if (cmbBackUpIndex.Properties.Items.Count == 0)
                cmbBackUpIndex.Properties.Items.AddRange(new object[] { Messages.BackupOnClose, Messages.BackupDaily, Messages.BackupWeekly, Messages.BackupMonthly, Messages.BackupNever });
            cmbBackUpIndex.SelectedIndex = Program.Machine.BackupIndex ?? 3;

            txtBackupPath.Text = Program.Machine.BackupPath ?? "";
            txtStartCodeOfWeightBarcode.Text = Program.Machine.WeighBalanceStartCode ?? "";
            txtBillNotes.Text = machine.BillNotes ?? "";

            if (cmbBarcodeType.Properties.Items.Count == 0)
                cmbBarcodeType.Properties.Items.AddRange(new object[] { Messages.BarcodeTotal, Messages.BarcodeWeight });

            cmbBarcodeType.SelectedIndex = (Program.Machine.WeightBarcodeUsingTotal ?? true) ? 0 : 1;

            if (machine.BarcodeSize.HasValue && machine.BarcodeSize.Value >= 0 && machine.BarcodeSize.Value < cmbBarcodeSize.Properties.Items.Count)
                cmbBarcodeSize.SelectedIndex = machine.BarcodeSize.Value;
            else if (cmbBarcodeSize.Properties.Items.Count > 0)
                cmbBarcodeSize.SelectedIndex = 0;

            BindMachineCheckBoxes();
        }

        private void BindMachineCheckBoxes()
        {
            cbShowTikwayClientName.Checked = Program.Machine.ShowTikwayClient ?? false;
            cbShowbigPicture.Checked = Program.Machine.ProductBigPicture ?? false;
            cbShowProductPicture.Checked = Program.Machine.ShowProductPicture ?? false;
            cbUseSmallSizeInTableViewer.Checked = Program.Machine.UseSmallTableView ?? false;
            cbShowCategoryIcon.Checked = Program.Machine.ShowCategoryImage ?? false;
            cbAutoFinishTakeaway.Checked = Program.Machine.AutoFinishTakeaway ?? false;
            cbAutoFinishDelivery.Checked = Program.Machine.AutoFinishDelivery ?? false;
            cbAutoPrintTakeaway.Checked = Program.Machine.AutoPrintTakeaway ?? false;
            chShowItemDiscount.Checked = Program.Machine.ShowItemDiscountInSaleScreen ?? false;
            cbSaleByStoreBalance.Checked = Program.Machine.SaleByStoreBalance ?? false;
            cbUseBillType.Checked = Program.Machine.UseBillTypeInDailyCounts ?? false;
            cbIsdelivery.Checked = Program.Machine.IsDeliveryPrinter ?? false;
            cbAutoFinishSala.Checked = Program.Machine.AutoFinshSalaOreder ?? false;

            btnUpdateEMenu.Visible = Program.currentBranch != null && Program.currentBranch.UsingEMenu == true;
        }

        private void LoadPrinterSettings()
        {
            try
            {
                var machine = _uow.db.tbl_cashier_machines.FirstOrDefault(p => p.Id == Program.Machine.Id);
                if (machine == null) return;

                cmbReciveBoon.SelectedIndex = machine.Print_Usage == true ? 0 : 1;
                cmbKitBoon.SelectedIndex = machine.PrintKitchen == true ? 0 : 1;

                LoadInstalledPrinters();

                SetPrinterSelection(cmbRecietPrinters, machine.Reciept_Printer_Name);
                SetPrinterSelection(cmbBoonPrinter, machine.KitchenPrinter);
                SetPrinterSelection(cmbRecivePrinter, machine.Usage_Printer_Name);
                SetPrinterSelection(cmbDeliveryPrinter, machine.Delivery_Printer_Name);
                SetPrinterSelection(cmbBarcodePrinters, machine.Barcode_Printer_Name);
            }
            catch (Exception ex)
            {
                LogError("Error loading printer settings", ex);
            }
        }

        private void LoadInstalledPrinters()
        {
            var printerComboBoxes = new[] { cmbRecietPrinters, cmbBoonPrinter, cmbRecivePrinter, cmbDeliveryPrinter, cmbBarcodePrinters };

            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                foreach (var comboBox in printerComboBoxes)
                {
                    if (!comboBox.Properties.Items.Contains(printer))
                        comboBox.Properties.Items.Add(printer);
                }
            }
        }

        private static void SetPrinterSelection(ComboBoxEdit comboBox, string printerName)
        {
            if (!string.IsNullOrEmpty(printerName) && comboBox.Properties.Items.Contains(printerName))
                comboBox.Text = printerName;
        }

        private async Task SaveGeneralAndMachineSettings()
        {
            try
            {
                var dto = CreateMachineSettingsDto();
                var machineBusiness = CreateBusiness<MachineSettingBusiness>();

                await machineBusiness.AddEditMachineSettingsAsync(dto);
                UpdateMachineInMemory(dto.Id);

                // استقبال حالة تغيير اللغة
                bool isLanguageChanged = await SaveGeneralBranchData();

                RefreshHomeForm();
                await SaveCompanyDefaultCategory();

                if (isLanguageChanged)
                {
                    ShowSuccessMessage("تم حفظ الإعدادات بنجاح، سيتم إعادة تشغيل البرنامج لتطبيق اللغة الجديدة"
                        .GetLocalized("Settings saved successfully. The application will restart to apply the new language."));

                    Program.IsRestarting = true;
                    Application.Restart();
                    return;
                }
                else
                {
                    ShowSuccessMessage("تم حفظ الإعدادات بنجاح".GetLocalized("Settings saved successfully"));
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("حدث خطأ أثناء حفظ الإعدادات".GetLocalized("An error occurred while saving settings"), ex);
            }
        }

        private MachineSettingsDTO CreateMachineSettingsDto()
        {
            return new MachineSettingsDTO
            {
                Id = Program.Machine.Id,
                PrintUsage = cmbReciveBoon.SelectedIndex == 0,
                PrintKitchen = cmbKitBoon.SelectedIndex == 0,
                IsDeliveryPrinter = cbIsdelivery.Checked,
                ReceiptPrinter = cmbRecietPrinters.Text,
                KitchenPrinter = cmbBoonPrinter.Text,
                UsagePrinter = cmbRecivePrinter.Text,
                DeliveryPrinter = cmbDeliveryPrinter.Text,
                BillCopies = ParseInt(txtBillCopies.Text, 1),
                BackupIndex = cmbBackUpIndex.SelectedIndex,
                BackupPath = txtBackupPath.Text,
                BarcodePrinter = cmbBarcodePrinters.Text,
                BarcodeSize = cmbBarcodeSize.SelectedIndex,
                BillNotes = txtBillNotes.Text,
                AutoFinishTakeaway = cbAutoFinishTakeaway.Checked,
                AutoFinishDelivery = cbAutoFinishDelivery.Checked,
                AutoPrintTakeaway = cbAutoPrintTakeaway.Checked,
                SaleByStoreBalance = cbSaleByStoreBalance.Checked,
                UseBillType = cbUseBillType.Checked,
                UseSmallTableView = cbUseSmallSizeInTableViewer.Checked,
                AutoFinishSala = cbAutoFinishSala.Checked,
                WeightStartCode = txtStartCodeOfWeightBarcode.Text,
                WeightUsingTotal = cmbBarcodeType.SelectedIndex == 0,
                ShowTikwayClient = cbShowTikwayClientName.Checked,
                ShowItemDiscountInSaleScreen = chShowItemDiscount.Checked,
                ProductBigPicture = cbShowbigPicture.Checked,
                ShowProductPicture = cbShowProductPicture.Checked,
                ShowCategoryImage = cbShowCategoryIcon.Checked
            };
        }

        private async Task<bool> SaveBranchSettings()
        {
            if (Program.currentBranch == null) return false;

            string oldLocale = Program.currentBranch.Locale;
            string newLocale = cmbLang.Text;
            bool isLanguageChanged = !string.Equals(oldLocale, newLocale, StringComparison.OrdinalIgnoreCase);

            var dto = new BranchSettingsDTO
            {
                Id = Program.currentBranch.Id,
                VatPercent = ParseDecimal(txtVatPercent.Text),
                DiscountPercent = ParseDecimal(txtDiscountPercent.Text),
                ChargingCost = ParseDecimal(txtChargingCost.Text),
                ServicePercent = ParseDecimal(txtServicePercent.Text),
                Currency = txtCurruncy.Text,
                DayStart = dtpTimeStart.Value.TimeOfDay,
                DayEnd = dtpTimeENd.Value.TimeOfDay,
                ShowPaymentScreen = cbShowPaymentScreen.Checked,
                ShowVisa = cbShowVisa.Checked,
                ShowPaymentType = cbShowPaymentType.Checked,
                ShowSessionTotal = cbShowTotalSession.Checked,
                PointsActive = cbPointsActive.Checked,
                SaleStoreId = GetComboEditValue(cmbSaleStores),
                PurchaseStoreId = GetComboEditValue(cmbPurchaseStore),
                Locale = cmbLang.Text,
                WhatsappNo = txtWhatsNo.Text,
                ShowPriceAfterVat = cbShowPriceAfterVat.Checked,
                IsCountPerSession = cbIsCountPerSession.Checked,
                CountIsSessionNotTimes = CBCountBySessionOnly.Checked,
                CaptinOrderNotRecieveBoon = cbCaptinOrderNotRecieveBoon.Checked,
                SalesBySession = cbSaleBySession.Checked,
                UseSameProductMultiTimsInSaleBill = cbUseSameProductMultiTimsInSaleBill.Checked,
                AlwaysShowCategoriesinSaleScreen = cbAlwaysShowCategoriesinSaleScreen.Checked,
                IsSaleCash = !cbIsSaleCash.Checked,
                UseMoneySafeWhileSaleing = cbUseMoneySafesWhileSalling.Checked,
                MustUseMoneySafeForTrx = cbNoTrxWithOutMoneySafe.Checked,
                UseOneSession = CbNoSessions.Checked,
                UseNumbersForNotes = cbUseNumbersForNotes.Checked,
                ProfitCostMethod = GetSelectedProfitCostMethod()
            };

            var machineBusiness = CreateBusiness<MachineSettingBusiness>();
            await machineBusiness.UpdateBranchSettingsAsync(dto);

            RefreshCurrentBranch(dto.Id);

            if (isLanguageChanged)
            {
                POSLanguageHelper.ApplyLanguage(newLocale);
            }

            return isLanguageChanged;
        }

        private async Task SaveCompanyDefaultCategory()
        {
            try
            {
                var company = await _uow.db.tbl_Company.FirstOrDefaultAsync();
                if (company == null) return;

                company.DefaultCategoryId = GetComboEditValue(cmbCatOffers);
                await _uow.db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error saving default category", ex);
            }
        }

        private void UpdateMachineInMemory(int machineId)
        {
            var updatedMachine = _uow.db.tbl_cashier_machines
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == machineId);

            if (updatedMachine != null)
                Program.Machine = updatedMachine;
        }

        private void RefreshHomeForm()
        {
            var home = Application.OpenForms.OfType<FrmNewHomeDev>().FirstOrDefault();
            home?.RefreshSessionUI();
        }

        private void cbUseMoneySafesWhileSalling_CheckedChanged(object sender, EventArgs e)
        {
            if (cbUseMoneySafesWhileSalling.Checked)
            {
                cbNoTrxWithOutMoneySafe.Enabled = true;
            }
            else
            {
                cbNoTrxWithOutMoneySafe.Enabled = false;
                cbNoTrxWithOutMoneySafe.Checked = false;
            }
        }

        private void btnBrowseBackup_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                    txtBackupPath.Text = dialog.SelectedPath;
            }
        }

        private void btnUpdateEMenu_Click(object sender, EventArgs e)
        {
            Form eMenuForm;

            if (Program.currentCompany != null && (Program.currentCompany.EMenuId == null || Program.currentCompany.EMenuUserId == null))
            {
                eMenuForm = new EMenuForms.frmEMuneInstallition();
            }
            else
            {
                eMenuForm = new EMenuForms.FrmAddEditEMenu();
            }

            eMenuForm.ShowDialog();
        }

        private void btnInstallFonts_Click(object sender, EventArgs e)
        {
            try
            {
                var prep = new dbPrepration();
                prep.loadFonts();
                ShowSuccessMessage(Messages.FontsInstalledSuccessfully);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(Messages.ErrorInstallingFonts, ex);
            }
        }

        private int GetSelectedGeneralBranchId()
        {
            if (int.TryParse(GetComboEditValue(cmbBranchesForSettings), out int branchId) && branchId > 0)
                return branchId;

            return Program.currentBranch?.Id ?? 0;
        }

        private void LoadBranchesForGeneralSettings()
        {
            int previousBranchId = GetSelectedGeneralBranchId();

            cmbBranchesForSettings.SelectedIndexChanged -= cmbBranchesForSettings_SelectedIndexChanged;
            cmbBranchesForSettings.Properties.Items.Clear();

            var query = _uow.db.tbl_branches.Where(b => b.SysK == _uow.SysK && b.IsDeleted != true);
            if (Company_Id > 0)
                query = query.Where(b => b.company_Id == Company_Id);

            var branches = query
                .OrderBy(b => b.branch_name)
                .Select(b => new { b.Id, b.branch_name })
                .ToList();

            foreach (var br in branches)
            {
                cmbBranchesForSettings.Properties.Items.Add(new ComboItem(br.branch_name, br.Id));
            }

            int targetBranchId = previousBranchId > 0 && branches.Any(b => b.Id == previousBranchId)
                ? previousBranchId
                : (Program.currentBranch?.Id ?? branches.FirstOrDefault()?.Id ?? 0);

            if (targetBranchId > 0)
                SetComboEditValue(cmbBranchesForSettings, targetBranchId);

            cmbBranchesForSettings.SelectedIndexChanged += cmbBranchesForSettings_SelectedIndexChanged;
        }

        private void cmbBranchesForSettings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingGeneralData) return;

            int selectedBranchId = GetSelectedGeneralBranchId();
            if (selectedBranchId > 0)
            {
                LoadGeneralBranchData(selectedBranchId);
            }
        }

        private void LoadGeneralBranchData(int branchId)
        {
            if (branchId <= 0) return;

            _isLoadingGeneralData = true;
            try
            {
                // 1. تحميل مخازن هذا الفرع فقط
                cmbSaleStores.Properties.Items.Clear();
                cmbPurchaseStore.Properties.Items.Clear();

                var stores = _uow.db.tbl_stores
                    .Where(s => s.branch_id == branchId && s.SysK == _uow.SysK && s.IsDeleted != true)
                    .Select(s => new { s.Id, s.store_name })
                    .ToList();

                foreach (var st in stores)
                {
                    cmbSaleStores.Properties.Items.Add(new ComboItem(st.store_name, st.Id));
                    cmbPurchaseStore.Properties.Items.Add(new ComboItem(st.store_name, st.Id));
                }

                // 2. جلب بيانات الفرع من tbl_branches
                var branch = _uow.db.tbl_branches
                    .AsNoTracking()
                    .FirstOrDefault(b => b.Id == branchId && b.SysK == _uow.SysK && b.IsDeleted != true);

                if (branch == null) return;

                txtVatPercent.Text = (branch.VatPercent ?? 0).ToString();
                txtDiscountPercent.Text = (branch.DiscountPercent ?? 0).ToString();
                txtServicePercent.Text = (branch.ServecePercent ?? 0).ToString();
                txtChargingCost.Text = (branch.ChargingCost ?? 0).ToString();
                txtCurruncy.Text = branch.LogoUrl ?? Messages.EgyptianPound;
                txtWhatsNo.Text = branch.WhatsappNo ?? "";

                if (cmbLang.Properties.Items.Count == 0)
                    cmbLang.Properties.Items.AddRange(new object[] { "ar-EG", "en-US" });
                cmbLang.Text = branch.Locale ?? "ar-EG";

                dtpTimeStart.Value = branch.DayStartTime.HasValue
                    ? CreateDateTimeFromTimeSpan(branch.DayStartTime.Value)
                    : DateTime.Now.Date;

                dtpTimeENd.Value = branch.DayEndTime.HasValue
                    ? CreateDateTimeFromTimeSpan(branch.DayEndTime.Value)
                    : DateTime.Now.Date.AddSeconds(-1);

                LoadProfitCostMethodRadio(branch.Id);

                cbShowPaymentScreen.Checked = branch.ShowPaymentScreen ?? true;
                cbIsCountPerSession.Checked = branch.IsCountPerSession ?? false;
                CBCountBySessionOnly.Checked = branch.CountIsSessionNotTimes ?? false;
                cbShowTotalSession.Checked = branch.ShowSessionTotal ?? false;
                cbShowVisa.Checked = branch.ShowVisaPayment ?? false;
                cbShowPriceAfterVat.Checked = branch.ShowPriceAfterVat ?? false;
                cbCaptinOrderNotRecieveBoon.Checked = branch.CaptinOrderNotRecieveBoon ?? false;
                cbSaleBySession.Checked = branch.SalesBySession ?? false;
                cbShowPaymentType.Checked = branch.ShowPaymentType ?? false;
                cbIsSaleCash.Checked = !(branch.IsSaleCash ?? true);
                cbPointsActive.Checked = branch.PointsActive ?? false;
                cbAlwaysShowCategoriesinSaleScreen.Checked = branch.AlwaysShowCategoriesinSaleScreen ?? false;
                cbUseSameProductMultiTimsInSaleBill.Checked = branch.UseSameProductMultiTimsInSaleBill ?? false;
                cbUseMoneySafesWhileSalling.Checked = branch.UseMoneySafeWhileSaleing ?? false;
                cbNoTrxWithOutMoneySafe.Checked = branch.MustUseMoneySafeForTrx ?? false;
                cbNoTrxWithOutMoneySafe.Enabled = cbUseMoneySafesWhileSalling.Checked;
                CbNoSessions.Checked = branch.UseOneSession ?? false;
                cbUseNumbersForNotes.Checked = branch.UseNumbersForNotes ?? false;

                SetComboEditValue(cmbSaleStores, branch.SaleStoreId);
                SetComboEditValue(cmbPurchaseStore, branch.PurchaseStoreId);
            }
            finally
            {
                _isLoadingGeneralData = false;
            }
        }

        private async Task<bool> SaveGeneralBranchData()
        {
            int targetBranchId = GetSelectedGeneralBranchId();
            if (targetBranchId <= 0) return false;

            var targetBranch = await _uow.db.tbl_branches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == targetBranchId && b.SysK == _uow.SysK && b.IsDeleted != true);

            if (targetBranch == null) return false;

            bool isCurrentBranch = Program.currentBranch != null && Program.currentBranch.Id == targetBranchId;
            string oldLocale = targetBranch.Locale;
            string newLocale = cmbLang.Text;
            bool isLanguageChanged = isCurrentBranch && !string.Equals(oldLocale, newLocale, StringComparison.OrdinalIgnoreCase);

            var dto = new BranchSettingsDTO
            {
                Id = targetBranchId,
                VatPercent = ParseDecimal(txtVatPercent.Text),
                DiscountPercent = ParseDecimal(txtDiscountPercent.Text),
                ServicePercent = ParseDecimal(txtServicePercent.Text),
                ChargingCost = ParseDecimal(txtChargingCost.Text),
                Currency = txtCurruncy.Text,
                WhatsappNo = txtWhatsNo.Text,
                Locale = cmbLang.Text,
                DayStart = dtpTimeStart.Value.TimeOfDay,
                DayEnd = dtpTimeENd.Value.TimeOfDay,
                ProfitCostMethod = GetSelectedProfitCostMethod(),
                SaleStoreId = GetComboEditValue(cmbSaleStores),
                PurchaseStoreId = GetComboEditValue(cmbPurchaseStore),
                ShowPaymentScreen = cbShowPaymentScreen.Checked,
                IsCountPerSession = cbIsCountPerSession.Checked,
                CountIsSessionNotTimes = CBCountBySessionOnly.Checked,
                ShowSessionTotal = cbShowTotalSession.Checked,
                ShowVisa = cbShowVisa.Checked,
                ShowPriceAfterVat = cbShowPriceAfterVat.Checked,
                CaptinOrderNotRecieveBoon = cbCaptinOrderNotRecieveBoon.Checked,
                SalesBySession = cbSaleBySession.Checked,
                ShowPaymentType = cbShowPaymentType.Checked,
                IsSaleCash = !cbIsSaleCash.Checked,
                PointsActive = cbPointsActive.Checked,
                AlwaysShowCategoriesinSaleScreen = cbAlwaysShowCategoriesinSaleScreen.Checked,
                UseSameProductMultiTimsInSaleBill = cbUseSameProductMultiTimsInSaleBill.Checked,
                UseMoneySafeWhileSaleing = cbUseMoneySafesWhileSalling.Checked,
                MustUseMoneySafeForTrx = cbNoTrxWithOutMoneySafe.Checked,
                UseOneSession = CbNoSessions.Checked,
                UseNumbersForNotes = cbUseNumbersForNotes.Checked
            };

            var machineBusiness = CreateBusiness<MachineSettingBusiness>();
            await machineBusiness.UpdateBranchSettingsAsync(dto);

            if (isCurrentBranch)
            {
                RefreshCurrentBranch(targetBranchId);
            }

            if (isLanguageChanged)
            {
                POSLanguageHelper.ApplyLanguage(newLocale);
            }

            return isLanguageChanged;
        }

        #endregion

        #region ComboBox & Value Helpers

        private static void SetComboEditValue(ComboBoxEdit cmb, object value)
        {
            if (cmb == null) return;

            if (value == null)
            {
                cmb.SelectedIndex = -1;
                return;
            }

            string valStr = value.ToString();
            for (int i = 0; i < cmb.Properties.Items.Count; i++)
            {
                if (cmb.Properties.Items[i] is ComboItem item && item.Value?.ToString() == valStr)
                {
                    cmb.SelectedIndex = i;
                    return;
                }
                if (cmb.Properties.Items[i]?.ToString() == valStr)
                {
                    cmb.SelectedIndex = i;
                    return;
                }
            }

            cmb.SelectedIndex = -1;
        }

        private static string GetComboEditValue(ComboBoxEdit cmb)
        {
            if (cmb == null || cmb.SelectedItem == null) return null;
            if (cmb.SelectedItem is ComboItem item)
                return item.Value?.ToString();
            return cmb.SelectedItem.ToString();
        }

        #endregion

        #region Image Helpers

        private static Image LoadImageSafely(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                return null;

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var tempImg = Image.FromStream(stream))
                {
                    return new Bitmap(tempImg);
                }
            }
            catch (Exception ex)
            {
                LogError($"Failed to load image: {filePath}", ex);
                return null;
            }
        }

        private static string FindExistingImagePath(string folderPath, string fileNameWithoutExtension)
        {
            return ImageExtensions
                .Select(ext => Path.Combine(folderPath, fileNameWithoutExtension + ext))
                .FirstOrDefault(File.Exists);
        }

        private string GetImagePath(string storedPath, string imagesFolder, string fileName)
        {
            if (!string.IsNullOrEmpty(storedPath))
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, storedPath);
                if (File.Exists(fullPath))
                    return fullPath;
            }
            return FindExistingImagePath(imagesFolder, fileName);
        }

        private static string EnsureImagesFolderExists()
        {
            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ImagesFolderName);
            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);
            return imagesFolder;
        }

        private static byte[] ConvertImageToBytes(Image image)
        {
            using (var stream = new MemoryStream())
            using (var bitmap = new Bitmap(image))
            {
                bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                return stream.ToArray();
            }
        }

        #endregion

        #region Dialog & Error Helpers

        private static decimal ParseDecimal(string value) =>
            decimal.TryParse(value, out var result) ? result : 0;

        private static int ParseInt(string value, int defaultValue = 0) =>
            int.TryParse(value, out var result) ? result : defaultValue;

        private static void ShowSuccessMessage(string message) =>
            XtraMessageBox.Show(message, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
        private static void ShowErrorMessage(string message, Exception ex = null)
        {
            string fullMessage = ex != null ? $"{message}: {ex.Message}" : message;
            XtraMessageBox.Show(fullMessage, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static bool ConfirmDelete(string itemName) =>
        XtraMessageBox.Show(
            string.Format(Messages.ConfirmDeleteItemWithName, itemName),
            Messages.ConfirmDelete,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;

        private static void LogError(string message, Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"{message}: {ex?.Message}");
        }

        #endregion
        
    }

    #region Internal Helper Classes

    internal class ComboItem
    {
        public string Text { get; set; }
        public object Value { get; set; }

        public ComboItem(string text, object value)
        {
            Text = text;
            Value = value;
        }

        public override string ToString()
        {
            return Text;
        }
    }

    #endregion
}