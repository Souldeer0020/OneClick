namespace OneClickPOS.EMenuForms
{
    partial class FrmAddEditEMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAddEditEMenu));
            this.btnCansel = new System.Windows.Forms.Button();
            this.btnSaveData = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.lblState = new System.Windows.Forms.Label();
            this.txtBrMAil = new System.Windows.Forms.TextBox();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.tpFrom = new DevExpress.XtraEditors.TimeSpanEdit();
            this.tpTo = new DevExpress.XtraEditors.TimeSpanEdit();
            this.cmbGovernments = new System.Windows.Forms.ComboBox();
            this.cmbCities = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMenuName = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.picInitialLoading = new System.Windows.Forms.PictureBox();
            this.txtLng = new System.Windows.Forms.TextBox();
            this.label38 = new System.Windows.Forms.Label();
            this.txtLat = new System.Windows.Forms.TextBox();
            this.label37 = new System.Windows.Forms.Label();
            this.btnPicLocation = new Guna.UI.WinForms.GunaAdvenceButton();
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.btnUpdateMenu = new Guna.UI.WinForms.GunaAdvenceButton();
            this.gunaAdvenceButton1 = new Guna.UI.WinForms.GunaAdvenceButton();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tpFrom.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tpTo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picInitialLoading)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCansel
            // 
            resources.ApplyResources(this.btnCansel, "btnCansel");
            this.btnCansel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCansel.ForeColor = System.Drawing.Color.Black;
            this.btnCansel.Image = global::OneClickPOS.Properties.Resources.delete;
            this.btnCansel.Name = "btnCansel";
            this.btnCansel.UseVisualStyleBackColor = false;
            this.btnCansel.Click += new System.EventHandler(this.btnCansel_Click);
            // 
            // btnSaveData
            // 
            resources.ApplyResources(this.btnSaveData, "btnSaveData");
            this.btnSaveData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSaveData.ForeColor = System.Drawing.Color.Black;
            this.btnSaveData.Image = global::OneClickPOS.Properties.Resources._69539;
            this.btnSaveData.Name = "btnSaveData";
            this.btnSaveData.UseVisualStyleBackColor = false;
            this.btnSaveData.Click += new System.EventHandler(this.btnSaveData_Click);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.pictureBox7);
            this.panel1.Controls.Add(this.lblState);
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Name = "panel1";
            // 
            // pictureBox7
            // 
            resources.ApplyResources(this.pictureBox7, "pictureBox7");
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.TabStop = false;
            // 
            // lblState
            // 
            resources.ApplyResources(this.lblState, "lblState");
            this.lblState.ForeColor = System.Drawing.Color.White;
            this.lblState.Name = "lblState";
            // 
            // txtBrMAil
            // 
            resources.ApplyResources(this.txtBrMAil, "txtBrMAil");
            this.txtBrMAil.CausesValidation = false;
            this.txtBrMAil.Name = "txtBrMAil";
            // 
            // dateTimePicker2
            // 
            resources.ApplyResources(this.dateTimePicker2, "dateTimePicker2");
            this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.ShowUpDown = true;
            // 
            // tpFrom
            // 
            resources.ApplyResources(this.tpFrom, "tpFrom");
            this.tpFrom.Name = "tpFrom";
            this.tpFrom.Properties.AccessibleDescription = resources.GetString("tpFrom.Properties.AccessibleDescription");
            this.tpFrom.Properties.AccessibleName = resources.GetString("tpFrom.Properties.AccessibleName");
            this.tpFrom.Properties.AutoHeight = ((bool)(resources.GetObject("tpFrom.Properties.AutoHeight")));
            this.tpFrom.Properties.Mask.AutoComplete = ((DevExpress.XtraEditors.Mask.AutoCompleteType)(resources.GetObject("tpFrom.Properties.Mask.AutoComplete")));
            this.tpFrom.Properties.Mask.BeepOnError = ((bool)(resources.GetObject("tpFrom.Properties.Mask.BeepOnError")));
            this.tpFrom.Properties.Mask.EditMask = resources.GetString("tpFrom.Properties.Mask.EditMask");
            this.tpFrom.Properties.Mask.IgnoreMaskBlank = ((bool)(resources.GetObject("tpFrom.Properties.Mask.IgnoreMaskBlank")));
            this.tpFrom.Properties.Mask.MaskType = ((DevExpress.XtraEditors.Mask.MaskType)(resources.GetObject("tpFrom.Properties.Mask.MaskType")));
            this.tpFrom.Properties.Mask.PlaceHolder = ((char)(resources.GetObject("tpFrom.Properties.Mask.PlaceHolder")));
            this.tpFrom.Properties.Mask.SaveLiteral = ((bool)(resources.GetObject("tpFrom.Properties.Mask.SaveLiteral")));
            this.tpFrom.Properties.Mask.ShowPlaceHolders = ((bool)(resources.GetObject("tpFrom.Properties.Mask.ShowPlaceHolders")));
            this.tpFrom.Properties.Mask.UseMaskAsDisplayFormat = ((bool)(resources.GetObject("tpFrom.Properties.Mask.UseMaskAsDisplayFormat")));
            this.tpFrom.Properties.NullValuePrompt = resources.GetString("tpFrom.Properties.NullValuePrompt");
            this.tpFrom.Properties.NullValuePromptShowForEmptyValue = ((bool)(resources.GetObject("tpFrom.Properties.NullValuePromptShowForEmptyValue")));
            // 
            // tpTo
            // 
            resources.ApplyResources(this.tpTo, "tpTo");
            this.tpTo.Name = "tpTo";
            this.tpTo.Properties.AccessibleDescription = resources.GetString("tpTo.Properties.AccessibleDescription");
            this.tpTo.Properties.AccessibleName = resources.GetString("tpTo.Properties.AccessibleName");
            this.tpTo.Properties.AutoHeight = ((bool)(resources.GetObject("tpTo.Properties.AutoHeight")));
            this.tpTo.Properties.Mask.AutoComplete = ((DevExpress.XtraEditors.Mask.AutoCompleteType)(resources.GetObject("tpTo.Properties.Mask.AutoComplete")));
            this.tpTo.Properties.Mask.BeepOnError = ((bool)(resources.GetObject("tpTo.Properties.Mask.BeepOnError")));
            this.tpTo.Properties.Mask.EditMask = resources.GetString("tpTo.Properties.Mask.EditMask");
            this.tpTo.Properties.Mask.IgnoreMaskBlank = ((bool)(resources.GetObject("tpTo.Properties.Mask.IgnoreMaskBlank")));
            this.tpTo.Properties.Mask.MaskType = ((DevExpress.XtraEditors.Mask.MaskType)(resources.GetObject("tpTo.Properties.Mask.MaskType")));
            this.tpTo.Properties.Mask.PlaceHolder = ((char)(resources.GetObject("tpTo.Properties.Mask.PlaceHolder")));
            this.tpTo.Properties.Mask.SaveLiteral = ((bool)(resources.GetObject("tpTo.Properties.Mask.SaveLiteral")));
            this.tpTo.Properties.Mask.ShowPlaceHolders = ((bool)(resources.GetObject("tpTo.Properties.Mask.ShowPlaceHolders")));
            this.tpTo.Properties.Mask.UseMaskAsDisplayFormat = ((bool)(resources.GetObject("tpTo.Properties.Mask.UseMaskAsDisplayFormat")));
            this.tpTo.Properties.NullValuePrompt = resources.GetString("tpTo.Properties.NullValuePrompt");
            this.tpTo.Properties.NullValuePromptShowForEmptyValue = ((bool)(resources.GetObject("tpTo.Properties.NullValuePromptShowForEmptyValue")));
            // 
            // cmbGovernments
            // 
            resources.ApplyResources(this.cmbGovernments, "cmbGovernments");
            this.cmbGovernments.FormattingEnabled = true;
            this.cmbGovernments.Name = "cmbGovernments";
            this.cmbGovernments.SelectedIndexChanged += new System.EventHandler(this.cmbGovernments_SelectedIndexChanged);
            // 
            // cmbCities
            // 
            resources.ApplyResources(this.cmbCities, "cmbCities");
            this.cmbCities.FormattingEnabled = true;
            this.cmbCities.Name = "cmbCities";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Name = "label8";
            // 
            // txtMenuName
            // 
            resources.ApplyResources(this.txtMenuName, "txtMenuName");
            this.txtMenuName.CausesValidation = false;
            this.txtMenuName.Name = "txtMenuName";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Name = "label9";
            // 
            // txtAddress
            // 
            resources.ApplyResources(this.txtAddress, "txtAddress");
            this.txtAddress.CausesValidation = false;
            this.txtAddress.Name = "txtAddress";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Name = "label11";
            // 
            // picInitialLoading
            // 
            resources.ApplyResources(this.picInitialLoading, "picInitialLoading");
            this.picInitialLoading.Image = global::OneClickPOS.Properties.Resources.loading;
            this.picInitialLoading.Name = "picInitialLoading";
            this.picInitialLoading.TabStop = false;
            // 
            // txtLng
            // 
            resources.ApplyResources(this.txtLng, "txtLng");
            this.txtLng.Name = "txtLng";
            this.txtLng.ReadOnly = true;
            // 
            // label38
            // 
            resources.ApplyResources(this.label38, "label38");
            this.label38.BackColor = System.Drawing.Color.Transparent;
            this.label38.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label38.ForeColor = System.Drawing.Color.Black;
            this.label38.Name = "label38";
            // 
            // txtLat
            // 
            resources.ApplyResources(this.txtLat, "txtLat");
            this.txtLat.Name = "txtLat";
            this.txtLat.ReadOnly = true;
            // 
            // label37
            // 
            resources.ApplyResources(this.label37, "label37");
            this.label37.BackColor = System.Drawing.Color.Transparent;
            this.label37.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label37.ForeColor = System.Drawing.Color.Black;
            this.label37.Name = "label37";
            // 
            // btnPicLocation
            // 
            resources.ApplyResources(this.btnPicLocation, "btnPicLocation");
            this.btnPicLocation.AnimationHoverSpeed = 0.07F;
            this.btnPicLocation.AnimationSpeed = 0.03F;
            this.btnPicLocation.BackColor = System.Drawing.Color.Transparent;
            this.btnPicLocation.BaseColor = System.Drawing.SystemColors.HotTrack;
            this.btnPicLocation.BorderColor = System.Drawing.Color.White;
            this.btnPicLocation.BorderSize = 2;
            this.btnPicLocation.CheckedBaseColor = System.Drawing.Color.Gray;
            this.btnPicLocation.CheckedBorderColor = System.Drawing.Color.Black;
            this.btnPicLocation.CheckedForeColor = System.Drawing.Color.White;
            this.btnPicLocation.CheckedImage = ((System.Drawing.Image)(resources.GetObject("btnPicLocation.CheckedImage")));
            this.btnPicLocation.CheckedLineColor = System.Drawing.Color.DimGray;
            this.btnPicLocation.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnPicLocation.FocusedColor = System.Drawing.Color.Empty;
            this.btnPicLocation.ForeColor = System.Drawing.Color.White;
            this.btnPicLocation.Image = null;
            this.btnPicLocation.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btnPicLocation.ImageSize = new System.Drawing.Size(25, 25);
            this.btnPicLocation.LineColor = System.Drawing.Color.Black;
            this.btnPicLocation.Name = "btnPicLocation";
            this.btnPicLocation.OnHoverBaseColor = System.Drawing.Color.Red;
            this.btnPicLocation.OnHoverBorderColor = System.Drawing.Color.Transparent;
            this.btnPicLocation.OnHoverForeColor = System.Drawing.Color.White;
            this.btnPicLocation.OnHoverImage = null;
            this.btnPicLocation.OnHoverLineColor = System.Drawing.Color.White;
            this.btnPicLocation.OnPressedColor = System.Drawing.Color.Black;
            this.btnPicLocation.Radius = 5;
            this.btnPicLocation.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnPicLocation.Click += new System.EventHandler(this.btnPicLocation_Click);
            // 
            // webBrowser1
            // 
            resources.ApplyResources(this.webBrowser1, "webBrowser1");
            this.webBrowser1.Name = "webBrowser1";
            // 
            // btnUpdateMenu
            // 
            resources.ApplyResources(this.btnUpdateMenu, "btnUpdateMenu");
            this.btnUpdateMenu.AnimationHoverSpeed = 0.07F;
            this.btnUpdateMenu.AnimationSpeed = 0.03F;
            this.btnUpdateMenu.BackColor = System.Drawing.Color.Transparent;
            this.btnUpdateMenu.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(150)))), ((int)(((byte)(0)))));
            this.btnUpdateMenu.BorderColor = System.Drawing.Color.White;
            this.btnUpdateMenu.BorderSize = 3;
            this.btnUpdateMenu.CheckedBaseColor = System.Drawing.Color.Gray;
            this.btnUpdateMenu.CheckedBorderColor = System.Drawing.Color.Black;
            this.btnUpdateMenu.CheckedForeColor = System.Drawing.Color.White;
            this.btnUpdateMenu.CheckedImage = ((System.Drawing.Image)(resources.GetObject("btnUpdateMenu.CheckedImage")));
            this.btnUpdateMenu.CheckedLineColor = System.Drawing.Color.DimGray;
            this.btnUpdateMenu.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnUpdateMenu.FocusedColor = System.Drawing.Color.Empty;
            this.btnUpdateMenu.ForeColor = System.Drawing.Color.White;
            this.btnUpdateMenu.Image = null;
            this.btnUpdateMenu.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btnUpdateMenu.ImageSize = new System.Drawing.Size(25, 25);
            this.btnUpdateMenu.LineColor = System.Drawing.Color.Black;
            this.btnUpdateMenu.Name = "btnUpdateMenu";
            this.btnUpdateMenu.OnHoverBaseColor = System.Drawing.Color.Red;
            this.btnUpdateMenu.OnHoverBorderColor = System.Drawing.Color.Transparent;
            this.btnUpdateMenu.OnHoverForeColor = System.Drawing.Color.White;
            this.btnUpdateMenu.OnHoverImage = null;
            this.btnUpdateMenu.OnHoverLineColor = System.Drawing.Color.White;
            this.btnUpdateMenu.OnPressedColor = System.Drawing.Color.Black;
            this.btnUpdateMenu.Radius = 5;
            this.btnUpdateMenu.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnUpdateMenu.Click += new System.EventHandler(this.btnUpdateMenu_Click);
            // 
            // gunaAdvenceButton1
            // 
            resources.ApplyResources(this.gunaAdvenceButton1, "gunaAdvenceButton1");
            this.gunaAdvenceButton1.AnimationHoverSpeed = 0.07F;
            this.gunaAdvenceButton1.AnimationSpeed = 0.03F;
            this.gunaAdvenceButton1.BackColor = System.Drawing.Color.Transparent;
            this.gunaAdvenceButton1.BaseColor = System.Drawing.SystemColors.HotTrack;
            this.gunaAdvenceButton1.BorderColor = System.Drawing.Color.White;
            this.gunaAdvenceButton1.BorderSize = 2;
            this.gunaAdvenceButton1.CheckedBaseColor = System.Drawing.Color.Gray;
            this.gunaAdvenceButton1.CheckedBorderColor = System.Drawing.Color.Black;
            this.gunaAdvenceButton1.CheckedForeColor = System.Drawing.Color.White;
            this.gunaAdvenceButton1.CheckedImage = ((System.Drawing.Image)(resources.GetObject("gunaAdvenceButton1.CheckedImage")));
            this.gunaAdvenceButton1.CheckedLineColor = System.Drawing.Color.DimGray;
            this.gunaAdvenceButton1.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaAdvenceButton1.FocusedColor = System.Drawing.Color.Empty;
            this.gunaAdvenceButton1.ForeColor = System.Drawing.Color.White;
            this.gunaAdvenceButton1.Image = null;
            this.gunaAdvenceButton1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.gunaAdvenceButton1.ImageSize = new System.Drawing.Size(25, 25);
            this.gunaAdvenceButton1.LineColor = System.Drawing.Color.Black;
            this.gunaAdvenceButton1.Name = "gunaAdvenceButton1";
            this.gunaAdvenceButton1.OnHoverBaseColor = System.Drawing.Color.Red;
            this.gunaAdvenceButton1.OnHoverBorderColor = System.Drawing.Color.Transparent;
            this.gunaAdvenceButton1.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaAdvenceButton1.OnHoverImage = null;
            this.gunaAdvenceButton1.OnHoverLineColor = System.Drawing.Color.White;
            this.gunaAdvenceButton1.OnPressedColor = System.Drawing.Color.Black;
            this.gunaAdvenceButton1.Radius = 5;
            this.gunaAdvenceButton1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.gunaAdvenceButton1.Click += new System.EventHandler(this.gunaAdvenceButton1_Click);
            // 
            // FrmAddEditEMenu
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.gunaAdvenceButton1);
            this.Controls.Add(this.btnPicLocation);
            this.Controls.Add(this.webBrowser1);
            this.Controls.Add(this.txtLng);
            this.Controls.Add(this.label38);
            this.Controls.Add(this.txtLat);
            this.Controls.Add(this.label37);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtMenuName);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbCities);
            this.Controls.Add(this.cmbGovernments);
            this.Controls.Add(this.tpTo);
            this.Controls.Add(this.tpFrom);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnCansel);
            this.Controls.Add(this.btnSaveData);
            this.Controls.Add(this.btnUpdateMenu);
            this.Controls.Add(this.picInitialLoading);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAddEditEMenu";
            this.Load += new System.EventHandler(this.FrmSetting_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tpFrom.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tpTo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picInitialLoading)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Button btnCansel;
        internal System.Windows.Forms.Button btnSaveData;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.Label lblState;
        internal System.Windows.Forms.TextBox txtBrMAil;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private DevExpress.XtraEditors.TimeSpanEdit tpFrom;
        private DevExpress.XtraEditors.TimeSpanEdit tpTo;
        private System.Windows.Forms.ComboBox cmbGovernments;
        private System.Windows.Forms.ComboBox cmbCities;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.TextBox txtMenuName;
        internal System.Windows.Forms.Label label9;
        internal System.Windows.Forms.TextBox txtAddress;
        internal System.Windows.Forms.Label label11;
        private System.Windows.Forms.PictureBox picInitialLoading;
        internal System.Windows.Forms.TextBox txtLng;
        internal System.Windows.Forms.Label label38;
        internal System.Windows.Forms.TextBox txtLat;
        internal System.Windows.Forms.Label label37;
        private Guna.UI.WinForms.GunaAdvenceButton btnPicLocation;
        private System.Windows.Forms.WebBrowser webBrowser1;
        private Guna.UI.WinForms.GunaAdvenceButton btnUpdateMenu;
        private Guna.UI.WinForms.GunaAdvenceButton gunaAdvenceButton1;
    }
}