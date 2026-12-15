namespace OneClickPOS.FrmReports
{
    partial class frmTableReservationsReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTableReservationsReport));
            this.chNameClient = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.chToDate = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.chFromDate = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbLang = new System.Windows.Forms.ComboBox();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.chTo = new System.Windows.Forms.CheckBox();
            this.chfrom = new System.Windows.Forms.CheckBox();
            this.numericUpDownto = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownfrom = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnPrint = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownfrom)).BeginInit();
            this.SuspendLayout();
            // 
            // chNameClient
            // 
            resources.ApplyResources(this.chNameClient, "chNameClient");
            this.chNameClient.Name = "chNameClient";
            this.chNameClient.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // chToDate
            // 
            resources.ApplyResources(this.chToDate, "chToDate");
            this.chToDate.Name = "chToDate";
            this.chToDate.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // chFromDate
            // 
            resources.ApplyResources(this.chFromDate, "chFromDate");
            this.chFromDate.Name = "chFromDate";
            this.chFromDate.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // dateTimePickerTo
            // 
            resources.ApplyResources(this.dateTimePickerTo, "dateTimePickerTo");
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            // 
            // dateTimePickerFrom
            // 
            resources.ApplyResources(this.dateTimePickerFrom, "dateTimePickerFrom");
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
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
            this.cmbLang.SelectedIndexChanged += new System.EventHandler(this.cmbLang_SelectedIndexChanged);
            // 
            // cmbClient
            // 
            resources.ApplyResources(this.cmbClient, "cmbClient");
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Name = "cmbClient";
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
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            this.label2.Click += new System.EventHandler(this.label2_Click);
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
            // frmTableReservationsReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.chTo);
            this.Controls.Add(this.chfrom);
            this.Controls.Add(this.numericUpDownto);
            this.Controls.Add(this.numericUpDownfrom);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbClient);
            this.Controls.Add(this.chNameClient);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.chToDate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.chFromDate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dateTimePickerTo);
            this.Controls.Add(this.dateTimePickerFrom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbLang);
            this.Name = "frmTableReservationsReport";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownfrom)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.CheckBox chNameClient;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox chToDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chFromDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbLang;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.CheckBox chTo;
        private System.Windows.Forms.CheckBox chfrom;
        private System.Windows.Forms.NumericUpDown numericUpDownto;
        private System.Windows.Forms.NumericUpDown numericUpDownfrom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnPrint;
    }
}