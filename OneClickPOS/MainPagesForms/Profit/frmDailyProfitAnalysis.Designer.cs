namespace OneClickPOS.MainPagesForms
{
    partial class frmDailyProfitAnalysis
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDailyProfitAnalysis));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCurrentMethod = new System.Windows.Forms.Label();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.flowFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.cbBranch = new System.Windows.Forms.CheckBox();
            this.cmbBranches = new System.Windows.Forms.ComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnViewReport = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.tblCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardSales = new System.Windows.Forms.Panel();
            this.lblTotalFinal = new System.Windows.Forms.Label();
            this.lblSalesTitle = new System.Windows.Forms.Label();
            this.pnlCardCost = new System.Windows.Forms.Panel();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.lblCostTitle = new System.Windows.Forms.Label();
            this.pnlCardGain = new System.Windows.Forms.Panel();
            this.lblTotalGain = new System.Windows.Forms.Label();
            this.lblGainTitle = new System.Windows.Forms.Label();
            this.pnlCardSal = new System.Windows.Forms.Panel();
            this.lblTotalSalaries = new System.Windows.Forms.Label();
            this.lblSalTitle = new System.Windows.Forms.Label();
            this.pnlCardExp = new System.Windows.Forms.Panel();
            this.lblTotalExpences = new System.Windows.Forms.Label();
            this.lblExpTitle = new System.Windows.Forms.Label();
            this.pnlCardNetProfit = new System.Windows.Forms.Panel();
            this.lblNetProfit = new System.Windows.Forms.Label();
            this.lblNetTitle = new System.Windows.Forms.Label();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.pbLoading = new System.Windows.Forms.PictureBox();
            this.dgDetails = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.flowFilters.SuspendLayout();
            this.tblCards.SuspendLayout();
            this.pnlCardSales.SuspendLayout();
            this.pnlCardCost.SuspendLayout();
            this.pnlCardGain.SuspendLayout();
            this.pnlCardSal.SuspendLayout();
            this.pnlCardExp.SuspendLayout();
            this.pnlCardNetProfit.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(87)))), ((int)(((byte)(154)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblCurrentMethod);
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(87)))), ((int)(((byte)(154)))));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Name = "lblTitle";
            // 
            // lblCurrentMethod
            // 
            resources.ApplyResources(this.lblCurrentMethod, "lblCurrentMethod");
            this.lblCurrentMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(204)))), ((int)(((byte)(21)))));
            this.lblCurrentMethod.Name = "lblCurrentMethod";
            // 
            // pnlFilters
            // 
            this.pnlFilters.BackColor = System.Drawing.Color.White;
            this.pnlFilters.Controls.Add(this.flowFilters);
            resources.ApplyResources(this.pnlFilters, "pnlFilters");
            this.pnlFilters.Name = "pnlFilters";
            // 
            // flowFilters
            // 
            this.flowFilters.Controls.Add(this.cbBranch);
            this.flowFilters.Controls.Add(this.cmbBranches);
            this.flowFilters.Controls.Add(this.lblFrom);
            this.flowFilters.Controls.Add(this.dtpFrom);
            this.flowFilters.Controls.Add(this.lblTo);
            this.flowFilters.Controls.Add(this.dtpTo);
            this.flowFilters.Controls.Add(this.btnViewReport);
            this.flowFilters.Controls.Add(this.btnPrint);
            resources.ApplyResources(this.flowFilters, "flowFilters");
            this.flowFilters.Name = "flowFilters";
            // 
            // cbBranch
            // 
            resources.ApplyResources(this.cbBranch, "cbBranch");
            this.cbBranch.Checked = true;
            this.cbBranch.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbBranch.Name = "cbBranch";
            // 
            // cmbBranches
            // 
            this.cmbBranches.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbBranches, "cmbBranches");
            this.cmbBranches.Name = "cmbBranches";
            // 
            // lblFrom
            // 
            resources.ApplyResources(this.lblFrom, "lblFrom");
            this.lblFrom.Name = "lblFrom";
            // 
            // dtpFrom
            // 
            resources.ApplyResources(this.dtpFrom, "dtpFrom");
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Name = "dtpFrom";
            // 
            // lblTo
            // 
            resources.ApplyResources(this.lblTo, "lblTo");
            this.lblTo.Name = "lblTo";
            // 
            // dtpTo
            // 
            resources.ApplyResources(this.dtpTo, "dtpTo");
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Name = "dtpTo";
            // 
            // btnViewReport
            // 
            this.btnViewReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnViewReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewReport.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnViewReport, "btnViewReport");
            this.btnViewReport.ForeColor = System.Drawing.Color.White;
            this.btnViewReport.Name = "btnViewReport";
            this.btnViewReport.UseVisualStyleBackColor = false;
            this.btnViewReport.Click += new System.EventHandler(this.btnViewReport_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // tblCards
            // 
            this.tblCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(243)))), ((int)(((byte)(248)))));
            resources.ApplyResources(this.tblCards, "tblCards");
            this.tblCards.Controls.Add(this.pnlCardSales, 0, 0);
            this.tblCards.Controls.Add(this.pnlCardCost, 1, 0);
            this.tblCards.Controls.Add(this.pnlCardGain, 2, 0);
            this.tblCards.Controls.Add(this.pnlCardSal, 3, 0);
            this.tblCards.Controls.Add(this.pnlCardExp, 4, 0);
            this.tblCards.Controls.Add(this.pnlCardNetProfit, 5, 0);
            this.tblCards.Name = "tblCards";
            // 
            // pnlCardSales
            // 
            this.pnlCardSales.BackColor = System.Drawing.Color.White;
            this.pnlCardSales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardSales.Controls.Add(this.lblTotalFinal);
            this.pnlCardSales.Controls.Add(this.lblSalesTitle);
            resources.ApplyResources(this.pnlCardSales, "pnlCardSales");
            this.pnlCardSales.Name = "pnlCardSales";
            // 
            // lblTotalFinal
            // 
            resources.ApplyResources(this.lblTotalFinal, "lblTotalFinal");
            this.lblTotalFinal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTotalFinal.Name = "lblTotalFinal";
            // 
            // lblSalesTitle
            // 
            resources.ApplyResources(this.lblSalesTitle, "lblSalesTitle");
            this.lblSalesTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblSalesTitle.Name = "lblSalesTitle";
            // 
            // pnlCardCost
            // 
            this.pnlCardCost.BackColor = System.Drawing.Color.White;
            this.pnlCardCost.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardCost.Controls.Add(this.lblTotalCost);
            this.pnlCardCost.Controls.Add(this.lblCostTitle);
            resources.ApplyResources(this.pnlCardCost, "pnlCardCost");
            this.pnlCardCost.Name = "pnlCardCost";
            // 
            // lblTotalCost
            // 
            resources.ApplyResources(this.lblTotalCost, "lblTotalCost");
            this.lblTotalCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.lblTotalCost.Name = "lblTotalCost";
            // 
            // lblCostTitle
            // 
            resources.ApplyResources(this.lblCostTitle, "lblCostTitle");
            this.lblCostTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblCostTitle.Name = "lblCostTitle";
            // 
            // pnlCardGain
            // 
            this.pnlCardGain.BackColor = System.Drawing.Color.White;
            this.pnlCardGain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardGain.Controls.Add(this.lblTotalGain);
            this.pnlCardGain.Controls.Add(this.lblGainTitle);
            resources.ApplyResources(this.pnlCardGain, "pnlCardGain");
            this.pnlCardGain.Name = "pnlCardGain";
            // 
            // lblTotalGain
            // 
            resources.ApplyResources(this.lblTotalGain, "lblTotalGain");
            this.lblTotalGain.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.lblTotalGain.Name = "lblTotalGain";
            // 
            // lblGainTitle
            // 
            resources.ApplyResources(this.lblGainTitle, "lblGainTitle");
            this.lblGainTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblGainTitle.Name = "lblGainTitle";
            // 
            // pnlCardSal
            // 
            this.pnlCardSal.BackColor = System.Drawing.Color.White;
            this.pnlCardSal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardSal.Controls.Add(this.lblTotalSalaries);
            this.pnlCardSal.Controls.Add(this.lblSalTitle);
            resources.ApplyResources(this.pnlCardSal, "pnlCardSal");
            this.pnlCardSal.Name = "pnlCardSal";
            // 
            // lblTotalSalaries
            // 
            resources.ApplyResources(this.lblTotalSalaries, "lblTotalSalaries");
            this.lblTotalSalaries.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblTotalSalaries.Name = "lblTotalSalaries";
            // 
            // lblSalTitle
            // 
            resources.ApplyResources(this.lblSalTitle, "lblSalTitle");
            this.lblSalTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblSalTitle.Name = "lblSalTitle";
            // 
            // pnlCardExp
            // 
            this.pnlCardExp.BackColor = System.Drawing.Color.White;
            this.pnlCardExp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardExp.Controls.Add(this.lblTotalExpences);
            this.pnlCardExp.Controls.Add(this.lblExpTitle);
            resources.ApplyResources(this.pnlCardExp, "pnlCardExp");
            this.pnlCardExp.Name = "pnlCardExp";
            // 
            // lblTotalExpences
            // 
            resources.ApplyResources(this.lblTotalExpences, "lblTotalExpences");
            this.lblTotalExpences.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.lblTotalExpences.Name = "lblTotalExpences";
            // 
            // lblExpTitle
            // 
            resources.ApplyResources(this.lblExpTitle, "lblExpTitle");
            this.lblExpTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblExpTitle.Name = "lblExpTitle";
            // 
            // pnlCardNetProfit
            // 
            this.pnlCardNetProfit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.pnlCardNetProfit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardNetProfit.Controls.Add(this.lblNetProfit);
            this.pnlCardNetProfit.Controls.Add(this.lblNetTitle);
            resources.ApplyResources(this.pnlCardNetProfit, "pnlCardNetProfit");
            this.pnlCardNetProfit.Name = "pnlCardNetProfit";
            // 
            // lblNetProfit
            // 
            resources.ApplyResources(this.lblNetProfit, "lblNetProfit");
            this.lblNetProfit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.lblNetProfit.Name = "lblNetProfit";
            // 
            // lblNetTitle
            // 
            resources.ApplyResources(this.lblNetTitle, "lblNetTitle");
            this.lblNetTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblNetTitle.Name = "lblNetTitle";
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(243)))), ((int)(((byte)(248)))));
            this.pnlGrid.Controls.Add(this.pbLoading);
            this.pnlGrid.Controls.Add(this.dgDetails);
            resources.ApplyResources(this.pnlGrid, "pnlGrid");
            this.pnlGrid.Name = "pnlGrid";
            // 
            // pbLoading
            // 
            resources.ApplyResources(this.pbLoading, "pbLoading");
            this.pbLoading.Name = "pbLoading";
            this.pbLoading.TabStop = false;
            // 
            // dgDetails
            // 
            this.dgDetails.AllowUserToAddRows = false;
            this.dgDetails.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(87)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Cairo", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgDetails, "dgDetails");
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Cairo", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgDetails.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.ReadOnly = true;
            this.dgDetails.RowHeadersVisible = false;
            this.dgDetails.RowTemplate.Height = 34;
            this.dgDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // frmDailyProfitAnalysis
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(243)))), ((int)(((byte)(248)))));
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlFilters);
            this.Controls.Add(this.tblCards);
            this.Controls.Add(this.pnlHeader);
            this.Name = "frmDailyProfitAnalysis";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmDailyProfitAnalysis_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlFilters.ResumeLayout(false);
            this.flowFilters.ResumeLayout(false);
            this.flowFilters.PerformLayout();
            this.tblCards.ResumeLayout(false);
            this.pnlCardSales.ResumeLayout(false);
            this.pnlCardCost.ResumeLayout(false);
            this.pnlCardGain.ResumeLayout(false);
            this.pnlCardSal.ResumeLayout(false);
            this.pnlCardExp.ResumeLayout(false);
            this.pnlCardNetProfit.ResumeLayout(false);
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCurrentMethod;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.FlowLayoutPanel flowFilters;
        private System.Windows.Forms.CheckBox cbBranch;
        private System.Windows.Forms.ComboBox cmbBranches;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnViewReport;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TableLayoutPanel tblCards;
        private System.Windows.Forms.Panel pnlCardSales;
        private System.Windows.Forms.Label lblSalesTitle;
        private System.Windows.Forms.Label lblTotalFinal;
        private System.Windows.Forms.Panel pnlCardCost;
        private System.Windows.Forms.Label lblCostTitle;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Panel pnlCardGain;
        private System.Windows.Forms.Label lblGainTitle;
        private System.Windows.Forms.Label lblTotalGain;
        private System.Windows.Forms.Panel pnlCardSal;
        private System.Windows.Forms.Label lblSalTitle;
        private System.Windows.Forms.Label lblTotalSalaries;
        private System.Windows.Forms.Panel pnlCardExp;
        private System.Windows.Forms.Label lblExpTitle;
        private System.Windows.Forms.Label lblTotalExpences;
        private System.Windows.Forms.Panel pnlCardNetProfit;
        private System.Windows.Forms.Label lblNetTitle;
        private System.Windows.Forms.Label lblNetProfit;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgDetails;
        private System.Windows.Forms.PictureBox pbLoading;
    }
}