using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.CustomControls
{
    public partial class CalculatorNumbers : UserControl
    {
        public delegate void StatusUpdateHandler(object sender, EventArgs e);
        public event StatusUpdateHandler OnUpdateStatus;

        public CalculatorNumbers()
        {
            InitializeComponent();
        }

        private Color _backgroundColor;
        [Category("Custom Props")]
        public Color BackgroundColor
        {
            get { return _backgroundColor; }
            set { _backgroundColor = value; gunaGradient2Panel1.BackColor = _backgroundColor; }
        }

        private bool _haveDecimalNumbers;
        [Category("Custom Props")]
        public bool HaveDecimalNumbers
        {
            get { return _haveDecimalNumbers; }
            set
            {
                _haveDecimalNumbers = value;
                btnDecimalNumber1.Visible = btnDecimalNumber2.Visible = btnDecimalNumber3.Visible = btnDecimalNumber4.Visible = btnDecimalNumber5.Visible = _haveDecimalNumbers;

                if (_haveDecimalNumbers)
                {
                    btnClear.Size = new Size(174, 36);
                    this.Size = new Size(189, 220);
                }
                else
                {
                    this.Size = new Size(134, 220);
                    btnClear.Size = new Size(119, 36);
                }
            }
        }

        //When button is clicked, this is trigged
        private void Button_Click(object sender, EventArgs e)
        {
            //In here, you now trigger your custom event
            UpdateStatus(sender, e);
        }


        private void UpdateStatus(object sender, EventArgs e)
        {
            OnUpdateStatus?.Invoke(sender, e);
        }
    }
}
