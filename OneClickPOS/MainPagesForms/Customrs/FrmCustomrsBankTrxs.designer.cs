using System.Windows.Forms;

namespace One_Click.Customrs
{
    partial class FrmCustomrsBankTrxs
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCustomrsBankTrxs));
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnCollected = new System.Windows.Forms.Button();
            this.lblState = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.panel7 = new System.Windows.Forms.Panel();
            this.txtPAid = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtRest = new System.Windows.Forms.TextBox();
            this.txtPaidBefore = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.CBDateTo = new System.Windows.Forms.CheckBox();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.CBDateFrom = new System.Windows.Forms.CheckBox();
            this.numNoTo = new System.Windows.Forms.NumericUpDown();
            this.numNoFrom = new System.Windows.Forms.NumericUpDown();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnCustomSearch = new System.Windows.Forms.Button();
            this.CBNoTo = new System.Windows.Forms.CheckBox();
            this.CBNoFrom = new System.Windows.Forms.CheckBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblRowCount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnCollectPartOfMoney = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lbFaceBook = new System.Windows.Forms.LinkLabel();
            this.lbTwitter = new System.Windows.Forms.LinkLabel();
            this.lbInstagram = new System.Windows.Forms.LinkLabel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoFrom)).BeginInit();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Cairo", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(9, 7);
            this.textBox1.Margin = new System.Windows.Forms.Padding(2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(195, 34);
            this.textBox1.TabIndex = 19;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
            // 
            // btnCollected
            // 
            this.btnCollected.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCollected.BackColor = System.Drawing.Color.Transparent;
            this.btnCollected.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnCollected.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnCollected.FlatAppearance.BorderSize = 0;
            this.btnCollected.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCollected.ForeColor = System.Drawing.Color.Black;
            this.btnCollected.Image = global::One_Click.Properties.Resources._006_contract21;
            this.btnCollected.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCollected.Location = new System.Drawing.Point(687, 1);
            this.btnCollected.Margin = new System.Windows.Forms.Padding(2);
            this.btnCollected.Name = "btnCollected";
            this.btnCollected.Size = new System.Drawing.Size(202, 46);
            this.btnCollected.TabIndex = 17;
            this.btnCollected.Text = "تم التحصيل";
            this.btnCollected.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCollected.UseVisualStyleBackColor = false;
            this.btnCollected.Click += new System.EventHandler(this.btnCollected_Click);
            // 
            // lblState
            // 
            this.lblState.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblState.AutoSize = true;
            this.lblState.Font = new System.Drawing.Font("Arabic Typesetting", 31.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblState.ForeColor = System.Drawing.Color.White;
            this.lblState.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblState.Location = new System.Drawing.Point(378, 0);
            this.lblState.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(287, 50);
            this.lblState.TabIndex = 56;
            this.lblState.Text = "التحويلات البنكية للزبائن ";
            this.lblState.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.lblState);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 51);
            this.panel1.TabIndex = 59;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::One_Click.Properties.Resources.loooooogo110;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(44, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(66, 52);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 61;
            this.pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.panel6);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(39, 50);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(969, 637);
            this.panel2.TabIndex = 60;
            // 
            // panel5
            // 
            this.panel5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel5.BackColor = System.Drawing.Color.Teal;
            this.panel5.Controls.Add(this.button3);
            this.panel5.Controls.Add(this.panel7);
            this.panel5.Location = new System.Drawing.Point(187, 227);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(540, 290);
            this.panel5.TabIndex = 27;
            this.panel5.Visible = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Firebrick;
            this.button3.Font = new System.Drawing.Font("Cairo", 8.249999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(502, 3);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(34, 25);
            this.button3.TabIndex = 9;
            this.button3.Text = "X";
            this.button3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // panel7
            // 
            this.panel7.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel7.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel7.Controls.Add(this.txtPAid);
            this.panel7.Controls.Add(this.label4);
            this.panel7.Controls.Add(this.btnSave);
            this.panel7.Controls.Add(this.txtRest);
            this.panel7.Controls.Add(this.txtPaidBefore);
            this.panel7.Controls.Add(this.txtTotal);
            this.panel7.Controls.Add(this.label3);
            this.panel7.Controls.Add(this.label2);
            this.panel7.Controls.Add(this.label5);
            this.panel7.Location = new System.Drawing.Point(0, 35);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(540, 255);
            this.panel7.TabIndex = 8;
            // 
            // txtPAid
            // 
            this.txtPAid.Font = new System.Drawing.Font("Cairo", 10.25F, System.Drawing.FontStyle.Bold);
            this.txtPAid.Location = new System.Drawing.Point(36, 116);
            this.txtPAid.Name = "txtPAid";
            this.txtPAid.Size = new System.Drawing.Size(245, 33);
            this.txtPAid.TabIndex = 8;
            this.txtPAid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPAid.TextChanged += new System.EventHandler(this.txtPaid_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cairo", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(303, 116);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(171, 29);
            this.label4.TabIndex = 7;
            this.label4.Text = "المبلغ المطلوب تحصيله";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Cairo", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(163, 204);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(165, 39);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "حفظ";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtRest
            // 
            this.txtRest.Enabled = false;
            this.txtRest.Font = new System.Drawing.Font("Cairo", 10.25F, System.Drawing.FontStyle.Bold);
            this.txtRest.Location = new System.Drawing.Point(35, 164);
            this.txtRest.Name = "txtRest";
            this.txtRest.Size = new System.Drawing.Size(245, 33);
            this.txtRest.TabIndex = 5;
            this.txtRest.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtPaidBefore
            // 
            this.txtPaidBefore.Enabled = false;
            this.txtPaidBefore.Font = new System.Drawing.Font("Cairo", 10.25F, System.Drawing.FontStyle.Bold);
            this.txtPaidBefore.Location = new System.Drawing.Point(35, 70);
            this.txtPaidBefore.Name = "txtPaidBefore";
            this.txtPaidBefore.Size = new System.Drawing.Size(245, 33);
            this.txtPaidBefore.TabIndex = 4;
            this.txtPaidBefore.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtTotal
            // 
            this.txtTotal.Enabled = false;
            this.txtTotal.Font = new System.Drawing.Font("Cairo", 10.25F, System.Drawing.FontStyle.Bold);
            this.txtTotal.Location = new System.Drawing.Point(36, 20);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(245, 33);
            this.txtTotal.TabIndex = 3;
            this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cairo", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(303, 164);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "المبلغ المتبقي ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cairo", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(303, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(162, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "المبلغ المحصل مسبقا";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cairo", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(303, 20);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 29);
            this.label5.TabIndex = 0;
            this.label5.Text = "القيمة الاجمالية";
            // 
            // panel6
            // 
            this.panel6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel6.Controls.Add(this.dtpTo);
            this.panel6.Controls.Add(this.CBDateTo);
            this.panel6.Controls.Add(this.dtpFrom);
            this.panel6.Controls.Add(this.CBDateFrom);
            this.panel6.Controls.Add(this.numNoTo);
            this.panel6.Controls.Add(this.numNoFrom);
            this.panel6.Controls.Add(this.btnPrint);
            this.panel6.Controls.Add(this.btnCustomSearch);
            this.panel6.Controls.Add(this.CBNoTo);
            this.panel6.Controls.Add(this.CBNoFrom);
            this.panel6.Location = new System.Drawing.Point(17, 59);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(933, 81);
            this.panel6.TabIndex = 26;
            // 
            // dtpTo
            // 
            this.dtpTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpTo.Font = new System.Drawing.Font("Cairo", 8.249999F, System.Drawing.FontStyle.Bold);
            this.dtpTo.Location = new System.Drawing.Point(366, 43);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(174, 28);
            this.dtpTo.TabIndex = 34;
            // 
            // CBDateTo
            // 
            this.CBDateTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CBDateTo.AutoSize = true;
            this.CBDateTo.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBDateTo.Location = new System.Drawing.Point(545, 43);
            this.CBDateTo.Name = "CBDateTo";
            this.CBDateTo.Size = new System.Drawing.Size(47, 28);
            this.CBDateTo.TabIndex = 33;
            this.CBDateTo.Text = "إلي";
            this.CBDateTo.UseVisualStyleBackColor = true;
            // 
            // dtpFrom
            // 
            this.dtpFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFrom.Font = new System.Drawing.Font("Cairo", 8.249999F, System.Drawing.FontStyle.Bold);
            this.dtpFrom.Location = new System.Drawing.Point(625, 43);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(174, 28);
            this.dtpFrom.TabIndex = 32;
            // 
            // CBDateFrom
            // 
            this.CBDateFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CBDateFrom.AutoSize = true;
            this.CBDateFrom.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBDateFrom.Location = new System.Drawing.Point(809, 43);
            this.CBDateFrom.Name = "CBDateFrom";
            this.CBDateFrom.Size = new System.Drawing.Size(88, 28);
            this.CBDateFrom.TabIndex = 31;
            this.CBDateFrom.Text = "التاريخ من";
            this.CBDateFrom.UseVisualStyleBackColor = true;
            // 
            // numNoTo
            // 
            this.numNoTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numNoTo.Font = new System.Drawing.Font("Cairo", 8.249999F, System.Drawing.FontStyle.Bold);
            this.numNoTo.Location = new System.Drawing.Point(574, 6);
            this.numNoTo.Maximum = new decimal(new int[] {
            -1486618624,
            232830643,
            0,
            0});
            this.numNoTo.Name = "numNoTo";
            this.numNoTo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.numNoTo.Size = new System.Drawing.Size(74, 28);
            this.numNoTo.TabIndex = 30;
            this.numNoTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numNoTo.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            // 
            // numNoFrom
            // 
            this.numNoFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numNoFrom.Font = new System.Drawing.Font("Cairo", 8.249999F, System.Drawing.FontStyle.Bold);
            this.numNoFrom.Location = new System.Drawing.Point(735, 6);
            this.numNoFrom.Maximum = new decimal(new int[] {
            -1486618624,
            232830643,
            0,
            0});
            this.numNoFrom.Name = "numNoFrom";
            this.numNoFrom.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.numNoFrom.Size = new System.Drawing.Size(74, 28);
            this.numNoFrom.TabIndex = 29;
            this.numNoFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numNoFrom.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnPrint.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Image = global::One_Click.Properties.Resources.icons8_print_25px3;
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPrint.Location = new System.Drawing.Point(9, 42);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(192, 37);
            this.btnPrint.TabIndex = 27;
            this.btnPrint.Text = "طباعة";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnCustomSearch
            // 
            this.btnCustomSearch.BackColor = System.Drawing.Color.White;
            this.btnCustomSearch.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnCustomSearch.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustomSearch.Image = global::One_Click.Properties.Resources._1104;
            this.btnCustomSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCustomSearch.Location = new System.Drawing.Point(9, 3);
            this.btnCustomSearch.Name = "btnCustomSearch";
            this.btnCustomSearch.Size = new System.Drawing.Size(192, 39);
            this.btnCustomSearch.TabIndex = 27;
            this.btnCustomSearch.Text = "بحث بالخيارات المحددة";
            this.btnCustomSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomSearch.UseVisualStyleBackColor = false;
            this.btnCustomSearch.Click += new System.EventHandler(this.btnCustomSearch_Click);
            // 
            // CBNoTo
            // 
            this.CBNoTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CBNoTo.AutoSize = true;
            this.CBNoTo.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBNoTo.Location = new System.Drawing.Point(658, 6);
            this.CBNoTo.Name = "CBNoTo";
            this.CBNoTo.Size = new System.Drawing.Size(47, 28);
            this.CBNoTo.TabIndex = 26;
            this.CBNoTo.Text = "إلي";
            this.CBNoTo.UseVisualStyleBackColor = true;
            // 
            // CBNoFrom
            // 
            this.CBNoFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CBNoFrom.AutoSize = true;
            this.CBNoFrom.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBNoFrom.Location = new System.Drawing.Point(816, 6);
            this.CBNoFrom.Name = "CBNoFrom";
            this.CBNoFrom.Size = new System.Drawing.Size(81, 28);
            this.CBNoFrom.TabIndex = 26;
            this.CBNoFrom.Text = "الرقم من";
            this.CBNoFrom.UseVisualStyleBackColor = true;
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel4.Controls.Add(this.lblRowCount);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Location = new System.Drawing.Point(17, 588);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(933, 42);
            this.panel4.TabIndex = 22;
            // 
            // lblRowCount
            // 
            this.lblRowCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblRowCount.AutoSize = true;
            this.lblRowCount.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRowCount.ForeColor = System.Drawing.Color.Black;
            this.lblRowCount.Location = new System.Drawing.Point(74, 12);
            this.lblRowCount.Name = "lblRowCount";
            this.lblRowCount.Size = new System.Drawing.Size(17, 24);
            this.lblRowCount.TabIndex = 0;
            this.lblRowCount.Text = "0";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(182, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "عدد الصفوف";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id});
            this.dataGridView1.Location = new System.Drawing.Point(17, 152);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Size = new System.Drawing.Size(932, 433);
            this.dataGridView1.TabIndex = 21;
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Column1";
            this.Id.Name = "Id";
            this.Id.Visible = false;
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel3.Controls.Add(this.btnCollectPartOfMoney);
            this.panel3.Controls.Add(this.btnSearch);
            this.panel3.Controls.Add(this.textBox1);
            this.panel3.Controls.Add(this.btnCollected);
            this.panel3.Location = new System.Drawing.Point(17, 7);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(933, 48);
            this.panel3.TabIndex = 20;
            // 
            // btnCollectPartOfMoney
            // 
            this.btnCollectPartOfMoney.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCollectPartOfMoney.BackColor = System.Drawing.Color.Transparent;
            this.btnCollectPartOfMoney.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnCollectPartOfMoney.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnCollectPartOfMoney.FlatAppearance.BorderSize = 0;
            this.btnCollectPartOfMoney.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCollectPartOfMoney.ForeColor = System.Drawing.Color.Black;
            this.btnCollectPartOfMoney.Image = global::One_Click.Properties.Resources._031_money2;
            this.btnCollectPartOfMoney.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCollectPartOfMoney.Location = new System.Drawing.Point(443, 1);
            this.btnCollectPartOfMoney.Margin = new System.Windows.Forms.Padding(2);
            this.btnCollectPartOfMoney.Name = "btnCollectPartOfMoney";
            this.btnCollectPartOfMoney.Size = new System.Drawing.Size(202, 46);
            this.btnCollectPartOfMoney.TabIndex = 21;
            this.btnCollectPartOfMoney.Text = "تحصيل جزء من المبلغ ";
            this.btnCollectPartOfMoney.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCollectPartOfMoney.UseVisualStyleBackColor = false;
            this.btnCollectPartOfMoney.Click += new System.EventHandler(this.btnCollectPartOfMoney_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Image = global::One_Click.Properties.Resources._9383;
            this.btnSearch.Location = new System.Drawing.Point(204, 7);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(48, 34);
            this.btnSearch.TabIndex = 20;
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lbFaceBook
            // 
            this.lbFaceBook.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbFaceBook.Image = global::One_Click.Properties.Resources.icons8_facebook_40px_1;
            this.lbFaceBook.Location = new System.Drawing.Point(3, 512);
            this.lbFaceBook.Name = "lbFaceBook";
            this.lbFaceBook.Size = new System.Drawing.Size(34, 30);
            this.lbFaceBook.TabIndex = 64;
            // 
            // lbTwitter
            // 
            this.lbTwitter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbTwitter.Image = global::One_Click.Properties.Resources.icons8_twitter_squared_40px;
            this.lbTwitter.Location = new System.Drawing.Point(3, 593);
            this.lbTwitter.Name = "lbTwitter";
            this.lbTwitter.Size = new System.Drawing.Size(34, 30);
            this.lbTwitter.TabIndex = 65;
            // 
            // lbInstagram
            // 
            this.lbInstagram.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbInstagram.Image = global::One_Click.Properties.Resources.icons8_instagram_30px_3;
            this.lbInstagram.Location = new System.Drawing.Point(3, 553);
            this.lbInstagram.Name = "lbInstagram";
            this.lbInstagram.Size = new System.Drawing.Size(34, 30);
            this.lbInstagram.TabIndex = 66;
            // 
            // FrmCustomrsBankTrxs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(880, 560);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(1008, 681);
            this.Controls.Add(this.lbFaceBook);
            this.Controls.Add(this.lbTwitter);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lbInstagram);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmCustomrsBankTrxs";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "سجل التحويلات البنكية ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmBankTrxs_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNoTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNoFrom)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnCollected;
        private Label lblState;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private Panel panel3;
        private Button btnSearch;
        private LinkLabel lbFaceBook;
        private LinkLabel lbTwitter;
        private LinkLabel lbInstagram;
        private DataGridView dataGridView1;
        private Panel panel4;
        private Label lblRowCount;
        private Label label1;
        private Panel panel6;
        private NumericUpDown numNoTo;
        private NumericUpDown numNoFrom;
        private Button btnCustomSearch;
        private CheckBox CBNoTo;
        private CheckBox CBNoFrom;
        private DateTimePicker dtpTo;
        private CheckBox CBDateTo;
        private DateTimePicker dtpFrom;
        private CheckBox CBDateFrom;
        private Button btnCollectPartOfMoney;
        private Panel panel5;
        private Button button3;
        private Panel panel7;
        private TextBox txtPAid;
        private Label label4;
        private Button btnSave;
        private TextBox txtRest;
        private TextBox txtPaidBefore;
        private TextBox txtTotal;
        private Label label3;
        private Label label2;
        private Label label5;
        private DataGridViewTextBoxColumn Id;
        private Button btnPrint;
    }
}