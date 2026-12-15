namespace OneClickPOS.PlayStation
{
    partial class FrmRoomsViewer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRoomsViewer));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label51 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.cmbTableCategories = new System.Windows.Forms.ComboBox();
            this.lblState = new System.Windows.Forms.Label();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label41 = new System.Windows.Forms.Label();
            this.label40 = new System.Windows.Forms.Label();
            this.lblAvailable = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.lblAllTables = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.btnSetting = new System.Windows.Forms.Button();
            this.lblUnAvailable = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.pnlChangTable = new System.Windows.Forms.Panel();
            this.cmbTables = new System.Windows.Forms.ComboBox();
            this.label34 = new System.Windows.Forms.Label();
            this.btnSaveChangeDevice = new System.Windows.Forms.Button();
            this.btnCloseDeviceNoPanel = new System.Windows.Forms.Button();
            this.pnlDeviceOptions = new System.Windows.Forms.Panel();
            this.btnAddNewItemToBill = new System.Windows.Forms.Button();
            this.btnAddChequeToOtherTable = new System.Windows.Forms.Button();
            this.btnEnterPersonCountOnDevice = new System.Windows.Forms.Button();
            this.btnPrintChequeWithoutFinshOrder = new System.Windows.Forms.Button();
            this.btnChangeDevice = new System.Windows.Forms.Button();
            this.btnPrintChequeWithFinshOrder = new System.Windows.Forms.Button();
            this.btnSplitCheque = new System.Windows.Forms.Button();
            this.panel21 = new System.Windows.Forms.Panel();
            this.label38 = new System.Windows.Forms.Label();
            this.btnCloseDeviceOptionsPanel = new System.Windows.Forms.Button();
            this.PnlPersonCount = new System.Windows.Forms.Panel();
            this.numPersonCount = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.btnClosePersonCountPanel = new System.Windows.Forms.Button();
            this.btnSavePersonCount = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel30 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lbFaceBook = new System.Windows.Forms.LinkLabel();
            this.lbTwitter = new System.Windows.Forms.LinkLabel();
            this.lbInstagram = new System.Windows.Forms.LinkLabel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            this.pnlChangTable.SuspendLayout();
            this.pnlDeviceOptions.SuspendLayout();
            this.panel21.SuspendLayout();
            this.PnlPersonCount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPersonCount)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel30.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.label51);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.cmbTableCategories);
            this.panel1.Controls.Add(this.lblState);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Name = "panel1";
            // 
            // label51
            // 
            resources.ApplyResources(this.label51, "label51");
            this.label51.ForeColor = System.Drawing.Color.Black;
            this.label51.Name = "label51";
            // 
            // pictureBox2
            // 
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.Image = global::OneClickPOS.Properties.Resources.loooooogo;
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            // 
            // cmbTableCategories
            // 
            resources.ApplyResources(this.cmbTableCategories, "cmbTableCategories");
            this.cmbTableCategories.BackColor = System.Drawing.SystemColors.Info;
            this.cmbTableCategories.FormattingEnabled = true;
            this.cmbTableCategories.Name = "cmbTableCategories";
            this.cmbTableCategories.SelectedIndexChanged += new System.EventHandler(this.cmbTableCategories_SelectedIndexChanged);
            // 
            // lblState
            // 
            resources.ApplyResources(this.lblState, "lblState");
            this.lblState.ForeColor = System.Drawing.Color.Black;
            this.lblState.Name = "lblState";
            // 
            // btnEdit
            // 
            resources.ApplyResources(this.btnEdit, "btnEdit");
            this.btnEdit.BackColor = System.Drawing.Color.Transparent;
            this.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Tag = "option";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnStart
            // 
            resources.ApplyResources(this.btnStart, "btnStart");
            this.btnStart.BackColor = System.Drawing.Color.Transparent;
            this.btnStart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.ForeColor = System.Drawing.Color.Black;
            this.btnStart.Image = global::OneClickPOS.Properties.Resources.clock__2_;
            this.btnStart.Name = "btnStart";
            this.btnStart.Tag = "TakeOrder";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.LightGray;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel5.Controls.Add(this.label2);
            resources.ApplyResources(this.panel5, "panel5");
            this.panel5.ForeColor = System.Drawing.Color.Silver;
            this.panel5.Name = "panel5";
            this.panel5.Tag = "pnlheader";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SteelBlue;
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Name = "label2";
            this.label2.Tag = "lblTableNo";
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Image = global::OneClickPOS.Properties.Resources.icons8_playstation_100__1_;
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Tag = "TableImage";
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.label41);
            this.panel3.Controls.Add(this.label40);
            this.panel3.Controls.Add(this.lblAvailable);
            this.panel3.Controls.Add(this.label37);
            this.panel3.Controls.Add(this.label36);
            this.panel3.Controls.Add(this.lblAllTables);
            this.panel3.Controls.Add(this.label33);
            this.panel3.Controls.Add(this.btnSetting);
            this.panel3.Controls.Add(this.lblUnAvailable);
            this.panel3.Controls.Add(this.label35);
            this.panel3.Name = "panel3";
            // 
            // label41
            // 
            resources.ApplyResources(this.label41, "label41");
            this.label41.Name = "label41";
            // 
            // label40
            // 
            resources.ApplyResources(this.label40, "label40");
            this.label40.Name = "label40";
            // 
            // lblAvailable
            // 
            resources.ApplyResources(this.lblAvailable, "lblAvailable");
            this.lblAvailable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblAvailable.Name = "lblAvailable";
            // 
            // label37
            // 
            resources.ApplyResources(this.label37, "label37");
            this.label37.ForeColor = System.Drawing.Color.SteelBlue;
            this.label37.Name = "label37";
            // 
            // label36
            // 
            resources.ApplyResources(this.label36, "label36");
            this.label36.ForeColor = System.Drawing.Color.Black;
            this.label36.Name = "label36";
            // 
            // lblAllTables
            // 
            resources.ApplyResources(this.lblAllTables, "lblAllTables");
            this.lblAllTables.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblAllTables.Name = "lblAllTables";
            // 
            // label33
            // 
            resources.ApplyResources(this.label33, "label33");
            this.label33.Name = "label33";
            // 
            // btnSetting
            // 
            resources.ApplyResources(this.btnSetting, "btnSetting");
            this.btnSetting.BackColor = System.Drawing.Color.White;
            this.btnSetting.BackgroundImage = global::OneClickPOS.Properties.Resources.Apps_system_software_update_icon;
            this.btnSetting.FlatAppearance.BorderSize = 0;
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.UseVisualStyleBackColor = false;
            this.btnSetting.Click += new System.EventHandler(this.btnSetting_Click);
            // 
            // lblUnAvailable
            // 
            resources.ApplyResources(this.lblUnAvailable, "lblUnAvailable");
            this.lblUnAvailable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblUnAvailable.Name = "lblUnAvailable";
            // 
            // label35
            // 
            resources.ApplyResources(this.label35, "label35");
            this.label35.ForeColor = System.Drawing.Color.Black;
            this.label35.Name = "label35";
            // 
            // pnlChangTable
            // 
            resources.ApplyResources(this.pnlChangTable, "pnlChangTable");
            this.pnlChangTable.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.pnlChangTable.Controls.Add(this.cmbTables);
            this.pnlChangTable.Controls.Add(this.label34);
            this.pnlChangTable.Controls.Add(this.btnSaveChangeDevice);
            this.pnlChangTable.Controls.Add(this.btnCloseDeviceNoPanel);
            this.pnlChangTable.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlChangTable.Name = "pnlChangTable";
            this.pnlChangTable.VisibleChanged += new System.EventHandler(this.panel20_VisibleChanged);
            // 
            // cmbTables
            // 
            this.cmbTables.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbTables, "cmbTables");
            this.cmbTables.FormattingEnabled = true;
            this.cmbTables.Name = "cmbTables";
            // 
            // label34
            // 
            resources.ApplyResources(this.label34, "label34");
            this.label34.BackColor = System.Drawing.Color.Transparent;
            this.label34.ForeColor = System.Drawing.Color.Black;
            this.label34.Name = "label34";
            // 
            // btnSaveChangeDevice
            // 
            this.btnSaveChangeDevice.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.btnSaveChangeDevice, "btnSaveChangeDevice");
            this.btnSaveChangeDevice.Name = "btnSaveChangeDevice";
            this.btnSaveChangeDevice.UseVisualStyleBackColor = false;
            this.btnSaveChangeDevice.Click += new System.EventHandler(this.btnSaveChangeDevice_Click);
            // 
            // btnCloseDeviceNoPanel
            // 
            this.btnCloseDeviceNoPanel.BackColor = System.Drawing.Color.Crimson;
            this.btnCloseDeviceNoPanel.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            resources.ApplyResources(this.btnCloseDeviceNoPanel, "btnCloseDeviceNoPanel");
            this.btnCloseDeviceNoPanel.ForeColor = System.Drawing.Color.White;
            this.btnCloseDeviceNoPanel.Name = "btnCloseDeviceNoPanel";
            this.btnCloseDeviceNoPanel.UseVisualStyleBackColor = false;
            this.btnCloseDeviceNoPanel.Click += new System.EventHandler(this.btnCloseDeviceNoPanel_Click);
            // 
            // pnlDeviceOptions
            // 
            resources.ApplyResources(this.pnlDeviceOptions, "pnlDeviceOptions");
            this.pnlDeviceOptions.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.pnlDeviceOptions.Controls.Add(this.PnlPersonCount);
            this.pnlDeviceOptions.Controls.Add(this.pnlChangTable);
            this.pnlDeviceOptions.Controls.Add(this.btnAddNewItemToBill);
            this.pnlDeviceOptions.Controls.Add(this.btnAddChequeToOtherTable);
            this.pnlDeviceOptions.Controls.Add(this.btnEnterPersonCountOnDevice);
            this.pnlDeviceOptions.Controls.Add(this.btnPrintChequeWithoutFinshOrder);
            this.pnlDeviceOptions.Controls.Add(this.btnChangeDevice);
            this.pnlDeviceOptions.Controls.Add(this.btnPrintChequeWithFinshOrder);
            this.pnlDeviceOptions.Controls.Add(this.btnSplitCheque);
            this.pnlDeviceOptions.Controls.Add(this.panel21);
            this.pnlDeviceOptions.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlDeviceOptions.Name = "pnlDeviceOptions";
            this.pnlDeviceOptions.VisibleChanged += new System.EventHandler(this.pnlDeviceOptions_VisibleChanged);
            this.pnlDeviceOptions.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDeviceOptions_Paint);
            // 
            // btnAddNewItemToBill
            // 
            resources.ApplyResources(this.btnAddNewItemToBill, "btnAddNewItemToBill");
            this.btnAddNewItemToBill.BackColor = System.Drawing.Color.FloralWhite;
            this.btnAddNewItemToBill.Image = global::OneClickPOS.Properties.Resources._264;
            this.btnAddNewItemToBill.Name = "btnAddNewItemToBill";
            this.btnAddNewItemToBill.UseVisualStyleBackColor = false;
            this.btnAddNewItemToBill.Click += new System.EventHandler(this.btnAddNewItemToBill_Click);
            // 
            // btnAddChequeToOtherTable
            // 
            resources.ApplyResources(this.btnAddChequeToOtherTable, "btnAddChequeToOtherTable");
            this.btnAddChequeToOtherTable.BackColor = System.Drawing.Color.FloralWhite;
            this.btnAddChequeToOtherTable.Image = global::OneClickPOS.Properties.Resources._28;
            this.btnAddChequeToOtherTable.Name = "btnAddChequeToOtherTable";
            this.btnAddChequeToOtherTable.UseVisualStyleBackColor = false;
            this.btnAddChequeToOtherTable.Click += new System.EventHandler(this.btnAddChequeToOtherTable_Click);
            // 
            // btnEnterPersonCountOnDevice
            // 
            resources.ApplyResources(this.btnEnterPersonCountOnDevice, "btnEnterPersonCountOnDevice");
            this.btnEnterPersonCountOnDevice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnEnterPersonCountOnDevice.Name = "btnEnterPersonCountOnDevice";
            this.btnEnterPersonCountOnDevice.UseVisualStyleBackColor = false;
            this.btnEnterPersonCountOnDevice.Click += new System.EventHandler(this.btnEnterPersonCountOnDevice_Click);
            // 
            // btnPrintChequeWithoutFinshOrder
            // 
            resources.ApplyResources(this.btnPrintChequeWithoutFinshOrder, "btnPrintChequeWithoutFinshOrder");
            this.btnPrintChequeWithoutFinshOrder.BackColor = System.Drawing.Color.FloralWhite;
            this.btnPrintChequeWithoutFinshOrder.Image = global::OneClickPOS.Properties.Resources.icons8_print_40px;
            this.btnPrintChequeWithoutFinshOrder.Name = "btnPrintChequeWithoutFinshOrder";
            this.btnPrintChequeWithoutFinshOrder.UseVisualStyleBackColor = false;
            this.btnPrintChequeWithoutFinshOrder.Click += new System.EventHandler(this.btnPrintChequeWithoutFinshOrder_Click);
            // 
            // btnChangeDevice
            // 
            resources.ApplyResources(this.btnChangeDevice, "btnChangeDevice");
            this.btnChangeDevice.BackColor = System.Drawing.Color.FloralWhite;
            this.btnChangeDevice.Image = global::OneClickPOS.Properties.Resources.icons8_data_transfer_48px;
            this.btnChangeDevice.Name = "btnChangeDevice";
            this.btnChangeDevice.UseVisualStyleBackColor = false;
            this.btnChangeDevice.Click += new System.EventHandler(this.btnChangeDevice_Click);
            // 
            // btnPrintChequeWithFinshOrder
            // 
            resources.ApplyResources(this.btnPrintChequeWithFinshOrder, "btnPrintChequeWithFinshOrder");
            this.btnPrintChequeWithFinshOrder.BackColor = System.Drawing.Color.FloralWhite;
            this.btnPrintChequeWithFinshOrder.Image = global::OneClickPOS.Properties.Resources.icons8_paycheque_48px;
            this.btnPrintChequeWithFinshOrder.Name = "btnPrintChequeWithFinshOrder";
            this.btnPrintChequeWithFinshOrder.UseVisualStyleBackColor = false;
            this.btnPrintChequeWithFinshOrder.Click += new System.EventHandler(this.btnPrintChequeWithFinshOrder_Click);
            // 
            // btnSplitCheque
            // 
            resources.ApplyResources(this.btnSplitCheque, "btnSplitCheque");
            this.btnSplitCheque.BackColor = System.Drawing.Color.FloralWhite;
            this.btnSplitCheque.Image = global::OneClickPOS.Properties.Resources.icons8_attendance_40px;
            this.btnSplitCheque.Name = "btnSplitCheque";
            this.btnSplitCheque.UseVisualStyleBackColor = false;
            this.btnSplitCheque.Click += new System.EventHandler(this.btnSplitCheque_Click);
            // 
            // panel21
            // 
            resources.ApplyResources(this.panel21, "panel21");
            this.panel21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel21.Controls.Add(this.label38);
            this.panel21.Controls.Add(this.btnCloseDeviceOptionsPanel);
            this.panel21.Name = "panel21";
            // 
            // label38
            // 
            resources.ApplyResources(this.label38, "label38");
            this.label38.Name = "label38";
            // 
            // btnCloseDeviceOptionsPanel
            // 
            this.btnCloseDeviceOptionsPanel.BackColor = System.Drawing.Color.Crimson;
            this.btnCloseDeviceOptionsPanel.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            resources.ApplyResources(this.btnCloseDeviceOptionsPanel, "btnCloseDeviceOptionsPanel");
            this.btnCloseDeviceOptionsPanel.ForeColor = System.Drawing.Color.White;
            this.btnCloseDeviceOptionsPanel.Name = "btnCloseDeviceOptionsPanel";
            this.btnCloseDeviceOptionsPanel.UseVisualStyleBackColor = false;
            this.btnCloseDeviceOptionsPanel.Click += new System.EventHandler(this.btnCloseDeviceOptionsPanel_Click);
            // 
            // PnlPersonCount
            // 
            resources.ApplyResources(this.PnlPersonCount, "PnlPersonCount");
            this.PnlPersonCount.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.PnlPersonCount.Controls.Add(this.numPersonCount);
            this.PnlPersonCount.Controls.Add(this.label1);
            this.PnlPersonCount.Controls.Add(this.btnClosePersonCountPanel);
            this.PnlPersonCount.Controls.Add(this.btnSavePersonCount);
            this.PnlPersonCount.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.PnlPersonCount.Name = "PnlPersonCount";
            this.PnlPersonCount.VisibleChanged += new System.EventHandler(this.panel20_VisibleChanged);
            // 
            // numPersonCount
            // 
            resources.ApplyResources(this.numPersonCount, "numPersonCount");
            this.numPersonCount.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numPersonCount.Name = "numPersonCount";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // btnClosePersonCountPanel
            // 
            this.btnClosePersonCountPanel.BackColor = System.Drawing.Color.Crimson;
            this.btnClosePersonCountPanel.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            resources.ApplyResources(this.btnClosePersonCountPanel, "btnClosePersonCountPanel");
            this.btnClosePersonCountPanel.ForeColor = System.Drawing.Color.White;
            this.btnClosePersonCountPanel.Name = "btnClosePersonCountPanel";
            this.btnClosePersonCountPanel.UseVisualStyleBackColor = false;
            this.btnClosePersonCountPanel.Click += new System.EventHandler(this.btnClosePersonCountPanel_Click);
            // 
            // btnSavePersonCount
            // 
            this.btnSavePersonCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            resources.ApplyResources(this.btnSavePersonCount, "btnSavePersonCount");
            this.btnSavePersonCount.Name = "btnSavePersonCount";
            this.btnSavePersonCount.UseVisualStyleBackColor = false;
            this.btnSavePersonCount.Click += new System.EventHandler(this.btnSavePersonCount_Click);
            // 
            // flowLayoutPanel1
            // 
            resources.ApplyResources(this.flowLayoutPanel1, "flowLayoutPanel1");
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flowLayoutPanel1.Controls.Add(this.panel30);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // panel30
            // 
            this.panel30.BackColor = System.Drawing.Color.White;
            this.panel30.Controls.Add(this.btnStart);
            this.panel30.Controls.Add(this.panel5);
            this.panel30.Controls.Add(this.btnEdit);
            this.panel30.Controls.Add(this.pictureBox1);
            this.panel30.Controls.Add(this.label3);
            resources.ApplyResources(this.panel30, "panel30");
            this.panel30.Name = "panel30";
            this.panel30.Tag = "Table";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            this.label3.Tag = "time";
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
            // FrmRoomsViewer
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlDeviceOptions);
            this.Controls.Add(this.lbFaceBook);
            this.Controls.Add(this.lbTwitter);
            this.Controls.Add(this.lbInstagram);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Name = "FrmRoomsViewer";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmTablesViewer_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.pnlChangTable.ResumeLayout(false);
            this.pnlChangTable.PerformLayout();
            this.pnlDeviceOptions.ResumeLayout(false);
            this.panel21.ResumeLayout(false);
            this.PnlPersonCount.ResumeLayout(false);
            this.PnlPersonCount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPersonCount)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.panel30.ResumeLayout(false);
            this.panel30.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label lblAllTables;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label lblUnAvailable;
        private System.Windows.Forms.Panel pnlChangTable;
        private System.Windows.Forms.ComboBox cmbTables;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Button btnSaveChangeDevice;
        private System.Windows.Forms.Button btnCloseDeviceNoPanel;
        private System.Windows.Forms.Panel pnlDeviceOptions;
        private System.Windows.Forms.Button btnCloseDeviceOptionsPanel;
        private System.Windows.Forms.Panel panel21;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Button btnPrintChequeWithoutFinshOrder;
        private System.Windows.Forms.Button btnSplitCheque;
        private System.Windows.Forms.Button btnAddNewItemToBill;
        private System.Windows.Forms.Button btnAddChequeToOtherTable;
        private System.Windows.Forms.Button btnSetting;
        private System.Windows.Forms.Label label51;
        private System.Windows.Forms.ComboBox cmbTableCategories;
        private System.Windows.Forms.Button btnChangeDevice;
        private System.Windows.Forms.Button btnPrintChequeWithFinshOrder;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel panel30;
        private System.Windows.Forms.Button btnEnterPersonCountOnDevice;
        private System.Windows.Forms.Panel PnlPersonCount;
        private System.Windows.Forms.NumericUpDown numPersonCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSavePersonCount;
        private System.Windows.Forms.Button btnClosePersonCountPanel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.LinkLabel lbFaceBook;
        private System.Windows.Forms.LinkLabel lbTwitter;
        private System.Windows.Forms.LinkLabel lbInstagram;
    }
}