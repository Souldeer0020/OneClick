using System.Windows.Forms;

namespace OneClickPOS.EmployeeServices
{
    partial class FrmEmployeeReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEmployeeReport));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblState = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnEmployeeStatement = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.cbto = new System.Windows.Forms.CheckBox();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.cmbBranches = new System.Windows.Forms.ComboBox();
            this.cmbEmps = new System.Windows.Forms.ComboBox();
            this.cbFrom = new System.Windows.Forms.CheckBox();
            this.cbEmp = new System.Windows.Forms.CheckBox();
            this.btnCustomSearch = new System.Windows.Forms.Button();
            this.cbBranch = new System.Windows.Forms.CheckBox();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.dgvEmployees = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTotalDep = new System.Windows.Forms.Label();
            this.lblTotalCred = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbFaceBook = new System.Windows.Forms.LinkLabel();
            this.lbTwitter = new System.Windows.Forms.LinkLabel();
            this.lbInstagram = new System.Windows.Forms.LinkLabel();
            this.lblTotalBalance = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSearch
            // 
            resources.ApplyResources(this.txtSearch, "txtSearch");
            this.txtSearch.BackColor = System.Drawing.SystemColors.Info;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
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
            this.panel1.BackColor = System.Drawing.Color.White;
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
            this.panel2.Controls.Add(this.btnEmployeeStatement);
            this.panel2.Controls.Add(this.btnPrint);
            this.panel2.Controls.Add(this.btnSearch);
            this.panel2.Controls.Add(this.txtSearch);
            this.panel2.Controls.Add(this.panel6);
            this.panel2.Controls.Add(this.dgvEmployees);
            this.panel2.Name = "panel2";
            // 
            // btnEmployeeStatement
            // 
            resources.ApplyResources(this.btnEmployeeStatement, "btnEmployeeStatement");
            this.btnEmployeeStatement.BackColor = System.Drawing.SystemColors.Info;
            this.btnEmployeeStatement.FlatAppearance.BorderSize = 0;
            this.btnEmployeeStatement.Image = global::OneClickPOS.Properties.Resources.small_print;
            this.btnEmployeeStatement.Name = "btnEmployeeStatement";
            this.btnEmployeeStatement.UseVisualStyleBackColor = false;
            this.btnEmployeeStatement.Click += new System.EventHandler(this.btnEmployeeStatement_Click);
            // 
            // btnPrint
            // 
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.BackColor = System.Drawing.SystemColors.Info;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.Image = global::OneClickPOS.Properties.Resources.small_print;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // panel6
            // 
            resources.ApplyResources(this.panel6, "panel6");
            this.panel6.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel6.Controls.Add(this.cbto);
            this.panel6.Controls.Add(this.dateTimePickerTo);
            this.panel6.Controls.Add(this.cmbBranches);
            this.panel6.Controls.Add(this.cmbEmps);
            this.panel6.Controls.Add(this.cbFrom);
            this.panel6.Controls.Add(this.cbEmp);
            this.panel6.Controls.Add(this.btnCustomSearch);
            this.panel6.Controls.Add(this.cbBranch);
            this.panel6.Controls.Add(this.dateTimePickerFrom);
            this.panel6.Name = "panel6";
            // 
            // cbto
            // 
            resources.ApplyResources(this.cbto, "cbto");
            this.cbto.Name = "cbto";
            this.cbto.UseVisualStyleBackColor = true;
            // 
            // dateTimePickerTo
            // 
            resources.ApplyResources(this.dateTimePickerTo, "dateTimePickerTo");
            this.dateTimePickerTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            // 
            // cmbBranches
            // 
            resources.ApplyResources(this.cmbBranches, "cmbBranches");
            this.cmbBranches.DisplayMember = "branch_name";
            this.cmbBranches.FormattingEnabled = true;
            this.cmbBranches.Name = "cmbBranches";
            this.cmbBranches.ValueMember = "Id";
            this.cmbBranches.SelectedIndexChanged += new System.EventHandler(this.cmbBranches_SelectedIndexChanged);
            // 
            // cmbEmps
            // 
            resources.ApplyResources(this.cmbEmps, "cmbEmps");
            this.cmbEmps.FormattingEnabled = true;
            this.cmbEmps.Name = "cmbEmps";
            // 
            // cbFrom
            // 
            resources.ApplyResources(this.cbFrom, "cbFrom");
            this.cbFrom.Name = "cbFrom";
            this.cbFrom.UseVisualStyleBackColor = true;
            // 
            // cbEmp
            // 
            resources.ApplyResources(this.cbEmp, "cbEmp");
            this.cbEmp.Name = "cbEmp";
            this.cbEmp.UseVisualStyleBackColor = true;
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
            // cbBranch
            // 
            resources.ApplyResources(this.cbBranch, "cbBranch");
            this.cbBranch.Checked = true;
            this.cbBranch.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbBranch.ForeColor = System.Drawing.Color.Black;
            this.cbBranch.Name = "cbBranch";
            this.cbBranch.UseVisualStyleBackColor = true;
            this.cbBranch.CheckedChanged += new System.EventHandler(this.cbBranch_CheckedChanged);
            // 
            // dateTimePickerFrom
            // 
            resources.ApplyResources(this.dateTimePickerFrom, "dateTimePickerFrom");
            this.dateTimePickerFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
            // 
            // dgvEmployees
            // 
            resources.ApplyResources(this.dgvEmployees, "dgvEmployees");
            this.dgvEmployees.AllowUserToAddRows = false;
            this.dgvEmployees.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgvEmployees.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvEmployees.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvEmployees.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEmployees.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEmployees.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvEmployees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmployees.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id});
            this.dgvEmployees.Name = "dgvEmployees";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgvEmployees.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvEmployees.RowTemplate.Height = 32;
            this.dgvEmployees.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvEmployees_CellFormatting);
            this.dgvEmployees.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmployees_CellValueChanged);
            this.dgvEmployees.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvEmployees_CurrentCellDirtyStateChanged);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            resources.ApplyResources(this.Id, "Id");
            this.Id.Name = "Id";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // lblTotalDep
            // 
            resources.ApplyResources(this.lblTotalDep, "lblTotalDep");
            this.lblTotalDep.ForeColor = System.Drawing.Color.Black;
            this.lblTotalDep.Name = "lblTotalDep";
            // 
            // lblTotalCred
            // 
            resources.ApplyResources(this.lblTotalCred, "lblTotalCred");
            this.lblTotalCred.ForeColor = System.Drawing.Color.Black;
            this.lblTotalCred.Name = "lblTotalCred";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // lbFaceBook
            // 
            resources.ApplyResources(this.lbFaceBook, "lbFaceBook");
            this.lbFaceBook.ForeColor = System.Drawing.Color.Black;
            this.lbFaceBook.Image = global::OneClickPOS.Properties.Resources.facebook;
            this.lbFaceBook.Name = "lbFaceBook";
            // 
            // lbTwitter
            // 
            resources.ApplyResources(this.lbTwitter, "lbTwitter");
            this.lbTwitter.ForeColor = System.Drawing.Color.Black;
            this.lbTwitter.Image = global::OneClickPOS.Properties.Resources.twitter;
            this.lbTwitter.Name = "lbTwitter";
            // 
            // lbInstagram
            // 
            resources.ApplyResources(this.lbInstagram, "lbInstagram");
            this.lbInstagram.ForeColor = System.Drawing.Color.Black;
            this.lbInstagram.Image = global::OneClickPOS.Properties.Resources.instagram;
            this.lbInstagram.Name = "lbInstagram";
            // 
            // lblTotalBalance
            // 
            resources.ApplyResources(this.lblTotalBalance, "lblTotalBalance");
            this.lblTotalBalance.ForeColor = System.Drawing.Color.Black;
            this.lblTotalBalance.Name = "lblTotalBalance";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // FrmEmployeeReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblTotalDep);
            this.Controls.Add(this.lbFaceBook);
            this.Controls.Add(this.lbTwitter);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbInstagram);
            this.Controls.Add(this.lblTotalBalance);
            this.Controls.Add(this.lblTotalCred);
            this.Name = "FrmEmployeeReport";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmEmployeeReport_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtSearch;
        private Label lblState;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private Button btnSearch;
        private DataGridView dgvEmployees;
        private DataGridViewTextBoxColumn Id;
        private Label lblTotalCred;
        private Label label1;
        private Panel panel6;
        private Button btnCustomSearch;
        private ComboBox cmbEmps;
        private CheckBox cbEmp;
        private LinkLabel lbFaceBook;
        private LinkLabel lbTwitter;
        private LinkLabel lbInstagram;
        private ComboBox cmbBranches;
        private CheckBox cbBranch;
        private Label label3;
        private Label lblTotalDep;
        private DateTimePicker dateTimePickerFrom;
        private CheckBox cbFrom;
        private CheckBox cbto;
        private DateTimePicker dateTimePickerTo;
        private Label lblTotalBalance;
        private Label label4;
        private Button btnPrint;
        private Button btnEmployeeStatement;
    }
}