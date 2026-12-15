namespace OneClickPOS.EmployeeServices
{
    partial class frmEmployeeDataa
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEmployeeDataa));
            this.lblId = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbActive = new System.Windows.Forms.CheckBox();
            this.cmbBranches = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.cmbMonthly = new System.Windows.Forms.ComboBox();
            this.label20 = new System.Windows.Forms.Label();
            this.cmbWeeklyDay = new System.Windows.Forms.ComboBox();
            this.label21 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.txtHoursPerDay = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.txtOverTimeHour = new System.Windows.Forms.TextBox();
            this.cmbSalaryType = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.txtWeeklyVacation = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAddImage = new System.Windows.Forms.Button();
            this.txtSocialState = new System.Windows.Forms.ComboBox();
            this.cmbRelegion = new System.Windows.Forms.ComboBox();
            this.txtIdNumber = new System.Windows.Forms.TextBox();
            this.lblsda = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtBirthPlace = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.txtDiscountHour = new System.Windows.Forms.TextBox();
            this.txtDiscountDay = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblState = new System.Windows.Forms.Label();
            this.lbFaceBook = new System.Windows.Forms.LinkLabel();
            this.lbTwitter = new System.Windows.Forms.LinkLabel();
            this.lbInstagram = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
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
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel1.Controls.Add(this.cbActive);
            this.panel1.Controls.Add(this.cmbBranches);
            this.panel1.Controls.Add(this.label16);
            this.panel1.Controls.Add(this.cmbMonthly);
            this.panel1.Controls.Add(this.label20);
            this.panel1.Controls.Add(this.cmbWeeklyDay);
            this.panel1.Controls.Add(this.label21);
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.label15);
            this.panel1.Controls.Add(this.txtHoursPerDay);
            this.panel1.Controls.Add(this.label27);
            this.panel1.Controls.Add(this.label26);
            this.panel1.Controls.Add(this.txtOverTimeHour);
            this.panel1.Controls.Add(this.cmbSalaryType);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.numericUpDown1);
            this.panel1.Controls.Add(this.txtWeeklyVacation);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnAddImage);
            this.panel1.Controls.Add(this.txtSocialState);
            this.panel1.Controls.Add(this.cmbRelegion);
            this.panel1.Controls.Add(this.txtIdNumber);
            this.panel1.Controls.Add(this.lblsda);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.txtBirthPlace);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label19);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.txtMobile);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.txtPhone);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtName);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.txtNotes);
            this.panel1.Controls.Add(this.txtAddress);
            this.panel1.Controls.Add(this.txtSalary);
            this.panel1.Controls.Add(this.txtDiscountHour);
            this.panel1.Controls.Add(this.txtDiscountDay);
            this.errorProvider1.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errorProvider1.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            this.panel1.Name = "panel1";
            // 
            // cbActive
            // 
            resources.ApplyResources(this.cbActive, "cbActive");
            this.cbActive.Checked = true;
            this.cbActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.errorProvider1.SetError(this.cbActive, resources.GetString("cbActive.Error"));
            this.cbActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.errorProvider1.SetIconAlignment(this.cbActive, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cbActive.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cbActive, ((int)(resources.GetObject("cbActive.IconPadding"))));
            this.cbActive.Name = "cbActive";
            this.cbActive.UseVisualStyleBackColor = true;
            // 
            // cmbBranches
            // 
            resources.ApplyResources(this.cmbBranches, "cmbBranches");
            this.errorProvider1.SetError(this.cmbBranches, resources.GetString("cmbBranches.Error"));
            this.cmbBranches.FormattingEnabled = true;
            this.errorProvider1.SetIconAlignment(this.cmbBranches, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranches.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbBranches, ((int)(resources.GetObject("cmbBranches.IconPadding"))));
            this.cmbBranches.Name = "cmbBranches";
            // 
            // label16
            // 
            resources.ApplyResources(this.label16, "label16");
            this.errorProvider1.SetError(this.label16, resources.GetString("label16.Error"));
            this.errorProvider1.SetIconAlignment(this.label16, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label16.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label16, ((int)(resources.GetObject("label16.IconPadding"))));
            this.label16.Name = "label16";
            // 
            // cmbMonthly
            // 
            resources.ApplyResources(this.cmbMonthly, "cmbMonthly");
            this.cmbMonthly.BackColor = System.Drawing.SystemColors.Info;
            this.cmbMonthly.CausesValidation = false;
            this.errorProvider1.SetError(this.cmbMonthly, resources.GetString("cmbMonthly.Error"));
            this.cmbMonthly.FormattingEnabled = true;
            this.errorProvider1.SetIconAlignment(this.cmbMonthly, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbMonthly.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbMonthly, ((int)(resources.GetObject("cmbMonthly.IconPadding"))));
            this.cmbMonthly.Name = "cmbMonthly";
            // 
            // label20
            // 
            resources.ApplyResources(this.label20, "label20");
            this.errorProvider1.SetError(this.label20, resources.GetString("label20.Error"));
            this.errorProvider1.SetIconAlignment(this.label20, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label20.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label20, ((int)(resources.GetObject("label20.IconPadding"))));
            this.label20.Name = "label20";
            // 
            // cmbWeeklyDay
            // 
            resources.ApplyResources(this.cmbWeeklyDay, "cmbWeeklyDay");
            this.cmbWeeklyDay.BackColor = System.Drawing.SystemColors.Info;
            this.cmbWeeklyDay.CausesValidation = false;
            this.errorProvider1.SetError(this.cmbWeeklyDay, resources.GetString("cmbWeeklyDay.Error"));
            this.cmbWeeklyDay.FormattingEnabled = true;
            this.errorProvider1.SetIconAlignment(this.cmbWeeklyDay, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbWeeklyDay.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbWeeklyDay, ((int)(resources.GetObject("cmbWeeklyDay.IconPadding"))));
            this.cmbWeeklyDay.Name = "cmbWeeklyDay";
            // 
            // label21
            // 
            resources.ApplyResources(this.label21, "label21");
            this.errorProvider1.SetError(this.label21, resources.GetString("label21.Error"));
            this.errorProvider1.SetIconAlignment(this.label21, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label21.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label21, ((int)(resources.GetObject("label21.IconPadding"))));
            this.label21.Name = "label21";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.errorProvider1.SetError(this.btnCancel, resources.GetString("btnCancel.Error"));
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
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.errorProvider1.SetIconAlignment(this.btnSave, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSave.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.btnSave, ((int)(resources.GetObject("btnSave.IconPadding"))));
            this.btnSave.Image = global::OneClickPOS.Properties.Resources.Icon_Save;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label15
            // 
            resources.ApplyResources(this.label15, "label15");
            this.errorProvider1.SetError(this.label15, resources.GetString("label15.Error"));
            this.errorProvider1.SetIconAlignment(this.label15, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label15.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label15, ((int)(resources.GetObject("label15.IconPadding"))));
            this.label15.Name = "label15";
            // 
            // txtHoursPerDay
            // 
            resources.ApplyResources(this.txtHoursPerDay, "txtHoursPerDay");
            this.txtHoursPerDay.CausesValidation = false;
            this.errorProvider1.SetError(this.txtHoursPerDay, resources.GetString("txtHoursPerDay.Error"));
            this.errorProvider1.SetIconAlignment(this.txtHoursPerDay, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtHoursPerDay.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtHoursPerDay, ((int)(resources.GetObject("txtHoursPerDay.IconPadding"))));
            this.txtHoursPerDay.Name = "txtHoursPerDay";
            // 
            // label27
            // 
            resources.ApplyResources(this.label27, "label27");
            this.errorProvider1.SetError(this.label27, resources.GetString("label27.Error"));
            this.errorProvider1.SetIconAlignment(this.label27, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label27.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label27, ((int)(resources.GetObject("label27.IconPadding"))));
            this.label27.Name = "label27";
            // 
            // label26
            // 
            resources.ApplyResources(this.label26, "label26");
            this.errorProvider1.SetError(this.label26, resources.GetString("label26.Error"));
            this.errorProvider1.SetIconAlignment(this.label26, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label26.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label26, ((int)(resources.GetObject("label26.IconPadding"))));
            this.label26.Name = "label26";
            // 
            // txtOverTimeHour
            // 
            resources.ApplyResources(this.txtOverTimeHour, "txtOverTimeHour");
            this.txtOverTimeHour.BackColor = System.Drawing.Color.White;
            this.txtOverTimeHour.CausesValidation = false;
            this.errorProvider1.SetError(this.txtOverTimeHour, resources.GetString("txtOverTimeHour.Error"));
            this.errorProvider1.SetIconAlignment(this.txtOverTimeHour, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtOverTimeHour.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtOverTimeHour, ((int)(resources.GetObject("txtOverTimeHour.IconPadding"))));
            this.txtOverTimeHour.Name = "txtOverTimeHour";
            // 
            // cmbSalaryType
            // 
            resources.ApplyResources(this.cmbSalaryType, "cmbSalaryType");
            this.errorProvider1.SetError(this.cmbSalaryType, resources.GetString("cmbSalaryType.Error"));
            this.cmbSalaryType.FormattingEnabled = true;
            this.errorProvider1.SetIconAlignment(this.cmbSalaryType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSalaryType.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbSalaryType, ((int)(resources.GetObject("cmbSalaryType.IconPadding"))));
            this.cmbSalaryType.Items.AddRange(new object[] {
            resources.GetString("cmbSalaryType.Items"),
            resources.GetString("cmbSalaryType.Items1"),
            resources.GetString("cmbSalaryType.Items2")});
            this.cmbSalaryType.Name = "cmbSalaryType";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.errorProvider1.SetError(this.label5, resources.GetString("label5.Error"));
            this.errorProvider1.SetIconAlignment(this.label5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label5.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label5, ((int)(resources.GetObject("label5.IconPadding"))));
            this.label5.Name = "label5";
            // 
            // numericUpDown1
            // 
            resources.ApplyResources(this.numericUpDown1, "numericUpDown1");
            this.numericUpDown1.BackColor = System.Drawing.Color.White;
            this.errorProvider1.SetError(this.numericUpDown1, resources.GetString("numericUpDown1.Error"));
            this.errorProvider1.SetIconAlignment(this.numericUpDown1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("numericUpDown1.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.numericUpDown1, ((int)(resources.GetObject("numericUpDown1.IconPadding"))));
            this.numericUpDown1.Maximum = new decimal(new int[] {
            1316134912,
            2328,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.ReadOnly = true;
            // 
            // txtWeeklyVacation
            // 
            resources.ApplyResources(this.txtWeeklyVacation, "txtWeeklyVacation");
            this.txtWeeklyVacation.BackColor = System.Drawing.Color.White;
            this.errorProvider1.SetError(this.txtWeeklyVacation, resources.GetString("txtWeeklyVacation.Error"));
            this.errorProvider1.SetIconAlignment(this.txtWeeklyVacation, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtWeeklyVacation.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtWeeklyVacation, ((int)(resources.GetObject("txtWeeklyVacation.IconPadding"))));
            this.txtWeeklyVacation.Name = "txtWeeklyVacation";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.errorProvider1.SetError(this.label2, resources.GetString("label2.Error"));
            this.errorProvider1.SetIconAlignment(this.label2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label2.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label2, ((int)(resources.GetObject("label2.IconPadding"))));
            this.label2.Name = "label2";
            // 
            // btnAddImage
            // 
            resources.ApplyResources(this.btnAddImage, "btnAddImage");
            this.btnAddImage.BackgroundImage = global::OneClickPOS.Properties.Resources.Actions_contact_new_icon;
            this.errorProvider1.SetError(this.btnAddImage, resources.GetString("btnAddImage.Error"));
            this.btnAddImage.FlatAppearance.BorderSize = 0;
            this.errorProvider1.SetIconAlignment(this.btnAddImage, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnAddImage.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.btnAddImage, ((int)(resources.GetObject("btnAddImage.IconPadding"))));
            this.btnAddImage.Name = "btnAddImage";
            this.btnAddImage.UseVisualStyleBackColor = true;
            this.btnAddImage.Click += new System.EventHandler(this.btnAddImage_Click);
            // 
            // txtSocialState
            // 
            resources.ApplyResources(this.txtSocialState, "txtSocialState");
            this.errorProvider1.SetError(this.txtSocialState, resources.GetString("txtSocialState.Error"));
            this.txtSocialState.FormattingEnabled = true;
            this.errorProvider1.SetIconAlignment(this.txtSocialState, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSocialState.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtSocialState, ((int)(resources.GetObject("txtSocialState.IconPadding"))));
            this.txtSocialState.Items.AddRange(new object[] {
            resources.GetString("txtSocialState.Items"),
            resources.GetString("txtSocialState.Items1"),
            resources.GetString("txtSocialState.Items2")});
            this.txtSocialState.Name = "txtSocialState";
            // 
            // cmbRelegion
            // 
            resources.ApplyResources(this.cmbRelegion, "cmbRelegion");
            this.errorProvider1.SetError(this.cmbRelegion, resources.GetString("cmbRelegion.Error"));
            this.cmbRelegion.FormattingEnabled = true;
            this.errorProvider1.SetIconAlignment(this.cmbRelegion, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbRelegion.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.cmbRelegion, ((int)(resources.GetObject("cmbRelegion.IconPadding"))));
            this.cmbRelegion.Items.AddRange(new object[] {
            resources.GetString("cmbRelegion.Items"),
            resources.GetString("cmbRelegion.Items1"),
            resources.GetString("cmbRelegion.Items2"),
            resources.GetString("cmbRelegion.Items3")});
            this.cmbRelegion.Name = "cmbRelegion";
            // 
            // txtIdNumber
            // 
            resources.ApplyResources(this.txtIdNumber, "txtIdNumber");
            this.txtIdNumber.BackColor = System.Drawing.Color.White;
            this.errorProvider1.SetError(this.txtIdNumber, resources.GetString("txtIdNumber.Error"));
            this.errorProvider1.SetIconAlignment(this.txtIdNumber, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtIdNumber.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtIdNumber, ((int)(resources.GetObject("txtIdNumber.IconPadding"))));
            this.txtIdNumber.Name = "txtIdNumber";
            // 
            // lblsda
            // 
            resources.ApplyResources(this.lblsda, "lblsda");
            this.errorProvider1.SetError(this.lblsda, resources.GetString("lblsda.Error"));
            this.errorProvider1.SetIconAlignment(this.lblsda, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblsda.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.lblsda, ((int)(resources.GetObject("lblsda.IconPadding"))));
            this.lblsda.Name = "lblsda";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.errorProvider1.SetError(this.label6, resources.GetString("label6.Error"));
            this.errorProvider1.SetIconAlignment(this.label6, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label6.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label6, ((int)(resources.GetObject("label6.IconPadding"))));
            this.label6.Name = "label6";
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.errorProvider1.SetError(this.label13, resources.GetString("label13.Error"));
            this.errorProvider1.SetIconAlignment(this.label13, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label13.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label13, ((int)(resources.GetObject("label13.IconPadding"))));
            this.label13.Name = "label13";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.errorProvider1.SetError(this.label11, resources.GetString("label11.Error"));
            this.errorProvider1.SetIconAlignment(this.label11, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label11.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label11, ((int)(resources.GetObject("label11.IconPadding"))));
            this.label11.Name = "label11";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.errorProvider1.SetError(this.label7, resources.GetString("label7.Error"));
            this.errorProvider1.SetIconAlignment(this.label7, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label7.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label7, ((int)(resources.GetObject("label7.IconPadding"))));
            this.label7.Name = "label7";
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.errorProvider1.SetError(this.label14, resources.GetString("label14.Error"));
            this.errorProvider1.SetIconAlignment(this.label14, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label14.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label14, ((int)(resources.GetObject("label14.IconPadding"))));
            this.label14.Name = "label14";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.errorProvider1.SetError(this.label10, resources.GetString("label10.Error"));
            this.errorProvider1.SetIconAlignment(this.label10, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label10.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label10, ((int)(resources.GetObject("label10.IconPadding"))));
            this.label10.Name = "label10";
            // 
            // txtBirthPlace
            // 
            resources.ApplyResources(this.txtBirthPlace, "txtBirthPlace");
            this.txtBirthPlace.BackColor = System.Drawing.Color.White;
            this.errorProvider1.SetError(this.txtBirthPlace, resources.GetString("txtBirthPlace.Error"));
            this.errorProvider1.SetIconAlignment(this.txtBirthPlace, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtBirthPlace.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtBirthPlace, ((int)(resources.GetObject("txtBirthPlace.IconPadding"))));
            this.txtBirthPlace.Name = "txtBirthPlace";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.errorProvider1.SetError(this.label12, resources.GetString("label12.Error"));
            this.errorProvider1.SetIconAlignment(this.label12, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label12.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label12, ((int)(resources.GetObject("label12.IconPadding"))));
            this.label12.Name = "label12";
            // 
            // dateTimePicker1
            // 
            resources.ApplyResources(this.dateTimePicker1, "dateTimePicker1");
            this.errorProvider1.SetError(this.dateTimePicker1, resources.GetString("dateTimePicker1.Error"));
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errorProvider1.SetIconAlignment(this.dateTimePicker1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dateTimePicker1.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.dateTimePicker1, ((int)(resources.GetObject("dateTimePicker1.IconPadding"))));
            this.dateTimePicker1.Name = "dateTimePicker1";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.errorProvider1.SetError(this.label4, resources.GetString("label4.Error"));
            this.errorProvider1.SetIconAlignment(this.label4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label4.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label4, ((int)(resources.GetObject("label4.IconPadding"))));
            this.label4.Name = "label4";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errorProvider1.SetError(this.label1, resources.GetString("label1.Error"));
            this.errorProvider1.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            // 
            // label19
            // 
            resources.ApplyResources(this.label19, "label19");
            this.errorProvider1.SetError(this.label19, resources.GetString("label19.Error"));
            this.errorProvider1.SetIconAlignment(this.label19, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label19.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label19, ((int)(resources.GetObject("label19.IconPadding"))));
            this.label19.Name = "label19";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.errorProvider1.SetError(this.label9, resources.GetString("label9.Error"));
            this.errorProvider1.SetIconAlignment(this.label9, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label9.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label9, ((int)(resources.GetObject("label9.IconPadding"))));
            this.label9.Name = "label9";
            // 
            // txtMobile
            // 
            resources.ApplyResources(this.txtMobile, "txtMobile");
            this.txtMobile.BackColor = System.Drawing.Color.White;
            this.errorProvider1.SetError(this.txtMobile, resources.GetString("txtMobile.Error"));
            this.errorProvider1.SetIconAlignment(this.txtMobile, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtMobile.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtMobile, ((int)(resources.GetObject("txtMobile.IconPadding"))));
            this.txtMobile.Name = "txtMobile";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.errorProvider1.SetError(this.label8, resources.GetString("label8.Error"));
            this.errorProvider1.SetIconAlignment(this.label8, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label8.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label8, ((int)(resources.GetObject("label8.IconPadding"))));
            this.label8.Name = "label8";
            // 
            // txtPhone
            // 
            resources.ApplyResources(this.txtPhone, "txtPhone");
            this.txtPhone.BackColor = System.Drawing.Color.White;
            this.errorProvider1.SetError(this.txtPhone, resources.GetString("txtPhone.Error"));
            this.errorProvider1.SetIconAlignment(this.txtPhone, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtPhone.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtPhone, ((int)(resources.GetObject("txtPhone.IconPadding"))));
            this.txtPhone.Name = "txtPhone";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.errorProvider1.SetError(this.label3, resources.GetString("label3.Error"));
            this.errorProvider1.SetIconAlignment(this.label3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label3.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.label3, ((int)(resources.GetObject("label3.IconPadding"))));
            this.label3.Name = "label3";
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.Color.White;
            this.errorProvider1.SetError(this.txtName, resources.GetString("txtName.Error"));
            this.errorProvider1.SetIconAlignment(this.txtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtName.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtName, ((int)(resources.GetObject("txtName.IconPadding"))));
            this.txtName.Name = "txtName";
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errorProvider1.SetError(this.pictureBox1, resources.GetString("pictureBox1.Error"));
            this.errorProvider1.SetIconAlignment(this.pictureBox1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pictureBox1.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.pictureBox1, ((int)(resources.GetObject("pictureBox1.IconPadding"))));
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // txtNotes
            // 
            resources.ApplyResources(this.txtNotes, "txtNotes");
            this.txtNotes.BackColor = System.Drawing.Color.White;
            this.errorProvider1.SetError(this.txtNotes, resources.GetString("txtNotes.Error"));
            this.errorProvider1.SetIconAlignment(this.txtNotes, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNotes.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtNotes, ((int)(resources.GetObject("txtNotes.IconPadding"))));
            this.txtNotes.Name = "txtNotes";
            // 
            // txtAddress
            // 
            resources.ApplyResources(this.txtAddress, "txtAddress");
            this.txtAddress.BackColor = System.Drawing.Color.White;
            this.errorProvider1.SetError(this.txtAddress, resources.GetString("txtAddress.Error"));
            this.errorProvider1.SetIconAlignment(this.txtAddress, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtAddress.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtAddress, ((int)(resources.GetObject("txtAddress.IconPadding"))));
            this.txtAddress.Name = "txtAddress";
            // 
            // txtSalary
            // 
            resources.ApplyResources(this.txtSalary, "txtSalary");
            this.txtSalary.BackColor = System.Drawing.SystemColors.Info;
            this.errorProvider1.SetError(this.txtSalary, resources.GetString("txtSalary.Error"));
            this.errorProvider1.SetIconAlignment(this.txtSalary, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSalary.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtSalary, ((int)(resources.GetObject("txtSalary.IconPadding"))));
            this.txtSalary.Name = "txtSalary";
            // 
            // txtDiscountHour
            // 
            resources.ApplyResources(this.txtDiscountHour, "txtDiscountHour");
            this.txtDiscountHour.BackColor = System.Drawing.Color.White;
            this.txtDiscountHour.CausesValidation = false;
            this.errorProvider1.SetError(this.txtDiscountHour, resources.GetString("txtDiscountHour.Error"));
            this.errorProvider1.SetIconAlignment(this.txtDiscountHour, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDiscountHour.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtDiscountHour, ((int)(resources.GetObject("txtDiscountHour.IconPadding"))));
            this.txtDiscountHour.Name = "txtDiscountHour";
            // 
            // txtDiscountDay
            // 
            resources.ApplyResources(this.txtDiscountDay, "txtDiscountDay");
            this.txtDiscountDay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.errorProvider1.SetError(this.txtDiscountDay, resources.GetString("txtDiscountDay.Error"));
            this.errorProvider1.SetIconAlignment(this.txtDiscountDay, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDiscountDay.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.txtDiscountDay, ((int)(resources.GetObject("txtDiscountDay.IconPadding"))));
            this.txtDiscountDay.Name = "txtDiscountDay";
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel2.Controls.Add(this.pictureBox2);
            this.panel2.Controls.Add(this.lblState);
            this.errorProvider1.SetError(this.panel2, resources.GetString("panel2.Error"));
            this.panel2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.errorProvider1.SetIconAlignment(this.panel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel2.IconAlignment"))));
            this.errorProvider1.SetIconPadding(this.panel2, ((int)(resources.GetObject("panel2.IconPadding"))));
            this.panel2.Name = "panel2";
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
            // frmEmployeeDataa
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
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEmployeeDataa";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.Label lblId;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAddImage;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.ComboBox txtSocialState;
        private System.Windows.Forms.TextBox txtIdNumber;
        private System.Windows.Forms.Label lblsda;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtBirthPlace;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtDiscountDay;
        private System.Windows.Forms.TextBox txtWeeklyVacation;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.ComboBox cmbRelegion;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.ComboBox cmbSalaryType;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtHoursPerDay;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox txtOverTimeHour;
        private System.Windows.Forms.TextBox txtDiscountHour;
        private System.Windows.Forms.LinkLabel lbFaceBook;
        private System.Windows.Forms.LinkLabel lbTwitter;
        private System.Windows.Forms.LinkLabel lbInstagram;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cmbMonthly;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.ComboBox cmbWeeklyDay;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.ComboBox cmbBranches;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.CheckBox cbActive;
    }
}