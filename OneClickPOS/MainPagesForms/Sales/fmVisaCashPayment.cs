using static OneClickBusiness.Sync.ServerChanges;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System;
using System.Linq;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmVisaCashPayment : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        string billId;

        public decimal? visa = null;
        public decimal? cash = null;
        string locale = Program.currentBranch.Locale;

        public frmVisaCashPayment(decimal final, string billId = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);


            lblFinal.Text = final.ToString();
            if (billId != null)
            {
                tbl_SaleBills bill = uow.db.tbl_SaleBills
                                        .FirstOrDefault(x =>
                                            x.Id == billId &&
                                            x.SysK == Program.SysK &&
                                            x.IsDeleted != true);

                txtCash.Text = (bill.CashPaid ?? bill.Bill_Paid).ToString();
                lblVisa.Text = (bill.VisaPaid ?? 0).ToString();
            }
            else
            {
                txtCash.Text = final.ToString();
                lblVisa.Text = "0";
            }
            txtCash.Focus();
            this.billId = billId;

            if (locale == "سعودي")
            {
                label4.Text = "شبكة";
                label3.Text = "كاش";
            }
            else
            {
                label4.Text = "VISA";
                label3.Text = "CASH";
            }
        }

        #region Buttons

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (var transaction = uow.db.Database.BeginTransaction())
            {
                try
                {
                    // ✅ التحقق من القيم المدخلة
                    if (!decimal.TryParse(lblFinal.Text, out decimal total) ||
                        !decimal.TryParse(txtCash.Text, out decimal cash) ||
                        !decimal.TryParse(lblVisa.Text, out decimal visa))
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(
                            Messages.PleaseEnterValidNumericValues,
                            Messages.Error,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    // ✅ التحقق من المنطق الحسابي
                    if (cash < 0 || visa < 0 || (cash + visa != total))
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(
                            Messages.InvalidData,
                            Messages.CheckInputs,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    // ✅ تحديث قاعدة البيانات في حال وجود BillId
                    if (!string.IsNullOrEmpty(billId))
                    {
                        var bill = uow.db.tbl_SaleBills
                                      .FirstOrDefault(x =>
                                          x.Id == billId &&
                                          x.SysK == Program.SysK &&
                                          x.IsDeleted != true);
                                       
                        if (bill != null)
                        {
                            bill.CashPaid = cash;
                            bill.VisaPaid = visa;
                            bill.LastModifiedDate = DateTime.Now;
                            bill.LastActionUserId = Program.CurrentUser.Id;

                            uow.db.SaveChanges();

                            // ✅ Commit Transaction
                            transaction.Commit();

                            // ✅ ServerChanges بعد Commit
                            ServerChanges.SaveServerChanges(new ServerChangeDTO
                            {
                                connectionStr = uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_SaleBills",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", bill.Id)
                                },
                                machineId = uow.MachineId,
                                synchronization = uow.sync,
                                pos = uow.pos,
                                SysK = uow.SysK
                            });
                        }
                    }

                    // ✅ تحديث القيم في النوافذ الأخرى
                    frmMakeOrder1026.cashPAid = cash;
                    frmMakeOrder1026.VisaPaid = visa;
                    FrmTakeAwayTouch.cashPAid = cash;
                    FrmTakeAwayTouch.VisaPaid = visa;

                    // ✅ إغلاق النموذج بعد التنفيذ الناجح
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        string.Format(Messages.UnexpectedErrorWithNewline, ex.Message, Environment.NewLine),
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region TextBox

        private void txtCash_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(lblFinal.Text, out decimal final) &&
                 decimal.TryParse(txtCash.Text, out decimal paid))
            {
                decimal visa = final - paid;
                lblVisa.Text = visa.ToString("0.00"); // عرض رقمين عشريين
            }
            else
            {
                lblVisa.Text = "0.00"; // ما نرميش Error، بس نرجع القيمة الافتراضية
            }
        }

        #endregion

        private void frmVisaCashPayment_Load(object sender, EventArgs e)
        {

        }
    }
}
