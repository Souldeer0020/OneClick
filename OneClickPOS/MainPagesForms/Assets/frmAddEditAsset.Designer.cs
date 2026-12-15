using System.Windows.Forms;

namespace OneClickPOS.Assets
{
    partial class frmAddEditAsset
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddEditAsset));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.lblAssetCode = new System.Windows.Forms.Label();
            this.txtAssetCode = new System.Windows.Forms.TextBox();
            this.lblAssetName = new System.Windows.Forms.Label();
            this.txtAssetName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblPurchaseDate = new System.Windows.Forms.Label();
            this.dtpPurchaseDate = new System.Windows.Forms.DateTimePicker();
            this.lblServiceStartDate = new System.Windows.Forms.Label();
            this.dtpServiceStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblPurchaseCost = new System.Windows.Forms.Label();
            this.txtPurchaseCost = new System.Windows.Forms.TextBox();
            this.lblAdditionalCosts = new System.Windows.Forms.Label();
            this.txtAdditionalCosts = new System.Windows.Forms.TextBox();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.txtTotalCost = new System.Windows.Forms.TextBox();
            this.lblSalvageValue = new System.Windows.Forms.Label();
            this.txtSalvageValue = new System.Windows.Forms.TextBox();
            this.lblLifeMonths = new System.Windows.Forms.Label();
            this.numLifeMonths = new System.Windows.Forms.NumericUpDown();
            this.lblDepRate = new System.Windows.Forms.Label();
            this.txtDepRate = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.cbUseSafe = new System.Windows.Forms.CheckBox();
            this.cmbMoneySafe = new System.Windows.Forms.ComboBox();
            this.lblNotes = new System.Windows.Forms.Label();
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
            this.panelBody.Controls.Add(this.lblAssetCode);
            this.panelBody.Controls.Add(this.txtAssetCode);
            this.panelBody.Controls.Add(this.lblAssetName);
            this.panelBody.Controls.Add(this.txtAssetName);
            this.panelBody.Controls.Add(this.lblCategory);
            this.panelBody.Controls.Add(this.cmbCategory);
            this.panelBody.Controls.Add(this.lblBranch);
            this.panelBody.Controls.Add(this.cmbBranch);
            this.panelBody.Controls.Add(this.lblPurchaseDate);
            this.panelBody.Controls.Add(this.dtpPurchaseDate);
            this.panelBody.Controls.Add(this.lblServiceStartDate);
            this.panelBody.Controls.Add(this.dtpServiceStartDate);
            this.panelBody.Controls.Add(this.lblPurchaseCost);
            this.panelBody.Controls.Add(this.txtPurchaseCost);
            this.panelBody.Controls.Add(this.lblAdditionalCosts);
            this.panelBody.Controls.Add(this.txtAdditionalCosts);
            this.panelBody.Controls.Add(this.lblTotalCost);
            this.panelBody.Controls.Add(this.txtTotalCost);
            this.panelBody.Controls.Add(this.lblSalvageValue);
            this.panelBody.Controls.Add(this.txtSalvageValue);
            this.panelBody.Controls.Add(this.lblLifeMonths);
            this.panelBody.Controls.Add(this.numLifeMonths);
            this.panelBody.Controls.Add(this.lblDepRate);
            this.panelBody.Controls.Add(this.txtDepRate);
            this.panelBody.Controls.Add(this.lblStatus);
            this.panelBody.Controls.Add(this.cmbStatus);
            this.panelBody.Controls.Add(this.cbUseSafe);
            this.panelBody.Controls.Add(this.cmbMoneySafe);
            this.panelBody.Controls.Add(this.lblNotes);
            this.panelBody.Controls.Add(this.txtNotes);
            this.panelBody.Controls.Add(this.btnSave);
            this.panelBody.Controls.Add(this.btnClose);
            this.panelBody.Name = "panelBody";
            this.panelBody.Paint += new System.Windows.Forms.PaintEventHandler(this.panelBody_Paint);
            // 
            // lblAssetCode
            // 
            resources.ApplyResources(this.lblAssetCode, "lblAssetCode");
            this.lblAssetCode.Name = "lblAssetCode";
            // 
            // txtAssetCode
            // 
            resources.ApplyResources(this.txtAssetCode, "txtAssetCode");
            this.txtAssetCode.Name = "txtAssetCode";
            // 
            // lblAssetName
            // 
            resources.ApplyResources(this.lblAssetName, "lblAssetName");
            this.lblAssetName.Name = "lblAssetName";
            // 
            // txtAssetName
            // 
            resources.ApplyResources(this.txtAssetName, "txtAssetName");
            this.txtAssetName.Name = "txtAssetName";
            // 
            // lblCategory
            // 
            resources.ApplyResources(this.lblCategory, "lblCategory");
            this.lblCategory.Name = "lblCategory";
            // 
            // cmbCategory
            // 
            resources.ApplyResources(this.cmbCategory, "cmbCategory");
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.Name = "lblBranch";
            // 
            // cmbBranch
            // 
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.Name = "cmbBranch";
            // 
            // lblPurchaseDate
            // 
            resources.ApplyResources(this.lblPurchaseDate, "lblPurchaseDate");
            this.lblPurchaseDate.Name = "lblPurchaseDate";
            // 
            // dtpPurchaseDate
            // 
            resources.ApplyResources(this.dtpPurchaseDate, "dtpPurchaseDate");
            this.dtpPurchaseDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPurchaseDate.Name = "dtpPurchaseDate";
            // 
            // lblServiceStartDate
            // 
            resources.ApplyResources(this.lblServiceStartDate, "lblServiceStartDate");
            this.lblServiceStartDate.Name = "lblServiceStartDate";
            // 
            // dtpServiceStartDate
            // 
            resources.ApplyResources(this.dtpServiceStartDate, "dtpServiceStartDate");
            this.dtpServiceStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpServiceStartDate.Name = "dtpServiceStartDate";
            // 
            // lblPurchaseCost
            // 
            resources.ApplyResources(this.lblPurchaseCost, "lblPurchaseCost");
            this.lblPurchaseCost.Name = "lblPurchaseCost";
            // 
            // txtPurchaseCost
            // 
            resources.ApplyResources(this.txtPurchaseCost, "txtPurchaseCost");
            this.txtPurchaseCost.Name = "txtPurchaseCost";
            this.txtPurchaseCost.TextChanged += new System.EventHandler(this.Cost_TextChanged);
            // 
            // lblAdditionalCosts
            // 
            resources.ApplyResources(this.lblAdditionalCosts, "lblAdditionalCosts");
            this.lblAdditionalCosts.Name = "lblAdditionalCosts";
            // 
            // txtAdditionalCosts
            // 
            resources.ApplyResources(this.txtAdditionalCosts, "txtAdditionalCosts");
            this.txtAdditionalCosts.Name = "txtAdditionalCosts";
            this.txtAdditionalCosts.TextChanged += new System.EventHandler(this.Cost_TextChanged);
            // 
            // lblTotalCost
            // 
            resources.ApplyResources(this.lblTotalCost, "lblTotalCost");
            this.lblTotalCost.Name = "lblTotalCost";
            // 
            // txtTotalCost
            // 
            resources.ApplyResources(this.txtTotalCost, "txtTotalCost");
            this.txtTotalCost.BackColor = System.Drawing.SystemColors.Info;
            this.txtTotalCost.Name = "txtTotalCost";
            this.txtTotalCost.ReadOnly = true;
            // 
            // lblSalvageValue
            // 
            resources.ApplyResources(this.lblSalvageValue, "lblSalvageValue");
            this.lblSalvageValue.Name = "lblSalvageValue";
            // 
            // txtSalvageValue
            // 
            resources.ApplyResources(this.txtSalvageValue, "txtSalvageValue");
            this.txtSalvageValue.Name = "txtSalvageValue";
            // 
            // lblLifeMonths
            // 
            resources.ApplyResources(this.lblLifeMonths, "lblLifeMonths");
            this.lblLifeMonths.Name = "lblLifeMonths";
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
            this.numLifeMonths.ValueChanged += new System.EventHandler(this.numLifeMonths_ValueChanged);
            // 
            // lblDepRate
            // 
            resources.ApplyResources(this.lblDepRate, "lblDepRate");
            this.lblDepRate.Name = "lblDepRate";
            // 
            // txtDepRate
            // 
            resources.ApplyResources(this.txtDepRate, "txtDepRate");
            this.txtDepRate.Name = "txtDepRate";
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.Name = "lblStatus";
            // 
            // cmbStatus
            // 
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Name = "cmbStatus";
            // 
            // cbUseSafe
            // 
            resources.ApplyResources(this.cbUseSafe, "cbUseSafe");
            this.cbUseSafe.ForeColor = System.Drawing.Color.Red;
            this.cbUseSafe.Name = "cbUseSafe";
            this.cbUseSafe.UseVisualStyleBackColor = true;
            this.cbUseSafe.CheckedChanged += new System.EventHandler(this.cbUseSafe_CheckedChanged);
            // 
            // cmbMoneySafe
            // 
            resources.ApplyResources(this.cmbMoneySafe, "cmbMoneySafe");
            this.cmbMoneySafe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMoneySafe.Name = "cmbMoneySafe";
            // 
            // lblNotes
            // 
            resources.ApplyResources(this.lblNotes, "lblNotes");
            this.lblNotes.Name = "lblNotes";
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
            // frmAddEditAsset
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddEditAsset";
            this.Load += new System.EventHandler(this.frmAddEditAsset_Load_1);
            this.panel1.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLifeMonths)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private Label lblTitle;
        private Panel panelBody;
        private Label lblAssetCode;
        private TextBox txtAssetCode;
        private Label lblAssetName;
        private TextBox txtAssetName;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblBranch;
        private ComboBox cmbBranch;
        private Label lblPurchaseDate;
        private DateTimePicker dtpPurchaseDate;
        private Label lblServiceStartDate;
        private DateTimePicker dtpServiceStartDate;
        private Label lblPurchaseCost;
        private TextBox txtPurchaseCost;
        private Label lblAdditionalCosts;
        private TextBox txtAdditionalCosts;
        private Label lblTotalCost;
        private TextBox txtTotalCost;
        private Label lblSalvageValue;
        private TextBox txtSalvageValue;
        private Label lblLifeMonths;
        private NumericUpDown numLifeMonths;
        private Label lblDepRate;
        private TextBox txtDepRate;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private CheckBox cbUseSafe;
        private ComboBox cmbMoneySafe;
        private Label lblNotes;
        private RichTextBox txtNotes;
        private Button btnSave;
        private Button btnClose;
    }
}