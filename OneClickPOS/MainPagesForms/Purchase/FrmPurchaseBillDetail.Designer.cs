using System.Windows.Forms;

namespace OneClickPOS.Purchase
{
    partial class FrmPurchaseBillDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPurchaseBillDetail));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblState = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblFinal = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.lblTotalAfterVat = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.lblDisValue = new System.Windows.Forms.Label();
            this.lblTotalAfterDiscount = new System.Windows.Forms.Label();
            this.lblPaid = new System.Windows.Forms.Label();
            this.lblRest = new System.Windows.Forms.Label();
            this.lblVatValue = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.lblVatPercent = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.lblDeliveryService = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.lblBillTotal = new System.Windows.Forms.Label();
            this.lblDisPercent = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label10 = new System.Windows.Forms.Label();
            this.lblVendorNo = new System.Windows.Forms.Label();
            this.lblBillTime = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblVendorName = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblVendorPhone = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.lblBillNo = new System.Windows.Forms.Label();
            this.lblStoreName = new System.Windows.Forms.Label();
            this.lblBillDate = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.lblCasher = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.lblRowCount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbFaceBook = new System.Windows.Forms.LinkLabel();
            this.lbTwitter = new System.Windows.Forms.LinkLabel();
            this.lbInstagram = new System.Windows.Forms.LinkLabel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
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
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.lblState);
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Name = "panel1";
            // 
            // pictureBox2
            // 
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.BackgroundImage = global::OneClickPOS.Properties.Resources.loooooogo;
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.label25);
            this.panel2.Controls.Add(this.lblTotalAfterVat);
            this.panel2.Controls.Add(this.label16);
            this.panel2.Controls.Add(this.lblDisValue);
            this.panel2.Controls.Add(this.lblTotalAfterDiscount);
            this.panel2.Controls.Add(this.lblPaid);
            this.panel2.Controls.Add(this.lblRest);
            this.panel2.Controls.Add(this.lblVatValue);
            this.panel2.Controls.Add(this.label23);
            this.panel2.Controls.Add(this.label28);
            this.panel2.Controls.Add(this.label24);
            this.panel2.Controls.Add(this.lblVatPercent);
            this.panel2.Controls.Add(this.label26);
            this.panel2.Controls.Add(this.lblDeliveryService);
            this.panel2.Controls.Add(this.label21);
            this.panel2.Controls.Add(this.lblBillTotal);
            this.panel2.Controls.Add(this.lblDisPercent);
            this.panel2.Controls.Add(this.label22);
            this.panel2.Controls.Add(this.label17);
            this.panel2.Controls.Add(this.label20);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.label18);
            this.panel2.Controls.Add(this.label27);
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.lblVendorNo);
            this.panel2.Controls.Add(this.lblBillTime);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.lblVendorName);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.lblVendorPhone);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.lblBillNo);
            this.panel2.Controls.Add(this.lblStoreName);
            this.panel2.Controls.Add(this.lblBillDate);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.lblCasher);
            this.panel2.Controls.Add(this.lblNotes);
            this.panel2.Name = "panel2";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label15
            // 
            resources.ApplyResources(this.label15, "label15");
            this.label15.Name = "label15";
            // 
            // panel5
            // 
            resources.ApplyResources(this.panel5, "panel5");
            this.panel5.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel5.Controls.Add(this.label2);
            this.panel5.Controls.Add(this.label12);
            this.panel5.Controls.Add(this.lblFinal);
            this.panel5.Name = "panel5";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Name = "label12";
            // 
            // lblFinal
            // 
            resources.ApplyResources(this.lblFinal, "lblFinal");
            this.lblFinal.BackColor = System.Drawing.Color.Transparent;
            this.lblFinal.ForeColor = System.Drawing.Color.Black;
            this.lblFinal.Name = "lblFinal";
            // 
            // label25
            // 
            resources.ApplyResources(this.label25, "label25");
            this.label25.Name = "label25";
            // 
            // lblTotalAfterVat
            // 
            resources.ApplyResources(this.lblTotalAfterVat, "lblTotalAfterVat");
            this.lblTotalAfterVat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalAfterVat.Name = "lblTotalAfterVat";
            // 
            // label16
            // 
            resources.ApplyResources(this.label16, "label16");
            this.label16.Name = "label16";
            // 
            // lblDisValue
            // 
            resources.ApplyResources(this.lblDisValue, "lblDisValue");
            this.lblDisValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDisValue.Name = "lblDisValue";
            // 
            // lblTotalAfterDiscount
            // 
            resources.ApplyResources(this.lblTotalAfterDiscount, "lblTotalAfterDiscount");
            this.lblTotalAfterDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalAfterDiscount.Name = "lblTotalAfterDiscount";
            // 
            // lblPaid
            // 
            resources.ApplyResources(this.lblPaid, "lblPaid");
            this.lblPaid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPaid.Name = "lblPaid";
            // 
            // lblRest
            // 
            resources.ApplyResources(this.lblRest, "lblRest");
            this.lblRest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRest.Name = "lblRest";
            // 
            // lblVatValue
            // 
            resources.ApplyResources(this.lblVatValue, "lblVatValue");
            this.lblVatValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblVatValue.Name = "lblVatValue";
            // 
            // label23
            // 
            resources.ApplyResources(this.label23, "label23");
            this.label23.Name = "label23";
            // 
            // label28
            // 
            resources.ApplyResources(this.label28, "label28");
            this.label28.Name = "label28";
            // 
            // label24
            // 
            resources.ApplyResources(this.label24, "label24");
            this.label24.Name = "label24";
            // 
            // lblVatPercent
            // 
            resources.ApplyResources(this.lblVatPercent, "lblVatPercent");
            this.lblVatPercent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblVatPercent.Name = "lblVatPercent";
            // 
            // label26
            // 
            resources.ApplyResources(this.label26, "label26");
            this.label26.Name = "label26";
            // 
            // lblDeliveryService
            // 
            resources.ApplyResources(this.lblDeliveryService, "lblDeliveryService");
            this.lblDeliveryService.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDeliveryService.Name = "lblDeliveryService";
            // 
            // label21
            // 
            resources.ApplyResources(this.label21, "label21");
            this.label21.Name = "label21";
            // 
            // lblBillTotal
            // 
            resources.ApplyResources(this.lblBillTotal, "lblBillTotal");
            this.lblBillTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBillTotal.Name = "lblBillTotal";
            // 
            // lblDisPercent
            // 
            resources.ApplyResources(this.lblDisPercent, "lblDisPercent");
            this.lblDisPercent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDisPercent.Name = "lblDisPercent";
            // 
            // label22
            // 
            resources.ApplyResources(this.label22, "label22");
            this.label22.Name = "label22";
            // 
            // label17
            // 
            resources.ApplyResources(this.label17, "label17");
            this.label17.Name = "label17";
            // 
            // label20
            // 
            resources.ApplyResources(this.label20, "label20");
            this.label20.Name = "label20";
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel3.Controls.Add(this.label5);
            this.panel3.Name = "panel3";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            // 
            // label18
            // 
            resources.ApplyResources(this.label18, "label18");
            this.label18.Name = "label18";
            // 
            // label27
            // 
            resources.ApplyResources(this.label27, "label27");
            this.label27.Name = "label27";
            // 
            // dataGridView1
            // 
            resources.ApplyResources(this.dataGridView1, "dataGridView1");
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id});
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridView1.RowTemplate.Height = 30;
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            resources.ApplyResources(this.Id, "Id");
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // lblVendorNo
            // 
            resources.ApplyResources(this.lblVendorNo, "lblVendorNo");
            this.lblVendorNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblVendorNo.Name = "lblVendorNo";
            // 
            // lblBillTime
            // 
            resources.ApplyResources(this.lblBillTime, "lblBillTime");
            this.lblBillTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBillTime.Name = "lblBillTime";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // lblVendorName
            // 
            resources.ApplyResources(this.lblVendorName, "lblVendorName");
            this.lblVendorName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblVendorName.Name = "lblVendorName";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            // 
            // lblVendorPhone
            // 
            resources.ApplyResources(this.lblVendorPhone, "lblVendorPhone");
            this.lblVendorPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblVendorPhone.Name = "lblVendorPhone";
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.Name = "label13";
            // 
            // lblBillNo
            // 
            resources.ApplyResources(this.lblBillNo, "lblBillNo");
            this.lblBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBillNo.Name = "lblBillNo";
            // 
            // lblStoreName
            // 
            resources.ApplyResources(this.lblStoreName, "lblStoreName");
            this.lblStoreName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStoreName.Name = "lblStoreName";
            // 
            // lblBillDate
            // 
            resources.ApplyResources(this.lblBillDate, "lblBillDate");
            this.lblBillDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBillDate.Name = "lblBillDate";
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.Name = "label14";
            // 
            // lblCasher
            // 
            resources.ApplyResources(this.lblCasher, "lblCasher");
            this.lblCasher.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCasher.Name = "lblCasher";
            // 
            // lblNotes
            // 
            resources.ApplyResources(this.lblNotes, "lblNotes");
            this.lblNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNotes.Name = "lblNotes";
            // 
            // lblRowCount
            // 
            resources.ApplyResources(this.lblRowCount, "lblRowCount");
            this.lblRowCount.ForeColor = System.Drawing.Color.Black;
            this.lblRowCount.Name = "lblRowCount";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // lbFaceBook
            // 
            resources.ApplyResources(this.lbFaceBook, "lbFaceBook");
            this.lbFaceBook.Image = global::OneClickPOS.Properties.Resources.facebook;
            this.lbFaceBook.Name = "lbFaceBook";
            // 
            // lbTwitter
            // 
            resources.ApplyResources(this.lbTwitter, "lbTwitter");
            this.lbTwitter.Image = global::OneClickPOS.Properties.Resources.twitter;
            this.lbTwitter.Name = "lbTwitter";
            // 
            // lbInstagram
            // 
            resources.ApplyResources(this.lbInstagram, "lbInstagram");
            this.lbInstagram.Image = global::OneClickPOS.Properties.Resources.instagram;
            this.lbInstagram.Name = "lbInstagram";
            // 
            // FrmPurchaseBillDetail
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lbFaceBook);
            this.Controls.Add(this.lbTwitter);
            this.Controls.Add(this.lbInstagram);
            this.Controls.Add(this.lblRowCount);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmPurchaseBillDetail";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmPurchaseBillDetail_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Label lblState;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Id;
        private Panel panel3;
        private Label label26;
        private Label label20;
        private Label label21;
        private Label lblDeliveryService;
        private Label lblDisPercent;
        private Label lblVatPercent;
        private Label lblVatValue;
        private Label label23;
        private Label label24;
        private Label label22;
        private Label lblRest;
        private Label lblPaid;
        private Label lblFinal;
        private Label lblBillTotal;
        private Label label11;
        private Label label13;
        private Label label14;
        private Label lblVendorName;
        private Label lblVendorPhone;
        private Label lblStoreName;
        private Label label16;
        private Label label17;
        private Label label18;
        private Label label10;
        private Label lblBillTime;
        private Label lblBillNo;
        private Label lblBillDate;
        private Label lblCasher;
        private Label label27;
        private Label lblTotalAfterVat;
        private Label label28;
        private Label lblTotalAfterDiscount;
        private Label label3;
        private Label lblVendorNo;
        private Label label25;
        private Label lblDisValue;
        private Panel panel5;
        private Label label12;
        private Label label5;
        private Label label2;
        private Label lblRowCount;
        private Label label1;
        private LinkLabel lbFaceBook;
        private LinkLabel lbTwitter;
        private LinkLabel lbInstagram;
        private Label label15;
        private Label lblNotes;
        private Label label4;
    }
}