using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    partial class FrmSessionsManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSessionsManager));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblState = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.cmbBranches = new System.Windows.Forms.ComboBox();
            this.cbBranch = new System.Windows.Forms.CheckBox();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.btnSalesSession = new System.Windows.Forms.Button();
            this.cmbCasher = new System.Windows.Forms.ComboBox();
            this.btnPrintSelectedSession = new System.Windows.Forms.Button();
            this.CBCasher = new System.Windows.Forms.CheckBox();
            this.btnSessionDetails = new System.Windows.Forms.Button();
            this.numNoTo = new System.Windows.Forms.NumericUpDown();
            this.numNoFrom = new System.Windows.Forms.NumericUpDown();
            this.btnSearch = new System.Windows.Forms.Button();
            this.CBNoTo = new System.Windows.Forms.CheckBox();
            this.CBDateTo = new System.Windows.Forms.CheckBox();
            this.CBNoFrom = new System.Windows.Forms.CheckBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.CBDateFrom = new System.Windows.Forms.CheckBox();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRowCount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRecalculateFinalValue = new System.Windows.Forms.Button();
            this.btnEditOpenBalance = new System.Windows.Forms.Button();
            this.btnEditActualValue = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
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
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.lblState);
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Name = "panel1";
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
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.dgvDetails);
            this.panel2.Name = "panel2";
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Controls.Add(this.cbBranch);
            this.panel3.Controls.Add(this.btnPrintReport);
            this.panel3.Controls.Add(this.btnSalesSession);
            this.panel3.Controls.Add(this.cmbCasher);
            this.panel3.Controls.Add(this.btnPrintSelectedSession);
            this.panel3.Controls.Add(this.CBCasher);
            this.panel3.Controls.Add(this.btnSessionDetails);
            this.panel3.Controls.Add(this.numNoTo);
            this.panel3.Controls.Add(this.numNoFrom);
            this.panel3.Controls.Add(this.btnSearch);
            this.panel3.Controls.Add(this.CBNoTo);
            this.panel3.Controls.Add(this.CBDateTo);
            this.panel3.Controls.Add(this.CBNoFrom);
            this.panel3.Controls.Add(this.dtpTo);
            this.panel3.Controls.Add(this.dtpFrom);
            this.panel3.Controls.Add(this.CBDateFrom);
            this.panel3.Controls.Add(this.cmbBranches);
            this.panel3.Name = "panel3";
            // 
            // cmbBranches
            // 
            resources.ApplyResources(this.cmbBranches, "cmbBranches");
            this.cmbBranches.FormattingEnabled = true;
            this.cmbBranches.Name = "cmbBranches";
            // 
            // cbBranch
            // 
            resources.ApplyResources(this.cbBranch, "cbBranch");
            this.cbBranch.Checked = true;
            this.cbBranch.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbBranch.Name = "cbBranch";
            this.cbBranch.UseVisualStyleBackColor = true;
            // 
            // btnPrintReport
            // 
            resources.ApplyResources(this.btnPrintReport, "btnPrintReport");
            this.btnPrintReport.BackColor = System.Drawing.Color.White;
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // btnSalesSession
            // 
            resources.ApplyResources(this.btnSalesSession, "btnSalesSession");
            this.btnSalesSession.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSalesSession.ForeColor = System.Drawing.Color.Black;
            this.btnSalesSession.Name = "btnSalesSession";
            this.btnSalesSession.UseVisualStyleBackColor = false;
            this.btnSalesSession.Click += new System.EventHandler(this.btnSalesSession_Click);
            // 
            // cmbCasher
            // 
            resources.ApplyResources(this.cmbCasher, "cmbCasher");
            this.cmbCasher.FormattingEnabled = true;
            this.cmbCasher.Name = "cmbCasher";
            // 
            // btnPrintSelectedSession
            // 
            resources.ApplyResources(this.btnPrintSelectedSession, "btnPrintSelectedSession");
            this.btnPrintSelectedSession.BackColor = System.Drawing.Color.Beige;
            this.btnPrintSelectedSession.ForeColor = System.Drawing.Color.Black;
            this.btnPrintSelectedSession.Image = global::OneClickPOS.Properties.Resources.Icon_Print;
            this.btnPrintSelectedSession.Name = "btnPrintSelectedSession";
            this.btnPrintSelectedSession.UseVisualStyleBackColor = false;
            this.btnPrintSelectedSession.Click += new System.EventHandler(this.btnPrintSelectedSession_Click);
            // 
            // CBCasher
            // 
            resources.ApplyResources(this.CBCasher, "CBCasher");
            this.CBCasher.Name = "CBCasher";
            this.CBCasher.UseVisualStyleBackColor = true;
            // 
            // btnSessionDetails
            // 
            resources.ApplyResources(this.btnSessionDetails, "btnSessionDetails");
            this.btnSessionDetails.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnSessionDetails.ForeColor = System.Drawing.Color.White;
            this.btnSessionDetails.Name = "btnSessionDetails";
            this.btnSessionDetails.UseVisualStyleBackColor = false;
            this.btnSessionDetails.Click += new System.EventHandler(this.btnSessionDetails_Click);
            // 
            // numNoTo
            // 
            resources.ApplyResources(this.numNoTo, "numNoTo");
            this.numNoTo.Maximum = new decimal(new int[] {
            -1981284352,
            -1966660860,
            0,
            0});
            this.numNoTo.Name = "numNoTo";
            // 
            // numNoFrom
            // 
            resources.ApplyResources(this.numNoFrom, "numNoFrom");
            this.numNoFrom.Maximum = new decimal(new int[] {
            -1981284352,
            -1966660860,
            0,
            0});
            this.numNoFrom.Name = "numNoFrom";
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.BackColor = System.Drawing.Color.White;
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnSearch.Image = global::OneClickPOS.Properties.Resources.Icon_Search;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // CBNoTo
            // 
            resources.ApplyResources(this.CBNoTo, "CBNoTo");
            this.CBNoTo.Name = "CBNoTo";
            this.CBNoTo.UseVisualStyleBackColor = true;
            // 
            // CBDateTo
            // 
            resources.ApplyResources(this.CBDateTo, "CBDateTo");
            this.CBDateTo.Name = "CBDateTo";
            this.CBDateTo.UseVisualStyleBackColor = true;
            // 
            // CBNoFrom
            // 
            resources.ApplyResources(this.CBNoFrom, "CBNoFrom");
            this.CBNoFrom.Name = "CBNoFrom";
            this.CBNoFrom.UseVisualStyleBackColor = true;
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
            // dgvDetails
            // 
            resources.ApplyResources(this.dgvDetails, "dgvDetails");
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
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
            this.Id});
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgvDetails.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvDetails.RowTemplate.Height = 30;
            // 
            // Id
            // 
            this.Id.DataPropertyName = "CasherSessionId";
            resources.ApplyResources(this.Id, "Id");
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            // 
            // lblRowCount
            // 
            resources.ApplyResources(this.lblRowCount, "lblRowCount");
            this.lblRowCount.ForeColor = System.Drawing.Color.Black;
            this.lblRowCount.Name = "lblRowCount";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // btnRecalculateFinalValue
            // 
            resources.ApplyResources(this.btnRecalculateFinalValue, "btnRecalculateFinalValue");
            this.btnRecalculateFinalValue.BackColor = System.Drawing.Color.Red;
            this.btnRecalculateFinalValue.ForeColor = System.Drawing.Color.White;
            this.btnRecalculateFinalValue.Name = "btnRecalculateFinalValue";
            this.btnRecalculateFinalValue.UseVisualStyleBackColor = false;
            this.btnRecalculateFinalValue.Click += new System.EventHandler(this.btnRecalculateFinalValue_Click);
            // 
            // btnEditOpenBalance
            // 
            resources.ApplyResources(this.btnEditOpenBalance, "btnEditOpenBalance");
            this.btnEditOpenBalance.BackColor = System.Drawing.Color.DarkCyan;
            this.btnEditOpenBalance.ForeColor = System.Drawing.Color.White;
            this.btnEditOpenBalance.Name = "btnEditOpenBalance";
            this.btnEditOpenBalance.UseVisualStyleBackColor = false;
            this.btnEditOpenBalance.Click += new System.EventHandler(this.btnEditOpenBalance_Click);
            // 
            // btnEditActualValue
            // 
            resources.ApplyResources(this.btnEditActualValue, "btnEditActualValue");
            this.btnEditActualValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnEditActualValue.ForeColor = System.Drawing.Color.White;
            this.btnEditActualValue.Name = "btnEditActualValue";
            this.btnEditActualValue.UseVisualStyleBackColor = false;
            this.btnEditActualValue.Click += new System.EventHandler(this.btnEditActualValue_Click);
            // 
            // FrmSessionsManager
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnRecalculateFinalValue);
            this.Controls.Add(this.lblRowCount);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnEditActualValue);
            this.Controls.Add(this.btnEditOpenBalance);
            this.Name = "FrmSessionsManager";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmSessionsManager_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Label lblState;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private Label lblRowCount;
        private Label label1;
        private CheckBox CBCasher;
        private ComboBox cmbCasher;
        private Panel panel3;
        private Button btnSearch;
        private CheckBox CBDateTo;
        private DateTimePicker dtpTo;
        private DateTimePicker dtpFrom;
        private CheckBox CBDateFrom;
        private NumericUpDown numNoTo;
        private NumericUpDown numNoFrom;
        private CheckBox CBNoTo;
        private CheckBox CBNoFrom;
        private Button btnSessionDetails;
        private Button btnPrintReport;
        private Button btnPrintSelectedSession;
        private DataGridView dgvDetails;
        private Button btnSalesSession;
        private Button btnRecalculateFinalValue;
        private Button btnEditOpenBalance;
        private Button btnEditActualValue;
        private DataGridViewTextBoxColumn Id;
        private ComboBox cmbBranches;
        private CheckBox cbBranch;
    }
}