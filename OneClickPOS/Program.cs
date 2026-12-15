using System.IO;
using System.Windows.Forms;
using OneClickPOS.Administration;
using OneClickPOS.ConfigBusiness.ConnectionStringBusiness;
using OneClickPOS.ConfigBusiness.NewDatabaseBusiness;
using System;
using OneClickData;
using OneClickData.Models;
using System.Linq;
using OneClickPOS.Auth;
using System.Collections.Generic;
using System.Data.SqlClient;
using OneClickPOS.Data.EMenuData.Models;
using System.Threading.Tasks;
using static OneClickPOS.Administration.frmInstall;
using System.Net;
using Newtonsoft.Json;
using OneClickPOS.Data;
using OneClickBusiness.Auto_Mapper;
using System.Threading;
using OneClickPOS.Extensions;
using OneClickData.Extentions;
using System.Configuration;
using Microsoft.PointOfService;
using Microsoft.Win32;
using System.Globalization;
using OneClickBusiness.Resources;

namespace OneClickPOS
{
    public static class Program
    {
        public static string EMenuToken = null;
        public static string EMenuSerial = null;
        public static Data.EMenuData.Models.EMenuUser EMenuUser = null;

        public static System.Windows.Forms.Timer InternetCheker = new System.Windows.Forms.Timer();
        public static System.Windows.Forms.Timer ActivationChecker = new System.Windows.Forms.Timer();
        
        public static int printCounter = 0;
        public static string CS = null;
        public static bool IsNewDatabase = false;
        public static int? DeviceLogoId = null;
        public static string Casher_Id;
 
        public static string ClientId;
        public static string EmployeeId;
        public static string Session_Id = null;
        public static string SysK;
        public static bool Authourized = false;
        public static bool sync;
        public static bool pos;
        public static bool CheckWhatsappSupscriptionOnline = false;
        public static bool wb_subscriped = false;
        
        public static bool IsLoggedIn = false;
        public static bool NeedWBLoginning = true;
        public static string DefaultCatId = null;
        public static string ChoosenTableId = null;
        public static string ChoosenTableOrderId = null;
        public static EMenu EMenu = null;
        public static tbl_users CurrentUser = null;
        public static tbl_branches currentBranch = null;
        public static tbl_casher_sessions CurrentSession = null;
        public static tbl_cashier_machines Machine = null;
        public static tbl_Company currentCompany = null;
        public static List<int> CurrentUserPermissions = new List<int>();
        public static LineDisplay lineDisplay;
        public static PosExplorer explorer;
        public static List<string> SaleScreenItemList = null;
        public static bool SentItem = false;
        public static string ItemId = "";

        public static string ServerName = "192.168.1.150";
        public static string serverDbName = "OneClick";


        public static bool SyncWorking = false;
        public static bool IsRestarting { get; set; } = false;
        [STAThread]
        static void Main()
        {
          
            POSLanguageHelper.ApplyLanguage(Properties.Settings.Default.culture);

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
   
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            AutoMapperConfig.Register();

            DevExpress.UserSkins.BonusSkins.Register();
            DevExpress.Skins.SkinManager.EnableFormSkins();
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Xmas 2008 Blue");

            DevExpress.XtraSplashScreen.SplashScreenManager.ShowDefaultWaitForm(
                Messages.LoadingSystem,
                Messages.PleaseWaitDots
            );
            DevExpress.XtraEditors.WindowsFormsSettings.ForceDirectXPaint();
            DevExpress.XtraEditors.WindowsFormsSettings.AllowPixelScrolling = DevExpress.Utils.DefaultBoolean.True;
            DevExpress.XtraEditors.WindowsFormsSettings.AnimationMode = DevExpress.XtraEditors.AnimationMode.DisableAll;
            DevExpress.XtraEditors.WindowsFormsSettings.ScrollUIMode = DevExpress.XtraEditors.ScrollUIMode.Touch;

            PreloadDevExpressTypes();
            PreloadHeavyControls();
            WarmUpDevExpressForms();

            DevExpress.XtraSplashScreen.SplashScreenManager.CloseDefaultWaitForm();

            ActivationChecker.Interval = 60000 * 5; // 5 دقايق
            ActivationChecker.Tick += ActivationChecker_Tick;
            ActivationChecker.Start();

            #region CS Business
            CS = CSHelper.Load();

            // 1. لو مفيش Connection String أصلاً -> يفتح شاشة الإعدادات عادي
            if (string.IsNullOrWhiteSpace(CS))
            {
                new frmConnectionStringSetting().ShowDialog();
                CS = CSHelper.Load();
            }

            // 2. لو فيه Connection String (سواء كان موجود مسبقاً أو لسه محفوظ)
            if (!string.IsNullOrWhiteSpace(CS))
            {
                sync = ConfigurationManager.AppSettings["synchronization"]?.ToString() == "1";
                pos = ConfigurationManager.AppSettings["Pos"]?.ToString() == "1";

                if (IsNewDatabase)
                {
                    ConfigBusiness.ConnectionStringBusiness.CSHelper.EnsureDatabaseExists();
                }
                else
                {
                    if (CSHelper.CanConnect(CS))
                    {
                        GoToAfterCreateDB();
                    }
                    else
                    {
                        // جلب سبب المشكلة الفعلي وعرضه في MessageBox ثم إغلاق البرنامج
                        string errorDetails = string.Empty;
                        try
                        {
                            using (var con = new SqlConnection(CS))
                            {
                                con.Open();
                            }
                        }
                        catch (Exception ex)
                        {
                            errorDetails = "\n\nتفاصيل الخطأ:\n" + ex.Message;
                        }

                        MessageBox.Show(
                            "غير قادر على الاتصال بقاعدة البيانات !!" + errorDetails,
                            "خطأ في الاتصال",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        Application.Exit();
                    }
                }
            }
            #endregion



        }
        public static void GoToAfterCreateDB()
        {
            Entities db = new Entities(CS);


            if (Convert.ToInt32("select count(*) from tbl_users".ExecuteScalar(CS)) == 0)
            {
                Application.Run(new frmFirstInstallition());

            }
            else
            {
                string hddinfo = Functions.Encrypt(Data.ImportantFunctions.getHDDInfo().Trim());
                string mbSerial = Functions.Encrypt(Data.ImportantFunctions.GetMotherBoardSerial().Trim());
                string processorId = Functions.Encrypt(Data.ImportantFunctions.getProcessorID().Trim());

                bool done = false;
                DeviceLogoId = Convert.ToInt32($"select DeviceId from Logo where LOGO LIKE N'%{hddinfo}%' and LOGO LIKE N'%{processorId}%' and LOGO LIKE N'%{mbSerial}%'".ExecuteScalar(CS));
                if (DeviceLogoId > 0) done = true;
                else
                {
                    DeviceLogoId = Convert.ToInt32($"select DeviceId from Logo where LOGO LIKE N'%{processorId}%' and LOGO LIKE N'%{mbSerial}%'".ExecuteScalar(CS));
                    if (DeviceLogoId > 0) done = true;
                    else
                    {
                        DeviceLogoId = Convert.ToInt32($"select DeviceId from Logo where LOGO LIKE N'%{processorId}%' and LOGO LIKE N'%{hddinfo}%'".ExecuteScalar(CS));
                        if (DeviceLogoId > 0) done = true;
                        else
                        {
                            DeviceLogoId = Convert.ToInt32($"select DeviceId from Logo where LOGO LIKE N'%{hddinfo}%' and LOGO LIKE N'%{mbSerial}%'".ExecuteScalar(CS));
                            if (DeviceLogoId > 0) done = true;
                        }
                    }
                }


                if (done)
                {
                    // جلب الفرع مباشرة بدون استخدام Count() مسبقاً لتوفير استعلام قاعدة البيانات
                    var branch = db.tbl_branches.FirstOrDefault();
                    if (branch != null)
                    {
                        // تعيين القيمة بناءً على وجود الفرع وحالة WhatsappActive
                        CheckWhatsappSupscriptionOnline = branch != null && branch.WhatsappActive == true;

                        // مزامنة اللغة من الداتابيز وتحديث الـ Local Settings
                        // نفترض إن عمود local قيمته "English" أو "Arabic"
                        POSLanguageHelper.ApplyLanguage(branch.Locale);
                    }


                    // call actual API if needed



                    Application.Run(new frmNewLogin());
                }
                else
                {
                    Application.Run(new frmInstall());
                    Application.Run(new frmNewLogin());
                }
            }
        }
        private static bool EnsureValidConnection()
        {
            // لو فاضي أو مش قادر يفتح -> افتح شاشة الإعداد مرة أو أكثر لحد ما المستخدم يقفل
            while (string.IsNullOrWhiteSpace(CS) || !CSHelper.CanConnect(CS))
            {
                Application.Run(new frmConnectionStringSetting());

                CS = CSHelper.Load();

                // المستخدم قفل شاشة الإعداد من غير حفظ
                if (string.IsNullOrWhiteSpace(CS))
                    return false;
            }
            return true;
        }

        private static void ActivationChecker_Tick(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                try
                {
                    bool conected = CheckForInternetConnection();
                    if (conected)
                    {
                        using (var client = new WebClient())
                        using (var stream = client.OpenRead("http://www.google.com"))
                        {
                            Entities db = new Entities(Program.CS);
                            foreach (var deviceId in db.Logoes.Where(p => p.DeviceId != null).Select(x => x.DeviceId).Distinct())
                            {
                                var url = $"http://customers.zahran4it.com/api/NewDevice/GetDevice?id={deviceId}&Key=OneClick";
                                var clientt = new System.Net.Http.HttpClient();
                                var response = await clientt.GetAsync(url);
                                var responseString = await response.Content.ReadAsStringAsync();
                                var result = JsonConvert.DeserializeObject<object>(responseString);
                                Logo logo = db.Logoes.FirstOrDefault(p => p.DeviceId == deviceId);
                                if (logo.DeviceId == DeviceLogoId && logo.LOGO1 == null)
                                {
                                    Application.Exit();
                                }

                                if (result == null || result.ToString().Trim() == "")
                                {
                                    if (logo != null)
                                    {
                                        logo.LOGO1 = null;
                                        db.SaveChanges();

                                        if (logo.DeviceId == DeviceLogoId)
                                        {
                                            Application.Exit();
                                        }
                                    }
                                }
                                else
                                {
                                    if (logo != null)
                                    {
                                        logo.LOGO1 = result.ToString();
                                        db.SaveChanges();
                                        if (logo.LOGO1.Contains("VER2") == false)
                                        {
                                            var deviceInfo = new DeviceBusiness();

                                            int DeviceId = logo.DeviceId ?? 0;
                                            //هنا بقا هنعدل البيانات عشان نكمل مواصفات الجهاز 
                                            // نجيب بيانات الهاردات (بحد أقصى 2)
                                            var drives = deviceInfo.GetDrives();

                                            var dto = new NewDeviceDTO
                                            {
                                                CustomerCode = "",

                                                // المعرفات الأساسية
                                                HDDId = Data.ImportantFunctions.getHDDInfo().Trim(),
                                                MBId = Data.ImportantFunctions.GetMotherBoardSerial().Trim(),
                                                ProcessorId = Data.ImportantFunctions.getProcessorID().Trim(),

                                                // بيانات إضافية
                                                DeviceType = deviceInfo.GetDeviceType(),
                                                CaseType = deviceInfo.GetCaseType(),
                                                DeviceModel = deviceInfo.GetDeviceModel(),
                                                ProcessorName = deviceInfo.GetProcessorName(),
                                                MotherboardName = deviceInfo.GetMotherboardName(),
                                                MacAddress = deviceInfo.GetMacAddress(),
                                                RamSize = deviceInfo.GetRamSize(),

                                                // بيانات الهارد الأول (لو موجود)
                                                Drive1Model = drives.Length > 0 ? drives[0].Model : null,
                                                Drive1Type = drives.Length > 0 ? drives[0].Type : null,
                                                Drive1Serial = drives.Length > 0 ? drives[0].Serial : null,
                                                Drive1Size = drives.Length > 0 ? drives[0].Size : null,

                                                // بيانات الهارد الثاني (لو موجود)
                                                Drive2Model = drives.Length > 1 ? drives[1].Model : null,
                                                Drive2Type = drives.Length > 1 ? drives[1].Type : null,
                                                Drive2Serial = drives.Length > 1 ? drives[1].Serial : null,
                                                Drive2Size = drives.Length > 1 ? drives[1].Size : null
                                            };
                                            var data = new frmInstall().PutNewDevice(DeviceId, dto);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        InternetCheker.Start();
                        ActivationChecker.Stop();
                    }
                }
                catch (Exception )
                {
                }
            });
        }

        //public static bool CheckForInternetConnection()
        //{
        //    try
        //    {
        //        using (var client = new WebClient())
        //        using (client.OpenRead("http://google.com/generate_204"))
        //            return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}

            

        public static bool CheckForInternetConnection()
        {
            try
            {
                // Using HttpWebRequest gives us a built-in Timeout property
                var request = (HttpWebRequest)WebRequest.Create("http://google.com/generate_204");
                request.Timeout = 5000; // 5 seconds timeout
                request.Method = "HEAD"; // We only need headers, faster than GET
        
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            GlobalExceptionHandler.Handle(e.Exception);
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private static void PreloadDevExpressTypes()
        {
            var _ = new Type[]
            {
        typeof(DevExpress.XtraEditors.TextEdit),
        typeof(DevExpress.XtraEditors.SimpleButton),
        typeof(DevExpress.XtraEditors.LabelControl),
        typeof(DevExpress.XtraBars.Ribbon.RibbonControl),
        typeof(DevExpress.XtraGrid.GridControl),
        typeof(DevExpress.XtraGrid.Views.Grid.GridView),
        typeof(DevExpress.XtraEditors.XtraForm)
            };
        }

        private static void PreloadHeavyControls()
        {
            var grid = new DevExpress.XtraGrid.GridControl();
            var view = new DevExpress.XtraGrid.Views.Grid.GridView(grid);
            grid.MainView = view;
            grid.CreateControl();

            var ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            ribbon.CreateControl();
        }

        private static void WarmUpDevExpressForms()
        {
            using (var f = new DevExpress.XtraEditors.XtraForm())
            {
                f.Text = "WarmUp";
                f.ShowInTaskbar = false;
                f.Opacity = 0; // مخفي
                f.Show();
                f.CreateControl();
                Application.DoEvents();
                f.Close();
            }
        }

        public static T GetOrCreateForm<T>(Func<T> factory = null) where T : Form
        {
            // ابحث في الفورمات المفتوحة حاليًا
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is T existingForm && !existingForm.IsDisposed)
                {
                    return existingForm;
                }
            }

            // لو مش موجودة، أنشئها باستخدام factory (لو موجود) أو constructor فارغ
            T newForm = factory != null ? factory() : Activator.CreateInstance<T>();
            newForm.Show();
            return newForm;
        } //pri

        public static void SetWebBrowserIE11()
        {
            var appName = System.IO.Path.GetFileName(Application.ExecutablePath);
            using (var key = Registry.CurrentUser.CreateSubKey(
                @"Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION"))
            {
                key.SetValue(appName, 11001, RegistryValueKind.DWord); // Force IE11 mode
            }
        }
    }
}