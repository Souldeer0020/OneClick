using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using OneClickData.Models;
using System;

namespace OneClickPOS.MainPagesForms.Sales
{
    public partial class FrmSelectBillAdditions : Form
    {
        public FrmSelectBillAdditions()
        {
            InitializeComponent();
        }

        private void FrmSelectBillAdditions_Load(object sender, EventArgs e)
        {
            lblTitle.Text = $"اختر الإضافات التى سيتم نقلها مع : {ItemName}";

            dgAdditions.AutoGenerateColumns = false;

            bindingList.Clear();

            foreach (var item in Additions)
            {
                bindingList.Add(new BillAdditionVM()
                {
                    Name = item.Name,
                    CurrentQuantity = Convert.ToInt32(item.Quantity ?? 0),
                    TransferQuantity = 0,
                    Price = item.UnitPrice ?? 0,
                    Transaction = item
                });
            }

            dgAdditions.DataSource = bindingList;

            colCurrentQty.DefaultCellStyle.Format = "0.###";
            colTransferQty.DefaultCellStyle.Format = "0.###";
            colPrice.DefaultCellStyle.Format = "0.###";
        }

        #region ViewModel

        private class BillAdditionVM
        {
            public string Name { get; set; }
            public int CurrentQuantity { get; set; }
            public int TransferQuantity { get; set; }
            public decimal Price { get; set; }
            public tbl_sale_bill_transactions Transaction { get; set; }
        }

        public class SelectedAdditionVM
        {
            public tbl_sale_bill_transactions Transaction { get; set; }
            public int Quantity { get; set; }
        }

        #endregion

        #region Properties

        public string ItemName { get; set; }
        public List<tbl_sale_bill_transactions> Additions { get; set; } = new List<tbl_sale_bill_transactions>();
        public List<SelectedAdditionVM> SelectedAdditions { get; private set; } = new List<SelectedAdditionVM>();
        private readonly BindingList<BillAdditionVM> bindingList = new BindingList<BillAdditionVM>();

        #endregion

        #region Buttons
        
        private void btnOk_Click(object sender, EventArgs e)
        {
            dgAdditions.EndEdit();

            SelectedAdditions.Clear();

            foreach (var item in bindingList)
            {
                if (item.TransferQuantity < 0)
                {
                    MessageBox.Show(
                        $"الكمية المنقولة للإضافة ({item.Name}) غير صحيحة.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (item.TransferQuantity > item.CurrentQuantity)
                {
                    MessageBox.Show(
                        $"الكمية المنقولة للإضافة ({item.Name}) أكبر من الكمية الحالية.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (item.TransferQuantity > 0)
                {
                    SelectedAdditions.Add(new SelectedAdditionVM()
                    {
                        Transaction = item.Transaction,
                        Quantity = item.TransferQuantity
                    });
                }
            }

            if (SelectedAdditions.Count == 0)
            {
                MessageBox.Show(
                    "برجاء إدخال كمية لإضافة واحدة على الأقل.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        #endregion

        #region Events

        private void dgAdditions_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgAdditions.Columns[e.ColumnIndex].Name != "colTransferQty")
                return;

            string value = e.FormattedValue?.ToString().Trim();

            if (string.IsNullOrEmpty(value))
            {
                dgAdditions.CancelEdit();
                dgAdditions.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0;
                return;
            }

            if (!int.TryParse(value, out int transferQty))
            {
                MessageBox.Show("برجاء إدخال رقم صحيح.");
                e.Cancel = true;
                return;
            }

            int currentQty = Convert.ToInt32(dgAdditions.Rows[e.RowIndex].Cells["colCurrentQty"].Value);

            if (transferQty > currentQty)
            {
                MessageBox.Show("الكمية المنقولة أكبر من الكمية الحالية.");

                dgAdditions.CancelEdit();
                dgAdditions.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0;

                return;
            }
        }

        private void dgAdditions_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                if (dgAdditions.CurrentCell.OwningColumn.Name != "colTransferQty")
                    return;

                if (e.Control is TextBox txt)
                {
                    txt.KeyPress -= Txt_KeyPress;
                    txt.KeyPress += Txt_KeyPress;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ : " + ex.Message);
            }
        }

        private void Txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void dgAdditions_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

        }

        #endregion

    }
}