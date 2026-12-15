using static OneClickBusiness.Sync.ServerChanges;
using OneClickPOS.Data.EMenuData.Models;
using OneClickPOS.EmployeeServices;
using OneClickPOS.MainPagesForms;
using OneClickPOS.Data.EMenuData;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using OneClickPOS.PlayStation;
using OneClickPOS.EMenuForms;
using System.Threading.Tasks;
using OneClickPOS.MainCodes;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using OneClickPOS.Inventory;
using System.Configuration;
using System.Windows.Forms;
using OneClickPOS.Customrs;
using OneClickPOS.Accounts;
using OneClickData.Models;
using OneClickPOS.Vendors;
using OneClickPOS.Mortals;
using OneClickPOS.Reports;
using System.Data.Entity;
using OneClickPOS.Stores;
using OneClickPOS.Enums;
using OneClickPOS.Users;
using OneClickPOS.Safes;
using OneClickPOS.Data;
using System.Drawing;
using OneClickData;
using System.Linq;
using System.Data;
using System;
using OneClickPOS.GenericForms;
using OneClickBusiness;
using OneClickBusiness.Helpers;
using OneClickBusiness.Resources;
using OneClickPOS.Assets;
using OneClickPOS.Partners;

namespace OneClickPOS.Auth
{
    public partial class FrmNewHomeDev : DevExpress.XtraEditors.XtraForm
    {
        private UnitOfWork uow;
        ImportantFunctions importantFunction;
        Functions f = new Functions();
        SessionBusiness sessionbus;
        private bool isClosing = false;

        public FrmNewHomeDev()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            sessionbus = new SessionBusiness(uow);
            importantFunction = new ImportantFunctions(uow);
            f = new Functions();
            if (Program.currentBranch.HavePayRoll ?? false)
            {
                btnSalariesManager.Visible = true;
                btnFingerPrint.Visible = true;
            }
            else
            {
                btnSalariesManager.Visible = false;
                btnFingerPrint.Visible = false;
            }

            if (Program.currentBranch.MustUseMoneySafeForTrx == true)
            {
                btnInOutBox.Visible = false;
                btnAddInOutBox.Visible = false;

            }
            else
            {
                btnInOutBox.Visible = true;
                btnAddInOutBox.Visible = true;
            }

            CountTimer.Start();
        }

        // 1. عرف متغير الـ Timer على مستوى الفورم (جوه الكلاس بره أي دالة)
        private async void FrmNewHomeDev_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyMenuStyle();

                if (Program.Machine != null && Program.Machine.BackupIndex != null && Program.Machine.BackupIndex != 3)
                {

                }

                // 💡 المسؤول الوحيد عن المزامنة. 
                // SyncManager.Start() بيشتغل في خلفية بنفسه وبيعمل دورة كل 3 دقايق، مش محتاج Timer فوقه.
                if (ConfigurationManager.AppSettings["synchronization"]?.ToString() == "1" &&
                ConfigurationManager.AppSettings["DevMode"]?.ToString() == "***")
                {

                    // فحص هل الماكينة الحالية مفعّل عليها المزامنة
                    var currentMachine = uow.db.tbl_cashier_machines
                        .AsNoTracking()
                        .FirstOrDefault(m => m.Id == uow.MachineId && m.SysK == uow.SysK && m.IsDeleted != true);

                    if (currentMachine != null && currentMachine.SyncEnabled == true)
                    {
                        

                        var sync = new SyncManager(uow);
                        sync.EnableInitialUpload = ConfigurationManager.AppSettings["Upload"] == "1";
                        sync.Start();
                    }
                }


                btnPlayStationManagement.Visible = ConfigurationManager.AppSettings["PS"].ToString() == "1";
                btnEMenuLogin.Visible = Program.currentBranch.UsingEMenu == true;

                if (Program.Session_Id == null)
                {
                    BtnOpenBoxx.Text = Messages.StartShift;
                }
                else
                {
                    BtnOpenBoxx.Text = Messages.CloseShift;
                }

                if (Program.CurrentUser != null)
                {
                    string userName = Program.CurrentUser.user_name?.Trim();

                    if (!string.IsNullOrWhiteSpace(userName))
                    {
                        lblUserFullName.Text = userName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[0];
                    }
                    else
                    {
                        lblUserFullName.Text = "";
                    }
                }

                if (Data.ImportantFunctions.CheckPermissionById("200") == true)
                {
                    // استدعاء async للدوال
                    await GetCountsAsync();
                    await SalesSessionAsync();
                }

                ConfigureSessionUI();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Load Error: " + ex.Message);
            }
        }

        private void ApplyMenuStyle()
        {

            if (POSLanguageHelper.IsEnglish)
            {
                // القائمة الرئيسية
                ApplyEnglishButtonStyle(Panel150, imageOnRight: false);
               
                gunaAdvenceButton12.ImageAlign = HorizontalAlignment.Left;
                btnActiveOrders.ImageAlign = HorizontalAlignment.Left;
               
                btnTableViewer.ImageAlign = HorizontalAlignment.Left;
                btnTableViewer.TextAlign = HorizontalAlignment.Left;

                btnAddItem.ImageAlign = HorizontalAlignment.Left;
                btnAddItem.TextAlign = HorizontalAlignment.Left;

                btnSaleBill.ImageAlign = HorizontalAlignment.Left;
                btnSaleBill.TextAlign = HorizontalAlignment.Left;

                btnPurchase.ImageAlign = HorizontalAlignment.Left;
                btnPurchase.TextAlign = HorizontalAlignment.Left;

                btnExpencesAddEdit.ImageAlign = HorizontalAlignment.Left;
                btnExpencesAddEdit.TextAlign = HorizontalAlignment.Left;
            }
        }

        private void ApplyEnglishButtonStyle(Control parent, bool imageOnRight)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Guna.UI.WinForms.GunaAdvenceButton btn)
                {
                    btn.TextAlign = HorizontalAlignment.Left;
                    btn.ImageAlign = imageOnRight
                        ? HorizontalAlignment.Right
                        : HorizontalAlignment.Left;
                }

                if (control.HasChildren)
                {
                    ApplyEnglishButtonStyle(control, imageOnRight);
                }
            }
        }

        private void FrmNewHomeDev_SizeChanged(object sender, EventArgs e)
        {
            var screen = this.Size;
            PanelItemsMaster.Size = new Size(gunaShadowPanel7.Width, gunaShadowPanel7.Height - 20);
            var clients = PanelItemsMaster.Controls.OfType<Panel>().ToList();
            foreach (Panel pnl in clients)
            {
                pnl.Width = PanelItemsMaster.Size.Width - 30;
            }

            if (screen.Width < 1300 && screen.Height < 1050)
            {
                lblT.Visible = false;
                lblC.Visible = false;
                lblD.Visible = false;
                lblType.Visible = false;
                gunaShadowPanel11.Size = new Size(207, 42);
            }
            else
            {
                lblT.Visible = true;
                lblC.Visible = true;
                lblD.Visible = true;
                lblType.Visible = true;
                gunaShadowPanel11.Size = new Size(207, 62);
            }
            if (this.IsActive)
                GetActiveClients();
        }

        private void FrmNewHomeDev_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Program.IsRestarting)
            {
                StopAllTimers();
                return;
            }

            // منع الدخول مرتين
            if (isClosing)
                return;

            DialogResult result = DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmBackupBeforeClose,
                Messages.Question,
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }

            StopAllTimers();

            if (result == DialogResult.Yes)
            {
                e.Cancel = true;

                isClosing = true;

                DevExpress.XtraSplashScreen.SplashScreenManager.ShowDefaultWaitForm(Messages.PerformingBackup, Messages.PleaseWait);

                try
                {
                    f.Backup(PathDBBackup());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(string.Format(Messages.BackupError, ex.Message, Environment.NewLine));
                }
                finally
                {
                    DevExpress.XtraSplashScreen.SplashScreenManager.CloseDefaultWaitForm();
                }

                Application.Exit();
            }
            else if (result == DialogResult.No)
            {
                isClosing = true;

                Application.Exit();
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            homeLayout.Visible = !homeLayout.Visible;
            if (homeLayout.Visible)
            {
                btnHome.ForeColor = Color.White;
            }
            else
            {
                btnHome.ForeColor = Color.White;
            }
        }

        #region الرئيسيه

        // الوحدات
        private void btnUnits_Click(object sender, EventArgs e)
        {
            //الوحدات
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmUnitManager());

        }

        // المنيوهات
        private void btnMenus_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmCategoryMenuManager());
        }

        // الأضافات
        private void btnAdditions_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new GenericForms.FrmDataManager(TablesName.Additions));
        }

        // الأقسام
        private void btnCategories_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmCategoryManager());
        }

        // الأصناف
        private void btnItems_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new GenericForms.FrmDataManager(TablesName.Products));
        }

        // مجموعات الاقسام = المجموعات
        private void btnPrinterGroups_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmCategoryGroupManager());
        }

        // اقسام الخامات
        private void btnComponentsCategories_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmCompnentCategoryManager());
        }

        // الخامات
        private void btnComponents_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmComponentManager());
        }

        // الطيارين
        private void btnDeliveryMen_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmDeliveryManager());
        }

        // كابتن الصاله
        private void btnSalaCaptain_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmSalaCaptainManager());
        }

        // الصالات
        private void btnSala_Click(object sender, EventArgs e)
        {

            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmTableCategoriesManager());
        }

        // الطاولات
        private void btnTables_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (uow.db.TablesCategories.Count() > 0)
            {
                FormHelper.ShowAndDispose(new frmTablesManager());
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.RegisterMainHallFirst, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // الاحجام واالمقاسات
        private void btnSizes_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            new GenericForms.FrmDataManager(TablesName.Sizes).ShowDialog();
        }

        // مناطق التوصيل
        private void btnDeliveryAreaCost_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            new GenericForms.FrmDataManager(TablesName.DeliveryAreaCosts).ShowDialog();
        }

        // شرائح الاسعار
        private void btnProductSegments_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowDialogAndDispose(new frmItemSegments());
        }

        #endregion

        private void btnAccountManagement_Click(object sender, EventArgs e)
        {
            AccountLayout.Visible = !AccountLayout.Visible;
            if (AccountLayout.Visible)
            {
                btnAccountManagement.ForeColor = Color.White;
            }
            else
            {
                btnAccountManagement.ForeColor = Color.White;
            }
        }

        #region الحسابات واليوميه

        // الخزائن الرئيسيه
        private void btnMoneySafes_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmSafesManager());
        }

        // حركات علي الخزائن
        private void btnSafeTransacions_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {
                FormHelper.ShowAndDispose(new frmSafeTransacions());
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // تقرير خزنة
        private void btnSafeReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmSafeReport());
        }

        // تسوية الخزائن
        private void btnSafeReconciliation_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {
                FormHelper.ShowAndDispose(new frmSafeSettlement());
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // كشف الخزائن
        private void btnCashSafeStatement_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmSafeStatment());
        }

        //  اليوميات 
        private void btnSessions_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmSessionsManager());
        }

        //  الايرادات والامصروفات
        private void btnSafeReports_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmTreasuryAndSessions());
        }

        // حساب الكابتن
        private void btnCaptainAccounts_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (uow.db.tbl_SalaCaptain.Where(p => p.IsDeleted != true).Count() > 0)
            {
                if (Program.Session_Id != null)
                {
                    FormHelper.ShowAndDispose(new FrmCaptinsAccount());
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.RegisterHallCaptainFirst, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // حساب الدليفري
        private void btnDeliveryAccounts_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (uow.db.tbl_deliverymen.Where(p => p.IsDeleted != true).Count() > 0)
            {
                if (Program.Session_Id != null)
                {
                    FormHelper.ShowAndDispose(new FrmDelieversAccount());
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeliveryDriverRequired, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // المستحقات
        private void btnDues_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmCustomerDepitor());
        }

        // المديونيات
        private void btnDebtors_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmVendorDepitor());
        }

        //أرباح وخسائر
        private void btnProfitAndLoss_Click(object sender, EventArgs e)
        {

            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmProfitsRpt());
        }

        // السحب والايداع
        private void btnInOutBox_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmBoxInOutManager());
        }

        // اضافه سحب وايداع
        private void btnAddInOutBox_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {
                FormHelper.ShowAndDispose(new frmBoxInOutAddEdit());
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // تقرير الخزنه الشهري
        private void btnSafesMonltyReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmMonthAccounts());
        }

        #endregion

        private void btnSaless_Click(object sender, EventArgs e)
        {
            SalesLayout.Visible = !SalesLayout.Visible;
            if (SalesLayout.Visible)
            {
                btnSaless.ForeColor = Color.White;
            }
            else
            {
                btnSaless.ForeColor = Color.White;
            }
        }

        #region المبيعات

        // شاشه البيع
        private void btnSalesScreen_Click(object sender, EventArgs e)
        {
            //فاتورة بيع 
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {
                FormHelper.ShowAndDispose(new frmMakeOrder1026(false));
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //  مرتجع البيع
        private void btnRefundScreen_Click(object sender, EventArgs e)
        {
            //مرتجع البيع
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {

                FormHelper.ShowAndDispose(new frmMakeOrder1026(true));
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // بحث عن فاتوره
        private void btnSearchSales_Click(object sender, EventArgs e)
        {
            //بحث عن فاتورة
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmFindSalesInvoices());
        }

        // الطلبات المحذوفه
        private void btnDeleteOrders_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmDeletedOrdersManager());
        }

        // حساب الكابتن
        private void btnCaptainSales_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmCaptinsAccount());
        }

        // حساب الدليفري
        private void btnDeliverySales_Click(object sender, EventArgs e)
        {
            //حساب الدليفري
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmDelieversAccount());
        }

        // تجميع بالخامات
        private void btnSalesCollectionComponet_Click(object sender, EventArgs e)
        {
            //تجميع بالخامات
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmCollectionComponentManager());
        }

        // تجميع بالاصناف

        private void btnSalesCollectionItems_Click(object sender, EventArgs e)
        {
            //تجميع بالأصناف
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmCollectionProductManager());
        }

        // TakeAway
        private void btnTakeAwayScreen_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmTakeAwayTouch());
        }

        #endregion

        private void btnPurchases_Click(object sender, EventArgs e)
        {
            PurchasesLyaout.Visible = !PurchasesLyaout.Visible;
            if (PurchasesLyaout.Visible)
            {
                btnPurchases.ForeColor = Color.White;
            }
            else
            {
                btnPurchases.ForeColor = Color.White;
            }
        }

        #region المشتريات

        private void btnPurchaseBill_Click(object sender, EventArgs e)
        {
            //فاتورة الشراء
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmNewPurchaseBill());
        }

        private void btnRefundPurchaseBill_Click(object sender, EventArgs e)
        {
            //مرتجع الشراء
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmNewPurchaseBill(null, null, true));
        }

        private void btnSearchPurchaseBills_Click(object sender, EventArgs e)
        {
            //بحث مشتريات
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmFindPurchaseManager());
        }

        private void btnPurchasesCollectionItem_Click(object sender, EventArgs e)
        {
            //تجميع بالأصناف المشتراه
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmCollectionPurchasesProductManager());
        }

        private void btnPurchasesCollectionComponet_Click(object sender, EventArgs e)
        {
            //تجميع بالخامات المشتراه
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmCollectionPurchasesComponentManager());
        }

        #endregion

        private void btnStoress_Click(object sender, EventArgs e)
        {
            StoresLayout.Visible = !StoresLayout.Visible;
            if (StoresLayout.Visible)
            {
                btnStoress.ForeColor = Color.White;
            }
            else
            {
                btnStoress.ForeColor = Color.White;
            }
        }

        #region إدارة المخازن

        private void btnItemBalance_Click(object sender, EventArgs e)
        {
            //رصيد صنف
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmItemStockManager());
        }

        private void btnRowBalance_Click(object sender, EventArgs e)
        {
            //رصيد خامة
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmComponentStockManager());
        }

        private void btnStoreBalance_Click(object sender, EventArgs e)
        {
            //رصيد مخزن
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmStockManager());
        }

        private void btnManufacturing_Click(object sender, EventArgs e)
        {
            //اوامر التصنيع
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowDialogAndDispose(new GenericForms.FrmDataManager(Enums.TablesName.Manufactoring));
        }

        private void btnInventorySettlement_Click(object sender, EventArgs e)
        {
            //تسوية الجرد
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmInventoryAddEdit());
        }

        private void btnStocktaking_Click(object sender, EventArgs e)
        {
            //جرد مخزون
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmInventoryManager());
        }

        private void btnExchangePermissions_Click(object sender, EventArgs e)
        {
            //إذونات صرف
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmExchangePermissions());
        }

        private void btnReceiptPermissions_Click(object sender, EventArgs e)
        {
            //إذونات استلام
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReceiptPermissions());
        }

        private void btnTransferMyStore_Click(object sender, EventArgs e)
        {
            //تحويل مخزني
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmStoreTransfersManager());
        }

        private void btnStoreValue_Click(object sender, EventArgs e)
        {
            //قيمة المخزن
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmStoreValueManager());
        }

        private void btnComponentCycle_Click(object sender, EventArgs e)
        {
            //حركة خامة
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowDialogAndDispose(new frmComponentCycle());
        }

        private void btnItemCycle_Click(object sender, EventArgs e)
        {
            //حركة صنف
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowDialogAndDispose(new frmItemCycle());
        }

        private void btnItemsWithMinQuantity_Click(object sender, EventArgs e)
        {
            //النواقص
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowDialogAndDispose(new frmItemsWithMinQuantity());
        }

        private void btnMortalsManagement_Click(object sender, EventArgs e)
        {
            //الهوالك
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowDialogAndDispose(new FrmMortalManager());
        }

        #endregion

        private void btnEmployesManager_Click(object sender, EventArgs e)
        {
            EmployeeLayout.Visible = !EmployeeLayout.Visible;
            if (EmployeeLayout.Visible)
            {
                btnEmployesManager.ForeColor = Color.White;
            }
            else
            {
                btnEmployesManager.ForeColor = Color.White;
            }
        }

        #region ادارة الموظفين

        private void btnEmployeeAddEdit_Click(object sender, EventArgs e)
        {
            //اضافة موظف
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmEmployeeDataa());
        }

        private void btnEmployeeManager_Click(object sender, EventArgs e)
        {
            //سجل الموظفين
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmEmployeeManage());
        }

        private void btnSalariesManager_Click(object sender, EventArgs e)
        {
            //سجل رواتب الموظفين
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmSalariesManager());
        }

        private void btnAdvenceManager_Click(object sender, EventArgs e)
        {
            //سجل السلف
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmAdvenceManager());
        }

        private void btnEmployeePaymentsManager_Click(object sender, EventArgs e)
        {
            //سجل سداد الموظفين 
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmEmpPaymentsManager());
        }

        private void btnEmployeeConsumptionManager_Click(object sender, EventArgs e)
        {
            //استهلاك الموظفين
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmEmployeeConsumptionManager());
        }

        private void btnEmployeeConsumptionAddEdit_Click(object sender, EventArgs e)
        {
            //اضافة استهلاك الموظفين
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmEmployeeConsumptionAddEdit());
        }

        private void btnPrizesPunishmentManager_Click(object sender, EventArgs e)
        {
            //سجل الحوافز والجزاءات 
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmPrizesPunishmentManage());
        }

        private void btnPrizePunishmentAddEdit_Click(object sender, EventArgs e)
        {
            //اضافة الحافز والجزاء 
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmPrizePunishmentData());
        }

        private void btnAttendancesManager_Click(object sender, EventArgs e)
        {
            //سجل الحضور والأنصراف
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmAttendancesManager());
        }

        private void btnFingerPrint_Click(object sender, EventArgs e)
        {
            //البصمة
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmFingerPrintManager());
        }

        private void btnEmployeeStatement_Click(object sender, EventArgs e)
        {
            //كشف حساب موظف
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmEmployeeStatment());
        }

        private void btnEmpReports_Click(object sender, EventArgs e)
        {
            //ارصدة الموظفين 
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmEmployeeReport());
        }

        #endregion

        private void btnClientsManager_Click(object sender, EventArgs e)
        {
            ClientsLayout.Visible = !ClientsLayout.Visible;
            if (ClientsLayout.Visible)
            {
                btnClientsManager.ForeColor = Color.White;
            }
            else
            {
                btnClientsManager.ForeColor = Color.White;
            }
        }

        #region العملاء

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            //إضافة عميل جديد
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmCustomersAddEdit());
        }

        private void btnClientManagement_Click(object sender, EventArgs e)
        {
            //بيانات العملاء
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmCustomersManager());
        }

        private void btnClientPaymentManagement_Click(object sender, EventArgs e)
        {
            //سداد العملاء
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {
                FormHelper.ShowAndDispose(new FrmPaymentCustomersManager());
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClientDiscountManagement_Click(object sender, EventArgs e)
        {
            //خصومات العملاء
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {
                FormHelper.ShowAndDispose(new frmClientsDiscountsManager());
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNotActiveClients_Click(object sender, EventArgs e)
        {
            //سجل العملاء الغير نشطين
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmDeActiveManager());
        }

        private void btnCustomerStatement_Click(object sender, EventArgs e)
        {
            //كشف حساب عميل
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowDialogAndDispose(new frmCustomerStatment());
        }

        private void btnConsolidatedClientStatement_Click(object sender, EventArgs e)
        {
            //كشف حساب عميل مجمع
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowDialogAndDispose(new frmConsolidatedClientStatement());
        }

        #endregion

        private void btnVendors_Click(object sender, EventArgs e)
        {
            VendorsLayout.Visible = !VendorsLayout.Visible;
            if (VendorsLayout.Visible)
            {
                btnVendors.ForeColor = Color.White;
            }
            else
            {
                btnVendors.ForeColor = Color.White;
            }
        }

        #region الموردين

        private void btnAddVendor_Click(object sender, EventArgs e)
        {
            //اضافة مورد
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmVendorsAddEdit());
        }

        private void btnVendorManagement_Click(object sender, EventArgs e)
        {
            //بيانات الموردين
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmVendorManager());
        }

        private void btnVendorPaymentManagement_Click(object sender, EventArgs e)
        {
            //سداد الموردين
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {
                FormHelper.ShowAndDispose(new FrmPaymentVendorsManager());
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnVendorStatement_Click(object sender, EventArgs e)
        {
            //كشف حساب مورد
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowDialogAndDispose(new FrmVendorStatment());
        }

        private void btnConsolidatedVendorStatement_Click(object sender, EventArgs e)
        {
            //كشف حساب مورد مجمع
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowDialogAndDispose(new FrmConsolidatedVendorStatement());
        }

        #endregion

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            ExpencesLayout.Visible = !ExpencesLayout.Visible;
            if (ExpencesLayout.Visible)
            {
                btnExpenses.ForeColor = Color.White;
            }
            else
            {
                btnExpenses.ForeColor = Color.White;
            }
        }

        #region المصروفات

        private void btnAddExpenses_Click(object sender, EventArgs e)
        {
            //إضافة مصروف
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {
                FormHelper.ShowAndDispose(new frmExpenceAddEdit());
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExpensesList_Click(object sender, EventArgs e)
        {
            //قائمة المصروفات
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {
                FormHelper.ShowAndDispose(new FrmExpencesManager());
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExpencesSideList_Click(object sender, EventArgs e)
        {
            //قائمة جهات المصروفات
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new Expences.frmExpencesSideManager());
        }

        #endregion

        private void btnPlayStationManagement_Click(object sender, EventArgs e)
        {
            PlayStationLayout.Visible = !PlayStationLayout.Visible;
            if (PlayStationLayout.Visible)
            {
                btnPlayStationManagement.ForeColor = Color.White;
            }
            else
            {
                btnPlayStationManagement.ForeColor = Color.White;
            }
        }

        #region البلايستيشن

        private void btnAddRoomsAndDevices_Click(object sender, EventArgs e)
        {
            //اضافة القاعات والأجهزة
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmAddEditRooms());
        }

        private void btnRoomsAndDevicesManagement_Click(object sender, EventArgs e)
        {
            //عرض القاعات والأجهزة
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmRoomsViewer());
        }

        #endregion

        private void btnUsersManager_Click(object sender, EventArgs e)
        {
            UsersLayout.Visible = !UsersLayout.Visible;
            if (UsersLayout.Visible)
            {
                btnUsersManager.ForeColor = Color.White;
            }
            else
            {
                btnUsersManager.ForeColor = Color.White;
            }
        }

        #region المستخدمين

        // المستخدمين
        private void btnUsers_Click(object sender, EventArgs e)
        {

            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmUserManager());
        }

        // الصلاحيات
        private void btnPermissions_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmUsersPermissionsManager());
        }

        // سجل النشاطات
        private void btnActivites_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmActivity());
        }

        #endregion

        #region الأختصارات

        private void btnTableViewer_Click(object sender, EventArgs e)
        {
            //عارض الطاولات
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmTablesViewerNew());
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            //اضافة صنف
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmProductAddEditDev());
        }

        private void btnSaleBill_Click(object sender, EventArgs e)
        {
            //فاتورة بيع
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {
                FormHelper.ShowAndDispose(new frmMakeOrder1026(false));
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            //فاتورة شراء
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmNewPurchaseBill());
        }

        private void btnExpencesAddEdit_Click(object sender, EventArgs e)
        {
            //إضافة مصروف
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmExpenceAddEdit());
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;
             
            FormHelper.ShowAndDispose(new FrmSetting());
        }

        private async void btnHomeRefresh_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermissionById("200") == true)
            {
                await GetCountsAsync();
                await SalesSessionAsync();
                GetActiveClients();

                if (!uow.db.tbl_casher_sessions.Any(p => p.tbl_cashier_machines.Id == Program.Machine.Id && p.Status == true && p.tbl_users.Id == Program.Casher_Id))
                {
                    BtnOpenBoxx.Text = Messages.StartShift;
                    lblBoxState.Invoke(new Action(() => lblBoxState.Text = Messages.NoOpenSession));
                }
                else
                {
                    Program.Session_Id = uow.db.tbl_casher_sessions.FirstOrDefault(p => p.tbl_cashier_machines.Id == Program.Machine.Id && p.Status == true && p.tbl_users.Id == Program.Casher_Id).Id;

                    if (Program.CurrentSession == null)
                    {
                        Program.CurrentSession = uow.db.tbl_casher_sessions.FirstOrDefault(p => p.Id == Program.Session_Id);
                    }
                    lblBoxState.Invoke(new Action(() => lblBoxState.Text = Program.CurrentSession.DateFrom.Value.ToString("yyyy-MM-dd (hh:mm tt)") + Messages.NowSuffix));
                    lblBoxState.Invoke(new Action(() => lblBoxState.Visible = true));


                    BtnOpenBoxx.Text = Messages.CloseShift;
                }
            }
        }

        private async void btnEMenuLogin_Click(object sender, EventArgs e)
        {
            if (Program.EMenuUser == null)
            {
                if (Program.currentBranch.EMenuUsername != null && Program.currentBranch.EMenuPassword != null)
                {
                    DevExpress.XtraSplashScreen.SplashScreenManager.ShowDefaultWaitForm(Messages.ActivatingEMenu, Messages.PleaseWait);
                    AuthServices auth = new AuthServices();
                    EMenuUser user = await auth.Login(Functions.Decrypt(Program.currentBranch.EMenuUsername), Functions.Decrypt(Program.currentBranch.EMenuPassword));
                    if (user != null)
                    {
                        Program.EMenuToken = user.token;
                        UserServices userSer = new UserServices();
                        UserAddress address = await userSer.GetUserAddress();
                        if (Program.currentCompany.EMenuId != null)
                        {
                            EMenuServices menuSer = new EMenuServices();
                            await menuSer.GetMenu(Program.currentCompany.EMenuId);
                        }
                    }
                    DevExpress.XtraSplashScreen.SplashScreenManager.CloseDefaultWaitForm();
                }
                else
                {
                    new EMenuForms.FrmEMenuLogin().ShowDialog();
                    FormHelper.ShowDialogAndDispose(new FrmEMenuLogin());
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EMenuActivated, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnTempOrders_Click(object sender, EventArgs e)
        {
            if (ConfigurationManager.AppSettings["CC"].ToString() == "1")
            {
                FormHelper.ShowAndDispose(new FrmMakeTempOrders());
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            //منع الدخول مرتين
            if (isClosing)
                return;

            DialogResult result = DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmBackupBeforeClose,
                Messages.Question,
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Cancel)
            {
                return;
            }

            StopAllTimers();

            if (result == DialogResult.Yes)
            {
                isClosing = true; // ← نمنع دخول FormClosing تاني

                DevExpress.XtraSplashScreen.SplashScreenManager.ShowDefaultWaitForm(Messages.PerformingBackup, Messages.PleaseWait);

                try
                {
                    f.Backup(PathDBBackup());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(string.Format(Messages.BackupError, ex.Message, Environment.NewLine));
                }
                finally
                {
                    DevExpress.XtraSplashScreen.SplashScreenManager.CloseDefaultWaitForm();
                }

                Application.Exit(); // ← دي اللي بتدخل الحدث تاني لكن الفلاغ بيمنع التكرار
            }
            else if (result == DialogResult.No)
            {
                isClosing = true; // ← نمنع التكرار
                                  // إغلاق عادي
                Application.Exit();
            }
        }

        private async void BtnOpenBoxx_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            try
            {
                bool hasSession = await uow.db.tbl_casher_sessions
                    .AnyAsync(p => p.tbl_cashier_machines.Id == Program.Machine.Id && p.Status == true && p.tbl_users.Id == Program.Casher_Id);

                if (hasSession)
                {
                    bool hasPermission = await uow.db.UsersPermissions
                        .AnyAsync(p => p.UserId == Program.Casher_Id && p.PermissionID == 50)
                        || Convert.ToBoolean(Program.CurrentUser.Is_Admin);

                    if (!hasPermission)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PermissionDenied);
                        FormHelper.ShowDialogAndDispose(new frmCommandAuth());

                        if (!Program.Authourized) return;
                    }

                    var result = DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmCloseShift, Messages.Question, MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        // فتح الفورم لإغلاق الصندوق
                        FormHelper.ShowDialogAndDispose(new FrmCloseBox());

                        bool stillHasSession = await uow.db.tbl_casher_sessions
                            .AnyAsync(p => p.tbl_cashier_machines.Id == Program.Machine.Id && p.Status == true && p.tbl_users.Id == Program.Casher_Id);

                        if (!stillHasSession)
                        {
                            BtnOpenBoxx.Text = Messages.StartShift;
                            await GetCountsAsync();
                            await SalesSessionAsync();
                        }
                    }
                }
                else
                {
                    await StartNewSessionAsync();

                    bool newSession = await uow.db.tbl_casher_sessions
                        .AnyAsync(p => p.tbl_cashier_machines.Id == Program.Machine.Id && p.Status == true && p.tbl_users.Id == Program.Casher_Id);

                    if (newSession)
                    {
                        BtnOpenBoxx.Text = Messages.CloseShift;
                    }
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message));
            }
        }

        #endregion

        #region Methods

        private void ConfigureSessionUI()
        {
            bool useOneSession = Program.currentBranch?.UseOneSession ?? false;

            if (useOneSession)
            {
                if (Program.Session_Id == null)
                {
                    // مفيش ورديه مفتوحه → افتح الزر عشان يفتح ورديه
                    BtnOpenBoxx.Enabled = true;
                    BtnOpenBoxx.Text = Messages.StartShift;
                    lblBoxState.Text = Messages.NoOpenSession;
                    lblBoxState.Visible = true;
                }
                else
                {
                    // في ورديه مفتوحه → اقفل الزر خالص
                    BtnOpenBoxx.Enabled = false;
                    BtnOpenBoxx.Text = Messages.ShiftOpened;

                    var currentSession = uow.db.tbl_casher_sessions.FirstOrDefault(p => p.Id == Program.Session_Id);
                    if (currentSession != null && currentSession.DateFrom.HasValue)
                    {
                        lblBoxState.Text = currentSession.DateFrom.Value.ToString("yyyy-MM-dd HH:mm");
                        lblBoxState.Visible = true;
                    }
                }
            }
            else
            {
                // حاله عاديه OneSession = false
                if (Program.Session_Id == null)
                {
                    BtnOpenBoxx.Enabled = true;
                    BtnOpenBoxx.Text = Messages.StartShift;
                    lblBoxState.Visible = false;
                }
                else
                {
                    BtnOpenBoxx.Enabled = true;
                    BtnOpenBoxx.Text = Messages.CloseShift;

                    var currentSession = uow.db.tbl_casher_sessions.FirstOrDefault(p => p.Id == Program.Session_Id);
                    if (currentSession != null && currentSession.DateFrom.HasValue)
                    {
                        lblBoxState.Text = currentSession.DateFrom.Value.ToString("yyyy-MM-dd HH:mm");
                        lblBoxState.Visible = true;
                    }
                }
            }
        }

        private void CountTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                using (var timerUow = new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id))
                {
                    if (Program.CurrentUser != null)
                    {
                        string userName = Program.CurrentUser.user_name?.Trim();

                        if (!string.IsNullOrWhiteSpace(userName))
                        {
                            lblUserFullName.Text =
                                userName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[0];
                        }
                    }

                    bool useOneSession = Program.currentBranch?.UseOneSession ?? false;
                    tbl_casher_sessions session;

                    if (useOneSession)
                    {
                        session = timerUow.db.tbl_casher_sessions
                            .Include("tbl_cashier_machines")
                            .Include("tbl_users")
                            .Where(cs =>
                                cs.Branch_Id == Program.currentBranch.Id &&
                                cs.Status == true &&
                                cs.SysK == Program.SysK)
                            .OrderByDescending(cs => cs.DateFrom)
                            .FirstOrDefault();
                    }
                    else
                    {
                        session = timerUow.db.tbl_casher_sessions
                            .Include("tbl_cashier_machines")
                            .Include("tbl_users")
                            .Where(cs =>
                                cs.CacherMachineId == Program.Machine.Id &&
                                cs.Status == true &&
                                cs.Casher_Id == Program.Casher_Id &&
                                cs.SysK == Program.SysK)
                            .OrderByDescending(cs => cs.DateFrom)
                            .FirstOrDefault();
                    }

                    if (session != null)
                    {
                        Program.Session_Id = session.Id;
                        Program.CurrentSession = session;

                        lblBoxState.Text = session.DateFrom.HasValue
                            ? string.Format(Messages.SessionTimeFormat, session.DateFrom.Value.ToString("yyyy-MM-dd (hh:mm tt)"), Messages.Now)
                            : Messages.UnknownSessionTime;
                        lblBoxState.Visible = true;
                    }
                    else
                    {
                        lblBoxState.Text = Messages.NoOpenSession;
                        lblBoxState.Visible = true;
                        Program.Session_Id = null;
                        Program.CurrentSession = null;
                    }

                    // تحديث الزر
                    if (useOneSession)
                    {
                        if (session == null)
                        {
                            // مفيش ورديه → افتح الزر
                            BtnOpenBoxx.Enabled = true;
                            BtnOpenBoxx.Text = Messages.StartShift;
                        }
                        else
                        {
                            // في ورديه → اقفل الزر (لا يفتح ولا يقفل)
                            BtnOpenBoxx.Enabled = false;
                            BtnOpenBoxx.Text = Messages.ShiftOpened;
                        }
                    }
                    else
                    {
                        // حاله عاديه
                        if (session == null)
                        {
                            BtnOpenBoxx.Enabled = true;
                            BtnOpenBoxx.Text = Messages.StartShift;
                        }
                        else
                        {
                            BtnOpenBoxx.Enabled = true;
                            BtnOpenBoxx.Text = Messages.CloseShift;
                        }
                    }
                }
            }
            catch (Exception ex) { }
        }

        private void GetActiveClients()
        {
            if (Program.CurrentUser?.Is_Admin == true)
            {
                #region clear panel from tables
                var panels = PanelItemsMaster.Controls.OfType<Panel>().Where(p => p.Visible != false).ToList();
                PanelItemsMaster.Visible = false;
                foreach (Control item in panels)
                {
                    PanelItemsMaster.Controls.Remove(item);
                }
                #endregion

                string query = $@"select top 10 Count, Date, type,
                                CASE type
                                    WHEN N'صالة' THEN 'Hall'
                                    WHEN N'دليفري' THEN 'Delivery'
                                    WHEN N'تيك اواي' THEN 'TakeAway'
                                    WHEN N'قاعة' THEN 'PlayStation'
                                    WHEN N'بالسيارة' THEN 'Car'
                                    ELSE type
                                END AS TypeEN,
                            FinalValue from tbl_SaleBills where IsDone = 0 and (IsDeleted is null or IsDeleted <> 1) order by Count";


                DataTable dt = ImportantFunctions.GetDataTable(query);

                Panel pnlTable = null;
                if (this.Width < 1300 && this.Height < 1050)
                {
                    pnlTable = PanelItemsMaster.Controls.OfType<Panel>().Where(p => p.Tag.ToString().Contains("Table")).FirstOrDefault();
                }
                else
                {
                    pnlTable = PanelItemsMaster.Controls.OfType<Panel>().Where(p => p.Tag.ToString().Contains("SaidSaid")).FirstOrDefault();
                }
                foreach (DataRow row in dt.Rows)
                {

                    Panel mainPanel = new Panel()
                    {
                        Anchor = pnlTable.Anchor,
                        Size = pnlTable.Size,
                        Font = pnlTable.Font,
                        Dock = pnlTable.Dock,
                        BackColor = pnlTable.BackColor,
                        Visible = true,
                    };

                    var picClientImage = pnlTable.Controls.OfType<PictureBox>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("ClientImage")).FirstOrDefault();
                    PictureBox picTableImageNew = new PictureBox()
                    {
                        Location = picClientImage.Location,
                        Anchor = picClientImage.Anchor,
                        Image = OneClickPOS.Properties.Resources.food,
                        SizeMode = picClientImage.SizeMode,
                        Size = picClientImage.Size,
                        Tag = picClientImage.Tag,
                        Visible = true,
                    };

                    var lblClientName = pnlTable.Controls.OfType<Label>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("ClientName")).FirstOrDefault();
                    Label lblClientNameNew = new Label()
                    {
                        Location = lblClientName.Location,
                        Anchor = lblClientName.Anchor,
                        Font = lblClientName.Font,
                        Size = lblClientName.Size,
                        Text = POSLanguageHelper.IsEnglish ? row["TypeEN"].ToString() : row["type"].ToString(),
                        Tag = lblClientName.Tag,
                        ForeColor = lblClientName.ForeColor,
                        BackColor = lblClientName.BackColor,
                        Visible = true,

                    };

                    var lblBillsNo = pnlTable.Controls.OfType<Label>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("NumberOfRecords")).FirstOrDefault();
                    Label lblBillsNumber = new Label()
                    {
                        Location = lblBillsNo.Location,
                        Anchor = lblBillsNo.Anchor,
                        Font = lblBillsNo.Font,
                        Size = lblBillsNo.Size,
                        Text = row["Count"].ToString(),
                        Tag = lblBillsNo.Tag,
                        Visible = true,
                        ForeColor = lblBillsNo.ForeColor
                    };

                    var lblBillTotal = pnlTable.Controls.OfType<Label>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("Total")).FirstOrDefault();
                    Label lblBillTotalNew = new Label()
                    {
                        Location = lblBillTotal.Location,
                        Anchor = lblBillTotal.Anchor,
                        Font = lblBillTotal.Font,
                        Size = lblBillTotal.Size,
                        Text = row["FinalValue"].ToString(),
                        Tag = lblBillTotal.Tag,
                        Visible = true,
                        ForeColor = lblBillTotal.ForeColor
                    };

                    var lbldate = pnlTable.Controls.OfType<Label>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("DT")).FirstOrDefault();
                    Label lbldateNew = new Label()
                    {
                        Location = lbldate.Location,
                        Anchor = lbldate.Anchor,
                        Font = lbldate.Font,
                        Size = lbldate.Size,
                        Text = Convert.ToDateTime(row["Date"]).ToString("hh:mm tt"),
                        BackColor = lbldate.BackColor,
                        Tag = lbldate.Tag,
                        Visible = true,
                        ForeColor = lbldate.ForeColor
                    };

                    var lbl1 = pnlTable.Controls.OfType<Label>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("Totaltext")).FirstOrDefault();
                    if (lbl1 != null)
                    {
                        Label lbl1New = new Label()
                        {
                            Location = lbl1.Location,
                            Anchor = lbl1.Anchor,
                            Font = lbl1.Font,
                            Size = lbl1.Size,
                            Text = lbl1.Text,
                            Tag = lbl1.Tag,
                            Visible = true,
                            ForeColor = lbl1.ForeColor
                        };
                        mainPanel.Controls.Add(lbl1New);
                    }

                    var lbl2 = pnlTable.Controls.OfType<Label>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("Counttext")).FirstOrDefault();
                    if (lbl2 != null)
                    {
                        Label lbl2New = new Label()
                        {
                            Location = lbl2.Location,
                            Anchor = lbl2.Anchor,
                            Font = lbl2.Font,
                            Size = lbl2.Size,
                            Text = lbl2.Text,
                            Tag = lbl2.Tag,
                            Visible = true,
                            ForeColor = lbl2.ForeColor
                        };
                        mainPanel.Controls.Add(lbl2New);
                    }

                    var lbl3 = pnlTable.Controls.OfType<Label>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("Datetext")).FirstOrDefault();
                    if (lbl3 != null)
                    {
                        Label lbl3New = new Label()
                        {
                            Location = lbl3.Location,
                            Anchor = lbl3.Anchor,
                            Font = lbl3.Font,
                            Size = lbl3.Size,
                            Text = lbl3.Text,
                            Tag = lbl3.Tag,
                            Visible = true,
                            ForeColor = lbl3.ForeColor
                        };
                        mainPanel.Controls.Add(lbl3New);
                    }

                    var lbl4 = pnlTable.Controls.OfType<Panel>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("Dashh")).FirstOrDefault();
                    if (lbl4 != null)
                    {
                        Label lbl4New = new Label()
                        {
                            Location = lbl4.Location,
                            BorderStyle = lbl4.BorderStyle,
                            Anchor = lbl4.Anchor,
                            Font = lbl4.Font,
                            Size = lbl4.Size,
                            Text = lbl4.Text,
                            Tag = lbl4.Tag,
                            Visible = true,
                            ForeColor = lbl4.ForeColor
                        };
                        mainPanel.Controls.Add(lbl4New);
                    }

                    mainPanel.Controls.Add(picTableImageNew);
                    mainPanel.Controls.Add(lblClientNameNew);
                    mainPanel.Controls.Add(lblBillsNumber);
                    mainPanel.Controls.Add(lblBillTotalNew);
                    mainPanel.Controls.Add(lbldateNew);

                    PanelItemsMaster.Controls.Add(mainPanel);
                }

                PanelItemsMaster.Visible = true;
            }
        }

        private async Task GetCountsAsync()
        {
            if (Program.CurrentUser == null)
                return;

            int branchId = Program.currentBranch.Id;

            // جدول الطلبات غير المحذوفة
            var baseQuery = uow.db.tbl_SaleBills.Where(b => b.BranchId == branchId && b.IsDeleted != true);
            var deletedQuery = uow.db.tbl_SaleBills.Where(b => b.BranchId == branchId && b.IsDeleted == true);

            int currentOrdersCount = 0;
            int currentTakeawayCount = 0;
            int currentDeliveryCount = 0;
            int busyTablesCount = 0;
            int dailyOrdersCount = 0;
            int deletedOrdersCount = 0;
            int monthlyOrdersCount = 0;

            int allTablesCount = await uow.db.tbl_Tables.CountAsync(t => t.BranchId == branchId);

            if (Program.CurrentUser.Is_Admin == true || Program.CurrentSession != null)
            {
                var sessionId = Program.CurrentSession?.Id;

                var sessionQuery = sessionId != null
                    ? baseQuery.Where(b => b.Session_Id == sessionId)
                    : baseQuery;

                currentOrdersCount = await sessionQuery.CountAsync(b => b.IsDone != true);
                currentTakeawayCount = await sessionQuery.CountAsync(b => b.IsDone != true && b.type == "تيك اواي");
                currentDeliveryCount = await sessionQuery.CountAsync(b => b.IsDone != true && b.type == "دليفري");
                busyTablesCount = await sessionQuery.CountAsync(b => b.TableId != null && b.IsDone != true);

                dailyOrdersCount = await sessionQuery.CountAsync();
                deletedOrdersCount = await deletedQuery.CountAsync();

                var now = DateTime.Now;
                monthlyOrdersCount = await sessionQuery
                    .CountAsync(b => b.Date.Month == now.Month && b.Date.Year == now.Year);
            }

            // تحديث الـ labels
            lblCurrentOrdersCount.Text = currentOrdersCount.ToString();
            lblCurrentTakewayCount.Text = currentTakeawayCount.ToString();
            lblDueOrderCount.Text = currentDeliveryCount.ToString();
            lblBusyTableCount.Text = busyTablesCount.ToString();
            lblEmptyTablesCount.Text = (allTablesCount - busyTablesCount).ToString();
            panell.Text = (allTablesCount - busyTablesCount).ToString();
            lblDailyOrdersCount.Text = dailyOrdersCount.ToString();
            lblDeletedOrdersCount.Text = deletedOrdersCount.ToString();
            lblMonthlyOrdersCount.Text = monthlyOrdersCount.ToString();
        }

        //private async Task SalesSessionAsync()
        //{
        //    try
        //    {
        //        var sessionbus = CreateSessionBusiness();

        //        if (Program.Session_Id == null)
        //        {
        //            ClearSessionLabels();
        //            return;
        //        }

        //        string sessionId = Program.Session_Id;

        //        // =====================
        //        // جلب كل البيانات دفعة واحدة
        //        // =====================
        //        var session = await uow.db.tbl_casher_sessions
        //                              .Where(s => s.Id == sessionId)
        //                              .Select(s => new { s.PreBalance })
        //                              .FirstOrDefaultAsync();

        //        if (session == null)
        //        {
        //            ClearSessionLabels();
        //            return;
        //        }

        //        var totalSalesQuery = uow.db.tbl_SaleBills
        //                                .Where(b => b.Session_Id == sessionId && (b.IsDeleted == null || b.IsDeleted != true));

        //        decimal totalSales = await totalSalesQuery
        //                                .Where(b => b.IsDone == true && (b.is_refund == null || b.is_refund != true))
        //                                .SumAsync(b => (decimal?)b.FinalValue) ?? 0;

        //        decimal totalAgelSales = await totalSalesQuery
        //                                .Where(b => b.IsDone == true && b.paymentTypeId == 2 && (b.is_refund == null || b.is_refund != true))
        //                                .SumAsync(b => (decimal?)b.RestPaid) ?? 0;

        //        decimal totalCashSales = await totalSalesQuery
        //                                .Where(b => b.IsDone == true && (b.is_refund == null || b.is_refund != true))
        //                                .SumAsync(b => (decimal?)b.CashPaid) ?? 0;

        //        decimal totalVisaSales = await totalSalesQuery
        //                                .Where(b => b.IsDone == true && (b.is_refund == null || b.is_refund != true))
        //                                .SumAsync(b => (decimal?)b.VisaPaid) ?? 0;

        //        decimal totalRefundSales = await totalSalesQuery
        //                                .Where(b => b.IsDone == true && b.is_refund == true)
        //                                .SumAsync(b => (decimal?)b.CashPaid) ?? 0;

        //        decimal totalPurchases = await uow.db.tbl_purchase_bills
        //                                        .Where(p => p.Session_Id == sessionId && (p.IsDeleted == null || p.IsDeleted != true) && p.Is_Refund != true)
        //                                        .SumAsync(p => (decimal?)p.Paid) ?? 0;

        //        decimal totalRefundPurchases = await uow.db.tbl_purchase_bills
        //                                        .Where(p => p.Session_Id == sessionId && (p.IsDeleted == null || p.IsDeleted != true) && p.Is_Refund == true)
        //                                        .SumAsync(p => (decimal?)p.FinalValue) ?? 0;

        //        decimal totalExpences = await uow.db.tbl_expences
        //                                        .Where(e => e.Session_Id == sessionId && (e.IsDeleted == null || e.IsDeleted != true))
        //                                        .SumAsync(e => (decimal?)e.Value) ?? 0;

        //        decimal totalBoxIn = await uow.db.tbl_box_inout
        //                                        .Where(b => b.Session_Id == sessionId && (b.IsDeleted == null || b.IsDeleted != true) && b.Is_In == true)
        //                                        .SumAsync(b => (decimal?)b.Value) ?? 0;

        //        decimal totalBoxOut = await uow.db.tbl_box_inout
        //                                        .Where(b => b.Session_Id == sessionId && (b.IsDeleted == null || b.IsDeleted != true) && b.Is_In == false)
        //                                        .SumAsync(b => (decimal?)b.Value) ?? 0;

        //        decimal receivedFromClients = await uow.db.tbl_client_payments
        //                                        .Where(c => c.Session_Id == sessionId && (c.IsDeleted == null || c.IsDeleted != true))
        //                                        .SumAsync(c => (decimal?)c.RecievedFrom) ?? 0;

        //        decimal paidToVendors = await uow.db.tbl_client_payments
        //                                        .Where(c => c.Session_Id == sessionId && (c.IsDeleted == null || c.IsDeleted != true))
        //                                        .SumAsync(c => (decimal?)c.Paidto) ?? 0;

        //        decimal empAdvances = await uow.db.tbl_employee_advences
        //                                        .Where(e => e.SessionId == sessionId && (e.IsDeleted == null || e.IsDeleted != true))
        //                                        .SumAsync(e => (decimal?)e.Value) ?? 0;

        //        decimal empSalary = await uow.db.tbl_salary
        //                                        .Where(s => s.SessionId == sessionId)
        //                                        .SumAsync(s => (decimal?)s.ReceveValue) ?? 0;

        //        // =====================
        //        // تحديث واجهة المستخدم
        //        // =====================
        //        lblTotalVisa.Text = totalVisaSales.removeZerosToStr();
        //        lblTotalBalance.Text = txtTotalBalance.Text = (session.PreBalance ?? 0).removeZerosToStr();
        //        lblTotalSales.Text = $"{(totalCashSales - totalRefundSales).removeZeros()}/{totalAgelSales.removeZeros()}";
        //        lblTotalPurchases.Text = (totalPurchases - totalRefundPurchases).removeZerosToStr();
        //        lblTotalExpences.Text = totalExpences.removeZerosToStr();

        //        lblTotalBoxIn.Text = (totalBoxIn + receivedFromClients).removeZerosToStr();
        //        lblTotalBoxOut.Text = (totalBoxOut + paidToVendors + empAdvances + empSalary).removeZerosToStr();

        //        lblTotal.Text = (session.PreBalance ?? 0
        //                         + (totalCashSales - totalRefundSales)
        //                         - (totalPurchases - totalRefundPurchases)
        //                         - totalExpences
        //                         + totalBoxIn + receivedFromClients
        //                         - totalBoxOut - paidToVendors - empAdvances - empSalary
        //                         - totalAgelSales).removeZerosToStr();

        //        txtTotal.Text = (await sessionbus.GetSessionTotalAsync(sessionId, Program.SysK)).Balance.removeZerosToStr();
        //    }
        //    catch
        //    {
        //        ClearSessionLabels();
        //    }
        //}

        private async Task SalesSessionAsync()
        {
            try
            {
                if (Program.Session_Id == null)
                {
                    ClearSessionLabels();
                    return;
                }

                var sessionBusiness = CreateSessionBusiness();
                var homeBusiness = new HomeBusiness(uow, sessionBusiness);

                var dashboardData = await homeBusiness.GetDashboardAsync(isAdmin: true);
                var report = dashboardData?.SessionReport;

                if (report == null)
                {
                    ClearSessionLabels();
                    return;
                }

                lblTotalVisa.Text = report.TotalVisaSales.removeZerosToStr();

                decimal preBalance = report.PreBalance;

                lblTotalBalance.Text = txtTotalBalance.Text = preBalance.removeZerosToStr();
                lblTotalSales.Text = $"{report.TotalAgelSales.removeZeros()}/{(report.TotalCashSales - report.TotalRefundSales).removeZeros()}";
                lblTotalPurchases.Text = $"{(report.TotalPurchases - report.TotalRefundPurchases).removeZerosToStr()} / {(report.TotalAgelPurchases).removeZerosToStr()}";
                lblTotalExpences.Text = report.TotalExpenses.removeZerosToStr();
                lblTotalBoxIn.Text = (report.TotalBoxIn + report.ReceivedFromClients).removeZerosToStr();
                lblTotalBoxOut.Text = (report.TotalBoxOut + report.PaidToVendors + report.EmployeeAdvances + report.EmployeeSalaries).removeZerosToStr();
                lblTotal.Text = report.FinalTotal.removeZerosToStr();
                txtTotal.Text = report.Balance.removeZerosToStr();
            }
            catch
            {
                ClearSessionLabels();
            }
        }

        private void ClearSessionLabels()
        {
            lblTotalBalance.Text = txtTotalBalance.Text = "0";
            lblTotalSales.Text = "0";
            lblTotalVisa.Text = "0";
            lblTotalPurchases.Text = "0";
            lblTotalExpences.Text = "0";
            lblTotalBoxIn.Text = "0";
            lblTotalBoxOut.Text = "0";
            txtTotal.Text = lblTotal.Text = "0";
        }



        private void LogOut()
        {
            Program.Casher_Id = null;
            Program.CurrentSession = null;
            Program.currentBranch = null;
            Program.CurrentUser = null;
            Program.CurrentUserPermissions = null;
            Program.Session_Id = null;
            Program.currentCompany = null;
            Program.ClientId = null;
        }

        private void StopAllTimers()
        {
            try
            {
                CountTimer.Stop();
                CountTimer.Dispose();

                timer_whatsapp?.Stop();
            }
            catch { /* تجاهل الخطأ لو أي تايمر null */ }
        }

        public async Task StartNewSessionAsync()
        {
            var result = DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmOpenDrawer, Messages.Question, MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes) return;

            p:
            bool anyOpenSession = await uow.db.tbl_casher_sessions
                .AnyAsync(p => p.Branch_Id == Program.currentBranch.Id && p.Status == true && p.CacherMachineId == Program.Machine.Id);

            var sessionbus = CreateSessionBusiness();

            if (!anyOpenSession)
            {
                new Casher.FrmOpenBox().ShowDialog(); // ممكن تحويلها لـ ShowDialogAsync إذا أردت
            }
            else
            {
                if (ImportantFunctions.IsAdmin(Program.Casher_Id))
                {
                    var confirm = DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.OpenSessionsWarning,
                        Messages.Attention, MessageBoxButtons.YesNo);

                    if (confirm == DialogResult.Yes)
                    {
                        var sessions = await uow.db.tbl_casher_sessions
                            .Where(p => p.Branch_Id == Program.currentBranch.Id && p.Status == true && p.CacherMachineId == Program.Machine.Id)
                            .ToListAsync();

                        foreach (var session in sessions)
                        {
                            var Se = await uow.db.tbl_casher_sessions.FirstOrDefaultAsync(p => p.Id == session.Id);
                            if (Se != null)
                            {
                                Se.Status = false;
                                Se.CasherFinalValue = 0;
                                Se.DateTo = DateTime.Now;
                                Se.FinalBalance = (await sessionbus.GetSessionTotalAsync(Se.Id, Program.SysK)).Balance;

                                // حفظ التعديلات محلياً
                                await uow.db.SaveChangesAsync();

                                // ===== إضافة ServerChanges =====
                                ServerChangeDTO sessionChange = new ServerChangeDTO
                                {
                                    connectionStr = uow.CS,
                                    action = ServerAction.Update, // غالباً تعديل وليس Insert
                                    tableName = "tbl_casher_sessions",
                                    keysValues = new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("Id", Se.Id)
                                    },
                                    machineId = uow.MachineId,
                                    synchronization = uow.sync,
                                    pos = uow.pos,
                                };

                                ServerChanges.SaveServerChanges(sessionChange);

                            }
                        }


                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PreviousShiftEnded);
                        goto p;
                    }
                }
                else
                {
                    var openSession = await uow.db.tbl_casher_sessions
                        .FirstOrDefaultAsync(p => p.Branch_Id == Program.currentBranch.Id && p.Status == true && p.CacherMachineId == Program.Machine.Id);

                    DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.OpenSessionOnDevice, openSession?.tbl_users?.user_name), Messages.Attention, MessageBoxButtons.OK);
                }
            }
        }

        private async Task getDeviceCodeAsync()
        {
            try
            {
                bool activated = false;
                int deviceId = 0;

                // تشغيل العملية في خيط خلفي لتجنب حظر الـ UI
                await Task.Run(() =>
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
                });

                // تحديث الـ UI بعد انتهاء المهمة
                if (activated)
                {
                    lblActivationStatus.Invoke(new Action(() =>
                    {
                        lblActivationStatus.Text = string.Format(Messages.ActivatedVersionWithDevice, deviceId);
                    }));
                }
            }
            catch
            {
                // يمكن إضافة تسجيل الأخطاء إذا أحببت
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

        public void HideAllGBExceptOne(Control container, GroupBox groupBox)
        {
            int i = container.Controls.OfType<GroupBox>().ToList().Where(p => p.Tag == (object)"Menu" && p != groupBox).ToList().Count();
            foreach (GroupBox item in container.Controls.OfType<GroupBox>().ToList().Where(p => p.Tag == (object)"Menu" && p != groupBox).ToList())
            {
                item.Visible = false;
            }
        }

        public string PathDBBackup()
        {
            if (string.IsNullOrEmpty(Program.Machine.BackupPath))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.BackupPathRequired);
                return null;
            }
            return Program.Machine.BackupPath;
        }

        public void RefreshSessionUI()
        {
            ConfigureSessionUI();
        }

        private SessionBusiness CreateSessionBusiness()
        {
            return new SessionBusiness(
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

        #region Events

        private void PanelItemsMaster_ControlAdded(object sender, ControlEventArgs e)
        {
            if (PanelItemsMaster.Controls.Count % 10 == 0)
                PanelItemsMaster.SetFlowBreak(e.Control as Control, true);
        }


        #endregion

        #region Report Buttons

        private void btnReports_Click(object sender, EventArgs e)
        {
            MainReportLayout.Visible = !MainReportLayout.Visible;
            if (MainReportLayout.Visible)
            {
                btnReports.ForeColor = Color.White;
            }
            else
            {
                btnReports.ForeColor = Color.White;
            }
        }

        private void btnMainReport_Click(object sender, EventArgs e)
        {
            pnlMainReport.Visible = !pnlMainReport.Visible;
            if (pnlMainReport.Visible)
            {
                btnMainReport.ForeColor = Color.White;
            }
            else
            {
                btnMainReport.ForeColor = Color.White;
            }
        }

        #region Main

        private void btnCategoriesReport_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmCategoriesREPORT f = new FrmReports.frmCategoriesREPORT();
            f.ShowDialog();
        }

        private void btnComponentsRerpot_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmComponentReport f = new FrmReports.frmComponentReport();
            f.ShowDialog();
        }

        #endregion

        private void btnAccountsReport_Click(object sender, EventArgs e)
        {
            pnlAccountsReport.Visible = !pnlAccountsReport.Visible;
            if (pnlAccountsReport.Visible)
            {
                btnAccountsReport.ForeColor = Color.White;
            }
            else
            {
                btnAccountsReport.ForeColor = Color.White;
            }
        }

        #region Accounts

        private void btnSafeStatementReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmSafeStatment());
        }

        private void btnSessionReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmSessionsReport());
        }

        #endregion

        private void btnSalesAndPurchasesReport_Click(object sender, EventArgs e)
        {
            pnlSalesAndPurchasesReport.Visible = !pnlSalesAndPurchasesReport.Visible;
            if (pnlSalesAndPurchasesReport.Visible)
            {
                btnSalesAndPurchasesReport.ForeColor = Color.White;
            }
            else
            {
                btnSalesAndPurchasesReport.ForeColor = Color.White;
            }
        }

        #region SalesAndPurchases

        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmSaleBillsReports());
        }

        private void btnPurchasesReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmPurchaseBillsReports());
        }

        #endregion

        private void btnStoreReport_Click(object sender, EventArgs e)
        {
            pnlStoresReport.Visible = !pnlStoresReport.Visible;
            if (pnlStoresReport.Visible)
            {
                btnStoreReport.ForeColor = Color.White;
            }
            else
            {
                btnStoreReport.ForeColor = Color.White;
            }
        }

        #region Stores

        private void btnInventoryReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmInventoryAdjustmentcs());
        }

        private void btnItemInventoryReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmInventoryReport());
        }

        private void btnComponentInventoryReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmInventoryComponentReport());
        }

        private void btnStoreTransferReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmTransfer_Store());
        }

        #endregion

        private void btnEmployeesReport_Click(object sender, EventArgs e)
        {
            pnlEmployeesReport.Visible = !pnlEmployeesReport.Visible;
            if (pnlEmployeesReport.Visible)
            {
                btnEmployeesReport.ForeColor = Color.White;
            }
            else
            {
                btnEmployeesReport.ForeColor = Color.White;
            }
        }

        #region Employees

        private void btnEmployeeReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmEmployees());
        }

        private void btnAdvanceReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmEmployeeAdvences());
        }

        private void btnEmployeePaymentReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmEmpPaymentsManager());
        }

        private void btnEmployeeConsumptionReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmEmployeeConsumptions());
        }

        private void btnPrizesPunishmentReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmEmpPrizesPunishments());
        }

        private void btnAttendanceReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmEmpAttendance());
        }

        #endregion

        private void btnClientsReport_Click(object sender, EventArgs e)
        {
            pnlClientsReport.Visible = !pnlClientsReport.Visible;
            if (pnlClientsReport.Visible)
            {
                btnClientsReport.ForeColor = Color.White;
            }
            else
            {
                btnClientsReport.ForeColor = Color.White;
            }
        }

        #region Clients

        private void btnClientReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmClientReports());
        }

        private void btnClientPaymentReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmClientPaymentsReport());
        }

        private void btnCustomerStatementReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmCustomerStatment());
        }

        private void btnConsolidatedClientStatementReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmConsolidatedClientStatement());
        }

        #endregion

        private void btnSuppliersReport_Click(object sender, EventArgs e)
        {
            pnlSuppliersReport.Visible = !pnlSuppliersReport.Visible;
            if (pnlSuppliersReport.Visible)
            {
                btnSuppliersReport.ForeColor = Color.White;
            }
            else
            {
                btnSuppliersReport.ForeColor = Color.White;
            }
        }

        #region Suppliers

        private void btnSupplierReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmSuppliersReports());
        }

        private void btnSupplierPaymentReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmSuppliersPaymentsReport());
        }

        private void btnVendorStatementReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmVendorStatment());
        }

        private void btnConsolidatedVendorStatementReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmConsolidatedClientStatement());
        }

        #endregion

        private void btnExpencesReport_Click(object sender, EventArgs e)
        {
            pnlExpencesReport.Visible = !pnlExpencesReport.Visible;
            if (pnlExpencesReport.Visible)
            {
                btnExpencesReport.ForeColor = Color.White;
            }
            else
            {
                btnExpencesReport.ForeColor = Color.White;
            }
        }

        #region Expences

        private void btnExpencesSmallReport_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmExpencesReportSmall());

        }

        private void btnExpencesA4Report_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmReports.frmExpencesReport());
        }



        #endregion

        #endregion

        private void btnMachineSafes_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmCashierMachineSafes());
        }

        private void gunaAdvenceButton2_Click(object sender, EventArgs e)
        {
            FormHelper.ShowAndDispose(new frmGenerator());
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSupplierDiscountManagement_Click(object sender, EventArgs e)
        {
            //خصومات الموردين
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id != null)
            {
                FormHelper.ShowAndDispose(new FrmVendorDiscountsManager());
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gunaAdvenceButton3_Click(object sender, EventArgs e)
        {
            // إظهار نافذة إدخال كلمة المرور (إخفاء النص النجوم للأمان)
            string password = DevExpress.XtraEditors.XtraInputBox.Show(
                Messages.EnterPasswordToConfirmDelete,
                Messages.ConfirmDelete,
                ""
            );

            // التحقق مما إذا كان المستخدم قد ألغى العملية أو ترك الحقل فارغاً
            if (string.IsNullOrEmpty(password))
            {
                return;
            }

            // التحقق من صحة كلمة المرور المطلوبة
            if (password == "ZITS_1234")
            {
                // تنفيذ أكواد الحذف
                DeleteDBAsync.ExecuteDeleteForConnectionString(Program.CS, Program.SysK);

                string serverCs = ServerCS.GetServerCS();
                if (!string.IsNullOrEmpty(serverCs))
                {
                    DeleteDBAsync.ExecuteDeleteForConnectionString(serverCs, Program.SysK);
                }

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.DataDeletedSuccessfully,
                    Messages.Warning,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                // رسالة خطأ إذا كانت كلمة المرور غير صحيحة
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.IncorrectPasswordCannotDelete,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnMachinesManager_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmMachinesManager());
        }

        private void gunaAdvenceButton4_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmAssetCategoriesManager());
        }

        private void gunaAdvenceButton10_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmAssetsManager());
        }

        private void gunaAdvenceButton13_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new FrmPartnersManager());
        }

        private void gunaAdvenceButton14_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmDailyProfitAnalysis());
        }

        private void gunaAdvenceButton4_Click_1(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FormHelper.ShowAndDispose(new frmItemsProfitMargin());
        }
    }
}