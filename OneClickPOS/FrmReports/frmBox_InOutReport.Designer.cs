namespace OneClickPOS.FrmReports
{
    partial class frmBox_InOutReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBox_InOutReport));
            this.chToDate = new System.Windows.Forms.CheckBox();
            this.chFromDate = new System.Windows.Forms.CheckBox();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.chTo = new System.Windows.Forms.CheckBox();
            this.chfrom = new System.Windows.Forms.CheckBox();
            this.numericUpDownto = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownfrom = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbLang = new System.Windows.Forms.ComboBox();
            this.btnPrint = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownfrom)).BeginInit();
            this.SuspendLayout();
            // 
            // chToDate
            // 
            this.chToDate.AutoSize = true;
            this.chToDate.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.chToDate.Location = new System.Drawing.Point(17, 181);
            this.chToDate.Margin = new System.Windows.Forms.Padding(4);
            this.chToDate.Name = "chToDate";
            this.chToDate.Size = new System.Drawing.Size(77, 23);
            this.chToDate.TabIndex = 51;
            this.chToDate.Text = "الي تاريخ";
            this.chToDate.UseVisualStyleBackColor = true;
            // 
            // chFromDate
            // 
            this.chFromDate.AutoSize = true;
            this.chFromDate.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.chFromDate.Location = new System.Drawing.Point(17, 145);
            this.chFromDate.Margin = new System.Windows.Forms.Padding(4);
            this.chFromDate.Name = "chFromDate";
            this.chFromDate.Size = new System.Drawing.Size(79, 23);
            this.chFromDate.TabIndex = 49;
            this.chFromDate.Text = "من تاريخ";
            this.chFromDate.UseVisualStyleBackColor = true;
            // 
            // dateTimePickerTo
            // 
            this.dateTimePickerTo.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.dateTimePickerTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerTo.Location = new System.Drawing.Point(115, 180);
            this.dateTimePickerTo.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            this.dateTimePickerTo.Size = new System.Drawing.Size(158, 27);
            this.dateTimePickerTo.TabIndex = 47;
            // 
            // dateTimePickerFrom
            // 
            this.dateTimePickerFrom.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.dateTimePickerFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerFrom.Location = new System.Drawing.Point(115, 147);
            this.dateTimePickerFrom.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
            this.dateTimePickerFrom.Size = new System.Drawing.Size(158, 27);
            this.dateTimePickerFrom.TabIndex = 46;
            // 
            // chTo
            // 
            this.chTo.AutoSize = true;
            this.chTo.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.chTo.Location = new System.Drawing.Point(17, 111);
            this.chTo.Margin = new System.Windows.Forms.Padding(4);
            this.chTo.Name = "chTo";
            this.chTo.Size = new System.Drawing.Size(70, 23);
            this.chTo.TabIndex = 44;
            this.chTo.Text = "الي رقم ";
            this.chTo.UseVisualStyleBackColor = true;
            // 
            // chfrom
            // 
            this.chfrom.AutoSize = true;
            this.chfrom.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.chfrom.Location = new System.Drawing.Point(17, 75);
            this.chfrom.Margin = new System.Windows.Forms.Padding(4);
            this.chfrom.Name = "chfrom";
            this.chfrom.Size = new System.Drawing.Size(68, 23);
            this.chfrom.TabIndex = 45;
            this.chfrom.Text = "من رقم";
            this.chfrom.UseVisualStyleBackColor = true;
            // 
            // numericUpDownto
            // 
            this.numericUpDownto.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.numericUpDownto.Location = new System.Drawing.Point(115, 108);
            this.numericUpDownto.Margin = new System.Windows.Forms.Padding(4);
            this.numericUpDownto.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDownto.Name = "numericUpDownto";
            this.numericUpDownto.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.numericUpDownto.Size = new System.Drawing.Size(120, 27);
            this.numericUpDownto.TabIndex = 42;
            this.numericUpDownto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numericUpDownto.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // numericUpDownfrom
            // 
            this.numericUpDownfrom.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.numericUpDownfrom.Location = new System.Drawing.Point(115, 75);
            this.numericUpDownfrom.Margin = new System.Windows.Forms.Padding(4);
            this.numericUpDownfrom.Name = "numericUpDownfrom";
            this.numericUpDownfrom.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.numericUpDownfrom.Size = new System.Drawing.Size(120, 27);
            this.numericUpDownfrom.TabIndex = 43;
            this.numericUpDownfrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numericUpDownfrom.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(18, 36);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 19);
            this.label1.TabIndex = 39;
            this.label1.Text = "لغة التقرير";
            // 
            // cmbLang
            // 
            this.cmbLang.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.cmbLang.FormattingEnabled = true;
            this.cmbLang.Items.AddRange(new object[] {
            "عربي",
            "انجليزي"});
            this.cmbLang.Location = new System.Drawing.Point(115, 28);
            this.cmbLang.Margin = new System.Windows.Forms.Padding(4);
            this.cmbLang.Name = "cmbLang";
            this.cmbLang.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbLang.Size = new System.Drawing.Size(138, 27);
            this.cmbLang.TabIndex = 38;
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPrint.Location = new System.Drawing.Point(118, 225);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(117, 47);
            this.btnPrint.TabIndex = 52;
            this.btnPrint.Text = "طباعه     ";
            this.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // frmBox_InOutReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(347, 285);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.chToDate);
            this.Controls.Add(this.chFromDate);
            this.Controls.Add(this.dateTimePickerTo);
            this.Controls.Add(this.dateTimePickerFrom);
            this.Controls.Add(this.chTo);
            this.Controls.Add(this.chfrom);
            this.Controls.Add(this.numericUpDownto);
            this.Controls.Add(this.numericUpDownfrom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbLang);
            this.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmBox_InOutReport";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تقرير سحب وايداع للخزينه";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownfrom)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chToDate;
        private System.Windows.Forms.CheckBox chFromDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.CheckBox chTo;
        private System.Windows.Forms.CheckBox chfrom;
        private System.Windows.Forms.NumericUpDown numericUpDownto;
        private System.Windows.Forms.NumericUpDown numericUpDownfrom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbLang;
        private System.Windows.Forms.Button btnPrint;
    }
}