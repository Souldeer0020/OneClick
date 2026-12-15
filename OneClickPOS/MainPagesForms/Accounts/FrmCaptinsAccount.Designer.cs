using System.Windows.Forms;

namespace OneClickPOS.Accounts
{
    partial class FrmCaptinsAccount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCaptinsAccount));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblState = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.CBBranch = new System.Windows.Forms.CheckBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnSearch2 = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.rdbSelectSession = new System.Windows.Forms.RadioButton();
            this.cmbSessions = new System.Windows.Forms.ComboBox();
            this.rdbCurrentSession = new System.Windows.Forms.RadioButton();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnShowReport2 = new System.Windows.Forms.Button();
            this.chToDate = new System.Windows.Forms.CheckBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.chFromDate = new System.Windows.Forms.CheckBox();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBillNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colService = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFinal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCash = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVisa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BranchName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbCaptin = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Total = new System.Windows.Forms.Label();
            this.lblDeliveryCost = new System.Windows.Forms.Label();
            this.lblBillTotal = new System.Windows.Forms.Label();
            this.lblRowCount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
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
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.cmbBranch);
            this.panel1.Controls.Add(this.CBBranch);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.lblState);
            resources.ApplyResources(this.panel1, "panel1");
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
            this.pictureBox1.BackgroundImage = global::OneClickPOS.Properties.Resources.loooooogo;
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.tabControl1);
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Name = "panel2";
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
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.btnSearch2);
            this.tabPage1.Controls.Add(this.btnPrint);
            this.tabPage1.Controls.Add(this.rdbSelectSession);
            this.tabPage1.Controls.Add(this.cmbSessions);
            this.tabPage1.Controls.Add(this.rdbCurrentSession);
            resources.ApplyResources(this.tabPage1, "tabPage1");
            this.tabPage1.Name = "tabPage1";
            // 
            // btnSearch2
            // 
            resources.ApplyResources(this.btnSearch2, "btnSearch2");
            this.btnSearch2.BackColor = System.Drawing.Color.White;
            this.btnSearch2.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnSearch2.Image = global::OneClickPOS.Properties.Resources.Icon_Search;
            this.btnSearch2.Name = "btnSearch2";
            this.btnSearch2.UseVisualStyleBackColor = false;
            this.btnSearch2.Click += new System.EventHandler(this.btnSearch_Click);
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
            this.tabPage2.BackColor = System.Drawing.Color.White;
            this.tabPage2.Controls.Add(this.btnSearch);
            this.tabPage2.Controls.Add(this.btnShowReport2);
            this.tabPage2.Controls.Add(this.chToDate);
            this.tabPage2.Controls.Add(this.dtpTo);
            this.tabPage2.Controls.Add(this.chFromDate);
            this.tabPage2.Controls.Add(this.dtpFrom);
            resources.ApplyResources(this.tabPage2, "tabPage2");
            this.tabPage2.Name = "tabPage2";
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
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dataGridView1, "dataGridView1");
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
            this.colBillNo,
            this.colDate,
            this.colTime,
            this.colTable,
            this.colService,
            this.colFinal,
            this.colCash,
            this.colVisa,
            this.BranchName});
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            resources.ApplyResources(this.Id, "Id");
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            // 
            // colBillNo
            // 
            this.colBillNo.DataPropertyName = "Count";
            resources.ApplyResources(this.colBillNo, "colBillNo");
            this.colBillNo.Name = "colBillNo";
            this.colBillNo.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.DataPropertyName = "Date";
            resources.ApplyResources(this.colDate, "colDate");
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colTime
            // 
            this.colTime.DataPropertyName = "BillTime";
            resources.ApplyResources(this.colTime, "colTime");
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            // 
            // colTable
            // 
            this.colTable.DataPropertyName = "TableNumber";
            resources.ApplyResources(this.colTable, "colTable");
            this.colTable.Name = "colTable";
            this.colTable.ReadOnly = true;
            // 
            // colService
            // 
            this.colService.DataPropertyName = "Service";
            resources.ApplyResources(this.colService, "colService");
            this.colService.Name = "colService";
            this.colService.ReadOnly = true;
            // 
            // colFinal
            // 
            this.colFinal.DataPropertyName = "FinalValue";
            resources.ApplyResources(this.colFinal, "colFinal");
            this.colFinal.Name = "colFinal";
            this.colFinal.ReadOnly = true;
            // 
            // colCash
            // 
            this.colCash.DataPropertyName = "CashPaid";
            resources.ApplyResources(this.colCash, "colCash");
            this.colCash.Name = "colCash";
            this.colCash.ReadOnly = true;
            // 
            // colVisa
            // 
            this.colVisa.DataPropertyName = "VisaPaid";
            resources.ApplyResources(this.colVisa, "colVisa");
            this.colVisa.Name = "colVisa";
            this.colVisa.ReadOnly = true;
            // 
            // BranchName
            // 
            this.BranchName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.BranchName.DataPropertyName = "BranchName";
            resources.ApplyResources(this.BranchName, "BranchName");
            this.BranchName.Name = "BranchName";
            this.BranchName.ReadOnly = true;
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.cmbCaptin);
            this.panel3.Name = "panel3";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Name = "label7";
            // 
            // cmbCaptin
            // 
            resources.ApplyResources(this.cmbCaptin, "cmbCaptin");
            this.cmbCaptin.BackColor = System.Drawing.Color.White;
            this.cmbCaptin.FormattingEnabled = true;
            this.cmbCaptin.Name = "cmbCaptin";
            this.cmbCaptin.SelectedIndexChanged += new System.EventHandler(this.cmbCaptin_SelectedIndexChanged);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label3.Name = "label3";
            // 
            // Total
            // 
            resources.ApplyResources(this.Total, "Total");
            this.Total.BackColor = System.Drawing.Color.Transparent;
            this.Total.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Total.Name = "Total";
            // 
            // lblDeliveryCost
            // 
            resources.ApplyResources(this.lblDeliveryCost, "lblDeliveryCost");
            this.lblDeliveryCost.BackColor = System.Drawing.Color.Transparent;
            this.lblDeliveryCost.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblDeliveryCost.ForeColor = System.Drawing.Color.Black;
            this.lblDeliveryCost.Name = "lblDeliveryCost";
            // 
            // lblBillTotal
            // 
            resources.ApplyResources(this.lblBillTotal, "lblBillTotal");
            this.lblBillTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblBillTotal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblBillTotal.ForeColor = System.Drawing.Color.Black;
            this.lblBillTotal.Name = "lblBillTotal";
            // 
            // lblRowCount
            // 
            resources.ApplyResources(this.lblRowCount, "lblRowCount");
            this.lblRowCount.BackColor = System.Drawing.Color.Transparent;
            this.lblRowCount.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblRowCount.ForeColor = System.Drawing.Color.Black;
            this.lblRowCount.Name = "lblRowCount";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // FrmCaptinsAccount
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            resources.ApplyResources(this, "$this");
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblDeliveryCost);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Total);
            this.Controls.Add(this.lblRowCount);
            this.Controls.Add(this.lblBillTotal);
            this.Name = "FrmCaptinsAccount";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmCaptinsAccount_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Label lblState;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private DataGridView dataGridView1;
        private Label label1;
        private ComboBox cmbCaptin;
        private Label label7;
        private ComboBox cmbSessions;
        private DateTimePicker dtpTo;
        private DateTimePicker dtpFrom;
        private Label Total;
        private CheckBox chToDate;
        private CheckBox chFromDate;
        private Label label3;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private RadioButton rdbSelectSession;
        private RadioButton rdbCurrentSession;
        private TabPage tabPage2;
        private PictureBox pictureBox1;
        private Label lblDeliveryCost;
        private Label lblBillTotal;
        private Label lblRowCount;
        private Button btnPrint;
        private Button btnShowReport2;
        private Button btnSearch;
        private ComboBox cmbBranch;
        private CheckBox CBBranch;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn colBillNo;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colTable;
        private DataGridViewTextBoxColumn colService;
        private DataGridViewTextBoxColumn colFinal;
        private DataGridViewTextBoxColumn colCash;
        private DataGridViewTextBoxColumn colVisa;
        private DataGridViewTextBoxColumn BranchName;
        private Button btnSearch2;
    }
}