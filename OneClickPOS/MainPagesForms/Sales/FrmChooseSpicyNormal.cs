using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmChooseSpicyNormal : DevExpress.XtraEditors.XtraForm
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        string _itemId = null;
        bool defaultNum = true;

        public FrmChooseSpicyNormal(string itemId)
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
            else
            {
                numSpicy.Value = newVal;
            }
        }
        
        private void FrmChooseSpicyNormal_Load(object sender, EventArgs e)
        {
           var item = uow.db.tbl_product.Find(_itemId,uow.SysK);

           numNormal.Value = Convert.ToDecimal(item.PartsCount);
          numSpicy.Value = 0;
        }

        private void numNormal_ValueChanged(object sender, EventArgs e)
        {
            var item = uow.db.tbl_product.Find(_itemId, uow.SysK);
            
            if ((numNormal.Value + numSpicy.Value) > item.PartsCount)
            {
                if (numNormal.Value < Convert.ToDecimal(item.PartsCount))
                {
                    numSpicy.Value = Convert.ToDecimal(item.PartsCount) - numNormal.Value;
                }
                
                if ((numNormal.Value + numSpicy.Value) > item.PartsCount)
                {
                    numNormal.Value = Convert.ToDecimal(item.PartsCount);
                    numSpicy.Value = 0;
                }
            }
            else
            {
                numSpicy.Value = Convert.ToDecimal(item.PartsCount) - numNormal.Value;
            }
        }

        private void numSpicy_ValueChanged(object sender, EventArgs e)
        {
            var item = uow.db.tbl_product.Find(_itemId, uow.SysK);

            numNormal.Value = Convert.ToDecimal(item.PartsCount) - numSpicy.Value;

            if ((numNormal.Value + numSpicy.Value) > item.PartsCount)
            {
                numNormal.Value = Convert.ToDecimal(item.PartsCount);
                numSpicy.Value = 0;
            }
            else
            {
                numNormal.Value = Convert.ToDecimal(item.PartsCount) - numSpicy.Value;
            }
        }

        private void gunaButton3_Click(object sender, EventArgs e)
        {
            frmMakeOrder1026.spicy = numSpicy.Value.ToString();
            frmMakeOrder1026.normal = numNormal.Value.ToString();
            this.Close();
        }

        private void numNormal_KeyDown(object sender, KeyEventArgs e)
        {
            var item = uow.db.tbl_product.Find(_itemId, uow.SysK);

            if ((numNormal.Value + numSpicy.Value) > item.PartsCount)
            {
                numNormal.Value = Convert.ToDecimal(item.PartsCount);
                numSpicy.Value = 0;
            }
            else
            {
                numSpicy.Value = Convert.ToDecimal(item.PartsCount) - numNormal.Value;
            }
        }

        private void numSpicy_KeyDown(object sender, KeyEventArgs e)
        {
            var item = uow.db.tbl_product.Find(_itemId, uow.SysK);

            if ((numNormal.Value + numSpicy.Value) > item.PartsCount)
            {
                numNormal.Value = Convert.ToDecimal(item.PartsCount);
                numSpicy.Value = 0;
            }
            else
            {
                numNormal.Value = Convert.ToDecimal(item.PartsCount) - numSpicy.Value;
            }
        }

        private void numNormal_Click(object sender, EventArgs e)
        {
            defaultNum = true;
        }

        private void numSpicy_Click(object sender, EventArgs e)
        {
            defaultNum = false;
        }
    }
}