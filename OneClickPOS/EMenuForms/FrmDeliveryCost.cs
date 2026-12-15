using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Windows.Forms;

namespace OneClickPOS.EMenuForms
{
    public partial class FrmDeliveryCost : Form
    {
        public decimal deliveryCost = 0;
        public FrmDeliveryCost()
        {
            InitializeComponent();
            txtCost.KeyPress += ImportantFunctions.textBox1_KeyPress;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
           bool done = decimal.TryParse(txtCost.Text, out deliveryCost);
            if (done)
            {
                this.Close();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvalidDeliveryFee, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
