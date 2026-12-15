using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI.WinForms;

namespace OneClickPOS.CustomControls
{
    public partial class TableViewerPanel : UserControl
    {
        public TableViewerPanel()
        {
            InitializeComponent();
        }

        private string _imagePath;
        [Category("CustomProps")]
        public string ImagePath
        {
            get { return _imagePath; }
            set { _imagePath = value; picTable.ImageLocation = _imagePath; }
        }

        private string _tableNo;
        [Category("CustomProps")]
        public string TableNo
        {
            get { return _tableNo; }
            set { _tableNo = value; btnTableNo.Text = _tableNo; }
        }

        private bool _showLblTextPrint;
        [Category("CustomProps")]
        public bool ShowLblTextPrint
        {
            get { return _showLblTextPrint; }
            set { _showLblTextPrint = value; lblTextPrint.Visible = _showLblTextPrint; }
        }

        /// ColorChanged

        private Color _panelBackColor;
        [Category("CustomProps")]
        public Color PanelBackColor
        {
            get { return _panelBackColor; }
            set { _panelBackColor = value; pnlMain.BaseColor = _panelBackColor; }
        }

        private Color _btnOrderBackColor;
        [Category("CustomProps")]
        public Color BtnOrderBackColor
        {
            get { return _btnOrderBackColor; }
            set { _btnOrderBackColor = value; btnMakeOrder.BaseColor = _btnOrderBackColor; }
        }

        private Color _btnSettingBackColor;
        [Category("CustomProps")]
        public Color BtnSettingBackColor
        {
            get { return _btnSettingBackColor; }
            set { _btnSettingBackColor = value; btnSetting.BaseColor = _btnSettingBackColor; }
        }

        private Color _btnTableNoFontColor;
        [Category("CustomProps")]
        public Color BtnTableNoFontColor
        {
            get { return _btnTableNoFontColor; }
            set { _btnTableNoFontColor = value; btnTableNo.ForeColor = _btnTableNoFontColor; }
        }

        private Color _lblTextFontColor;
        [Category("CustomProps")]
        public Color LblTextFontColor
        {
            get { return _lblTextFontColor; }
            set { _lblTextFontColor = value; lblTextPrint.ForeColor = _lblTextFontColor; }
        }
    }
}
