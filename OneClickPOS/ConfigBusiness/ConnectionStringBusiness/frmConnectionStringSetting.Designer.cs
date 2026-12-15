namespace OneClickPOS.ConfigBusiness.ConnectionStringBusiness
{
    partial class frmConnectionStringSetting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConnectionStringSetting));
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.rdbWindowsAuth = new System.Windows.Forms.RadioButton();
            this.rdbAccountAuth = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.rdbDatabaseDefault = new System.Windows.Forms.RadioButton();
            this.pnlDb = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.rdbDatabaseCustom = new System.Windows.Forms.RadioButton();
            this.txtCustomDb = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtCustomUserID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblUserPassword = new System.Windows.Forms.Label();
            this.pnlUserID = new System.Windows.Forms.Panel();
            this.rdbUserIdCustom = new System.Windows.Forms.RadioButton();
            this.rdbUserIdDefault = new System.Windows.Forms.RadioButton();
            this.pnlUserPassword = new System.Windows.Forms.Panel();
            this.rdbUserPasswordCustom = new System.Windows.Forms.RadioButton();
            this.txtCustomPAssword = new System.Windows.Forms.TextBox();
            this.rdbUserPasswordDefault = new System.Windows.Forms.RadioButton();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.RdbCustomServer = new System.Windows.Forms.RadioButton();
            this.rdpDefaultServer = new System.Windows.Forms.RadioButton();
            this.txtCustomServerName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.rdbExisingDb = new System.Windows.Forms.RadioButton();
            this.rdbnewDb = new System.Windows.Forms.RadioButton();
            this.pnlDb.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlUserID.SuspendLayout();
            this.pnlUserPassword.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button1.Location = new System.Drawing.Point(153, 207);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Save and Close";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Authentication Mode :";
            // 
            // rdbWindowsAuth
            // 
            this.rdbWindowsAuth.AutoSize = true;
            this.rdbWindowsAuth.Checked = true;
            this.rdbWindowsAuth.Location = new System.Drawing.Point(2, 1);
            this.rdbWindowsAuth.Name = "rdbWindowsAuth";
            this.rdbWindowsAuth.Size = new System.Drawing.Size(94, 17);
            this.rdbWindowsAuth.TabIndex = 2;
            this.rdbWindowsAuth.TabStop = true;
            this.rdbWindowsAuth.Text = "Windows Auth";
            this.rdbWindowsAuth.UseVisualStyleBackColor = true;
            // 
            // rdbAccountAuth
            // 
            this.rdbAccountAuth.AutoSize = true;
            this.rdbAccountAuth.Location = new System.Drawing.Point(134, 1);
            this.rdbAccountAuth.Name = "rdbAccountAuth";
            this.rdbAccountAuth.Size = new System.Drawing.Size(90, 17);
            this.rdbAccountAuth.TabIndex = 2;
            this.rdbAccountAuth.Text = "Account Auth";
            this.rdbAccountAuth.UseVisualStyleBackColor = true;
            this.rdbAccountAuth.CheckedChanged += new System.EventHandler(this.rdbAccountAuth_CheckedChanged);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(55, 159);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Database Name  :";
            // 
            // rdbDatabaseDefault
            // 
            this.rdbDatabaseDefault.AutoSize = true;
            this.rdbDatabaseDefault.Checked = true;
            this.rdbDatabaseDefault.Location = new System.Drawing.Point(2, 3);
            this.rdbDatabaseDefault.Name = "rdbDatabaseDefault";
            this.rdbDatabaseDefault.Size = new System.Drawing.Size(59, 17);
            this.rdbDatabaseDefault.TabIndex = 2;
            this.rdbDatabaseDefault.TabStop = true;
            this.rdbDatabaseDefault.Text = "Default";
            this.rdbDatabaseDefault.UseVisualStyleBackColor = true;
            // 
            // pnlDb
            // 
            this.pnlDb.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlDb.Controls.Add(this.label4);
            this.pnlDb.Controls.Add(this.rdbDatabaseCustom);
            this.pnlDb.Controls.Add(this.rdbDatabaseDefault);
            this.pnlDb.Controls.Add(this.txtCustomDb);
            this.pnlDb.Enabled = false;
            this.pnlDb.Location = new System.Drawing.Point(154, 156);
            this.pnlDb.Name = "pnlDb";
            this.pnlDb.Size = new System.Drawing.Size(360, 45);
            this.pnlDb.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(131, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Custom Database Name  :";
            // 
            // rdbDatabaseCustom
            // 
            this.rdbDatabaseCustom.AutoSize = true;
            this.rdbDatabaseCustom.Location = new System.Drawing.Point(133, 2);
            this.rdbDatabaseCustom.Name = "rdbDatabaseCustom";
            this.rdbDatabaseCustom.Size = new System.Drawing.Size(140, 17);
            this.rdbDatabaseCustom.TabIndex = 3;
            this.rdbDatabaseCustom.Text = "Custom Database Name";
            this.rdbDatabaseCustom.UseVisualStyleBackColor = true;
            this.rdbDatabaseCustom.CheckedChanged += new System.EventHandler(this.rdbDatabaseCustom_CheckedChanged);
            // 
            // txtCustomDb
            // 
            this.txtCustomDb.Enabled = false;
            this.txtCustomDb.Location = new System.Drawing.Point(131, 22);
            this.txtCustomDb.Name = "txtCustomDb";
            this.txtCustomDb.Size = new System.Drawing.Size(226, 20);
            this.txtCustomDb.TabIndex = 5;
            // 
            // panel2
            // 
            this.panel2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel2.Controls.Add(this.rdbAccountAuth);
            this.panel2.Controls.Add(this.rdbWindowsAuth);
            this.panel2.Location = new System.Drawing.Point(154, 61);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(360, 19);
            this.panel2.TabIndex = 4;
            // 
            // txtCustomUserID
            // 
            this.txtCustomUserID.Enabled = false;
            this.txtCustomUserID.Location = new System.Drawing.Point(131, 2);
            this.txtCustomUserID.Name = "txtCustomUserID";
            this.txtCustomUserID.Size = new System.Drawing.Size(228, 20);
            this.txtCustomUserID.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(99, 85);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "User ID :";
            // 
            // lblUserPassword
            // 
            this.lblUserPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblUserPassword.AutoSize = true;
            this.lblUserPassword.Location = new System.Drawing.Point(89, 109);
            this.lblUserPassword.Name = "lblUserPassword";
            this.lblUserPassword.Size = new System.Drawing.Size(59, 13);
            this.lblUserPassword.TabIndex = 8;
            this.lblUserPassword.Text = "Password :";
            // 
            // pnlUserID
            // 
            this.pnlUserID.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlUserID.Controls.Add(this.rdbUserIdCustom);
            this.pnlUserID.Controls.Add(this.rdbUserIdDefault);
            this.pnlUserID.Controls.Add(this.txtCustomUserID);
            this.pnlUserID.Enabled = false;
            this.pnlUserID.Location = new System.Drawing.Point(154, 82);
            this.pnlUserID.Name = "pnlUserID";
            this.pnlUserID.Size = new System.Drawing.Size(361, 22);
            this.pnlUserID.TabIndex = 9;
            // 
            // rdbUserIdCustom
            // 
            this.rdbUserIdCustom.AutoSize = true;
            this.rdbUserIdCustom.Checked = true;
            this.rdbUserIdCustom.Location = new System.Drawing.Point(67, 3);
            this.rdbUserIdCustom.Name = "rdbUserIdCustom";
            this.rdbUserIdCustom.Size = new System.Drawing.Size(60, 17);
            this.rdbUserIdCustom.TabIndex = 3;
            this.rdbUserIdCustom.TabStop = true;
            this.rdbUserIdCustom.Text = "Custom";
            this.rdbUserIdCustom.UseVisualStyleBackColor = true;
            this.rdbUserIdCustom.CheckedChanged += new System.EventHandler(this.rdbUserIdCustom_CheckedChanged);
            // 
            // rdbUserIdDefault
            // 
            this.rdbUserIdDefault.AutoSize = true;
            this.rdbUserIdDefault.Enabled = false;
            this.rdbUserIdDefault.Location = new System.Drawing.Point(2, 3);
            this.rdbUserIdDefault.Name = "rdbUserIdDefault";
            this.rdbUserIdDefault.Size = new System.Drawing.Size(59, 17);
            this.rdbUserIdDefault.TabIndex = 2;
            this.rdbUserIdDefault.Text = "Default";
            this.rdbUserIdDefault.UseVisualStyleBackColor = true;
            // 
            // pnlUserPassword
            // 
            this.pnlUserPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlUserPassword.Controls.Add(this.rdbUserPasswordCustom);
            this.pnlUserPassword.Controls.Add(this.txtCustomPAssword);
            this.pnlUserPassword.Controls.Add(this.rdbUserPasswordDefault);
            this.pnlUserPassword.Enabled = false;
            this.pnlUserPassword.Location = new System.Drawing.Point(154, 105);
            this.pnlUserPassword.Name = "pnlUserPassword";
            this.pnlUserPassword.Size = new System.Drawing.Size(361, 24);
            this.pnlUserPassword.TabIndex = 11;
            // 
            // rdbUserPasswordCustom
            // 
            this.rdbUserPasswordCustom.AutoSize = true;
            this.rdbUserPasswordCustom.Checked = true;
            this.rdbUserPasswordCustom.Location = new System.Drawing.Point(67, 4);
            this.rdbUserPasswordCustom.Name = "rdbUserPasswordCustom";
            this.rdbUserPasswordCustom.Size = new System.Drawing.Size(60, 17);
            this.rdbUserPasswordCustom.TabIndex = 3;
            this.rdbUserPasswordCustom.TabStop = true;
            this.rdbUserPasswordCustom.Text = "Custom";
            this.rdbUserPasswordCustom.UseVisualStyleBackColor = true;
            this.rdbUserPasswordCustom.CheckedChanged += new System.EventHandler(this.rdbUserPasswordCustom_CheckedChanged);
            // 
            // txtCustomPAssword
            // 
            this.txtCustomPAssword.Enabled = false;
            this.txtCustomPAssword.Location = new System.Drawing.Point(131, 2);
            this.txtCustomPAssword.Name = "txtCustomPAssword";
            this.txtCustomPAssword.Size = new System.Drawing.Size(228, 20);
            this.txtCustomPAssword.TabIndex = 10;
            // 
            // rdbUserPasswordDefault
            // 
            this.rdbUserPasswordDefault.AutoSize = true;
            this.rdbUserPasswordDefault.Enabled = false;
            this.rdbUserPasswordDefault.Location = new System.Drawing.Point(2, 4);
            this.rdbUserPasswordDefault.Name = "rdbUserPasswordDefault";
            this.rdbUserPasswordDefault.Size = new System.Drawing.Size(59, 17);
            this.rdbUserPasswordDefault.TabIndex = 2;
            this.rdbUserPasswordDefault.Text = "Default";
            this.rdbUserPasswordDefault.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            this.panel3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.RdbCustomServer);
            this.panel3.Controls.Add(this.rdpDefaultServer);
            this.panel3.Controls.Add(this.txtCustomServerName);
            this.panel3.Location = new System.Drawing.Point(153, 14);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(360, 45);
            this.panel3.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(113, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "CustomServer Name  :";
            // 
            // RdbCustomServer
            // 
            this.RdbCustomServer.AutoSize = true;
            this.RdbCustomServer.Location = new System.Drawing.Point(133, 2);
            this.RdbCustomServer.Name = "RdbCustomServer";
            this.RdbCustomServer.Size = new System.Drawing.Size(125, 17);
            this.RdbCustomServer.TabIndex = 3;
            this.RdbCustomServer.Text = "Custom Server Name";
            this.RdbCustomServer.UseVisualStyleBackColor = true;
            this.RdbCustomServer.CheckedChanged += new System.EventHandler(this.RdbCustomServer_CheckedChanged);
            // 
            // rdpDefaultServer
            // 
            this.rdpDefaultServer.AutoSize = true;
            this.rdpDefaultServer.Checked = true;
            this.rdpDefaultServer.Location = new System.Drawing.Point(2, 3);
            this.rdpDefaultServer.Name = "rdpDefaultServer";
            this.rdpDefaultServer.Size = new System.Drawing.Size(59, 17);
            this.rdpDefaultServer.TabIndex = 2;
            this.rdpDefaultServer.TabStop = true;
            this.rdpDefaultServer.Text = "Default";
            this.rdpDefaultServer.UseVisualStyleBackColor = true;
            this.rdpDefaultServer.CheckedChanged += new System.EventHandler(this.rdpDefaultServer_CheckedChanged);
            // 
            // txtCustomServerName
            // 
            this.txtCustomServerName.Enabled = false;
            this.txtCustomServerName.Location = new System.Drawing.Point(131, 22);
            this.txtCustomServerName.Name = "txtCustomServerName";
            this.txtCustomServerName.Size = new System.Drawing.Size(226, 20);
            this.txtCustomServerName.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(70, 18);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Server Name  :";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(520, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(216, 182);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(61, 134);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 13);
            this.label7.TabIndex = 16;
            this.label7.Text = "Database State :";
            // 
            // panel4
            // 
            this.panel4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel4.Controls.Add(this.rdbExisingDb);
            this.panel4.Controls.Add(this.rdbnewDb);
            this.panel4.Location = new System.Drawing.Point(153, 133);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(360, 21);
            this.panel4.TabIndex = 17;
            // 
            // rdbExisingDb
            // 
            this.rdbExisingDb.AutoSize = true;
            this.rdbExisingDb.Location = new System.Drawing.Point(134, 1);
            this.rdbExisingDb.Name = "rdbExisingDb";
            this.rdbExisingDb.Size = new System.Drawing.Size(107, 17);
            this.rdbExisingDb.TabIndex = 2;
            this.rdbExisingDb.Text = "Exising Database";
            this.rdbExisingDb.UseVisualStyleBackColor = true;
            this.rdbExisingDb.CheckedChanged += new System.EventHandler(this.rdbExisingDb_CheckedChanged);
            // 
            // rdbnewDb
            // 
            this.rdbnewDb.AutoSize = true;
            this.rdbnewDb.Checked = true;
            this.rdbnewDb.Location = new System.Drawing.Point(2, 1);
            this.rdbnewDb.Name = "rdbnewDb";
            this.rdbnewDb.Size = new System.Drawing.Size(96, 17);
            this.rdbnewDb.TabIndex = 2;
            this.rdbnewDb.TabStop = true;
            this.rdbnewDb.Text = "New Database";
            this.rdbnewDb.UseVisualStyleBackColor = true;
            // 
            // frmConnectionStringSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(788, 276);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.pnlUserPassword);
            this.Controls.Add(this.pnlUserID);
            this.Controls.Add(this.lblUserPassword);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnlDb);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConnectionStringSetting";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Connection String Setting";
            this.pnlDb.ResumeLayout(false);
            this.pnlDb.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlUserID.ResumeLayout(false);
            this.pnlUserID.PerformLayout();
            this.pnlUserPassword.ResumeLayout(false);
            this.pnlUserPassword.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rdbWindowsAuth;
        private System.Windows.Forms.RadioButton rdbAccountAuth;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rdbDatabaseDefault;
        private System.Windows.Forms.Panel pnlDb;
        private System.Windows.Forms.RadioButton rdbDatabaseCustom;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtCustomDb;
        private System.Windows.Forms.TextBox txtCustomUserID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblUserPassword;
        private System.Windows.Forms.Panel pnlUserID;
        private System.Windows.Forms.RadioButton rdbUserIdCustom;
        private System.Windows.Forms.RadioButton rdbUserIdDefault;
        private System.Windows.Forms.Panel pnlUserPassword;
        private System.Windows.Forms.RadioButton rdbUserPasswordCustom;
        private System.Windows.Forms.RadioButton rdbUserPasswordDefault;
        private System.Windows.Forms.TextBox txtCustomPAssword;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RadioButton RdbCustomServer;
        private System.Windows.Forms.RadioButton rdpDefaultServer;
        private System.Windows.Forms.TextBox txtCustomServerName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.RadioButton rdbExisingDb;
        private System.Windows.Forms.RadioButton rdbnewDb;
    }
}

