using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    partial class FrmCollectionProductManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCollectionProductManager));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblState = new System.Windows.Forms.Label();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.CBBranch = new System.Windows.Forms.CheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlTotals = new System.Windows.Forms.Panel();
            this.txtTotalDiscount = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtProfit = new System.Windows.Forms.TextBox();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTotalQ = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtInTotal = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoryName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductUnitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPriceList = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvgPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalPBeforeDis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiscountValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.CBStore = new System.Windows.Forms.CheckBox();
            this.cmbMenu = new System.Windows.Forms.ComboBox();
            this.cbMenu = new System.Windows.Forms.CheckBox();
            this.cbUseSmallPaper = new System.Windows.Forms.CheckBox();
            this.cmbSalaCaptin = new System.Windows.Forms.ComboBox();
            this.cbSalaCaptain = new System.Windows.Forms.CheckBox();
            this.cmbCategories = new System.Windows.Forms.ComboBox();
            this.CBCategory = new System.Windows.Forms.CheckBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.cbType = new System.Windows.Forms.CheckBox();
            this.cmbSessions = new System.Windows.Forms.ComboBox();
            this.CBSession = new System.Windows.Forms.CheckBox();
            this.dtpsession = new System.Windows.Forms.DateTimePicker();
            this.CBDateTo = new System.Windows.Forms.CheckBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.CBDateFrom = new System.Windows.Forms.CheckBox();
            this.btnCustomSearch = new System.Windows.Forms.Button();
            this.cbdatesession = new System.Windows.Forms.CheckBox();
            this.cmbStores = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            this.pnlTotals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.lblState);
            this.panel1.Controls.Add(this.cmbBranch);
            this.panel1.Controls.Add(this.CBBranch);
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Name = "panel1";
            // 
            // pictureBox2
            // 
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.Image = global::OneClickPOS.Properties.Resources.loooooogo;
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            // 
            // lblState
            // 
            resources.ApplyResources(this.lblState, "lblState");
            this.lblState.ForeColor = System.Drawing.Color.Black;
            this.lblState.Name = "lblState";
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
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.btnSearch);
            this.panel2.Controls.Add(this.txtSearch);
            this.panel2.Controls.Add(this.pnlTotals);
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Name = "panel2";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Name = "label6";
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.BackColor = System.Drawing.Color.White;
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Image = global::OneClickPOS.Properties.Resources.Icon_Search;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            resources.ApplyResources(this.txtSearch, "txtSearch");
            this.txtSearch.BackColor = System.Drawing.SystemColors.Info;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // pnlTotals
            // 
            resources.ApplyResources(this.pnlTotals, "pnlTotals");
            this.pnlTotals.BackColor = System.Drawing.Color.White;
            this.pnlTotals.Controls.Add(this.txtTotalDiscount);
            this.pnlTotals.Controls.Add(this.label5);
            this.pnlTotals.Controls.Add(this.txtProfit);
            this.pnlTotals.Controls.Add(this.txtCost);
            this.pnlTotals.Controls.Add(this.label1);
            this.pnlTotals.Controls.Add(this.txtTotalQ);
            this.pnlTotals.Controls.Add(this.label2);
            this.pnlTotals.Controls.Add(this.txtInTotal);
            this.pnlTotals.Controls.Add(this.label3);
            this.pnlTotals.Controls.Add(this.label4);
            this.pnlTotals.Name = "pnlTotals";
            // 
            // txtTotalDiscount
            // 
            resources.ApplyResources(this.txtTotalDiscount, "txtTotalDiscount");
            this.txtTotalDiscount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtTotalDiscount.Name = "txtTotalDiscount";
            this.txtTotalDiscount.ReadOnly = true;
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            // 
            // txtProfit
            // 
            resources.ApplyResources(this.txtProfit, "txtProfit");
            this.txtProfit.BackColor = System.Drawing.Color.White;
            this.txtProfit.Name = "txtProfit";
            this.txtProfit.ReadOnly = true;
            // 
            // txtCost
            // 
            resources.ApplyResources(this.txtCost, "txtCost");
            this.txtCost.BackColor = System.Drawing.Color.White;
            this.txtCost.Name = "txtCost";
            this.txtCost.ReadOnly = true;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // txtTotalQ
            // 
            resources.ApplyResources(this.txtTotalQ, "txtTotalQ");
            this.txtTotalQ.BackColor = System.Drawing.Color.White;
            this.txtTotalQ.Name = "txtTotalQ";
            this.txtTotalQ.ReadOnly = true;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // txtInTotal
            // 
            resources.ApplyResources(this.txtInTotal, "txtInTotal");
            this.txtInTotal.BackColor = System.Drawing.Color.White;
            this.txtInTotal.Name = "txtInTotal";
            this.txtInTotal.ReadOnly = true;
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // dataGridView1
            // 
            resources.ApplyResources(this.dataGridView1, "dataGridView1");
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.colNo,
            this.colBarcode,
            this.colName,
            this.colCategoryName,
            this.colProductUnitName,
            this.colPriceList,
            this.colAvgPrice,
            this.colQuantity,
            this.colTotalPBeforeDis,
            this.colDiscountValue,
            this.colTotalPrice,
            this.colTotalCost});
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.RowTemplate.Height = 26;
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            resources.ApplyResources(this.Id, "Id");
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            // 
            // colNo
            // 
            this.colNo.DataPropertyName = "No";
            resources.ApplyResources(this.colNo, "colNo");
            this.colNo.Name = "colNo";
            this.colNo.ReadOnly = true;
            // 
            // colBarcode
            // 
            this.colBarcode.DataPropertyName = "Barcode";
            resources.ApplyResources(this.colBarcode, "colBarcode");
            this.colBarcode.Name = "colBarcode";
            this.colBarcode.ReadOnly = true;
            // 
            // colName
            // 
            this.colName.DataPropertyName = "Name";
            resources.ApplyResources(this.colName, "colName");
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            // 
            // colCategoryName
            // 
            this.colCategoryName.DataPropertyName = "CategoryName";
            resources.ApplyResources(this.colCategoryName, "colCategoryName");
            this.colCategoryName.Name = "colCategoryName";
            this.colCategoryName.ReadOnly = true;
            // 
            // colProductUnitName
            // 
            this.colProductUnitName.DataPropertyName = "ProductUnitName";
            resources.ApplyResources(this.colProductUnitName, "colProductUnitName");
            this.colProductUnitName.Name = "colProductUnitName";
            this.colProductUnitName.ReadOnly = true;
            // 
            // colPriceList
            // 
            this.colPriceList.DataPropertyName = "PriceList";
            resources.ApplyResources(this.colPriceList, "colPriceList");
            this.colPriceList.Name = "colPriceList";
            this.colPriceList.ReadOnly = true;
            // 
            // colAvgPrice
            // 
            this.colAvgPrice.DataPropertyName = "AvgPrice";
            resources.ApplyResources(this.colAvgPrice, "colAvgPrice");
            this.colAvgPrice.Name = "colAvgPrice";
            this.colAvgPrice.ReadOnly = true;
            // 
            // colQuantity
            // 
            this.colQuantity.DataPropertyName = "Quantity";
            resources.ApplyResources(this.colQuantity, "colQuantity");
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.ReadOnly = true;
            // 
            // colTotalPBeforeDis
            // 
            this.colTotalPBeforeDis.DataPropertyName = "TotalPBeforeDis";
            resources.ApplyResources(this.colTotalPBeforeDis, "colTotalPBeforeDis");
            this.colTotalPBeforeDis.Name = "colTotalPBeforeDis";
            this.colTotalPBeforeDis.ReadOnly = true;
            // 
            // colDiscountValue
            // 
            this.colDiscountValue.DataPropertyName = "DiscountValue";
            resources.ApplyResources(this.colDiscountValue, "colDiscountValue");
            this.colDiscountValue.Name = "colDiscountValue";
            this.colDiscountValue.ReadOnly = true;
            // 
            // colTotalPrice
            // 
            this.colTotalPrice.DataPropertyName = "TotalPrice";
            resources.ApplyResources(this.colTotalPrice, "colTotalPrice");
            this.colTotalPrice.Name = "colTotalPrice";
            this.colTotalPrice.ReadOnly = true;
            // 
            // colTotalCost
            // 
            this.colTotalCost.DataPropertyName = "TotalCost";
            resources.ApplyResources(this.colTotalCost, "colTotalCost");
            this.colTotalCost.Name = "colTotalCost";
            this.colTotalCost.ReadOnly = true;
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel3.Controls.Add(this.CBStore);
            this.panel3.Controls.Add(this.cmbMenu);
            this.panel3.Controls.Add(this.cbMenu);
            this.panel3.Controls.Add(this.cbUseSmallPaper);
            this.panel3.Controls.Add(this.cmbSalaCaptin);
            this.panel3.Controls.Add(this.cbSalaCaptain);
            this.panel3.Controls.Add(this.cmbCategories);
            this.panel3.Controls.Add(this.CBCategory);
            this.panel3.Controls.Add(this.btnPrint);
            this.panel3.Controls.Add(this.cmbType);
            this.panel3.Controls.Add(this.cbType);
            this.panel3.Controls.Add(this.cmbSessions);
            this.panel3.Controls.Add(this.CBSession);
            this.panel3.Controls.Add(this.dtpsession);
            this.panel3.Controls.Add(this.CBDateTo);
            this.panel3.Controls.Add(this.dtpTo);
            this.panel3.Controls.Add(this.dtpFrom);
            this.panel3.Controls.Add(this.CBDateFrom);
            this.panel3.Controls.Add(this.btnCustomSearch);
            this.panel3.Controls.Add(this.cbdatesession);
            this.panel3.Controls.Add(this.cmbStores);
            this.panel3.Name = "panel3";
            // 
            // CBStore
            // 
            resources.ApplyResources(this.CBStore, "CBStore");
            this.CBStore.Name = "CBStore";
            this.CBStore.UseVisualStyleBackColor = true;
            // 
            // cmbMenu
            // 
            resources.ApplyResources(this.cmbMenu, "cmbMenu");
            this.cmbMenu.FormattingEnabled = true;
            this.cmbMenu.Name = "cmbMenu";
            // 
            // cbMenu
            // 
            resources.ApplyResources(this.cbMenu, "cbMenu");
            this.cbMenu.Name = "cbMenu";
            this.cbMenu.UseVisualStyleBackColor = true;
            // 
            // cbUseSmallPaper
            // 
            resources.ApplyResources(this.cbUseSmallPaper, "cbUseSmallPaper");
            this.cbUseSmallPaper.Name = "cbUseSmallPaper";
            this.cbUseSmallPaper.UseVisualStyleBackColor = true;
            // 
            // cmbSalaCaptin
            // 
            resources.ApplyResources(this.cmbSalaCaptin, "cmbSalaCaptin");
            this.cmbSalaCaptin.FormattingEnabled = true;
            this.cmbSalaCaptin.Name = "cmbSalaCaptin";
            // 
            // cbSalaCaptain
            // 
            resources.ApplyResources(this.cbSalaCaptain, "cbSalaCaptain");
            this.cbSalaCaptain.Name = "cbSalaCaptain";
            this.cbSalaCaptain.UseVisualStyleBackColor = true;
            // 
            // cmbCategories
            // 
            resources.ApplyResources(this.cmbCategories, "cmbCategories");
            this.cmbCategories.FormattingEnabled = true;
            this.cmbCategories.Name = "cmbCategories";
            // 
            // CBCategory
            // 
            resources.ApplyResources(this.CBCategory, "CBCategory");
            this.CBCategory.Name = "CBCategory";
            this.CBCategory.UseVisualStyleBackColor = true;
            // 
            // btnPrint
            // 
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnPrint.Image = global::OneClickPOS.Properties.Resources.Icon_Print;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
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
            // cbType
            // 
            resources.ApplyResources(this.cbType, "cbType");
            this.cbType.Name = "cbType";
            this.cbType.UseVisualStyleBackColor = true;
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
            // dtpsession
            // 
            resources.ApplyResources(this.dtpsession, "dtpsession");
            this.dtpsession.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpsession.Name = "dtpsession";
            this.dtpsession.Value = new System.DateTime(2024, 11, 11, 0, 0, 0, 0);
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
            this.dtpTo.Value = new System.DateTime(2024, 11, 11, 0, 0, 0, 0);
            // 
            // dtpFrom
            // 
            resources.ApplyResources(this.dtpFrom, "dtpFrom");
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Value = new System.DateTime(2024, 11, 11, 0, 0, 0, 0);
            // 
            // CBDateFrom
            // 
            resources.ApplyResources(this.CBDateFrom, "CBDateFrom");
            this.CBDateFrom.Name = "CBDateFrom";
            this.CBDateFrom.UseVisualStyleBackColor = true;
            // 
            // btnCustomSearch
            // 
            resources.ApplyResources(this.btnCustomSearch, "btnCustomSearch");
            this.btnCustomSearch.BackColor = System.Drawing.Color.White;
            this.btnCustomSearch.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnCustomSearch.Image = global::OneClickPOS.Properties.Resources.Icon_Search;
            this.btnCustomSearch.Name = "btnCustomSearch";
            this.btnCustomSearch.UseVisualStyleBackColor = false;
            this.btnCustomSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // cbdatesession
            // 
            resources.ApplyResources(this.cbdatesession, "cbdatesession");
            this.cbdatesession.Name = "cbdatesession";
            this.cbdatesession.UseVisualStyleBackColor = true;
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
            // FrmCollectionProductManager
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "FrmCollectionProductManager";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmCollectionProductManager_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlTotals.ResumeLayout(false);
            this.pnlTotals.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox2;
        private Label lblState;
        private Panel panel2;
        private Button btnSearch;
        private TextBox txtSearch;
        private Panel pnlTotals;
        private DataGridView dataGridView1;
        private Panel panel3;
        private Button btnCustomSearch;
        private CheckBox CBDateTo;
        private DateTimePicker dtpTo;
        private DateTimePicker dtpFrom;
        private CheckBox CBDateFrom;
        private CheckBox CBSession;
        private ComboBox cmbBranch;
        private CheckBox CBBranch;
        private ComboBox cmbSessions;
        private TextBox txtInTotal;
        private Label label3;
        private CheckBox cbType;
        private ComboBox cmbType;
        private Button btnPrint;
        private CheckBox CBCategory;
        private ComboBox cmbCategories;
        private CheckBox cbUseSmallPaper;
        private TextBox txtCost;
        private Label label1;
        private TextBox txtTotalQ;
        private Label label2;
        private TextBox txtProfit;
        private Label label4;
        private ComboBox cmbMenu;
        private CheckBox cbMenu;
        private TextBox txtTotalDiscount;
        private Label label5;
        private CheckBox cbdatesession;
        private DateTimePicker dtpsession;
        private ComboBox cmbSalaCaptin;
        private CheckBox cbSalaCaptain;
        private Label label6;
        private ComboBox cmbStores;
        private CheckBox CBStore;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colBarcode;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colCategoryName;
        private DataGridViewTextBoxColumn colProductUnitName;
        private DataGridViewTextBoxColumn colPriceList;
        private DataGridViewTextBoxColumn colAvgPrice;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colTotalPBeforeDis;
        private DataGridViewTextBoxColumn colDiscountValue;
        private DataGridViewTextBoxColumn colTotalPrice;
        private DataGridViewTextBoxColumn colTotalCost;
    }
}