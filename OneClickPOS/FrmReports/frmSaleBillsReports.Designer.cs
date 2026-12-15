namespace OneClickPOS.FrmReports
{
    partial class frmSaleBillsReports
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSaleBillsReports));
            this.chTypes = new System.Windows.Forms.CheckBox();
            this.chNameClient = new System.Windows.Forms.CheckBox();
            this.cmpTypes = new System.Windows.Forms.ComboBox();
            this.chToDate = new System.Windows.Forms.CheckBox();
            this.chFromDate = new System.Windows.Forms.CheckBox();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.chTo = new System.Windows.Forms.CheckBox();
            this.chfrom = new System.Windows.Forms.CheckBox();
            this.numericUpDownto = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownfrom = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbLang = new System.Windows.Forms.ComboBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.dgvSessions = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chSession = new System.Windows.Forms.CheckBox();
            this.cmbDelivers = new System.Windows.Forms.ComboBox();
            this.CBDeliverName = new System.Windows.Forms.CheckBox();
            this.cmbpaymenttype = new System.Windows.Forms.ComboBox();
            this.cbpaymenttype = new System.Windows.Forms.CheckBox();
            this.cbBillType = new System.Windows.Forms.CheckBox();
            this.cmbBillType = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownfrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).BeginInit();
            this.SuspendLayout();
            // 
            // chTypes
            // 
            resources.ApplyResources(this.chTypes, "chTypes");
            this.chTypes.Name = "chTypes";
            this.chTypes.UseVisualStyleBackColor = true;
            // 
            // chNameClient
            // 
            resources.ApplyResources(this.chNameClient, "chNameClient");
            this.chNameClient.Name = "chNameClient";
            this.chNameClient.UseVisualStyleBackColor = true;
            // 
            // cmpTypes
            // 
            resources.ApplyResources(this.cmpTypes, "cmpTypes");
            this.cmpTypes.FormattingEnabled = true;
            this.cmpTypes.Items.AddRange(new object[] {
            resources.GetString("cmpTypes.Items"),
            resources.GetString("cmpTypes.Items1"),
            resources.GetString("cmpTypes.Items2")});
            this.cmpTypes.Name = "cmpTypes";
            // 
            // chToDate
            // 
            resources.ApplyResources(this.chToDate, "chToDate");
            this.chToDate.Name = "chToDate";
            this.chToDate.UseVisualStyleBackColor = true;
            // 
            // chFromDate
            // 
            resources.ApplyResources(this.chFromDate, "chFromDate");
            this.chFromDate.Name = "chFromDate";
            this.chFromDate.UseVisualStyleBackColor = true;
            // 
            // dateTimePickerTo
            // 
            resources.ApplyResources(this.dateTimePickerTo, "dateTimePickerTo");
            this.dateTimePickerTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            // 
            // dateTimePickerFrom
            // 
            resources.ApplyResources(this.dateTimePickerFrom, "dateTimePickerFrom");
            this.dateTimePickerFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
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
            // btnPrint
            // 
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.Image = global::OneClickPOS.Properties.Resources.Icon_Print;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // cmbClient
            // 
            resources.ApplyResources(this.cmbClient, "cmbClient");
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Name = "cmbClient";
            // 
            // dgvSessions
            // 
            resources.ApplyResources(this.dgvSessions, "dgvSessions");
            this.dgvSessions.AllowUserToAddRows = false;
            this.dgvSessions.AllowUserToDeleteRows = false;
            this.dgvSessions.BackgroundColor = System.Drawing.Color.White;
            this.dgvSessions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSessions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSessions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id});
            this.dgvSessions.Name = "dgvSessions";
            this.dgvSessions.ReadOnly = true;
            this.dgvSessions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            resources.ApplyResources(this.Id, "Id");
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            // 
            // chSession
            // 
            resources.ApplyResources(this.chSession, "chSession");
            this.chSession.Name = "chSession";
            this.chSession.UseVisualStyleBackColor = true;
            // 
            // cmbDelivers
            // 
            resources.ApplyResources(this.cmbDelivers, "cmbDelivers");
            this.cmbDelivers.FormattingEnabled = true;
            this.cmbDelivers.Name = "cmbDelivers";
            // 
            // CBDeliverName
            // 
            resources.ApplyResources(this.CBDeliverName, "CBDeliverName");
            this.CBDeliverName.Name = "CBDeliverName";
            this.CBDeliverName.UseVisualStyleBackColor = true;
            // 
            // cmbpaymenttype
            // 
            resources.ApplyResources(this.cmbpaymenttype, "cmbpaymenttype");
            this.cmbpaymenttype.FormattingEnabled = true;
            this.cmbpaymenttype.Items.AddRange(new object[] {
            resources.GetString("cmbpaymenttype.Items"),
            resources.GetString("cmbpaymenttype.Items1")});
            this.cmbpaymenttype.Name = "cmbpaymenttype";
            // 
            // cbpaymenttype
            // 
            resources.ApplyResources(this.cbpaymenttype, "cbpaymenttype");
            this.cbpaymenttype.Name = "cbpaymenttype";
            this.cbpaymenttype.UseVisualStyleBackColor = true;
            // 
            // cbBillType
            // 
            resources.ApplyResources(this.cbBillType, "cbBillType");
            this.cbBillType.Name = "cbBillType";
            this.cbBillType.UseVisualStyleBackColor = true;
            // 
            // cmbBillType
            // 
            resources.ApplyResources(this.cmbBillType, "cmbBillType");
            this.cmbBillType.FormattingEnabled = true;
            this.cmbBillType.Items.AddRange(new object[] {
            resources.GetString("cmbBillType.Items"),
            resources.GetString("cmbBillType.Items1")});
            this.cmbBillType.Name = "cmbBillType";
            // 
            // frmSaleBillsReports
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.cbBillType);
            this.Controls.Add(this.cmbBillType);
            this.Controls.Add(this.cmbDelivers);
            this.Controls.Add(this.CBDeliverName);
            this.Controls.Add(this.chSession);
            this.Controls.Add(this.dgvSessions);
            this.Controls.Add(this.cmbClient);
            this.Controls.Add(this.cbpaymenttype);
            this.Controls.Add(this.chTypes);
            this.Controls.Add(this.cmbpaymenttype);
            this.Controls.Add(this.chNameClient);
            this.Controls.Add(this.cmpTypes);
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
            this.Controls.Add(this.btnPrint);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmSaleBillsReports";
            this.Load += new System.EventHandler(this.frmSaleBillsReports_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownfrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chTypes;
        private System.Windows.Forms.CheckBox chNameClient;
        private System.Windows.Forms.ComboBox cmpTypes;
        private System.Windows.Forms.CheckBox chToDate;
        private System.Windows.Forms.CheckBox chFromDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.CheckBox chTo;
        private System.Windows.Forms.CheckBox chfrom;
        private System.Windows.Forms.NumericUpDown numericUpDownto;
        private System.Windows.Forms.NumericUpDown numericUpDownfrom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbLang;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.DataGridView dgvSessions;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.CheckBox chSession;
        private System.Windows.Forms.ComboBox cmbDelivers;
        private System.Windows.Forms.CheckBox CBDeliverName;
        private System.Windows.Forms.ComboBox cmbpaymenttype;
        private System.Windows.Forms.CheckBox cbpaymenttype;
        private System.Windows.Forms.CheckBox cbBillType;
        private System.Windows.Forms.ComboBox cmbBillType;
    }
}