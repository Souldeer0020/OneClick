using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.DTOS;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Data.Entity;
using System.Linq;
using System.IO;
using System;

namespace OneClickPOS.Auth
{
    public partial class FrmSetting : Form
    {
        #region Fields

        private UnitOfWork _uow;
        private  DropDownBusiness _dropDownBusiness;
        private  ImportantFunctions _importantFunctions;

        private bool _editingCompany;
        private int _companyId;

        private const string ImagesFolderName = "Images";
        private const string LogoFileName = "logo";
        private const string HeaderFileName = "header";
        private static readonly string[] ImageExtensions = { ".png", ".jpg", ".jpeg", ".bmp" };

        #endregion

        #region Constructor

        public FrmSetting()
        {
            InitializeComponent();

            if (Program.currentCompany != null)
            {
                _companyId = Program.currentCompany.Id; 
            }

            InitializeDependencies();
            LoadDropdowns();
            ApplyTheme();
            AttachEventHandlers();
            LoadInitialData();
            DisabledBranchController();
            DisabledStoreController();

            //cbNoTrxWithOutMoneySafe.Enabled = _uow.db.tbl_branches.Find(Program.currentBranch.Id,Program.SysK).UseMoneySafeWhileSaleing ?? false;
        }

        private void InitializeDependencies()
        {
            _uow = CreateUnitOfWork();
            _dropDownBusiness = new DropDownBusiness(_uow);
            _importantFunctions = new ImportantFunctions(_uow);
        }

        private void LoadDropdowns()
        {
            cmbCatOffers.BindDropDown(_dropDownBusiness.LoadCategories());
            cmbDefaultSaleStore.BindDropDown(_dropDownBusiness.LoadStoreByBranch(Program.currentBranch.Id));
            cmbDefaultPurStore.BindDropDown(_dropDownBusiness.LoadStoreByBranch(Program.currentBranch.Id));
        }

        private void ApplyTheme()
        {
            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;
        }

        private void AttachEventHandlers()
        {
            timer1.Start();

            var numericTextBoxes = new[]
            {
                txtPhone, txtMobile, txtMobile2, txtBrPhone,
                txtBrMob1, txtBrMob2, txtStorePhone, txtBillCopies,
                txtVatPercent, txtDiscountPercent, txtChargingCost, txtServicePercent
            };

            foreach (var textBox in numericTextBoxes)
            {
                textBox.KeyPress += ImportantFunctions.textBox1_KeyPress;
            }
        }

        private void LoadInitialData()
        {
            LoadBranchesGrid();
            LoadPrinterSettings();
            CheckAndGet();
        }

        private void EmptyBranchController()
        {
            txtBrName.Text = "";
            txtBrRes.Text = "";
            txtBrAddres.Text = "";
            txtTaxNum.Text = "";
            txtBrPhone.Text = "";
            txtBrMob1.Text = "";
            txtBrMob2.Text = "";
            CBEMenu.Checked = false;
        }

        private void DisabledBranchController()
        {
            txtBrName.Enabled = false;
            txtBrRes.Enabled = false;
            txtBrAddres.Enabled = false;
            txtTaxNum.Enabled = false;
            txtBrPhone.Enabled = false;
            txtBrMob1.Enabled = false;
            txtBrMob2.Enabled = false;
            CBEMenu.Enabled = false;
        }

        private void EnableBranchController()
        {
            txtBrName.Enabled = true;
            txtBrRes.Enabled = true;
            txtBrAddres.Enabled = true;
            txtTaxNum.Enabled = true;
            txtBrPhone.Enabled = true;
            txtBrMob1.Enabled = true;
            txtBrMob2.Enabled = true;
            CBEMenu.Enabled = true;
        }

        private void DisabledStoreController()
        {
            txtStore_Name.Enabled = false;
            txtStoreResident.Enabled = false;
            txtStoreAdress.Enabled = false;
            txtStorePhone.Enabled = false;
        }

        private void EnableStoreController()
        {
            txtStore_Name.Enabled = true;
            txtStoreResident.Enabled = true;
            txtStoreAdress.Enabled = true;
            txtStorePhone.Enabled = true;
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
                Program.CurrentUser.Id,
                Program.currentBranch.Id);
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

        #endregion

        #region Form Events

        private void FrmSetting_Load(object sender, EventArgs e)
        {
            try
            {
                LoadBranchDropdown();
                LoadStoresForSelectedBranch();
                ConfigureTabVisibility();
            }
            catch (Exception ex)
            {
                ShowErrorMessage("حدث خطأ أثناء تحميل الإعدادات", ex);
            }
        }

        private void FrmSetting_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1?.Stop();
            timer1?.Dispose();
            _uow?.Dispose();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            bool hasCurrentUser = Program.CurrentUser != null;

            // إخفاء tabPage4 لو فيه يوزر
            if (hasCurrentUser && tabControl1.TabPages.Contains(tabPage4))
                tabControl1.TabPages.Remove(tabPage4);

            // إخفاء tabPage5 لو مفيش يوزر
            if (!hasCurrentUser && tabControl1.TabPages.Contains(tabPage5))
                tabControl1.TabPages.Remove(tabPage5);
        }

        #endregion

        #region Helper Methods

        private void LoadBranchesGrid()
        {
            dgvBranch.DataSource = _uow.db.tbl_branches
                .Where(p => p.company_Id == _companyId && p.SysK == _uow.SysK && p.IsDeleted != true)
                .Select(x => new { x.Id, x.branch_name, x.branch_manager })
                .ToList();
        }

        private void LoadPrinterSettings()
        {
            try
            {
                var machine = _uow.db.tbl_cashier_machines.FirstOrDefault(p => p.Id == Program.Machine.Id);
                if (machine == null) return;

                cmbReciveBoon.SelectedIndex = machine.Print_Usage == true ? 0 : 1;
                CmbKitBoon.SelectedIndex = machine.PrintKitchen == true ? 0 : 1;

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
                    if (!comboBox.Items.Contains(printer))
                        comboBox.Items.Add(printer);
                }
            }
        }

        private static void SetPrinterSelection(ComboBox comboBox, string printerName)
        {
            if (!string.IsNullOrEmpty(printerName) && comboBox.Items.Contains(printerName))
                comboBox.Text = printerName;
        }

        private void LoadBranchDropdown()
        {
            var branches = _uow.db.tbl_branches
                .Where(p => p.company_Id == _companyId && p.SysK == _uow.SysK && p.IsDeleted != true)
                .Select(x => new { x.Id, x.branch_name })
                .ToList();

            cmbBranch.DisplayMember = "branch_name";
            cmbBranch.ValueMember = "Id";
            cmbBranch.DataSource = branches;
        }

        private void LoadStoresForSelectedBranch()
        {
            int? branchId = cmbBranch.SelectedValue as int?;
            if (branchId == null) return;

            dgvStore.DataSource = _uow.db.tbl_stores
                .Where(p => p.branch_id == branchId && p.IsDeleted != true)
                .Select(x => new { x.Id, x.store_name, x.store_resident })
                .ToList();
        }

        private void ConfigureTabVisibility()
        {
            bool hasCompany = _uow.db.tbl_Company.Any();
            bool hasBranches = _uow.db.tbl_branches.Any();
            bool hasUsers = _uow.db.tbl_users.Any();
            bool isSuperAdmin = _uow.db.tbl_users
                .Where(p => p.Id == Program.Casher_Id)
                .Select(p => p.Is_SuperAdmin)
                .FirstOrDefault() == true;

            tabPage2.Visible = hasCompany;
            tabPage3.Visible = hasCompany && hasBranches;
            tabPage4.Visible = hasCompany && hasBranches && hasUsers && isSuperAdmin;
            tabPage5.Visible = !hasUsers;
        }

        private async Task SaveCompanyDefaultCategory()
        {
            try
            {
                var company = await _uow.db.tbl_Company.FirstOrDefaultAsync();
                if (company == null) return;

                company.DefaultCategoryId = cmbCatOffers.SelectedValue?.ToString();
                await _uow.db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error saving default category", ex);
            }
        }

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

        private void CheckAndGet()
        {
            RefreshUnitOfWork();

            LoadCompanyData();
            LoadBranchSettings();
            LoadMachineSettings();
        }

        private void RefreshUnitOfWork()
        {
            _uow?.Dispose();
            _uow = CreateUnitOfWork();
        }

        private void LoadCompanyData()
        {
            var company = _uow.db.tbl_Company.FirstOrDefault();
            if (company == null) return;

            _editingCompany = true;
            _companyId = company.Id;

            txtAddress.Text = company.branch_address ?? "";
            txtCompanyName.Text = company.branch_name ?? "";
            txtPhone.Text = company.branch_phone ?? "";
            txtMobile.Text = company.branch_mobile ?? "";
            txtMobile2.Text = company.branch_mobile2 ?? "";
            txtMaila.Text = company.email ?? "";
            txtManager.Text = company.branch_manager ?? "";

            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ImagesFolderName);

            string logoPath = GetImagePath(company.LogoUrl, imagesFolder, LogoFileName);
            logoPicture.Image = LoadImageSafely(logoPath);

            string headerPath = GetImagePath(company.HeaderSlideUrl, imagesFolder, HeaderFileName);
            pictureSLide.Image = LoadImageSafely(headerPath);

            SetDefaultCategorySelection(company.DefaultCategoryId);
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

        private void SetDefaultCategorySelection(string defaultCategoryId)
        {
            if (defaultCategoryId != null)
            {
                try { cmbCatOffers.SelectedValue = defaultCategoryId; }
                catch { cmbCatOffers.SelectedIndex = -1; }
            }
            else
            {
                cmbCatOffers.SelectedIndex = -1;
            }
        }

        private void LoadBranchSettings()
        {
            var branch = _uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);
            if (branch == null) return;

            txtVatPercent.Text = (branch.VatPercent ?? 0).ToString();
            txtDiscountPercent.Text = (branch.DiscountPercent ?? 0).ToString();
            txtChargingCost.Text = (branch.ChargingCost ?? 0).ToString();
            txtServicePercent.Text = (branch.ServecePercent ?? 0).ToString();
            txtCurancyName.Text = branch.LogoUrl ?? "جنيه";

            BindBranchCheckBoxes(branch);
            SetTimeControls(branch);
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
            cbUseNumbersForNotes.Checked = branch.UseNumbersForNotes ?? false;

            txtwhatsno.Text = branch.WhatsappNo ?? "";
            cmbLocale.Text = branch.Locale ?? "";

            SetSafeComboSelection(cmbDefaultSaleStore, branch.SaleStoreId);
            SetSafeComboSelection(cmbDefaultPurStore, branch.PurchaseStoreId);
        }

        private static void SetSafeComboSelection(ComboBox comboBox, object value)
        {
            if (value != null && comboBox.Items.Count > 0)
            {
                try { comboBox.SelectedValue = value; }
                catch { /* Keep default selection */ }
            }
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
            ddlBackUpIndex.SelectedIndex = Program.Machine.BackupIndex ?? 3;
            txtBackupPath.Text = Program.Machine.BackupPath ?? "";
            txtStartCodeOfWeightBarcode.Text = Program.Machine.WeighBalanceStartCode ?? "";
            txtBillNotes.Text = machine.BillNotes ?? "";

            cmbBarcodeType.SelectedIndex = (Program.Machine.WeightBarcodeUsingTotal ?? true) ? 0 : 1;
            cmbBarcodeSize.SelectedIndex = machine.BarcodeSize ?? 0;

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

            btnUpdateEMenu.Visible = Program.currentBranch.UsingEMenu == true;
        }

        #region Error Handling

        private static void ShowErrorMessage(string message, Exception ex = null)
        {
            string fullMessage = ex != null ? $"{message}: {ex.Message}" : message;
            DevExpress.XtraEditors.XtraMessageBox.Show(fullMessage);
        }

        private static void LogError(string message, Exception ex)
        {
            // TODO: Implement proper logging (e.g., Serilog, NLog)
            System.Diagnostics.Debug.WriteLine($"{message}: {ex.Message}");
        }

        #endregion

        #endregion

        #region Company Tab

        private async void btnSaveCompany_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckValid(tabPage1))
                return;

            try
            {
                string relativeLogoPath = await SaveLogoImageAsync();
                var dto = CreateCompanyDto(relativeLogoPath);

                var companyBusiness = CreateBusiness<CompanyBusiness>();
                await companyBusiness.AddOrUpdateCompanyAsync(dto);

                Program.currentCompany = _uow.db.tbl_Company.FirstOrDefault(x => x.IsDeleted != true);

                ShowSuccessMessage("تم حفظ بيانات الشركة بنجاح");
                CheckAndGet();
            }
            catch (Exception ex)
            {
                ShowErrorMessage("حدث خطأ أثناء حفظ بيانات الشركة", ex);
            }
        }

        private async Task<string> SaveLogoImageAsync()
        {
            if (logoPicture.Image == null)
                return null;

            string imagesFolder = EnsureImagesFolderExists();
            string logoPath = Path.Combine(imagesFolder, $"{LogoFileName}.png");

            byte[] logoData = ConvertImageToBytes(logoPicture.Image);

            await Task.Run(() => File.WriteAllBytes(logoPath, logoData));

            return Path.Combine(ImagesFolderName, $"{LogoFileName}.png");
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

        private CompanyDTO CreateCompanyDto(string logoPath)
        {
            return new CompanyDTO
            {
                Name = txtCompanyName.Text,
                Address = txtAddress.Text,
                Phone = txtPhone.Text,
                Mobile1 = txtMobile.Text,
                Mobile2 = txtMobile2.Text,
                Email = txtMaila.Text,
                Manager = txtManager.Text,
                LogoUrl = logoPath,
                DefaultCategoryId = cmbCatOffers.SelectedValue?.ToString()
            };
        }

        private void btnLogo_Click(object sender, EventArgs e) => UploadImage(logoPicture, openFileDialog1);
        private void btnUploadSlide_Click(object sender, EventArgs e) => UploadImage(pictureSLide, openFileDialog2);

        private void UploadImage(PictureBox pictureBox, OpenFileDialog dialog)
        {
            if (dialog.ShowDialog() != DialogResult.OK || string.IsNullOrEmpty(dialog.FileName))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("من فضلك حدد الملف المطلوب", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            pictureBox.Image?.Dispose();
            using (var temp = Image.FromFile(dialog.FileName))
            {
                pictureBox.Image = new Bitmap(temp);
            }
        }

        #endregion

        #region Branch Tab

        private async void btnSaveBranch_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckValid(tabPage2))
                return;

            try
            {
                bool isEdit = rdbEditBranch.Checked;
                var dto = CreateBranchDto(isEdit);

                var branchBusiness = CreateBusiness<BranchBusiness>();
                await branchBusiness.AddEditBranchAsync(dto, isEdit);

                ReloadBranches();
                UpdateCurrentBranch(dto.Id, isEdit);

                ShowSuccessMessage("تم حفظ الفرع بنجاح");
            }
            catch (Exception ex)
            {
                ShowErrorMessage("حدث خطأ أثناء حفظ الفرع", ex);
            }
        }

        private BranchDTO CreateBranchDto(bool isEdit)
        {
            return new BranchDTO
            {
                Id = isEdit ? GetSelectedBranchId() : 0,
                Name = txtBrName.Text,
                Address = txtBrAddres.Text,
                Email = txtTaxNum.Text,
                Mobile1 = txtBrMob1.Text,
                Mobile2 = txtBrMob2.Text,
                Phone = txtBrPhone.Text,
                Manager = txtBrRes.Text,
                UseEMenu = CBEMenu.Checked,
                companyId = _companyId
            };
        }

        private int GetSelectedBranchId()
        {
            if (dgvBranch.CurrentRow == null)
                throw new InvalidOperationException("لم يتم تحديد فرع");
            return Convert.ToInt32(dgvBranch.CurrentRow.Cells[0].Value);
        }

        private void UpdateCurrentBranch(int branchId, bool isEdit)
        {
            RefreshUnitOfWork();
            Program.currentBranch = isEdit
                ? _uow.db.tbl_branches.FirstOrDefault(x => x.Id == branchId)
                : _uow.db.tbl_branches.OrderByDescending(x => x.CreatedDate)
                    .FirstOrDefault(x => x.company_Id == _companyId);
        }

        private void ReloadBranches()
        {
            try
            {
                dgvBranch.DataSource = _uow.db.tbl_branches
                    .Where(p => p.company_Id == _companyId && p.IsDeleted != true)
                    .Select(x => new { x.Id, x.branch_name, x.branch_manager })
                    .ToList();
            }
            catch (Exception ex)
            {
                ShowErrorMessage("حدث خطأ أثناء تحميل الفروع", ex);
            }
        }

        private void dgvBranch_SelectionChanged(object sender, EventArgs e)
        {
            if (rdbNewBranch.Checked) return;

            try
            {
                int branchId = GetSelectedBranchId();
                var branch = _uow.db.tbl_branches.FirstOrDefault(p => p.Id == branchId);
                if (branch == null) return;
                
                if (rdbEditBranch.Checked)
                {
                    txtBrAddres.Text = branch.branch_address;
                    txtBrName.Text = branch.branch_name;
                    txtTaxNum.Text = branch.email;
                    txtBrMob1.Text = branch.branch_mobile;
                    txtBrMob2.Text = branch.branch_mobile2;
                    txtBrPhone.Text = branch.branch_phone;
                    CBEMenu.Checked = branch.UsingEMenu ?? false;
                    txtBrRes.Text = branch.branch_manager;

                    EnableBranchController();
                }
                else
                {
                    txtBrAddres.Text = branch.branch_address;
                    txtBrName.Text = branch.branch_name;
                    txtTaxNum.Text = branch.email;
                    txtBrMob1.Text = branch.branch_mobile;
                    txtBrMob2.Text = branch.branch_mobile2;
                    txtBrPhone.Text = branch.branch_phone;
                    CBEMenu.Checked = branch.UsingEMenu ?? false;
                    txtBrRes.Text = branch.branch_manager;

                    DisabledBranchController();
                }
            }
            catch (Exception ex)
            {
                LogError("Error selecting branch", ex);
            }
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e) => LoadStoresForSelectedBranch();

        private void cmbBranch_DropDown(object sender, EventArgs e) => LoadBranchDropdown();

        private void rdbNewBranch_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbNewBranch.Checked)
                ImportantFunctions.emptyTextBoxes(tabPage2);

            EnableBranchController();
        }

        private void rdbEditBranch_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbEditBranch.Checked)
                dgvBranch_SelectionChanged(null, null);
        }

        private async void lLblDeleteBranch_Click(object sender, EventArgs e)
        {
            if (!ConfirmDelete("الفرع")) return;

            try
            {
                int branchId = GetSelectedBranchId();
                var branchBusiness = CreateBusiness<BranchBusiness>();
                await branchBusiness.DeleteBranchAsync(branchId);
                ReloadBranches();
                ShowSuccessMessage("تم حذف الفرع بنجاح");
            }
            catch (Exception ex)
            {
                ShowErrorMessage("حدث خطأ أثناء حذف الفرع", ex);
            }
        }

        private async Task SaveBranchSettings()
        {
            var dto = new BranchSettingsDTO
            {
                Id = Program.currentBranch.Id,
                VatPercent = ParseDecimal(txtVatPercent.Text),
                DiscountPercent = ParseDecimal(txtDiscountPercent.Text),
                ChargingCost = ParseDecimal(txtChargingCost.Text),
                ServicePercent = ParseDecimal(txtServicePercent.Text),
                Currency = txtCurancyName.Text,
                DayStart = dtpTimeStart.Value.TimeOfDay,
                DayEnd = dtpTimeENd.Value.TimeOfDay,
                ShowPaymentScreen = cbShowPaymentScreen.Checked,
                ShowVisa = cbShowVisa.Checked,
                ShowPaymentType = cbShowPaymentType.Checked,
                ShowSessionTotal = cbShowTotalSession.Checked,
                PointsActive = cbPointsActive.Checked,
                SaleStoreId = cmbDefaultSaleStore.SelectedValue?.ToString(),
                PurchaseStoreId = cmbDefaultPurStore.SelectedValue?.ToString(),
                Locale = cmbLocale.Text,
                WhatsappNo = txtwhatsno.Text,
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
                UseNumbersForNotes = cbUseNumbersForNotes.Checked
            };

            var machineBusiness = CreateBusiness<MachineSettingBusiness>();
            await machineBusiness.UpdateBranchSettingsAsync(dto);

            RefreshCurrentBranch(dto.Id);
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

        #region Store Tab

        private async void btnSaveStore_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckValid(tabPage3))
                return;

            try
            {
                bool isEdit = !rdbStoreNew.Checked;
                var dto = CreateStoreDto(isEdit);

                var storeBusiness = CreateBusiness<StoreBusiness>();
                await storeBusiness.AddEditStoreAsync(dto, isEdit);

                ReloadStores();
                ShowSuccessMessage("تم حفظ المخزن بنجاح");
            }
            catch (Exception ex)
            {
                ShowErrorMessage("حدث خطأ أثناء حفظ المخزن", ex);
            }
        }

        private StoreDTO CreateStoreDto(bool isEdit)
        {
            return new StoreDTO
            {
                Id = isEdit ? dgvStore.CurrentRow.Cells[0].Value?.ToString() : null,
                Name = txtStore_Name.Text,
                Address = txtStoreAdress.Text,
                Phone = txtStorePhone.Text,
                StoreResident = txtStoreResident.Text,
                branch_id = (int)cmbBranch.SelectedValue
            };
        }

        private void ReloadStores()
        {
            try
            {
                int? branchId = cmbBranch.SelectedValue as int?;
                if (branchId == null) return;

                dgvStore.DataSource = _uow.db.tbl_stores
                    .Where(p => p.branch_id == branchId && p.IsDeleted != true)
                    .Select(x => new { x.Id, x.store_name, x.store_resident })
                    .ToList();
            }
            catch (Exception ex)
            {
                LogError("Error reloading stores", ex);
            }
        }

        private void dgvStore_SelectionChanged(object sender, EventArgs e)
        {
            if (rdbStoreNew.Checked || dgvStore.CurrentRow == null) return;

            try
            {
                string storeId = dgvStore.CurrentRow.Cells[0].Value?.ToString();
                if (string.IsNullOrEmpty(storeId)) return;

                var store = _uow.db.tbl_stores.FirstOrDefault(p => p.Id == storeId);
                if (store == null) return;

                

                if (rdbEditStore.Checked)
                {
                    txtStoreAdress.Text = store.store_address;
                    txtStore_Name.Text = store.store_name;
                    txtStorePhone.Text = store.store_phone;
                    txtStoreResident.Text = store.store_resident;

                    EnableStoreController();
                }
                else
                {
                    txtStoreAdress.Text = store.store_address;
                    txtStore_Name.Text = store.store_name;
                    txtStorePhone.Text = store.store_phone;
                    txtStoreResident.Text = store.store_resident;

                    DisabledStoreController();
                }
               
            }
            catch (Exception ex)
            {
                LogError("Error selecting store", ex);
            }
        }

        private async void lLblDeleteStore_Click(object sender, EventArgs e)
        {
            if (!ConfirmDelete("المخزن")) return;

            try
            {
                string storeId = dgvStore.CurrentRow.Cells[0].Value?.ToString();
                if (string.IsNullOrEmpty(storeId)) return;

                var storeBusiness = CreateBusiness<StoreBusiness>();
                await storeBusiness.DeleteStoreAsync(storeId);
                ReloadStores();
                ShowSuccessMessage("تم حذف المخزن بنجاح");
            }
            catch (Exception ex)
            {
                ShowErrorMessage("حدث خطأ أثناء حذف المخزن", ex);
            }
        }

        private void rdbEditStore_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbStoreNew.Checked)
            {
                ImportantFunctions.emptyTextBoxes(tabPage3);
                EnableStoreController();
            }
            else
            {
                dgvStore_SelectionChanged(null, null);
            }
        }

        private void btnCancelStore_Click(object sender, EventArgs e) => Close();

        #endregion

        #region User Tab

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckValid(groupBox1))
                return;

            try
            {
                int branchId = (int)comboBox2.SelectedValue;

                var user = new tbl_users
                {
                    Id = Guid.NewGuid().ToString(),
                    Authourized = true,
                    branch_id = branchId,
                    Is_Admin = true,
                    Is_SuperAdmin = true,
                    user_email = txtEmail.Text,
                    user_name = txtuserFullName.Text,
                    user_username = txtUser.Text,
                    user_password = txtPassword.Text, // ⚠️ تنبيه: يجب تشفير كلمة المرور
                    No = 1
                };

                _uow.db.tbl_users.Add(user);
                _uow.db.SaveChanges();

                ShowSuccessMessage($"مرحبا بك {user.user_name}");

                btnAddUser.Enabled = false;
                progressBar1.Value = 100;
                btnSave.Visible = true;
            }
            catch (Exception ex)
            {
                ShowErrorMessage("حدث خطأ أثناء إضافة المستخدم", ex);
            }
        }

        private void btnSave_Click(object sender, EventArgs e) => Application.Restart();

        private void comboBox2_DropDown(object sender, EventArgs e) => LoadBranchDropdown();

        #endregion

        #region Settings Tab

        private async void btnSaveSetting_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = CreateMachineSettingsDto();
                var machineBusiness = CreateBusiness<MachineSettingBusiness>();

                await machineBusiness.AddEditMachineSettingsAsync(dto);
                UpdateMachineInMemory(dto.Id);
                await SaveBranchSettings();
                RefreshHomeForm();
                await SaveCompanyDefaultCategory();

                ShowSuccessMessage("تم حفظ الإعدادات بنجاح");
            }
            catch (Exception ex)
            {
                ShowErrorMessage("حدث خطأ أثناء حفظ الإعدادات", ex);
            }
        }

        private MachineSettingsDTO CreateMachineSettingsDto()
        {
            return new MachineSettingsDTO
            {
                Id = Program.Machine.Id,
                PrintUsage = cmbReciveBoon.SelectedIndex == 0,
                PrintKitchen = CmbKitBoon.SelectedIndex == 0,
                IsDeliveryPrinter = cbIsdelivery.Checked,
                ReceiptPrinter = cmbRecietPrinters.Text,
                KitchenPrinter = cmbBoonPrinter.Text,
                UsagePrinter = cmbRecivePrinter.Text,
                DeliveryPrinter = cmbDeliveryPrinter.Text,
                BillCopies = ParseInt(txtBillCopies.Text, 1),
                BackupIndex = ddlBackUpIndex.SelectedIndex,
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

      

        private void btnUpdateEMenu_Click(object sender, EventArgs e)
        {
            Form eMenuForm;

            if (Program.currentCompany.EMenuId == null || Program.currentCompany.EMenuUserId == null)
            {
                eMenuForm = new EMenuForms.frmEMuneInstallition();
            }
            else
            {
                eMenuForm = new EMenuForms.FrmAddEditEMenu();
            }

            eMenuForm.ShowDialog();
        }

        private void btnBackupPath_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                    txtBackupPath.Text = dialog.SelectedPath;
            }
        }

        private void btnInstallFonts_Click(object sender, EventArgs e)
        {
            try
            {
                var prep = new dbPrepration();
                prep.loadFonts();
                ShowSuccessMessage("تم تثبيت الخطوط");
            }
            catch (Exception ex)
            {
                ShowErrorMessage("حدث خطأ أثناء تثبيت الخطوط", ex);
            }
        }

        #endregion

        #region Utility Methods

        private static decimal ParseDecimal(string value) =>
            decimal.TryParse(value, out var result) ? result : 0;

        private static int ParseInt(string value, int defaultValue = 0) =>
            int.TryParse(value, out var result) ? result : defaultValue;

        private static void ShowSuccessMessage(string message) =>
            DevExpress.XtraEditors.XtraMessageBox.Show(message);

        private static bool ConfirmDelete(string itemName) =>
            DevExpress.XtraEditors.XtraMessageBox.Show(
                $"هل أنت متأكد من حذف {itemName}؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;

        #endregion

        private void cbUseMoneySafesWhileSalling_CheckedChanged(object sender, EventArgs e)
        {
            if (cbUseMoneySafesWhileSalling.Checked)
            {
                cbNoTrxWithOutMoneySafe.Enabled = true;
                cbNoTrxWithOutMoneySafe.Checked = false;
            }
            else {
                cbNoTrxWithOutMoneySafe.Enabled = false;
                cbNoTrxWithOutMoneySafe.Checked = false;
            }
        }
    }

    #region Extension Methods

    public static class ComboBoxExtensions
    {
        public static void BindDropDown(this ComboBox comboBox, object dataSource)
        {
            comboBox.DataSource = dataSource;
            comboBox.DisplayMember = "Name";
            comboBox.ValueMember = "Id";
        }
    }

    #endregion
}