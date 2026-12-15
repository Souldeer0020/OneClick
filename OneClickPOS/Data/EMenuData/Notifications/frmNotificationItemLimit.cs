using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.Notifications
{
    public partial class frmNotificationItemLimit : Form
    {
        int PositionWidth, PositionHeight;

        Enums.NotificationType type;
        public frmNotificationItemLimit(string title, string supTitle, Enums.NotificationType type)
        {
            InitializeComponent();

            lblTitle.Text = title;
            lblSupTitle.Text = supTitle;
            this.type = type;
        }

        

        private Enums.NotificationAction _action;

        public void ShowAlert()
        {
            this.Opacity = 0.0;
            this.StartPosition = FormStartPosition.Manual;
            string FName;
            for (int i = 1; i < 10; i++)
            {
                FName = "Alert" + i.ToString();
                frmNotificationItemLimit frm = (frmNotificationItemLimit)Application.OpenForms[FName];

                if (frm == null)
                {
                    Name = FName;
                    PositionWidth = Screen.PrimaryScreen.WorkingArea.Width - Width + 15;
                    PositionHeight = Screen.PrimaryScreen.WorkingArea.Height - Height * i - 5 * i;
                    Location = new Point(PositionWidth, PositionHeight);

                    break;
                }
            }

            PositionWidth = Screen.PrimaryScreen.WorkingArea.Width - base.Width - 5;

            switch (type)
            {
                case Enums.NotificationType.Success:
                    picAction.Image = Properties.Resources.Success_Icon;
                    pnlSlide.BaseColor = Color.SeaGreen;
                    break;
                case Enums.NotificationType.Info:
                    picAction.Image = Properties.Resources.Information_Icon;
                    pnlSlide.BaseColor = Color.RoyalBlue;
                    break;
                case Enums.NotificationType.Warning:
                    picAction.Image = Properties.Resources.Warning_Icon;
                    pnlSlide.BaseColor = Color.DarkOrange;
                    break;
                case Enums.NotificationType.Erorr:
                    picAction.Image = Properties.Resources.Erorr_Icon;
                    pnlSlide.BaseColor = Color.DarkRed;
                    break;
            }
            
            Show();
            _action = Enums.NotificationAction.start;
            timer1.Interval = 1;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            switch (_action)
            {
                case Enums.NotificationAction.wait:
                    timer1.Interval = 5000;
                    _action = Enums.NotificationAction.close;
                    break;
                case Enums.NotificationAction.start:
                    timer1.Interval = 1;
                    Opacity += 0.1;
                    if (PositionWidth < Location.X)
                    {
                        this.Left--;
                    }
                    else
                    {
                        if (Opacity == 1.0)
                        {
                            _action = Enums.NotificationAction.wait;
                        }
                    }
                    break;
                case Enums.NotificationAction.close:
                    timer1.Interval = 1;
                    Opacity -= 0.1;
                    this.Left -= 3;
                    if (base.Opacity == 0.0)
                    {
                        base.Close();
                        //ShowAlert();
                    }
                    break;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            timer1.Interval = 1;
            _action = Enums.NotificationAction.close;
        }
    }
}
