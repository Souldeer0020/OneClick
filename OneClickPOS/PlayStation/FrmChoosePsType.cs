using System;
using System.Windows.Forms;

namespace OneClickPOS.PlayStation
{
    public partial class FrmChoosePsType : Form
    {
        public FrmChoosePsType()
        {
            InitializeComponent();
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            FrmPSSaleScreen.PSType = 0;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmPSSaleScreen.PSType = 1;
            this.Close();
        }
    }
}
