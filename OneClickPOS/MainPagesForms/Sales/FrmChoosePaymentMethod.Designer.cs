namespace OneClickPOS.MainPagesForms
{
    partial class FrmChoosePaymentMethod
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmChoosePaymentMethod));
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelContent = new System.Windows.Forms.Panel();
            this.groupBoxSdad = new System.Windows.Forms.GroupBox();
            this.rdbAagel = new System.Windows.Forms.RadioButton();
            this.rdbNakdy = new System.Windows.Forms.RadioButton();
            this.groupBoxPayment = new System.Windows.Forms.GroupBox();
            this.rdbMainSafe = new System.Windows.Forms.RadioButton();
            this.rdbInsta = new System.Windows.Forms.RadioButton();
            this.rdbVodaCash = new System.Windows.Forms.RadioButton();
            this.cbPaymentMethods2 = new System.Windows.Forms.RadioButton();
            this.cbUseMoneySafe = new System.Windows.Forms.CheckBox();
            this.cmbMoneySafe = new System.Windows.Forms.ComboBox();
            this.panelTotals = new System.Windows.Forms.Panel();
            this.label299 = new System.Windows.Forms.Label();
            this.txtPaids = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtFinals = new System.Windows.Forms.TextBox();
            this.panelHeaderLine = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblState = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelMain.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.groupBoxSdad.SuspendLayout();
            this.groupBoxPayment.SuspendLayout();
            this.panelTotals.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelMain.Controls.Add(this.panelContent);
            this.panelMain.Controls.Add(this.panelHeaderLine);
            this.panelMain.Controls.Add(this.panel1);
            resources.ApplyResources(this.panelMain, "panelMain");
            this.panelMain.Name = "panelMain";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.groupBoxSdad);
            this.panelContent.Controls.Add(this.groupBoxPayment);
            this.panelContent.Controls.Add(this.cbUseMoneySafe);
            this.panelContent.Controls.Add(this.cmbMoneySafe);
            this.panelContent.Controls.Add(this.panelTotals);
            resources.ApplyResources(this.panelContent, "panelContent");
            this.panelContent.Name = "panelContent";
            // 
            // groupBoxSdad
            // 
            this.groupBoxSdad.Controls.Add(this.rdbAagel);
            this.groupBoxSdad.Controls.Add(this.rdbNakdy);
            resources.ApplyResources(this.groupBoxSdad, "groupBoxSdad");
            this.groupBoxSdad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.groupBoxSdad.Name = "groupBoxSdad";
            this.groupBoxSdad.TabStop = false;
            // 
            // rdbAagel
            // 
            resources.ApplyResources(this.rdbAagel, "rdbAagel");
            this.rdbAagel.Name = "rdbAagel";
            this.rdbAagel.UseVisualStyleBackColor = true;
            // 
            // rdbNakdy
            // 
            resources.ApplyResources(this.rdbNakdy, "rdbNakdy");
            this.rdbNakdy.Checked = true;
            this.rdbNakdy.Name = "rdbNakdy";
            this.rdbNakdy.TabStop = true;
            this.rdbNakdy.UseVisualStyleBackColor = true;
            // 
            // groupBoxPayment
            // 
            this.groupBoxPayment.Controls.Add(this.rdbMainSafe);
            this.groupBoxPayment.Controls.Add(this.rdbInsta);
            this.groupBoxPayment.Controls.Add(this.rdbVodaCash);
            this.groupBoxPayment.Controls.Add(this.cbPaymentMethods2);
            resources.ApplyResources(this.groupBoxPayment, "groupBoxPayment");
            this.groupBoxPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.groupBoxPayment.Name = "groupBoxPayment";
            this.groupBoxPayment.TabStop = false;
            // 
            // rdbMainSafe
            // 
            resources.ApplyResources(this.rdbMainSafe, "rdbMainSafe");
            this.rdbMainSafe.Checked = true;
            this.rdbMainSafe.Name = "rdbMainSafe";
            this.rdbMainSafe.TabStop = true;
            this.rdbMainSafe.UseVisualStyleBackColor = true;
            this.rdbMainSafe.CheckedChanged += new System.EventHandler(this.rdbMainSafe_CheckedChanged);
            // 
            // rdbInsta
            // 
            resources.ApplyResources(this.rdbInsta, "rdbInsta");
            this.rdbInsta.Name = "rdbInsta";
            this.rdbInsta.UseVisualStyleBackColor = true;
            this.rdbInsta.CheckedChanged += new System.EventHandler(this.rdbInstaSafe_CheckedChanged);
            // 
            // rdbVodaCash
            // 
            resources.ApplyResources(this.rdbVodaCash, "rdbVodaCash");
            this.rdbVodaCash.Name = "rdbVodaCash";
            this.rdbVodaCash.UseVisualStyleBackColor = true;
            this.rdbVodaCash.CheckedChanged += new System.EventHandler(this.rdbVodafoneCashSafe_CheckedChanged);
            // 
            // cbPaymentMethods2
            // 
            resources.ApplyResources(this.cbPaymentMethods2, "cbPaymentMethods2");
            this.cbPaymentMethods2.Name = "cbPaymentMethods2";
            this.cbPaymentMethods2.UseVisualStyleBackColor = true;
            this.cbPaymentMethods2.CheckedChanged += new System.EventHandler(this.cbPaymentMethods_CheckedChanged);
            // 
            // cbUseMoneySafe
            // 
            resources.ApplyResources(this.cbUseMoneySafe, "cbUseMoneySafe");
            this.cbUseMoneySafe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.cbUseMoneySafe.Name = "cbUseMoneySafe";
            this.cbUseMoneySafe.UseVisualStyleBackColor = true;
            // 
            // cmbMoneySafe
            // 
            this.cmbMoneySafe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbMoneySafe, "cmbMoneySafe");
            this.cmbMoneySafe.FormattingEnabled = true;
            this.cmbMoneySafe.Name = "cmbMoneySafe";
            // 
            // panelTotals
            // 
            this.panelTotals.Controls.Add(this.label299);
            this.panelTotals.Controls.Add(this.txtPaids);
            this.panelTotals.Controls.Add(this.label21);
            this.panelTotals.Controls.Add(this.txtFinals);
            resources.ApplyResources(this.panelTotals, "panelTotals");
            this.panelTotals.Name = "panelTotals";
            this.panelTotals.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTotals_Paint);
            // 
            // label299
            // 
            resources.ApplyResources(this.label299, "label299");
            this.label299.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.label299.Name = "label299";
            // 
            // txtPaids
            // 
            this.txtPaids.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            resources.ApplyResources(this.txtPaids, "txtPaids");
            this.txtPaids.ForeColor = System.Drawing.Color.Black;
            this.txtPaids.Name = "txtPaids";
            // 
            // label21
            // 
            resources.ApplyResources(this.label21, "label21");
            this.label21.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.label21.Name = "label21";
            // 
            // txtFinals
            // 
            this.txtFinals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            resources.ApplyResources(this.txtFinals, "txtFinals");
            this.txtFinals.ForeColor = System.Drawing.Color.Black;
            this.txtFinals.Name = "txtFinals";
            this.txtFinals.ReadOnly = true;
            // 
            // panelHeaderLine
            // 
            this.panelHeaderLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            resources.ApplyResources(this.panelHeaderLine, "panelHeaderLine");
            this.panelHeaderLine.Name = "panelHeaderLine";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.lblState);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // pictureBox2
            // 
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.Image = global::OneClickPOS.Properties.Resources.loooooogo;
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            // 
            // lblState
            // 
            resources.ApplyResources(this.lblState, "lblState");
            this.lblState.ForeColor = System.Drawing.Color.White;
            this.lblState.Name = "lblState";
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.btnCancel);
            resources.ApplyResources(this.panelFooter, "panelFooter");
            this.panelFooter.Name = "panelFooter";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // FrmChoosePaymentMethod
            // 
            this.Appearance.Options.UseFont = true;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmChoosePaymentMethod";
            this.Load += new System.EventHandler(this.FrmChoosePaymentMethod_Load);
            this.panelMain.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.groupBoxSdad.ResumeLayout(false);
            this.groupBoxSdad.PerformLayout();
            this.groupBoxPayment.ResumeLayout(false);
            this.groupBoxPayment.PerformLayout();
            this.panelTotals.ResumeLayout(false);
            this.panelTotals.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeaderLine;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.GroupBox groupBoxSdad;
        private System.Windows.Forms.RadioButton rdbAagel;
        private System.Windows.Forms.RadioButton rdbNakdy;
        private System.Windows.Forms.GroupBox groupBoxPayment;
        private System.Windows.Forms.RadioButton rdbMainSafe;
        private System.Windows.Forms.RadioButton rdbInsta;
        private System.Windows.Forms.RadioButton rdbVodaCash;
        private System.Windows.Forms.RadioButton cbPaymentMethods2;
        private System.Windows.Forms.CheckBox cbUseMoneySafe;
        private System.Windows.Forms.ComboBox cmbMoneySafe;
        private System.Windows.Forms.Panel panelTotals;
        private System.Windows.Forms.Label label299;
        private System.Windows.Forms.TextBox txtPaids;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtFinals;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}