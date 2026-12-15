namespace OneClickPOS.CustomControls
{
    partial class TableViewerPanel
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TableViewerPanel));
            this.pnlMain = new Guna.UI.WinForms.GunaElipsePanel();
            this.gunaElipsePanel1 = new Guna.UI.WinForms.GunaElipsePanel();
            this.btnTableNo = new Guna.UI.WinForms.GunaButton();
            this.btnSetting = new Guna.UI.WinForms.GunaButton();
            this.btnMakeOrder = new Guna.UI.WinForms.GunaButton();
            this.lblTextPrint = new Guna.UI.WinForms.GunaLabel();
            this.picTable = new Guna.UI.WinForms.GunaPictureBox();
            this.pnlMain.SuspendLayout();
            this.gunaElipsePanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTable)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.Transparent;
            this.pnlMain.BaseColor = System.Drawing.Color.Honeydew;
            this.pnlMain.Controls.Add(this.gunaElipsePanel1);
            this.pnlMain.Controls.Add(this.btnSetting);
            this.pnlMain.Controls.Add(this.btnMakeOrder);
            this.pnlMain.Controls.Add(this.lblTextPrint);
            this.pnlMain.Controls.Add(this.picTable);
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Name = "pnlMain";
            // 
            // gunaElipsePanel1
            // 
            this.gunaElipsePanel1.BackColor = System.Drawing.Color.Transparent;
            this.gunaElipsePanel1.BaseColor = System.Drawing.Color.LightGray;
            this.gunaElipsePanel1.Controls.Add(this.btnTableNo);
            resources.ApplyResources(this.gunaElipsePanel1, "gunaElipsePanel1");
            this.gunaElipsePanel1.Name = "gunaElipsePanel1";
            // 
            // btnTableNo
            // 
            this.btnTableNo.Animated = true;
            this.btnTableNo.AnimationHoverSpeed = 0.07F;
            this.btnTableNo.AnimationSpeed = 0.03F;
            this.btnTableNo.BackColor = System.Drawing.Color.Transparent;
            this.btnTableNo.BaseColor = System.Drawing.Color.LightGray;
            this.btnTableNo.BorderColor = System.Drawing.Color.Black;
            this.btnTableNo.DialogResult = System.Windows.Forms.DialogResult.None;
            resources.ApplyResources(this.btnTableNo, "btnTableNo");
            this.btnTableNo.FocusedColor = System.Drawing.Color.Empty;
            this.btnTableNo.ForeColor = System.Drawing.Color.Black;
            this.btnTableNo.Image = null;
            this.btnTableNo.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnTableNo.ImageSize = new System.Drawing.Size(30, 30);
            this.btnTableNo.Name = "btnTableNo";
            this.btnTableNo.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnTableNo.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnTableNo.OnHoverForeColor = System.Drawing.Color.White;
            this.btnTableNo.OnHoverImage = null;
            this.btnTableNo.OnPressedColor = System.Drawing.Color.Black;
            this.btnTableNo.Radius = 4;
            this.btnTableNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnSetting
            // 
            resources.ApplyResources(this.btnSetting, "btnSetting");
            this.btnSetting.Animated = true;
            this.btnSetting.AnimationHoverSpeed = 0.07F;
            this.btnSetting.AnimationSpeed = 0.03F;
            this.btnSetting.BackColor = System.Drawing.Color.Transparent;
            this.btnSetting.BackgroundImage = global::OneClickPOS.Properties.Resources.icons8_select_cell_25px;
            this.btnSetting.BaseColor = System.Drawing.Color.Transparent;
            this.btnSetting.BorderColor = System.Drawing.Color.Silver;
            this.btnSetting.BorderSize = 1;
            this.btnSetting.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnSetting.FocusedColor = System.Drawing.Color.Empty;
            this.btnSetting.ForeColor = System.Drawing.Color.Black;
            this.btnSetting.Image = null;
            this.btnSetting.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnSetting.ImageSize = new System.Drawing.Size(30, 30);
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnSetting.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnSetting.OnHoverForeColor = System.Drawing.Color.White;
            this.btnSetting.OnHoverImage = null;
            this.btnSetting.OnPressedColor = System.Drawing.Color.Black;
            this.btnSetting.Radius = 7;
            this.btnSetting.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnMakeOrder
            // 
            resources.ApplyResources(this.btnMakeOrder, "btnMakeOrder");
            this.btnMakeOrder.Animated = true;
            this.btnMakeOrder.AnimationHoverSpeed = 0.07F;
            this.btnMakeOrder.AnimationSpeed = 0.03F;
            this.btnMakeOrder.BackColor = System.Drawing.Color.Transparent;
            this.btnMakeOrder.BaseColor = System.Drawing.Color.SkyBlue;
            this.btnMakeOrder.BorderColor = System.Drawing.Color.Black;
            this.btnMakeOrder.BorderSize = 1;
            this.btnMakeOrder.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnMakeOrder.FocusedColor = System.Drawing.Color.Empty;
            this.btnMakeOrder.ForeColor = System.Drawing.Color.Black;
            this.btnMakeOrder.Image = global::OneClickPOS.Properties.Resources.icons8_checkout_64px;
            this.btnMakeOrder.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnMakeOrder.ImageSize = new System.Drawing.Size(35, 35);
            this.btnMakeOrder.Name = "btnMakeOrder";
            this.btnMakeOrder.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnMakeOrder.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnMakeOrder.OnHoverForeColor = System.Drawing.Color.White;
            this.btnMakeOrder.OnHoverImage = null;
            this.btnMakeOrder.OnPressedColor = System.Drawing.Color.Black;
            this.btnMakeOrder.Radius = 7;
            this.btnMakeOrder.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnMakeOrder.TextRenderingHint = Guna.UI.WinForms.DrawingTextRenderingHint.AntiAliasGridFit;
            // 
            // lblTextPrint
            // 
            resources.ApplyResources(this.lblTextPrint, "lblTextPrint");
            this.lblTextPrint.BackColor = System.Drawing.Color.White;
            this.lblTextPrint.ForeColor = System.Drawing.Color.Navy;
            this.lblTextPrint.Name = "lblTextPrint";
            // 
            // picTable
            // 
            resources.ApplyResources(this.picTable, "picTable");
            this.picTable.BackColor = System.Drawing.Color.Honeydew;
            this.picTable.BackgroundImage = global::OneClickPOS.Properties.Resources.empty_talble;
            this.picTable.BaseColor = System.Drawing.Color.White;
            this.picTable.Name = "picTable";
            this.picTable.TabStop = false;
            // 
            // TableViewerPanel
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.pnlMain);
            this.Name = "TableViewerPanel";
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.gunaElipsePanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picTable)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI.WinForms.GunaElipsePanel pnlMain;
        private Guna.UI.WinForms.GunaPictureBox picTable;
        private Guna.UI.WinForms.GunaLabel lblTextPrint;
        private Guna.UI.WinForms.GunaButton btnMakeOrder;
        private Guna.UI.WinForms.GunaButton btnSetting;
        private Guna.UI.WinForms.GunaElipsePanel gunaElipsePanel1;
        private Guna.UI.WinForms.GunaButton btnTableNo;
    }
}
