namespace OneClickPOS.MainPagesForms
{
    partial class frmCashierMachineSafes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCashierMachineSafes));
            this.panelHeader = new System.Windows.Forms.Panel();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelMainSafeCard = new System.Windows.Forms.Panel();
            this.lblMainSafeIcon = new System.Windows.Forms.Label();
            this.labelMainSafe = new System.Windows.Forms.Label();
            this.cmbMainSafe = new System.Windows.Forms.ComboBox();
            this.panelMainSafeIndicator = new System.Windows.Forms.Panel();
            this.panelInstaSafeCard = new System.Windows.Forms.Panel();
            this.lblInstaSafeIcon = new System.Windows.Forms.Label();
            this.labelInstaSafe = new System.Windows.Forms.Label();
            this.cmbInstaSafe = new System.Windows.Forms.ComboBox();
            this.panelInstaSafeIndicator = new System.Windows.Forms.Panel();
            this.panelVodafoneSafeCard = new System.Windows.Forms.Panel();
            this.lblVodafoneSafeIcon = new System.Windows.Forms.Label();
            this.labelVodafoneSafe = new System.Windows.Forms.Label();
            this.cmbVodafoneSafe = new System.Windows.Forms.ComboBox();
            this.panelVodafoneSafeIndicator = new System.Windows.Forms.Panel();
            this.panelMachineCard = new System.Windows.Forms.Panel();
            this.lblMachineIcon = new System.Windows.Forms.Label();
            this.labelMachine = new System.Windows.Forms.Label();
            this.cmbCashierMachine = new System.Windows.Forms.ComboBox();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lbFaceBook = new System.Windows.Forms.LinkLabel();
            this.lbTwitter = new System.Windows.Forms.LinkLabel();
            this.lbInstagram = new System.Windows.Forms.LinkLabel();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.panelContent.SuspendLayout();
            this.panelMainSafeCard.SuspendLayout();
            this.panelInstaSafeCard.SuspendLayout();
            this.panelVodafoneSafeCard.SuspendLayout();
            this.panelMachineCard.SuspendLayout();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            resources.ApplyResources(this.panelHeader, "panelHeader");
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.panelHeader.Controls.Add(this.pictureBoxLogo);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.btnClose);
            this.errorProvider1.SetError(this.panelHeader, resources.GetString("panelHeader.Error"));
            this.errorProvider1.SetIconAlignment(this.panelHeader, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panelHeader.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panelHeader, ((int)(resources.GetObject("panelHeader.IconPadding"))));
            this.panelHeader.Name = "panelHeader";
            this.toolTip1.SetToolTip(this.panelHeader, resources.GetString("panelHeader.ToolTip"));
            // 
            // pictureBoxLogo
            // 
            resources.ApplyResources(this.pictureBoxLogo, "pictureBoxLogo");
            this.pictureBoxLogo.BackgroundImage = global::OneClickPOS.Properties.Resources.loooooogo;
            this.errorProvider1.SetError(this.pictureBoxLogo, resources.GetString("pictureBoxLogo.Error"));
            this.errorProvider1.SetIconAlignment(this.pictureBoxLogo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pictureBoxLogo.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.pictureBoxLogo, ((int)(resources.GetObject("pictureBoxLogo.IconPadding"))));
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.TabStop = false;
            this.toolTip1.SetToolTip(this.pictureBoxLogo, resources.GetString("pictureBoxLogo.ToolTip"));
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.errorProvider1.SetError(this.lblTitle, resources.GetString("lblTitle.Error"));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.errorProvider1.SetIconAlignment(this.lblTitle, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTitle.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lblTitle, ((int)(resources.GetObject("lblTitle.IconPadding"))));
            this.lblTitle.Name = "lblTitle";
            this.toolTip1.SetToolTip(this.lblTitle, resources.GetString("lblTitle.ToolTip"));
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.errorProvider1.SetError(this.btnClose, resources.GetString("btnClose.Error"));
            this.errorProvider1.SetIconAlignment(this.btnClose, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnClose.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.btnClose, ((int)(resources.GetObject("btnClose.IconPadding"))));
            this.btnClose.Image = global::OneClickPOS.Properties.Resources.Icon_Cancel;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.toolTip1.SetToolTip(this.btnClose, resources.GetString("btnClose.ToolTip"));
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panelContent
            // 
            resources.ApplyResources(this.panelContent, "panelContent");
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelContent.Controls.Add(this.panelMainSafeCard);
            this.panelContent.Controls.Add(this.panelInstaSafeCard);
            this.panelContent.Controls.Add(this.panelVodafoneSafeCard);
            this.panelContent.Controls.Add(this.panelMachineCard);
            this.errorProvider1.SetError(this.panelContent, resources.GetString("panelContent.Error"));
            this.errorProvider1.SetIconAlignment(this.panelContent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panelContent.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panelContent, ((int)(resources.GetObject("panelContent.IconPadding"))));
            this.panelContent.Name = "panelContent";
            this.toolTip1.SetToolTip(this.panelContent, resources.GetString("panelContent.ToolTip"));
            // 
            // panelMainSafeCard
            // 
            resources.ApplyResources(this.panelMainSafeCard, "panelMainSafeCard");
            this.panelMainSafeCard.BackColor = System.Drawing.Color.White;
            this.panelMainSafeCard.Controls.Add(this.lblMainSafeIcon);
            this.panelMainSafeCard.Controls.Add(this.labelMainSafe);
            this.panelMainSafeCard.Controls.Add(this.cmbMainSafe);
            this.panelMainSafeCard.Controls.Add(this.panelMainSafeIndicator);
            this.errorProvider1.SetError(this.panelMainSafeCard, resources.GetString("panelMainSafeCard.Error"));
            this.errorProvider1.SetIconAlignment(this.panelMainSafeCard, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panelMainSafeCard.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panelMainSafeCard, ((int)(resources.GetObject("panelMainSafeCard.IconPadding"))));
            this.panelMainSafeCard.Name = "panelMainSafeCard";
            this.toolTip1.SetToolTip(this.panelMainSafeCard, resources.GetString("panelMainSafeCard.ToolTip"));
            // 
            // lblMainSafeIcon
            // 
            resources.ApplyResources(this.lblMainSafeIcon, "lblMainSafeIcon");
            this.errorProvider1.SetError(this.lblMainSafeIcon, resources.GetString("lblMainSafeIcon.Error"));
            this.errorProvider1.SetIconAlignment(this.lblMainSafeIcon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMainSafeIcon.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lblMainSafeIcon, ((int)(resources.GetObject("lblMainSafeIcon.IconPadding"))));
            this.lblMainSafeIcon.Name = "lblMainSafeIcon";
            this.toolTip1.SetToolTip(this.lblMainSafeIcon, resources.GetString("lblMainSafeIcon.ToolTip"));
            // 
            // labelMainSafe
            // 
            resources.ApplyResources(this.labelMainSafe, "labelMainSafe");
            this.errorProvider1.SetError(this.labelMainSafe, resources.GetString("labelMainSafe.Error"));
            this.labelMainSafe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.errorProvider1.SetIconAlignment(this.labelMainSafe, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("labelMainSafe.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.labelMainSafe, ((int)(resources.GetObject("labelMainSafe.IconPadding"))));
            this.labelMainSafe.Name = "labelMainSafe";
            this.toolTip1.SetToolTip(this.labelMainSafe, resources.GetString("labelMainSafe.ToolTip"));
            // 
            // cmbMainSafe
            // 
            resources.ApplyResources(this.cmbMainSafe, "cmbMainSafe");
            this.cmbMainSafe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errorProvider1.SetError(this.cmbMainSafe, resources.GetString("cmbMainSafe.Error"));
            this.errorProvider1.SetIconAlignment(this.cmbMainSafe, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbMainSafe.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbMainSafe, ((int)(resources.GetObject("cmbMainSafe.IconPadding"))));
            this.cmbMainSafe.Name = "cmbMainSafe";
            this.toolTip1.SetToolTip(this.cmbMainSafe, resources.GetString("cmbMainSafe.ToolTip"));
            this.cmbMainSafe.SelectedIndexChanged += new System.EventHandler(this.cmbMainSafe_SelectedIndexChanged);
            // 
            // panelMainSafeIndicator
            // 
            resources.ApplyResources(this.panelMainSafeIndicator, "panelMainSafeIndicator");
            this.panelMainSafeIndicator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.errorProvider1.SetError(this.panelMainSafeIndicator, resources.GetString("panelMainSafeIndicator.Error"));
            this.errorProvider1.SetIconAlignment(this.panelMainSafeIndicator, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panelMainSafeIndicator.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panelMainSafeIndicator, ((int)(resources.GetObject("panelMainSafeIndicator.IconPadding"))));
            this.panelMainSafeIndicator.Name = "panelMainSafeIndicator";
            this.toolTip1.SetToolTip(this.panelMainSafeIndicator, resources.GetString("panelMainSafeIndicator.ToolTip"));
            // 
            // panelInstaSafeCard
            // 
            resources.ApplyResources(this.panelInstaSafeCard, "panelInstaSafeCard");
            this.panelInstaSafeCard.BackColor = System.Drawing.Color.White;
            this.panelInstaSafeCard.Controls.Add(this.lblInstaSafeIcon);
            this.panelInstaSafeCard.Controls.Add(this.labelInstaSafe);
            this.panelInstaSafeCard.Controls.Add(this.cmbInstaSafe);
            this.panelInstaSafeCard.Controls.Add(this.panelInstaSafeIndicator);
            this.errorProvider1.SetError(this.panelInstaSafeCard, resources.GetString("panelInstaSafeCard.Error"));
            this.errorProvider1.SetIconAlignment(this.panelInstaSafeCard, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panelInstaSafeCard.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panelInstaSafeCard, ((int)(resources.GetObject("panelInstaSafeCard.IconPadding"))));
            this.panelInstaSafeCard.Name = "panelInstaSafeCard";
            this.toolTip1.SetToolTip(this.panelInstaSafeCard, resources.GetString("panelInstaSafeCard.ToolTip"));
            // 
            // lblInstaSafeIcon
            // 
            resources.ApplyResources(this.lblInstaSafeIcon, "lblInstaSafeIcon");
            this.errorProvider1.SetError(this.lblInstaSafeIcon, resources.GetString("lblInstaSafeIcon.Error"));
            this.errorProvider1.SetIconAlignment(this.lblInstaSafeIcon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblInstaSafeIcon.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lblInstaSafeIcon, ((int)(resources.GetObject("lblInstaSafeIcon.IconPadding"))));
            this.lblInstaSafeIcon.Name = "lblInstaSafeIcon";
            this.toolTip1.SetToolTip(this.lblInstaSafeIcon, resources.GetString("lblInstaSafeIcon.ToolTip"));
            // 
            // labelInstaSafe
            // 
            resources.ApplyResources(this.labelInstaSafe, "labelInstaSafe");
            this.errorProvider1.SetError(this.labelInstaSafe, resources.GetString("labelInstaSafe.Error"));
            this.labelInstaSafe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.errorProvider1.SetIconAlignment(this.labelInstaSafe, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("labelInstaSafe.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.labelInstaSafe, ((int)(resources.GetObject("labelInstaSafe.IconPadding"))));
            this.labelInstaSafe.Name = "labelInstaSafe";
            this.toolTip1.SetToolTip(this.labelInstaSafe, resources.GetString("labelInstaSafe.ToolTip"));
            // 
            // cmbInstaSafe
            // 
            resources.ApplyResources(this.cmbInstaSafe, "cmbInstaSafe");
            this.cmbInstaSafe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errorProvider1.SetError(this.cmbInstaSafe, resources.GetString("cmbInstaSafe.Error"));
            this.errorProvider1.SetIconAlignment(this.cmbInstaSafe, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbInstaSafe.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbInstaSafe, ((int)(resources.GetObject("cmbInstaSafe.IconPadding"))));
            this.cmbInstaSafe.Name = "cmbInstaSafe";
            this.toolTip1.SetToolTip(this.cmbInstaSafe, resources.GetString("cmbInstaSafe.ToolTip"));
            this.cmbInstaSafe.SelectedIndexChanged += new System.EventHandler(this.cmbInstaSafe_SelectedIndexChanged);
            // 
            // panelInstaSafeIndicator
            // 
            resources.ApplyResources(this.panelInstaSafeIndicator, "panelInstaSafeIndicator");
            this.panelInstaSafeIndicator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(92)))), ((int)(((byte)(246)))));
            this.errorProvider1.SetError(this.panelInstaSafeIndicator, resources.GetString("panelInstaSafeIndicator.Error"));
            this.errorProvider1.SetIconAlignment(this.panelInstaSafeIndicator, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panelInstaSafeIndicator.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panelInstaSafeIndicator, ((int)(resources.GetObject("panelInstaSafeIndicator.IconPadding"))));
            this.panelInstaSafeIndicator.Name = "panelInstaSafeIndicator";
            this.toolTip1.SetToolTip(this.panelInstaSafeIndicator, resources.GetString("panelInstaSafeIndicator.ToolTip"));
            // 
            // panelVodafoneSafeCard
            // 
            resources.ApplyResources(this.panelVodafoneSafeCard, "panelVodafoneSafeCard");
            this.panelVodafoneSafeCard.BackColor = System.Drawing.Color.White;
            this.panelVodafoneSafeCard.Controls.Add(this.lblVodafoneSafeIcon);
            this.panelVodafoneSafeCard.Controls.Add(this.labelVodafoneSafe);
            this.panelVodafoneSafeCard.Controls.Add(this.cmbVodafoneSafe);
            this.panelVodafoneSafeCard.Controls.Add(this.panelVodafoneSafeIndicator);
            this.errorProvider1.SetError(this.panelVodafoneSafeCard, resources.GetString("panelVodafoneSafeCard.Error"));
            this.errorProvider1.SetIconAlignment(this.panelVodafoneSafeCard, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panelVodafoneSafeCard.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panelVodafoneSafeCard, ((int)(resources.GetObject("panelVodafoneSafeCard.IconPadding"))));
            this.panelVodafoneSafeCard.Name = "panelVodafoneSafeCard";
            this.toolTip1.SetToolTip(this.panelVodafoneSafeCard, resources.GetString("panelVodafoneSafeCard.ToolTip"));
            // 
            // lblVodafoneSafeIcon
            // 
            resources.ApplyResources(this.lblVodafoneSafeIcon, "lblVodafoneSafeIcon");
            this.errorProvider1.SetError(this.lblVodafoneSafeIcon, resources.GetString("lblVodafoneSafeIcon.Error"));
            this.errorProvider1.SetIconAlignment(this.lblVodafoneSafeIcon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVodafoneSafeIcon.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lblVodafoneSafeIcon, ((int)(resources.GetObject("lblVodafoneSafeIcon.IconPadding"))));
            this.lblVodafoneSafeIcon.Name = "lblVodafoneSafeIcon";
            this.toolTip1.SetToolTip(this.lblVodafoneSafeIcon, resources.GetString("lblVodafoneSafeIcon.ToolTip"));
            // 
            // labelVodafoneSafe
            // 
            resources.ApplyResources(this.labelVodafoneSafe, "labelVodafoneSafe");
            this.errorProvider1.SetError(this.labelVodafoneSafe, resources.GetString("labelVodafoneSafe.Error"));
            this.labelVodafoneSafe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.errorProvider1.SetIconAlignment(this.labelVodafoneSafe, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("labelVodafoneSafe.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.labelVodafoneSafe, ((int)(resources.GetObject("labelVodafoneSafe.IconPadding"))));
            this.labelVodafoneSafe.Name = "labelVodafoneSafe";
            this.toolTip1.SetToolTip(this.labelVodafoneSafe, resources.GetString("labelVodafoneSafe.ToolTip"));
            // 
            // cmbVodafoneSafe
            // 
            resources.ApplyResources(this.cmbVodafoneSafe, "cmbVodafoneSafe");
            this.cmbVodafoneSafe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errorProvider1.SetError(this.cmbVodafoneSafe, resources.GetString("cmbVodafoneSafe.Error"));
            this.errorProvider1.SetIconAlignment(this.cmbVodafoneSafe, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbVodafoneSafe.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbVodafoneSafe, ((int)(resources.GetObject("cmbVodafoneSafe.IconPadding"))));
            this.cmbVodafoneSafe.Name = "cmbVodafoneSafe";
            this.toolTip1.SetToolTip(this.cmbVodafoneSafe, resources.GetString("cmbVodafoneSafe.ToolTip"));
            this.cmbVodafoneSafe.SelectedIndexChanged += new System.EventHandler(this.cmbVodafoneSafe_SelectedIndexChanged);
            // 
            // panelVodafoneSafeIndicator
            // 
            resources.ApplyResources(this.panelVodafoneSafeIndicator, "panelVodafoneSafeIndicator");
            this.panelVodafoneSafeIndicator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(88)))), ((int)(((byte)(12)))));
            this.errorProvider1.SetError(this.panelVodafoneSafeIndicator, resources.GetString("panelVodafoneSafeIndicator.Error"));
            this.errorProvider1.SetIconAlignment(this.panelVodafoneSafeIndicator, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panelVodafoneSafeIndicator.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panelVodafoneSafeIndicator, ((int)(resources.GetObject("panelVodafoneSafeIndicator.IconPadding"))));
            this.panelVodafoneSafeIndicator.Name = "panelVodafoneSafeIndicator";
            this.toolTip1.SetToolTip(this.panelVodafoneSafeIndicator, resources.GetString("panelVodafoneSafeIndicator.ToolTip"));
            // 
            // panelMachineCard
            // 
            resources.ApplyResources(this.panelMachineCard, "panelMachineCard");
            this.panelMachineCard.BackColor = System.Drawing.Color.White;
            this.panelMachineCard.Controls.Add(this.lblMachineIcon);
            this.panelMachineCard.Controls.Add(this.labelMachine);
            this.panelMachineCard.Controls.Add(this.cmbCashierMachine);
            this.errorProvider1.SetError(this.panelMachineCard, resources.GetString("panelMachineCard.Error"));
            this.errorProvider1.SetIconAlignment(this.panelMachineCard, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panelMachineCard.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panelMachineCard, ((int)(resources.GetObject("panelMachineCard.IconPadding"))));
            this.panelMachineCard.Name = "panelMachineCard";
            this.toolTip1.SetToolTip(this.panelMachineCard, resources.GetString("panelMachineCard.ToolTip"));
            // 
            // lblMachineIcon
            // 
            resources.ApplyResources(this.lblMachineIcon, "lblMachineIcon");
            this.errorProvider1.SetError(this.lblMachineIcon, resources.GetString("lblMachineIcon.Error"));
            this.errorProvider1.SetIconAlignment(this.lblMachineIcon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMachineIcon.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lblMachineIcon, ((int)(resources.GetObject("lblMachineIcon.IconPadding"))));
            this.lblMachineIcon.Name = "lblMachineIcon";
            this.toolTip1.SetToolTip(this.lblMachineIcon, resources.GetString("lblMachineIcon.ToolTip"));
            // 
            // labelMachine
            // 
            resources.ApplyResources(this.labelMachine, "labelMachine");
            this.errorProvider1.SetError(this.labelMachine, resources.GetString("labelMachine.Error"));
            this.labelMachine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.errorProvider1.SetIconAlignment(this.labelMachine, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("labelMachine.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.labelMachine, ((int)(resources.GetObject("labelMachine.IconPadding"))));
            this.labelMachine.Name = "labelMachine";
            this.toolTip1.SetToolTip(this.labelMachine, resources.GetString("labelMachine.ToolTip"));
            // 
            // cmbCashierMachine
            // 
            resources.ApplyResources(this.cmbCashierMachine, "cmbCashierMachine");
            this.cmbCashierMachine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errorProvider1.SetError(this.cmbCashierMachine, resources.GetString("cmbCashierMachine.Error"));
            this.errorProvider1.SetIconAlignment(this.cmbCashierMachine, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCashierMachine.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbCashierMachine, ((int)(resources.GetObject("cmbCashierMachine.IconPadding"))));
            this.cmbCashierMachine.Name = "cmbCashierMachine";
            this.toolTip1.SetToolTip(this.cmbCashierMachine, resources.GetString("cmbCashierMachine.ToolTip"));
            this.cmbCashierMachine.SelectedIndexChanged += new System.EventHandler(this.cmbCashierMachine_SelectedIndexChanged);
            // 
            // panelFooter
            // 
            resources.ApplyResources(this.panelFooter, "panelFooter");
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Controls.Add(this.btnReset);
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.lbFaceBook);
            this.panelFooter.Controls.Add(this.lbTwitter);
            this.panelFooter.Controls.Add(this.lbInstagram);
            this.errorProvider1.SetError(this.panelFooter, resources.GetString("panelFooter.Error"));
            this.errorProvider1.SetIconAlignment(this.panelFooter, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panelFooter.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panelFooter, ((int)(resources.GetObject("panelFooter.IconPadding"))));
            this.panelFooter.Name = "panelFooter";
            this.toolTip1.SetToolTip(this.panelFooter, resources.GetString("panelFooter.ToolTip"));
            // 
            // btnReset
            // 
            resources.ApplyResources(this.btnReset, "btnReset");
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.errorProvider1.SetError(this.btnReset, resources.GetString("btnReset.Error"));
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.errorProvider1.SetIconAlignment(this.btnReset, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnReset.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.btnReset, ((int)(resources.GetObject("btnReset.IconPadding"))));
            this.btnReset.Name = "btnReset";
            this.toolTip1.SetToolTip(this.btnReset, resources.GetString("btnReset.ToolTip"));
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.errorProvider1.SetError(this.btnSave, resources.GetString("btnSave.Error"));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.errorProvider1.SetIconAlignment(this.btnSave, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSave.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.btnSave, ((int)(resources.GetObject("btnSave.IconPadding"))));
            this.btnSave.Image = global::OneClickPOS.Properties.Resources.Icon_Save;
            this.btnSave.Name = "btnSave";
            this.toolTip1.SetToolTip(this.btnSave, resources.GetString("btnSave.ToolTip"));
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lbFaceBook
            // 
            resources.ApplyResources(this.lbFaceBook, "lbFaceBook");
            this.errorProvider1.SetError(this.lbFaceBook, resources.GetString("lbFaceBook.Error"));
            this.errorProvider1.SetIconAlignment(this.lbFaceBook, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lbFaceBook.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lbFaceBook, ((int)(resources.GetObject("lbFaceBook.IconPadding"))));
            this.lbFaceBook.Image = global::OneClickPOS.Properties.Resources.facebook;
            this.lbFaceBook.Name = "lbFaceBook";
            this.toolTip1.SetToolTip(this.lbFaceBook, resources.GetString("lbFaceBook.ToolTip"));
            // 
            // lbTwitter
            // 
            resources.ApplyResources(this.lbTwitter, "lbTwitter");
            this.errorProvider1.SetError(this.lbTwitter, resources.GetString("lbTwitter.Error"));
            this.errorProvider1.SetIconAlignment(this.lbTwitter, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lbTwitter.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lbTwitter, ((int)(resources.GetObject("lbTwitter.IconPadding"))));
            this.lbTwitter.Image = global::OneClickPOS.Properties.Resources.twitter;
            this.lbTwitter.Name = "lbTwitter";
            this.toolTip1.SetToolTip(this.lbTwitter, resources.GetString("lbTwitter.ToolTip"));
            // 
            // lbInstagram
            // 
            resources.ApplyResources(this.lbInstagram, "lbInstagram");
            this.errorProvider1.SetError(this.lbInstagram, resources.GetString("lbInstagram.Error"));
            this.errorProvider1.SetIconAlignment(this.lbInstagram, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lbInstagram.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lbInstagram, ((int)(resources.GetObject("lbInstagram.IconPadding"))));
            this.lbInstagram.Image = global::OneClickPOS.Properties.Resources.instagram;
            this.lbInstagram.Name = "lbInstagram";
            this.toolTip1.SetToolTip(this.lbInstagram, resources.GetString("lbInstagram.ToolTip"));
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            resources.ApplyResources(this.errorProvider1, "errorProvider1");
            // 
            // toolTip1
            // 
            this.toolTip1.ToolTipTitle = "مساعدة";
            // 
            // frmCashierMachineSafes
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCashierMachineSafes";
            this.toolTip1.SetToolTip(this, resources.GetString("$this.ToolTip"));
            this.Load += new System.EventHandler(this.frmCashierMachineSafes_Load);
            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.panelContent.ResumeLayout(false);
            this.panelMainSafeCard.ResumeLayout(false);
            this.panelInstaSafeCard.ResumeLayout(false);
            this.panelVodafoneSafeCard.ResumeLayout(false);
            this.panelMachineCard.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox btnClose;
        private System.Windows.Forms.Panel panelMachineCard;
        private System.Windows.Forms.Label lblMachineIcon;
        private System.Windows.Forms.Label labelMachine;
        private System.Windows.Forms.ComboBox cmbCashierMachine;
        private System.Windows.Forms.Panel panelMainSafeCard;
        private System.Windows.Forms.Label lblMainSafeIcon;
        private System.Windows.Forms.Label labelMainSafe;
        private System.Windows.Forms.ComboBox cmbMainSafe;
        private System.Windows.Forms.Panel panelMainSafeIndicator;
        private System.Windows.Forms.Panel panelInstaSafeCard;
        private System.Windows.Forms.Label lblInstaSafeIcon;
        private System.Windows.Forms.Label labelInstaSafe;
        private System.Windows.Forms.ComboBox cmbInstaSafe;
        private System.Windows.Forms.Panel panelInstaSafeIndicator;
        private System.Windows.Forms.Panel panelVodafoneSafeCard;
        private System.Windows.Forms.Label lblVodafoneSafeIcon;
        private System.Windows.Forms.Label labelVodafoneSafe;
        private System.Windows.Forms.ComboBox cmbVodafoneSafe;
        private System.Windows.Forms.Panel panelVodafoneSafeIndicator;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.LinkLabel lbFaceBook;
        private System.Windows.Forms.LinkLabel lbTwitter;
        private System.Windows.Forms.LinkLabel lbInstagram;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}