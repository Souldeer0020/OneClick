namespace OneClickPOS.FrmReports
{
    partial class frmEmpPrizesPunishments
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEmpPrizesPunishments));
            this.chTo = new System.Windows.Forms.CheckBox();
            this.chfrom = new System.Windows.Forms.CheckBox();
            this.numericUpDownto = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownfrom = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbLang = new System.Windows.Forms.ComboBox();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.chFromDate = new System.Windows.Forms.CheckBox();
            this.chToDate = new System.Windows.Forms.CheckBox();
            this.cmbEmployees = new System.Windows.Forms.ComboBox();
            this.chNameEmployees = new System.Windows.Forms.CheckBox();
            this.chCahser = new System.Windows.Forms.CheckBox();
            this.cmpCasher = new System.Windows.Forms.ComboBox();
            this.btnPrint = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownfrom)).BeginInit();
            this.SuspendLayout();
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
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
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
            // dateTimePickerFrom
            // 
            resources.ApplyResources(this.dateTimePickerFrom, "dateTimePickerFrom");
            this.dateTimePickerFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
            // 
            // dateTimePickerTo
            // 
            resources.ApplyResources(this.dateTimePickerTo, "dateTimePickerTo");
            this.dateTimePickerTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            // 
            // chFromDate
            // 
            resources.ApplyResources(this.chFromDate, "chFromDate");
            this.chFromDate.Name = "chFromDate";
            this.chFromDate.UseVisualStyleBackColor = true;
            // 
            // chToDate
            // 
            resources.ApplyResources(this.chToDate, "chToDate");
            this.chToDate.Name = "chToDate";
            this.chToDate.UseVisualStyleBackColor = true;
            // 
            // cmbEmployees
            // 
            resources.ApplyResources(this.cmbEmployees, "cmbEmployees");
            this.cmbEmployees.FormattingEnabled = true;
            this.cmbEmployees.Name = "cmbEmployees";
            // 
            // chNameEmployees
            // 
            resources.ApplyResources(this.chNameEmployees, "chNameEmployees");
            this.chNameEmployees.Name = "chNameEmployees";
            this.chNameEmployees.UseVisualStyleBackColor = true;
            // 
            // chCahser
            // 
            resources.ApplyResources(this.chCahser, "chCahser");
            this.chCahser.Name = "chCahser";
            this.chCahser.UseVisualStyleBackColor = true;
            // 
            // cmpCasher
            // 
            resources.ApplyResources(this.cmpCasher, "cmpCasher");
            this.cmpCasher.FormattingEnabled = true;
            this.cmpCasher.Items.AddRange(new object[] {
            resources.GetString("cmpCasher.Items"),
            resources.GetString("cmpCasher.Items1"),
            resources.GetString("cmpCasher.Items2")});
            this.cmpCasher.Name = "cmpCasher";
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
            // frmEmpPrizesPunishments
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.chCahser);
            this.Controls.Add(this.cmpCasher);
            this.Controls.Add(this.cmbEmployees);
            this.Controls.Add(this.chNameEmployees);
            this.Controls.Add(this.chToDate);
            this.Controls.Add(this.chFromDate);
            this.Controls.Add(this.dateTimePickerTo);
            this.Controls.Add(this.dateTimePickerFrom);
            this.Controls.Add(this.chTo);
            this.Controls.Add(this.chfrom);
            this.Controls.Add(this.numericUpDownto);
            this.Controls.Add(this.numericUpDownfrom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbLang);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmEmpPrizesPunishments";
            this.Load += new System.EventHandler(this.frmEmpPrizesPunishments_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownfrom)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.CheckBox chTo;
        private System.Windows.Forms.CheckBox chfrom;
        private System.Windows.Forms.NumericUpDown numericUpDownto;
        private System.Windows.Forms.NumericUpDown numericUpDownfrom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbLang;
        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.CheckBox chFromDate;
        private System.Windows.Forms.CheckBox chToDate;
        private System.Windows.Forms.ComboBox cmbEmployees;
        private System.Windows.Forms.CheckBox chNameEmployees;
        private System.Windows.Forms.CheckBox chCahser;
        private System.Windows.Forms.ComboBox cmpCasher;
        private System.Windows.Forms.Button btnPrint;
    }
}