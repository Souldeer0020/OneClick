namespace OneClickPOS.FrmReports
{
    partial class frmReservationsReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReservationsReport));
            this.chNameClient = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.chToDate = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.chFromDate = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbLang = new System.Windows.Forms.ComboBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.chTo = new System.Windows.Forms.CheckBox();
            this.chfrom = new System.Windows.Forms.CheckBox();
            this.numericUpDownto = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownfrom = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownfrom)).BeginInit();
            this.SuspendLayout();
            // 
            // chNameClient
            // 
            this.chNameClient.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.chNameClient.AutoSize = true;
            this.chNameClient.Location = new System.Drawing.Point(450, 276);
            this.chNameClient.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.chNameClient.Name = "chNameClient";
            this.chNameClient.Size = new System.Drawing.Size(15, 14);
            this.chNameClient.TabIndex = 112;
            this.chNameClient.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(372, 274);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 19);
            this.label6.TabIndex = 111;
            this.label6.Text = "اسم العميل";
            // 
            // chToDate
            // 
            this.chToDate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.chToDate.AutoSize = true;
            this.chToDate.Location = new System.Drawing.Point(450, 229);
            this.chToDate.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.chToDate.Name = "chToDate";
            this.chToDate.Size = new System.Drawing.Size(15, 14);
            this.chToDate.TabIndex = 108;
            this.chToDate.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(379, 226);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 19);
            this.label5.TabIndex = 107;
            this.label5.Text = "الي تاريخ";
            // 
            // chFromDate
            // 
            this.chFromDate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.chFromDate.AutoSize = true;
            this.chFromDate.Location = new System.Drawing.Point(450, 178);
            this.chFromDate.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.chFromDate.Name = "chFromDate";
            this.chFromDate.Size = new System.Drawing.Size(15, 14);
            this.chFromDate.TabIndex = 106;
            this.chFromDate.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(374, 175);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 19);
            this.label4.TabIndex = 105;
            this.label4.Text = "من تاريخ";
            // 
            // dateTimePickerTo
            // 
            this.dateTimePickerTo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dateTimePickerTo.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerTo.Location = new System.Drawing.Point(38, 224);
            this.dateTimePickerTo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            this.dateTimePickerTo.Size = new System.Drawing.Size(298, 25);
            this.dateTimePickerTo.TabIndex = 104;
            // 
            // dateTimePickerFrom
            // 
            this.dateTimePickerFrom.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dateTimePickerFrom.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePickerFrom.Location = new System.Drawing.Point(38, 175);
            this.dateTimePickerFrom.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
            this.dateTimePickerFrom.Size = new System.Drawing.Size(298, 25);
            this.dateTimePickerFrom.TabIndex = 103;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(377, 37);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 19);
            this.label1.TabIndex = 96;
            this.label1.Text = "لغة التقرير";
            // 
            // cmbLang
            // 
            this.cmbLang.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmbLang.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbLang.FormattingEnabled = true;
            this.cmbLang.Items.AddRange(new object[] {
            "عربي",
            "انجليزي"});
            this.cmbLang.Location = new System.Drawing.Point(38, 31);
            this.cmbLang.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbLang.Name = "cmbLang";
            this.cmbLang.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbLang.Size = new System.Drawing.Size(298, 27);
            this.cmbLang.TabIndex = 95;
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnPrint.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Location = new System.Drawing.Point(67, 320);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(280, 42);
            this.btnPrint.TabIndex = 94;
            this.btnPrint.Text = "طباعه";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // cmbClient
            // 
            this.cmbClient.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmbClient.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Location = new System.Drawing.Point(37, 271);
            this.cmbClient.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.Size = new System.Drawing.Size(300, 25);
            this.cmbClient.TabIndex = 115;
            // 
            // chTo
            // 
            this.chTo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.chTo.AutoSize = true;
            this.chTo.Location = new System.Drawing.Point(450, 134);
            this.chTo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.chTo.Name = "chTo";
            this.chTo.Size = new System.Drawing.Size(15, 14);
            this.chTo.TabIndex = 149;
            this.chTo.UseVisualStyleBackColor = true;
            // 
            // chfrom
            // 
            this.chfrom.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.chfrom.AutoSize = true;
            this.chfrom.Location = new System.Drawing.Point(450, 84);
            this.chfrom.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.chfrom.Name = "chfrom";
            this.chfrom.Size = new System.Drawing.Size(15, 14);
            this.chfrom.TabIndex = 150;
            this.chfrom.UseVisualStyleBackColor = true;
            // 
            // numericUpDownto
            // 
            this.numericUpDownto.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.numericUpDownto.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDownto.Location = new System.Drawing.Point(37, 126);
            this.numericUpDownto.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.numericUpDownto.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDownto.Name = "numericUpDownto";
            this.numericUpDownto.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.numericUpDownto.Size = new System.Drawing.Size(300, 26);
            this.numericUpDownto.TabIndex = 147;
            this.numericUpDownto.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // numericUpDownfrom
            // 
            this.numericUpDownfrom.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.numericUpDownfrom.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDownfrom.Location = new System.Drawing.Point(37, 79);
            this.numericUpDownfrom.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.numericUpDownfrom.Name = "numericUpDownfrom";
            this.numericUpDownfrom.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.numericUpDownfrom.Size = new System.Drawing.Size(300, 26);
            this.numericUpDownfrom.TabIndex = 148;
            this.numericUpDownfrom.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(375, 131);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 19);
            this.label3.TabIndex = 146;
            this.label3.Text = "الي رقم ";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(377, 82);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 19);
            this.label2.TabIndex = 145;
            this.label2.Text = "من رقم";
            // 
            // frmReservationsReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 387);
            this.Controls.Add(this.chTo);
            this.Controls.Add(this.chfrom);
            this.Controls.Add(this.numericUpDownto);
            this.Controls.Add(this.numericUpDownfrom);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbClient);
            this.Controls.Add(this.chNameClient);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.chToDate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.chFromDate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dateTimePickerTo);
            this.Controls.Add(this.dateTimePickerFrom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbLang);
            this.Controls.Add(this.btnPrint);
            this.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmReservationsReport";
            this.Text = "تقرير حجز عام";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownfrom)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.CheckBox chNameClient;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox chToDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chFromDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbLang;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.CheckBox chTo;
        private System.Windows.Forms.CheckBox chfrom;
        private System.Windows.Forms.NumericUpDown numericUpDownto;
        private System.Windows.Forms.NumericUpDown numericUpDownfrom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}