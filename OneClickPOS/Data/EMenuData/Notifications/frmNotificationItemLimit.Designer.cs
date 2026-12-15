namespace OneClickPOS.Notifications
{
    partial class frmNotificationItemLimit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNotificationItemLimit));
            this.btnClose = new Guna.UI.WinForms.GunaButton();
            this.picAction = new Guna.UI.WinForms.GunaPictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblTitle = new Guna.UI.WinForms.GunaLabel();
            this.pnlSlide = new Guna.UI.WinForms.GunaElipsePanel();
            this.lblSupTitle = new Guna.UI.WinForms.GunaLabel();
            ((System.ComponentModel.ISupportInitialize)(this.picAction)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.Animated = true;
            this.btnClose.AnimationHoverSpeed = 0.07F;
            this.btnClose.AnimationSpeed = 0.03F;
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = global::OneClickPOS.Properties.Resources.Icon_Cancel;
            this.btnClose.BaseColor = System.Drawing.Color.Transparent;
            this.btnClose.BorderColor = System.Drawing.Color.Black;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnClose.FocusedColor = System.Drawing.Color.Empty;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Image = null;
            this.btnClose.ImageSize = new System.Drawing.Size(20, 20);
            this.btnClose.Name = "btnClose";
            this.btnClose.OnHoverBaseColor = System.Drawing.Color.Transparent;
            this.btnClose.OnHoverBorderColor = System.Drawing.Color.Transparent;
            this.btnClose.OnHoverForeColor = System.Drawing.Color.Transparent;
            this.btnClose.OnHoverImage = null;
            this.btnClose.OnPressedColor = System.Drawing.Color.Transparent;
            this.btnClose.Radius = 6;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // picAction
            // 
            resources.ApplyResources(this.picAction, "picAction");
            this.picAction.BaseColor = System.Drawing.Color.White;
            this.picAction.Name = "picAction";
            this.picAction.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.Name = "lblTitle";
            // 
            // pnlSlide
            // 
            resources.ApplyResources(this.pnlSlide, "pnlSlide");
            this.pnlSlide.BackColor = System.Drawing.Color.Transparent;
            this.pnlSlide.BaseColor = System.Drawing.Color.White;
            this.pnlSlide.Name = "pnlSlide";
            // 
            // lblSupTitle
            // 
            resources.ApplyResources(this.lblSupTitle, "lblSupTitle");
            this.lblSupTitle.Name = "lblSupTitle";
            // 
            // frmNotificationItemLimit
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblSupTitle);
            this.Controls.Add(this.pnlSlide);
            this.Controls.Add(this.picAction);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmNotificationItemLimit";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.picAction)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI.WinForms.GunaButton btnClose;
        private Guna.UI.WinForms.GunaPictureBox picAction;
        private Guna.UI.WinForms.GunaLabel lblTitle;
        internal System.Windows.Forms.Timer timer1;
        private Guna.UI.WinForms.GunaElipsePanel pnlSlide;
        private Guna.UI.WinForms.GunaLabel lblSupTitle;
    }
}