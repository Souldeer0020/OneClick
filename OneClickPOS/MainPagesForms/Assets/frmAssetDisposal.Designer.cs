using System.Windows.Forms;

namespace OneClickPOS.Assets
{
    partial class frmAssetDisposal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAssetDisposal));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.labelType = new System.Windows.Forms.Label();
            this.cmbDisposalType = new System.Windows.Forms.ComboBox();
            this.labelDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.labelSaleAmount = new System.Windows.Forms.Label();
            this.txtSaleAmount = new System.Windows.Forms.TextBox();
            this.labelSafe = new System.Windows.Forms.Label();
            this.cmbMoneySafe = new System.Windows.Forms.ComboBox();
            this.labelNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.RichTextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.lblTitle);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.Name = "lblTitle";
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.labelType);
            this.panelBody.Controls.Add(this.cmbDisposalType);
            this.panelBody.Controls.Add(this.labelDate);
            this.panelBody.Controls.Add(this.dtpDate);
            this.panelBody.Controls.Add(this.labelSaleAmount);
            this.panelBody.Controls.Add(this.txtSaleAmount);
            this.panelBody.Controls.Add(this.labelSafe);
            this.panelBody.Controls.Add(this.cmbMoneySafe);
            this.panelBody.Controls.Add(this.labelNotes);
            this.panelBody.Controls.Add(this.txtNotes);
            this.panelBody.Controls.Add(this.btnSave);
            this.panelBody.Controls.Add(this.btnClose);
            resources.ApplyResources(this.panelBody, "panelBody");
            this.panelBody.Name = "panelBody";
            // 
            // labelType
            // 
            resources.ApplyResources(this.labelType, "labelType");
            this.labelType.Name = "labelType";
            this.labelType.Click += new System.EventHandler(this.labelType_Click);
            // 
            // cmbDisposalType
            // 
            this.cmbDisposalType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbDisposalType, "cmbDisposalType");
            this.cmbDisposalType.Name = "cmbDisposalType";
            this.cmbDisposalType.SelectedIndexChanged += new System.EventHandler(this.cmbDisposalType_SelectedIndexChanged);
            // 
            // labelDate
            // 
            resources.ApplyResources(this.labelDate, "labelDate");
            this.labelDate.Name = "labelDate";
            // 
            // dtpDate
            // 
            resources.ApplyResources(this.dtpDate, "dtpDate");
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Name = "dtpDate";
            // 
            // labelSaleAmount
            // 
            resources.ApplyResources(this.labelSaleAmount, "labelSaleAmount");
            this.labelSaleAmount.Name = "labelSaleAmount";
            // 
            // txtSaleAmount
            // 
            resources.ApplyResources(this.txtSaleAmount, "txtSaleAmount");
            this.txtSaleAmount.Name = "txtSaleAmount";
            // 
            // labelSafe
            // 
            resources.ApplyResources(this.labelSafe, "labelSafe");
            this.labelSafe.Name = "labelSafe";
            // 
            // cmbMoneySafe
            // 
            this.cmbMoneySafe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbMoneySafe, "cmbMoneySafe");
            this.cmbMoneySafe.Name = "cmbMoneySafe";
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
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmAssetDisposal
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAssetDisposal";
            this.Load += new System.EventHandler(this.frmAssetDisposal_Load);
            this.panel1.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private Label lblTitle;
        private Panel panelBody;
        private Label labelType;
        private ComboBox cmbDisposalType;
        private Label labelDate;
        private DateTimePicker dtpDate;
        private Label labelSaleAmount;
        private TextBox txtSaleAmount;
        private Label labelSafe;
        private ComboBox cmbMoneySafe;
        private Label labelNotes;
        private RichTextBox txtNotes;
        private Button btnSave;
        private Button btnClose;
    }
}