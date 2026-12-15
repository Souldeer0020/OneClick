namespace OneClickPOS.CustomControls
{
    partial class CustomSaleBillPanel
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
            this.mainPanel = new Guna.UI.WinForms.GunaElipsePanel();
            this.gunaTitleButton = new Guna.UI.WinForms.GunaButton();
            this.gunaPriceButton = new Guna.UI.WinForms.GunaButton();
            this.picItem = new System.Windows.Forms.PictureBox();
            this.mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picItem)).BeginInit();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.Transparent;
            this.mainPanel.BaseColor = System.Drawing.Color.White;
            this.mainPanel.Controls.Add(this.gunaTitleButton);
            this.mainPanel.Controls.Add(this.gunaPriceButton);
            this.mainPanel.Controls.Add(this.picItem);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(115, 95);
            this.mainPanel.TabIndex = 0;
            this.mainPanel.MouseLeave += new System.EventHandler(this.mainPanel_MouseLeave);
            // 
            // gunaTitleButton
            // 
            this.gunaTitleButton.AnimationHoverSpeed = 0.07F;
            this.gunaTitleButton.AnimationSpeed = 0.03F;
            this.gunaTitleButton.BackColor = System.Drawing.Color.Transparent;
            this.gunaTitleButton.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.gunaTitleButton.BorderColor = System.Drawing.Color.Black;
            this.gunaTitleButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gunaTitleButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaTitleButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gunaTitleButton.FocusedColor = System.Drawing.Color.Empty;
            this.gunaTitleButton.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold);
            this.gunaTitleButton.ForeColor = System.Drawing.Color.Black;
            this.gunaTitleButton.Image = null;
            this.gunaTitleButton.ImageSize = new System.Drawing.Size(20, 20);
            this.gunaTitleButton.Location = new System.Drawing.Point(0, 52);
            this.gunaTitleButton.Name = "gunaTitleButton";
            this.gunaTitleButton.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.gunaTitleButton.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaTitleButton.OnHoverForeColor = System.Drawing.Color.Black;
            this.gunaTitleButton.OnHoverImage = null;
            this.gunaTitleButton.OnPressedColor = System.Drawing.Color.Black;
            this.gunaTitleButton.Radius = 6;
            this.gunaTitleButton.Size = new System.Drawing.Size(115, 21);
            this.gunaTitleButton.TabIndex = 4;
            this.gunaTitleButton.Tag = "Name";
            this.gunaTitleButton.Text = "بيتزا مرجريتا";
            this.gunaTitleButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.gunaTitleButton.MouseEnter += new System.EventHandler(this.mainPanel_MouseLeave);
            this.gunaTitleButton.MouseLeave += new System.EventHandler(this.mainPanel_MouseLeave);
            // 
            // gunaPriceButton
            // 
            this.gunaPriceButton.AnimationHoverSpeed = 0.07F;
            this.gunaPriceButton.AnimationSpeed = 0.03F;
            this.gunaPriceButton.BackColor = System.Drawing.Color.Transparent;
            this.gunaPriceButton.BaseColor = System.Drawing.Color.White;
            this.gunaPriceButton.BorderColor = System.Drawing.Color.Black;
            this.gunaPriceButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gunaPriceButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaPriceButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gunaPriceButton.FocusedColor = System.Drawing.Color.Empty;
            this.gunaPriceButton.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold);
            this.gunaPriceButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.gunaPriceButton.Image = null;
            this.gunaPriceButton.ImageSize = new System.Drawing.Size(20, 20);
            this.gunaPriceButton.Location = new System.Drawing.Point(0, 73);
            this.gunaPriceButton.Name = "gunaPriceButton";
            this.gunaPriceButton.OnHoverBaseColor = System.Drawing.Color.White;
            this.gunaPriceButton.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaPriceButton.OnHoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.gunaPriceButton.OnHoverImage = null;
            this.gunaPriceButton.OnPressedColor = System.Drawing.Color.Black;
            this.gunaPriceButton.Radius = 5;
            this.gunaPriceButton.Size = new System.Drawing.Size(115, 22);
            this.gunaPriceButton.TabIndex = 5;
            this.gunaPriceButton.Tag = "Price";
            this.gunaPriceButton.Text = "0";
            this.gunaPriceButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.gunaPriceButton.MouseEnter += new System.EventHandler(this.mainPanel_MouseEnter);
            this.gunaPriceButton.MouseLeave += new System.EventHandler(this.mainPanel_MouseLeave);
            // 
            // picItem
            // 
            this.picItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picItem.Dock = System.Windows.Forms.DockStyle.Top;
            this.picItem.Image = global::OneClickPOS.Properties.Resources.burger;
            this.picItem.Location = new System.Drawing.Point(0, 0);
            this.picItem.Name = "picItem";
            this.picItem.Size = new System.Drawing.Size(115, 52);
            this.picItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picItem.TabIndex = 3;
            this.picItem.TabStop = false;
            this.picItem.Visible = false;
            // 
            // CustomSaleBillPanel
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.mainPanel);
            this.Name = "CustomSaleBillPanel";
            this.Size = new System.Drawing.Size(115, 95);
            this.mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picItem)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI.WinForms.GunaElipsePanel mainPanel;
        private Guna.UI.WinForms.GunaButton gunaPriceButton;
        private System.Windows.Forms.PictureBox picItem;
        private Guna.UI.WinForms.GunaButton gunaTitleButton;
    }
}
