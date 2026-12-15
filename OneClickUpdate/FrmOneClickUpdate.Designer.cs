namespace OneClickUpdate
{
    partial class FrmOneClickUpdate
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmOneClickUpdate));
            this.rbDefault = new System.Windows.Forms.RadioButton();
            this.rbDatabase = new System.Windows.Forms.RadioButton();
            this.pnlDatabase = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.txtServerName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbSameFalse = new System.Windows.Forms.RadioButton();
            this.rbSameTrue = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbKindFalse = new System.Windows.Forms.RadioButton();
            this.rbKindTrue = new System.Windows.Forms.RadioButton();
            this.pnlDatabase.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // rbDefault
            // 
            this.rbDefault.AutoSize = true;
            this.rbDefault.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.rbDefault.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.rbDefault.Location = new System.Drawing.Point(230, 22);
            this.rbDefault.Name = "rbDefault";
            this.rbDefault.Size = new System.Drawing.Size(112, 24);
            this.rbDefault.TabIndex = 1;
            this.rbDefault.Text = "Default Data";
            this.rbDefault.UseVisualStyleBackColor = true;
            // 
            // rbDatabase
            // 
            this.rbDatabase.AutoSize = true;
            this.rbDatabase.Checked = true;
            this.rbDatabase.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.rbDatabase.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.rbDatabase.Location = new System.Drawing.Point(50, 22);
            this.rbDatabase.Name = "rbDatabase";
            this.rbDatabase.Size = new System.Drawing.Size(91, 24);
            this.rbDatabase.TabIndex = 0;
            this.rbDatabase.TabStop = true;
            this.rbDatabase.Text = "Database";
            this.rbDatabase.UseVisualStyleBackColor = true;
            // 
            // pnlDatabase
            // 
            this.pnlDatabase.BackColor = System.Drawing.Color.White;
            this.pnlDatabase.Controls.Add(this.lblStatus);
            this.pnlDatabase.Controls.Add(this.progressBar);
            this.pnlDatabase.Controls.Add(this.btnUpdate);
            this.pnlDatabase.Controls.Add(this.txtServerName);
            this.pnlDatabase.Controls.Add(this.label1);
            this.pnlDatabase.Controls.Add(this.groupBox2);
            this.pnlDatabase.Controls.Add(this.groupBox1);
            this.pnlDatabase.Location = new System.Drawing.Point(20, 58);
            this.pnlDatabase.Name = "pnlDatabase";
            this.pnlDatabase.Size = new System.Drawing.Size(395, 370);
            this.pnlDatabase.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblStatus.Location = new System.Drawing.Point(20, 260);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(355, 18);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "جاهز";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(20, 282);
            this.progressBar.MarqueeAnimationSpeed = 30;
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(355, 6);
            this.progressBar.TabIndex = 6;
            this.progressBar.Visible = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(20, 305);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(355, 42);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Text = "Update Now";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // txtServerName
            // 
            this.txtServerName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtServerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtServerName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtServerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtServerName.Location = new System.Drawing.Point(125, 20);
            this.txtServerName.Name = "txtServerName";
            this.txtServerName.Size = new System.Drawing.Size(250, 26);
            this.txtServerName.TabIndex = 0;
            this.txtServerName.Text = ".";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.label1.Location = new System.Drawing.Point(20, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "Server Name";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbSameFalse);
            this.groupBox2.Controls.Add(this.rbSameTrue);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.groupBox2.Location = new System.Drawing.Point(20, 160);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(355, 85);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Attach Database File";
            // 
            // rbSameFalse
            // 
            this.rbSameFalse.AutoSize = true;
            this.rbSameFalse.Checked = true;
            this.rbSameFalse.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.rbSameFalse.Location = new System.Drawing.Point(180, 35);
            this.rbSameFalse.Name = "rbSameFalse";
            this.rbSameFalse.Size = new System.Drawing.Size(55, 21);
            this.rbSameFalse.TabIndex = 1;
            this.rbSameFalse.TabStop = true;
            this.rbSameFalse.Text = "False";
            this.rbSameFalse.UseVisualStyleBackColor = true;
            // 
            // rbSameTrue
            // 
            this.rbSameTrue.AutoSize = true;
            this.rbSameTrue.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.rbSameTrue.Location = new System.Drawing.Point(40, 35);
            this.rbSameTrue.Name = "rbSameTrue";
            this.rbSameTrue.Size = new System.Drawing.Size(51, 21);
            this.rbSameTrue.TabIndex = 0;
            this.rbSameTrue.Text = "True";
            this.rbSameTrue.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbKindFalse);
            this.groupBox1.Controls.Add(this.rbKindTrue);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.groupBox1.Location = new System.Drawing.Point(20, 65);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(355, 85);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Database Location";
            // 
            // rbKindFalse
            // 
            this.rbKindFalse.AutoSize = true;
            this.rbKindFalse.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.rbKindFalse.Location = new System.Drawing.Point(180, 35);
            this.rbKindFalse.Name = "rbKindFalse";
            this.rbKindFalse.Size = new System.Drawing.Size(121, 21);
            this.rbKindFalse.TabIndex = 1;
            this.rbKindFalse.Text = "Server Database";
            this.rbKindFalse.UseVisualStyleBackColor = true;
            // 
            // rbKindTrue
            // 
            this.rbKindTrue.AutoSize = true;
            this.rbKindTrue.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.rbKindTrue.Location = new System.Drawing.Point(40, 35);
            this.rbKindTrue.Name = "rbKindTrue";
            this.rbKindTrue.Size = new System.Drawing.Size(114, 21);
            this.rbKindTrue.TabIndex = 0;
            this.rbKindTrue.TabStop = true;
            this.rbKindTrue.Text = "Local Database";
            this.rbKindTrue.UseVisualStyleBackColor = true;
            // 
            // FrmOneClickUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(435, 450);
            this.Controls.Add(this.rbDefault);
            this.Controls.Add(this.rbDatabase);
            this.Controls.Add(this.pnlDatabase);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FrmOneClickUpdate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "One Click Update";
            this.pnlDatabase.ResumeLayout(false);
            this.pnlDatabase.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.RadioButton rbDefault;
        private System.Windows.Forms.RadioButton rbDatabase;
        private System.Windows.Forms.Panel pnlDatabase;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.TextBox txtServerName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbSameFalse;
        private System.Windows.Forms.RadioButton rbSameTrue;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbKindFalse;
        private System.Windows.Forms.RadioButton rbKindTrue;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
    }
}