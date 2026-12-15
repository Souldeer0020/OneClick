using System.Windows.Forms;

namespace OneClickPOS.Stores
{
    partial class FrmStoreValueManager
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmStoreValueManager));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbBranches = new System.Windows.Forms.ComboBox();
            this.cbBranch = new System.Windows.Forms.CheckBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblState = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvStoreValue = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurchasePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStoreName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBranchName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.pnlTotalCard = new System.Windows.Forms.Panel();
            this.txtEndTotal = new System.Windows.Forms.TextBox();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.pnlCountCard = new System.Windows.Forms.Panel();
            this.txtItemsCount = new System.Windows.Forms.TextBox();
            this.lblCountTitle = new System.Windows.Forms.Label();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.btnPrint = new System.Windows.Forms.Button();
            this.cbStore = new System.Windows.Forms.CheckBox();
            this.grpTypeFilter = new System.Windows.Forms.GroupBox();
            this.rbComponents = new System.Windows.Forms.RadioButton();
            this.rbProducts = new System.Windows.Forms.RadioButton();
            this.rbAll = new System.Windows.Forms.RadioButton();
            this.cbLastPurchasePrice = new System.Windows.Forms.CheckBox();
            this.btnCustomSearch = new System.Windows.Forms.Button();
            this.cbDate = new System.Windows.Forms.CheckBox();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.cmbStore = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStoreValue)).BeginInit();
            this.pnlSummary.SuspendLayout();
            this.pnlTotalCard.SuspendLayout();
            this.pnlCountCard.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.grpTypeFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(87)))), ((int)(((byte)(154)))));
            this.panel1.Controls.Add(this.cmbBranches);
            this.panel1.Controls.Add(this.cbBranch);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.lblState);
            this.panel1.Name = "panel1";
            // 
            // cmbBranches
            // 
            resources.ApplyResources(this.cmbBranches, "cmbBranches");
            this.cmbBranches.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranches.FormattingEnabled = true;
            this.cmbBranches.Name = "cmbBranches";
            this.cmbBranches.SelectedIndexChanged += new System.EventHandler(this.cmbBranches_SelectedIndexChanged);
            // 
            // cbBranch
            // 
            resources.ApplyResources(this.cbBranch, "cbBranch");
            this.cbBranch.Checked = true;
            this.cbBranch.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbBranch.ForeColor = System.Drawing.Color.White;
            this.cbBranch.Name = "cbBranch";
            this.cbBranch.UseVisualStyleBackColor = true;
            this.cbBranch.CheckedChanged += new System.EventHandler(this.cbBranch_CheckedChanged);
            // 
            // pictureBox2
            // 
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            // 
            // lblState
            // 
            resources.ApplyResources(this.lblState, "lblState");
            this.lblState.ForeColor = System.Drawing.Color.White;
            this.lblState.Name = "lblState";
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panel2.Controls.Add(this.dgvStoreValue);
            this.panel2.Controls.Add(this.pnlSummary);
            this.panel2.Controls.Add(this.pnlFilters);
            this.panel2.Name = "panel2";
            // 
            // dgvStoreValue
            // 
            resources.ApplyResources(this.dgvStoreValue, "dgvStoreValue");
            this.dgvStoreValue.AllowUserToAddRows = false;
            this.dgvStoreValue.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.dgvStoreValue.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvStoreValue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStoreValue.BackgroundColor = System.Drawing.Color.White;
            this.dgvStoreValue.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvStoreValue.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(87)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Cairo", 8.999999F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(87)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvStoreValue.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvStoreValue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvStoreValue.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colNo,
            this.colType,
            this.colName,
            this.colBalance,
            this.colPurchasePrice,
            this.colTotal,
            this.colStoreName,
            this.colBranchName});
            this.dgvStoreValue.EnableHeadersVisualStyles = false;
            this.dgvStoreValue.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvStoreValue.MultiSelect = false;
            this.dgvStoreValue.Name = "dgvStoreValue";
            this.dgvStoreValue.ReadOnly = true;
            this.dgvStoreValue.RowHeadersVisible = false;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.dgvStoreValue.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvStoreValue.RowTemplate.Height = 36;
            this.dgvStoreValue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStoreValue.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvStoreValue_CellFormatting);
            // 
            // colId
            // 
            this.colId.DataPropertyName = "Id";
            resources.ApplyResources(this.colId, "colId");
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            // 
            // colNo
            // 
            this.colNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.colNo.DataPropertyName = "No";
            this.colNo.FillWeight = 45F;
            resources.ApplyResources(this.colNo, "colNo");
            this.colNo.Name = "colNo";
            this.colNo.ReadOnly = true;
            // 
            // colType
            // 
            this.colType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colType.DataPropertyName = "ItemType";
            this.colType.FillWeight = 55F;
            resources.ApplyResources(this.colType, "colType");
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            // 
            // colName
            // 
            this.colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colName.DataPropertyName = "Name";
            this.colName.FillWeight = 160F;
            resources.ApplyResources(this.colName, "colName");
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            // 
            // colBalance
            // 
            this.colBalance.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colBalance.DataPropertyName = "Balance";
            this.colBalance.FillWeight = 75F;
            resources.ApplyResources(this.colBalance, "colBalance");
            this.colBalance.Name = "colBalance";
            this.colBalance.ReadOnly = true;
            // 
            // colPurchasePrice
            // 
            this.colPurchasePrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colPurchasePrice.DataPropertyName = "PurchasePrice";
            this.colPurchasePrice.FillWeight = 80F;
            resources.ApplyResources(this.colPurchasePrice, "colPurchasePrice");
            this.colPurchasePrice.Name = "colPurchasePrice";
            this.colPurchasePrice.ReadOnly = true;
            // 
            // colTotal
            // 
            this.colTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colTotal.DataPropertyName = "Total";
            this.colTotal.FillWeight = 90F;
            resources.ApplyResources(this.colTotal, "colTotal");
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            // 
            // colStoreName
            // 
            this.colStoreName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colStoreName.DataPropertyName = "StoreName";
            this.colStoreName.FillWeight = 95F;
            resources.ApplyResources(this.colStoreName, "colStoreName");
            this.colStoreName.Name = "colStoreName";
            this.colStoreName.ReadOnly = true;
            // 
            // colBranchName
            // 
            this.colBranchName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colBranchName.DataPropertyName = "BranchName";
            this.colBranchName.FillWeight = 95F;
            resources.ApplyResources(this.colBranchName, "colBranchName");
            this.colBranchName.Name = "colBranchName";
            this.colBranchName.ReadOnly = true;
            // 
            // pnlSummary
            // 
            resources.ApplyResources(this.pnlSummary, "pnlSummary");
            this.pnlSummary.BackColor = System.Drawing.Color.Transparent;
            this.pnlSummary.Controls.Add(this.pnlTotalCard);
            this.pnlSummary.Controls.Add(this.pnlCountCard);
            this.pnlSummary.Name = "pnlSummary";
            // 
            // pnlTotalCard
            // 
            resources.ApplyResources(this.pnlTotalCard, "pnlTotalCard");
            this.pnlTotalCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(87)))), ((int)(((byte)(154)))));
            this.pnlTotalCard.Controls.Add(this.txtEndTotal);
            this.pnlTotalCard.Controls.Add(this.lblTotalTitle);
            this.pnlTotalCard.Name = "pnlTotalCard";
            // 
            // txtEndTotal
            // 
            resources.ApplyResources(this.txtEndTotal, "txtEndTotal");
            this.txtEndTotal.BackColor = System.Drawing.Color.White;
            this.txtEndTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEndTotal.ForeColor = System.Drawing.Color.Black;
            this.txtEndTotal.Name = "txtEndTotal";
            this.txtEndTotal.ReadOnly = true;
            // 
            // lblTotalTitle
            // 
            resources.ApplyResources(this.lblTotalTitle, "lblTotalTitle");
            this.lblTotalTitle.ForeColor = System.Drawing.Color.White;
            this.lblTotalTitle.Name = "lblTotalTitle";
            // 
            // pnlCountCard
            // 
            resources.ApplyResources(this.pnlCountCard, "pnlCountCard");
            this.pnlCountCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(87)))), ((int)(((byte)(154)))));
            this.pnlCountCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCountCard.Controls.Add(this.txtItemsCount);
            this.pnlCountCard.Controls.Add(this.lblCountTitle);
            this.pnlCountCard.Name = "pnlCountCard";
            // 
            // txtItemsCount
            // 
            resources.ApplyResources(this.txtItemsCount, "txtItemsCount");
            this.txtItemsCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.txtItemsCount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtItemsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.txtItemsCount.Name = "txtItemsCount";
            this.txtItemsCount.ReadOnly = true;
            // 
            // lblCountTitle
            // 
            resources.ApplyResources(this.lblCountTitle, "lblCountTitle");
            this.lblCountTitle.ForeColor = System.Drawing.Color.White;
            this.lblCountTitle.Name = "lblCountTitle";
            // 
            // pnlFilters
            // 
            resources.ApplyResources(this.pnlFilters, "pnlFilters");
            this.pnlFilters.BackColor = System.Drawing.Color.White;
            this.pnlFilters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilters.Controls.Add(this.btnPrint);
            this.pnlFilters.Controls.Add(this.cbStore);
            this.pnlFilters.Controls.Add(this.grpTypeFilter);
            this.pnlFilters.Controls.Add(this.cbLastPurchasePrice);
            this.pnlFilters.Controls.Add(this.btnCustomSearch);
            this.pnlFilters.Controls.Add(this.cbDate);
            this.pnlFilters.Controls.Add(this.dtpFrom);
            this.pnlFilters.Controls.Add(this.cmbStore);
            this.pnlFilters.Controls.Add(this.txtSearch);
            this.pnlFilters.Controls.Add(this.btnSearch);
            this.pnlFilters.Controls.Add(this.label6);
            this.pnlFilters.Name = "pnlFilters";
            // 
            // btnPrint
            // 
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.BackColor = System.Drawing.Color.Transparent;
            this.btnPrint.BackgroundImage = global::OneClickPOS.Properties.Resources.Icon_Print;
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // cbStore
            // 
            resources.ApplyResources(this.cbStore, "cbStore");
            this.cbStore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbStore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.cbStore.Name = "cbStore";
            this.cbStore.UseVisualStyleBackColor = true;
            this.cbStore.CheckedChanged += new System.EventHandler(this.cbStore_CheckedChanged);
            // 
            // grpTypeFilter
            // 
            resources.ApplyResources(this.grpTypeFilter, "grpTypeFilter");
            this.grpTypeFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.grpTypeFilter.Controls.Add(this.rbComponents);
            this.grpTypeFilter.Controls.Add(this.rbProducts);
            this.grpTypeFilter.Controls.Add(this.rbAll);
            this.grpTypeFilter.Name = "grpTypeFilter";
            this.grpTypeFilter.TabStop = false;
            // 
            // rbComponents
            // 
            resources.ApplyResources(this.rbComponents, "rbComponents");
            this.rbComponents.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbComponents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.rbComponents.Name = "rbComponents";
            this.rbComponents.UseVisualStyleBackColor = true;
            this.rbComponents.CheckedChanged += new System.EventHandler(this.FilterRadio_CheckedChanged);
            // 
            // rbProducts
            // 
            resources.ApplyResources(this.rbProducts, "rbProducts");
            this.rbProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.rbProducts.Name = "rbProducts";
            this.rbProducts.UseVisualStyleBackColor = true;
            this.rbProducts.CheckedChanged += new System.EventHandler(this.FilterRadio_CheckedChanged);
            // 
            // rbAll
            // 
            resources.ApplyResources(this.rbAll, "rbAll");
            this.rbAll.Checked = true;
            this.rbAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.rbAll.Name = "rbAll";
            this.rbAll.TabStop = true;
            this.rbAll.UseVisualStyleBackColor = true;
            this.rbAll.CheckedChanged += new System.EventHandler(this.FilterRadio_CheckedChanged);
            // 
            // cbLastPurchasePrice
            // 
            resources.ApplyResources(this.cbLastPurchasePrice, "cbLastPurchasePrice");
            this.cbLastPurchasePrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.cbLastPurchasePrice.Name = "cbLastPurchasePrice";
            this.cbLastPurchasePrice.UseVisualStyleBackColor = true;
            this.cbLastPurchasePrice.CheckedChanged += new System.EventHandler(this.cbLastPurchasePrice_CheckedChanged);
            // 
            // btnCustomSearch
            // 
            resources.ApplyResources(this.btnCustomSearch, "btnCustomSearch");
            this.btnCustomSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCustomSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomSearch.FlatAppearance.BorderSize = 0;
            this.btnCustomSearch.ForeColor = System.Drawing.Color.White;
            this.btnCustomSearch.Name = "btnCustomSearch";
            this.btnCustomSearch.UseVisualStyleBackColor = false;
            this.btnCustomSearch.Click += new System.EventHandler(this.btnCustomSearch_Click);
            // 
            // cbDate
            // 
            resources.ApplyResources(this.cbDate, "cbDate");
            this.cbDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.cbDate.Name = "cbDate";
            this.cbDate.UseVisualStyleBackColor = true;
            // 
            // dtpFrom
            // 
            resources.ApplyResources(this.dtpFrom, "dtpFrom");
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Name = "dtpFrom";
            // 
            // cmbStore
            // 
            resources.ApplyResources(this.cmbStore, "cmbStore");
            this.cmbStore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStore.FormattingEnabled = true;
            this.cmbStore.Name = "cmbStore";
            // 
            // txtSearch
            // 
            resources.ApplyResources(this.txtSearch, "txtSearch");
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.label6.Name = "label6";
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlFooter.Name = "pnlFooter";
            // 
            // FrmStoreValueManager
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.panel1);
            this.Name = "FrmStoreValueManager";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmStoreValueManager_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStoreValue)).EndInit();
            this.pnlSummary.ResumeLayout(false);
            this.pnlTotalCard.ResumeLayout(false);
            this.pnlTotalCard.PerformLayout();
            this.pnlCountCard.ResumeLayout(false);
            this.pnlCountCard.PerformLayout();
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            this.grpTypeFilter.ResumeLayout(false);
            this.grpTypeFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox2;
        private Label lblState;
        private Panel panel2;
        private Panel pnlFilters;
        private CheckBox cbStore;
        private GroupBox grpTypeFilter;
        private RadioButton rbComponents;
        private RadioButton rbProducts;
        private RadioButton rbAll;
        private CheckBox cbLastPurchasePrice;
        private Button btnCustomSearch;
        private CheckBox cbDate;
        private DateTimePicker dtpFrom;
        private ComboBox cmbStore;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label label6;
        private DataGridView dgvStoreValue;
        private Panel pnlSummary;
        private Panel pnlTotalCard;
        private TextBox txtEndTotal;
        private Label lblTotalTitle;
        private Panel pnlCountCard;
        private TextBox txtItemsCount;
        private Label lblCountTitle;
        private Panel pnlFooter;
        private ComboBox cmbBranches;
        private CheckBox cbBranch;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colBalance;
        private DataGridViewTextBoxColumn colPurchasePrice;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colStoreName;
        private DataGridViewTextBoxColumn colBranchName;
        private Button btnPrint;
    }
}