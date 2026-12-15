namespace OneClickPOS.EMenuForms
{
    partial class FrmEMenuOrders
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEMenuOrders));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Final = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Time = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Customer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._Address = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtTableNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtCarType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtCarColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtCarPlateNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtStatusId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.btnReceive = new System.Windows.Forms.Button();
            this.btnComplete = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnDeliver = new System.Windows.Forms.Button();
            this.btnDetails = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.cmbOrderStatus = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            resources.ApplyResources(this.dataGridView1, "dataGridView1");
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this._No,
            this._Type,
            this._Final,
            this._Date,
            this._Time,
            this.Customer,
            this._Address,
            this.dgvtStatus,
            this.dgvtTableNo,
            this.dgvtCarType,
            this.dgvtCarColor,
            this.dgvtCarPlateNo,
            this.dgvtStatusId});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView1.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridView1.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridView1.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dataGridView1.TabStop = false;
            this.dataGridView1.CurrentCellChanged += new System.EventHandler(this.dataGridView1_CurrentCellChanged);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // Id
            // 
            resources.ApplyResources(this.Id, "Id");
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            // 
            // _No
            // 
            resources.ApplyResources(this._No, "_No");
            this._No.Name = "_No";
            this._No.ReadOnly = true;
            // 
            // _Type
            // 
            resources.ApplyResources(this._Type, "_Type");
            this._Type.Name = "_Type";
            this._Type.ReadOnly = true;
            // 
            // _Final
            // 
            resources.ApplyResources(this._Final, "_Final");
            this._Final.Name = "_Final";
            this._Final.ReadOnly = true;
            // 
            // _Date
            // 
            resources.ApplyResources(this._Date, "_Date");
            this._Date.Name = "_Date";
            this._Date.ReadOnly = true;
            // 
            // _Time
            // 
            resources.ApplyResources(this._Time, "_Time");
            this._Time.Name = "_Time";
            this._Time.ReadOnly = true;
            // 
            // Customer
            // 
            resources.ApplyResources(this.Customer, "Customer");
            this.Customer.Name = "Customer";
            this.Customer.ReadOnly = true;
            // 
            // _Address
            // 
            resources.ApplyResources(this._Address, "_Address");
            this._Address.Name = "_Address";
            this._Address.ReadOnly = true;
            // 
            // dgvtStatus
            // 
            resources.ApplyResources(this.dgvtStatus, "dgvtStatus");
            this.dgvtStatus.Name = "dgvtStatus";
            this.dgvtStatus.ReadOnly = true;
            // 
            // dgvtTableNo
            // 
            resources.ApplyResources(this.dgvtTableNo, "dgvtTableNo");
            this.dgvtTableNo.Name = "dgvtTableNo";
            this.dgvtTableNo.ReadOnly = true;
            // 
            // dgvtCarType
            // 
            resources.ApplyResources(this.dgvtCarType, "dgvtCarType");
            this.dgvtCarType.Name = "dgvtCarType";
            this.dgvtCarType.ReadOnly = true;
            // 
            // dgvtCarColor
            // 
            resources.ApplyResources(this.dgvtCarColor, "dgvtCarColor");
            this.dgvtCarColor.Name = "dgvtCarColor";
            this.dgvtCarColor.ReadOnly = true;
            // 
            // dgvtCarPlateNo
            // 
            resources.ApplyResources(this.dgvtCarPlateNo, "dgvtCarPlateNo");
            this.dgvtCarPlateNo.Name = "dgvtCarPlateNo";
            this.dgvtCarPlateNo.ReadOnly = true;
            // 
            // dgvtStatusId
            // 
            resources.ApplyResources(this.dgvtStatusId, "dgvtStatusId");
            this.dgvtStatusId.Name = "dgvtStatusId";
            this.dgvtStatusId.ReadOnly = true;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // btnReceive
            // 
            resources.ApplyResources(this.btnReceive, "btnReceive");
            this.btnReceive.BackColor = System.Drawing.Color.Teal;
            this.btnReceive.ForeColor = System.Drawing.Color.White;
            this.btnReceive.Image = global::OneClickPOS.Properties.Resources.Editwhite_65;
            this.btnReceive.Name = "btnReceive";
            this.btnReceive.UseVisualStyleBackColor = false;
            this.btnReceive.Click += new System.EventHandler(this.btnReceive_Click);
            // 
            // btnComplete
            // 
            resources.ApplyResources(this.btnComplete, "btnComplete");
            this.btnComplete.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnComplete.ForeColor = System.Drawing.Color.White;
            this.btnComplete.Image = global::OneClickPOS.Properties.Resources.icons8_print_25px_13;
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.UseVisualStyleBackColor = false;
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.Red;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Image = global::OneClickPOS.Properties.Resources.icons8_delete_bin_25px_13;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnDeliver
            // 
            resources.ApplyResources(this.btnDeliver, "btnDeliver");
            this.btnDeliver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnDeliver.ForeColor = System.Drawing.Color.White;
            this.btnDeliver.Image = global::OneClickPOS.Properties.Resources.icons8_purchase_order_25px3;
            this.btnDeliver.Name = "btnDeliver";
            this.btnDeliver.UseVisualStyleBackColor = false;
            this.btnDeliver.Click += new System.EventHandler(this.btnDeliver_Click);
            // 
            // btnDetails
            // 
            resources.ApplyResources(this.btnDetails, "btnDetails");
            this.btnDetails.BackColor = System.Drawing.Color.Teal;
            this.btnDetails.ForeColor = System.Drawing.Color.White;
            this.btnDetails.Image = global::OneClickPOS.Properties.Resources.Editwhite_65;
            this.btnDetails.Name = "btnDetails";
            this.btnDetails.UseVisualStyleBackColor = false;
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);
            // 
            // flowLayoutPanel1
            // 
            resources.ApplyResources(this.flowLayoutPanel1, "flowLayoutPanel1");
            this.flowLayoutPanel1.Controls.Add(this.btnReceive);
            this.flowLayoutPanel1.Controls.Add(this.btnDetails);
            this.flowLayoutPanel1.Controls.Add(this.btnCancel);
            this.flowLayoutPanel1.Controls.Add(this.btnDeliver);
            this.flowLayoutPanel1.Controls.Add(this.btnComplete);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            // 
            // picLoading
            // 
            resources.ApplyResources(this.picLoading, "picLoading");
            this.picLoading.BackColor = System.Drawing.Color.Transparent;
            this.picLoading.Image = global::OneClickPOS.Properties.Resources.loading;
            this.picLoading.Name = "picLoading";
            this.picLoading.TabStop = false;
            // 
            // cmbOrderStatus
            // 
            resources.ApplyResources(this.cmbOrderStatus, "cmbOrderStatus");
            this.cmbOrderStatus.FormattingEnabled = true;
            this.cmbOrderStatus.Items.AddRange(new object[] {
            resources.GetString("cmbOrderStatus.Items"),
            resources.GetString("cmbOrderStatus.Items1"),
            resources.GetString("cmbOrderStatus.Items2"),
            resources.GetString("cmbOrderStatus.Items3"),
            resources.GetString("cmbOrderStatus.Items4"),
            resources.GetString("cmbOrderStatus.Items5")});
            this.cmbOrderStatus.Name = "cmbOrderStatus";
            this.cmbOrderStatus.SelectedIndexChanged += new System.EventHandler(this.cmbOrderStatus_SelectedIndexChanged);
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.Image = global::OneClickPOS.Properties.Resources.Search_14;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.TabStop = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // FrmEMenuOrders
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.cmbOrderStatus);
            this.Controls.Add(this.picLoading);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FrmEMenuOrders";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnReceive;
        private System.Windows.Forms.Button btnComplete;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnDeliver;
        private System.Windows.Forms.Button btnDetails;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.PictureBox picLoading;
        private System.Windows.Forms.ComboBox cmbOrderStatus;
        private System.Windows.Forms.PictureBox btnSearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn _No;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Final;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Time;
        private System.Windows.Forms.DataGridViewTextBoxColumn Customer;
        private System.Windows.Forms.DataGridViewTextBoxColumn _Address;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtTableNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtCarType;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtCarColor;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtCarPlateNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvtStatusId;
    }
}