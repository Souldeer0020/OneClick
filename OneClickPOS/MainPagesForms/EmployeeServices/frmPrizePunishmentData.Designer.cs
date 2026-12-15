namespace OneClickPOS.EmployeeServices
{
    partial class frmPrizePunishmentData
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrizePunishmentData));
            this.lblId = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbBranches = new System.Windows.Forms.ComboBox();
            this.rdbPenalties = new System.Windows.Forms.RadioButton();
            this.rdbIncentives = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.numNo = new System.Windows.Forms.NumericUpDown();
            this.txtReason = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.RichTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbEmployees = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtValue = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblState = new System.Windows.Forms.Label();
            this.lbFaceBook = new System.Windows.Forms.LinkLabel();
            this.lbTwitter = new System.Windows.Forms.LinkLabel();
            this.lbInstagram = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNo)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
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
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            resources.ApplyResources(this.errorProvider1, "errorProvider1");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.cmbBranches);
            this.panel1.Controls.Add(this.rdbPenalties);
            this.panel1.Controls.Add(this.rdbIncentives);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.numNo);
            this.panel1.Controls.Add(this.txtReason);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtNotes);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cmbEmployees);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.txtValue);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.dtpDate);
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.btnSave);
            this.errorProvider1.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errorProvider1.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            this.panel1.Name = "panel1";
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.BackgroundImage = global::OneClickPOS.Properties.Resources.category1;
            this.errorProvider1.SetError(this.btnSearch, resources.GetString("btnSearch.Error"));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.errorProvider1.SetIconAlignment(this.btnSearch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSearch.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.btnSearch, ((int)(resources.GetObject("btnSearch.IconPadding"))));
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.errorProvider1.SetError(this.label5, resources.GetString("label5.Error"));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.errorProvider1.SetIconAlignment(this.label5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label5.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label5, ((int)(resources.GetObject("label5.IconPadding"))));
            this.label5.Name = "label5";
            // 
            // cmbBranches
            // 
            resources.ApplyResources(this.cmbBranches, "cmbBranches");
            this.errorProvider1.SetError(this.cmbBranches, resources.GetString("cmbBranches.Error"));
            this.cmbBranches.FormattingEnabled = true;
            this.errorProvider1.SetIconAlignment(this.cmbBranches, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranches.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbBranches, ((int)(resources.GetObject("cmbBranches.IconPadding"))));
            this.cmbBranches.Name = "cmbBranches";
            this.cmbBranches.SelectedIndexChanged += new System.EventHandler(this.cmbBranches_SelectedIndexChanged);
            // 
            // rdbPenalties
            // 
            resources.ApplyResources(this.rdbPenalties, "rdbPenalties");
            this.errorProvider1.SetError(this.rdbPenalties, resources.GetString("rdbPenalties.Error"));
            this.errorProvider1.SetIconAlignment(this.rdbPenalties, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rdbPenalties.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.rdbPenalties, ((int)(resources.GetObject("rdbPenalties.IconPadding"))));
            this.rdbPenalties.Name = "rdbPenalties";
            this.rdbPenalties.UseVisualStyleBackColor = true;
            this.rdbPenalties.CheckedChanged += new System.EventHandler(this.rdbPenalties_CheckedChanged);
            // 
            // rdbIncentives
            // 
            resources.ApplyResources(this.rdbIncentives, "rdbIncentives");
            this.errorProvider1.SetError(this.rdbIncentives, resources.GetString("rdbIncentives.Error"));
            this.errorProvider1.SetIconAlignment(this.rdbIncentives, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rdbIncentives.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.rdbIncentives, ((int)(resources.GetObject("rdbIncentives.IconPadding"))));
            this.rdbIncentives.Name = "rdbIncentives";
            this.rdbIncentives.UseVisualStyleBackColor = true;
            this.rdbIncentives.CheckedChanged += new System.EventHandler(this.rdbIncentives_CheckedChanged);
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
            // numNo
            // 
            resources.ApplyResources(this.numNo, "numNo");
            this.numNo.BackColor = System.Drawing.Color.White;
            this.errorProvider1.SetError(this.numNo, resources.GetString("numNo.Error"));
            this.errorProvider1.SetIconAlignment(this.numNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("numNo.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.numNo, ((int)(resources.GetObject("numNo.IconPadding"))));
            this.numNo.Maximum = new decimal(new int[] {
            1569325056,
            23283064,
            0,
            0});
            this.numNo.Name = "numNo";
            this.numNo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtReason
            // 
            resources.ApplyResources(this.txtReason, "txtReason");
            this.errorProvider1.SetError(this.txtReason, resources.GetString("txtReason.Error"));
            this.errorProvider1.SetIconAlignment(this.txtReason, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtReason.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtReason, ((int)(resources.GetObject("txtReason.IconPadding"))));
            this.txtReason.Name = "txtReason";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errorProvider1.SetError(this.label1, resources.GetString("label1.Error"));
            this.errorProvider1.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            // 
            // txtNotes
            // 
            resources.ApplyResources(this.txtNotes, "txtNotes");
            this.errorProvider1.SetError(this.txtNotes, resources.GetString("txtNotes.Error"));
            this.errorProvider1.SetIconAlignment(this.txtNotes, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNotes.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtNotes, ((int)(resources.GetObject("txtNotes.IconPadding"))));
            this.txtNotes.Name = "txtNotes";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.errorProvider1.SetError(this.label2, resources.GetString("label2.Error"));
            this.errorProvider1.SetIconAlignment(this.label2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label2.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label2, ((int)(resources.GetObject("label2.IconPadding"))));
            this.label2.Name = "label2";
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
            // cmbEmployees
            // 
            resources.ApplyResources(this.cmbEmployees, "cmbEmployees");
            this.errorProvider1.SetError(this.cmbEmployees, resources.GetString("cmbEmployees.Error"));
            this.cmbEmployees.FormattingEnabled = true;
            this.errorProvider1.SetIconAlignment(this.cmbEmployees, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbEmployees.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbEmployees, ((int)(resources.GetObject("cmbEmployees.IconPadding"))));
            this.cmbEmployees.Name = "cmbEmployees";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.errorProvider1.SetError(this.label10, resources.GetString("label10.Error"));
            this.errorProvider1.SetIconAlignment(this.label10, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label10.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label10, ((int)(resources.GetObject("label10.IconPadding"))));
            this.label10.Name = "label10";
            // 
            // txtValue
            // 
            resources.ApplyResources(this.txtValue, "txtValue");
            this.txtValue.BackColor = System.Drawing.Color.White;
            this.errorProvider1.SetError(this.txtValue, resources.GetString("txtValue.Error"));
            this.errorProvider1.SetIconAlignment(this.txtValue, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtValue.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtValue, ((int)(resources.GetObject("txtValue.IconPadding"))));
            this.txtValue.Name = "txtValue";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.errorProvider1.SetError(this.label12, resources.GetString("label12.Error"));
            this.errorProvider1.SetIconAlignment(this.label12, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label12.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label12, ((int)(resources.GetObject("label12.IconPadding"))));
            this.label12.Name = "label12";
            // 
            // dtpDate
            // 
            resources.ApplyResources(this.dtpDate, "dtpDate");
            this.errorProvider1.SetError(this.dtpDate, resources.GetString("dtpDate.Error"));
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.errorProvider1.SetIconAlignment(this.dtpDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtpDate.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.dtpDate, ((int)(resources.GetObject("dtpDate.IconPadding"))));
            this.dtpDate.Name = "dtpDate";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.errorProvider1.SetError(this.btnCancel, resources.GetString("btnCancel.Error"));
            this.btnCancel.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.errorProvider1.SetIconAlignment(this.btnCancel, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCancel.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.btnCancel, ((int)(resources.GetObject("btnCancel.IconPadding"))));
            this.btnCancel.Image = global::OneClickPOS.Properties.Resources.Icon_Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.errorProvider1.SetError(this.btnSave, resources.GetString("btnSave.Error"));
            this.btnSave.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.errorProvider1.SetIconAlignment(this.btnSave, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSave.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.btnSave, ((int)(resources.GetObject("btnSave.IconPadding"))));
            this.btnSave.Image = global::OneClickPOS.Properties.Resources.Icon_Save;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel3.Controls.Add(this.pictureBox2);
            this.panel3.Controls.Add(this.lblState);
            this.errorProvider1.SetError(this.panel3, resources.GetString("panel3.Error"));
            this.panel3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.errorProvider1.SetIconAlignment(this.panel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel3.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panel3, ((int)(resources.GetObject("panel3.IconPadding"))));
            this.panel3.Name = "panel3";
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
            // lblState
            // 
            resources.ApplyResources(this.lblState, "lblState");
            this.errorProvider1.SetError(this.lblState, resources.GetString("lblState.Error"));
            this.lblState.ForeColor = System.Drawing.Color.Black;
            this.errorProvider1.SetIconAlignment(this.lblState, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblState.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lblState, ((int)(resources.GetObject("lblState.IconPadding"))));
            this.lblState.Name = "lblState";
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
            // frmPrizePunishmentData
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lbFaceBook);
            this.Controls.Add(this.lbTwitter);
            this.Controls.Add(this.lbInstagram);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblId);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPrizePunishmentData";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNo)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.Label lblId;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtValue;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        internal System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbEmployees;
        private System.Windows.Forms.RichTextBox txtNotes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox txtReason;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numNo;
        private System.Windows.Forms.RadioButton rdbIncentives;
        private System.Windows.Forms.RadioButton rdbPenalties;
        private System.Windows.Forms.LinkLabel lbFaceBook;
        private System.Windows.Forms.LinkLabel lbTwitter;
        private System.Windows.Forms.LinkLabel lbInstagram;
        internal System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbBranches;
        private System.Windows.Forms.Button btnSearch;
    }
}