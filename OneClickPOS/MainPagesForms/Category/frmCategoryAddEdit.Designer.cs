namespace OneClickPOS.MainCodes
{
    partial class frmCategoryAddEdit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCategoryAddEdit));
            this.lblId = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.numNo = new System.Windows.Forms.NumericUpDown();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbMenu = new System.Windows.Forms.ComboBox();
            this.rbNotVisable = new System.Windows.Forms.RadioButton();
            this.rbVisable = new System.Windows.Forms.RadioButton();
            this.cbUseMainPrinter = new System.Windows.Forms.CheckBox();
            this.cmbKitchenPrinter = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnAddPicture = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDiscription = new System.Windows.Forms.RichTextBox();
            this.txtDiscountPer = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.lbFaceBook = new System.Windows.Forms.LinkLabel();
            this.lbTwitter = new System.Windows.Forms.LinkLabel();
            this.lbInstagram = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNo)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // lblId
            // 
            resources.ApplyResources(this.lblId, "lblId");
            this.errorProvider1.SetError(this.lblId, resources.GetString("lblId.Error"));
            this.errorProvider1.SetIconAlignment(this.lblId, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblId.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lblId, ((int)(resources.GetObject("lblId.IconPadding"))));
            this.lblId.Name = "lblId";
            // 
            // lblState
            // 
            resources.ApplyResources(this.lblState, "lblState");
            this.errorProvider1.SetError(this.lblState, resources.GetString("lblState.Error"));
            this.lblState.ForeColor = System.Drawing.Color.Black;
            this.errorProvider1.SetIconAlignment(this.lblState, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblState.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lblState, ((int)(resources.GetObject("lblState.IconPadding"))));
            this.lblState.Name = "lblState";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.errorProvider1.SetError(this.label3, resources.GetString("label3.Error"));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.errorProvider1.SetIconAlignment(this.label3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label3.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label3, ((int)(resources.GetObject("label3.IconPadding"))));
            this.label3.Name = "label3";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            resources.ApplyResources(this.errorProvider1, "errorProvider1");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.lblState);
            this.errorProvider1.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.errorProvider1.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            this.panel1.Name = "panel1";
            // 
            // pictureBox2
            // 
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.BackgroundImage = global::OneClickPOS.Properties.Resources.loooooogo;
            this.errorProvider1.SetError(this.pictureBox2, resources.GetString("pictureBox2.Error"));
            this.errorProvider1.SetIconAlignment(this.pictureBox2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pictureBox2.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.pictureBox2, ((int)(resources.GetObject("pictureBox2.IconPadding"))));
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            // 
            // numNo
            // 
            resources.ApplyResources(this.numNo, "numNo");
            this.numNo.BackColor = System.Drawing.Color.White;
            this.errorProvider1.SetError(this.numNo, resources.GetString("numNo.Error"));
            this.errorProvider1.SetIconAlignment(this.numNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("numNo.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.numNo, ((int)(resources.GetObject("numNo.IconPadding"))));
            this.numNo.Maximum = new decimal(new int[] {
            1874919424,
            2328306,
            0,
            0});
            this.numNo.Name = "numNo";
            this.numNo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.btnClose);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.cmbMenu);
            this.panel2.Controls.Add(this.rbNotVisable);
            this.panel2.Controls.Add(this.rbVisable);
            this.panel2.Controls.Add(this.cbUseMainPrinter);
            this.panel2.Controls.Add(this.cmbKitchenPrinter);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.btnAddPicture);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.txtDiscription);
            this.panel2.Controls.Add(this.txtDiscountPer);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.txtName);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.numNo);
            this.panel2.Controls.Add(this.pictureBox3);
            this.errorProvider1.SetError(this.panel2, resources.GetString("panel2.Error"));
            this.errorProvider1.SetIconAlignment(this.panel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel2.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panel2, ((int)(resources.GetObject("panel2.IconPadding"))));
            this.panel2.Name = "panel2";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.errorProvider1.SetError(this.btnClose, resources.GetString("btnClose.Error"));
            this.btnClose.ForeColor = System.Drawing.Color.Black;
            this.errorProvider1.SetIconAlignment(this.btnClose, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnClose.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.btnClose, ((int)(resources.GetObject("btnClose.IconPadding"))));
            this.btnClose.Image = global::OneClickPOS.Properties.Resources.Icon_Cancel;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.errorProvider1.SetError(this.btnSave, resources.GetString("btnSave.Error"));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.errorProvider1.SetIconAlignment(this.btnSave, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSave.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.btnSave, ((int)(resources.GetObject("btnSave.IconPadding"))));
            this.btnSave.Image = global::OneClickPOS.Properties.Resources.Icon_Save;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.errorProvider1.SetError(this.label5, resources.GetString("label5.Error"));
            this.label5.ForeColor = System.Drawing.SystemColors.WindowText;
            this.errorProvider1.SetIconAlignment(this.label5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label5.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label5, ((int)(resources.GetObject("label5.IconPadding"))));
            this.label5.Name = "label5";
            // 
            // cmbMenu
            // 
            resources.ApplyResources(this.cmbMenu, "cmbMenu");
            this.cmbMenu.DisplayMember = "Category_Name";
            this.errorProvider1.SetError(this.cmbMenu, resources.GetString("cmbMenu.Error"));
            this.cmbMenu.FormattingEnabled = true;
            this.errorProvider1.SetIconAlignment(this.cmbMenu, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbMenu.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbMenu, ((int)(resources.GetObject("cmbMenu.IconPadding"))));
            this.cmbMenu.Name = "cmbMenu";
            this.cmbMenu.ValueMember = "Id";
            // 
            // rbNotVisable
            // 
            resources.ApplyResources(this.rbNotVisable, "rbNotVisable");
            this.errorProvider1.SetError(this.rbNotVisable, resources.GetString("rbNotVisable.Error"));
            this.errorProvider1.SetIconAlignment(this.rbNotVisable, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbNotVisable.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.rbNotVisable, ((int)(resources.GetObject("rbNotVisable.IconPadding"))));
            this.rbNotVisable.Name = "rbNotVisable";
            this.rbNotVisable.UseVisualStyleBackColor = true;
            // 
            // rbVisable
            // 
            resources.ApplyResources(this.rbVisable, "rbVisable");
            this.rbVisable.Checked = true;
            this.errorProvider1.SetError(this.rbVisable, resources.GetString("rbVisable.Error"));
            this.errorProvider1.SetIconAlignment(this.rbVisable, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbVisable.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.rbVisable, ((int)(resources.GetObject("rbVisable.IconPadding"))));
            this.rbVisable.Name = "rbVisable";
            this.rbVisable.TabStop = true;
            this.rbVisable.UseVisualStyleBackColor = true;
            // 
            // cbUseMainPrinter
            // 
            resources.ApplyResources(this.cbUseMainPrinter, "cbUseMainPrinter");
            this.errorProvider1.SetError(this.cbUseMainPrinter, resources.GetString("cbUseMainPrinter.Error"));
            this.errorProvider1.SetIconAlignment(this.cbUseMainPrinter, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cbUseMainPrinter.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cbUseMainPrinter, ((int)(resources.GetObject("cbUseMainPrinter.IconPadding"))));
            this.cbUseMainPrinter.Name = "cbUseMainPrinter";
            this.cbUseMainPrinter.UseVisualStyleBackColor = true;
            this.cbUseMainPrinter.CheckedChanged += new System.EventHandler(this.cbUseMainPrinter_CheckedChanged);
            // 
            // cmbKitchenPrinter
            // 
            resources.ApplyResources(this.cmbKitchenPrinter, "cmbKitchenPrinter");
            this.cmbKitchenPrinter.CausesValidation = false;
            this.cmbKitchenPrinter.DisplayMember = "Category_Name";
            this.errorProvider1.SetError(this.cmbKitchenPrinter, resources.GetString("cmbKitchenPrinter.Error"));
            this.cmbKitchenPrinter.FormattingEnabled = true;
            this.errorProvider1.SetIconAlignment(this.cmbKitchenPrinter, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbKitchenPrinter.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbKitchenPrinter, ((int)(resources.GetObject("cmbKitchenPrinter.IconPadding"))));
            this.cmbKitchenPrinter.Name = "cmbKitchenPrinter";
            this.cmbKitchenPrinter.ValueMember = "Id";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.errorProvider1.SetError(this.label4, resources.GetString("label4.Error"));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.errorProvider1.SetIconAlignment(this.label4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label4.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label4, ((int)(resources.GetObject("label4.IconPadding"))));
            this.label4.Name = "label4";
            // 
            // btnAddPicture
            // 
            resources.ApplyResources(this.btnAddPicture, "btnAddPicture");
            this.btnAddPicture.BackColor = System.Drawing.Color.Transparent;
            this.btnAddPicture.BackgroundImage = global::OneClickPOS.Properties.Resources.UploadFile;
            this.errorProvider1.SetError(this.btnAddPicture, resources.GetString("btnAddPicture.Error"));
            this.btnAddPicture.FlatAppearance.BorderSize = 0;
            this.errorProvider1.SetIconAlignment(this.btnAddPicture, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnAddPicture.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.btnAddPicture, ((int)(resources.GetObject("btnAddPicture.IconPadding"))));
            this.btnAddPicture.Name = "btnAddPicture";
            this.btnAddPicture.UseVisualStyleBackColor = false;
            this.btnAddPicture.Click += new System.EventHandler(this.btnAddPicture_Click);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.errorProvider1.SetError(this.label2, resources.GetString("label2.Error"));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.errorProvider1.SetIconAlignment(this.label2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label2.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label2, ((int)(resources.GetObject("label2.IconPadding"))));
            this.label2.Name = "label2";
            // 
            // txtDiscription
            // 
            resources.ApplyResources(this.txtDiscription, "txtDiscription");
            this.txtDiscription.CausesValidation = false;
            this.errorProvider1.SetError(this.txtDiscription, resources.GetString("txtDiscription.Error"));
            this.errorProvider1.SetIconAlignment(this.txtDiscription, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDiscription.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtDiscription, ((int)(resources.GetObject("txtDiscription.IconPadding"))));
            this.txtDiscription.Name = "txtDiscription";
            // 
            // txtDiscountPer
            // 
            resources.ApplyResources(this.txtDiscountPer, "txtDiscountPer");
            this.errorProvider1.SetError(this.txtDiscountPer, resources.GetString("txtDiscountPer.Error"));
            this.errorProvider1.SetIconAlignment(this.txtDiscountPer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDiscountPer.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtDiscountPer, ((int)(resources.GetObject("txtDiscountPer.IconPadding"))));
            this.txtDiscountPer.Name = "txtDiscountPer";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.errorProvider1.SetError(this.label6, resources.GetString("label6.Error"));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.errorProvider1.SetIconAlignment(this.label6, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label6.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label6, ((int)(resources.GetObject("label6.IconPadding"))));
            this.label6.Name = "label6";
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.errorProvider1.SetError(this.txtName, resources.GetString("txtName.Error"));
            this.errorProvider1.SetIconAlignment(this.txtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtName.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtName, ((int)(resources.GetObject("txtName.IconPadding"))));
            this.txtName.Name = "txtName";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errorProvider1.SetError(this.label1, resources.GetString("label1.Error"));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.errorProvider1.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            // 
            // pictureBox3
            // 
            resources.ApplyResources(this.pictureBox3, "pictureBox3");
            this.pictureBox3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.errorProvider1.SetError(this.pictureBox3, resources.GetString("pictureBox3.Error"));
            this.errorProvider1.SetIconAlignment(this.pictureBox3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pictureBox3.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.pictureBox3, ((int)(resources.GetObject("pictureBox3.IconPadding"))));
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.TabStop = false;
            // 
            // lbFaceBook
            // 
            resources.ApplyResources(this.lbFaceBook, "lbFaceBook");
            this.errorProvider1.SetError(this.lbFaceBook, resources.GetString("lbFaceBook.Error"));
            this.errorProvider1.SetIconAlignment(this.lbFaceBook, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lbFaceBook.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lbFaceBook, ((int)(resources.GetObject("lbFaceBook.IconPadding"))));
            this.lbFaceBook.Image = global::OneClickPOS.Properties.Resources.facebook;
            this.lbFaceBook.Name = "lbFaceBook";
            // 
            // lbTwitter
            // 
            resources.ApplyResources(this.lbTwitter, "lbTwitter");
            this.errorProvider1.SetError(this.lbTwitter, resources.GetString("lbTwitter.Error"));
            this.errorProvider1.SetIconAlignment(this.lbTwitter, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lbTwitter.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lbTwitter, ((int)(resources.GetObject("lbTwitter.IconPadding"))));
            this.lbTwitter.Image = global::OneClickPOS.Properties.Resources.twitter;
            this.lbTwitter.Name = "lbTwitter";
            // 
            // lbInstagram
            // 
            resources.ApplyResources(this.lbInstagram, "lbInstagram");
            this.errorProvider1.SetError(this.lbInstagram, resources.GetString("lbInstagram.Error"));
            this.errorProvider1.SetIconAlignment(this.lbInstagram, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lbInstagram.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lbInstagram, ((int)(resources.GetObject("lbInstagram.IconPadding"))));
            this.lbInstagram.Image = global::OneClickPOS.Properties.Resources.instagram;
            this.lbInstagram.Name = "lbInstagram";
            // 
            // frmCategoryAddEdit
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lbFaceBook);
            this.Controls.Add(this.lbTwitter);
            this.Controls.Add(this.lbInstagram);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblId);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmCategoryAddEdit";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNo)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.NumericUpDown numNo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox txtDiscription;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddPicture;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbKitchenPrinter;
        private System.Windows.Forms.CheckBox cbUseMainPrinter;
        private System.Windows.Forms.RadioButton rbNotVisable;
        private System.Windows.Forms.RadioButton rbVisable;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbMenu;
        private System.Windows.Forms.LinkLabel lbFaceBook;
        private System.Windows.Forms.LinkLabel lbTwitter;
        private System.Windows.Forms.LinkLabel lbInstagram;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtDiscountPer;
        private System.Windows.Forms.Label label6;
    }
}