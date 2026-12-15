namespace OneClickPOS.Reports
{
    partial class frmProfitsRpt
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProfitsRpt));
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbBranch = new System.Windows.Forms.CheckBox();
            this.cmbBranches = new System.Windows.Forms.ComboBox();
            this.BtnViewReport = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblProfet = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblFinalProfet = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.lblDateTo = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDateFrom = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.lblTotalSalesRefund = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblSaelsBalance = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblSalesCost = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblStockBeforeCost = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.lblPurchasesTotal = new System.Windows.Forms.Label();
            this.lblPurchasesRefundTotal = new System.Windows.Forms.Label();
            this.lblPurchasesBalances = new System.Windows.Forms.Label();
            this.lblAllStockCost = new System.Windows.Forms.Label();
            this.lblStockCost = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.label20 = new System.Windows.Forms.Label();
            this.lblOutput = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.lblInput = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.cbBranch);
            this.panel1.Controls.Add(this.cmbBranches);
            this.panel1.Controls.Add(this.BtnViewReport);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.dtpFrom);
            this.panel1.Controls.Add(this.dtpTo);
            this.panel1.Name = "panel1";
            // 
            // cbBranch
            // 
            resources.ApplyResources(this.cbBranch, "cbBranch");
            this.cbBranch.Name = "cbBranch";
            this.cbBranch.UseVisualStyleBackColor = true;
            // 
            // cmbBranches
            // 
            resources.ApplyResources(this.cmbBranches, "cmbBranches");
            this.cmbBranches.FormattingEnabled = true;
            this.cmbBranches.Name = "cmbBranches";
            // 
            // BtnViewReport
            // 
            resources.ApplyResources(this.BtnViewReport, "BtnViewReport");
            this.BtnViewReport.BackColor = System.Drawing.Color.White;
            this.BtnViewReport.Name = "BtnViewReport";
            this.BtnViewReport.UseVisualStyleBackColor = false;
            this.BtnViewReport.Click += new System.EventHandler(this.BtnViewReport_Click);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // dtpFrom
            // 
            resources.ApplyResources(this.dtpFrom, "dtpFrom");
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Name = "dtpFrom";
            // 
            // dtpTo
            // 
            resources.ApplyResources(this.dtpTo, "dtpTo");
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Name = "dtpTo";
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.SteelBlue;
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Name = "panel2";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Name = "label7";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Name = "label6";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Name = "label2";
            // 
            // panel4
            // 
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.BackColor = System.Drawing.Color.SlateGray;
            this.panel4.Controls.Add(this.lblProfet);
            this.panel4.Controls.Add(this.label19);
            this.panel4.Name = "panel4";
            // 
            // lblProfet
            // 
            resources.ApplyResources(this.lblProfet, "lblProfet");
            this.lblProfet.ForeColor = System.Drawing.Color.White;
            this.lblProfet.Name = "lblProfet";
            // 
            // label19
            // 
            resources.ApplyResources(this.label19, "label19");
            this.label19.ForeColor = System.Drawing.Color.White;
            this.label19.Name = "label19";
            // 
            // panel5
            // 
            resources.ApplyResources(this.panel5, "panel5");
            this.panel5.BackColor = System.Drawing.Color.SteelBlue;
            this.panel5.Controls.Add(this.lblFinalProfet);
            this.panel5.Controls.Add(this.label21);
            this.panel5.Name = "panel5";
            // 
            // lblFinalProfet
            // 
            resources.ApplyResources(this.lblFinalProfet, "lblFinalProfet");
            this.lblFinalProfet.BackColor = System.Drawing.Color.White;
            this.lblFinalProfet.ForeColor = System.Drawing.Color.Black;
            this.lblFinalProfet.Name = "lblFinalProfet";
            // 
            // label21
            // 
            resources.ApplyResources(this.label21, "label21");
            this.label21.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.label21.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label21.Name = "label21";
            // 
            // panel6
            // 
            resources.ApplyResources(this.panel6, "panel6");
            this.panel6.BackColor = System.Drawing.Color.SteelBlue;
            this.panel6.Controls.Add(this.lblDateTo);
            this.panel6.Controls.Add(this.label3);
            this.panel6.Controls.Add(this.lblDateFrom);
            this.panel6.Controls.Add(this.label1);
            this.panel6.Name = "panel6";
            // 
            // lblDateTo
            // 
            resources.ApplyResources(this.lblDateTo, "lblDateTo");
            this.lblDateTo.ForeColor = System.Drawing.Color.White;
            this.lblDateTo.Name = "lblDateTo";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Name = "label3";
            // 
            // lblDateFrom
            // 
            resources.ApplyResources(this.lblDateFrom, "lblDateFrom");
            this.lblDateFrom.ForeColor = System.Drawing.Color.White;
            this.lblDateFrom.Name = "lblDateFrom";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Name = "label1";
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.label9, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.label11, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblTotalSales, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblTotalSalesRefund, 1, 1);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Name = "label9";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Name = "label11";
            // 
            // lblTotalSales
            // 
            resources.ApplyResources(this.lblTotalSales, "lblTotalSales");
            this.lblTotalSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTotalSales.ForeColor = System.Drawing.Color.Black;
            this.lblTotalSales.Name = "lblTotalSales";
            // 
            // lblTotalSalesRefund
            // 
            resources.ApplyResources(this.lblTotalSalesRefund, "lblTotalSalesRefund");
            this.lblTotalSalesRefund.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTotalSalesRefund.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTotalSalesRefund.Name = "lblTotalSalesRefund";
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel3.Controls.Add(this.lblSaelsBalance);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Name = "panel3";
            // 
            // lblSaelsBalance
            // 
            resources.ApplyResources(this.lblSaelsBalance, "lblSaelsBalance");
            this.lblSaelsBalance.ForeColor = System.Drawing.Color.White;
            this.lblSaelsBalance.Name = "lblSaelsBalance";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Name = "label8";
            // 
            // tableLayoutPanel2
            // 
            resources.ApplyResources(this.tableLayoutPanel2, "tableLayoutPanel2");
            this.tableLayoutPanel2.Controls.Add(this.lblSalesCost, 0, 7);
            this.tableLayoutPanel2.Controls.Add(this.label10, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.label12, 2, 1);
            this.tableLayoutPanel2.Controls.Add(this.lblStockBeforeCost, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.label13, 2, 2);
            this.tableLayoutPanel2.Controls.Add(this.label14, 2, 3);
            this.tableLayoutPanel2.Controls.Add(this.label15, 2, 4);
            this.tableLayoutPanel2.Controls.Add(this.label16, 2, 5);
            this.tableLayoutPanel2.Controls.Add(this.label17, 2, 6);
            this.tableLayoutPanel2.Controls.Add(this.lblPurchasesTotal, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.lblPurchasesRefundTotal, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.lblPurchasesBalances, 1, 4);
            this.tableLayoutPanel2.Controls.Add(this.lblAllStockCost, 1, 5);
            this.tableLayoutPanel2.Controls.Add(this.lblStockCost, 1, 6);
            this.tableLayoutPanel2.Controls.Add(this.label23, 2, 7);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            // 
            // lblSalesCost
            // 
            resources.ApplyResources(this.lblSalesCost, "lblSalesCost");
            this.lblSalesCost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblSalesCost.ForeColor = System.Drawing.Color.DarkRed;
            this.lblSalesCost.Name = "lblSalesCost";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Name = "label10";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Name = "label12";
            // 
            // lblStockBeforeCost
            // 
            resources.ApplyResources(this.lblStockBeforeCost, "lblStockBeforeCost");
            this.lblStockBeforeCost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblStockBeforeCost.ForeColor = System.Drawing.Color.Black;
            this.lblStockBeforeCost.Name = "lblStockBeforeCost";
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Name = "label13";
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Name = "label14";
            // 
            // label15
            // 
            resources.ApplyResources(this.label15, "label15");
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Name = "label15";
            // 
            // label16
            // 
            resources.ApplyResources(this.label16, "label16");
            this.label16.ForeColor = System.Drawing.Color.Black;
            this.label16.Name = "label16";
            // 
            // label17
            // 
            resources.ApplyResources(this.label17, "label17");
            this.label17.ForeColor = System.Drawing.Color.Black;
            this.label17.Name = "label17";
            // 
            // lblPurchasesTotal
            // 
            resources.ApplyResources(this.lblPurchasesTotal, "lblPurchasesTotal");
            this.lblPurchasesTotal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPurchasesTotal.ForeColor = System.Drawing.Color.Black;
            this.lblPurchasesTotal.Name = "lblPurchasesTotal";
            // 
            // lblPurchasesRefundTotal
            // 
            resources.ApplyResources(this.lblPurchasesRefundTotal, "lblPurchasesRefundTotal");
            this.lblPurchasesRefundTotal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPurchasesRefundTotal.ForeColor = System.Drawing.Color.DarkRed;
            this.lblPurchasesRefundTotal.Name = "lblPurchasesRefundTotal";
            // 
            // lblPurchasesBalances
            // 
            resources.ApplyResources(this.lblPurchasesBalances, "lblPurchasesBalances");
            this.lblPurchasesBalances.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPurchasesBalances.ForeColor = System.Drawing.Color.Black;
            this.lblPurchasesBalances.Name = "lblPurchasesBalances";
            // 
            // lblAllStockCost
            // 
            resources.ApplyResources(this.lblAllStockCost, "lblAllStockCost");
            this.lblAllStockCost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAllStockCost.ForeColor = System.Drawing.Color.Black;
            this.lblAllStockCost.Name = "lblAllStockCost";
            // 
            // lblStockCost
            // 
            resources.ApplyResources(this.lblStockCost, "lblStockCost");
            this.lblStockCost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblStockCost.ForeColor = System.Drawing.Color.DarkRed;
            this.lblStockCost.Name = "lblStockCost";
            // 
            // label23
            // 
            resources.ApplyResources(this.label23, "label23");
            this.label23.ForeColor = System.Drawing.Color.Black;
            this.label23.Name = "label23";
            // 
            // tableLayoutPanel3
            // 
            resources.ApplyResources(this.tableLayoutPanel3, "tableLayoutPanel3");
            this.tableLayoutPanel3.Controls.Add(this.label20, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.lblOutput, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.label18, 2, 1);
            this.tableLayoutPanel3.Controls.Add(this.lblInput, 1, 1);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            // 
            // label20
            // 
            resources.ApplyResources(this.label20, "label20");
            this.label20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label20.ForeColor = System.Drawing.Color.Black;
            this.label20.Name = "label20";
            // 
            // lblOutput
            // 
            resources.ApplyResources(this.lblOutput, "lblOutput");
            this.lblOutput.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblOutput.ForeColor = System.Drawing.Color.DarkRed;
            this.lblOutput.Name = "lblOutput";
            // 
            // label18
            // 
            resources.ApplyResources(this.label18, "label18");
            this.label18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label18.ForeColor = System.Drawing.Color.Black;
            this.label18.Name = "label18";
            // 
            // lblInput
            // 
            resources.ApplyResources(this.lblInput, "lblInput");
            this.lblInput.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblInput.ForeColor = System.Drawing.Color.DarkRed;
            this.lblInput.Name = "lblInput";
            // 
            // frmProfitsRpt
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tableLayoutPanel3);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "frmProfitsRpt";
            this.Load += new System.EventHandler(this.frmProfitsRpt_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BtnViewReport;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label lblDateTo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblDateFrom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Label lblTotalSalesRefund;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblSaelsBalance;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label lblSalesCost;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblStockBeforeCost;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lblPurchasesTotal;
        private System.Windows.Forms.Label lblPurchasesRefundTotal;
        private System.Windows.Forms.Label lblPurchasesBalances;
        private System.Windows.Forms.Label lblAllStockCost;
        private System.Windows.Forms.Label lblStockCost;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label lblProfet;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.Label lblFinalProfet;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.ComboBox cmbBranches;
        private System.Windows.Forms.CheckBox cbBranch;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lblInput;
    }
}