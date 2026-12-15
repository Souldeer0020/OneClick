namespace OneClickPOS.CustomControls
{
    partial class CustomCategorySaleBillPanel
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
            this.mainPanel.Controls.Add(this.picItem);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(198, 116);
            this.mainPanel.TabIndex = 0;
            this.mainPanel.Tag = "";
            // 
            // gunaTitleButton
            // 
            this.gunaTitleButton.AnimationHoverSpeed = 0.07F;
            this.gunaTitleButton.AnimationSpeed = 0.03F;
            this.gunaTitleButton.BackColor = System.Drawing.Color.Transparent;
            this.gunaTitleButton.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.gunaTitleButton.BorderColor = System.Drawing.Color.Black;
            this.gunaTitleButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gunaTitleButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaTitleButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gunaTitleButton.FocusedColor = System.Drawing.Color.Empty;
            this.gunaTitleButton.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaTitleButton.ForeColor = System.Drawing.Color.White;
            this.gunaTitleButton.Image = null;
            this.gunaTitleButton.ImageSize = new System.Drawing.Size(20, 20);
            this.gunaTitleButton.Location = new System.Drawing.Point(0, 55);
            this.gunaTitleButton.Name = "gunaTitleButton";
            this.gunaTitleButton.OnHoverBaseColor = System.Drawing.Color.Red;
            this.gunaTitleButton.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaTitleButton.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaTitleButton.OnHoverImage = null;
            this.gunaTitleButton.OnPressedColor = System.Drawing.Color.Black;
            this.gunaTitleButton.Radius = 6;
            this.gunaTitleButton.Size = new System.Drawing.Size(198, 61);
            this.gunaTitleButton.TabIndex = 4;
            this.gunaTitleButton.Tag = "";
            this.gunaTitleButton.Text = "بيتزا مرجريتا";
            this.gunaTitleButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // picItem
            // 
            this.picItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picItem.Dock = System.Windows.Forms.DockStyle.Top;
            this.picItem.Image = global::OneClickPOS.Properties.Resources.burger;
            this.picItem.Location = new System.Drawing.Point(0, 0);
            this.picItem.Name = "picItem";
            this.picItem.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.picItem.Size = new System.Drawing.Size(198, 55);
            this.picItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picItem.TabIndex = 3;
            this.picItem.TabStop = false;
            // 
            // CustomCategorySaleBillPanel
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.mainPanel);
            this.Name = "CustomCategorySaleBillPanel";
            this.Size = new System.Drawing.Size(198, 116);
            this.mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picItem)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI.WinForms.GunaElipsePanel mainPanel;
        private System.Windows.Forms.PictureBox picItem;
        private Guna.UI.WinForms.GunaButton gunaTitleButton;
    }
}
