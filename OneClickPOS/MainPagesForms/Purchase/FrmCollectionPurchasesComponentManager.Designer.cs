using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    partial class FrmCollectionPurchasesComponentManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCollectionPurchasesComponentManager));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblState = new System.Windows.Forms.Label();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.CBBranch = new System.Windows.Forms.CheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.cmbStores = new System.Windows.Forms.ComboBox();
            this.CBStore = new System.Windows.Forms.CheckBox();
            this.cbUseSmallPaper = new System.Windows.Forms.CheckBox();
            this.cmbCategories = new System.Windows.Forms.ComboBox();
            this.CBCategory = new System.Windows.Forms.CheckBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.cmbSessions = new System.Windows.Forms.ComboBox();
            this.CBSession = new System.Windows.Forms.CheckBox();
            this.cbdatesession = new System.Windows.Forms.CheckBox();
            this.dtpsession = new System.Windows.Forms.DateTimePicker();
            this.CBDateTo = new System.Windows.Forms.CheckBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.CBDateFrom = new System.Windows.Forms.CheckBox();
            this.btnCustomSearch = new System.Windows.Forms.Button();
            this.txtTotalDiscount = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTotalQ = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtInTotal = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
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
            this.CBBranch.Name = "CBBranch";
            this.CBBranch.UseVisualStyleBackColor = true;
            this.CBBranch.CheckedChanged += new System.EventHandler(this.CBBranch_CheckedChanged);
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.btnSearch);
            this.panel2.Controls.Add(this.txtSearch);
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Name = "panel2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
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
            this.dataGridView1.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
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
            this.Id});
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
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.cmbStores);
            this.panel3.Controls.Add(this.CBStore);
            this.panel3.Controls.Add(this.cbUseSmallPaper);
            this.panel3.Controls.Add(this.cmbCategories);
            this.panel3.Controls.Add(this.CBCategory);
            this.panel3.Controls.Add(this.btnPrint);
            this.panel3.Controls.Add(this.cmbSessions);
            this.panel3.Controls.Add(this.CBSession);
            this.panel3.Controls.Add(this.cbdatesession);
            this.panel3.Controls.Add(this.dtpsession);
            this.panel3.Controls.Add(this.CBDateTo);
            this.panel3.Controls.Add(this.dtpTo);
            this.panel3.Controls.Add(this.dtpFrom);
            this.panel3.Controls.Add(this.CBDateFrom);
            this.panel3.Controls.Add(this.btnCustomSearch);
            this.panel3.Name = "panel3";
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
            // cbUseSmallPaper
            // 
            resources.ApplyResources(this.cbUseSmallPaper, "cbUseSmallPaper");
            this.cbUseSmallPaper.Name = "cbUseSmallPaper";
            this.cbUseSmallPaper.UseVisualStyleBackColor = true;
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
            // cbdatesession
            // 
            resources.ApplyResources(this.cbdatesession, "cbdatesession");
            this.cbdatesession.Name = "cbdatesession";
            this.cbdatesession.UseVisualStyleBackColor = true;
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
            // txtTotalDiscount
            // 
            resources.ApplyResources(this.txtTotalDiscount, "txtTotalDiscount");
            this.txtTotalDiscount.BackColor = System.Drawing.Color.White;
            this.txtTotalDiscount.Name = "txtTotalDiscount";
            this.txtTotalDiscount.ReadOnly = true;
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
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
            // FrmCollectionPurchasesComponentManager
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.txtTotalDiscount);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTotalQ);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtInTotal);
            this.Name = "FrmCollectionPurchasesComponentManager";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmCollectionPurchasesComponentManager_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox2;
        private Label lblState;
        private Panel panel2;
        private Button btnSearch;
        private TextBox txtSearch;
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
        private Button btnPrint;
        private CheckBox CBCategory;
        private ComboBox cmbCategories;
        private CheckBox cbUseSmallPaper;
        private TextBox txtTotalQ;
        private Label label2;
        private TextBox txtTotalDiscount;
        private Label label5;
        private CheckBox cbdatesession;
        private DateTimePicker dtpsession;
        private Label label1;
        private DataGridViewTextBoxColumn Id;
        private ComboBox cmbStores;
        private CheckBox CBStore;
    }
}