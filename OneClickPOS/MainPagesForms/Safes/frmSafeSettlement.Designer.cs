namespace OneClickPOS.Safes
{
    partial class frmSafeSettlement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSafeSettlement));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.cmbMainSafe = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnAddSafe = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.cbToDate = new System.Windows.Forms.CheckBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnAllSafes = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblTotalCurrentAmount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvtId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtSafeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtRealBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtDecrease = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtIncrease = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // dgvDetails
            // 
            resources.ApplyResources(this.dgvDetails, "dgvDetails");
            this.dgvDetails.AllowUserToAddRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.Blue;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvDetails.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvtId,
            this.dgvtNo,
            this.dgvtSafeName,
            this.dgvtBalance,
            this.dgvtRealBalance,
            this.dgvtDecrease,
            this.dgvtIncrease});
            this.dgvDetails.GridColor = System.Drawing.Color.White;
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Bold);
            this.dgvDetails.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvDetails.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvDetails.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Calibri", 12.25F, System.Drawing.FontStyle.Bold);
            this.dgvDetails.RowTemplate.Height = 30;
            this.dgvDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetails_CellEndEdit);
            // 
            // cmbMainSafe
            // 
            resources.ApplyResources(this.cmbMainSafe, "cmbMainSafe");
            this.cmbMainSafe.BackColor = System.Drawing.Color.White;
            this.cmbMainSafe.FormattingEnabled = true;
            this.cmbMainSafe.Name = "cmbMainSafe";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Image = global::OneClickPOS.Properties.Resources.Icon_Search;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnAddSafe
            // 
            resources.ApplyResources(this.btnAddSafe, "btnAddSafe");
            this.btnAddSafe.BackColor = System.Drawing.Color.Black;
            this.btnAddSafe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnAddSafe.Image = global::OneClickPOS.Properties.Resources.Add2;
            this.btnAddSafe.Name = "btnAddSafe";
            this.btnAddSafe.UseVisualStyleBackColor = false;
            this.btnAddSafe.Click += new System.EventHandler(this.btnAddSafe_Click);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.dtpTo);
            this.panel1.Controls.Add(this.cbToDate);
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.btnAllSafes);
            this.panel1.Controls.Add(this.cmbMainSafe);
            this.panel1.Controls.Add(this.btnAddSafe);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Name = "panel1";
            // 
            // dtpTo
            // 
            resources.ApplyResources(this.dtpTo, "dtpTo");
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.ValueChanged += new System.EventHandler(this.dtpTo_ValueChanged);
            // 
            // cbToDate
            // 
            resources.ApplyResources(this.cbToDate, "cbToDate");
            this.cbToDate.Name = "cbToDate";
            this.cbToDate.UseVisualStyleBackColor = true;
            this.cbToDate.CheckedChanged += new System.EventHandler(this.cbToDate_CheckedChanged);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCancel.Image = global::OneClickPOS.Properties.Resources.Icon_Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSave.Image = global::OneClickPOS.Properties.Resources.Icon_Save;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnAllSafes
            // 
            resources.ApplyResources(this.btnAllSafes, "btnAllSafes");
            this.btnAllSafes.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnAllSafes.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAllSafes.Name = "btnAllSafes";
            this.btnAllSafes.UseVisualStyleBackColor = false;
            this.btnAllSafes.Click += new System.EventHandler(this.btnLoadAllSafes_Click);
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Controls.Add(this.dgvDetails);
            this.panel2.Name = "panel2";
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Controls.Add(this.lblTotalCurrentAmount);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Name = "panel3";
            // 
            // lblTotalCurrentAmount
            // 
            resources.ApplyResources(this.lblTotalCurrentAmount, "lblTotalCurrentAmount");
            this.lblTotalCurrentAmount.Name = "lblTotalCurrentAmount";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // dgvtId
            // 
            this.dgvtId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dgvtId.DataPropertyName = "Id";
            resources.ApplyResources(this.dgvtId, "dgvtId");
            this.dgvtId.Name = "dgvtId";
            // 
            // dgvtNo
            // 
            resources.ApplyResources(this.dgvtNo, "dgvtNo");
            this.dgvtNo.Name = "dgvtNo";
            this.dgvtNo.ReadOnly = true;
            // 
            // dgvtSafeName
            // 
            this.dgvtSafeName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            resources.ApplyResources(this.dgvtSafeName, "dgvtSafeName");
            this.dgvtSafeName.Name = "dgvtSafeName";
            this.dgvtSafeName.ReadOnly = true;
            // 
            // dgvtBalance
            // 
            this.dgvtBalance.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            resources.ApplyResources(this.dgvtBalance, "dgvtBalance");
            this.dgvtBalance.Name = "dgvtBalance";
            this.dgvtBalance.ReadOnly = true;
            // 
            // dgvtRealBalance
            // 
            this.dgvtRealBalance.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            resources.ApplyResources(this.dgvtRealBalance, "dgvtRealBalance");
            this.dgvtRealBalance.Name = "dgvtRealBalance";
            // 
            // dgvtDecrease
            // 
            this.dgvtDecrease.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            resources.ApplyResources(this.dgvtDecrease, "dgvtDecrease");
            this.dgvtDecrease.Name = "dgvtDecrease";
            this.dgvtDecrease.ReadOnly = true;
            // 
            // dgvtIncrease
            // 
            this.dgvtIncrease.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            resources.ApplyResources(this.dgvtIncrease, "dgvtIncrease");
            this.dgvtIncrease.Name = "dgvtIncrease";
            this.dgvtIncrease.ReadOnly = true;
            // 
            // frmSafeSettlement
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnSearch);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.KeyPreview = true;
            this.Name = "frmSafeSettlement";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvDetails;
        private System.Windows.Forms.ComboBox cmbMainSafe;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnAddSafe;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnAllSafes;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.CheckBox cbToDate;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblTotalCurrentAmount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtSafeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtBalance;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtRealBalance;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtDecrease;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtIncrease;
    }
}