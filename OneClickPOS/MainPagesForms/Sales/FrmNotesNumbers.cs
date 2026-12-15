using System;
using System.Windows.Forms; 
using OneClickPOS.Data;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS;

namespace OneClickPOS
{
    public partial class FrmNotesNumbers : DevExpress.XtraEditors.XtraForm
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        string _itemId = null;
        bool defaultNum = true;

        // 1. خاصية عامة للاحتفاظ بالرقم المختار وقراءته من الشاشة الرئيسية
        public int SelectedNumber { get; set; } = 0;

        // تعديل الـ Constructor لاستقبال الـ itemId اختصاراً لو هتحتاجه مستقبلاً بدون ضرب الكود
        public FrmNotesNumbers(string itemId = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            calculatorNumbers1.OnUpdateStatus += calculatorNumbers1_UpdateState;

            _itemId = itemId;

            this.ActiveControl = numNormal;
        }

        private void calculatorNumbers1_UpdateState(object sender, EventArgs e)
        {
            decimal newVal = 0;
            decimal.TryParse(((Guna.UI.WinForms.GunaButton)sender).Text, out newVal);

            if (defaultNum)
            {
                numNormal.Value = newVal;
            }
        }

        private void FrmChooseSpicyNormal_Load(object sender, EventArgs e)
        {

        }

        private void numNormal_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numSpicy_ValueChanged(object sender, EventArgs e)
        {

        }

        // 2. تعديل زرار التأكيد والحفظ لتمرير النتيجة بنجاح للـ DataGridView
        private void gunaButton3_Click(object sender, EventArgs e)
        {
            // حفظ القيمة الحالية داخل الـ Property المخصصة
            SelectedNumber = Convert.ToInt32(numNormal.Value);

            // لو عايز الكود القديم يفضل شغال مع الشاشة التانية سيبه كدة:
            // frmMakeOrder1026.normal = numNormal.Value.ToString(); 

            // تعيين نتيجة الشاشة بنجاح وإغلاقها
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void numNormal_KeyDown(object sender, KeyEventArgs e)
        {
            // لو عاوز لما يدوس Enter على الكيبورد ينفذ الحفظ فوراً كاختصار سريع للكاشير
            if (e.KeyCode == Keys.Enter)
            {
                gunaButton3.PerformClick();
            }
        }

        private void numSpicy_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void numNormal_Click(object sender, EventArgs e)
        {
            defaultNum = true;
        }

        private void numSpicy_Click(object sender, EventArgs e)
        {
            defaultNum = false;
        }

        private void calculatorNumbers1_Load(object sender, EventArgs e)
        {

        }
    }
}