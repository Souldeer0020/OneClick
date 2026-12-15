using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmCashPay : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        public frmCashPay(decimal final)
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            
            lblFinal.Text = final.ToString();
            textBox1.Text = final.ToString();
            lblREst.Text = "0";
            textBox1.Focus();
        }

       
        decimal final = 0;
        decimal paid = 0;

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(lblFinal.Text, out final) && decimal.TryParse(textBox1.Text, out paid))
            {
                decimal rest = paid - final;
                lblREst.Text = rest.ToString("0.00"); // تنسيق عشري بسيط
            }
            else
            {
                lblREst.Text = "0.00"; // بدل ما نرمي Error أو MessageBox
            }
        }


       
        private void button1_Click(object sender, EventArgs e)
        {
            
            try
            {
                // ✅ التحقق من صحة القيمة المدخلة
                if (!decimal.TryParse(textBox1.Text.Trim(), out decimal paidAmount))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.PleaseEnterValidNumericValue,
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                // ✅ التحقق من أن المبلغ كافٍ
                if (paidAmount < final)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.PaidAmountIsLessThanRequired,
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                // ✅ حفظ القيمة في النوافذ الأخرى
                frmMakeOrder1026.PAid = paidAmount;
                FrmTakeAwayTouch.PAid = paidAmount;
                PlayStation.FrmPSSaleScreen.PAid = paidAmount;

                // ✅ تسجيل العملية في السجل
                d.InsertIntoLog(
                    "tbl_SaleBills",
                    "الدفع الكاش",
                    "إضافة",
                    "إضافة دفع كاش",
                    null,
                    null,
                    null);

                // ✅ إغلاق النموذج بعد النجاح
                this.Close();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.UnexpectedErrorWithNewline, ex.Message, Environment.NewLine),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void frmCashPay_Load(object sender, EventArgs e)
        {

        }
    }
}
