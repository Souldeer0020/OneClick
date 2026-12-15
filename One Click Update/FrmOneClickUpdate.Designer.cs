namespace One_Click_Update
{
    partial class FrmOneClickUpdate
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmOneClickUpdate));
            this.rbDefault = new System.Windows.Forms.RadioButton();
            this.rbDatabase = new System.Windows.Forms.RadioButton();
            this.pnlDatabase = new System.Windows.Forms.Panel();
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
            this.rbDefault.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Bold);
            this.rbDefault.Location = new System.Drawing.Point(233, 7);
            this.rbDefault.Name = "rbDefault";
            this.rbDefault.Size = new System.Drawing.Size(128, 27);
            this.rbDefault.TabIndex = 9;
            this.rbDefault.Text = "Default Data";
            this.rbDefault.UseVisualStyleBackColor = true;
            // 
            // rbDatabase
            // 
            this.rbDatabase.AutoSize = true;
            this.rbDatabase.Checked = true;
            this.rbDatabase.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Bold);
            this.rbDatabase.Location = new System.Drawing.Point(58, 7);
            this.rbDatabase.Name = "rbDatabase";
            this.rbDatabase.Size = new System.Drawing.Size(102, 27);
            this.rbDatabase.TabIndex = 8;
            this.rbDatabase.TabStop = true;
            this.rbDatabase.Text = "Database";
            this.rbDatabase.UseVisualStyleBackColor = true;
            // 
            // pnlDatabase
            // 
            this.pnlDatabase.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.pnlDatabase.Controls.Add(this.btnUpdate);
            this.pnlDatabase.Controls.Add(this.txtServerName);
            this.pnlDatabase.Controls.Add(this.label1);
            this.pnlDatabase.Controls.Add(this.groupBox2);
            this.pnlDatabase.Controls.Add(this.groupBox1);
            this.pnlDatabase.Location = new System.Drawing.Point(12, 46);
            this.pnlDatabase.Name = "pnlDatabase";
            this.pnlDatabase.Size = new System.Drawing.Size(394, 346);
            this.pnlDatabase.TabIndex = 10;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.SystemColors.Info;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(116, 295);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(162, 42);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // txtServerName
            // 
            this.txtServerName.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold);
            this.txtServerName.Location = new System.Drawing.Point(125, 12);
            this.txtServerName.Name = "txtServerName";
            this.txtServerName.Size = new System.Drawing.Size(245, 33);
            this.txtServerName.TabIndex = 0;
            this.txtServerName.Text = ".";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 17);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label1.Size = new System.Drawing.Size(113, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Server Name";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbSameFalse);
            this.groupBox2.Controls.Add(this.rbSameTrue);
            this.groupBox2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(15, 167);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(355, 121);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Attach Database File";
            // 
            // rbSameFalse
            // 
            this.rbSameFalse.AutoSize = true;
            this.rbSameFalse.Checked = true;
            this.rbSameFalse.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Bold);
            this.rbSameFalse.Location = new System.Drawing.Point(45, 71);
            this.rbSameFalse.Name = "rbSameFalse";
            this.rbSameFalse.Size = new System.Drawing.Size(66, 27);
            this.rbSameFalse.TabIndex = 1;
            this.rbSameFalse.TabStop = true;
            this.rbSameFalse.Text = "false";
            this.rbSameFalse.UseVisualStyleBackColor = true;
            // 
            // rbSameTrue
            // 
            this.rbSameTrue.AutoSize = true;
            this.rbSameTrue.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Bold);
            this.rbSameTrue.Location = new System.Drawing.Point(45, 37);
            this.rbSameTrue.Name = "rbSameTrue";
            this.rbSameTrue.Size = new System.Drawing.Size(63, 27);
            this.rbSameTrue.TabIndex = 0;
            this.rbSameTrue.Text = "True";
            this.rbSameTrue.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbKindFalse);
            this.groupBox1.Controls.Add(this.rbKindTrue);
            this.groupBox1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(15, 59);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(355, 101);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Database Location";
            // 
            // rbKindFalse
            // 
            this.rbKindFalse.AutoSize = true;
            this.rbKindFalse.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Bold);
            this.rbKindFalse.Location = new System.Drawing.Point(45, 60);
            this.rbKindFalse.Name = "rbKindFalse";
            this.rbKindFalse.Size = new System.Drawing.Size(158, 27);
            this.rbKindFalse.TabIndex = 1;
            this.rbKindFalse.Text = "Server Database";
            this.rbKindFalse.UseVisualStyleBackColor = true;
            // 
            // rbKindTrue
            // 
            this.rbKindTrue.AutoSize = true;
            this.rbKindTrue.Checked = true;
            this.rbKindTrue.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Bold);
            this.rbKindTrue.Location = new System.Drawing.Point(45, 26);
            this.rbKindTrue.Name = "rbKindTrue";
            this.rbKindTrue.Size = new System.Drawing.Size(146, 27);
            this.rbKindTrue.TabIndex = 0;
            this.rbKindTrue.TabStop = true;
            this.rbKindTrue.Text = "Local Database";
            this.rbKindTrue.UseVisualStyleBackColor = true;
            // 
            // FrmOneClickUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(417, 408);
            this.Controls.Add(this.rbDefault);
            this.Controls.Add(this.rbDatabase);
            this.Controls.Add(this.pnlDatabase);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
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
    }
}

