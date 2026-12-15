namespace OneClickPOS.FrmReports
{
    partial class frmCategoriesREPORT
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCategoriesREPORT));
            this.cmbLang = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDownfrom = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownto = new System.Windows.Forms.NumericUpDown();
            this.btnPrint = new System.Windows.Forms.Button();
            this.chTo = new System.Windows.Forms.CheckBox();
            this.chfrom = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownfrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownto)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbLang
            // 
            resources.ApplyResources(this.cmbLang, "cmbLang");
            this.cmbLang.FormattingEnabled = true;
            this.cmbLang.Items.AddRange(new object[] {
            resources.GetString("cmbLang.Items"),
            resources.GetString("cmbLang.Items1")});
            this.cmbLang.Name = "cmbLang";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // numericUpDownfrom
            // 
            resources.ApplyResources(this.numericUpDownfrom, "numericUpDownfrom");
            this.numericUpDownfrom.Name = "numericUpDownfrom";
            this.numericUpDownfrom.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericUpDownto
            // 
            resources.ApplyResources(this.numericUpDownto, "numericUpDownto");
            this.numericUpDownto.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDownto.Name = "numericUpDownto";
            this.numericUpDownto.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // btnPrint
            // 
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.Image = global::OneClickPOS.Properties.Resources.Icon_Print;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // chTo
            // 
            resources.ApplyResources(this.chTo, "chTo");
            this.chTo.Name = "chTo";
            this.chTo.UseVisualStyleBackColor = true;
            // 
            // chfrom
            // 
            resources.ApplyResources(this.chfrom, "chfrom");
            this.chfrom.Name = "chfrom";
            this.chfrom.UseVisualStyleBackColor = true;
            // 
            // frmCategoriesREPORT
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.chTo);
            this.Controls.Add(this.chfrom);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.numericUpDownto);
            this.Controls.Add(this.numericUpDownfrom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbLang);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmCategoriesREPORT";
            this.Load += new System.EventHandler(this.frmCategoriesREPORT_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownfrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cmbLang;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDownfrom;
        private System.Windows.Forms.NumericUpDown numericUpDownto;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.CheckBox chTo;
        private System.Windows.Forms.CheckBox chfrom;
    }
}