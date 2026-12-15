
namespace OneClickPOS.PlayStation
{
    partial class FrmChoosePsType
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmChoosePsType));
            this.pnlCaptainBill = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.btnChoose = new System.Windows.Forms.Button();
            this.pnlCaptainBill.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCaptainBill
            // 
            this.pnlCaptainBill.BackColor = System.Drawing.SystemColors.WindowText;
            this.pnlCaptainBill.Controls.Add(this.button1);
            this.pnlCaptainBill.Controls.Add(this.btnChoose);
            this.pnlCaptainBill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCaptainBill.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlCaptainBill.Location = new System.Drawing.Point(0, 0);
            this.pnlCaptainBill.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlCaptainBill.Name = "pnlCaptainBill";
            this.pnlCaptainBill.Size = new System.Drawing.Size(327, 141);
            this.pnlCaptainBill.TabIndex = 163;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Info;
            this.button1.Font = new System.Drawing.Font("Cairo", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.Location = new System.Drawing.Point(176, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(124, 111);
            this.button1.TabIndex = 113;
            this.button1.Text = "MULTI";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnChoose
            // 
            this.btnChoose.BackColor = System.Drawing.SystemColors.Info;
            this.btnChoose.Font = new System.Drawing.Font("Cairo", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChoose.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnChoose.Location = new System.Drawing.Point(22, 12);
            this.btnChoose.Name = "btnChoose";
            this.btnChoose.Size = new System.Drawing.Size(124, 111);
            this.btnChoose.TabIndex = 113;
            this.btnChoose.Text = "SINGLE";
            this.btnChoose.UseVisualStyleBackColor = false;
            this.btnChoose.Click += new System.EventHandler(this.btnChoose_Click);
            // 
            // FrmChoosePsType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(327, 141);
            this.ControlBox = false;
            this.Controls.Add(this.pnlCaptainBill);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "FrmChoosePsType";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "اغلاق الصندوق";
            this.pnlCaptainBill.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCaptainBill;
        private System.Windows.Forms.Button btnChoose;
        private System.Windows.Forms.Button button1;
    }
}