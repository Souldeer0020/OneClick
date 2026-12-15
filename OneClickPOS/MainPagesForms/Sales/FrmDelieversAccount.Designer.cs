using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    partial class FrmDelieversAccount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDelieversAccount));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblState = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.CBBranch = new System.Windows.Forms.CheckBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.chDeliveryTakeCost = new System.Windows.Forms.CheckBox();
            this.btnUndoAllCollections = new System.Windows.Forms.Button();
            this.btnCollectAll = new System.Windows.Forms.Button();
            this.btnCollectSelected = new System.Windows.Forms.Button();
            this.txtUnCollected = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCollected = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.txtRowCount = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnPrint = new System.Windows.Forms.Button();
            this.rdbSelectSession = new System.Windows.Forms.RadioButton();
            this.cmbSessions = new System.Windows.Forms.ComboBox();
            this.rdbCurrentSession = new System.Windows.Forms.RadioButton();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.chToDate = new System.Windows.Forms.CheckBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.chFromDate = new System.Windows.Forms.CheckBox();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.btnShowReport2 = new System.Windows.Forms.Button();
            this.txtDeliveryTotals = new System.Windows.Forms.TextBox();
            this.txttotalwithoutdelivery = new System.Windows.Forms.TextBox();
            this.txtBillTotals = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Total = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.cbDeliveryman = new System.Windows.Forms.CheckBox();
            this.cmbDeliver = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbFaceBook = new System.Windows.Forms.LinkLabel();
            this.lbTwitter = new System.Windows.Forms.LinkLabel();
            this.lbInstagram = new System.Windows.Forms.LinkLabel();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBillTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClientName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClientAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChargingCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BillWithoutDelivery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FinalValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CashPaid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VisaPaid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DeliveryCostTaken = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblState
            // 
            resources.ApplyResources(this.lblState, "lblState");
            this.lblState.ForeColor = System.Drawing.Color.Black;
            this.lblState.Name = "lblState";
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.cmbBranch);
            this.panel1.Controls.Add(this.CBBranch);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.lblState);
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Name = "panel1";
            // 
            // cmbBranch
            // 
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Items.AddRange(new object[] {
            resources.GetString("cmbBranch.Items"),
            resources.GetString("cmbBranch.Items1")});
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.SelectedIndexChanged += new System.EventHandler(this.cmbBranch_SelectedIndexChanged);
            // 
            // CBBranch
            // 
            resources.ApplyResources(this.CBBranch, "CBBranch");
            this.CBBranch.Checked = true;
            this.CBBranch.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CBBranch.Name = "CBBranch";
            this.CBBranch.UseVisualStyleBackColor = true;
            this.CBBranch.CheckedChanged += new System.EventHandler(this.CBBranch_CheckedChanged);
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.BackgroundImage = global::OneClickPOS.Properties.Resources.loooooogo;
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.chDeliveryTakeCost);
            this.panel2.Controls.Add(this.btnUndoAllCollections);
            this.panel2.Controls.Add(this.btnCollectAll);
            this.panel2.Controls.Add(this.btnCollectSelected);
            this.panel2.Controls.Add(this.txtUnCollected);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.txtCollected);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.dgvDetails);
            this.panel2.Controls.Add(this.txtRowCount);
            this.panel2.Controls.Add(this.tabControl1);
            this.panel2.Controls.Add(this.txtDeliveryTotals);
            this.panel2.Controls.Add(this.txttotalwithoutdelivery);
            this.panel2.Controls.Add(this.txtBillTotals);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.Total);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Name = "panel2";
            // 
            // chDeliveryTakeCost
            // 
            resources.ApplyResources(this.chDeliveryTakeCost, "chDeliveryTakeCost");
            this.chDeliveryTakeCost.ForeColor = System.Drawing.Color.Red;
            this.chDeliveryTakeCost.Name = "chDeliveryTakeCost";
            this.chDeliveryTakeCost.UseVisualStyleBackColor = true;
            // 
            // btnUndoAllCollections
            // 
            resources.ApplyResources(this.btnUndoAllCollections, "btnUndoAllCollections");
            this.btnUndoAllCollections.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnUndoAllCollections.ForeColor = System.Drawing.Color.Black;
            this.btnUndoAllCollections.Name = "btnUndoAllCollections";
            this.btnUndoAllCollections.UseVisualStyleBackColor = false;
            this.btnUndoAllCollections.Click += new System.EventHandler(this.btnUndoAllCollections_Click);
            // 
            // btnCollectAll
            // 
            resources.ApplyResources(this.btnCollectAll, "btnCollectAll");
            this.btnCollectAll.BackColor = System.Drawing.Color.SlateGray;
            this.btnCollectAll.ForeColor = System.Drawing.Color.White;
            this.btnCollectAll.Name = "btnCollectAll";
            this.btnCollectAll.UseVisualStyleBackColor = false;
            this.btnCollectAll.Click += new System.EventHandler(this.btnCollectAll_Click);
            // 
            // btnCollectSelected
            // 
            resources.ApplyResources(this.btnCollectSelected, "btnCollectSelected");
            this.btnCollectSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnCollectSelected.ForeColor = System.Drawing.Color.Black;
            this.btnCollectSelected.Name = "btnCollectSelected";
            this.btnCollectSelected.UseVisualStyleBackColor = false;
            this.btnCollectSelected.Click += new System.EventHandler(this.btnCollectSelected_Click);
            // 
            // txtUnCollected
            // 
            resources.ApplyResources(this.txtUnCollected, "txtUnCollected");
            this.txtUnCollected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtUnCollected.Name = "txtUnCollected";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label4.Name = "label4";
            // 
            // txtCollected
            // 
            resources.ApplyResources(this.txtCollected, "txtCollected");
            this.txtCollected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtCollected.Name = "txtCollected";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label2.Name = "label2";
            // 
            // dgvDetails
            // 
            resources.ApplyResources(this.dgvDetails, "dgvDetails");
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgvDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.colCount,
            this.colDate,
            this.colBillTime,
            this.colClientName,
            this.colDeliveryName,
            this.colClientAddress,
            this.ChargingCost,
            this.BillWithoutDelivery,
            this.FinalValue,
            this.CashPaid,
            this.VisaPaid,
            this.Status,
            this.DeliveryCostTaken});
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.ReadOnly = true;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgvDetails.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvDetails.RowTemplate.Height = 27;
            // 
            // txtRowCount
            // 
            resources.ApplyResources(this.txtRowCount, "txtRowCount");
            this.txtRowCount.Name = "txtRowCount";
            // 
            // tabControl1
            // 
            resources.ApplyResources(this.tabControl1, "tabControl1");
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage1
            // 
            resources.ApplyResources(this.tabPage1, "tabPage1");
            this.tabPage1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.tabPage1.Controls.Add(this.btnPrint);
            this.tabPage1.Controls.Add(this.rdbSelectSession);
            this.tabPage1.Controls.Add(this.cmbSessions);
            this.tabPage1.Controls.Add(this.rdbCurrentSession);
            this.tabPage1.Name = "tabPage1";
            // 
            // btnPrint
            // 
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnPrint.Image = global::OneClickPOS.Properties.Resources.small_print;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // rdbSelectSession
            // 
            resources.ApplyResources(this.rdbSelectSession, "rdbSelectSession");
            this.rdbSelectSession.Name = "rdbSelectSession";
            this.rdbSelectSession.UseVisualStyleBackColor = true;
            this.rdbSelectSession.CheckedChanged += new System.EventHandler(this.rdbCurrentSession_CheckedChanged);
            // 
            // cmbSessions
            // 
            resources.ApplyResources(this.cmbSessions, "cmbSessions");
            this.cmbSessions.FormattingEnabled = true;
            this.cmbSessions.Name = "cmbSessions";
            this.cmbSessions.SelectedIndexChanged += new System.EventHandler(this.cmbSessions_SelectedIndexChanged);
            // 
            // rdbCurrentSession
            // 
            resources.ApplyResources(this.rdbCurrentSession, "rdbCurrentSession");
            this.rdbCurrentSession.Checked = true;
            this.rdbCurrentSession.Name = "rdbCurrentSession";
            this.rdbCurrentSession.TabStop = true;
            this.rdbCurrentSession.UseVisualStyleBackColor = true;
            this.rdbCurrentSession.CheckedChanged += new System.EventHandler(this.rdbCurrentSession_CheckedChanged);
            // 
            // tabPage2
            // 
            resources.ApplyResources(this.tabPage2, "tabPage2");
            this.tabPage2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.tabPage2.Controls.Add(this.chToDate);
            this.tabPage2.Controls.Add(this.dtpTo);
            this.tabPage2.Controls.Add(this.chFromDate);
            this.tabPage2.Controls.Add(this.dtpFrom);
            this.tabPage2.Controls.Add(this.btnShowReport2);
            this.tabPage2.Name = "tabPage2";
            // 
            // chToDate
            // 
            resources.ApplyResources(this.chToDate, "chToDate");
            this.chToDate.BackColor = System.Drawing.Color.Transparent;
            this.chToDate.Name = "chToDate";
            this.chToDate.UseVisualStyleBackColor = false;
            // 
            // dtpTo
            // 
            resources.ApplyResources(this.dtpTo, "dtpTo");
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Name = "dtpTo";
            // 
            // chFromDate
            // 
            resources.ApplyResources(this.chFromDate, "chFromDate");
            this.chFromDate.BackColor = System.Drawing.Color.Transparent;
            this.chFromDate.Name = "chFromDate";
            this.chFromDate.UseVisualStyleBackColor = false;
            // 
            // dtpFrom
            // 
            resources.ApplyResources(this.dtpFrom, "dtpFrom");
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Name = "dtpFrom";
            // 
            // btnShowReport2
            // 
            resources.ApplyResources(this.btnShowReport2, "btnShowReport2");
            this.btnShowReport2.BackColor = System.Drawing.Color.White;
            this.btnShowReport2.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnShowReport2.Image = global::OneClickPOS.Properties.Resources.small_print;
            this.btnShowReport2.Name = "btnShowReport2";
            this.btnShowReport2.UseVisualStyleBackColor = false;
            this.btnShowReport2.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // txtDeliveryTotals
            // 
            resources.ApplyResources(this.txtDeliveryTotals, "txtDeliveryTotals");
            this.txtDeliveryTotals.BackColor = System.Drawing.Color.Yellow;
            this.txtDeliveryTotals.Name = "txtDeliveryTotals";
            // 
            // txttotalwithoutdelivery
            // 
            resources.ApplyResources(this.txttotalwithoutdelivery, "txttotalwithoutdelivery");
            this.txttotalwithoutdelivery.BackColor = System.Drawing.Color.Lime;
            this.txttotalwithoutdelivery.Name = "txttotalwithoutdelivery";
            // 
            // txtBillTotals
            // 
            resources.ApplyResources(this.txtBillTotals, "txtBillTotals");
            this.txtBillTotals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtBillTotals.Name = "txtBillTotals";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label5.Name = "label5";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label3.Name = "label3";
            // 
            // Total
            // 
            resources.ApplyResources(this.Total, "Total");
            this.Total.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Total.Name = "Total";
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.btnSearch);
            this.panel3.Controls.Add(this.cbDeliveryman);
            this.panel3.Controls.Add(this.cmbDeliver);
            this.panel3.Name = "panel3";
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.BackColor = System.Drawing.Color.White;
            this.btnSearch.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnSearch.Image = global::OneClickPOS.Properties.Resources.Icon_Search;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // cbDeliveryman
            // 
            resources.ApplyResources(this.cbDeliveryman, "cbDeliveryman");
            this.cbDeliveryman.Name = "cbDeliveryman";
            this.cbDeliveryman.UseVisualStyleBackColor = true;
            // 
            // cmbDeliver
            // 
            resources.ApplyResources(this.cmbDeliver, "cmbDeliver");
            this.cmbDeliver.FormattingEnabled = true;
            this.cmbDeliver.Name = "cmbDeliver";
            this.cmbDeliver.SelectedIndexChanged += new System.EventHandler(this.cmbDeliver_SelectedIndexChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // lbFaceBook
            // 
            resources.ApplyResources(this.lbFaceBook, "lbFaceBook");
            this.lbFaceBook.Image = global::OneClickPOS.Properties.Resources.facebook;
            this.lbFaceBook.Name = "lbFaceBook";
            // 
            // lbTwitter
            // 
            resources.ApplyResources(this.lbTwitter, "lbTwitter");
            this.lbTwitter.Image = global::OneClickPOS.Properties.Resources.twitter;
            this.lbTwitter.Name = "lbTwitter";
            // 
            // lbInstagram
            // 
            resources.ApplyResources(this.lbInstagram, "lbInstagram");
            this.lbInstagram.Image = global::OneClickPOS.Properties.Resources.instagram;
            this.lbInstagram.Name = "lbInstagram";
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            resources.ApplyResources(this.Id, "Id");
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            // 
            // colCount
            // 
            this.colCount.DataPropertyName = "Count";
            resources.ApplyResources(this.colCount, "colCount");
            this.colCount.Name = "colCount";
            this.colCount.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.DataPropertyName = "Date";
            resources.ApplyResources(this.colDate, "colDate");
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colBillTime
            // 
            this.colBillTime.DataPropertyName = "BillTime";
            resources.ApplyResources(this.colBillTime, "colBillTime");
            this.colBillTime.Name = "colBillTime";
            this.colBillTime.ReadOnly = true;
            // 
            // colClientName
            // 
            this.colClientName.DataPropertyName = "ClientName";
            resources.ApplyResources(this.colClientName, "colClientName");
            this.colClientName.Name = "colClientName";
            this.colClientName.ReadOnly = true;
            // 
            // colDeliveryName
            // 
            this.colDeliveryName.DataPropertyName = "DeliveryName";
            resources.ApplyResources(this.colDeliveryName, "colDeliveryName");
            this.colDeliveryName.Name = "colDeliveryName";
            this.colDeliveryName.ReadOnly = true;
            // 
            // colClientAddress
            // 
            this.colClientAddress.DataPropertyName = "ClientAddress";
            resources.ApplyResources(this.colClientAddress, "colClientAddress");
            this.colClientAddress.Name = "colClientAddress";
            this.colClientAddress.ReadOnly = true;
            // 
            // ChargingCost
            // 
            this.ChargingCost.DataPropertyName = "ChargingCost";
            resources.ApplyResources(this.ChargingCost, "ChargingCost");
            this.ChargingCost.Name = "ChargingCost";
            this.ChargingCost.ReadOnly = true;
            // 
            // BillWithoutDelivery
            // 
            this.BillWithoutDelivery.DataPropertyName = "BillWithoutDelivery";
            resources.ApplyResources(this.BillWithoutDelivery, "BillWithoutDelivery");
            this.BillWithoutDelivery.Name = "BillWithoutDelivery";
            this.BillWithoutDelivery.ReadOnly = true;
            // 
            // FinalValue
            // 
            this.FinalValue.DataPropertyName = "FinalValue";
            resources.ApplyResources(this.FinalValue, "FinalValue");
            this.FinalValue.Name = "FinalValue";
            this.FinalValue.ReadOnly = true;
            // 
            // CashPaid
            // 
            this.CashPaid.DataPropertyName = "CashPaid";
            resources.ApplyResources(this.CashPaid, "CashPaid");
            this.CashPaid.Name = "CashPaid";
            this.CashPaid.ReadOnly = true;
            // 
            // VisaPaid
            // 
            this.VisaPaid.DataPropertyName = "VisaPaid";
            resources.ApplyResources(this.VisaPaid, "VisaPaid");
            this.VisaPaid.Name = "VisaPaid";
            this.VisaPaid.ReadOnly = true;
            // 
            // Status
            // 
            this.Status.DataPropertyName = "Status";
            resources.ApplyResources(this.Status, "Status");
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            // 
            // DeliveryCostTaken
            // 
            this.DeliveryCostTaken.DataPropertyName = "DeliveryCostTaken";
            resources.ApplyResources(this.DeliveryCostTaken, "DeliveryCostTaken");
            this.DeliveryCostTaken.Name = "DeliveryCostTaken";
            this.DeliveryCostTaken.ReadOnly = true;
            this.DeliveryCostTaken.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.DeliveryCostTaken.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // FrmDelieversAccount
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lbFaceBook);
            this.Controls.Add(this.lbTwitter);
            this.Controls.Add(this.lbInstagram);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "FrmDelieversAccount";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmDelieversAccount_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private Label lblState;
        private Panel panel1;
        private Panel panel2;
        private DataGridView dgvDetails;
        private Label label1;
        private ComboBox cmbSessions;
        private DateTimePicker dtpTo;
        private DateTimePicker dtpFrom;
        private Label Total;
        private CheckBox chToDate;
        private CheckBox chFromDate;
        private TextBox txtRowCount;
        private TextBox txtDeliveryTotals;
        private TextBox txtBillTotals;
        private Label label3;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private RadioButton rdbSelectSession;
        private RadioButton rdbCurrentSession;
        private TabPage tabPage2;
        private Button btnPrint;
        private PictureBox pictureBox1;
        private TextBox txtUnCollected;
        private Label label4;
        private TextBox txtCollected;
        private Label label2;
        private Button btnUndoAllCollections;
        private Button btnCollectAll;
        private Button btnCollectSelected;
        private CheckBox chDeliveryTakeCost;
        private LinkLabel lbFaceBook;
        private LinkLabel lbTwitter;
        private LinkLabel lbInstagram;
        private Button btnShowReport2;
        private Panel panel3;
        private ComboBox cmbDeliver;
        private TextBox txttotalwithoutdelivery;
        private Label label5;
        private CheckBox cbDeliveryman;
        private Button btnSearch;
        private ComboBox cmbBranch;
        private CheckBox CBBranch;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn colCount;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colBillTime;
        private DataGridViewTextBoxColumn colClientName;
        private DataGridViewTextBoxColumn colDeliveryName;
        private DataGridViewTextBoxColumn colClientAddress;
        private DataGridViewTextBoxColumn ChargingCost;
        private DataGridViewTextBoxColumn BillWithoutDelivery;
        private DataGridViewTextBoxColumn FinalValue;
        private DataGridViewTextBoxColumn CashPaid;
        private DataGridViewTextBoxColumn VisaPaid;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewCheckBoxColumn DeliveryCostTaken;
    }
}