namespace OneClickPOS.MainPagesForms
{
    partial class frmMoveOrderFromTableToOther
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMoveOrderFromTableToOther));
            this.cmbTableFrom = new System.Windows.Forms.ComboBox();
            this.label34 = new System.Windows.Forms.Label();
            this.cmbTableTo = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblFromOrderDate = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblFromOrderValue = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblFromOrderNo = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblToOrderDate = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblToOrderValue = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblToOrderNo = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbTableFrom
            // 
            resources.ApplyResources(this.cmbTableFrom, "cmbTableFrom");
            this.cmbTableFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTableFrom.ForeColor = System.Drawing.Color.Black;
            this.cmbTableFrom.FormattingEnabled = true;
            this.cmbTableFrom.Name = "cmbTableFrom";
            this.cmbTableFrom.SelectedIndexChanged += new System.EventHandler(this.cmbTableFrom_SelectedIndexChanged);
            // 
            // label34
            // 
            resources.ApplyResources(this.label34, "label34");
            this.label34.BackColor = System.Drawing.Color.Transparent;
            this.label34.ForeColor = System.Drawing.Color.Black;
            this.label34.Name = "label34";
            // 
            // cmbTableTo
            // 
            resources.ApplyResources(this.cmbTableTo, "cmbTableTo");
            this.cmbTableTo.BackColor = System.Drawing.SystemColors.Info;
            this.cmbTableTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTableTo.ForeColor = System.Drawing.Color.Black;
            this.cmbTableTo.FormattingEnabled = true;
            this.cmbTableTo.Name = "cmbTableTo";
            this.cmbTableTo.SelectedIndexChanged += new System.EventHandler(this.cmbTableTo_SelectedIndexChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.lblFromOrderDate);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.lblFromOrderValue);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.lblFromOrderNo);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Name = "panel1";
            // 
            // lblFromOrderDate
            // 
            resources.ApplyResources(this.lblFromOrderDate, "lblFromOrderDate");
            this.lblFromOrderDate.Name = "lblFromOrderDate";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // lblFromOrderValue
            // 
            resources.ApplyResources(this.lblFromOrderValue, "lblFromOrderValue");
            this.lblFromOrderValue.Name = "lblFromOrderValue";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // lblFromOrderNo
            // 
            resources.ApplyResources(this.lblFromOrderNo, "lblFromOrderNo");
            this.lblFromOrderNo.Name = "lblFromOrderNo";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.SystemColors.Info;
            this.panel2.Controls.Add(this.lblToOrderDate);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.lblToOrderValue);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.lblToOrderNo);
            this.panel2.Name = "panel2";
            // 
            // lblToOrderDate
            // 
            resources.ApplyResources(this.lblToOrderDate, "lblToOrderDate");
            this.lblToOrderDate.Name = "lblToOrderDate";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // lblToOrderValue
            // 
            resources.ApplyResources(this.lblToOrderValue, "lblToOrderValue");
            this.lblToOrderValue.Name = "lblToOrderValue";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // lblToOrderNo
            // 
            resources.ApplyResources(this.lblToOrderNo, "lblToOrderNo");
            this.lblToOrderNo.Name = "lblToOrderNo";
            // 
            // frmMoveOrderFromTableToOther
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cmbTableTo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbTableFrom);
            this.Controls.Add(this.label34);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmMoveOrderFromTableToOther";
            this.Load += new System.EventHandler(this.frmMoveOrderFromTableToOther_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbTableFrom;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.ComboBox cmbTableTo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblFromOrderDate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblFromOrderValue;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblFromOrderNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblToOrderDate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblToOrderValue;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblToOrderNo;
    }
}