namespace OneClickPOS.MainPagesForms
{
    partial class FrmChooseAdditions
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmChooseAdditions));
            this.PanelItemsMaster = new System.Windows.Forms.FlowLayoutPanel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label91 = new System.Windows.Forms.Label();
            this.label90 = new System.Windows.Forms.Label();
            this.PanelItemsMaster.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // PanelItemsMaster
            // 
            resources.ApplyResources(this.PanelItemsMaster, "PanelItemsMaster");
            this.PanelItemsMaster.Controls.Add(this.panel5);
            this.PanelItemsMaster.Name = "PanelItemsMaster";
            this.PanelItemsMaster.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelItemsMaster_Paint);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel5.Controls.Add(this.label91);
            this.panel5.Controls.Add(this.label90);
            resources.ApplyResources(this.panel5, "panel5");
            this.panel5.Name = "panel5";
            this.panel5.Tag = "Table";
            this.panel5.Paint += new System.Windows.Forms.PaintEventHandler(this.panel5_Paint);
            // 
            // label91
            // 
            this.label91.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            resources.ApplyResources(this.label91, "label91");
            this.label91.ForeColor = System.Drawing.Color.Orange;
            this.label91.Name = "label91";
            this.label91.Tag = "Price";
            this.label91.Click += new System.EventHandler(this.label91_Click);
            // 
            // label90
            // 
            this.label90.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(55)))), ((int)(((byte)(90)))));
            resources.ApplyResources(this.label90, "label90");
            this.label90.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label90.ForeColor = System.Drawing.Color.White;
            this.label90.Name = "label90";
            this.label90.Tag = "Name";
            this.label90.Click += new System.EventHandler(this.label90_Click);
            // 
            // FrmChooseAdditions
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.PanelItemsMaster);
            this.MaximizeBox = false;
            this.Name = "FrmChooseAdditions";
            this.PanelItemsMaster.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel PanelItemsMaster;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label91;
        private System.Windows.Forms.Label label90;
    }
}