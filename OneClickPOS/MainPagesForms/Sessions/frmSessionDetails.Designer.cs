using System.Windows.Forms;

namespace OneClickPOS.Sessions
{
    partial class frmSessionDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSessionDetails));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgDetails = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnMoneySafesReport = new System.Windows.Forms.Button();
            this.btnPrintSessionDetails = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblState = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblPurchases = new System.Windows.Forms.Label();
            this.lblTotalPurchasesVISA = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.lblPaidBank = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.lblDiscountBills = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.lblTakenAmount = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.lblActualValCashier = new System.Windows.Forms.Label();
            this.lblActualValSession = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.lblPaidVisa = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblAllRefundSales = new System.Windows.Forms.Label();
            this.lblTotalRefundVisa = new System.Windows.Forms.Label();
            this.lblAgelRefund = new System.Windows.Forms.Label();
            this.lblRefundSales = new System.Windows.Forms.Label();
            this.lblBoxOut = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblBoxIn = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.lblTotalPurchases = new System.Windows.Forms.Label();
            this.lblAllSales = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblRefundPurchaes = new System.Windows.Forms.Label();
            this.lblTotalRefundPurchases = new System.Windows.Forms.Label();
            this.lblAgel = new System.Windows.Forms.Label();
            this.lblPaidCAsh = new System.Windows.Forms.Label();
            this.lblSessionFinal = new System.Windows.Forms.Label();
            this.lblTotalExpences = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblVenorPayments = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblClientPayments = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.visa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.visaAndCash = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.banktransfer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgDetails
            // 
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.AllowUserToAddRows = false;
            this.dgDetails.AllowUserToDeleteRows = false;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgDetails.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column3,
            this.Column2,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7,
            this.Column8,
            this.dgvtBalance,
            this.visa,
            this.visaAndCash,
            this.banktransfer});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Wheat;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgDetails.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(215)))), ((int)(((byte)(229)))));
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.ReadOnly = true;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgDetails.RowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgDetails.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgDetails.RowTemplate.Height = 32;
            this.dgDetails.StandardTab = true;
            this.dgDetails.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgDetails_CellFormatting);
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.btnMoneySafesReport);
            this.panel2.Controls.Add(this.btnPrintSessionDetails);
            this.panel2.Controls.Add(this.pictureBox2);
            this.panel2.Controls.Add(this.lblState);
            this.panel2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel2.Name = "panel2";
            // 
            // btnMoneySafesReport
            // 
            resources.ApplyResources(this.btnMoneySafesReport, "btnMoneySafesReport");
            this.btnMoneySafesReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnMoneySafesReport.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnMoneySafesReport.ForeColor = System.Drawing.Color.Black;
            this.btnMoneySafesReport.Image = global::OneClickPOS.Properties.Resources.Icon_Print;
            this.btnMoneySafesReport.Name = "btnMoneySafesReport";
            this.btnMoneySafesReport.UseVisualStyleBackColor = false;
            this.btnMoneySafesReport.Click += new System.EventHandler(this.btnMoneySafesReport_Click);
            // 
            // btnPrintSessionDetails
            // 
            resources.ApplyResources(this.btnPrintSessionDetails, "btnPrintSessionDetails");
            this.btnPrintSessionDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnPrintSessionDetails.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnPrintSessionDetails.ForeColor = System.Drawing.Color.Black;
            this.btnPrintSessionDetails.Image = global::OneClickPOS.Properties.Resources.Icon_Print;
            this.btnPrintSessionDetails.Name = "btnPrintSessionDetails";
            this.btnPrintSessionDetails.UseVisualStyleBackColor = false;
            this.btnPrintSessionDetails.Click += new System.EventHandler(this.btnPrintSessionDetails_Click);
            // 
            // pictureBox2
            // 
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.BackgroundImage = global::OneClickPOS.Properties.Resources.loooooogo;
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            // 
            // lblState
            // 
            resources.ApplyResources(this.lblState, "lblState");
            this.lblState.ForeColor = System.Drawing.Color.Black;
            this.lblState.Name = "lblState";
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.dgDetails);
            this.panel1.Name = "panel1";
            // 
            // panel4
            // 
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.Controls.Add(this.lblPurchases);
            this.panel4.Controls.Add(this.lblTotalPurchasesVISA);
            this.panel4.Controls.Add(this.label34);
            this.panel4.Controls.Add(this.label23);
            this.panel4.Controls.Add(this.lblPaidBank);
            this.panel4.Controls.Add(this.label22);
            this.panel4.Controls.Add(this.lblDiscountBills);
            this.panel4.Controls.Add(this.label21);
            this.panel4.Controls.Add(this.lblTakenAmount);
            this.panel4.Controls.Add(this.label19);
            this.panel4.Controls.Add(this.lblActualValCashier);
            this.panel4.Controls.Add(this.lblActualValSession);
            this.panel4.Controls.Add(this.label25);
            this.panel4.Controls.Add(this.label17);
            this.panel4.Controls.Add(this.lblPaidVisa);
            this.panel4.Controls.Add(this.label28);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Controls.Add(this.lblAllRefundSales);
            this.panel4.Controls.Add(this.lblTotalRefundVisa);
            this.panel4.Controls.Add(this.lblAgelRefund);
            this.panel4.Controls.Add(this.lblRefundSales);
            this.panel4.Controls.Add(this.lblBoxOut);
            this.panel4.Controls.Add(this.label8);
            this.panel4.Controls.Add(this.lblBoxIn);
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.label30);
            this.panel4.Controls.Add(this.label24);
            this.panel4.Controls.Add(this.label27);
            this.panel4.Controls.Add(this.label20);
            this.panel4.Controls.Add(this.label16);
            this.panel4.Controls.Add(this.lblTotalPurchases);
            this.panel4.Controls.Add(this.lblAllSales);
            this.panel4.Controls.Add(this.label15);
            this.panel4.Controls.Add(this.lblRefundPurchaes);
            this.panel4.Controls.Add(this.lblTotalRefundPurchases);
            this.panel4.Controls.Add(this.lblAgel);
            this.panel4.Controls.Add(this.lblPaidCAsh);
            this.panel4.Controls.Add(this.lblSessionFinal);
            this.panel4.Controls.Add(this.lblTotalExpences);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Controls.Add(this.lblVenorPayments);
            this.panel4.Controls.Add(this.label9);
            this.panel4.Controls.Add(this.lblClientPayments);
            this.panel4.Controls.Add(this.label7);
            this.panel4.Controls.Add(this.label13);
            this.panel4.Controls.Add(this.label32);
            this.panel4.Controls.Add(this.label11);
            this.panel4.Controls.Add(this.label10);
            this.panel4.Name = "panel4";
            // 
            // lblPurchases
            // 
            resources.ApplyResources(this.lblPurchases, "lblPurchases");
            this.lblPurchases.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblPurchases.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPurchases.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPurchases.ForeColor = System.Drawing.Color.Black;
            this.lblPurchases.Name = "lblPurchases";
            // 
            // lblTotalPurchasesVISA
            // 
            resources.ApplyResources(this.lblTotalPurchasesVISA, "lblTotalPurchasesVISA");
            this.lblTotalPurchasesVISA.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblTotalPurchasesVISA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalPurchasesVISA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTotalPurchasesVISA.ForeColor = System.Drawing.Color.Black;
            this.lblTotalPurchasesVISA.Name = "lblTotalPurchasesVISA";
            // 
            // label34
            // 
            resources.ApplyResources(this.label34, "label34");
            this.label34.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label34.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label34.ForeColor = System.Drawing.Color.Black;
            this.label34.Name = "label34";
            // 
            // label23
            // 
            resources.ApplyResources(this.label23, "label23");
            this.label23.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label23.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label23.ForeColor = System.Drawing.Color.Black;
            this.label23.Name = "label23";
            // 
            // lblPaidBank
            // 
            resources.ApplyResources(this.lblPaidBank, "lblPaidBank");
            this.lblPaidBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblPaidBank.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPaidBank.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPaidBank.ForeColor = System.Drawing.Color.Black;
            this.lblPaidBank.Name = "lblPaidBank";
            this.lblPaidBank.Click += new System.EventHandler(this.lblPaidBank_Click);
            // 
            // label22
            // 
            resources.ApplyResources(this.label22, "label22");
            this.label22.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label22.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label22.ForeColor = System.Drawing.Color.Black;
            this.label22.Name = "label22";
            // 
            // lblDiscountBills
            // 
            resources.ApplyResources(this.lblDiscountBills, "lblDiscountBills");
            this.lblDiscountBills.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lblDiscountBills.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDiscountBills.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDiscountBills.ForeColor = System.Drawing.Color.Black;
            this.lblDiscountBills.Name = "lblDiscountBills";
            // 
            // label21
            // 
            resources.ApplyResources(this.label21, "label21");
            this.label21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label21.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label21.ForeColor = System.Drawing.Color.Black;
            this.label21.Name = "label21";
            // 
            // lblTakenAmount
            // 
            resources.ApplyResources(this.lblTakenAmount, "lblTakenAmount");
            this.lblTakenAmount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblTakenAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTakenAmount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTakenAmount.ForeColor = System.Drawing.Color.Black;
            this.lblTakenAmount.Name = "lblTakenAmount";
            // 
            // label19
            // 
            resources.ApplyResources(this.label19, "label19");
            this.label19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label19.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label19.ForeColor = System.Drawing.Color.Black;
            this.label19.Name = "label19";
            // 
            // lblActualValCashier
            // 
            resources.ApplyResources(this.lblActualValCashier, "lblActualValCashier");
            this.lblActualValCashier.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.lblActualValCashier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblActualValCashier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblActualValCashier.ForeColor = System.Drawing.Color.Black;
            this.lblActualValCashier.Name = "lblActualValCashier";
            // 
            // lblActualValSession
            // 
            resources.ApplyResources(this.lblActualValSession, "lblActualValSession");
            this.lblActualValSession.BackColor = System.Drawing.SystemColors.Info;
            this.lblActualValSession.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblActualValSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblActualValSession.ForeColor = System.Drawing.Color.Black;
            this.lblActualValSession.Name = "lblActualValSession";
            // 
            // label25
            // 
            resources.ApplyResources(this.label25, "label25");
            this.label25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label25.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label25.ForeColor = System.Drawing.Color.Black;
            this.label25.Name = "label25";
            // 
            // label17
            // 
            resources.ApplyResources(this.label17, "label17");
            this.label17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label17.ForeColor = System.Drawing.Color.Black;
            this.label17.Name = "label17";
            // 
            // lblPaidVisa
            // 
            resources.ApplyResources(this.lblPaidVisa, "lblPaidVisa");
            this.lblPaidVisa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblPaidVisa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPaidVisa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPaidVisa.ForeColor = System.Drawing.Color.Black;
            this.lblPaidVisa.Name = "lblPaidVisa";
            // 
            // label28
            // 
            resources.ApplyResources(this.label28, "label28");
            this.label28.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label28.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label28.ForeColor = System.Drawing.Color.Black;
            this.label28.Name = "label28";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Name = "label6";
            // 
            // lblAllRefundSales
            // 
            resources.ApplyResources(this.lblAllRefundSales, "lblAllRefundSales");
            this.lblAllRefundSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblAllRefundSales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAllRefundSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAllRefundSales.ForeColor = System.Drawing.Color.Black;
            this.lblAllRefundSales.Name = "lblAllRefundSales";
            // 
            // lblTotalRefundVisa
            // 
            resources.ApplyResources(this.lblTotalRefundVisa, "lblTotalRefundVisa");
            this.lblTotalRefundVisa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblTotalRefundVisa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalRefundVisa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTotalRefundVisa.ForeColor = System.Drawing.Color.Black;
            this.lblTotalRefundVisa.Name = "lblTotalRefundVisa";
            // 
            // lblAgelRefund
            // 
            resources.ApplyResources(this.lblAgelRefund, "lblAgelRefund");
            this.lblAgelRefund.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblAgelRefund.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAgelRefund.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAgelRefund.ForeColor = System.Drawing.Color.Black;
            this.lblAgelRefund.Name = "lblAgelRefund";
            // 
            // lblRefundSales
            // 
            resources.ApplyResources(this.lblRefundSales, "lblRefundSales");
            this.lblRefundSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblRefundSales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRefundSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblRefundSales.ForeColor = System.Drawing.Color.Black;
            this.lblRefundSales.Name = "lblRefundSales";
            // 
            // lblBoxOut
            // 
            resources.ApplyResources(this.lblBoxOut, "lblBoxOut");
            this.lblBoxOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblBoxOut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBoxOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblBoxOut.ForeColor = System.Drawing.Color.Black;
            this.lblBoxOut.Name = "lblBoxOut";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Name = "label8";
            // 
            // lblBoxIn
            // 
            resources.ApplyResources(this.lblBoxIn, "lblBoxIn");
            this.lblBoxIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblBoxIn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBoxIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblBoxIn.ForeColor = System.Drawing.Color.Black;
            this.lblBoxIn.Name = "lblBoxIn";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            // 
            // label30
            // 
            resources.ApplyResources(this.label30, "label30");
            this.label30.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label30.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label30.ForeColor = System.Drawing.Color.Black;
            this.label30.Name = "label30";
            // 
            // label24
            // 
            resources.ApplyResources(this.label24, "label24");
            this.label24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label24.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label24.ForeColor = System.Drawing.Color.Black;
            this.label24.Name = "label24";
            // 
            // label27
            // 
            resources.ApplyResources(this.label27, "label27");
            this.label27.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label27.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label27.ForeColor = System.Drawing.Color.Black;
            this.label27.Name = "label27";
            // 
            // label20
            // 
            resources.ApplyResources(this.label20, "label20");
            this.label20.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label20.ForeColor = System.Drawing.Color.Black;
            this.label20.Name = "label20";
            // 
            // label16
            // 
            resources.ApplyResources(this.label16, "label16");
            this.label16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label16.ForeColor = System.Drawing.Color.Black;
            this.label16.Name = "label16";
            // 
            // lblTotalPurchases
            // 
            resources.ApplyResources(this.lblTotalPurchases, "lblTotalPurchases");
            this.lblTotalPurchases.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblTotalPurchases.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalPurchases.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTotalPurchases.ForeColor = System.Drawing.Color.Black;
            this.lblTotalPurchases.Name = "lblTotalPurchases";
            // 
            // lblAllSales
            // 
            resources.ApplyResources(this.lblAllSales, "lblAllSales");
            this.lblAllSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblAllSales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAllSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAllSales.ForeColor = System.Drawing.Color.Black;
            this.lblAllSales.Name = "lblAllSales";
            // 
            // label15
            // 
            resources.ApplyResources(this.label15, "label15");
            this.label15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Name = "label15";
            // 
            // lblRefundPurchaes
            // 
            resources.ApplyResources(this.lblRefundPurchaes, "lblRefundPurchaes");
            this.lblRefundPurchaes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblRefundPurchaes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRefundPurchaes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblRefundPurchaes.ForeColor = System.Drawing.Color.Black;
            this.lblRefundPurchaes.Name = "lblRefundPurchaes";
            // 
            // lblTotalRefundPurchases
            // 
            resources.ApplyResources(this.lblTotalRefundPurchases, "lblTotalRefundPurchases");
            this.lblTotalRefundPurchases.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblTotalRefundPurchases.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalRefundPurchases.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTotalRefundPurchases.ForeColor = System.Drawing.Color.Black;
            this.lblTotalRefundPurchases.Name = "lblTotalRefundPurchases";
            // 
            // lblAgel
            // 
            resources.ApplyResources(this.lblAgel, "lblAgel");
            this.lblAgel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblAgel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAgel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAgel.ForeColor = System.Drawing.Color.Black;
            this.lblAgel.Name = "lblAgel";
            // 
            // lblPaidCAsh
            // 
            resources.ApplyResources(this.lblPaidCAsh, "lblPaidCAsh");
            this.lblPaidCAsh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblPaidCAsh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPaidCAsh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPaidCAsh.ForeColor = System.Drawing.Color.Black;
            this.lblPaidCAsh.Name = "lblPaidCAsh";
            // 
            // lblSessionFinal
            // 
            resources.ApplyResources(this.lblSessionFinal, "lblSessionFinal");
            this.lblSessionFinal.BackColor = System.Drawing.SystemColors.Info;
            this.lblSessionFinal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSessionFinal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblSessionFinal.ForeColor = System.Drawing.Color.Black;
            this.lblSessionFinal.Name = "lblSessionFinal";
            // 
            // lblTotalExpences
            // 
            resources.ApplyResources(this.lblTotalExpences, "lblTotalExpences");
            this.lblTotalExpences.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblTotalExpences.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalExpences.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTotalExpences.ForeColor = System.Drawing.Color.Black;
            this.lblTotalExpences.Name = "lblTotalExpences";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // lblVenorPayments
            // 
            resources.ApplyResources(this.lblVenorPayments, "lblVenorPayments");
            this.lblVenorPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblVenorPayments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblVenorPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblVenorPayments.ForeColor = System.Drawing.Color.Black;
            this.lblVenorPayments.Name = "lblVenorPayments";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Name = "label9";
            // 
            // lblClientPayments
            // 
            resources.ApplyResources(this.lblClientPayments, "lblClientPayments");
            this.lblClientPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblClientPayments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblClientPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblClientPayments.ForeColor = System.Drawing.Color.Black;
            this.lblClientPayments.Name = "lblClientPayments";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Name = "label7";
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Name = "label13";
            // 
            // label32
            // 
            resources.ApplyResources(this.label32, "label32");
            this.label32.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label32.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label32.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label32.ForeColor = System.Drawing.Color.Black;
            this.label32.Name = "label32";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Name = "label11";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Name = "label10";
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column1.DataPropertyName = "Row#";
            this.Column1.FillWeight = 243.6548F;
            resources.ApplyResources(this.Column1, "Column1");
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column3.DataPropertyName = "Date";
            this.Column3.FillWeight = 79.47788F;
            resources.ApplyResources(this.Column3, "Column3");
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column2.DataPropertyName = "Serial";
            this.Column2.FillWeight = 79.47788F;
            resources.ApplyResources(this.Column2, "Column2");
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column4.DataPropertyName = "Discription";
            this.Column4.FillWeight = 79.47788F;
            resources.ApplyResources(this.Column4, "Column4");
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column5.DataPropertyName = "Side";
            this.Column5.FillWeight = 79.47788F;
            resources.ApplyResources(this.Column5, "Column5");
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // Column6
            // 
            this.Column6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column6.DataPropertyName = "Final";
            this.Column6.FillWeight = 79.47788F;
            resources.ApplyResources(this.Column6, "Column6");
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            // 
            // Column7
            // 
            this.Column7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column7.DataPropertyName = "Creditor";
            this.Column7.FillWeight = 79.47788F;
            resources.ApplyResources(this.Column7, "Column7");
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            // 
            // Column8
            // 
            this.Column8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column8.DataPropertyName = "Depitor";
            this.Column8.FillWeight = 79.47788F;
            resources.ApplyResources(this.Column8, "Column8");
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            // 
            // dgvtBalance
            // 
            this.dgvtBalance.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvtBalance.DataPropertyName = "Balance";
            resources.ApplyResources(this.dgvtBalance, "dgvtBalance");
            this.dgvtBalance.Name = "dgvtBalance";
            this.dgvtBalance.ReadOnly = true;
            // 
            // visa
            // 
            this.visa.DataPropertyName = "IsVisa";
            resources.ApplyResources(this.visa, "visa");
            this.visa.Name = "visa";
            this.visa.ReadOnly = true;
            // 
            // visaAndCash
            // 
            this.visaAndCash.DataPropertyName = "IsVisaAndCash";
            resources.ApplyResources(this.visaAndCash, "visaAndCash");
            this.visaAndCash.Name = "visaAndCash";
            this.visaAndCash.ReadOnly = true;
            // 
            // banktransfer
            // 
            this.banktransfer.DataPropertyName = "IsBankTransfer";
            resources.ApplyResources(this.banktransfer, "banktransfer");
            this.banktransfer.Name = "banktransfer";
            this.banktransfer.ReadOnly = true;
            // 
            // frmSessionDetails
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel4);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.Color.Wheat;
            this.Name = "frmSessionDetails";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmSessionDetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        internal DataGridView dgDetails;
        private Panel panel2;
        private PictureBox pictureBox2;
        private Label lblState;
        private Panel panel1;
        private Panel panel4;
        private Button btnMoneySafesReport;
        internal Label lblPurchases;
        internal Label lblTotalPurchasesVISA;
        internal Label label34;
        internal Label label23;
        internal Label lblPaidBank;
        internal Label label22;
        internal Label lblDiscountBills;
        internal Label label21;
        internal Label lblTakenAmount;
        internal Label label19;
        internal Label lblActualValCashier;
        internal Label lblActualValSession;
        internal Label label25;
        internal Label label17;
        internal Label lblPaidVisa;
        internal Label label28;
        internal Label label6;
        internal Label lblAllRefundSales;
        internal Label lblTotalRefundVisa;
        internal Label lblAgelRefund;
        internal Label lblRefundSales;
        internal Label lblBoxOut;
        internal Label label8;
        internal Label lblBoxIn;
        internal Label label5;
        internal Label label30;
        internal Label label24;
        internal Label label27;
        internal Label label20;
        internal Label label16;
        internal Label lblTotalPurchases;
        internal Label lblAllSales;
        internal Label label15;
        internal Label lblRefundPurchaes;
        internal Label lblTotalRefundPurchases;
        internal Label lblAgel;
        internal Label lblPaidCAsh;
        internal Label lblSessionFinal;
        internal Label lblTotalExpences;
        internal Label label2;
        internal Label lblVenorPayments;
        internal Label label9;
        internal Label lblClientPayments;
        internal Label label7;
        internal Label label13;
        internal Label label32;
        internal Label label11;
        internal Label label10;
        private Button btnPrintSessionDetails;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn dgvtBalance;
        private DataGridViewTextBoxColumn visa;
        private DataGridViewTextBoxColumn visaAndCash;
        private DataGridViewTextBoxColumn banktransfer;
    }
}