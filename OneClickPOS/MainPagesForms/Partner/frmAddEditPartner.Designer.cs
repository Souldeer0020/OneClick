using System.Windows.Forms;

namespace OneClickPOS.Partners
{
    partial class frmAddEditPartner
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddEditPartner));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.labelCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.labelPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.labelShare = new System.Windows.Forms.Label();
            this.txtShare = new System.Windows.Forms.TextBox();
            this.labelOpenBal = new System.Windows.Forms.Label();
            this.txtOpenBal = new System.Windows.Forms.TextBox();
            this.labelAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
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
            this.panelBody.Controls.Add(this.labelAddress);
            this.panelBody.Controls.Add(this.labelCode);
            this.panelBody.Controls.Add(this.txtCode);
            this.panelBody.Controls.Add(this.labelName);
            this.panelBody.Controls.Add(this.txtName);
            this.panelBody.Controls.Add(this.labelPhone);
            this.panelBody.Controls.Add(this.txtPhone);
            this.panelBody.Controls.Add(this.labelShare);
            this.panelBody.Controls.Add(this.txtShare);
            this.panelBody.Controls.Add(this.labelOpenBal);
            this.panelBody.Controls.Add(this.txtOpenBal);
            this.panelBody.Controls.Add(this.labelNotes);
            this.panelBody.Controls.Add(this.txtNotes);
            this.panelBody.Controls.Add(this.btnSave);
            this.panelBody.Controls.Add(this.btnClose);
            this.panelBody.Controls.Add(this.txtAddress);
            this.panelBody.Name = "panelBody";
            // 
            // labelCode
            // 
            resources.ApplyResources(this.labelCode, "labelCode");
            this.labelCode.Name = "labelCode";
            // 
            // txtCode
            // 
            resources.ApplyResources(this.txtCode, "txtCode");
            this.txtCode.Name = "txtCode";
            // 
            // labelName
            // 
            resources.ApplyResources(this.labelName, "labelName");
            this.labelName.Name = "labelName";
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.Name = "txtName";
            // 
            // labelPhone
            // 
            resources.ApplyResources(this.labelPhone, "labelPhone");
            this.labelPhone.Name = "labelPhone";
            // 
            // txtPhone
            // 
            resources.ApplyResources(this.txtPhone, "txtPhone");
            this.txtPhone.Name = "txtPhone";
            // 
            // labelShare
            // 
            resources.ApplyResources(this.labelShare, "labelShare");
            this.labelShare.Name = "labelShare";
            // 
            // txtShare
            // 
            resources.ApplyResources(this.txtShare, "txtShare");
            this.txtShare.Name = "txtShare";
            // 
            // labelOpenBal
            // 
            resources.ApplyResources(this.labelOpenBal, "labelOpenBal");
            this.labelOpenBal.Name = "labelOpenBal";
            // 
            // txtOpenBal
            // 
            resources.ApplyResources(this.txtOpenBal, "txtOpenBal");
            this.txtOpenBal.Name = "txtOpenBal";
            // 
            // labelAddress
            // 
            resources.ApplyResources(this.labelAddress, "labelAddress");
            this.labelAddress.Name = "labelAddress";
            // 
            // txtAddress
            // 
            resources.ApplyResources(this.txtAddress, "txtAddress");
            this.txtAddress.Name = "txtAddress";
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
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmAddEditPartner
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddEditPartner";
            this.panel1.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private Label lblTitle;
        private Panel panelBody;
        private Label labelCode;
        private TextBox txtCode;
        private Label labelName;
        private TextBox txtName;
        private Label labelPhone;
        private TextBox txtPhone;
        private Label labelShare;
        private TextBox txtShare;
        private Label labelOpenBal;
        private TextBox txtOpenBal;
        private Label labelAddress;
        private TextBox txtAddress;
        private Label labelNotes;
        private RichTextBox txtNotes;
        private Button btnSave;
        private Button btnClose;
    }
}