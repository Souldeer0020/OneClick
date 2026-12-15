namespace OneClickPOS
{
    partial class FrmNotesNumbers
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmNotesNumbers));
            this.numNormal = new System.Windows.Forms.NumericUpDown();
            this.gunaLabel1 = new Guna.UI.WinForms.GunaLabel();
            this.gunaButton3 = new Guna.UI.WinForms.GunaButton();
            this.calculatorNumbers1 = new OneClickPOS.CustomControls.CalculatorNumbers();
            ((System.ComponentModel.ISupportInitialize)(this.numNormal)).BeginInit();
            this.SuspendLayout();
            // 
            // numNormal
            // 
            resources.ApplyResources(this.numNormal, "numNormal");
            this.numNormal.BackColor = System.Drawing.Color.White;
            this.numNormal.Name = "numNormal";
            this.numNormal.ValueChanged += new System.EventHandler(this.numNormal_ValueChanged);
            this.numNormal.Click += new System.EventHandler(this.numNormal_Click);
            this.numNormal.KeyDown += new System.Windows.Forms.KeyEventHandler(this.numNormal_KeyDown);
            // 
            // gunaLabel1
            // 
            resources.ApplyResources(this.gunaLabel1, "gunaLabel1");
            this.gunaLabel1.Name = "gunaLabel1";
            // 
            // gunaButton3
            // 
            resources.ApplyResources(this.gunaButton3, "gunaButton3");
            this.gunaButton3.AnimationHoverSpeed = 0.07F;
            this.gunaButton3.AnimationSpeed = 0.03F;
            this.gunaButton3.BackColor = System.Drawing.Color.Transparent;
            this.gunaButton3.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.gunaButton3.BorderColor = System.Drawing.Color.Black;
            this.gunaButton3.BorderSize = 1;
            this.gunaButton3.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaButton3.FocusedColor = System.Drawing.Color.Empty;
            this.gunaButton3.ForeColor = System.Drawing.SystemColors.Window;
            this.gunaButton3.Image = null;
            this.gunaButton3.ImageSize = new System.Drawing.Size(20, 20);
            this.gunaButton3.Name = "gunaButton3";
            this.gunaButton3.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.gunaButton3.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaButton3.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaButton3.OnHoverImage = null;
            this.gunaButton3.OnPressedColor = System.Drawing.Color.Black;
            this.gunaButton3.Radius = 5;
            this.gunaButton3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.gunaButton3.Click += new System.EventHandler(this.gunaButton3_Click);
            // 
            // calculatorNumbers1
            // 
            resources.ApplyResources(this.calculatorNumbers1, "calculatorNumbers1");
            this.calculatorNumbers1.BackColor = System.Drawing.Color.Transparent;
            this.calculatorNumbers1.BackgroundColor = System.Drawing.Color.Empty;
            this.calculatorNumbers1.HaveDecimalNumbers = true;
            this.calculatorNumbers1.Name = "calculatorNumbers1";
            this.calculatorNumbers1.Load += new System.EventHandler(this.calculatorNumbers1_Load);
            // 
            // FrmNotesNumbers
            // 
            resources.ApplyResources(this, "$this");
            this.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.Appearance.FontSizeDelta = ((int)(resources.GetObject("FrmNotesNumbers.Appearance.FontSizeDelta")));
            this.Appearance.FontStyleDelta = ((System.Drawing.FontStyle)(resources.GetObject("FrmNotesNumbers.Appearance.FontStyleDelta")));
            this.Appearance.GradientMode = ((System.Drawing.Drawing2D.LinearGradientMode)(resources.GetObject("FrmNotesNumbers.Appearance.GradientMode")));
            this.Appearance.Image = ((System.Drawing.Image)(resources.GetObject("FrmNotesNumbers.Appearance.Image")));
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.calculatorNumbers1);
            this.Controls.Add(this.gunaButton3);
            this.Controls.Add(this.gunaLabel1);
            this.Controls.Add(this.numNormal);
            this.MaximizeBox = false;
            this.Name = "FrmNotesNumbers";
            this.Load += new System.EventHandler(this.FrmChooseSpicyNormal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numNormal)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.NumericUpDown numNormal;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
        private Guna.UI.WinForms.GunaButton gunaButton3;
        private CustomControls.CalculatorNumbers calculatorNumbers1;
    }
}