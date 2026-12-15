using Extension;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickData.Extentions;
using OneClickData.Models;
using OneClickPOS.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.Casher
{
    public partial class FrmOpenBox : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        SessionBusiness sessionbus;
        string Casher_Id = Program.Casher_Id;
        bool IsMustUseMoneySafeForTrx = false;
        public FrmOpenBox()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            sessionbus = new SessionBusiness(uow);
            d = new ImportantFunctions(uow);

            IsMustUseMoneySafeForTrx = uow.db.tbl_branches.Find(Program.currentBranch.Id, Program.SysK).MustUseMoneySafeForTrx ?? false;


            if (IsMustUseMoneySafeForTrx)
            {
                LoadSafesBalance();

                txtPreBalance.Hide();
                Label4.Hide();
            }
            else 
            {
                textBoxVodafone.Hide();
                textBoxMainSafes.Hide();
                textBoxInsta.Hide();

                label3.Hide();
                label2.Hide();
                label1.Hide();
            }

            
        }
        private void LoadSafesBalance() 
        {
            MoneySafesBusiness moneySafeBusiness = new MoneySafesBusiness(uow);

            var Machine = uow.db.tbl_cashier_machines.Find(Program.Machine.Id, Program.SysK);
            string MainSafeId = Machine?.DefaultMainSafeId;
            string InstaSafeId = Machine?.DefaultInstaSafeId;
            string VodafoneSafeId = Machine?.DefaultVodafoneCashSafeId;
            
            var Instadto = new SafeStatementFilterDTO
            {
                SafeId = InstaSafeId,
                FromDate = null,
                ToDate = null,
                Search = null
            };
            var MainSafedto = new SafeStatementFilterDTO
            {
                SafeId = MainSafeId,
                FromDate = null,
                ToDate = null,
                Search = null
            };
            var Vodafonedto = new SafeStatementFilterDTO
            {
                SafeId = VodafoneSafeId,
                FromDate = null,
                ToDate = null,
                Search = null
            };


            textBoxInsta.Text = moneySafeBusiness.GetSafeStatementWithSummary(Instadto).Summary.FinalBalance.ToString();
            textBoxMainSafes.Text = moneySafeBusiness.GetSafeStatementWithSummary(MainSafedto).Summary.FinalBalance.ToString();
            textBoxVodafone.Text = moneySafeBusiness.GetSafeStatementWithSummary(Vodafonedto).Summary.FinalBalance.ToString();
        }
        private MoneySafesBusiness CreateMoneySafesBusiness()
        {
            return new MoneySafesBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (IsMustUseMoneySafeForTrx)
            {
                uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
                var cashierMachine = uow.db.tbl_cashier_machines.Find(Program.Machine.Id, Program.SysK).DefaultMainSafeId;

                if (string.IsNullOrEmpty(cashierMachine))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.selectASafeFirstToOpenSession);
                    return;
                }
            }

            decimal preBalance = 0;
            try
            {
                preBalance = decimal.Parse(txtPreBalance.Text).removeZeros();
            }
            catch
            {
                preBalance = 0;
            }

            // استدعاء الفنكشن لجلب الورديه أو إنشائها
            var session = await sessionbus.StartOrGetSessionAsync(preBalance);

            // ✅ تسجيل العملية في اللوج داخل الـ btn مباشرة
            if (session != null && session.Status == true)
            {
                d.InsertIntoLog(
                    "tbl_casher_sessions",
                    "بدء اليومية",
                    "بدء اليومية",
                    "بدء يومية المستخدم رقم " + session.No,
                    null, null, session.Id);

                Program.Session_Id = session.Id;
                
                this.Close();
            }
        }

        private void FrmOpenBox_Load(object sender, EventArgs e)
        {

        }
    }
}
