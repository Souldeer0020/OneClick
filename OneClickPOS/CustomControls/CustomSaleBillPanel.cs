using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace OneClickPOS.CustomControls
{
    public partial class CustomSaleBillPanel : UserControl
    {
        private static readonly Color DarkRed = Color.FromArgb(255, 192, 0, 0);
        private static readonly Color LightYellow = Color.FromArgb(255, 255, 255, 192);

        public CustomSaleBillPanel()
        {
            InitializeComponent();

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);

            DoubleBuffered = true;

            PropertyInfo doubleBufferProp = typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance);

            doubleBufferProp?.SetValue(mainPanel, true, null);
        }

        #region Mouse Events

        private void mainPanel_MouseEnter(object sender, EventArgs e)
        {
            mainPanel.BaseColor = Color.OrangeRed;

            ApplyButtonStyle(
                gunaPriceButton,
                Color.Transparent,
                Color.Transparent,
                Color.White);

            ApplyButtonStyle(
                gunaTitleButton,
                Color.Transparent,
                Color.Transparent,
                Color.White);
        }

        private void mainPanel_MouseLeave(object sender, EventArgs e)
        {
            mainPanel.BaseColor = Color.White;

            ApplyButtonStyle(
                gunaPriceButton,
                Color.White,
                Color.White,
                DarkRed);

            ApplyButtonStyle(
                gunaTitleButton,
                LightYellow,
                LightYellow,
                Color.Black);
        }

        private static void ApplyButtonStyle(
            Guna.UI.WinForms.GunaButton button,
            Color baseColor,
            Color hoverColor,
            Color foreColor)
        {
            button.BaseColor = baseColor;
            button.OnHoverBaseColor = hoverColor;
            button.ForeColor = foreColor;
            button.OnHoverForeColor = foreColor;
        }

        #endregion

        #region Properties

        private string _imagePath;

        [Category(nameof(CustomProps))]
        public string ImagePath
        {
            get => _imagePath;
            set
            {
                if (_imagePath == value)
                    return;

                _imagePath = value;
                picItem.ImageLocation = value;
            }
        }

        private string _title;

        [Category(nameof(CustomProps))]
        public string Title
        {
            get => _title;
            set
            {
                if (_title == value)
                    return;

                _title = value;
                gunaTitleButton.Text = value;
            }
        }

        private string _price;

        [Category(nameof(CustomProps))]
        public string Price
        {
            get => _price;
            set
            {
                if (_price == value)
                    return;

                _price = value;
                gunaPriceButton.Text = value;
            }
        }

        private bool _showPrice;

        [Category(nameof(CustomProps))]
        public bool ShowPrice
        {
            get => _showPrice;
            set
            {
                if (_showPrice == value)
                    return;

                _showPrice = value;
                gunaPriceButton.Visible = value;
            }
        }

        private bool _havePicture;

        [Category(nameof(CustomProps))]
        public bool HavePicture
        {
            get => _havePicture;
            set
            {
                _havePicture = value;
                UpdateSize();
            }
        }

        private bool _useBigSize;

        [Category(nameof(CustomProps))]
        public bool UseBigSize
        {
            get => _useBigSize;
            set
            {
                _useBigSize = value;
                UpdateSize();
            }
        }

        private Color _backGroundColor;

        [Category(nameof(CustomProps))]
        public Color BackGroundColors
        {
            get => _backGroundColor;
            set
            {
                if (_backGroundColor == value)
                    return;

                _backGroundColor = value;
                BackColor = value;
            }
        }

        private Color _titleBackGroundColor;

        [Category(nameof(CustomProps))]
        public Color TitleBackGroundColors
        {
            get => _titleBackGroundColor;
            set
            {
                if (_titleBackGroundColor == value)
                    return;

                _titleBackGroundColor = value;
                gunaTitleButton.BaseColor = value;
            }
        }

        private Color _priceBackGroundColor;

        [Category(nameof(CustomProps))]
        public Color PriceBackGroundColors
        {
            get => _priceBackGroundColor;
            set
            {
                if (_priceBackGroundColor == value)
                    return;

                _priceBackGroundColor = value;
                gunaPriceButton.BackColor = value;
            }
        }

        private Color _titleFontColor;

        [Category(nameof(CustomProps))]
        public Color TitleFontColor
        {
            get => _titleFontColor;
            set
            {
                if (_titleFontColor == value)
                    return;

                _titleFontColor = value;
                gunaTitleButton.ForeColor = value;
            }
        }

        #endregion

        #region Methods

        private void UpdateSize()
        {
            SuspendLayout();

            try
            {
                picItem.Visible = _havePicture;

                if (_havePicture)
                {
                    Size = _useBigSize
                        ? new Size(175, 95)
                        : new Size(115, 95);
                }
                else
                {
                    Size = _useBigSize
                        ? new Size(290, 50)
                        : new Size(135, 47);
                }
            }
            finally
            {
                ResumeLayout(false);
            }
        }

        #endregion
    }

    internal static class CustomProps
    {
    }
}