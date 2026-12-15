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
using OneClickData.Models;
using static OneClickPOS.Data.ImportantFunctions;
using OneClickData;
using static OneClickPOS.ReportMaker.PrepareReport;
using OneClickFullSystem.GenericForms;
using OneClickBusiness.Resources;

namespace OneClickPOS.GenericForms
{
    public partial class frmGenerator : Form
    {
        Entities db = new Entities(Program.CS);
        List<itemComplete> lstComplete = new List<itemComplete>();

        public frmGenerator()
        {
            InitializeComponent();

            lstComplete.AddRange(db.tbl_product.Where(p => p.IsDeleted != true && p.SysK == Program.SysK).Select(x => new itemComplete { barcode = x.Barcode, Name = x.Name }).ToList());
            lstItems.DisplayMember = "Name";
            lstItems.ValueMember = "barcode";

        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                string unicodeString = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                BarcodeWriter writer = new BarcodeWriter() { Format = BarcodeFormat.CODE_128 };
                Image img = writer.Write(unicodeString);
                pictureBox1.Image = img;
            }
            catch { }
        }


        private void txtProduct_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string text = txtProduct.Text;

                if (string.IsNullOrWhiteSpace(text))
                {
                    lstItems.Visible = false;
                    return;
                }

                var words = text
                    .Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                var data = lstComplete
                    .Where(p => !string.IsNullOrEmpty(p.Name) && words.All(w => p.Name.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();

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
            catch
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

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                string key = txtProduct.Text;

                if (string.IsNullOrWhiteSpace(key))
                    return;

                var units = db.tbl_units.ToDictionary(x => x.Id, x => x.Name);

                var product = db.tbl_product
                .Where(p => p.IsDeleted != true && p.SysK == Program.SysK && (p.Name == key || p.Barcode == key || p.Id.ToString() == key))
                .ToList();

                if (product.Count == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NameNotFound);
                    return;
                }

                var pr = product.Select(x => new
                {
                    الرقم = x.Id,
                    الباركود = x.Barcode,
                    الاسم = x.Name
                }).ToList();

                dataGridView1.SuspendLayout();

                foreach (var item in pr)
                {
                    dataGridView1.Rows.Add(
                        true,
                        item.الرقم,
                        1,
                        item.الباركود ?? "",
                        item.الاسم ?? ""
                    );
                }

                dataGridView1.ResumeLayout();

                lstItems.Visible = false;
                txtProduct.Clear();
                txtProduct.Focus();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Error: " + ex.Message);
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
        private int SafeInt(object value)
        {
            int result;
            return int.TryParse(value?.ToString(), out result) ? result : 0;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button1.Visible = false;

            List<BarcodeData> barcodesToPrint = new List<BarcodeData>();

            try
            {
                BarcodeWriter writer = new BarcodeWriter()
                {
                    Format = BarcodeFormat.CODE_128,
                    Options = new ZXing.Common.EncodingOptions
                    {
                        PureBarcode = true,
                        Width = 700,
                        Height = 180,
                        Margin = 15
                    }
                };

                string tempPath = Path.GetTempPath();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    if (row.Cells[dgvPrint.Name].Value != null &&
                        row.Cells[dgvPrint.Name].Value is bool selected &&
                        selected)
                    {
                        string code = row.Cells[dgvtBarcode.Name].Value?.ToString()?.Trim();

                        if (string.IsNullOrWhiteSpace(code))
                            continue;

                        code = code.Replace(" ", "").Trim();

                        BarcodeData barcode = new BarcodeData
                        {
                            Copies = SafeInt(row.Cells[dgvtQuantity.Name].Value),
                            Name = row.Cells[dgvtName.Name].Value?.ToString() ?? "",
                            Barcode = code,
                            StartDate = row.Cells[dgvtStart.Name].Value?.ToString() ?? "",
                            EndDate = row.Cells[dgvtEnd.Name].Value?.ToString() ?? "",
                        };

                        if (barcode.Copies <= 0)
                            continue;

                        if (Program.Machine.BarcodeSize == 1 && barcode.Copies > 1)
                        {
                            barcode.Copies = (int)Math.Ceiling(barcode.Copies / 2.0);
                        }

                        try
                        {
                            using (Bitmap bmp = writer.Write(code))
                            {
                                string filePath = Path.Combine(tempPath, Guid.NewGuid() + ".png");
                                bmp.SetResolution(300, 300);
                                bmp.Save(filePath, ImageFormat.Png);
                                barcode.ImagePath = filePath;
                            }

                            barcodesToPrint.Add(barcode);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                string.Format(Messages.BarcodeGenerationError, barcode.Name, ex.Message, Environment.NewLine),
                                Messages.BarcodeErrorTitle,
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }

                if (barcodesToPrint.Count == 0)
                {
                    MessageBox.Show(Messages.NoValidItemsToPrint,
                        Messages.Warning,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }


                foreach (var barcode in barcodesToPrint)
                {
                    ReportMaker.PrepareReport.PrintBarcode(barcode,  false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                foreach (var barcode in barcodesToPrint)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(barcode.ImagePath) && File.Exists(barcode.ImagePath))
                        {
                            File.Delete(barcode.ImagePath);
                        }
                    }
                    catch
                    {
                    }
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();

                button1.Enabled = true;
                button1.Visible = true;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            new frmAllItems().ShowDialog();

            if (Program.SaleScreenItemList != null)
            {
                foreach (string item in Program.SaleScreenItemList)
                {
                    txtProduct.Text = item;
                    button5_Click(null, null);
                }
            }
            Program.SaleScreenItemList = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DateTime productionDate = StartDate.Value;
            DateTime expiryDate = EndDate.Value;

            if (expiryDate <= productionDate)
            {
                MessageBox.Show(Messages.ExpiryDateMustBeAfterProductionDate, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].IsNewRow)
                        continue;

                    dataGridView1.Rows[i].Cells["dgvtStart"].Value =
                        productionDate.ToString("yyyy-MM-dd");

                    dataGridView1.Rows[i].Cells["dgvtEnd"].Value =
                        expiryDate.ToString("yyyy-MM-dd");
                }

            }
        }
    }
}