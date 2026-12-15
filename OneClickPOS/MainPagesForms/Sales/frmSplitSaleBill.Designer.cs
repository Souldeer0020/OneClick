using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    partial class frmSplitSaleBill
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSplitSaleBill));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.txtOldAdditionTotal = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtOldItemsTotal = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtOldPaid = new System.Windows.Forms.TextBox();
            this.txtOldFinal = new System.Windows.Forms.TextBox();
            this.txtOldDeliveryService = new System.Windows.Forms.TextBox();
            this.txtOldVatValue = new System.Windows.Forms.TextBox();
            this.txtOldVatPercent = new System.Windows.Forms.TextBox();
            this.txtOldSalaServiceValue = new System.Windows.Forms.TextBox();
            this.txtOldsalaServicePercent = new System.Windows.Forms.TextBox();
            this.txtOldDiscountValue = new System.Windows.Forms.TextBox();
            this.txtOldDiscountPercentage = new System.Windows.Forms.TextBox();
            this.txtOldTotal = new System.Windows.Forms.TextBox();
            this.label309 = new System.Windows.Forms.Label();
            this.label308 = new System.Windows.Forms.Label();
            this.label306 = new System.Windows.Forms.Label();
            this.label305 = new System.Windows.Forms.Label();
            this.label303 = new System.Windows.Forms.Label();
            this.label302 = new System.Windows.Forms.Label();
            this.label304 = new System.Windows.Forms.Label();
            this.label301 = new System.Windows.Forms.Label();
            this.label299 = new System.Windows.Forms.Label();
            this.label298 = new System.Windows.Forms.Label();
            this.dgOldOrder = new System.Windows.Forms.DataGridView();
            this.oldItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.oldname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.oldquantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.oldunitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.oldunitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.oldtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.olddisPercent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.olddisValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.oldtotalAfterDis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.oldisProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.oldunitId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.oldTrxId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtNewAdditionsTotal = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtNewItmesTotal = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.dgNewOrder = new System.Windows.Forms.DataGridView();
            this.newItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.newName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.newQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.newUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NewTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.newDisPer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.newDisVal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.newTotalAfterDis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NewUnitId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.newTrxId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtNewPaid = new System.Windows.Forms.TextBox();
            this.txtNewFinal = new System.Windows.Forms.TextBox();
            this.txtNewDeliveryService = new System.Windows.Forms.TextBox();
            this.txtNewVatValue = new System.Windows.Forms.TextBox();
            this.txtNewVatPercent = new System.Windows.Forms.TextBox();
            this.txtNewSalaServiceValue = new System.Windows.Forms.TextBox();
            this.txtNewsalaServicePercent = new System.Windows.Forms.TextBox();
            this.txtNewDiscountValue = new System.Windows.Forms.TextBox();
            this.txtNewDiscountPercentage = new System.Windows.Forms.TextBox();
            this.txtNewTotal = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label17 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.gBVisa = new System.Windows.Forms.GroupBox();
            this.rbVisaCash = new System.Windows.Forms.RadioButton();
            this.rdbVisa = new System.Windows.Forms.RadioButton();
            this.rdbCash = new System.Windows.Forms.RadioButton();
            this.btnSplitAgain = new System.Windows.Forms.Button();
            this.btnPrintSecond = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnPrintFirst = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgOldOrder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgNewOrder)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            this.gBVisa.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            resources.ApplyResources(this.splitContainer1, "splitContainer1");
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            resources.ApplyResources(this.splitContainer1.Panel1, "splitContainer1.Panel1");
            this.splitContainer1.Panel1.Controls.Add(this.txtOldAdditionTotal);
            this.splitContainer1.Panel1.Controls.Add(this.label9);
            this.splitContainer1.Panel1.Controls.Add(this.txtOldItemsTotal);
            this.splitContainer1.Panel1.Controls.Add(this.label5);
            this.splitContainer1.Panel1.Controls.Add(this.txtOldPaid);
            this.splitContainer1.Panel1.Controls.Add(this.txtOldFinal);
            this.splitContainer1.Panel1.Controls.Add(this.txtOldDeliveryService);
            this.splitContainer1.Panel1.Controls.Add(this.txtOldVatValue);
            this.splitContainer1.Panel1.Controls.Add(this.txtOldVatPercent);
            this.splitContainer1.Panel1.Controls.Add(this.txtOldSalaServiceValue);
            this.splitContainer1.Panel1.Controls.Add(this.txtOldsalaServicePercent);
            this.splitContainer1.Panel1.Controls.Add(this.txtOldDiscountValue);
            this.splitContainer1.Panel1.Controls.Add(this.txtOldDiscountPercentage);
            this.splitContainer1.Panel1.Controls.Add(this.txtOldTotal);
            this.splitContainer1.Panel1.Controls.Add(this.label309);
            this.splitContainer1.Panel1.Controls.Add(this.label308);
            this.splitContainer1.Panel1.Controls.Add(this.label306);
            this.splitContainer1.Panel1.Controls.Add(this.label305);
            this.splitContainer1.Panel1.Controls.Add(this.label303);
            this.splitContainer1.Panel1.Controls.Add(this.label302);
            this.splitContainer1.Panel1.Controls.Add(this.label304);
            this.splitContainer1.Panel1.Controls.Add(this.label301);
            this.splitContainer1.Panel1.Controls.Add(this.label299);
            this.splitContainer1.Panel1.Controls.Add(this.label298);
            this.splitContainer1.Panel1.Controls.Add(this.dgOldOrder);
            // 
            // splitContainer1.Panel2
            // 
            resources.ApplyResources(this.splitContainer1.Panel2, "splitContainer1.Panel2");
            this.splitContainer1.Panel2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.splitContainer1.Panel2.Controls.Add(this.txtNewPaid);
            this.splitContainer1.Panel2.Controls.Add(this.txtNewFinal);
            this.splitContainer1.Panel2.Controls.Add(this.txtNewVatPercent);
            this.splitContainer1.Panel2.Controls.Add(this.txtNewVatValue);
            this.splitContainer1.Panel2.Controls.Add(this.txtNewTotal);
            this.splitContainer1.Panel2.Controls.Add(this.txtNewAdditionsTotal);
            this.splitContainer1.Panel2.Controls.Add(this.label13);
            this.splitContainer1.Panel2.Controls.Add(this.txtNewItmesTotal);
            this.splitContainer1.Panel2.Controls.Add(this.label14);
            this.splitContainer1.Panel2.Controls.Add(this.dgNewOrder);
            this.splitContainer1.Panel2.Controls.Add(this.label1);
            this.splitContainer1.Panel2.Controls.Add(this.label2);
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Panel2.Controls.Add(this.label4);
            this.splitContainer1.Panel2.Controls.Add(this.label6);
            this.splitContainer1.Panel2.Controls.Add(this.label7);
            this.splitContainer1.Panel2.Controls.Add(this.label8);
            this.splitContainer1.Panel2.Controls.Add(this.label10);
            this.splitContainer1.Panel2.Controls.Add(this.label11);
            this.splitContainer1.Panel2.Controls.Add(this.label12);
            this.splitContainer1.Panel2.Controls.Add(this.txtNewDeliveryService);
            this.splitContainer1.Panel2.Controls.Add(this.txtNewSalaServiceValue);
            this.splitContainer1.Panel2.Controls.Add(this.txtNewsalaServicePercent);
            this.splitContainer1.Panel2.Controls.Add(this.txtNewDiscountValue);
            this.splitContainer1.Panel2.Controls.Add(this.txtNewDiscountPercentage);
            // 
            // txtOldAdditionTotal
            // 
            resources.ApplyResources(this.txtOldAdditionTotal, "txtOldAdditionTotal");
            this.txtOldAdditionTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txtOldAdditionTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldAdditionTotal.ForeColor = System.Drawing.Color.Black;
            this.txtOldAdditionTotal.Name = "txtOldAdditionTotal";
            this.txtOldAdditionTotal.ReadOnly = true;
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Name = "label9";
            this.label9.Tag = "Name";
            // 
            // txtOldItemsTotal
            // 
            resources.ApplyResources(this.txtOldItemsTotal, "txtOldItemsTotal");
            this.txtOldItemsTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txtOldItemsTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldItemsTotal.ForeColor = System.Drawing.Color.Black;
            this.txtOldItemsTotal.Name = "txtOldItemsTotal";
            this.txtOldItemsTotal.ReadOnly = true;
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            this.label5.Tag = "Name";
            // 
            // txtOldPaid
            // 
            resources.ApplyResources(this.txtOldPaid, "txtOldPaid");
            this.txtOldPaid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtOldPaid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldPaid.ForeColor = System.Drawing.Color.Black;
            this.txtOldPaid.Name = "txtOldPaid";
            this.txtOldPaid.ReadOnly = true;
            // 
            // txtOldFinal
            // 
            resources.ApplyResources(this.txtOldFinal, "txtOldFinal");
            this.txtOldFinal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txtOldFinal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldFinal.ForeColor = System.Drawing.Color.Black;
            this.txtOldFinal.Name = "txtOldFinal";
            this.txtOldFinal.ReadOnly = true;
            // 
            // txtOldDeliveryService
            // 
            resources.ApplyResources(this.txtOldDeliveryService, "txtOldDeliveryService");
            this.txtOldDeliveryService.BackColor = System.Drawing.Color.LightGray;
            this.txtOldDeliveryService.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldDeliveryService.ForeColor = System.Drawing.Color.Black;
            this.txtOldDeliveryService.Name = "txtOldDeliveryService";
            this.txtOldDeliveryService.ReadOnly = true;
            // 
            // txtOldVatValue
            // 
            resources.ApplyResources(this.txtOldVatValue, "txtOldVatValue");
            this.txtOldVatValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtOldVatValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldVatValue.ForeColor = System.Drawing.Color.Black;
            this.txtOldVatValue.Name = "txtOldVatValue";
            this.txtOldVatValue.ReadOnly = true;
            // 
            // txtOldVatPercent
            // 
            resources.ApplyResources(this.txtOldVatPercent, "txtOldVatPercent");
            this.txtOldVatPercent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtOldVatPercent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldVatPercent.ForeColor = System.Drawing.Color.Black;
            this.txtOldVatPercent.Name = "txtOldVatPercent";
            this.txtOldVatPercent.ReadOnly = true;
            // 
            // txtOldSalaServiceValue
            // 
            resources.ApplyResources(this.txtOldSalaServiceValue, "txtOldSalaServiceValue");
            this.txtOldSalaServiceValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtOldSalaServiceValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldSalaServiceValue.ForeColor = System.Drawing.Color.Black;
            this.txtOldSalaServiceValue.Name = "txtOldSalaServiceValue";
            this.txtOldSalaServiceValue.ReadOnly = true;
            // 
            // txtOldsalaServicePercent
            // 
            resources.ApplyResources(this.txtOldsalaServicePercent, "txtOldsalaServicePercent");
            this.txtOldsalaServicePercent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtOldsalaServicePercent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldsalaServicePercent.ForeColor = System.Drawing.Color.Black;
            this.txtOldsalaServicePercent.Name = "txtOldsalaServicePercent";
            this.txtOldsalaServicePercent.ReadOnly = true;
            // 
            // txtOldDiscountValue
            // 
            resources.ApplyResources(this.txtOldDiscountValue, "txtOldDiscountValue");
            this.txtOldDiscountValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtOldDiscountValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldDiscountValue.ForeColor = System.Drawing.Color.Black;
            this.txtOldDiscountValue.Name = "txtOldDiscountValue";
            this.txtOldDiscountValue.ReadOnly = true;
            // 
            // txtOldDiscountPercentage
            // 
            resources.ApplyResources(this.txtOldDiscountPercentage, "txtOldDiscountPercentage");
            this.txtOldDiscountPercentage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtOldDiscountPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldDiscountPercentage.ForeColor = System.Drawing.Color.Black;
            this.txtOldDiscountPercentage.Name = "txtOldDiscountPercentage";
            this.txtOldDiscountPercentage.ReadOnly = true;
            // 
            // txtOldTotal
            // 
            resources.ApplyResources(this.txtOldTotal, "txtOldTotal");
            this.txtOldTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txtOldTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldTotal.ForeColor = System.Drawing.Color.Black;
            this.txtOldTotal.Name = "txtOldTotal";
            this.txtOldTotal.ReadOnly = true;
            // 
            // label309
            // 
            resources.ApplyResources(this.label309, "label309");
            this.label309.BackColor = System.Drawing.Color.Transparent;
            this.label309.ForeColor = System.Drawing.Color.Black;
            this.label309.Name = "label309";
            this.label309.Tag = "Name";
            // 
            // label308
            // 
            resources.ApplyResources(this.label308, "label308");
            this.label308.BackColor = System.Drawing.Color.Transparent;
            this.label308.ForeColor = System.Drawing.Color.Black;
            this.label308.Name = "label308";
            this.label308.Tag = "Name";
            // 
            // label306
            // 
            resources.ApplyResources(this.label306, "label306");
            this.label306.BackColor = System.Drawing.Color.Transparent;
            this.label306.ForeColor = System.Drawing.Color.Black;
            this.label306.Name = "label306";
            this.label306.Tag = "Name";
            // 
            // label305
            // 
            resources.ApplyResources(this.label305, "label305");
            this.label305.BackColor = System.Drawing.Color.Transparent;
            this.label305.ForeColor = System.Drawing.Color.Black;
            this.label305.Name = "label305";
            this.label305.Tag = "Name";
            // 
            // label303
            // 
            resources.ApplyResources(this.label303, "label303");
            this.label303.BackColor = System.Drawing.Color.Transparent;
            this.label303.ForeColor = System.Drawing.Color.Black;
            this.label303.Name = "label303";
            this.label303.Tag = "Name";
            // 
            // label302
            // 
            resources.ApplyResources(this.label302, "label302");
            this.label302.BackColor = System.Drawing.Color.Transparent;
            this.label302.ForeColor = System.Drawing.Color.Black;
            this.label302.Name = "label302";
            this.label302.Tag = "Name";
            // 
            // label304
            // 
            resources.ApplyResources(this.label304, "label304");
            this.label304.BackColor = System.Drawing.Color.Transparent;
            this.label304.ForeColor = System.Drawing.Color.Black;
            this.label304.Name = "label304";
            this.label304.Tag = "Name";
            // 
            // label301
            // 
            resources.ApplyResources(this.label301, "label301");
            this.label301.BackColor = System.Drawing.Color.Transparent;
            this.label301.ForeColor = System.Drawing.Color.Black;
            this.label301.Name = "label301";
            this.label301.Tag = "Name";
            // 
            // label299
            // 
            resources.ApplyResources(this.label299, "label299");
            this.label299.BackColor = System.Drawing.Color.Transparent;
            this.label299.ForeColor = System.Drawing.Color.Black;
            this.label299.Name = "label299";
            this.label299.Tag = "Name";
            // 
            // label298
            // 
            resources.ApplyResources(this.label298, "label298");
            this.label298.BackColor = System.Drawing.Color.Transparent;
            this.label298.ForeColor = System.Drawing.Color.Black;
            this.label298.Name = "label298";
            this.label298.Tag = "Name";
            // 
            // dgOldOrder
            // 
            resources.ApplyResources(this.dgOldOrder, "dgOldOrder");
            this.dgOldOrder.AllowUserToAddRows = false;
            this.dgOldOrder.AllowUserToDeleteRows = false;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgOldOrder.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
            this.dgOldOrder.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgOldOrder.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgOldOrder.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dgOldOrder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgOldOrder.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.oldItemId,
            this.oldname,
            this.oldquantity,
            this.oldunitName,
            this.oldunitPrice,
            this.oldtotal,
            this.olddisPercent,
            this.olddisValue,
            this.oldtotalAfterDis,
            this.oldisProduct,
            this.oldunitId,
            this.oldTrxId});
            this.dgOldOrder.Name = "dgOldOrder";
            this.dgOldOrder.ReadOnly = true;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgOldOrder.RowsDefaultCellStyle = dataGridViewCellStyle15;
            this.dgOldOrder.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgOldOrder_CellDoubleClick);
            // 
            // oldItemId
            // 
            this.oldItemId.DataPropertyName = "Id";
            resources.ApplyResources(this.oldItemId, "oldItemId");
            this.oldItemId.Name = "oldItemId";
            this.oldItemId.ReadOnly = true;
            // 
            // oldname
            // 
            resources.ApplyResources(this.oldname, "oldname");
            this.oldname.Name = "oldname";
            this.oldname.ReadOnly = true;
            // 
            // oldquantity
            // 
            this.oldquantity.DataPropertyName = "quantity";
            resources.ApplyResources(this.oldquantity, "oldquantity");
            this.oldquantity.Name = "oldquantity";
            this.oldquantity.ReadOnly = true;
            // 
            // oldunitName
            // 
            resources.ApplyResources(this.oldunitName, "oldunitName");
            this.oldunitName.Name = "oldunitName";
            this.oldunitName.ReadOnly = true;
            // 
            // oldunitPrice
            // 
            resources.ApplyResources(this.oldunitPrice, "oldunitPrice");
            this.oldunitPrice.Name = "oldunitPrice";
            this.oldunitPrice.ReadOnly = true;
            // 
            // oldtotal
            // 
            resources.ApplyResources(this.oldtotal, "oldtotal");
            this.oldtotal.Name = "oldtotal";
            this.oldtotal.ReadOnly = true;
            // 
            // olddisPercent
            // 
            resources.ApplyResources(this.olddisPercent, "olddisPercent");
            this.olddisPercent.Name = "olddisPercent";
            this.olddisPercent.ReadOnly = true;
            // 
            // olddisValue
            // 
            resources.ApplyResources(this.olddisValue, "olddisValue");
            this.olddisValue.Name = "olddisValue";
            this.olddisValue.ReadOnly = true;
            // 
            // oldtotalAfterDis
            // 
            resources.ApplyResources(this.oldtotalAfterDis, "oldtotalAfterDis");
            this.oldtotalAfterDis.Name = "oldtotalAfterDis";
            this.oldtotalAfterDis.ReadOnly = true;
            // 
            // oldisProduct
            // 
            resources.ApplyResources(this.oldisProduct, "oldisProduct");
            this.oldisProduct.Name = "oldisProduct";
            this.oldisProduct.ReadOnly = true;
            // 
            // oldunitId
            // 
            resources.ApplyResources(this.oldunitId, "oldunitId");
            this.oldunitId.Name = "oldunitId";
            this.oldunitId.ReadOnly = true;
            // 
            // oldTrxId
            // 
            resources.ApplyResources(this.oldTrxId, "oldTrxId");
            this.oldTrxId.Name = "oldTrxId";
            this.oldTrxId.ReadOnly = true;
            // 
            // txtNewAdditionsTotal
            // 
            resources.ApplyResources(this.txtNewAdditionsTotal, "txtNewAdditionsTotal");
            this.txtNewAdditionsTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txtNewAdditionsTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewAdditionsTotal.ForeColor = System.Drawing.Color.Black;
            this.txtNewAdditionsTotal.Name = "txtNewAdditionsTotal";
            this.txtNewAdditionsTotal.ReadOnly = true;
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Name = "label13";
            this.label13.Tag = "Name";
            // 
            // txtNewItmesTotal
            // 
            resources.ApplyResources(this.txtNewItmesTotal, "txtNewItmesTotal");
            this.txtNewItmesTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txtNewItmesTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewItmesTotal.ForeColor = System.Drawing.Color.Black;
            this.txtNewItmesTotal.Name = "txtNewItmesTotal";
            this.txtNewItmesTotal.ReadOnly = true;
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Name = "label14";
            this.label14.Tag = "Name";
            // 
            // dgNewOrder
            // 
            resources.ApplyResources(this.dgNewOrder, "dgNewOrder");
            this.dgNewOrder.AllowUserToAddRows = false;
            this.dgNewOrder.AllowUserToDeleteRows = false;
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgNewOrder.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            this.dgNewOrder.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.dgNewOrder.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Cairo", 9.749999F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgNewOrder.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            this.dgNewOrder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgNewOrder.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.newItemId,
            this.newName,
            this.newQuantity,
            this.dataGridViewTextBoxColumn4,
            this.newUnitPrice,
            this.NewTotal,
            this.newDisPer,
            this.newDisVal,
            this.newTotalAfterDis,
            this.dataGridViewTextBoxColumn10,
            this.NewUnitId,
            this.newTrxId});
            this.dgNewOrder.Name = "dgNewOrder";
            this.dgNewOrder.ReadOnly = true;
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dgNewOrder.RowsDefaultCellStyle = dataGridViewCellStyle18;
            this.dgNewOrder.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgNewOrder_CellDoubleClick);
            // 
            // newItemId
            // 
            this.newItemId.DataPropertyName = "Id";
            resources.ApplyResources(this.newItemId, "newItemId");
            this.newItemId.Name = "newItemId";
            this.newItemId.ReadOnly = true;
            // 
            // newName
            // 
            resources.ApplyResources(this.newName, "newName");
            this.newName.Name = "newName";
            this.newName.ReadOnly = true;
            // 
            // newQuantity
            // 
            this.newQuantity.DataPropertyName = "quantity";
            resources.ApplyResources(this.newQuantity, "newQuantity");
            this.newQuantity.Name = "newQuantity";
            this.newQuantity.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            resources.ApplyResources(this.dataGridViewTextBoxColumn4, "dataGridViewTextBoxColumn4");
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // newUnitPrice
            // 
            resources.ApplyResources(this.newUnitPrice, "newUnitPrice");
            this.newUnitPrice.Name = "newUnitPrice";
            this.newUnitPrice.ReadOnly = true;
            // 
            // NewTotal
            // 
            resources.ApplyResources(this.NewTotal, "NewTotal");
            this.NewTotal.Name = "NewTotal";
            this.NewTotal.ReadOnly = true;
            // 
            // newDisPer
            // 
            resources.ApplyResources(this.newDisPer, "newDisPer");
            this.newDisPer.Name = "newDisPer";
            this.newDisPer.ReadOnly = true;
            // 
            // newDisVal
            // 
            resources.ApplyResources(this.newDisVal, "newDisVal");
            this.newDisVal.Name = "newDisVal";
            this.newDisVal.ReadOnly = true;
            // 
            // newTotalAfterDis
            // 
            resources.ApplyResources(this.newTotalAfterDis, "newTotalAfterDis");
            this.newTotalAfterDis.Name = "newTotalAfterDis";
            this.newTotalAfterDis.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn10
            // 
            resources.ApplyResources(this.dataGridViewTextBoxColumn10, "dataGridViewTextBoxColumn10");
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            // 
            // NewUnitId
            // 
            resources.ApplyResources(this.NewUnitId, "NewUnitId");
            this.NewUnitId.Name = "NewUnitId";
            this.NewUnitId.ReadOnly = true;
            // 
            // newTrxId
            // 
            resources.ApplyResources(this.newTrxId, "newTrxId");
            this.newTrxId.Name = "newTrxId";
            this.newTrxId.ReadOnly = true;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            this.label1.Tag = "Name";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            this.label2.Tag = "Name";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            this.label3.Tag = "Name";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            this.label4.Tag = "Name";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Name = "label6";
            this.label6.Tag = "Name";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Name = "label7";
            this.label7.Tag = "Name";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Name = "label8";
            this.label8.Tag = "Name";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Name = "label10";
            this.label10.Tag = "Name";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Name = "label11";
            this.label11.Tag = "Name";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Name = "label12";
            this.label12.Tag = "Name";
            // 
            // txtNewPaid
            // 
            resources.ApplyResources(this.txtNewPaid, "txtNewPaid");
            this.txtNewPaid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtNewPaid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewPaid.ForeColor = System.Drawing.Color.Black;
            this.txtNewPaid.Name = "txtNewPaid";
            this.txtNewPaid.ReadOnly = true;
            // 
            // txtNewFinal
            // 
            resources.ApplyResources(this.txtNewFinal, "txtNewFinal");
            this.txtNewFinal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txtNewFinal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewFinal.ForeColor = System.Drawing.Color.Black;
            this.txtNewFinal.Name = "txtNewFinal";
            this.txtNewFinal.ReadOnly = true;
            // 
            // txtNewDeliveryService
            // 
            resources.ApplyResources(this.txtNewDeliveryService, "txtNewDeliveryService");
            this.txtNewDeliveryService.BackColor = System.Drawing.Color.LightGray;
            this.txtNewDeliveryService.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewDeliveryService.ForeColor = System.Drawing.Color.Black;
            this.txtNewDeliveryService.Name = "txtNewDeliveryService";
            this.txtNewDeliveryService.ReadOnly = true;
            // 
            // txtNewVatValue
            // 
            resources.ApplyResources(this.txtNewVatValue, "txtNewVatValue");
            this.txtNewVatValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtNewVatValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewVatValue.ForeColor = System.Drawing.Color.Black;
            this.txtNewVatValue.Name = "txtNewVatValue";
            this.txtNewVatValue.ReadOnly = true;
            // 
            // txtNewVatPercent
            // 
            resources.ApplyResources(this.txtNewVatPercent, "txtNewVatPercent");
            this.txtNewVatPercent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtNewVatPercent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewVatPercent.ForeColor = System.Drawing.Color.Black;
            this.txtNewVatPercent.Name = "txtNewVatPercent";
            this.txtNewVatPercent.ReadOnly = true;
            // 
            // txtNewSalaServiceValue
            // 
            resources.ApplyResources(this.txtNewSalaServiceValue, "txtNewSalaServiceValue");
            this.txtNewSalaServiceValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtNewSalaServiceValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewSalaServiceValue.ForeColor = System.Drawing.Color.Black;
            this.txtNewSalaServiceValue.Name = "txtNewSalaServiceValue";
            this.txtNewSalaServiceValue.ReadOnly = true;
            // 
            // txtNewsalaServicePercent
            // 
            resources.ApplyResources(this.txtNewsalaServicePercent, "txtNewsalaServicePercent");
            this.txtNewsalaServicePercent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtNewsalaServicePercent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewsalaServicePercent.ForeColor = System.Drawing.Color.Black;
            this.txtNewsalaServicePercent.Name = "txtNewsalaServicePercent";
            this.txtNewsalaServicePercent.ReadOnly = true;
            // 
            // txtNewDiscountValue
            // 
            resources.ApplyResources(this.txtNewDiscountValue, "txtNewDiscountValue");
            this.txtNewDiscountValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtNewDiscountValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewDiscountValue.ForeColor = System.Drawing.Color.Black;
            this.txtNewDiscountValue.Name = "txtNewDiscountValue";
            this.txtNewDiscountValue.ReadOnly = true;
            // 
            // txtNewDiscountPercentage
            // 
            resources.ApplyResources(this.txtNewDiscountPercentage, "txtNewDiscountPercentage");
            this.txtNewDiscountPercentage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtNewDiscountPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewDiscountPercentage.ForeColor = System.Drawing.Color.Black;
            this.txtNewDiscountPercentage.Name = "txtNewDiscountPercentage";
            this.txtNewDiscountPercentage.ReadOnly = true;
            // 
            // txtNewTotal
            // 
            resources.ApplyResources(this.txtNewTotal, "txtNewTotal");
            this.txtNewTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.txtNewTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewTotal.ForeColor = System.Drawing.Color.Black;
            this.txtNewTotal.Name = "txtNewTotal";
            this.txtNewTotal.ReadOnly = true;
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.label17);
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
            // label17
            // 
            resources.ApplyResources(this.label17, "label17");
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.ForeColor = System.Drawing.Color.Black;
            this.label17.Name = "label17";
            this.label17.Tag = "Name";
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.gBVisa);
            this.panel2.Controls.Add(this.btnSplitAgain);
            this.panel2.Controls.Add(this.btnPrintSecond);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Controls.Add(this.btnPrintFirst);
            this.panel2.Controls.Add(this.splitContainer1);
            this.panel2.Name = "panel2";
            // 
            // gBVisa
            // 
            resources.ApplyResources(this.gBVisa, "gBVisa");
            this.gBVisa.Controls.Add(this.rbVisaCash);
            this.gBVisa.Controls.Add(this.rdbVisa);
            this.gBVisa.Controls.Add(this.rdbCash);
            this.gBVisa.ForeColor = System.Drawing.Color.White;
            this.gBVisa.Name = "gBVisa";
            this.gBVisa.TabStop = false;
            // 
            // rbVisaCash
            // 
            resources.ApplyResources(this.rbVisaCash, "rbVisaCash");
            this.rbVisaCash.ForeColor = System.Drawing.Color.Black;
            this.rbVisaCash.Name = "rbVisaCash";
            this.rbVisaCash.UseVisualStyleBackColor = true;
            // 
            // rdbVisa
            // 
            resources.ApplyResources(this.rdbVisa, "rdbVisa");
            this.rdbVisa.ForeColor = System.Drawing.Color.Black;
            this.rdbVisa.Image = global::OneClickPOS.Properties.Resources.images__2____Copy1;
            this.rdbVisa.Name = "rdbVisa";
            this.rdbVisa.UseVisualStyleBackColor = true;
            // 
            // rdbCash
            // 
            resources.ApplyResources(this.rdbCash, "rdbCash");
            this.rdbCash.Checked = true;
            this.rdbCash.ForeColor = System.Drawing.Color.Black;
            this.rdbCash.Image = global::OneClickPOS.Properties.Resources.Cashmethod_17;
            this.rdbCash.Name = "rdbCash";
            this.rdbCash.TabStop = true;
            this.rdbCash.UseVisualStyleBackColor = true;
            // 
            // btnSplitAgain
            // 
            resources.ApplyResources(this.btnSplitAgain, "btnSplitAgain");
            this.btnSplitAgain.BackgroundImage = global::OneClickPOS.Properties.Resources.green;
            this.btnSplitAgain.FlatAppearance.BorderSize = 0;
            this.btnSplitAgain.ForeColor = System.Drawing.Color.Black;
            this.btnSplitAgain.Image = global::OneClickPOS.Properties.Resources.Icons8_Windows_8_Finance_Purchase_Order;
            this.btnSplitAgain.Name = "btnSplitAgain";
            this.btnSplitAgain.UseVisualStyleBackColor = true;
            this.btnSplitAgain.Click += new System.EventHandler(this.btnSplitAgain_Click);
            // 
            // btnPrintSecond
            // 
            resources.ApplyResources(this.btnPrintSecond, "btnPrintSecond");
            this.btnPrintSecond.FlatAppearance.BorderSize = 0;
            this.btnPrintSecond.ForeColor = System.Drawing.Color.Black;
            this.btnPrintSecond.Image = global::OneClickPOS.Properties.Resources._34393;
            this.btnPrintSecond.Name = "btnPrintSecond";
            this.btnPrintSecond.UseVisualStyleBackColor = true;
            this.btnPrintSecond.Click += new System.EventHandler(this.btnPrintSecond_Click);
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackgroundImage = global::OneClickPOS.Properties.Resources.jkk;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Image = global::OneClickPOS.Properties.Resources.finish_icon_3;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnPrintFirst
            // 
            resources.ApplyResources(this.btnPrintFirst, "btnPrintFirst");
            this.btnPrintFirst.FlatAppearance.BorderSize = 0;
            this.btnPrintFirst.ForeColor = System.Drawing.Color.Black;
            this.btnPrintFirst.Image = global::OneClickPOS.Properties.Resources._34393;
            this.btnPrintFirst.Name = "btnPrintFirst";
            this.btnPrintFirst.UseVisualStyleBackColor = true;
            this.btnPrintFirst.Click += new System.EventHandler(this.btnPrintFirst_Click);
            // 
            // frmSplitSaleBill
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmSplitSaleBill";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmSplitSaleBill_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgOldOrder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgNewOrder)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.gBVisa.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Panel panel1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private DataGridView dgOldOrder;
        private SplitContainer splitContainer1;
        private Label label309;
        private Label label308;
        private TextBox txtOldSalaServiceValue;
        private Label label306;
        private Label label305;
        private Label label303;
        private Label label302;
        private Label label304;
        private Label label301;
        private Label label299;
        private Label label298;
        private TextBox txtOldDeliveryService;
        private TextBox txtOldFinal;
        private TextBox txtOldVatValue;
        private TextBox txtOldVatPercent;
        private TextBox txtOldsalaServicePercent;
        private TextBox txtOldDiscountValue;
        private TextBox txtOldDiscountPercentage;
        private TextBox txtOldPaid;
        private TextBox txtOldTotal;
        private TextBox txtNewSalaServiceValue;
        private TextBox txtNewDeliveryService;
        private TextBox txtNewFinal;
        private TextBox txtNewVatValue;
        private TextBox txtNewVatPercent;
        private TextBox txtNewsalaServicePercent;
        private TextBox txtNewDiscountValue;
        private TextBox txtNewDiscountPercentage;
        private TextBox txtNewPaid;
        private TextBox txtNewTotal;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label10;
        private Label label11;
        private Label label12;
        private Button btnSplitAgain;
        private Button btnPrintSecond;
        private Button btnSave;
        private Button btnPrintFirst;
        private DataGridView dgNewOrder;
        private DataGridViewTextBoxColumn oldItemId;
        private DataGridViewTextBoxColumn oldname;
        private DataGridViewTextBoxColumn oldquantity;
        private DataGridViewTextBoxColumn oldunitName;
        private DataGridViewTextBoxColumn oldunitPrice;
        private DataGridViewTextBoxColumn oldtotal;
        private DataGridViewTextBoxColumn olddisPercent;
        private DataGridViewTextBoxColumn olddisValue;
        private DataGridViewTextBoxColumn oldtotalAfterDis;
        private DataGridViewTextBoxColumn oldisProduct;
        private DataGridViewTextBoxColumn oldunitId;
        private DataGridViewTextBoxColumn oldTrxId;
        private DataGridViewTextBoxColumn newItemId;
        private DataGridViewTextBoxColumn newName;
        private DataGridViewTextBoxColumn newQuantity;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn newUnitPrice;
        private DataGridViewTextBoxColumn NewTotal;
        private DataGridViewTextBoxColumn newDisPer;
        private DataGridViewTextBoxColumn newDisVal;
        private DataGridViewTextBoxColumn newTotalAfterDis;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn NewUnitId;
        private DataGridViewTextBoxColumn newTrxId;
        private TextBox txtOldAdditionTotal;
        private Label label9;
        private TextBox txtOldItemsTotal;
        private Label label5;
        private TextBox txtNewAdditionsTotal;
        private Label label13;
        private TextBox txtNewItmesTotal;
        private Label label14;
        private GroupBox gBVisa;
        private RadioButton rbVisaCash;
        private RadioButton rdbVisa;
        private RadioButton rdbCash;
        private Label label17;
    }
}