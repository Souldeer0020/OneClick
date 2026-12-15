using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    partial class FrmFindPurchaseManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFindPurchaseManager));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblState = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnBillHistory = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnFirst = new System.Windows.Forms.Button();
            this.lblLastPage = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCurrentPage = new System.Windows.Forms.Label();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnLastPage = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.btnEditOrder = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.cmbStore = new System.Windows.Forms.ComboBox();
            this.CBStore = new System.Windows.Forms.CheckBox();
            this.cbBranch = new System.Windows.Forms.CheckBox();
            this.cmbBillType = new System.Windows.Forms.ComboBox();
            this.btnCustomSearch = new System.Windows.Forms.Button();
            this.btnClientSearch = new System.Windows.Forms.Button();
            this.numNoTo = new System.Windows.Forms.NumericUpDown();
            this.CBClient = new System.Windows.Forms.CheckBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.CBDateTo = new System.Windows.Forms.CheckBox();
            this.numNoFrom = new System.Windows.Forms.NumericUpDown();
            this.CBNoFrom = new System.Windows.Forms.CheckBox();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.CBNoTo = new System.Windows.Forms.CheckBox();
            this.CBDateFrom = new System.Windows.Forms.CheckBox();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.cmbBranches = new System.Windows.Forms.ComboBox();
            this.CBBillType = new System.Windows.Forms.CheckBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnShow = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BillNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ExternalBillNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Time = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SupplierName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BillType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiscountPercent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiscountValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalAfterDiscount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TaxPercent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TaxValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalAfterTax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FinalValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Paid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StoreName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BranchName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnRefund = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTotalFinal = new System.Windows.Forms.Label();
            this.lblTotalReset = new System.Windows.Forms.Label();
            this.lblTotalPaid = new System.Windows.Forms.Label();
            this.pnlTotals = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblRowCount = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.pnlTotals.SuspendLayout();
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
            this.panel1.Controls.Add(this.btnBillHistory);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.lblState);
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
            this.btnBillHistory.Click += new System.EventHandler(this.btnBillHistory_Click);
            // 
            // pictureBox2
            // 
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.BackgroundImage = global::OneClickPOS.Properties.Resources.loooooogo;
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.btnFirst);
            this.panel2.Controls.Add(this.lblLastPage);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.lblCurrentPage);
            this.panel2.Controls.Add(this.btnPrevious);
            this.panel2.Controls.Add(this.btnLastPage);
            this.panel2.Controls.Add(this.btnNext);
            this.panel2.Controls.Add(this.btnPrintReport);
            this.panel2.Controls.Add(this.btnEditOrder);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.btnDelete);
            this.panel2.Controls.Add(this.btnShow);
            this.panel2.Controls.Add(this.btnSearch);
            this.panel2.Controls.Add(this.txtSearch);
            this.panel2.Controls.Add(this.dgvDetails);
            this.panel2.Controls.Add(this.btnPrint);
            this.panel2.Controls.Add(this.btnRefund);
            this.panel2.Name = "panel2";
            // 
            // btnFirst
            // 
            resources.ApplyResources(this.btnFirst, "btnFirst");
            this.btnFirst.BackgroundImage = global::OneClickPOS.Properties.Resources.first;
            this.btnFirst.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnFirst.FlatAppearance.BorderSize = 0;
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.UseVisualStyleBackColor = true;
            // 
            // lblLastPage
            // 
            resources.ApplyResources(this.lblLastPage, "lblLastPage");
            this.lblLastPage.Name = "lblLastPage";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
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
            // 
            // btnLastPage
            // 
            resources.ApplyResources(this.btnLastPage, "btnLastPage");
            this.btnLastPage.BackgroundImage = global::OneClickPOS.Properties.Resources.last;
            this.btnLastPage.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnLastPage.FlatAppearance.BorderSize = 0;
            this.btnLastPage.Name = "btnLastPage";
            this.btnLastPage.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            resources.ApplyResources(this.btnNext, "btnNext");
            this.btnNext.BackgroundImage = global::OneClickPOS.Properties.Resources.next;
            this.btnNext.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.Name = "btnNext";
            this.btnNext.UseVisualStyleBackColor = true;
            // 
            // btnPrintReport
            // 
            resources.ApplyResources(this.btnPrintReport, "btnPrintReport");
            this.btnPrintReport.BackColor = System.Drawing.Color.White;
            this.btnPrintReport.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnPrintReport.Image = global::OneClickPOS.Properties.Resources.small_print;
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // btnEditOrder
            // 
            resources.ApplyResources(this.btnEditOrder, "btnEditOrder");
            this.btnEditOrder.BackColor = System.Drawing.Color.White;
            this.btnEditOrder.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnEditOrder.Image = global::OneClickPOS.Properties.Resources.small_edit;
            this.btnEditOrder.Name = "btnEditOrder";
            this.btnEditOrder.UseVisualStyleBackColor = false;
            this.btnEditOrder.Click += new System.EventHandler(this.btnEditOrder_Click);
            // 
            // panel4
            // 
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.Controls.Add(this.cmbStore);
            this.panel4.Controls.Add(this.CBStore);
            this.panel4.Controls.Add(this.cbBranch);
            this.panel4.Controls.Add(this.cmbBillType);
            this.panel4.Controls.Add(this.btnCustomSearch);
            this.panel4.Controls.Add(this.btnClientSearch);
            this.panel4.Controls.Add(this.numNoTo);
            this.panel4.Controls.Add(this.CBClient);
            this.panel4.Controls.Add(this.dtpTo);
            this.panel4.Controls.Add(this.CBDateTo);
            this.panel4.Controls.Add(this.numNoFrom);
            this.panel4.Controls.Add(this.CBNoFrom);
            this.panel4.Controls.Add(this.dtpFrom);
            this.panel4.Controls.Add(this.CBNoTo);
            this.panel4.Controls.Add(this.CBDateFrom);
            this.panel4.Controls.Add(this.cmbClient);
            this.panel4.Controls.Add(this.cmbBranches);
            this.panel4.Controls.Add(this.CBBillType);
            this.panel4.Name = "panel4";
            // 
            // cmbStore
            // 
            resources.ApplyResources(this.cmbStore, "cmbStore");
            this.cmbStore.FormattingEnabled = true;
            this.cmbStore.Name = "cmbStore";
            // 
            // CBStore
            // 
            resources.ApplyResources(this.CBStore, "CBStore");
            this.CBStore.Name = "CBStore";
            this.CBStore.UseVisualStyleBackColor = true;
            // 
            // cbBranch
            // 
            resources.ApplyResources(this.cbBranch, "cbBranch");
            this.cbBranch.Checked = true;
            this.cbBranch.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbBranch.Name = "cbBranch";
            this.cbBranch.UseVisualStyleBackColor = true;
            this.cbBranch.CheckedChanged += new System.EventHandler(this.cbBranch_CheckedChanged);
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
            // btnClientSearch
            // 
            resources.ApplyResources(this.btnClientSearch, "btnClientSearch");
            this.btnClientSearch.BackColor = System.Drawing.Color.White;
            this.btnClientSearch.BackgroundImage = global::OneClickPOS.Properties.Resources.Sales_361;
            this.btnClientSearch.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnClientSearch.FlatAppearance.BorderSize = 0;
            this.btnClientSearch.Name = "btnClientSearch";
            this.btnClientSearch.UseVisualStyleBackColor = false;
            this.btnClientSearch.Click += new System.EventHandler(this.btnClientSearch_Click);
            // 
            // numNoTo
            // 
            resources.ApplyResources(this.numNoTo, "numNoTo");
            this.numNoTo.Maximum = new decimal(new int[] {
            -1530494976,
            232830,
            0,
            0});
            this.numNoTo.Name = "numNoTo";
            // 
            // CBClient
            // 
            resources.ApplyResources(this.CBClient, "CBClient");
            this.CBClient.Name = "CBClient";
            this.CBClient.UseVisualStyleBackColor = true;
            // 
            // dtpTo
            // 
            resources.ApplyResources(this.dtpTo, "dtpTo");
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Name = "dtpTo";
            // 
            // CBDateTo
            // 
            resources.ApplyResources(this.CBDateTo, "CBDateTo");
            this.CBDateTo.Name = "CBDateTo";
            this.CBDateTo.UseVisualStyleBackColor = true;
            // 
            // numNoFrom
            // 
            resources.ApplyResources(this.numNoFrom, "numNoFrom");
            this.numNoFrom.Maximum = new decimal(new int[] {
            -1530494976,
            232830,
            0,
            0});
            this.numNoFrom.Name = "numNoFrom";
            // 
            // CBNoFrom
            // 
            resources.ApplyResources(this.CBNoFrom, "CBNoFrom");
            this.CBNoFrom.Name = "CBNoFrom";
            this.CBNoFrom.UseVisualStyleBackColor = true;
            // 
            // dtpFrom
            // 
            resources.ApplyResources(this.dtpFrom, "dtpFrom");
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Name = "dtpFrom";
            // 
            // CBNoTo
            // 
            resources.ApplyResources(this.CBNoTo, "CBNoTo");
            this.CBNoTo.Name = "CBNoTo";
            this.CBNoTo.UseVisualStyleBackColor = true;
            // 
            // CBDateFrom
            // 
            resources.ApplyResources(this.CBDateFrom, "CBDateFrom");
            this.CBDateFrom.Name = "CBDateFrom";
            this.CBDateFrom.UseVisualStyleBackColor = true;
            // 
            // cmbClient
            // 
            resources.ApplyResources(this.cmbClient, "cmbClient");
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Name = "cmbClient";
            // 
            // cmbBranches
            // 
            resources.ApplyResources(this.cmbBranches, "cmbBranches");
            this.cmbBranches.FormattingEnabled = true;
            this.cmbBranches.Name = "cmbBranches";
            this.cmbBranches.SelectedIndexChanged += new System.EventHandler(this.cmbBranches_SelectedIndexChanged);
            // 
            // CBBillType
            // 
            resources.ApplyResources(this.CBBillType, "CBBillType");
            this.CBBillType.Name = "CBBillType";
            this.CBBillType.UseVisualStyleBackColor = true;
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
            resources.ApplyResources(this.txtSearch, "txtSearch");
            this.txtSearch.BackColor = System.Drawing.SystemColors.Info;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // dgvDetails
            // 
            resources.ApplyResources(this.dgvDetails, "dgvDetails");
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgvDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.BillNo,
            this.ExternalBillNo,
            this.Date,
            this.Time,
            this.SupplierName,
            this.BillType,
            this.Total,
            this.DiscountPercent,
            this.DiscountValue,
            this.TotalAfterDiscount,
            this.TaxPercent,
            this.TaxValue,
            this.TotalAfterTax,
            this.FinalValue,
            this.Paid,
            this.Rest,
            this.StoreName,
            this.BranchName});
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgvDetails.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvDetails.RowTemplate.Height = 30;
            this.dgvDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetails_CellContentClick);
            this.dgvDetails.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetails_CellDoubleClick);
            this.dgvDetails.SelectionChanged += new System.EventHandler(this.dgvDetails_SelectionChanged);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "BillId";
            resources.ApplyResources(this.Id, "Id");
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            // 
            // BillNo
            // 
            this.BillNo.DataPropertyName = "BillNo";
            resources.ApplyResources(this.BillNo, "BillNo");
            this.BillNo.Name = "BillNo";
            this.BillNo.ReadOnly = true;
            // 
            // ExternalBillNo
            // 
            this.ExternalBillNo.DataPropertyName = "ExternalBillNo";
            resources.ApplyResources(this.ExternalBillNo, "ExternalBillNo");
            this.ExternalBillNo.Name = "ExternalBillNo";
            this.ExternalBillNo.ReadOnly = true;
            // 
            // Date
            // 
            this.Date.DataPropertyName = "Date";
            resources.ApplyResources(this.Date, "Date");
            this.Date.Name = "Date";
            this.Date.ReadOnly = true;
            // 
            // Time
            // 
            this.Time.DataPropertyName = "Time";
            resources.ApplyResources(this.Time, "Time");
            this.Time.Name = "Time";
            this.Time.ReadOnly = true;
            // 
            // SupplierName
            // 
            this.SupplierName.DataPropertyName = "SupplierName";
            resources.ApplyResources(this.SupplierName, "SupplierName");
            this.SupplierName.Name = "SupplierName";
            this.SupplierName.ReadOnly = true;
            // 
            // BillType
            // 
            this.BillType.DataPropertyName = "BillType";
            resources.ApplyResources(this.BillType, "BillType");
            this.BillType.Name = "BillType";
            this.BillType.ReadOnly = true;
            // 
            // Total
            // 
            this.Total.DataPropertyName = "Total";
            resources.ApplyResources(this.Total, "Total");
            this.Total.Name = "Total";
            this.Total.ReadOnly = true;
            // 
            // DiscountPercent
            // 
            this.DiscountPercent.DataPropertyName = "DiscountPercent";
            resources.ApplyResources(this.DiscountPercent, "DiscountPercent");
            this.DiscountPercent.Name = "DiscountPercent";
            this.DiscountPercent.ReadOnly = true;
            // 
            // DiscountValue
            // 
            this.DiscountValue.DataPropertyName = "DiscountValue";
            resources.ApplyResources(this.DiscountValue, "DiscountValue");
            this.DiscountValue.Name = "DiscountValue";
            this.DiscountValue.ReadOnly = true;
            // 
            // TotalAfterDiscount
            // 
            this.TotalAfterDiscount.DataPropertyName = "TotalAfterDiscount";
            resources.ApplyResources(this.TotalAfterDiscount, "TotalAfterDiscount");
            this.TotalAfterDiscount.Name = "TotalAfterDiscount";
            this.TotalAfterDiscount.ReadOnly = true;
            // 
            // TaxPercent
            // 
            this.TaxPercent.DataPropertyName = "TaxPercent";
            resources.ApplyResources(this.TaxPercent, "TaxPercent");
            this.TaxPercent.Name = "TaxPercent";
            this.TaxPercent.ReadOnly = true;
            // 
            // TaxValue
            // 
            this.TaxValue.DataPropertyName = "TaxValue";
            resources.ApplyResources(this.TaxValue, "TaxValue");
            this.TaxValue.Name = "TaxValue";
            this.TaxValue.ReadOnly = true;
            // 
            // TotalAfterTax
            // 
            this.TotalAfterTax.DataPropertyName = "TotalAfterTax";
            resources.ApplyResources(this.TotalAfterTax, "TotalAfterTax");
            this.TotalAfterTax.Name = "TotalAfterTax";
            this.TotalAfterTax.ReadOnly = true;
            // 
            // FinalValue
            // 
            this.FinalValue.DataPropertyName = "FinalValue";
            resources.ApplyResources(this.FinalValue, "FinalValue");
            this.FinalValue.Name = "FinalValue";
            this.FinalValue.ReadOnly = true;
            // 
            // Paid
            // 
            this.Paid.DataPropertyName = "Paid";
            resources.ApplyResources(this.Paid, "Paid");
            this.Paid.Name = "Paid";
            this.Paid.ReadOnly = true;
            // 
            // Rest
            // 
            this.Rest.DataPropertyName = "Rest";
            resources.ApplyResources(this.Rest, "Rest");
            this.Rest.Name = "Rest";
            this.Rest.ReadOnly = true;
            // 
            // StoreName
            // 
            this.StoreName.DataPropertyName = "StoreName";
            resources.ApplyResources(this.StoreName, "StoreName");
            this.StoreName.Name = "StoreName";
            this.StoreName.ReadOnly = true;
            // 
            // BranchName
            // 
            this.BranchName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.BranchName.DataPropertyName = "BranchName";
            resources.ApplyResources(this.BranchName, "BranchName");
            this.BranchName.Name = "BranchName";
            this.BranchName.ReadOnly = true;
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
            // btnRefund
            // 
            resources.ApplyResources(this.btnRefund, "btnRefund");
            this.btnRefund.BackColor = System.Drawing.Color.White;
            this.btnRefund.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnRefund.Image = global::OneClickPOS.Properties.Resources.refresh;
            this.btnRefund.Name = "btnRefund";
            this.btnRefund.UseVisualStyleBackColor = false;
            this.btnRefund.Click += new System.EventHandler(this.btnRefund_Click);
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
            // lblTotalFinal
            // 
            resources.ApplyResources(this.lblTotalFinal, "lblTotalFinal");
            this.lblTotalFinal.ForeColor = System.Drawing.Color.Black;
            this.lblTotalFinal.Name = "lblTotalFinal";
            // 
            // lblTotalReset
            // 
            resources.ApplyResources(this.lblTotalReset, "lblTotalReset");
            this.lblTotalReset.ForeColor = System.Drawing.Color.Black;
            this.lblTotalReset.Name = "lblTotalReset";
            // 
            // lblTotalPaid
            // 
            resources.ApplyResources(this.lblTotalPaid, "lblTotalPaid");
            this.lblTotalPaid.ForeColor = System.Drawing.Color.Black;
            this.lblTotalPaid.Name = "lblTotalPaid";
            // 
            // pnlTotals
            // 
            resources.ApplyResources(this.pnlTotals, "pnlTotals");
            this.pnlTotals.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.pnlTotals.Controls.Add(this.label1);
            this.pnlTotals.Controls.Add(this.lblRowCount);
            this.pnlTotals.Controls.Add(this.label3);
            this.pnlTotals.Controls.Add(this.label4);
            this.pnlTotals.Controls.Add(this.lblTotalFinal);
            this.pnlTotals.Controls.Add(this.lblTotalPaid);
            this.pnlTotals.Controls.Add(this.label5);
            this.pnlTotals.Controls.Add(this.lblTotalReset);
            this.pnlTotals.Name = "pnlTotals";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // lblRowCount
            // 
            resources.ApplyResources(this.lblRowCount, "lblRowCount");
            this.lblRowCount.ForeColor = System.Drawing.Color.Black;
            this.lblRowCount.Name = "lblRowCount";
            // 
            // FrmFindPurchaseManager
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlTotals);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "FrmFindPurchaseManager";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmFindPurchaseManager_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.pnlTotals.ResumeLayout(false);
            this.pnlTotals.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private Label lblState;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private ComboBox cmbBillType;
        private CheckBox CBBillType;
        private Button btnCustomSearch;
        private CheckBox CBDateTo;
        private DateTimePicker dtpTo;
        private DateTimePicker dtpFrom;
        private CheckBox CBDateFrom;
        private Button btnSearch;
        private TextBox txtSearch;
        private NumericUpDown numNoTo;
        private NumericUpDown numNoFrom;
        private CheckBox CBNoTo;
        private CheckBox CBNoFrom;
        private ComboBox cmbClient;
        private CheckBox CBClient;
        private Label label3;
        private DataGridView dgvDetails;
        private Label label5;
        private Label label4;
        private Button btnPrint;
        private Button btnDelete;
        private Button btnShow;
        private Button btnClientSearch;
        private Label lblTotalFinal;
        private Label lblTotalReset;
        private Label lblTotalPaid;
        private Panel panel4;
        private Button btnEditOrder;
        private Button btnRefund;
        private Button btnPrintReport;
        private Panel pnlTotals;
        private Label label1;
        private Label lblRowCount;
        private Button btnFirst;
        private Label lblLastPage;
        private Label label2;
        private Label lblCurrentPage;
        private Button btnPrevious;
        private Button btnLastPage;
        private Button btnNext;
        private ComboBox cmbBranches;
        private CheckBox cbBranch;
        private ComboBox cmbStore;
        private CheckBox CBStore;
        private Button btnBillHistory;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn BillNo;
        private DataGridViewTextBoxColumn ExternalBillNo;
        private DataGridViewTextBoxColumn Date;
        private DataGridViewTextBoxColumn Time;
        private DataGridViewTextBoxColumn SupplierName;
        private DataGridViewTextBoxColumn BillType;
        private DataGridViewTextBoxColumn Total;
        private DataGridViewTextBoxColumn DiscountPercent;
        private DataGridViewTextBoxColumn DiscountValue;
        private DataGridViewTextBoxColumn TotalAfterDiscount;
        private DataGridViewTextBoxColumn TaxPercent;
        private DataGridViewTextBoxColumn TaxValue;
        private DataGridViewTextBoxColumn TotalAfterTax;
        private DataGridViewTextBoxColumn FinalValue;
        private DataGridViewTextBoxColumn Paid;
        private DataGridViewTextBoxColumn Rest;
        private DataGridViewTextBoxColumn StoreName;
        private DataGridViewTextBoxColumn BranchName;
    }
}