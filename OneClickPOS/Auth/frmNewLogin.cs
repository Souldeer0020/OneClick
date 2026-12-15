using OneClickPOS.Administration;
using OneClickBusiness.Base;
using OneClickData;
using OneClickData.Models;
using OneClickPOS.UsersOld;
using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Collections.Generic;
using OneClickBusiness.Sync;
using OneClickBusiness.DTOS;
using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Resources;

namespace OneClickPOS.Auth
{
    public partial class frmNewLogin : Form
    {
        private UnitOfWork uow;
        int deviceId = 0;
        bool activated = false;
        bool isCodeClosing;
        ImportantFunctions d;
        Functions f = new Functions(Program.CS);
        public frmNewLogin()
        {
            InitializeComponent();
            this.ActiveControl = UsernameTextBox;
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine?.Id ?? 0, Program.sync, Program.pos, Program.CurrentUser?.Id);
            d = new ImportantFunctions(uow);

        }

        private async void frmNewLogin_Load(object sender, EventArgs e)
        {
            try
            {
                if (!uow.db.tbl_admin.Any())
                {
                    var users = uow.db.tbl_users.ToList();

                    foreach (var item in users)
                    {
                        item.user_password = Functions.Encrypt(item.user_password);

                        if (!string.IsNullOrEmpty(item.CommandsPassword))
                            item.CommandsPassword = Functions.Encrypt(item.CommandsPassword);

                        if ((item.Is_Admin == true || item.Is_SuperAdmin == true) && item.Authourized == true)
                        {
                            uow.db.tbl_admin.Add(new tbl_admin()
                            {
                                Id = Guid.NewGuid().ToString(),
                                UserId = Functions.Encrypt(item.Id),
                                IsDeleted = false,
                                InsertDate = DateTime.Now,
                                SysK = item.SysK
                            });
                        }
                    }

                    uow.db.SaveChanges();
                }

                await Task.Run(() => getDeciveCode());
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorLoadingScreen, ex.Message));
            }
        }
        private void getDeciveCode()
        {
            try
            {
                foreach (var logo in uow.db.Logoes.Where(p => p.DeviceId != null))
                {
                    activated = checkLogo(logo);
                    if (activated)
                    {
                        deviceId = logo.DeviceId ?? 0;
                        break;
                    }
                }

                if (activated)
                {
                    if (lblActivationStatus.InvokeRequired)
                    {
                        lblActivationStatus.Invoke(new Action(() =>
                        {
                            lblActivationStatus.Text = string.Format(Messages.ActivatedVersionWithDevice, deviceId);
                        }));
                    }
                    else
                    {
                        lblActivationStatus.Text = string.Format(Messages.ActivatedVersionWithDevice, deviceId);
                    }
                }
            }
            catch
            {
            }
        }
        private bool checkLogo(Logo logo)
        {
            if (logo != null)
            {
                string hddinfo = Data.ImportantFunctions.getHDDInfo().Trim();
                string mbSerial = Data.ImportantFunctions.GetMotherBoardSerial().Trim();
                string processorId = Data.ImportantFunctions.getProcessorID().Trim();

                if (logo.LOGO1 == null)
                    return false;

                int c = 0;
                var lic = Data.ImportantFunctions.decSerial(logo.LOGO1);
                if (lic.hdd == hddinfo)
                    c++;
                if (lic.mb == mbSerial)
                    c++;
                if (lic.processor == processorId)
                    c++;
                if (c >= 2)
                {
                    return true;
                }
                return false;
            }
            return false;
        }
        private void UsernameTextBox_TextChanged(object sender, EventArgs e)
        {
            lblUserName.Visible = string.IsNullOrEmpty(UsernameTextBox.Text);
        }
        private void frmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!isCodeClosing)
                Application.Exit();
        }
        private void lblUserName_Click(object sender, EventArgs e)
        {
            UsernameTextBox.Focus();
        }
        private void lblPassword_Click(object sender, EventArgs e)
        {
            PasswordTextBox.Focus();
        }
        private async void UsernameTextBox_Leave(object sender, EventArgs e)
        {
            string userName = UsernameTextBox.Text.Trim();

            try
            {
                bool noUsers = await Task.Run(() => !uow.db.tbl_users.Any());

                if (noUsers)
                {
                    var form = new frmFirstInstallition();
                    form.Closed += (s, args) => this.Close();
                    form.Show();
                    return;
                }

                if (!string.IsNullOrEmpty(userName))
                {
                    var userExists = await Task.Run(() => uow.db.tbl_users.Any(p => p.user_username == userName));
                    if (!userExists)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.UsernameNotLinkedToAnyAccount);
                        return;
                    }

                    var user = await Task.Run(() => uow.db.tbl_users.FirstOrDefault(p => p.user_username == userName));
                    if (user?.user_password == null)
                    {
                        new frmChangePassword(true, user.Id).ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.GeneralError, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UsernameTextBox_Click(object sender, EventArgs e)
        {
            UsernameTextBox.BackColor = Color.White;
            panel3.BackColor = Color.White;
            panel4.BackColor = SystemColors.Control;
            PasswordTextBox.BackColor = SystemColors.Control;
        }
        private void PasswordTextBox_Click(object sender, EventArgs e)
        {
            panel4.BackColor = Color.White;
            PasswordTextBox.BackColor = Color.White;
            UsernameTextBox.BackColor = SystemColors.Control;
            panel3.BackColor = SystemColors.Control;
        }
        private void PasswordTextBox_TextChanged(object sender, EventArgs e)
        {
            lblPassword.Visible = string.IsNullOrEmpty(PasswordTextBox.Text);
            //}
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void OK_Click_1(object sender, EventArgs e)
        {
            try
            {
                string pass = Functions.Encrypt(PasswordTextBox.Text);

                // بدء الـ Transaction لتغليف كل عمليات الداتا بيز
                using (var tr = uow.db.Database.BeginTransaction())
                {
                    try
                    {
                        var user = uow.db.tbl_users.FirstOrDefault(p => p.user_username == UsernameTextBox.Text && p.user_password == pass && p.Authourized == true);

                        if (user != null)
                        {
                            // 1. إعداد بيانات المستخدم والفرع
                            SetupUserEnvironment(user);

                            // 2. التحقق من الجهاز وتسجيله (بداخلها SaveChanges و ServerChanges)
                            ResolveCurrentMachine();

                            // 3. التحقق من الجلسة (اليومية)
                            ResolveCurrentSession(user.Id);

                            // 4. تسجيل الدخول في اللوج
                            d.InsertIntoLog("tbl_users", "تسجيل الدخول", "تسجيل الدخول", "تم تسجيل الدخول بإسم " + user.user_name, null, null, user.Id);

                            // إذا وصلنا ل هنا معناها كل حاجة تمت بنجاح، نعمل Commit للتغييرات
                            tr.Commit();

                            // 5. فتح الشاشة الرئيسية (خارج الـ Transaction عشان الترانزكشن ماتبقاش مفتوحة طول ما الفورم مفتوحة)
                            isCodeClosing = true;
                            this.Hide();

                            if (ConfigurationManager.AppSettings["Home"].ToString() == "0")
                            {
                                var Home = new FrmNewHomeDev();
                                Home.Closed += (s, args) => this.Close();
                                Home.Show();
                            }
                        }
                        else
                        {
                            // لا داعي لعمل Rollback هنا لأنه لم يتم عمل أي SaveChanges
                            DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvalidUsernameOrPassword);
                        }
                    }
                    catch (Exception ex)
                    {
                        // في حال حدوث أي خطأ أثناء الحفظ أو الـ ServerChanges، نرجع كل حالة لما كانت عليه
                        tr.Rollback();
                        DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                // Cath خارجي في حال فشل إنشاء الـ Transaction نفسه (مثلاً الاتصال بالداتا مقفول)
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// تهيئة متغيرات البرنامج بالمعلومات الخاصة بالمستخدم والفرع
        /// </summary>
        private void SetupUserEnvironment(tbl_users user)
        {
            Program.CurrentUser = user;
            Program.Casher_Id = user.Id;
            Program.CurrentUserPermissions = f.getUserPermissions(user.Id);
            Program.SysK = user.SysK;
            Program.currentBranch = uow.db.tbl_branches.Find(user.branch_id, Program.SysK);
            Program.currentCompany = uow.db.tbl_Company.FirstOrDefault(v => v.Id == Program.currentBranch.company_Id );
        }

        /// <summary>
        /// البحث عن جهاز الكاشير أو إنشائه تلقائياً (بنمط الـ Config) + تسجيل التغييرات للسيرفر
        /// </summary>
        private void ResolveCurrentMachine()
        {
            string MachineName = GetMachineName();

            // البحث عن الجهاز بالاسم
            var _Machine = uow.db.tbl_cashier_machines.FirstOrDefault(p => p.Name == MachineName);

            if (_Machine != null)
            {
                Program.Machine = _Machine;
            }
            else
            {
                // الجهاز غير موجود -> نقوم بإنشائه
                var machine = new tbl_cashier_machines()
                {
                    Id = (uow.db.tbl_cashier_machines.Max(n => (int?)n.Id) ?? 0) + 1,
                    Name = MachineName,
                    BranchId = Program.currentBranch.Id,
                    BillCopies = 1,
                    SysK = Program.SysK,
                    CreatedDate = DateTime.Now,
                    CreatedUserId = uow.UserId
                };

                uow.db.tbl_cashier_machines.Add(machine);
                uow.db.SaveChanges(); // أول Save
                Program.Machine = machine;

                // تسجيل عملية الإضافة في نظام الـ Sync (السيرفر)
                ServerChanges.SaveServerChanges(new ServerChangeDTO
                {
                    connectionStr = uow.CS,
                    tableName = "tbl_cashier_machines",
                    action = ServerAction.Insert,
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", machine.Id.ToString()) },
                    machineId = uow.MachineId, // ملاحظة: لو المتغير ده بيتقرأ من الكونفق هيكون أحسن، عشان الماشين الجديدة مكنتش لسه مسجلة
                    synchronization = uow.sync,
                    pos = uow.pos,
                    SysK = Program.SysK
                });
            }
        }

        /// <summary>
        /// قراءة اسم الجهاز من الكونفق أو من نظام الويندوز
        /// </summary>
        private string GetMachineName()
        {
            try
            {
                var appSet = ConfigurationManager.AppSettings;
                string machineName = appSet["MachineName"];

                if (machineName == null || string.IsNullOrEmpty(machineName))
                {
                    return Environment.MachineName.ToString();
                }
                return machineName;
            }
            catch
            {
                return Environment.MachineName.ToString();
            }
        }

        /// <summary>
        /// تحديد الجلسة (اليومية) المفتوحة للمستخدم على هذا الجهاز تحديداً
        /// </summary>
        /// <summary>
        /// تحديد الجلسة (اليومية) المفتوحة
        /// إذا كان UseOneSession = true يبحث عن أي وردية مفتوحة في الفرع
        /// وإلا يبحث عن وردية المستخدم على هذا الجهاز تحديداً
        /// </summary>
        private void ResolveCurrentSession(string userId)
        {
            tbl_casher_sessions session;

            // التحقق مما إذا كان الفرع يستخدم جلسة واحدة لجميع المستخدمين
            bool useOneSession = Program.currentBranch?.UseOneSession ?? false;

            if (useOneSession)
            {
                // حالة جلسة واحدة: نبحث عن أي وردية مفتوحة في هذا الفرع فقط
                session = uow.db.tbl_casher_sessions
                    .Where(p => p.Branch_Id == Program.currentBranch.Id &&
                                p.Status == true)
                    .OrderBy(p => p.DateFrom)
                    .FirstOrDefault();
            }
            else
            {
                // حالة جلسات متعددة: نبحث عن وردية هذا المستخدم على هذا الجهاز تحديداً
                session = uow.db.tbl_casher_sessions
                    .Where(p => p.Branch_Id == Program.currentBranch.Id &&
                                p.Casher_Id == userId &&
                                p.Status == true &&
                                p.CacherMachineId == Program.Machine.Id)
                    .OrderBy(p => p.DateFrom)
                    .FirstOrDefault();
            }

            if (session != null)
            {
                Program.Session_Id = session.Id;
            }
            else
            {
                Program.Session_Id = null;
            }
        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                PasswordTextBox.PasswordChar = '\0';

            else
                PasswordTextBox.PasswordChar = '*';
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
