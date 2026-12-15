
using OneClickBusiness.Resources;
using System;
using System.Windows.Forms;

namespace OneClickPOS.EMenuForms
{
    public partial class FrmRefuseOrderReason : Form
    {
        public string reason = "";
        public FrmRefuseOrderReason()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
           bool done = !string.IsNullOrEmpty(txtReason.Text);
            if (done)
            {
                reason = txtReason.Text;
                this.Close();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.RejectReasonRequired, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
