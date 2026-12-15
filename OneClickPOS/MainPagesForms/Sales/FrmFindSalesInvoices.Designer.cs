using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    partial class FrmFindSalesInvoices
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFindSalesInvoices));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblState = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnBillHistory = new System.Windows.Forms.Button();
            this.cbBranch = new System.Windows.Forms.CheckBox();
            this.btnBillSetting = new System.Windows.Forms.Button();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.pnlFillters = new System.Windows.Forms.Panel();
            this.cmbPayType = new System.Windows.Forms.ComboBox();
            this.cBPayType = new System.Windows.Forms.CheckBox();
            this.cbEMenuBillsOnly = new System.Windows.Forms.CheckBox();
            this.cmbWay = new System.Windows.Forms.ComboBox();
            this.cbWay = new System.Windows.Forms.CheckBox();
            this.cmbBillType = new System.Windows.Forms.ComboBox();
            this.CBBillType = new System.Windows.Forms.CheckBox();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.CBType = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCustomSearch = new System.Windows.Forms.Button();
            this.CBDateTo = new System.Windows.Forms.CheckBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.CBDateFrom = new System.Windows.Forms.CheckBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpStore = new System.Windows.Forms.TabPage();
            this.cmbStores = new System.Windows.Forms.ComboBox();
            this.CBStore = new System.Windows.Forms.CheckBox();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.numNoTo = new System.Windows.Forms.NumericUpDown();
            this.numNoFrom = new System.Windows.Forms.NumericUpDown();
            this.CBNoTo = new System.Windows.Forms.CheckBox();
            this.CBNoFrom = new System.Windows.Forms.CheckBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.cmbSessions = new System.Windows.Forms.ComboBox();
            this.CBSession = new System.Windows.Forms.CheckBox();
            this.cmbCasher = new System.Windows.Forms.ComboBox();
            this.CBCasher = new System.Windows.Forms.CheckBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.btnClientSearch = new System.Windows.Forms.Button();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.CBClient = new System.Windows.Forms.CheckBox();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.cmbDeliver = new System.Windows.Forms.ComboBox();
            this.CBDeliver = new System.Windows.Forms.CheckBox();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.cmbSalaCaptin = new System.Windows.Forms.ComboBox();
            this.CBSalaCaptin = new System.Windows.Forms.CheckBox();
            this.btnBillRefund = new System.Windows.Forms.Button();
            this.btnShowBillForTwoDay = new System.Windows.Forms.Button();
            this.btnFirst = new System.Windows.Forms.Button();
            this.lblLastPage = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCurrentPage = new System.Windows.Forms.Label();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnLastPage = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnEditSaleBill = new System.Windows.Forms.Button();
            this.btnYesterDayDelivery = new System.Windows.Forms.Button();
            this.btnChangeDelivery = new System.Windows.Forms.Button();
            this.btnCurrentSessionBills = new System.Windows.Forms.Button();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnDone = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnShow = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblHideTotal = new System.Windows.Forms.Label();
            this.txtDisVal = new System.Windows.Forms.TextBox();
            this.txtService = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtChargingCost = new System.Windows.Forms.TextBox();
            this.txtVatValue = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSalaCaptinCount = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtDeliveryCount = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTotalPaidCash = new System.Windows.Forms.TextBox();
            this.txtTotalPaidVisa = new System.Windows.Forms.TextBox();
            this.txtTotalFinal = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTakeAwayCount = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel5.SuspendLayout();
            this.pnlFillters.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tpStore.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoFrom)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.panel4.SuspendLayout();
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
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.btnBillHistory);
            this.panel1.Controls.Add(this.cbBranch);
            this.panel1.Controls.Add(this.btnBillSetting);
            this.panel1.Controls.Add(this.cmbBranch);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.lblState);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Name = "panel1";
            // 
            // btnBillHistory
            // 
            resources.ApplyResources(this.btnBillHistory, "btnBillHistory");
            this.btnBillHistory.BackColor = System.Drawing.Color.Transparent;
            this.btnBillHistory.BackgroundImage = global::OneClickPOS.Properties.Resources.Document_Icon;
            this.btnBillHistory.FlatAppearance.BorderSize = 0;
            this.btnBillHistory.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnBillHistory.Name = "btnBillHistory";
            this.btnBillHistory.UseVisualStyleBackColor = false;
            this.btnBillHistory.Click += new System.EventHandler(this.button1_Click);
            // 
            // cbBranch
            // 
            resources.ApplyResources(this.cbBranch, "cbBranch");
            this.cbBranch.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.cbBranch.Name = "cbBranch";
            this.cbBranch.UseVisualStyleBackColor = true;
            this.cbBranch.CheckedChanged += new System.EventHandler(this.cbBranch_CheckedChanged);
            // 
            // btnBillSetting
            // 
            resources.ApplyResources(this.btnBillSetting, "btnBillSetting");
            this.btnBillSetting.BackColor = System.Drawing.Color.White;
            this.btnBillSetting.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnBillSetting.Image = global::OneClickPOS.Properties.Resources.icons8_settings_25px_2;
            this.btnBillSetting.Name = "btnBillSetting";
            this.btnBillSetting.UseVisualStyleBackColor = false;
            this.btnBillSetting.Click += new System.EventHandler(this.btnBillSetting_Click);
            // 
            // cmbBranch
            // 
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.SelectedIndexChanged += new System.EventHandler(this.cmbBranch_SelectedIndexChanged);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::OneClickPOS.Properties.Resources.loooooogo;
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.btnBillRefund);
            this.panel2.Controls.Add(this.btnShowBillForTwoDay);
            this.panel2.Controls.Add(this.btnFirst);
            this.panel2.Controls.Add(this.lblLastPage);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.lblCurrentPage);
            this.panel2.Controls.Add(this.btnPrevious);
            this.panel2.Controls.Add(this.btnLastPage);
            this.panel2.Controls.Add(this.btnNext);
            this.panel2.Controls.Add(this.btnEditSaleBill);
            this.panel2.Controls.Add(this.btnYesterDayDelivery);
            this.panel2.Controls.Add(this.btnChangeDelivery);
            this.panel2.Controls.Add(this.btnCurrentSessionBills);
            this.panel2.Controls.Add(this.btnPrintReport);
            this.panel2.Controls.Add(this.btnPrint);
            this.panel2.Controls.Add(this.btnDone);
            this.panel2.Controls.Add(this.btnDelete);
            this.panel2.Controls.Add(this.btnShow);
            this.panel2.Controls.Add(this.btnSearch);
            this.panel2.Controls.Add(this.txtSearch);
            this.panel2.Controls.Add(this.dgvDetails);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Name = "panel2";
            // 
            // panel5
            // 
            resources.ApplyResources(this.panel5, "panel5");
            this.panel5.Controls.Add(this.pnlFillters);
            this.panel5.Controls.Add(this.tabControl1);
            this.panel5.Name = "panel5";
            // 
            // pnlFillters
            // 
            this.pnlFillters.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.pnlFillters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFillters.Controls.Add(this.cmbPayType);
            this.pnlFillters.Controls.Add(this.cBPayType);
            this.pnlFillters.Controls.Add(this.cbEMenuBillsOnly);
            this.pnlFillters.Controls.Add(this.cmbWay);
            this.pnlFillters.Controls.Add(this.cbWay);
            this.pnlFillters.Controls.Add(this.cmbBillType);
            this.pnlFillters.Controls.Add(this.CBBillType);
            this.pnlFillters.Controls.Add(this.cmbType);
            this.pnlFillters.Controls.Add(this.CBType);
            this.pnlFillters.Controls.Add(this.label2);
            this.pnlFillters.Controls.Add(this.btnCustomSearch);
            this.pnlFillters.Controls.Add(this.CBDateTo);
            this.pnlFillters.Controls.Add(this.dtpTo);
            this.pnlFillters.Controls.Add(this.dtpFrom);
            this.pnlFillters.Controls.Add(this.CBDateFrom);
            resources.ApplyResources(this.pnlFillters, "pnlFillters");
            this.pnlFillters.Name = "pnlFillters";
            // 
            // cmbPayType
            // 
            resources.ApplyResources(this.cmbPayType, "cmbPayType");
            this.cmbPayType.DisplayMember = "type_name";
            this.cmbPayType.FormattingEnabled = true;
            this.cmbPayType.Items.AddRange(new object[] {
            resources.GetString("cmbPayType.Items"),
            resources.GetString("cmbPayType.Items1")});
            this.cmbPayType.Name = "cmbPayType";
            this.cmbPayType.ValueMember = "type_no";
            // 
            // cBPayType
            // 
            resources.ApplyResources(this.cBPayType, "cBPayType");
            this.cBPayType.Name = "cBPayType";
            this.cBPayType.UseVisualStyleBackColor = true;
            // 
            // cbEMenuBillsOnly
            // 
            resources.ApplyResources(this.cbEMenuBillsOnly, "cbEMenuBillsOnly");
            this.cbEMenuBillsOnly.Name = "cbEMenuBillsOnly";
            this.cbEMenuBillsOnly.UseVisualStyleBackColor = true;
            // 
            // cmbWay
            // 
            resources.ApplyResources(this.cmbWay, "cmbWay");
            this.cmbWay.DisplayMember = "type_name";
            this.cmbWay.FormattingEnabled = true;
            this.cmbWay.Items.AddRange(new object[] {
            resources.GetString("cmbWay.Items"),
            resources.GetString("cmbWay.Items1")});
            this.cmbWay.Name = "cmbWay";
            this.cmbWay.ValueMember = "type_no";
            // 
            // cbWay
            // 
            resources.ApplyResources(this.cbWay, "cbWay");
            this.cbWay.Name = "cbWay";
            this.cbWay.UseVisualStyleBackColor = true;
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
            // CBBillType
            // 
            resources.ApplyResources(this.CBBillType, "CBBillType");
            this.CBBillType.Checked = true;
            this.CBBillType.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CBBillType.Name = "CBBillType";
            this.CBBillType.UseVisualStyleBackColor = true;
            // 
            // cmbType
            // 
            resources.ApplyResources(this.cmbType, "cmbType");
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Items.AddRange(new object[] {
            resources.GetString("cmbType.Items"),
            resources.GetString("cmbType.Items1"),
            resources.GetString("cmbType.Items2")});
            this.cmbType.Name = "cmbType";
            // 
            // CBType
            // 
            resources.ApplyResources(this.CBType, "CBType");
            this.CBType.Name = "CBType";
            this.CBType.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Maroon;
            this.label2.Name = "label2";
            // 
            // btnCustomSearch
            // 
            this.btnCustomSearch.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.btnCustomSearch, "btnCustomSearch");
            this.btnCustomSearch.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnCustomSearch.Image = global::OneClickPOS.Properties.Resources.Icon_Search;
            this.btnCustomSearch.Name = "btnCustomSearch";
            this.btnCustomSearch.UseVisualStyleBackColor = false;
            this.btnCustomSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // CBDateTo
            // 
            resources.ApplyResources(this.CBDateTo, "CBDateTo");
            this.CBDateTo.Name = "CBDateTo";
            this.CBDateTo.UseVisualStyleBackColor = true;
            // 
            // dtpTo
            // 
            resources.ApplyResources(this.dtpTo, "dtpTo");
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Name = "dtpTo";
            // 
            // dtpFrom
            // 
            resources.ApplyResources(this.dtpFrom, "dtpFrom");
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Name = "dtpFrom";
            // 
            // CBDateFrom
            // 
            resources.ApplyResources(this.CBDateFrom, "CBDateFrom");
            this.CBDateFrom.Name = "CBDateFrom";
            this.CBDateFrom.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpStore);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage6);
            resources.ApplyResources(this.tabControl1, "tabControl1");
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            // 
            // tpStore
            // 
            this.tpStore.Controls.Add(this.cmbStores);
            this.tpStore.Controls.Add(this.CBStore);
            resources.ApplyResources(this.tpStore, "tpStore");
            this.tpStore.Name = "tpStore";
            this.tpStore.UseVisualStyleBackColor = true;
            // 
            // cmbStores
            // 
            resources.ApplyResources(this.cmbStores, "cmbStores");
            this.cmbStores.FormattingEnabled = true;
            this.cmbStores.Items.AddRange(new object[] {
            resources.GetString("cmbStores.Items"),
            resources.GetString("cmbStores.Items1")});
            this.cmbStores.Name = "cmbStores";
            // 
            // CBStore
            // 
            resources.ApplyResources(this.CBStore, "CBStore");
            this.CBStore.Name = "CBStore";
            this.CBStore.UseVisualStyleBackColor = true;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.numNoTo);
            this.tabPage1.Controls.Add(this.numNoFrom);
            this.tabPage1.Controls.Add(this.CBNoTo);
            this.tabPage1.Controls.Add(this.CBNoFrom);
            resources.ApplyResources(this.tabPage1, "tabPage1");
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // numNoTo
            // 
            resources.ApplyResources(this.numNoTo, "numNoTo");
            this.numNoTo.Maximum = new decimal(new int[] {
            -1486618624,
            232830643,
            0,
            0});
            this.numNoTo.Name = "numNoTo";
            // 
            // numNoFrom
            // 
            resources.ApplyResources(this.numNoFrom, "numNoFrom");
            this.numNoFrom.Maximum = new decimal(new int[] {
            1874919424,
            2328306,
            0,
            0});
            this.numNoFrom.Name = "numNoFrom";
            // 
            // CBNoTo
            // 
            resources.ApplyResources(this.CBNoTo, "CBNoTo");
            this.CBNoTo.Name = "CBNoTo";
            this.CBNoTo.UseVisualStyleBackColor = true;
            // 
            // CBNoFrom
            // 
            resources.ApplyResources(this.CBNoFrom, "CBNoFrom");
            this.CBNoFrom.Name = "CBNoFrom";
            this.CBNoFrom.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.White;
            this.tabPage3.Controls.Add(this.cmbSessions);
            this.tabPage3.Controls.Add(this.CBSession);
            this.tabPage3.Controls.Add(this.cmbCasher);
            this.tabPage3.Controls.Add(this.CBCasher);
            resources.ApplyResources(this.tabPage3, "tabPage3");
            this.tabPage3.Name = "tabPage3";
            // 
            // cmbSessions
            // 
            resources.ApplyResources(this.cmbSessions, "cmbSessions");
            this.cmbSessions.FormattingEnabled = true;
            this.cmbSessions.Name = "cmbSessions";
            // 
            // CBSession
            // 
            resources.ApplyResources(this.CBSession, "CBSession");
            this.CBSession.Name = "CBSession";
            this.CBSession.UseVisualStyleBackColor = true;
            // 
            // cmbCasher
            // 
            resources.ApplyResources(this.cmbCasher, "cmbCasher");
            this.cmbCasher.FormattingEnabled = true;
            this.cmbCasher.Name = "cmbCasher";
            // 
            // CBCasher
            // 
            resources.ApplyResources(this.CBCasher, "CBCasher");
            this.CBCasher.Name = "CBCasher";
            this.CBCasher.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.btnClientSearch);
            this.tabPage4.Controls.Add(this.cmbClient);
            this.tabPage4.Controls.Add(this.CBClient);
            resources.ApplyResources(this.tabPage4, "tabPage4");
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // btnClientSearch
            // 
            resources.ApplyResources(this.btnClientSearch, "btnClientSearch");
            this.btnClientSearch.BackColor = System.Drawing.Color.Transparent;
            this.btnClientSearch.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnClientSearch.FlatAppearance.BorderSize = 0;
            this.btnClientSearch.Image = global::OneClickPOS.Properties.Resources.Icon_Search;
            this.btnClientSearch.Name = "btnClientSearch";
            this.btnClientSearch.UseVisualStyleBackColor = false;
            this.btnClientSearch.Click += new System.EventHandler(this.btnClientSearch_Click);
            // 
            // cmbClient
            // 
            resources.ApplyResources(this.cmbClient, "cmbClient");
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Name = "cmbClient";
            // 
            // CBClient
            // 
            resources.ApplyResources(this.CBClient, "CBClient");
            this.CBClient.Name = "CBClient";
            this.CBClient.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.cmbDeliver);
            this.tabPage5.Controls.Add(this.CBDeliver);
            resources.ApplyResources(this.tabPage5, "tabPage5");
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // cmbDeliver
            // 
            resources.ApplyResources(this.cmbDeliver, "cmbDeliver");
            this.cmbDeliver.FormattingEnabled = true;
            this.cmbDeliver.Name = "cmbDeliver";
            // 
            // CBDeliver
            // 
            resources.ApplyResources(this.CBDeliver, "CBDeliver");
            this.CBDeliver.Name = "CBDeliver";
            this.CBDeliver.UseVisualStyleBackColor = true;
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.cmbSalaCaptin);
            this.tabPage6.Controls.Add(this.CBSalaCaptin);
            resources.ApplyResources(this.tabPage6, "tabPage6");
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // cmbSalaCaptin
            // 
            resources.ApplyResources(this.cmbSalaCaptin, "cmbSalaCaptin");
            this.cmbSalaCaptin.FormattingEnabled = true;
            this.cmbSalaCaptin.Name = "cmbSalaCaptin";
            // 
            // CBSalaCaptin
            // 
            resources.ApplyResources(this.CBSalaCaptin, "CBSalaCaptin");
            this.CBSalaCaptin.Name = "CBSalaCaptin";
            this.CBSalaCaptin.UseVisualStyleBackColor = true;
            // 
            // btnBillRefund
            // 
            resources.ApplyResources(this.btnBillRefund, "btnBillRefund");
            this.btnBillRefund.BackColor = System.Drawing.Color.White;
            this.btnBillRefund.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnBillRefund.Image = global::OneClickPOS.Properties.Resources.refresh;
            this.btnBillRefund.Name = "btnBillRefund";
            this.btnBillRefund.UseVisualStyleBackColor = false;
            this.btnBillRefund.Click += new System.EventHandler(this.btnBillRefund_Click);
            // 
            // btnShowBillForTwoDay
            // 
            resources.ApplyResources(this.btnShowBillForTwoDay, "btnShowBillForTwoDay");
            this.btnShowBillForTwoDay.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnShowBillForTwoDay.Name = "btnShowBillForTwoDay";
            this.btnShowBillForTwoDay.UseVisualStyleBackColor = false;
            this.btnShowBillForTwoDay.Click += new System.EventHandler(this.btnShowBillForTwoDay_Click);
            // 
            // btnFirst
            // 
            resources.ApplyResources(this.btnFirst, "btnFirst");
            this.btnFirst.BackgroundImage = global::OneClickPOS.Properties.Resources.first;
            this.btnFirst.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnFirst.FlatAppearance.BorderSize = 0;
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.UseVisualStyleBackColor = true;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // lblLastPage
            // 
            resources.ApplyResources(this.lblLastPage, "lblLastPage");
            this.lblLastPage.Name = "lblLastPage";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // lblCurrentPage
            // 
            resources.ApplyResources(this.lblCurrentPage, "lblCurrentPage");
            this.lblCurrentPage.Name = "lblCurrentPage";
            // 
            // btnPrevious
            // 
            resources.ApplyResources(this.btnPrevious, "btnPrevious");
            this.btnPrevious.BackgroundImage = global::OneClickPOS.Properties.Resources.previous;
            this.btnPrevious.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnPrevious.FlatAppearance.BorderSize = 0;
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnLastPage
            // 
            resources.ApplyResources(this.btnLastPage, "btnLastPage");
            this.btnLastPage.BackgroundImage = global::OneClickPOS.Properties.Resources.last;
            this.btnLastPage.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnLastPage.FlatAppearance.BorderSize = 0;
            this.btnLastPage.Name = "btnLastPage";
            this.btnLastPage.UseVisualStyleBackColor = true;
            this.btnLastPage.Click += new System.EventHandler(this.btnLastPage_Click);
            // 
            // btnNext
            // 
            resources.ApplyResources(this.btnNext, "btnNext");
            this.btnNext.BackgroundImage = global::OneClickPOS.Properties.Resources.next;
            this.btnNext.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.Name = "btnNext";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnEditSaleBill
            // 
            resources.ApplyResources(this.btnEditSaleBill, "btnEditSaleBill");
            this.btnEditSaleBill.BackColor = System.Drawing.Color.White;
            this.btnEditSaleBill.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnEditSaleBill.Image = global::OneClickPOS.Properties.Resources.small_edit;
            this.btnEditSaleBill.Name = "btnEditSaleBill";
            this.btnEditSaleBill.UseVisualStyleBackColor = false;
            this.btnEditSaleBill.Click += new System.EventHandler(this.btnEditSaleBill_Click);
            // 
            // btnYesterDayDelivery
            // 
            resources.ApplyResources(this.btnYesterDayDelivery, "btnYesterDayDelivery");
            this.btnYesterDayDelivery.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnYesterDayDelivery.Name = "btnYesterDayDelivery";
            this.btnYesterDayDelivery.UseVisualStyleBackColor = false;
            this.btnYesterDayDelivery.Click += new System.EventHandler(this.btnYesterDayDelivery_Click);
            // 
            // btnChangeDelivery
            // 
            resources.ApplyResources(this.btnChangeDelivery, "btnChangeDelivery");
            this.btnChangeDelivery.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnChangeDelivery.Name = "btnChangeDelivery";
            this.btnChangeDelivery.UseVisualStyleBackColor = false;
            this.btnChangeDelivery.Click += new System.EventHandler(this.btnChangeDelivery_Click);
            // 
            // btnCurrentSessionBills
            // 
            resources.ApplyResources(this.btnCurrentSessionBills, "btnCurrentSessionBills");
            this.btnCurrentSessionBills.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnCurrentSessionBills.Name = "btnCurrentSessionBills";
            this.btnCurrentSessionBills.UseVisualStyleBackColor = false;
            this.btnCurrentSessionBills.Click += new System.EventHandler(this.btnCurrentSessionBills_Click);
            // 
            // btnPrintReport
            // 
            resources.ApplyResources(this.btnPrintReport, "btnPrintReport");
            this.btnPrintReport.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnPrintReport.Image = global::OneClickPOS.Properties.Resources.small_print;
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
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
            // btnDone
            // 
            resources.ApplyResources(this.btnDone, "btnDone");
            this.btnDone.BackColor = System.Drawing.Color.White;
            this.btnDone.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnDone.Image = global::OneClickPOS.Properties.Resources.small_save;
            this.btnDone.Name = "btnDone";
            this.btnDone.UseVisualStyleBackColor = false;
            this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
            // 
            // btnDelete
            // 
            resources.ApplyResources(this.btnDelete, "btnDelete");
            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnDelete.Image = global::OneClickPOS.Properties.Resources.small_delete;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnShow
            // 
            resources.ApplyResources(this.btnShow, "btnShow");
            this.btnShow.BackColor = System.Drawing.Color.White;
            this.btnShow.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnShow.Image = global::OneClickPOS.Properties.Resources.small_details;
            this.btnShow.Name = "btnShow";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.BackColor = System.Drawing.Color.White;
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.SystemColors.Info;
            resources.ApplyResources(this.txtSearch, "txtSearch");
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // dgvDetails
            // 
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgvDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgvDetails, "dgvDetails");
            this.dgvDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 11.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 11.25F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDetails.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDetails.GridColor = System.Drawing.SystemColors.Control;
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 11.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgvDetails.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvDetails.RowTemplate.Height = 30;
            this.dgvDetails.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetails_CellDoubleClick);
            this.dgvDetails.SelectionChanged += new System.EventHandler(this.dgvDetails_SelectionChanged);
            // 
            // Id
            // 
            this.Id.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Id.DataPropertyName = "Id";
            resources.ApplyResources(this.Id, "Id");
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            // 
            // panel4
            // 
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.lblHideTotal);
            this.panel4.Controls.Add(this.txtDisVal);
            this.panel4.Controls.Add(this.txtService);
            this.panel4.Controls.Add(this.label11);
            this.panel4.Controls.Add(this.txtChargingCost);
            this.panel4.Controls.Add(this.txtVatValue);
            this.panel4.Controls.Add(this.label7);
            this.panel4.Controls.Add(this.label8);
            this.panel4.Controls.Add(this.txtSalaCaptinCount);
            this.panel4.Controls.Add(this.label9);
            this.panel4.Controls.Add(this.label10);
            this.panel4.Controls.Add(this.txtDeliveryCount);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Controls.Add(this.txtTotalPaidCash);
            this.panel4.Controls.Add(this.txtTotalPaidVisa);
            this.panel4.Controls.Add(this.txtTotalFinal);
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Controls.Add(this.txtTakeAwayCount);
            this.panel4.Controls.Add(this.label12);
            this.panel4.Name = "panel4";
            // 
            // lblHideTotal
            // 
            resources.ApplyResources(this.lblHideTotal, "lblHideTotal");
            this.lblHideTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblHideTotal.Name = "lblHideTotal";
            // 
            // txtDisVal
            // 
            resources.ApplyResources(this.txtDisVal, "txtDisVal");
            this.txtDisVal.BackColor = System.Drawing.Color.NavajoWhite;
            this.txtDisVal.Name = "txtDisVal";
            this.txtDisVal.ReadOnly = true;
            // 
            // txtService
            // 
            resources.ApplyResources(this.txtService, "txtService");
            this.txtService.BackColor = System.Drawing.Color.NavajoWhite;
            this.txtService.Name = "txtService";
            this.txtService.ReadOnly = true;
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Name = "label11";
            // 
            // txtChargingCost
            // 
            resources.ApplyResources(this.txtChargingCost, "txtChargingCost");
            this.txtChargingCost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtChargingCost.Name = "txtChargingCost";
            this.txtChargingCost.ReadOnly = true;
            // 
            // txtVatValue
            // 
            resources.ApplyResources(this.txtVatValue, "txtVatValue");
            this.txtVatValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtVatValue.Name = "txtVatValue";
            this.txtVatValue.ReadOnly = true;
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Name = "label7";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Name = "label8";
            // 
            // txtSalaCaptinCount
            // 
            resources.ApplyResources(this.txtSalaCaptinCount, "txtSalaCaptinCount");
            this.txtSalaCaptinCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txtSalaCaptinCount.Name = "txtSalaCaptinCount";
            this.txtSalaCaptinCount.ReadOnly = true;
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Name = "label9";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Name = "label10";
            // 
            // txtDeliveryCount
            // 
            resources.ApplyResources(this.txtDeliveryCount, "txtDeliveryCount");
            this.txtDeliveryCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txtDeliveryCount.Name = "txtDeliveryCount";
            this.txtDeliveryCount.ReadOnly = true;
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Name = "label6";
            // 
            // txtTotalPaidCash
            // 
            resources.ApplyResources(this.txtTotalPaidCash, "txtTotalPaidCash");
            this.txtTotalPaidCash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtTotalPaidCash.Name = "txtTotalPaidCash";
            this.txtTotalPaidCash.ReadOnly = true;
            // 
            // txtTotalPaidVisa
            // 
            resources.ApplyResources(this.txtTotalPaidVisa, "txtTotalPaidVisa");
            this.txtTotalPaidVisa.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txtTotalPaidVisa.Name = "txtTotalPaidVisa";
            this.txtTotalPaidVisa.ReadOnly = true;
            // 
            // txtTotalFinal
            // 
            resources.ApplyResources(this.txtTotalFinal, "txtTotalFinal");
            this.txtTotalFinal.BackColor = System.Drawing.SystemColors.Info;
            this.txtTotalFinal.Name = "txtTotalFinal";
            this.txtTotalFinal.ReadOnly = true;
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // txtTakeAwayCount
            // 
            resources.ApplyResources(this.txtTakeAwayCount, "txtTakeAwayCount");
            this.txtTakeAwayCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txtTakeAwayCount.Name = "txtTakeAwayCount";
            this.txtTakeAwayCount.ReadOnly = true;
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Name = "label12";
            // 
            // FrmFindSalesInvoices
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            resources.ApplyResources(this, "$this");
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "FrmFindSalesInvoices";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmFindSalesInvoices_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.pnlFillters.ResumeLayout(false);
            this.pnlFillters.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tpStore.ResumeLayout(false);
            this.tpStore.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoFrom)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            this.tabPage6.ResumeLayout(false);
            this.tabPage6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private Label lblState;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private Button btnPrint;
        private Button btnDelete;
        private Button btnShow;
        private Panel pnlFillters;
        private ComboBox cmbBillType;
        private CheckBox CBBillType;
        private ComboBox cmbType;
        private CheckBox CBType;
        private Label label2;
        private Button btnCustomSearch;
        private CheckBox CBDateTo;
        private DateTimePicker dtpTo;
        private DateTimePicker dtpFrom;
        private CheckBox CBDateFrom;
        private TextBox txtSearch;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private NumericUpDown numNoTo;
        private NumericUpDown numNoFrom;
        private CheckBox CBNoTo;
        private CheckBox CBNoFrom;
        private TabPage tabPage3;
        private ComboBox cmbCasher;
        private CheckBox CBCasher;
        private TabPage tabPage4;
        private ComboBox cmbClient;
        private CheckBox CBClient;
        private TabPage tabPage5;
        private ComboBox cmbDeliver;
        private CheckBox CBDeliver;
        private TabPage tabPage6;
        private ComboBox cmbSalaCaptin;
        private CheckBox CBSalaCaptin;
        private Panel panel4;
        private DataGridView dgvDetails;
        private TextBox txtTotalPaidCash;
        private TextBox txtTotalPaidVisa;
        private TextBox txtTotalFinal;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button btnPrintReport;
        private Button btnCurrentSessionBills;
        private Button btnChangeDelivery;
        private Button btnDone;
        private Button btnYesterDayDelivery;
        private Button btnClientSearch;
        private TextBox txtTakeAwayCount;
        private TextBox txtSalaCaptinCount;
        private Label label9;
        private Label label10;
        private TextBox txtDeliveryCount;
        private Label label6;
        private TextBox txtService;
        private Label label11;
        private TextBox txtChargingCost;
        private TextBox txtVatValue;
        private Label label7;
        private Label label8;
        private Button btnEditSaleBill;
        private DataGridViewTextBoxColumn Id;
        private Button btnFirst;
        private Label lblLastPage;
        private Label label1;
        private Label lblCurrentPage;
        private Button btnPrevious;
        private Button btnLastPage;
        private Button btnNext;
        private Label lblHideTotal;
        private ComboBox cmbSessions;
        private CheckBox CBSession;
        private Button btnShowBillForTwoDay;
        internal ComboBox cmbWay;
        private CheckBox cbWay;
        private Button btnBillRefund;
        private TextBox txtDisVal;
        private Label label12;
        private ComboBox cmbBranch;
        private CheckBox cbBranch;
        private CheckBox cbEMenuBillsOnly;
        internal ComboBox cmbPayType;
        private CheckBox cBPayType;
        private Panel panel5;
        private Button btnBillSetting;
        private TabPage tpStore;
        private ComboBox cmbStores;
        private CheckBox CBStore;
        private Button btnBillHistory;
        private Button btnSearch;
    }
}