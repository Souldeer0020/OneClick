using DevExpress.Utils.Internal;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickData;
using OneClickPOS;
using OneClickPOS.Data;
using System;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.Administration
{
    public partial class frmFirstInstallition : Form
    {
        #region Constructor
        Functions d = new Functions();
        private UnitOfWork _uow;
        private FirstInstallBusiness firstInstallBusiness;

        string StoreId;
        bool isClosing = false;

        public frmFirstInstallition()
        {
            InitializeComponent();

            _uow = new UnitOfWork(Program.CS, Program.SysK, 1, Program.sync, Program.pos, Program.CurrentUser?.Id);
            firstInstallBusiness = new FirstInstallBusiness(_uow);

            hideAll();
            WelcomPanel.Visible = true;
        }
        #endregion

        private async void btnCancel_Click(object sender, EventArgs e)
        {
            if (DevExpress.XtraEditors.XtraMessageBox.Show("هل تريد الغاء التثبيت ؟", "سؤال", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                //await firstInstallBusiness.DeleteAllDataAsync();
                isClosing = true;
                this.Close();
            }
        }
        private void hideAll()
        {
            WelcomPanel.Visible = false;
            CompanyInfoPanel.Visible = false;
            BranchesPanel.Visible = false;
            StoresPanel.Visible = false;
            UserPanel.Visible = false;
        }
        private void btnGoToWelcom_Click(object sender, EventArgs e)
        {
            hideAll();
            WelcomPanel.Visible = true;
        }
        private void comboBox1_DropDown(object sender, EventArgs e)
        {
            cmbBranch.DataSource = _uow.db.tbl_branches.Select(x => new { x.Id, x.branch_name }).ToList();
            cmbBranch.DisplayMember = "branch_name";
            cmbBranch.ValueMember = "Id";

            if (_uow.db.tbl_branches.Any())
            {
                cmbBranch.SelectedValue = _uow.db.tbl_branches.FirstOrDefault().Id;
            }
        }
        private void btnLogo_Click(object sender, EventArgs e)
        {
            Data.ImportantFunctions.UploadImage(logoPicture);
        }

        private async void AddCompany_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق: إذا لم تكن الشركة مضافة مسبقاً، أو إذا قام المستخدم بتغيير الاسم المكتوب عن الاسم المسجل (تريد إضافة شركة جديدة)
                if (Program.currentCompany == null)
                {
                    await Fun_AddCompany();
                }
                else
                {
                    // اختياري: يمكنك هنا استدعاء دالة التعديل UpdateCompanyAsync إذا كان البيزنس يدعم ذلك، 
                    // أو ببساطة نعتمد السجل الموجود طالما لم يتغير اسم الشركة.
                    // في حالتنا سنعتبر السجل الحالي صالحاً ونمر للشاشة التالية.
                }

                if (await _uow.db.tbl_Company.CountAsync() > 0)
                {
                    hideAll();
                    BranchesPanel.Visible = true;

                    // جلب أول فرع مسجل لعرض بياناته تلقائياً إن وجد
                    var existingBranch = await _uow.db.tbl_branches.FirstOrDefaultAsync();
                    if (existingBranch != null)
                    {
                        Program.currentBranch = existingBranch;
                        txtBrName.Text = existingBranch.branch_name ?? "";
                        txtBrRes.Text = existingBranch.branch_manager ?? "";
                        txtBrAddres.Text = existingBranch.branch_address ?? "";
                        txtBrPhone.Text = existingBranch.branch_phone ?? "";
                        txtBrMob1.Text = existingBranch.branch_mobile ?? "";
                        txtBrMob2.Text = existingBranch.branch_mobile2 ?? "";
                        txtBrMAil.Text = existingBranch.email ?? "";
                    }
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private async void AddBranch_Click_1(object sender, EventArgs e)
        {
            try
            {
                // التحقق: نقوم بالإضافة فقط إذا لم يكن هناك فرع الحالي مسجل في البرنامج
                if (Program.currentBranch == null)
                {
                    await Fun_AddBranch();
                }
                else
                {
                    // إذا كان الفرع موجوداً مسبقاً، نحدث الاسم فقط بذاكرة البرنامج للتأكيد
                    Program.currentBranch.branch_name = txtBrName.Text;
                }

                if (await _uow.db.tbl_branches.CountAsync() > 0)
                {
                    hideAll();
                    StoresPanel.Visible = true;

                    // جلب أول مخزن مسجل لعرض بياناته تلقائياً إن وجد
                    var existingStore = await _uow.db.tbl_stores.FirstOrDefaultAsync();
                    if (existingStore != null)
                    {
                        StoreId = existingStore.Id;
                        txtStoreResident.Text = existingStore.store_resident ?? ""; // تأكد من مسميات الحقول بقاعدة بياناتك
                        txtStorePhone.Text = existingStore.store_phone ?? "";
                        txtStoreAdress.Text = existingStore.store_address ?? "";
                        // لتعبئة اسم المخزن، افترضت أنك تعرضه في حقل، تأكد من اسم الأداة الصحيح لديك (مثلاً txtStoreName)
                        txtBrName.Text = existingStore.store_name ?? "";
                    }
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private async void AddStore_Click_1(object sender, EventArgs e)
        {
            try
            {
                // التحقق: نتحقق من متغير StoreId الخاص بالفورم، إذا كان فارغاً ننشئ مخزن جديد
                if (string.IsNullOrEmpty(StoreId))
                {
                    await Fun_AddStore();
                }

                if (await _uow.db.tbl_stores.CountAsync() > 0)
                {
                    hideAll();
                    UserPanel.Visible = true;

                    // جلب أول مستخدم مسجل إن وجد
                    var existingUser = await _uow.db.tbl_users.FirstOrDefaultAsync();
                    if (existingUser != null)
                    {
                        Program.CurrentUser = existingUser;
                        txtuserFullName.Text = existingUser.user_name ?? "";
                        txtUser.Text = existingUser.user_username ?? "";
                        txtEmail.Text = existingUser.user_email ?? "";
                    }
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private async void AddUserAndFinish_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق: إذا كان هناك مستخدم مسجل بالفعل في النظام لا نقم بإضافة مستخدم جديد
                if (Program.CurrentUser == null)
                {
                    await Fun_AddUser();
                }

                if (await _uow.db.tbl_users.AnyAsync())
                {
                    isClosing = true;
                    _uow = new UnitOfWork(Program.CS, Program.SysK, 1, Program.sync, Program.pos, Program.CurrentUser?.Id);
                    firstInstallBusiness = new FirstInstallBusiness(_uow);
                    await firstInstallBusiness.SetDefaultData();

                    Application.Restart();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    "حدث خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnBackToBranches_Click(object sender, EventArgs e)
        {
            hideAll();
            BranchesPanel.Visible = true;
        }

        private async void btnGotoCompanyInfo_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. جلب أول شركة موجودة في قاعدة البيانات
                var existingCompany = await _uow.db.tbl_Company.FirstOrDefaultAsync();

                if (existingCompany != null)
                {
                    // 2. حفظ كائن الشركة في ذاكرة البرنامج كمرجع
                    Program.currentCompany = existingCompany;
                    Program.SysK = existingCompany.SysK;

                    // 3. تعبئة الأدوات (TextBoxes) بالبيانات القادمة من قاعدة البيانات
                    txtCompanyName.Text = existingCompany.branch_name ?? "";
                    txtManager.Text = existingCompany.branch_manager ?? "";
                    txtAddress.Text = existingCompany.branch_address ?? "";
                    txtPhone.Text = existingCompany.branch_phone ?? "";
                    txtMobile.Text = existingCompany.branch_mobile ?? "";
                    txtMobile2.Text = existingCompany.branch_mobile2 ?? "";
                    txtMaila.Text = existingCompany.email ?? "";

                    // تعبئة رابط الصورة إذا وجد
                    logoPicture.ImageLocation = existingCompany.LogoUrl ?? "";

                    // تعبئة الصورة نفسها داخل أداة الـ PictureBox إذا كانت مخزنة كـ byte[]
                    if (existingCompany.logo != null && existingCompany.logo.Length > 0)
                    {
                        using (var ms = new System.IO.MemoryStream(existingCompany.logo))
                        {
                            logoPicture.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        logoPicture.Image = null;
                    }

                    // 4. إظهار لوحة بيانات الشركة للمستخدم ليرى البيانات المخزنة
                    hideAll();
                    CompanyInfoPanel.Visible = true;
                }
                else
                {
                    // 5. إذا كان الجدول فارغاً تماماً، نفرغ الحقول لكتابة شركة جديدة
                    ClearCompanyFields();

                    hideAll();
                    CompanyInfoPanel.Visible = true;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"حدث خطأ أثناء تحميل بيانات الشركة: {ex.Message}");
            }
        }

        private void ClearCompanyFields()
        {
            txtCompanyName.Text = "";
            txtManager.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            txtMobile.Text = "";
            txtMobile2.Text = "";
            txtMaila.Text = "";
            logoPicture.Image = null;
            logoPicture.ImageLocation = "";
            Program.currentCompany = null; // تفريغ المتغير العام أيضاً
        }

        private void btnBackToStores_Click(object sender, EventArgs e)
        {
            hideAll();
            StoresPanel.Visible = true;
        }

        private void btnBackToCompany_Click(object sender, EventArgs e)
        {
            hideAll();
            CompanyInfoPanel.Visible = true;
        }

        public async Task Fun_AddStore()
        {
            try
            {
                string StoreName = txtBrName.Text.Trim(); // تنبيه: تأكد هل هذا الـ TextBox مخصص للمخزن أم للفرع؟
                if (string.IsNullOrEmpty(StoreName))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("قم بإدخال اسم المخزن", "انتبه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int? br_Id = cmbBranch.SelectedValue as int?;
                if (br_Id == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("برجاء اختيار الفرع أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbBranch.Focus();
                    return;
                }
                var storeDto = new StoreDTO
                {
                    Name = StoreName,
                    StoreResident = txtStoreResident.Text ?? "",
                    Phone = txtStorePhone.Text ?? "",
                    Address = txtStoreAdress.Text ?? "",
                    branch_id = br_Id.Value,
                };

                var result = await firstInstallBusiness.AddStoreAsync(storeDto, Program.SysK, StoreId);
                StoreId = result.Id;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        public async Task Fun_AddBranch()
        {
            try
            {
                string BranchName = txtBrName.Text.Trim();
                if (string.IsNullOrEmpty(BranchName))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("قم بإدخال اسم الفرع", "انتبه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var BranchDto = new BranchDTO
                {
                    Name = txtBrName.Text,
                    Manager = txtBrRes.Text ?? "",
                    Address = txtBrAddres.Text ?? "",
                    Email = txtBrMAil.Text ?? "",
                    Phone = txtBrPhone.Text ?? "",
                    Mobile1 = txtBrMob1.Text ?? "",
                    Mobile2 = txtBrMob2.Text ?? "",
                    companyId = Program.currentCompany.Id
                };

                var result = await firstInstallBusiness.AddBranchAsync(BranchDto, Program.SysK, Program.currentBranch?.Id);
                Program.currentBranch = result;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        public async Task Fun_AddUser()
        {
            try
            {
                string Name = txtuserFullName.Text.Trim();
                string UserName = txtUser.Text.Trim(); // تم تصحيح الأداة لتقرأ من التكست الصحيح بدلاً من تكرار الاسم الرباعي
                string pass = txtPassword.Text.Trim(); // تم تصحيح الأداة لتقرأ الباسورد الصحيح

                if (string.IsNullOrEmpty(Name))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("قم بإدخال الاسم الرباعي ", "انتبه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(UserName))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("قم بإدخال اسم المستخدم", "انتبه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(pass))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("قم بإدخال كلمه المرور", "انتبه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var UserDTO = new UserDTO
                {
                    Name = Name,
                    Email = txtEmail.Text ?? "",
                    username = UserName,
                    Pass = Functions.Encrypt(pass),
                    BranchId = Program.currentBranch.Id,
                };

                var result = await firstInstallBusiness.AddUserAsync(UserDTO, Program.SysK);
                Program.CurrentUser = result;

                DevExpress.XtraEditors.XtraMessageBox.Show($"مرحباً بك {UserName}");
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async Task Fun_AddCompany()
        {
            try
            {
                string companyName = txtCompanyName.Text.Trim();
                if (string.IsNullOrEmpty(companyName))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("قم بإدخال اسم الشركة", "انتبه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCompanyName.Focus();
                    return;
                }

                var CompanyDTO = new CompanyDTO
                {
                    Name = companyName,
                    Email = txtMaila.Text ?? "",
                    Phone = txtPhone.Text ?? "",
                    Address = txtAddress.Text ?? "",
                    Manager = txtManager.Text ?? "",
                    Mobile1 = txtMobile.Text ?? "",
                    Mobile2 = txtMobile2.Text ?? "",
                    LogoUrl = logoPicture.ImageLocation ?? "",
                    Logo = logoPicture.Image != null ? Data.ImportantFunctions.ImageToByteArray(logoPicture.Image) : null
                };
                var result = await firstInstallBusiness.AddCompanyAsync(CompanyDTO, Program.currentCompany?.Id);
                Program.SysK = result.SysK;
                Program.currentCompany = result;
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var sb = new StringBuilder();
                foreach (var eve in ex.EntityValidationErrors)
                {
                    sb.AppendLine($"Entity: {eve.Entry.Entity.GetType().Name}");
                    foreach (var ve in eve.ValidationErrors)
                    {
                        sb.AppendLine($"- Property: {ve.PropertyName}");
                        sb.AppendLine($"  Error: {ve.ErrorMessage}");
                    }
                    sb.AppendLine();
                }
                MessageBox.Show(sb.ToString(), "EF Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }
    }
}