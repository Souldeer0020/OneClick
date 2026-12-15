using System.Windows.Forms;

namespace OneClickPOS.Customrs
{
    partial class FrmPaymentCustomersManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPaymentCustomersManager));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblState = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnFirst = new System.Windows.Forms.Button();
            this.lblLastPage = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCurrentPage = new System.Windows.Forms.Label();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnLastPage = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrintBoon = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.numNoTo = new System.Windows.Forms.NumericUpDown();
            this.numNoFrom = new System.Windows.Forms.NumericUpDown();
            this.CBNoTo = new System.Windows.Forms.CheckBox();
            this.CBNoFrom = new System.Windows.Forms.CheckBox();
            this.cmbCasher = new System.Windows.Forms.ComboBox();
            this.btnCustomSearch = new System.Windows.Forms.Button();
            this.CBCasher = new System.Windows.Forms.CheckBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClientName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaidto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceived = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSession = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRowCount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbFaceBook = new System.Windows.Forms.LinkLabel();
            this.lbTwitter = new System.Windows.Forms.LinkLabel();
            this.lbInstagram = new System.Windows.Forms.LinkLabel();
            this.lblTotalReceived = new System.Windows.Forms.Label();
            this.lbltotalpayment = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSearch
            // 
            resources.ApplyResources(this.txtSearch, "txtSearch");
            this.txtSearch.BackColor = System.Drawing.SystemColors.Info;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // btnEdit
            // 
            resources.ApplyResources(this.btnEdit, "btnEdit");
            this.btnEdit.BackColor = System.Drawing.Color.Transparent;
            this.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnEdit.Image = global::OneClickPOS.Properties.Resources.Icon_Edit;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnAdd
            // 
            resources.ApplyResources(this.btnAdd, "btnAdd");
            this.btnAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnAdd.Image = global::OneClickPOS.Properties.Resources.Icon_Add;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            resources.ApplyResources(this.btnDelete, "btnDelete");
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnDelete.Image = global::OneClickPOS.Properties.Resources._911;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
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
            this.panel1.Controls.Add(this.lblState);
            this.panel1.Controls.Add(this.pictureBox2);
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
            this.panel2.Controls.Add(this.btnFirst);
            this.panel2.Controls.Add(this.lblLastPage);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.lblCurrentPage);
            this.panel2.Controls.Add(this.btnPrevious);
            this.panel2.Controls.Add(this.btnLastPage);
            this.panel2.Controls.Add(this.btnNext);
            this.panel2.Controls.Add(this.btnPrintBoon);
            this.panel2.Controls.Add(this.btnPrint);
            this.panel2.Controls.Add(this.btnSearch);
            this.panel2.Controls.Add(this.txtSearch);
            this.panel2.Controls.Add(this.btnAdd);
            this.panel2.Controls.Add(this.panel6);
            this.panel2.Controls.Add(this.btnEdit);
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Controls.Add(this.btnDelete);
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
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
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
            // btnPrintBoon
            // 
            resources.ApplyResources(this.btnPrintBoon, "btnPrintBoon");
            this.btnPrintBoon.BackColor = System.Drawing.Color.Transparent;
            this.btnPrintBoon.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnPrintBoon.FlatAppearance.BorderSize = 0;
            this.btnPrintBoon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnPrintBoon.Image = global::OneClickPOS.Properties.Resources.mobile_payment;
            this.btnPrintBoon.Name = "btnPrintBoon";
            this.btnPrintBoon.UseVisualStyleBackColor = false;
            this.btnPrintBoon.Click += new System.EventHandler(this.btnPrintBoon_Click);
            // 
            // btnPrint
            // 
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.BackColor = System.Drawing.Color.Transparent;
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnPrint.Image = global::OneClickPOS.Properties.Resources.Icon_Print;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // panel6
            // 
            resources.ApplyResources(this.panel6, "panel6");
            this.panel6.BackColor = System.Drawing.Color.White;
            this.panel6.Controls.Add(this.numNoTo);
            this.panel6.Controls.Add(this.numNoFrom);
            this.panel6.Controls.Add(this.CBNoTo);
            this.panel6.Controls.Add(this.CBNoFrom);
            this.panel6.Controls.Add(this.cmbCasher);
            this.panel6.Controls.Add(this.btnCustomSearch);
            this.panel6.Controls.Add(this.CBCasher);
            this.panel6.Name = "panel6";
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
            // cmbCasher
            // 
            resources.ApplyResources(this.cmbCasher, "cmbCasher");
            this.cmbCasher.FormattingEnabled = true;
            this.cmbCasher.Name = "cmbCasher";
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
            // CBCasher
            // 
            resources.ApplyResources(this.CBCasher, "CBCasher");
            this.CBCasher.Name = "CBCasher";
            this.CBCasher.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            resources.ApplyResources(this.dataGridView1, "dataGridView1");
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.colNo,
            this.colClientName,
            this.colPaidto,
            this.colReceived,
            this.colDate,
            this.colUser,
            this.colSession,
            this.colNotes});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle10;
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
            // colClientName
            // 
            this.colClientName.DataPropertyName = "ClientName";
            resources.ApplyResources(this.colClientName, "colClientName");
            this.colClientName.Name = "colClientName";
            this.colClientName.ReadOnly = true;
            // 
            // colPaidto
            // 
            this.colPaidto.DataPropertyName = "Paidto";
            resources.ApplyResources(this.colPaidto, "colPaidto");
            this.colPaidto.Name = "colPaidto";
            this.colPaidto.ReadOnly = true;
            // 
            // colReceived
            // 
            this.colReceived.DataPropertyName = "RecievedFrom";
            resources.ApplyResources(this.colReceived, "colReceived");
            this.colReceived.Name = "colReceived";
            this.colReceived.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.DataPropertyName = "DateTime";
            resources.ApplyResources(this.colDate, "colDate");
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colUser
            // 
            this.colUser.DataPropertyName = "UserName";
            resources.ApplyResources(this.colUser, "colUser");
            this.colUser.Name = "colUser";
            this.colUser.ReadOnly = true;
            // 
            // colSession
            // 
            this.colSession.DataPropertyName = "SessionNo";
            resources.ApplyResources(this.colSession, "colSession");
            this.colSession.Name = "colSession";
            this.colSession.ReadOnly = true;
            // 
            // colNotes
            // 
            this.colNotes.DataPropertyName = "Notes";
            resources.ApplyResources(this.colNotes, "colNotes");
            this.colNotes.Name = "colNotes";
            this.colNotes.ReadOnly = true;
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
            // lblTotalReceived
            // 
            resources.ApplyResources(this.lblTotalReceived, "lblTotalReceived");
            this.lblTotalReceived.ForeColor = System.Drawing.Color.Black;
            this.lblTotalReceived.Name = "lblTotalReceived";
            // 
            // lbltotalpayment
            // 
            resources.ApplyResources(this.lbltotalpayment, "lbltotalpayment");
            this.lbltotalpayment.ForeColor = System.Drawing.Color.Black;
            this.lbltotalpayment.Name = "lbltotalpayment";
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
            // FrmPaymentCustomersManager
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblTotalReceived);
            this.Controls.Add(this.lbltotalpayment);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbFaceBook);
            this.Controls.Add(this.lbTwitter);
            this.Controls.Add(this.lbInstagram);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblRowCount);
            this.Name = "FrmPaymentCustomersManager";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmPaymentCustomersManager_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private Label lblState;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private Button btnSearch;
        private DataGridView dataGridView1;
        private Label lblRowCount;
        private Label label1;
        private Panel panel6;
        private Button btnCustomSearch;
        private CheckBox CBCasher;
        private ComboBox cmbCasher;
        private NumericUpDown numNoTo;
        private NumericUpDown numNoFrom;
        private CheckBox CBNoTo;
        private CheckBox CBNoFrom;
        private Button btnPrint;
        private Button btnFirst;
        private Label lblLastPage;
        private Label label2;
        private Label lblCurrentPage;
        private Button btnPrevious;
        private Button btnLastPage;
        private Button btnNext;
        private LinkLabel lbFaceBook;
        private LinkLabel lbTwitter;
        private LinkLabel lbInstagram;
        private Label lblTotalReceived;
        private Label lbltotalpayment;
        private Label label5;
        private Label label4;
        private Button btnPrintBoon;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colClientName;
        private DataGridViewTextBoxColumn colPaidto;
        private DataGridViewTextBoxColumn colReceived;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colUser;
        private DataGridViewTextBoxColumn colSession;
        private DataGridViewTextBoxColumn colNotes;
    }
}