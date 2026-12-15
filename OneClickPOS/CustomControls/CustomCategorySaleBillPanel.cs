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
    public partial class CustomCategorySaleBillPanel : UserControl
    {

        public CustomCategorySaleBillPanel()
        {
            InitializeComponent();

            //gunaPriceButton.Click += this.Click;
            //gunaPriceButton.Click += this.Click;
            //gunaPriceButton.Click += this.Click;
        }

        private string _imagePath;
        [Category("CustomProps")]
        public string ImagePath
        {
            get { return _imagePath; }
            set { _imagePath = value; picItem.ImageLocation = _imagePath; }
        }

        private PictureBoxSizeMode _ImageSizeMode;
        [Category("CustomProps")]
        public PictureBoxSizeMode ImageSizeMode
        {
            get { return _ImageSizeMode; }
            set { _ImageSizeMode = value; picItem.SizeMode = _ImageSizeMode; }
        }

        private string _title;
        [Category("CustomProps")]
        public string Title
        {
            get { return _title; }
            set { _title = value; gunaTitleButton.Text = _title; }
        }

        //private string _price;
        //[Category("CustomProps")]
        //public string Price
        //{
        //    get { return _price; }
        //    set { _price = value; gunaPriceButton.Text = _price; }
        //}

        //private bool _showPrice;
        //[Category("CustomProps")]
        //public bool ShowPrice
        //{
        //    get { return _showPrice; }
        //    set
            //{
        //        _showPrice = value; gunaPriceButton.Visible = _showPrice;
        //    }
        //}

        private bool _havePicture;
        [Category("CustomProps")]
        public bool HavePicture
        {
            get { return _havePicture; }
            set
            {
                _havePicture = value;
                UpdateSize();
            }
        }

        private bool _useBigSize;
        [Category("CustomProps")]
        public bool UseBigSize
        {
            get { return _useBigSize; }
            set
            {
                _useBigSize = value;
                UpdateSize();
            }
        }


        private void UpdateSize()
        {
            if (_havePicture)
            {
                picItem.Visible = true;
                //picItem.Size = new Size(140, 76)
                if (_useBigSize)
                {
                    this.Size = new Size(185, 105);
                }
                else
                {
                    this.Size = new Size(150, 105);
                }
            }
            else
            {
                picItem.Visible = false;
                if (_useBigSize)
                {
                    this.Size = new Size(185, 60);
                }
                else
                {
                    this.Size = new Size(150, 57);
                }
            }
        }
        
        private Color _backGroundColor;
        [Category("CustomProps")]  
        public Color BackGroundColors
        {
            get { return _backGroundColor; }
            set { _backGroundColor = value; this.BackColor = _backGroundColor; } 
        }

        private Color _titleBackGroundColor;
        [Category("CustomProps")]
        public Color TitleBackGroundColors
        {
            get { return _titleBackGroundColor; }
            set { _titleBackGroundColor = value; this.gunaTitleButton.BaseColor = _titleBackGroundColor; }
        }

        //private Color _priceBackGroundColor;
        //[Category("CustomProps")]
        //public Color PriceBackGroundColors
        //{
        //    get { return _priceBackGroundColor; }
        //    set { _priceBackGroundColor = value; gunaPriceButton.BackColor = _priceBackGroundColor; }
        //}

        private Color _titleFontColor;
        [Category("CustomProps")]
        public Color TitleFontColor
        {
            get { return _titleFontColor; }
            set { _titleFontColor = value; gunaTitleButton.ForeColor = _titleFontColor; }
        }
    }
}
