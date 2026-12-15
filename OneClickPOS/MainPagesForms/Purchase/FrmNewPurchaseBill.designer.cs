using System;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    partial class FrmNewPurchaseBill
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmNewPurchaseBill));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.CmbBranch = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtExtrnalNo = new Guna.UI.WinForms.GunaTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbStores = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbMenu = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.numPermissionNo = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.RichTextBox();
            this.GBMoneySAfes = new System.Windows.Forms.GroupBox();
            this.rdbVodaCash = new System.Windows.Forms.RadioButton();
            this.rdbInsta = new System.Windows.Forms.RadioButton();
            this.rdbMainSafe = new System.Windows.Forms.RadioButton();
            this.rdbOther = new System.Windows.Forms.RadioButton();
            this.cbUseMoneySafe = new System.Windows.Forms.CheckBox();
            this.cmbMoneySafe = new System.Windows.Forms.ComboBox();
            this.dgDetails = new System.Windows.Forms.DataGridView();
            this.barcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Namee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtQ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmbUnitId = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dgvtPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtDisPer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtDisVal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtTotalAfterDiscount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtVatPer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtVatValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtTotalAfterVat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvchIsItem = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvtNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsAddition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtOldUnitId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panelTotals = new System.Windows.Forms.Panel();
            this.btnNewOrder = new Guna.UI.WinForms.GunaAdvenceTileButton();
            this.btnOrder = new Guna.UI.WinForms.GunaAdvenceTileButton();
            this.txtPaid = new Guna.UI.WinForms.GunaTextBox();
            this.txtVatPercent = new Guna.UI.WinForms.GunaTextBox();
            this.txtFinal = new Guna.UI.WinForms.GunaTextBox();
            this.txtDiscountValue = new Guna.UI.WinForms.GunaTextBox();
            this.txtVatValue = new Guna.UI.WinForms.GunaTextBox();
            this.txtDiscountPercentage = new Guna.UI.WinForms.GunaTextBox();
            this.txtTotal = new Guna.UI.WinForms.GunaTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdpAagel = new System.Windows.Forms.RadioButton();
            this.rdbNakdy = new System.Windows.Forms.RadioButton();
            this.label306 = new System.Windows.Forms.Label();
            this.label305 = new System.Windows.Forms.Label();
            this.label302 = new System.Windows.Forms.Label();
            this.label304 = new System.Windows.Forms.Label();
            this.label300 = new System.Windows.Forms.Label();
            this.label301 = new System.Windows.Forms.Label();
            this.label298 = new System.Windows.Forms.Label();
            this.panel179 = new System.Windows.Forms.Panel();
            this.txtRest = new Guna.UI.WinForms.GunaTextBox();
            this.label299 = new System.Windows.Forms.Label();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.panel189 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.lstItems = new System.Windows.Forms.ListBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btnItemList = new System.Windows.Forms.Button();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.txtProduct = new Guna.UI.WinForms.GunaTextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.pictureBox180 = new System.Windows.Forms.PictureBox();
            this.txtBarcode = new Guna.UI.WinForms.GunaTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAddComponent = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.btnCategories = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.button37 = new System.Windows.Forms.Button();
            this.button38 = new System.Windows.Forms.Button();
            this.button36 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button31 = new System.Windows.Forms.Button();
            this.button19 = new System.Windows.Forms.Button();
            this.button20 = new System.Windows.Forms.Button();
            this.button21 = new System.Windows.Forms.Button();
            this.button22 = new System.Windows.Forms.Button();
            this.button23 = new System.Windows.Forms.Button();
            this.button24 = new System.Windows.Forms.Button();
            this.button25 = new System.Windows.Forms.Button();
            this.button26 = new System.Windows.Forms.Button();
            this.button27 = new System.Windows.Forms.Button();
            this.button28 = new System.Windows.Forms.Button();
            this.button29 = new System.Windows.Forms.Button();
            this.button30 = new System.Windows.Forms.Button();
            this.btnDeleteRow = new System.Windows.Forms.Button();
            this.cbAllowMultiNum = new System.Windows.Forms.CheckBox();
            this.rbChangePrice = new System.Windows.Forms.RadioButton();
            this.rbChangeQua = new System.Windows.Forms.RadioButton();
            this.btnAddVendor = new System.Windows.Forms.Button();
            this.cmbclients = new System.Windows.Forms.ComboBox();
            this.pictureBox182 = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel191 = new System.Windows.Forms.Panel();
            this.panelCategoriesList = new System.Windows.Forms.FlowLayoutPanel();
            this.gunaElipsePanel1 = new Guna.UI.WinForms.GunaElipsePanel();
            this.gunaButton3 = new Guna.UI.WinForms.GunaButton();
            this.PanelItemsMaster = new System.Windows.Forms.FlowLayoutPanel();
            this.gunaElipsePanel2 = new Guna.UI.WinForms.GunaElipsePanel();
            this.gunaButton2 = new Guna.UI.WinForms.GunaButton();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.gunaButton1 = new Guna.UI.WinForms.GunaButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.gbTakeaway = new System.Windows.Forms.GroupBox();
            this.label310 = new System.Windows.Forms.Label();
            this.txtSearch = new Guna.UI.WinForms.GunaTextBox();
            this.PanelNewCategories = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.gunaElipsePanel3 = new Guna.UI.WinForms.GunaElipsePanel();
            this.gunaButton4 = new Guna.UI.WinForms.GunaButton();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPermissionNo)).BeginInit();
            this.GBMoneySAfes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.panelTotals.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel179.SuspendLayout();
            this.panel189.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox180)).BeginInit();
            this.panel6.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox182)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel191.SuspendLayout();
            this.panelCategoriesList.SuspendLayout();
            this.gunaElipsePanel1.SuspendLayout();
            this.PanelItemsMaster.SuspendLayout();
            this.gunaElipsePanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel1.SuspendLayout();
            this.gbTakeaway.SuspendLayout();
            this.PanelNewCategories.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.gunaElipsePanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.CmbBranch);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.txtExtrnalNo);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.cmbStores);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.cmbMenu);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.numPermissionNo);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.dtpDate);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.txtNotes);
            this.panel2.Name = "panel2";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Name = "label11";
            // 
            // CmbBranch
            // 
            resources.ApplyResources(this.CmbBranch, "CmbBranch");
            this.CmbBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.CmbBranch.FormattingEnabled = true;
            this.CmbBranch.Name = "CmbBranch";
            this.CmbBranch.SelectedIndexChanged += new System.EventHandler(this.CmbBranch_SelectedIndexChanged);
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Name = "label10";
            // 
            // txtExtrnalNo
            // 
            resources.ApplyResources(this.txtExtrnalNo, "txtExtrnalNo");
            this.txtExtrnalNo.BaseColor = System.Drawing.Color.White;
            this.txtExtrnalNo.BorderColor = System.Drawing.Color.Silver;
            this.txtExtrnalNo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtExtrnalNo.FocusedBaseColor = System.Drawing.Color.White;
            this.txtExtrnalNo.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtExtrnalNo.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtExtrnalNo.Name = "txtExtrnalNo";
            this.txtExtrnalNo.PasswordChar = '\0';
            this.txtExtrnalNo.SelectedText = "";
            this.txtExtrnalNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Name = "label9";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Name = "label8";
            // 
            // cmbStores
            // 
            resources.ApplyResources(this.cmbStores, "cmbStores");
            this.cmbStores.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cmbStores.FormattingEnabled = true;
            this.cmbStores.Name = "cmbStores";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // cmbMenu
            // 
            resources.ApplyResources(this.cmbMenu, "cmbMenu");
            this.cmbMenu.FormattingEnabled = true;
            this.cmbMenu.Name = "cmbMenu";
            this.cmbMenu.SelectedIndexChanged += new System.EventHandler(this.cmbMenu_SelectedIndexChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // numPermissionNo
            // 
            resources.ApplyResources(this.numPermissionNo, "numPermissionNo");
            this.numPermissionNo.Maximum = new decimal(new int[] {
            -1530494976,
            232830,
            0,
            0});
            this.numPermissionNo.Name = "numPermissionNo";
            this.numPermissionNo.ReadOnly = true;
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Name = "label6";
            // 
            // dtpDate
            // 
            resources.ApplyResources(this.dtpDate, "dtpDate");
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Name = "dtpDate";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            // 
            // txtNotes
            // 
            resources.ApplyResources(this.txtNotes, "txtNotes");
            this.txtNotes.BackColor = System.Drawing.Color.White;
            this.txtNotes.Name = "txtNotes";
            // 
            // GBMoneySAfes
            // 
            resources.ApplyResources(this.GBMoneySAfes, "GBMoneySAfes");
            this.GBMoneySAfes.BackColor = System.Drawing.Color.Transparent;
            this.GBMoneySAfes.Controls.Add(this.rdbVodaCash);
            this.GBMoneySAfes.Controls.Add(this.rdbInsta);
            this.GBMoneySAfes.Controls.Add(this.rdbMainSafe);
            this.GBMoneySAfes.Controls.Add(this.rdbOther);
            this.GBMoneySAfes.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.GBMoneySAfes.ForeColor = System.Drawing.Color.Black;
            this.GBMoneySAfes.Name = "GBMoneySAfes";
            this.GBMoneySAfes.TabStop = false;
            // 
            // rdbVodaCash
            // 
            resources.ApplyResources(this.rdbVodaCash, "rdbVodaCash");
            this.rdbVodaCash.ForeColor = System.Drawing.Color.Black;
            this.rdbVodaCash.Name = "rdbVodaCash";
            this.rdbVodaCash.UseVisualStyleBackColor = true;
            this.rdbVodaCash.CheckedChanged += new System.EventHandler(this.rdbVodaCash_CheckedChanged);
            // 
            // rdbInsta
            // 
            resources.ApplyResources(this.rdbInsta, "rdbInsta");
            this.rdbInsta.ForeColor = System.Drawing.Color.Black;
            this.rdbInsta.Name = "rdbInsta";
            this.rdbInsta.UseVisualStyleBackColor = true;
            this.rdbInsta.CheckedChanged += new System.EventHandler(this.rdbInsta_CheckedChanged);
            // 
            // rdbMainSafe
            // 
            resources.ApplyResources(this.rdbMainSafe, "rdbMainSafe");
            this.rdbMainSafe.Checked = true;
            this.rdbMainSafe.ForeColor = System.Drawing.Color.Black;
            this.rdbMainSafe.Name = "rdbMainSafe";
            this.rdbMainSafe.TabStop = true;
            this.rdbMainSafe.UseVisualStyleBackColor = true;
            this.rdbMainSafe.CheckedChanged += new System.EventHandler(this.rdbMainSafe_CheckedChanged);
            // 
            // rdbOther
            // 
            resources.ApplyResources(this.rdbOther, "rdbOther");
            this.rdbOther.BackColor = System.Drawing.Color.Transparent;
            this.rdbOther.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbOther.ForeColor = System.Drawing.Color.Black;
            this.rdbOther.Name = "rdbOther";
            this.rdbOther.UseVisualStyleBackColor = false;
            this.rdbOther.CheckedChanged += new System.EventHandler(this.rdbOther_CheckedChanged);
            // 
            // cbUseMoneySafe
            // 
            resources.ApplyResources(this.cbUseMoneySafe, "cbUseMoneySafe");
            this.cbUseMoneySafe.ForeColor = System.Drawing.Color.Black;
            this.cbUseMoneySafe.Name = "cbUseMoneySafe";
            this.cbUseMoneySafe.UseVisualStyleBackColor = true;
            // 
            // cmbMoneySafe
            // 
            resources.ApplyResources(this.cmbMoneySafe, "cmbMoneySafe");
            this.cmbMoneySafe.BackColor = System.Drawing.Color.White;
            this.cmbMoneySafe.FormattingEnabled = true;
            this.cmbMoneySafe.Name = "cmbMoneySafe";
            // 
            // dgDetails
            // 
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.AllowUserToAddRows = false;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Cairo", 8.999999F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.barcode,
            this.Namee,
            this.dgvtQ,
            this.cmbUnitId,
            this.dgvtPrice,
            this.dgvtTotal,
            this.dgvtDisPer,
            this.dgvtDisVal,
            this.dgvtTotalAfterDiscount,
            this.dgvtVatPer,
            this.dgvtVatValue,
            this.dgvtTotalAfterVat,
            this.dgvchIsItem,
            this.dgvtNotes,
            this.IsAddition,
            this.dgvtOldUnitId});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Cairo", 8.999999F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgDetails.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgDetails.GridColor = System.Drawing.Color.DarkBlue;
            this.dgDetails.Name = "dgDetails";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Cairo", 8.999999F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgDetails.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgDetails.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgDetails.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgDetails.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgDetails_CellBeginEdit);
            this.dgDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEndEdit);
            this.dgDetails.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellValueChanged);
            this.dgDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgDetails_EditingControlShowing);
            this.dgDetails.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgDetails_RowsAdded);
            this.dgDetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgDetails_RowsRemoved);
            // 
            // barcode
            // 
            this.barcode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.barcode.DataPropertyName = "Id";
            resources.ApplyResources(this.barcode, "barcode");
            this.barcode.Name = "barcode";
            // 
            // Namee
            // 
            this.Namee.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Namee.DataPropertyName = "Name";
            resources.ApplyResources(this.Namee, "Namee");
            this.Namee.Name = "Namee";
            this.Namee.ReadOnly = true;
            // 
            // dgvtQ
            // 
            this.dgvtQ.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvtQ.DataPropertyName = "qua";
            resources.ApplyResources(this.dgvtQ, "dgvtQ");
            this.dgvtQ.Name = "dgvtQ";
            // 
            // cmbUnitId
            // 
            this.cmbUnitId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            this.cmbUnitId.DefaultCellStyle = dataGridViewCellStyle8;
            this.cmbUnitId.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.cmbUnitId.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.cmbUnitId, "cmbUnitId");
            this.cmbUnitId.Name = "cmbUnitId";
            // 
            // dgvtPrice
            // 
            this.dgvtPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            resources.ApplyResources(this.dgvtPrice, "dgvtPrice");
            this.dgvtPrice.Name = "dgvtPrice";
            // 
            // dgvtTotal
            // 
            this.dgvtTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            resources.ApplyResources(this.dgvtTotal, "dgvtTotal");
            this.dgvtTotal.Name = "dgvtTotal";
            // 
            // dgvtDisPer
            // 
            this.dgvtDisPer.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            resources.ApplyResources(this.dgvtDisPer, "dgvtDisPer");
            this.dgvtDisPer.Name = "dgvtDisPer";
            // 
            // dgvtDisVal
            // 
            this.dgvtDisVal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            resources.ApplyResources(this.dgvtDisVal, "dgvtDisVal");
            this.dgvtDisVal.Name = "dgvtDisVal";
            // 
            // dgvtTotalAfterDiscount
            // 
            this.dgvtTotalAfterDiscount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            resources.ApplyResources(this.dgvtTotalAfterDiscount, "dgvtTotalAfterDiscount");
            this.dgvtTotalAfterDiscount.Name = "dgvtTotalAfterDiscount";
            // 
            // dgvtVatPer
            // 
            resources.ApplyResources(this.dgvtVatPer, "dgvtVatPer");
            this.dgvtVatPer.Name = "dgvtVatPer";
            // 
            // dgvtVatValue
            // 
            resources.ApplyResources(this.dgvtVatValue, "dgvtVatValue");
            this.dgvtVatValue.Name = "dgvtVatValue";
            // 
            // dgvtTotalAfterVat
            // 
            this.dgvtTotalAfterVat.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            resources.ApplyResources(this.dgvtTotalAfterVat, "dgvtTotalAfterVat");
            this.dgvtTotalAfterVat.Name = "dgvtTotalAfterVat";
            // 
            // dgvchIsItem
            // 
            this.dgvchIsItem.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dgvchIsItem.FalseValue = "خامة";
            this.dgvchIsItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.dgvchIsItem, "dgvchIsItem");
            this.dgvchIsItem.Name = "dgvchIsItem";
            this.dgvchIsItem.TrueValue = "صنف";
            // 
            // dgvtNotes
            // 
            this.dgvtNotes.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            resources.ApplyResources(this.dgvtNotes, "dgvtNotes");
            this.dgvtNotes.Name = "dgvtNotes";
            // 
            // IsAddition
            // 
            resources.ApplyResources(this.IsAddition, "IsAddition");
            this.IsAddition.Name = "IsAddition";
            this.IsAddition.ReadOnly = true;
            // 
            // dgvtOldUnitId
            // 
            resources.ApplyResources(this.dgvtOldUnitId, "dgvtOldUnitId");
            this.dgvtOldUnitId.Name = "dgvtOldUnitId";
            // 
            // timer1
            // 
            this.timer1.Interval = 10;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // panelTotals
            // 
            resources.ApplyResources(this.panelTotals, "panelTotals");
            this.panelTotals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.panelTotals.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTotals.Controls.Add(this.btnNewOrder);
            this.panelTotals.Controls.Add(this.btnOrder);
            this.panelTotals.Controls.Add(this.txtPaid);
            this.panelTotals.Controls.Add(this.txtVatPercent);
            this.panelTotals.Controls.Add(this.txtFinal);
            this.panelTotals.Controls.Add(this.txtDiscountValue);
            this.panelTotals.Controls.Add(this.txtVatValue);
            this.panelTotals.Controls.Add(this.txtDiscountPercentage);
            this.panelTotals.Controls.Add(this.txtTotal);
            this.panelTotals.Controls.Add(this.cbUseMoneySafe);
            this.panelTotals.Controls.Add(this.GBMoneySAfes);
            this.panelTotals.Controls.Add(this.groupBox1);
            this.panelTotals.Controls.Add(this.label306);
            this.panelTotals.Controls.Add(this.label305);
            this.panelTotals.Controls.Add(this.label302);
            this.panelTotals.Controls.Add(this.cmbMoneySafe);
            this.panelTotals.Controls.Add(this.label304);
            this.panelTotals.Controls.Add(this.label300);
            this.panelTotals.Controls.Add(this.label301);
            this.panelTotals.Controls.Add(this.label298);
            this.panelTotals.Controls.Add(this.panel179);
            this.panelTotals.Controls.Add(this.label299);
            this.panelTotals.Name = "panelTotals";
            // 
            // btnNewOrder
            // 
            resources.ApplyResources(this.btnNewOrder, "btnNewOrder");
            this.btnNewOrder.AnimationHoverSpeed = 0.07F;
            this.btnNewOrder.AnimationSpeed = 0.03F;
            this.btnNewOrder.BackColor = System.Drawing.Color.Transparent;
            this.btnNewOrder.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnNewOrder.BorderColor = System.Drawing.Color.Lavender;
            this.btnNewOrder.CheckedBaseColor = System.Drawing.Color.Gray;
            this.btnNewOrder.CheckedBorderColor = System.Drawing.Color.Black;
            this.btnNewOrder.CheckedForeColor = System.Drawing.Color.White;
            this.btnNewOrder.CheckedImage = null;
            this.btnNewOrder.CheckedLineColor = System.Drawing.Color.DimGray;
            this.btnNewOrder.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnNewOrder.FocusedColor = System.Drawing.Color.Empty;
            this.btnNewOrder.ForeColor = System.Drawing.Color.Black;
            this.btnNewOrder.Image = ((System.Drawing.Image)(resources.GetObject("btnNewOrder.Image")));
            this.btnNewOrder.ImageSize = new System.Drawing.Size(25, 25);
            this.btnNewOrder.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnNewOrder.Name = "btnNewOrder";
            this.btnNewOrder.OnHoverBaseColor = System.Drawing.Color.Orange;
            this.btnNewOrder.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnNewOrder.OnHoverForeColor = System.Drawing.Color.White;
            this.btnNewOrder.OnHoverImage = null;
            this.btnNewOrder.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnNewOrder.OnPressedColor = System.Drawing.Color.Black;
            this.btnNewOrder.Radius = 5;
            this.btnNewOrder.Click += new System.EventHandler(this.btnNewOrder_Click);
            // 
            // btnOrder
            // 
            resources.ApplyResources(this.btnOrder, "btnOrder");
            this.btnOrder.AnimationHoverSpeed = 0.07F;
            this.btnOrder.AnimationSpeed = 0.03F;
            this.btnOrder.BackColor = System.Drawing.Color.Transparent;
            this.btnOrder.BaseColor = System.Drawing.Color.Azure;
            this.btnOrder.BorderColor = System.Drawing.Color.Lavender;
            this.btnOrder.CheckedBaseColor = System.Drawing.Color.Gray;
            this.btnOrder.CheckedBorderColor = System.Drawing.Color.Black;
            this.btnOrder.CheckedForeColor = System.Drawing.Color.White;
            this.btnOrder.CheckedImage = null;
            this.btnOrder.CheckedLineColor = System.Drawing.Color.DimGray;
            this.btnOrder.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnOrder.FocusedColor = System.Drawing.Color.Empty;
            this.btnOrder.ForeColor = System.Drawing.Color.Black;
            this.btnOrder.Image = ((System.Drawing.Image)(resources.GetObject("btnOrder.Image")));
            this.btnOrder.ImageSize = new System.Drawing.Size(25, 25);
            this.btnOrder.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.OnHoverBaseColor = System.Drawing.Color.Red;
            this.btnOrder.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnOrder.OnHoverForeColor = System.Drawing.Color.White;
            this.btnOrder.OnHoverImage = null;
            this.btnOrder.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.btnOrder.OnPressedColor = System.Drawing.Color.Black;
            this.btnOrder.Radius = 5;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // txtPaid
            // 
            resources.ApplyResources(this.txtPaid, "txtPaid");
            this.txtPaid.BackColor = System.Drawing.Color.Transparent;
            this.txtPaid.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtPaid.BorderColor = System.Drawing.Color.Silver;
            this.txtPaid.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPaid.FocusedBaseColor = System.Drawing.Color.White;
            this.txtPaid.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtPaid.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtPaid.ForeColor = System.Drawing.Color.Black;
            this.txtPaid.Name = "txtPaid";
            this.txtPaid.PasswordChar = '\0';
            this.txtPaid.Radius = 5;
            this.txtPaid.SelectedText = "";
            this.txtPaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPaid.TextChanged += new System.EventHandler(this.txtPaid_TextChanged);
            // 
            // txtVatPercent
            // 
            resources.ApplyResources(this.txtVatPercent, "txtVatPercent");
            this.txtVatPercent.BackColor = System.Drawing.Color.Transparent;
            this.txtVatPercent.BaseColor = System.Drawing.Color.White;
            this.txtVatPercent.BorderColor = System.Drawing.Color.Silver;
            this.txtVatPercent.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtVatPercent.FocusedBaseColor = System.Drawing.Color.White;
            this.txtVatPercent.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtVatPercent.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtVatPercent.ForeColor = System.Drawing.Color.Black;
            this.txtVatPercent.Name = "txtVatPercent";
            this.txtVatPercent.PasswordChar = '\0';
            this.txtVatPercent.Radius = 5;
            this.txtVatPercent.SelectedText = "";
            this.txtVatPercent.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtVatPercent.TextChanged += new System.EventHandler(this.txtVatPercent_TextChanged);
            this.txtVatPercent.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVatPercent_KeyDown);
            // 
            // txtFinal
            // 
            resources.ApplyResources(this.txtFinal, "txtFinal");
            this.txtFinal.BackColor = System.Drawing.Color.Transparent;
            this.txtFinal.BaseColor = System.Drawing.SystemColors.Info;
            this.txtFinal.BorderColor = System.Drawing.Color.Silver;
            this.txtFinal.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFinal.FocusedBaseColor = System.Drawing.Color.White;
            this.txtFinal.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtFinal.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtFinal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtFinal.Name = "txtFinal";
            this.txtFinal.PasswordChar = '\0';
            this.txtFinal.Radius = 5;
            this.txtFinal.ReadOnly = true;
            this.txtFinal.SelectedText = "";
            this.txtFinal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtDiscountValue
            // 
            resources.ApplyResources(this.txtDiscountValue, "txtDiscountValue");
            this.txtDiscountValue.BackColor = System.Drawing.Color.Transparent;
            this.txtDiscountValue.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtDiscountValue.BorderColor = System.Drawing.Color.Silver;
            this.txtDiscountValue.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDiscountValue.FocusedBaseColor = System.Drawing.Color.White;
            this.txtDiscountValue.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtDiscountValue.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtDiscountValue.ForeColor = System.Drawing.Color.Black;
            this.txtDiscountValue.Name = "txtDiscountValue";
            this.txtDiscountValue.PasswordChar = '\0';
            this.txtDiscountValue.Radius = 5;
            this.txtDiscountValue.SelectedText = "";
            this.txtDiscountValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDiscountValue.TextChanged += new System.EventHandler(this.txtDiscountValue_TextChanged);
            this.txtDiscountValue.DoubleClick += new System.EventHandler(this.txtDiscountPercentage_DoubleClick);
            this.txtDiscountValue.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDiscountValue_KeyDown);
            // 
            // txtVatValue
            // 
            resources.ApplyResources(this.txtVatValue, "txtVatValue");
            this.txtVatValue.BackColor = System.Drawing.Color.Transparent;
            this.txtVatValue.BaseColor = System.Drawing.Color.White;
            this.txtVatValue.BorderColor = System.Drawing.Color.Silver;
            this.txtVatValue.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtVatValue.FocusedBaseColor = System.Drawing.Color.White;
            this.txtVatValue.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtVatValue.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtVatValue.ForeColor = System.Drawing.Color.Black;
            this.txtVatValue.Name = "txtVatValue";
            this.txtVatValue.PasswordChar = '\0';
            this.txtVatValue.Radius = 5;
            this.txtVatValue.SelectedText = "";
            this.txtVatValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtVatValue.TextChanged += new System.EventHandler(this.txtVatValue_TextChanged);
            // 
            // txtDiscountPercentage
            // 
            resources.ApplyResources(this.txtDiscountPercentage, "txtDiscountPercentage");
            this.txtDiscountPercentage.BackColor = System.Drawing.Color.Transparent;
            this.txtDiscountPercentage.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtDiscountPercentage.BorderColor = System.Drawing.Color.Silver;
            this.txtDiscountPercentage.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDiscountPercentage.FocusedBaseColor = System.Drawing.Color.White;
            this.txtDiscountPercentage.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtDiscountPercentage.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtDiscountPercentage.ForeColor = System.Drawing.Color.Black;
            this.txtDiscountPercentage.Name = "txtDiscountPercentage";
            this.txtDiscountPercentage.PasswordChar = '\0';
            this.txtDiscountPercentage.Radius = 5;
            this.txtDiscountPercentage.SelectedText = "";
            this.txtDiscountPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDiscountPercentage.TextChanged += new System.EventHandler(this.txtDiscountPercentage_TextChanged);
            this.txtDiscountPercentage.DoubleClick += new System.EventHandler(this.txtDiscountPercentage_DoubleClick);
            this.txtDiscountPercentage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDiscountPercentage_KeyDown);
            // 
            // txtTotal
            // 
            resources.ApplyResources(this.txtTotal, "txtTotal");
            this.txtTotal.BackColor = System.Drawing.Color.Transparent;
            this.txtTotal.BaseColor = System.Drawing.Color.White;
            this.txtTotal.BorderColor = System.Drawing.Color.Silver;
            this.txtTotal.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTotal.FocusedBaseColor = System.Drawing.Color.White;
            this.txtTotal.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtTotal.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtTotal.ForeColor = System.Drawing.Color.Black;
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.PasswordChar = '\0';
            this.txtTotal.Radius = 5;
            this.txtTotal.SelectedText = "";
            this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox1
            // 
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.rdpAagel);
            this.groupBox1.Controls.Add(this.rdbNakdy);
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // rdpAagel
            // 
            resources.ApplyResources(this.rdpAagel, "rdpAagel");
            this.rdpAagel.ForeColor = System.Drawing.Color.Black;
            this.rdpAagel.Name = "rdpAagel";
            this.rdpAagel.UseVisualStyleBackColor = true;
            this.rdpAagel.CheckedChanged += new System.EventHandler(this.rdpAagel_CheckedChanged);
            // 
            // rdbNakdy
            // 
            resources.ApplyResources(this.rdbNakdy, "rdbNakdy");
            this.rdbNakdy.Checked = true;
            this.rdbNakdy.ForeColor = System.Drawing.Color.Black;
            this.rdbNakdy.Name = "rdbNakdy";
            this.rdbNakdy.TabStop = true;
            this.rdbNakdy.UseVisualStyleBackColor = true;
            this.rdbNakdy.CheckedChanged += new System.EventHandler(this.rdbNakdy_CheckedChanged);
            // 
            // label306
            // 
            resources.ApplyResources(this.label306, "label306");
            this.label306.BackColor = System.Drawing.Color.Transparent;
            this.label306.ForeColor = System.Drawing.Color.Black;
            this.label306.Name = "label306";
            this.label306.Tag = "Name";
            // 
            // label305
            // 
            resources.ApplyResources(this.label305, "label305");
            this.label305.BackColor = System.Drawing.Color.Transparent;
            this.label305.ForeColor = System.Drawing.Color.Black;
            this.label305.Name = "label305";
            this.label305.Tag = "Name";
            // 
            // label302
            // 
            resources.ApplyResources(this.label302, "label302");
            this.label302.BackColor = System.Drawing.Color.Transparent;
            this.label302.ForeColor = System.Drawing.Color.Black;
            this.label302.Name = "label302";
            this.label302.Tag = "Name";
            // 
            // label304
            // 
            resources.ApplyResources(this.label304, "label304");
            this.label304.BackColor = System.Drawing.Color.Transparent;
            this.label304.ForeColor = System.Drawing.Color.Black;
            this.label304.Name = "label304";
            this.label304.Tag = "Name";
            // 
            // label300
            // 
            resources.ApplyResources(this.label300, "label300");
            this.label300.BackColor = System.Drawing.Color.Transparent;
            this.label300.ForeColor = System.Drawing.Color.White;
            this.label300.Name = "label300";
            this.label300.Tag = "Name";
            // 
            // label301
            // 
            resources.ApplyResources(this.label301, "label301");
            this.label301.BackColor = System.Drawing.Color.Transparent;
            this.label301.ForeColor = System.Drawing.Color.Black;
            this.label301.Name = "label301";
            this.label301.Tag = "Name";
            // 
            // label298
            // 
            resources.ApplyResources(this.label298, "label298");
            this.label298.BackColor = System.Drawing.Color.Transparent;
            this.label298.ForeColor = System.Drawing.Color.Black;
            this.label298.Name = "label298";
            this.label298.Tag = "Name";
            // 
            // panel179
            // 
            resources.ApplyResources(this.panel179, "panel179");
            this.panel179.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel179.Controls.Add(this.txtRest);
            this.panel179.Name = "panel179";
            // 
            // txtRest
            // 
            resources.ApplyResources(this.txtRest, "txtRest");
            this.txtRest.BackColor = System.Drawing.Color.White;
            this.txtRest.BaseColor = System.Drawing.Color.White;
            this.txtRest.BorderColor = System.Drawing.Color.Silver;
            this.txtRest.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRest.FocusedBaseColor = System.Drawing.Color.White;
            this.txtRest.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtRest.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtRest.ForeColor = System.Drawing.Color.Maroon;
            this.txtRest.Name = "txtRest";
            this.txtRest.PasswordChar = '\0';
            this.txtRest.ReadOnly = true;
            this.txtRest.SelectedText = "";
            this.txtRest.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label299
            // 
            resources.ApplyResources(this.label299, "label299");
            this.label299.BackColor = System.Drawing.Color.Transparent;
            this.label299.ForeColor = System.Drawing.Color.Black;
            this.label299.Name = "label299";
            this.label299.Tag = "Name";
            // 
            // panel189
            // 
            resources.ApplyResources(this.panel189, "panel189");
            this.panel189.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(230)))), ((int)(((byte)(253)))));
            this.panel189.Controls.Add(this.tableLayoutPanel7);
            this.panel189.Name = "panel189";
            // 
            // tableLayoutPanel7
            // 
            resources.ApplyResources(this.tableLayoutPanel7, "tableLayoutPanel7");
            this.tableLayoutPanel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.tableLayoutPanel7.Controls.Add(this.panel7, 1, 1);
            this.tableLayoutPanel7.Controls.Add(this.panel5, 1, 0);
            this.tableLayoutPanel7.Controls.Add(this.panel6, 2, 0);
            this.tableLayoutPanel7.Controls.Add(this.panel4, 0, 0);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            // 
            // panel7
            // 
            resources.ApplyResources(this.panel7, "panel7");
            this.panel7.Controls.Add(this.lstItems);
            this.panel7.Controls.Add(this.dgDetails);
            this.panel7.Name = "panel7";
            // 
            // lstItems
            // 
            resources.ApplyResources(this.lstItems, "lstItems");
            this.lstItems.FormattingEnabled = true;
            this.lstItems.Name = "lstItems";
            this.lstItems.Click += new System.EventHandler(this.lstItems_Click);
            this.lstItems.VisibleChanged += new System.EventHandler(this.lstItems_VisibleChanged);
            this.lstItems.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lstItems_KeyDown);
            // 
            // panel5
            // 
            resources.ApplyResources(this.panel5, "panel5");
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.panel5.Controls.Add(this.btnItemList);
            this.panel5.Controls.Add(this.btnAddItem);
            this.panel5.Controls.Add(this.txtProduct);
            this.panel5.Controls.Add(this.label12);
            this.panel5.Controls.Add(this.pictureBox180);
            this.panel5.Controls.Add(this.txtBarcode);
            this.panel5.Controls.Add(this.label1);
            this.panel5.Controls.Add(this.btnAddComponent);
            this.panel5.Name = "panel5";
            // 
            // btnItemList
            // 
            resources.ApplyResources(this.btnItemList, "btnItemList");
            this.btnItemList.BackColor = System.Drawing.Color.Transparent;
            this.btnItemList.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnItemList.FlatAppearance.BorderSize = 0;
            this.btnItemList.ForeColor = System.Drawing.Color.White;
            this.btnItemList.Name = "btnItemList";
            this.btnItemList.UseVisualStyleBackColor = false;
            this.btnItemList.Click += new System.EventHandler(this.btnItemList_Click);
            // 
            // btnAddItem
            // 
            resources.ApplyResources(this.btnAddItem, "btnAddItem");
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnAddItem.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Image = global::OneClickPOS.Properties.Resources.Add;
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // txtProduct
            // 
            resources.ApplyResources(this.txtProduct, "txtProduct");
            this.txtProduct.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.txtProduct.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtProduct.BackColor = System.Drawing.Color.White;
            this.txtProduct.BaseColor = System.Drawing.Color.White;
            this.txtProduct.BorderColor = System.Drawing.Color.Silver;
            this.txtProduct.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtProduct.FocusedBaseColor = System.Drawing.Color.White;
            this.txtProduct.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtProduct.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.PasswordChar = '\0';
            this.txtProduct.SelectedText = "";
            this.txtProduct.TextChanged += new System.EventHandler(this.txtProduct_TextChanged);
            this.txtProduct.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtProduct_KeyDown);
            this.txtProduct.Leave += new System.EventHandler(this.txtProduct_Leave);
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Name = "label12";
            // 
            // pictureBox180
            // 
            resources.ApplyResources(this.pictureBox180, "pictureBox180");
            this.pictureBox180.Image = global::OneClickPOS.Properties.Resources.pngtree_vector_barcode_icon_png_image_4187162;
            this.pictureBox180.Name = "pictureBox180";
            this.pictureBox180.TabStop = false;
            // 
            // txtBarcode
            // 
            resources.ApplyResources(this.txtBarcode, "txtBarcode");
            this.txtBarcode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.txtBarcode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtBarcode.BackColor = System.Drawing.Color.White;
            this.txtBarcode.BaseColor = System.Drawing.Color.White;
            this.txtBarcode.BorderColor = System.Drawing.Color.Silver;
            this.txtBarcode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBarcode.FocusedBaseColor = System.Drawing.Color.White;
            this.txtBarcode.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtBarcode.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.PasswordChar = '\0';
            this.txtBarcode.SelectedText = "";
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // btnAddComponent
            // 
            resources.ApplyResources(this.btnAddComponent, "btnAddComponent");
            this.btnAddComponent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnAddComponent.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAddComponent.ForeColor = System.Drawing.Color.White;
            this.btnAddComponent.Image = global::OneClickPOS.Properties.Resources.Add;
            this.btnAddComponent.Name = "btnAddComponent";
            this.btnAddComponent.UseVisualStyleBackColor = false;
            this.btnAddComponent.Click += new System.EventHandler(this.btnAddComponent_Click);
            // 
            // panel6
            // 
            resources.ApplyResources(this.panel6, "panel6");
            this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.panel6.Controls.Add(this.btnCategories);
            this.panel6.Controls.Add(this.button4);
            this.panel6.Controls.Add(this.label7);
            this.panel6.Name = "panel6";
            this.tableLayoutPanel7.SetRowSpan(this.panel6, 2);
            // 
            // btnCategories
            // 
            resources.ApplyResources(this.btnCategories, "btnCategories");
            this.btnCategories.BackColor = System.Drawing.Color.Transparent;
            this.btnCategories.BackgroundImage = global::OneClickPOS.Properties.Resources.jk;
            this.btnCategories.FlatAppearance.BorderSize = 0;
            this.btnCategories.ForeColor = System.Drawing.Color.Black;
            this.btnCategories.Image = global::OneClickPOS.Properties.Resources.commodity_48px1;
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.UseVisualStyleBackColor = false;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // button4
            // 
            resources.ApplyResources(this.button4, "button4");
            this.button4.BackColor = System.Drawing.Color.Transparent;
            this.button4.BackgroundImage = global::OneClickPOS.Properties.Resources.jk;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.ForeColor = System.Drawing.Color.Black;
            this.button4.Image = global::OneClickPOS.Properties.Resources.tret;
            this.button4.Name = "button4";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click_2);
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.ForeColor = System.Drawing.Color.LightGray;
            this.label7.Name = "label7";
            this.label7.Tag = "Name";
            // 
            // panel4
            // 
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.panel4.Controls.Add(this.button37);
            this.panel4.Controls.Add(this.button38);
            this.panel4.Controls.Add(this.button36);
            this.panel4.Controls.Add(this.button9);
            this.panel4.Controls.Add(this.button31);
            this.panel4.Controls.Add(this.button19);
            this.panel4.Controls.Add(this.button20);
            this.panel4.Controls.Add(this.button21);
            this.panel4.Controls.Add(this.button22);
            this.panel4.Controls.Add(this.button23);
            this.panel4.Controls.Add(this.button24);
            this.panel4.Controls.Add(this.button25);
            this.panel4.Controls.Add(this.button26);
            this.panel4.Controls.Add(this.button27);
            this.panel4.Controls.Add(this.button28);
            this.panel4.Controls.Add(this.button29);
            this.panel4.Controls.Add(this.button30);
            this.panel4.Controls.Add(this.btnDeleteRow);
            this.panel4.Controls.Add(this.cbAllowMultiNum);
            this.panel4.Controls.Add(this.rbChangePrice);
            this.panel4.Controls.Add(this.rbChangeQua);
            this.panel4.Name = "panel4";
            this.tableLayoutPanel7.SetRowSpan(this.panel4, 2);
            // 
            // button37
            // 
            resources.ApplyResources(this.button37, "button37");
            this.button37.Name = "button37";
            this.button37.Tag = "0";
            this.button37.UseVisualStyleBackColor = true;
            this.button37.Click += new System.EventHandler(this.button21_Click);
            // 
            // button38
            // 
            resources.ApplyResources(this.button38, "button38");
            this.button38.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.button38.Name = "button38";
            this.button38.Tag = "C";
            this.button38.UseVisualStyleBackColor = false;
            this.button38.Click += new System.EventHandler(this.button21_Click);
            // 
            // button36
            // 
            resources.ApplyResources(this.button36, "button36");
            this.button36.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button36.Name = "button36";
            this.button36.Tag = ".";
            this.button36.UseVisualStyleBackColor = false;
            this.button36.Click += new System.EventHandler(this.button21_Click);
            // 
            // button9
            // 
            resources.ApplyResources(this.button9, "button9");
            this.button9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button9.Name = "button9";
            this.button9.Tag = "0.33";
            this.button9.UseVisualStyleBackColor = false;
            this.button9.Click += new System.EventHandler(this.button21_Click);
            // 
            // button31
            // 
            resources.ApplyResources(this.button31, "button31");
            this.button31.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.button31.Name = "button31";
            this.button31.Tag = "0.75";
            this.button31.UseVisualStyleBackColor = false;
            this.button31.Click += new System.EventHandler(this.button21_Click);
            // 
            // button19
            // 
            resources.ApplyResources(this.button19, "button19");
            this.button19.BackColor = System.Drawing.Color.Yellow;
            this.button19.Name = "button19";
            this.button19.Tag = "0.5";
            this.button19.UseVisualStyleBackColor = false;
            this.button19.Click += new System.EventHandler(this.button21_Click);
            // 
            // button20
            // 
            resources.ApplyResources(this.button20, "button20");
            this.button20.BackColor = System.Drawing.Color.Aqua;
            this.button20.Name = "button20";
            this.button20.Tag = "0.25";
            this.button20.UseVisualStyleBackColor = false;
            this.button20.Click += new System.EventHandler(this.button21_Click);
            // 
            // button21
            // 
            resources.ApplyResources(this.button21, "button21");
            this.button21.BackColor = System.Drawing.Color.AntiqueWhite;
            this.button21.Name = "button21";
            this.button21.Tag = "0.125";
            this.button21.UseVisualStyleBackColor = false;
            this.button21.Click += new System.EventHandler(this.button21_Click);
            // 
            // button22
            // 
            resources.ApplyResources(this.button22, "button22");
            this.button22.Name = "button22";
            this.button22.Tag = "1";
            this.button22.UseVisualStyleBackColor = true;
            this.button22.Click += new System.EventHandler(this.button21_Click);
            // 
            // button23
            // 
            resources.ApplyResources(this.button23, "button23");
            this.button23.Name = "button23";
            this.button23.Tag = "3";
            this.button23.UseVisualStyleBackColor = true;
            this.button23.Click += new System.EventHandler(this.button21_Click);
            // 
            // button24
            // 
            resources.ApplyResources(this.button24, "button24");
            this.button24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button24.Name = "button24";
            this.button24.Tag = "2";
            this.button24.UseVisualStyleBackColor = false;
            this.button24.Click += new System.EventHandler(this.button21_Click);
            // 
            // button25
            // 
            resources.ApplyResources(this.button25, "button25");
            this.button25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button25.Name = "button25";
            this.button25.Tag = "4";
            this.button25.UseVisualStyleBackColor = false;
            this.button25.Click += new System.EventHandler(this.button21_Click);
            // 
            // button26
            // 
            resources.ApplyResources(this.button26, "button26");
            this.button26.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button26.Name = "button26";
            this.button26.Tag = "6";
            this.button26.UseVisualStyleBackColor = false;
            this.button26.Click += new System.EventHandler(this.button21_Click);
            // 
            // button27
            // 
            resources.ApplyResources(this.button27, "button27");
            this.button27.Name = "button27";
            this.button27.Tag = "5";
            this.button27.UseVisualStyleBackColor = true;
            this.button27.Click += new System.EventHandler(this.button21_Click);
            // 
            // button28
            // 
            resources.ApplyResources(this.button28, "button28");
            this.button28.Name = "button28";
            this.button28.Tag = "7";
            this.button28.UseVisualStyleBackColor = true;
            this.button28.Click += new System.EventHandler(this.button21_Click);
            // 
            // button29
            // 
            resources.ApplyResources(this.button29, "button29");
            this.button29.Name = "button29";
            this.button29.Tag = "9";
            this.button29.UseVisualStyleBackColor = true;
            this.button29.Click += new System.EventHandler(this.button21_Click);
            // 
            // button30
            // 
            resources.ApplyResources(this.button30, "button30");
            this.button30.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button30.Name = "button30";
            this.button30.Tag = "8";
            this.button30.UseVisualStyleBackColor = false;
            this.button30.Click += new System.EventHandler(this.button21_Click);
            // 
            // btnDeleteRow
            // 
            resources.ApplyResources(this.btnDeleteRow, "btnDeleteRow");
            this.btnDeleteRow.BackColor = System.Drawing.SystemColors.MenuBar;
            this.btnDeleteRow.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnDeleteRow.ForeColor = System.Drawing.Color.GhostWhite;
            this.btnDeleteRow.Image = global::OneClickPOS.Properties.Resources.Closefile;
            this.btnDeleteRow.Name = "btnDeleteRow";
            this.btnDeleteRow.UseVisualStyleBackColor = false;
            this.btnDeleteRow.Click += new System.EventHandler(this.btnDeleteRow_Click_1);
            // 
            // cbAllowMultiNum
            // 
            resources.ApplyResources(this.cbAllowMultiNum, "cbAllowMultiNum");
            this.cbAllowMultiNum.ForeColor = System.Drawing.Color.Black;
            this.cbAllowMultiNum.Name = "cbAllowMultiNum";
            this.cbAllowMultiNum.UseVisualStyleBackColor = true;
            // 
            // rbChangePrice
            // 
            resources.ApplyResources(this.rbChangePrice, "rbChangePrice");
            this.rbChangePrice.ForeColor = System.Drawing.Color.Black;
            this.rbChangePrice.Name = "rbChangePrice";
            this.rbChangePrice.UseVisualStyleBackColor = true;
            this.rbChangePrice.CheckedChanged += new System.EventHandler(this.rbChangePrice_CheckedChanged);
            // 
            // rbChangeQua
            // 
            resources.ApplyResources(this.rbChangeQua, "rbChangeQua");
            this.rbChangeQua.Checked = true;
            this.rbChangeQua.ForeColor = System.Drawing.Color.Black;
            this.rbChangeQua.Name = "rbChangeQua";
            this.rbChangeQua.TabStop = true;
            this.rbChangeQua.UseVisualStyleBackColor = true;
            // 
            // btnAddVendor
            // 
            resources.ApplyResources(this.btnAddVendor, "btnAddVendor");
            this.btnAddVendor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnAddVendor.ForeColor = System.Drawing.Color.White;
            this.btnAddVendor.Name = "btnAddVendor";
            this.btnAddVendor.UseVisualStyleBackColor = false;
            this.btnAddVendor.Click += new System.EventHandler(this.btnAddVendor_Click);
            // 
            // cmbclients
            // 
            resources.ApplyResources(this.cmbclients, "cmbclients");
            this.cmbclients.BackColor = System.Drawing.SystemColors.Info;
            this.cmbclients.DisplayMember = "client_name";
            this.cmbclients.FormattingEnabled = true;
            this.cmbclients.Name = "cmbclients";
            this.cmbclients.ValueMember = "client_no";
            // 
            // pictureBox182
            // 
            resources.ApplyResources(this.pictureBox182, "pictureBox182");
            this.pictureBox182.Image = global::OneClickPOS.Properties.Resources.logistics_512;
            this.pictureBox182.Name = "pictureBox182";
            this.pictureBox182.TabStop = false;
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Controls.Add(this.panel191);
            this.panel3.Controls.Add(this.panel1);
            this.panel3.Controls.Add(this.PanelNewCategories);
            this.panel3.Name = "panel3";
            // 
            // panel191
            // 
            resources.ApplyResources(this.panel191, "panel191");
            this.panel191.BackColor = System.Drawing.SystemColors.Control;
            this.panel191.Controls.Add(this.panelCategoriesList);
            this.panel191.Controls.Add(this.PanelItemsMaster);
            this.panel191.Name = "panel191";
            // 
            // panelCategoriesList
            // 
            resources.ApplyResources(this.panelCategoriesList, "panelCategoriesList");
            this.panelCategoriesList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.panelCategoriesList.Controls.Add(this.gunaElipsePanel1);
            this.panelCategoriesList.Name = "panelCategoriesList";
            this.panelCategoriesList.MouseEnter += new System.EventHandler(this.panelCategoriesList_MouseEnter);
            // 
            // gunaElipsePanel1
            // 
            resources.ApplyResources(this.gunaElipsePanel1, "gunaElipsePanel1");
            this.gunaElipsePanel1.BackColor = System.Drawing.Color.Transparent;
            this.gunaElipsePanel1.BaseColor = System.Drawing.Color.White;
            this.gunaElipsePanel1.Controls.Add(this.gunaButton3);
            this.gunaElipsePanel1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gunaElipsePanel1.Name = "gunaElipsePanel1";
            this.gunaElipsePanel1.Tag = "Category";
            // 
            // gunaButton3
            // 
            resources.ApplyResources(this.gunaButton3, "gunaButton3");
            this.gunaButton3.AnimationHoverSpeed = 0.07F;
            this.gunaButton3.AnimationSpeed = 0.03F;
            this.gunaButton3.BackColor = System.Drawing.Color.Transparent;
            this.gunaButton3.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.gunaButton3.BorderColor = System.Drawing.Color.Black;
            this.gunaButton3.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaButton3.FocusedColor = System.Drawing.Color.Empty;
            this.gunaButton3.ForeColor = System.Drawing.Color.White;
            this.gunaButton3.Image = null;
            this.gunaButton3.ImageSize = new System.Drawing.Size(0, 0);
            this.gunaButton3.Name = "gunaButton3";
            this.gunaButton3.OnHoverBaseColor = System.Drawing.Color.Red;
            this.gunaButton3.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaButton3.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaButton3.OnHoverImage = null;
            this.gunaButton3.OnPressedColor = System.Drawing.Color.Black;
            this.gunaButton3.Radius = 6;
            this.gunaButton3.Tag = "CategoryName";
            this.gunaButton3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // PanelItemsMaster
            // 
            resources.ApplyResources(this.PanelItemsMaster, "PanelItemsMaster");
            this.PanelItemsMaster.BackColor = System.Drawing.SystemColors.Control;
            this.PanelItemsMaster.Controls.Add(this.gunaElipsePanel2);
            this.PanelItemsMaster.Name = "PanelItemsMaster";
            this.PanelItemsMaster.MouseEnter += new System.EventHandler(this.PanelItemsMaster_MouseEnter);
            // 
            // gunaElipsePanel2
            // 
            resources.ApplyResources(this.gunaElipsePanel2, "gunaElipsePanel2");
            this.gunaElipsePanel2.BackColor = System.Drawing.Color.Transparent;
            this.gunaElipsePanel2.BaseColor = System.Drawing.Color.White;
            this.gunaElipsePanel2.Controls.Add(this.gunaButton2);
            this.gunaElipsePanel2.Controls.Add(this.pictureBox2);
            this.gunaElipsePanel2.Controls.Add(this.gunaButton1);
            this.gunaElipsePanel2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gunaElipsePanel2.Name = "gunaElipsePanel2";
            this.gunaElipsePanel2.Tag = "Item";
            // 
            // gunaButton2
            // 
            resources.ApplyResources(this.gunaButton2, "gunaButton2");
            this.gunaButton2.AnimationHoverSpeed = 0.07F;
            this.gunaButton2.AnimationSpeed = 0.03F;
            this.gunaButton2.BackColor = System.Drawing.Color.Transparent;
            this.gunaButton2.BaseColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.gunaButton2.BorderColor = System.Drawing.Color.Black;
            this.gunaButton2.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaButton2.FocusedColor = System.Drawing.Color.Empty;
            this.gunaButton2.ForeColor = System.Drawing.Color.White;
            this.gunaButton2.Image = null;
            this.gunaButton2.ImageSize = new System.Drawing.Size(0, 0);
            this.gunaButton2.Name = "gunaButton2";
            this.gunaButton2.OnHoverBaseColor = System.Drawing.Color.Red;
            this.gunaButton2.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaButton2.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaButton2.OnHoverImage = null;
            this.gunaButton2.OnPressedColor = System.Drawing.Color.Black;
            this.gunaButton2.Radius = 6;
            this.gunaButton2.Tag = "Name";
            this.gunaButton2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pictureBox2
            // 
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Tag = "Pic";
            // 
            // gunaButton1
            // 
            resources.ApplyResources(this.gunaButton1, "gunaButton1");
            this.gunaButton1.AnimationHoverSpeed = 0.07F;
            this.gunaButton1.AnimationSpeed = 0.03F;
            this.gunaButton1.BackColor = System.Drawing.Color.Transparent;
            this.gunaButton1.BaseColor = System.Drawing.Color.White;
            this.gunaButton1.BorderColor = System.Drawing.Color.Black;
            this.gunaButton1.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaButton1.FocusedColor = System.Drawing.Color.Empty;
            this.gunaButton1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.gunaButton1.Image = null;
            this.gunaButton1.ImageSize = new System.Drawing.Size(0, 0);
            this.gunaButton1.Name = "gunaButton1";
            this.gunaButton1.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.gunaButton1.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaButton1.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaButton1.OnHoverImage = null;
            this.gunaButton1.OnPressedColor = System.Drawing.Color.Black;
            this.gunaButton1.Radius = 5;
            this.gunaButton1.Tag = "Price";
            this.gunaButton1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.gbTakeaway);
            this.panel1.Name = "panel1";
            // 
            // gbTakeaway
            // 
            resources.ApplyResources(this.gbTakeaway, "gbTakeaway");
            this.gbTakeaway.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.gbTakeaway.Controls.Add(this.label310);
            this.gbTakeaway.Controls.Add(this.btnAddVendor);
            this.gbTakeaway.Controls.Add(this.cmbclients);
            this.gbTakeaway.Controls.Add(this.label4);
            this.gbTakeaway.Controls.Add(this.pictureBox182);
            this.gbTakeaway.Controls.Add(this.txtSearch);
            this.gbTakeaway.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.gbTakeaway.Name = "gbTakeaway";
            this.gbTakeaway.TabStop = false;
            // 
            // label310
            // 
            resources.ApplyResources(this.label310, "label310");
            this.label310.BackColor = System.Drawing.Color.Transparent;
            this.label310.ForeColor = System.Drawing.Color.Black;
            this.label310.Name = "label310";
            // 
            // txtSearch
            // 
            resources.ApplyResources(this.txtSearch, "txtSearch");
            this.txtSearch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.txtSearch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtSearch.BackColor = System.Drawing.Color.White;
            this.txtSearch.BaseColor = System.Drawing.Color.White;
            this.txtSearch.BorderColor = System.Drawing.Color.Silver;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.FocusedBaseColor = System.Drawing.Color.White;
            this.txtSearch.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtSearch.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PasswordChar = '\0';
            this.txtSearch.SelectedText = "";
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // PanelNewCategories
            // 
            resources.ApplyResources(this.PanelNewCategories, "PanelNewCategories");
            this.PanelNewCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            this.PanelNewCategories.Controls.Add(this.flowLayoutPanel1);
            this.PanelNewCategories.Name = "PanelNewCategories";
            // 
            // flowLayoutPanel1
            // 
            resources.ApplyResources(this.flowLayoutPanel1, "flowLayoutPanel1");
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.flowLayoutPanel1.Controls.Add(this.gunaElipsePanel3);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            // 
            // gunaElipsePanel3
            // 
            resources.ApplyResources(this.gunaElipsePanel3, "gunaElipsePanel3");
            this.gunaElipsePanel3.BackColor = System.Drawing.Color.Transparent;
            this.gunaElipsePanel3.BaseColor = System.Drawing.Color.White;
            this.gunaElipsePanel3.Controls.Add(this.gunaButton4);
            this.gunaElipsePanel3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gunaElipsePanel3.Name = "gunaElipsePanel3";
            this.gunaElipsePanel3.Tag = "Category";
            // 
            // gunaButton4
            // 
            resources.ApplyResources(this.gunaButton4, "gunaButton4");
            this.gunaButton4.AnimationHoverSpeed = 0.07F;
            this.gunaButton4.AnimationSpeed = 0.03F;
            this.gunaButton4.BackColor = System.Drawing.Color.Transparent;
            this.gunaButton4.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.gunaButton4.BorderColor = System.Drawing.Color.Black;
            this.gunaButton4.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaButton4.FocusedColor = System.Drawing.Color.Empty;
            this.gunaButton4.ForeColor = System.Drawing.Color.White;
            this.gunaButton4.Image = null;
            this.gunaButton4.ImageSize = new System.Drawing.Size(0, 0);
            this.gunaButton4.Name = "gunaButton4";
            this.gunaButton4.OnHoverBaseColor = System.Drawing.Color.Red;
            this.gunaButton4.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaButton4.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaButton4.OnHoverImage = null;
            this.gunaButton4.OnPressedColor = System.Drawing.Color.Black;
            this.gunaButton4.Radius = 6;
            this.gunaButton4.Tag = "CategoryName";
            this.gunaButton4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // FrmNewPurchaseBill
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(241)))), ((int)(((byte)(241)))));
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel189);
            this.Controls.Add(this.panelTotals);
            this.Controls.Add(this.panel2);
            this.Name = "FrmNewPurchaseBill";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmNewPurchaseBill_FormClosing);
            this.Load += new System.EventHandler(this.FrmNewPurchaseBill_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPermissionNo)).EndInit();
            this.GBMoneySAfes.ResumeLayout(false);
            this.GBMoneySAfes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.panelTotals.ResumeLayout(false);
            this.panelTotals.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.panel179.ResumeLayout(false);
            this.panel189.ResumeLayout(false);
            this.tableLayoutPanel7.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox180)).EndInit();
            this.panel6.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox182)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel191.ResumeLayout(false);
            this.panelCategoriesList.ResumeLayout(false);
            this.gunaElipsePanel1.ResumeLayout(false);
            this.PanelItemsMaster.ResumeLayout(false);
            this.gunaElipsePanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.gbTakeaway.ResumeLayout(false);
            this.gbTakeaway.PerformLayout();
            this.PanelNewCategories.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.gunaElipsePanel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbStores;
        private System.Windows.Forms.Label label3;
        internal System.Windows.Forms.DataGridView dgDetails;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Panel panelTotals;
        private System.Windows.Forms.Label label306;
        private System.Windows.Forms.Label label305;
        private System.Windows.Forms.Label label302;
        private System.Windows.Forms.Label label304;
        private System.Windows.Forms.Label label300;
        private System.Windows.Forms.Label label301;
        private System.Windows.Forms.Label label299;
        private System.Windows.Forms.Label label298;
        private Guna.UI.WinForms.GunaTextBox txtFinal;
        private Guna.UI.WinForms.GunaTextBox txtVatValue;
        private Guna.UI.WinForms.GunaTextBox txtVatPercent;
        private Guna.UI.WinForms.GunaTextBox txtDiscountValue;
        private Guna.UI.WinForms.GunaTextBox txtDiscountPercentage;
        private System.Windows.Forms.Panel panel179;
        private Guna.UI.WinForms.GunaTextBox txtRest;
        private Guna.UI.WinForms.GunaTextBox txtPaid;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Panel panel189;
        private Guna.UI.WinForms.GunaTextBox txtBarcode;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Label label2;
        private Guna.UI.WinForms.GunaTextBox txtExtrnalNo;
        private System.Windows.Forms.NumericUpDown numPermissionNo;
        private System.Windows.Forms.ComboBox cmbMenu;
        private System.Windows.Forms.Button btnAddVendor;
        internal System.Windows.Forms.ComboBox cmbclients;
        private System.Windows.Forms.PictureBox pictureBox182;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel191;
        private System.Windows.Forms.FlowLayoutPanel panelCategoriesList;
        private Guna.UI.WinForms.GunaElipsePanel gunaElipsePanel1;
        private System.Windows.Forms.FlowLayoutPanel PanelItemsMaster;
        private Guna.UI.WinForms.GunaElipsePanel gunaElipsePanel2;
        private Guna.UI.WinForms.GunaButton gunaButton2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private Guna.UI.WinForms.GunaButton gunaButton1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox gbTakeaway;
        private System.Windows.Forms.Panel PanelNewCategories;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private Guna.UI.WinForms.GunaElipsePanel gunaElipsePanel3;
        private Guna.UI.WinForms.GunaButton gunaButton4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnDeleteRow;
        private System.Windows.Forms.CheckBox cbAllowMultiNum;
        private System.Windows.Forms.RadioButton rbChangePrice;
        private System.Windows.Forms.RadioButton rbChangeQua;
        private System.Windows.Forms.Button button37;
        private System.Windows.Forms.Button button38;
        private System.Windows.Forms.Button button36;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button31;
        private System.Windows.Forms.Button button19;
        private System.Windows.Forms.Button button20;
        private System.Windows.Forms.Button button21;
        private System.Windows.Forms.Button button22;
        private System.Windows.Forms.Button button23;
        private System.Windows.Forms.Button button24;
        private System.Windows.Forms.Button button25;
        private System.Windows.Forms.Button button26;
        private System.Windows.Forms.Button button27;
        private System.Windows.Forms.Button button28;
        private System.Windows.Forms.Button button29;
        private System.Windows.Forms.Button button30;
        private Guna.UI.WinForms.GunaButton gunaButton3;
        private System.Windows.Forms.Label label310;
        private Guna.UI.WinForms.GunaTextBox txtSearch;
        private System.Windows.Forms.PictureBox pictureBox180;
        private System.Windows.Forms.ComboBox CmbBranch;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbMoneySafe;
        private System.Windows.Forms.CheckBox cbUseMoneySafe;
        private System.Windows.Forms.GroupBox GBMoneySAfes;
        private System.Windows.Forms.RadioButton rdbVodaCash;
        private System.Windows.Forms.RadioButton rdbInsta;
        private System.Windows.Forms.RadioButton rdbMainSafe;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdpAagel;
        private System.Windows.Forms.RadioButton rdbNakdy;
        private Guna.UI.WinForms.GunaTextBox txtTotal;
        private Guna.UI.WinForms.GunaAdvenceTileButton btnOrder;
        private Guna.UI.WinForms.GunaAdvenceTileButton btnNewOrder;
        private System.Windows.Forms.RichTextBox txtNotes;
        private System.Windows.Forms.Label label11;
        private Guna.UI.WinForms.GunaTextBox txtProduct;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnAddComponent;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnItemList;
        private System.Windows.Forms.ListBox lstItems;
        private System.Windows.Forms.RadioButton rdbOther;
        private DataGridViewTextBoxColumn barcode;
        private DataGridViewTextBoxColumn Namee;
        private DataGridViewTextBoxColumn dgvtQ;
        private DataGridViewComboBoxColumn cmbUnitId;
        private DataGridViewTextBoxColumn dgvtPrice;
        private DataGridViewTextBoxColumn dgvtTotal;
        private DataGridViewTextBoxColumn dgvtDisPer;
        private DataGridViewTextBoxColumn dgvtDisVal;
        private DataGridViewTextBoxColumn dgvtTotalAfterDiscount;
        private DataGridViewTextBoxColumn dgvtVatPer;
        private DataGridViewTextBoxColumn dgvtVatValue;
        private DataGridViewTextBoxColumn dgvtTotalAfterVat;
        private DataGridViewCheckBoxColumn dgvchIsItem;
        private DataGridViewTextBoxColumn dgvtNotes;
        private DataGridViewTextBoxColumn IsAddition;
        private DataGridViewTextBoxColumn dgvtOldUnitId;
    }
}