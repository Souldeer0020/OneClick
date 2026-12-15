namespace OneClickPOS.Assets
{
    partial class frmAddEditCategory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddEditCategory));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.labelCategoryCode = new System.Windows.Forms.Label();
            this.txtCategoryCode = new System.Windows.Forms.TextBox();
            this.labelCategoryName = new System.Windows.Forms.Label();
            this.txtCategoryName = new System.Windows.Forms.TextBox();
            this.labelDepRate = new System.Windows.Forms.Label();
            this.txtDepRate = new System.Windows.Forms.TextBox();
            this.labelLifeMonths = new System.Windows.Forms.Label();
            this.numLifeMonths = new System.Windows.Forms.NumericUpDown();
            this.labelNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.RichTextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLifeMonths)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Name = "panel1";
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.Name = "lblTitle";
            // 
            // panelBody
            // 
            resources.ApplyResources(this.panelBody, "panelBody");
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.labelCategoryCode);
            this.panelBody.Controls.Add(this.txtCategoryCode);
            this.panelBody.Controls.Add(this.labelCategoryName);
            this.panelBody.Controls.Add(this.txtCategoryName);
            this.panelBody.Controls.Add(this.labelDepRate);
            this.panelBody.Controls.Add(this.txtDepRate);
            this.panelBody.Controls.Add(this.labelLifeMonths);
            this.panelBody.Controls.Add(this.numLifeMonths);
            this.panelBody.Controls.Add(this.labelNotes);
            this.panelBody.Controls.Add(this.txtNotes);
            this.panelBody.Controls.Add(this.btnSave);
            this.panelBody.Controls.Add(this.btnClose);
            this.panelBody.Name = "panelBody";
            // 
            // labelCategoryCode
            // 
            resources.ApplyResources(this.labelCategoryCode, "labelCategoryCode");
            this.labelCategoryCode.Name = "labelCategoryCode";
            // 
            // txtCategoryCode
            // 
            resources.ApplyResources(this.txtCategoryCode, "txtCategoryCode");
            this.txtCategoryCode.Name = "txtCategoryCode";
            // 
            // labelCategoryName
            // 
            resources.ApplyResources(this.labelCategoryName, "labelCategoryName");
            this.labelCategoryName.Name = "labelCategoryName";
            // 
            // txtCategoryName
            // 
            resources.ApplyResources(this.txtCategoryName, "txtCategoryName");
            this.txtCategoryName.Name = "txtCategoryName";
            // 
            // labelDepRate
            // 
            resources.ApplyResources(this.labelDepRate, "labelDepRate");
            this.labelDepRate.Name = "labelDepRate";
            // 
            // txtDepRate
            // 
            resources.ApplyResources(this.txtDepRate, "txtDepRate");
            this.txtDepRate.Name = "txtDepRate";
            // 
            // labelLifeMonths
            // 
            resources.ApplyResources(this.labelLifeMonths, "labelLifeMonths");
            this.labelLifeMonths.Name = "labelLifeMonths";
            // 
            // numLifeMonths
            // 
            resources.ApplyResources(this.numLifeMonths, "numLifeMonths");
            this.numLifeMonths.Maximum = new decimal(new int[] {
            1200,
            0,
            0,
            0});
            this.numLifeMonths.Name = "numLifeMonths";
            // 
            // labelNotes
            // 
            resources.ApplyResources(this.labelNotes, "labelNotes");
            this.labelNotes.Name = "labelNotes";
            // 
            // txtNotes
            // 
            resources.ApplyResources(this.txtNotes, "txtNotes");
            this.txtNotes.Name = "txtNotes";
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSave.Image = global::OneClickPOS.Properties.Resources.Icon_Save;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnClose.Image = global::OneClickPOS.Properties.Resources.Icon_Cancel;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmAddEditCategory
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddEditCategory";
            this.Load += new System.EventHandler(this.frmAddEditCategory_Load);
            this.panel1.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLifeMonths)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label labelCategoryCode;
        private System.Windows.Forms.TextBox txtCategoryCode;
        private System.Windows.Forms.Label labelCategoryName;
        private System.Windows.Forms.TextBox txtCategoryName;
        private System.Windows.Forms.Label labelDepRate;
        private System.Windows.Forms.TextBox txtDepRate;
        private System.Windows.Forms.Label labelLifeMonths;
        private System.Windows.Forms.NumericUpDown numLifeMonths;
        private System.Windows.Forms.Label labelNotes;
        private System.Windows.Forms.RichTextBox txtNotes;
    }
}