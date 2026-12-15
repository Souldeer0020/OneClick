namespace OneClickPOS.MainPagesForms
{
    partial class frmUpdateItemsPrice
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUpdateItemsPrice));
            this.lblId = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCategoryItemsCount = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbCategories = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbFaceBook = new System.Windows.Forms.LinkLabel();
            this.lbTwitter = new System.Windows.Forms.LinkLabel();
            this.lbInstagram = new System.Windows.Forms.LinkLabel();
            this.rbCategory = new System.Windows.Forms.RadioButton();
            this.gbCategory = new System.Windows.Forms.GroupBox();
            this.rbBill = new System.Windows.Forms.RadioButton();
            this.gbBill = new System.Windows.Forms.GroupBox();
            this.txtbillNo = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtGainPercent = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtSalePrice = new System.Windows.Forms.TextBox();
            this.rdbAddPercentToPrice = new System.Windows.Forms.RadioButton();
            this.rdbAddValueToPrice = new System.Windows.Forms.RadioButton();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            this.gbCategory.SuspendLayout();
            this.gbBill.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblId
            // 
            resources.ApplyResources(this.lblId, "lblId");
            this.lblId.Name = "lblId";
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
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // txtCategoryItemsCount
            // 
            resources.ApplyResources(this.txtCategoryItemsCount, "txtCategoryItemsCount");
            this.txtCategoryItemsCount.Name = "txtCategoryItemsCount";
            this.txtCategoryItemsCount.ReadOnly = true;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // cmbCategories
            // 
            resources.ApplyResources(this.cmbCategories, "cmbCategories");
            this.cmbCategories.DisplayMember = "Name";
            this.cmbCategories.FormattingEnabled = true;
            this.cmbCategories.Name = "cmbCategories";
            this.cmbCategories.ValueMember = "Id";
            this.cmbCategories.SelectedIndexChanged += new System.EventHandler(this.cmbCategories_SelectedIndexChanged);
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.lbFaceBook);
            this.panel2.Controls.Add(this.lbTwitter);
            this.panel2.Controls.Add(this.lbInstagram);
            this.panel2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel2.Name = "panel2";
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
            // rbCategory
            // 
            resources.ApplyResources(this.rbCategory, "rbCategory");
            this.rbCategory.Checked = true;
            this.rbCategory.Name = "rbCategory";
            this.rbCategory.TabStop = true;
            this.rbCategory.UseVisualStyleBackColor = true;
            this.rbCategory.CheckedChanged += new System.EventHandler(this.rbCategory_CheckedChanged);
            // 
            // gbCategory
            // 
            resources.ApplyResources(this.gbCategory, "gbCategory");
            this.gbCategory.Controls.Add(this.cmbCategories);
            this.gbCategory.Controls.Add(this.label1);
            this.gbCategory.Controls.Add(this.txtCategoryItemsCount);
            this.gbCategory.Controls.Add(this.label2);
            this.gbCategory.Name = "gbCategory";
            this.gbCategory.TabStop = false;
            // 
            // rbBill
            // 
            resources.ApplyResources(this.rbBill, "rbBill");
            this.rbBill.Name = "rbBill";
            this.rbBill.UseVisualStyleBackColor = true;
            // 
            // gbBill
            // 
            resources.ApplyResources(this.gbBill, "gbBill");
            this.gbBill.Controls.Add(this.txtbillNo);
            this.gbBill.Controls.Add(this.label10);
            this.gbBill.Name = "gbBill";
            this.gbBill.TabStop = false;
            // 
            // txtbillNo
            // 
            resources.ApplyResources(this.txtbillNo, "txtbillNo");
            this.txtbillNo.Name = "txtbillNo";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Name = "label10";
            // 
            // txtGainPercent
            // 
            resources.ApplyResources(this.txtGainPercent, "txtGainPercent");
            this.txtGainPercent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtGainPercent.Name = "txtGainPercent";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.ForeColor = System.Drawing.Color.Black;
            this.btnClose.Image = global::OneClickPOS.Properties.Resources.Icon_Cancel;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Image = global::OneClickPOS.Properties.Resources.Icon_Save;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtSalePrice
            // 
            resources.ApplyResources(this.txtSalePrice, "txtSalePrice");
            this.txtSalePrice.BackColor = System.Drawing.SystemColors.Info;
            this.txtSalePrice.Name = "txtSalePrice";
            // 
            // rdbAddPercentToPrice
            // 
            resources.ApplyResources(this.rdbAddPercentToPrice, "rdbAddPercentToPrice");
            this.rdbAddPercentToPrice.Checked = true;
            this.rdbAddPercentToPrice.Name = "rdbAddPercentToPrice";
            this.rdbAddPercentToPrice.TabStop = true;
            this.rdbAddPercentToPrice.UseVisualStyleBackColor = true;
            // 
            // rdbAddValueToPrice
            // 
            resources.ApplyResources(this.rdbAddValueToPrice, "rdbAddValueToPrice");
            this.rdbAddValueToPrice.Name = "rdbAddValueToPrice";
            this.rdbAddValueToPrice.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Controls.Add(this.rdbAddPercentToPrice);
            this.panel3.Controls.Add(this.rdbAddValueToPrice);
            this.panel3.Name = "panel3";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // frmUpdateItemsPrice
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtSalePrice);
            this.Controls.Add(this.txtGainPercent);
            this.Controls.Add(this.gbBill);
            this.Controls.Add(this.rbBill);
            this.Controls.Add(this.gbCategory);
            this.Controls.Add(this.rbCategory);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblId);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "frmUpdateItemsPrice";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.gbCategory.ResumeLayout(false);
            this.gbCategory.PerformLayout();
            this.gbBill.ResumeLayout(false);
            this.gbBill.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCategoryItemsCount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbCategories;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.LinkLabel lbFaceBook;
        private System.Windows.Forms.LinkLabel lbTwitter;
        private System.Windows.Forms.LinkLabel lbInstagram;
        private System.Windows.Forms.RadioButton rbCategory;
        private System.Windows.Forms.GroupBox gbCategory;
        private System.Windows.Forms.RadioButton rbBill;
        private System.Windows.Forms.GroupBox gbBill;
        private System.Windows.Forms.TextBox txtbillNo;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtGainPercent;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSalePrice;
        private System.Windows.Forms.RadioButton rdbAddPercentToPrice;
        private System.Windows.Forms.RadioButton rdbAddValueToPrice;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
    }
}