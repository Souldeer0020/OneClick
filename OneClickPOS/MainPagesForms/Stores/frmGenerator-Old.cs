 
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ZXing;
using System.Configuration;
using System.ComponentModel;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using static OneClickPOS.MainPagesForms.frmGenerator;
using static OneClickPOS.ReportMaker.PrepareReport;

namespace OneClickPOS.Stores
{
    public partial class frmGenerator : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        List<itemComplete> lstComplete = new List<itemComplete>();
        
        public frmGenerator(string itemID=null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            this.ActiveControl = txtProduct;

            lstComplete.AddRange(uow.db.tbl_product.Where(p => p.IsDeleted != true).Select(x => new itemComplete { barcode = x.Barcode, Name = x.Name}).ToList());
            lstItems.DisplayMember = "Name";
            lstItems.ValueMember = "barcode";
            if (itemID != null)
            {
                var product = uow.db.tbl_product.Where(p => (p.Id ==  itemID) ).ToList();
                if (product.Count != 0 )
                {
                    var pr = product.Select(x => new
                    {
                        الرقم = x.Id,
                        الباركود = x.Barcode,
                        الاسم = x.Name,
                        السعر = x.PriceList,
                    }).ToList();
                    foreach (var item in pr)
                    {
                       
                        dataGridView1.Rows.Add(true, item.الرقم, 1, item.الباركود, item.الاسم, item.السعر);
                    }

                    dataGridView1.Refresh();

                    lstItems.Visible = false;
                    txtProduct.Text = "";
                }
                else
                {
                     DevExpress.XtraEditors.XtraMessageBox.Show("هذا الاسم غير موجود");
                }
            }
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if ((bool)row.Cells[dgvPrint.Name].Value)
                    {
                        string modelId = row.Cells[dgvtId.Name].Value.ToString();

                        BarcodeData barcode = new BarcodeData
                        {
                            Name = row.Cells[dgvtName.Name]?.Value?.ToString() ?? "",
                            Barcode = row.Cells[dgvtBarcode.Name]?.Value?.ToString() ?? "",
                            Price = decimal.TryParse(row.Cells[dgvtPrice.Name]?.Value?.ToString(), out decimal price) ? price : 0,
                            Copies = int.TryParse(row.Cells[dgvtQuantity.Name]?.Value?.ToString(), out int copies) ? copies : 1
                        };

                        if (Program.Machine.BarcodeSize == 1 && barcode.Copies > 1)
                        {
                            double num = (double)(barcode.Copies / 2.0);
                            if (num % 1 != 0)
                            {
                                num += 1;
                            }
                            barcode.Copies = (int)num;
                        }

                        BarcodeWriter writer = new BarcodeWriter()
                        {
                            Format = BarcodeFormat.CODE_128,
                            Options = new ZXing.Common.EncodingOptions
                            {
                                PureBarcode = true,
                            }
                        };
                        string code = barcode.Barcode;
                        if (code.Length < 4)
                        {
                            int ZerosCount = 4 - code.Length;
                            for (int i = 0; i < ZerosCount; i++)
                            {
                                code += " ";
                            }
                        }
                        Image img = writer.Write(code);
                        string result = Path.GetTempPath();
                        barcode.ImagePath = result + Guid.NewGuid().ToString() + ".jpg";
                        img.Save(barcode.ImagePath, ImageFormat.Jpeg);
                        if (cbWithOutPrice.Checked == true)
                        {
                            ReportMaker.PrepareReport.PrintBarcode(barcode, true);
                        }
                        else
                        {
                            ReportMaker.PrepareReport.PrintBarcode(barcode);
                        }
                    }
                }
            }
            catch(Exception ex) { }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                var product = uow.db.tbl_product.Where(p => (p.Name == txtProduct.Text || p.Barcode == txtProduct.Text) && p.IsDeleted != true).ToList();
                if (product.Count != 0)
                {
                    var pr = product.Select(x => new
                    {
                        الرقم = x.Id,
                        الباركود = x.Barcode,
                        الاسم = x.Name,
                        السعر = x.PriceList,
                    }).ToList();
                    
                    foreach (var item in pr)
                    {
                         
                        dataGridView1.Rows.Add(true, item.الرقم, 1, item.الباركود, item.الاسم, item.السعر);
                    }

                    dataGridView1.Refresh();

                    lstItems.Visible = false;
                    txtProduct.Text = "";
                    txtProduct.Focus();
                }
               
                else
                {
                     DevExpress.XtraEditors.XtraMessageBox.Show("هذا الاسم غير موجود");
                }
            }
            catch
            {
                 DevExpress.XtraEditors.XtraMessageBox.Show("هذا الاسم غير موجود");
            }
        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                string unicodeString = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                BarcodeWriter writer = new BarcodeWriter() { Format = BarcodeFormat.CODE_128 };
                Image img = writer.Write(unicodeString);
                pictureBox1.Image = img;
            }
            catch { }
        }
        
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void lstItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (lstItems.SelectedValue != null)
                {
                    string name = ((itemComplete)lstItems.SelectedItem).Name;

                    txtProduct.Text = name;
                    button5_Click(null, null);
                }
            }
            if (e.KeyCode == Keys.Up)
            {
                if (lstItems.SelectedIndex == 0)
                {
                    lstItems.Visible = false;
                    txtProduct.Focus();
                }
            }
        }

        private void lstItems_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedValue != null)
            {
                string name = ((itemComplete)lstItems.SelectedItem).Name;
                txtProduct.Text = name;
                button5_Click(null, null);
            }
        }

        private void txtProduct_TextChanged(object sender, EventArgs e)
        {
            if (txtProduct.Text != "")
            {
                var data = lstComplete;
                var words = txtProduct.Text.Split(' ').ToArray();
                foreach (var word in words)
                {
                    data = data.Where(p => p.Name.Contains(word)).ToList();
                }
                if (data.Count > 0)
                {
                    lstItems.DataSource = data;
                    lstItems.Visible = true;
                    lstItems.SelectedIndex = -1;
                }
                else
                {
                    lstItems.Visible = false;
                }
            }
            else
            {
                lstItems.Visible = false;
            }
        }

        private void txtProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                if (lstItems.Visible == true)
                {
                    lstItems.Focus();
                    lstItems.SelectedIndex = 0;
                }
                else
                {
                    txtProduct_TextChanged(null, null);
                }
            }

            if (e.KeyCode == Keys.Enter)
            {
                button5_Click(null, null);
            }
        }
       
        private void btnManufactoringSearch_Click_1(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[dgvPrint.Index].Value = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[dgvPrint.Index].Value = false;
            }
        }
    }
}

