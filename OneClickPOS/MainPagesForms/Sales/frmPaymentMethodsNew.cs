 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
 
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickData;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using OneClickPOS.Data;

namespace OneClickPOS.Sales
{
    public partial class frmPaymentMethodsNew : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        Functions f;

        public decimal? CashPaid;
        public List<BillSafesDTO> safes = null;

        string billId;
        bool viewbill = false;
        bool save = false;

        // ✅ متغير جديد
        bool isFromPaymentMethods2 = false;

        public frmPaymentMethodsNew(decimal final, string billId, bool viewbill = false, bool isFromPaymentMethods2 = false)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            this.billId = billId;
            this.viewbill = viewbill;
            this.isFromPaymentMethods2 = isFromPaymentMethods2;

            txtCash.Text = lblFinal.Text = final.ToString();

            // ✅✅✅ لو من cbPaymentMethods2 ✅✅✅
            if (isFromPaymentMethods2)
            {
                label3.Visible = false;
                txtCash.Visible = false;
                txtCash.Text = "0";
            }

            txtCash.Focus();
        }

        private void frmPaymentMethods_Load(object sender, EventArgs e)
        {
            if (billId != null)
            {

                tbl_SaleBills bill = uow.db.tbl_SaleBills.Find(billId, uow.SysK);
                if (bill != null)
                {
                    txtCash.Text = bill.CashPaid.ToString();
                    var trxs = uow.db.tbl_MoneySafeTrxs.Where(p => p.BillId == bill.Id && p.IsDeleted != true).ToList();
                    var safes = uow.db.tbl_MoneySafes.Where(p => p.IsDeleted != true).ToList();

                    //foreach (tbl_money_safes safe in safes)
                    //{
                    //    decimal val = trxs.FirstOrDefault(p => p.SafeId == safe.Id)?.MoneyIn ?? 0;
                    //    if ((viewbill == true && val > 0) || (viewbill == false))
                    //        dgMoneySafes.Rows.Add(safe.Id, safe.Name, val);
                    //}
                    foreach (tbl_MoneySafes safe in safes)
                    {
                        decimal val = 0;

                        
                            // فواتير مبيعات أو مردود مبيعات
                            val = trxs.FirstOrDefault(p => p.SafeId == safe.Id)?.MoneyIn ?? 0;
                       

                        if ((viewbill == true && val > 0) || (viewbill == false))
                            dgMoneySafes.Rows.Add(safe.Id, safe.Name, val);
                    }
                    dgMoneySafes.CurrentCell = null;

                    if (viewbill)
                    {
                        lblFinal.Text = bill.FinalValue.ToString();
                        button1.Visible = false;
                        dgMoneySafes.Enabled = false;
                        txtCash.Enabled = false;
                    }
                }
            }
            else
            {
                foreach (var item in uow.db.tbl_MoneySafes.Where(p => p.IsDeleted != true).ToList())
                {
                    dgMoneySafes.Rows.Add(item.Id, item.Name, 0);
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal final = decimal.Parse(lblFinal.Text);
                decimal Paid = decimal.Parse(txtCash.Text);
                if (Paid > final)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PaidAmountGreaterThanTotal);
                    txtCash.Text = lblFinal.Text;
                }
            }
            catch
            {
                XtraMessageBox.Show(Messages.ErrorInData);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(lblFinal.Text, out decimal total))
                {
                    XtraMessageBox.Show(Messages.InvalidDataAttention);
                    return;
                }

                // ✅ لو من cbPaymentMethods2 - النقدي = 0
                decimal cash = 0;
                if (!isFromPaymentMethods2)
                {
                    if (!decimal.TryParse(txtCash.Text, out cash))
                    {
                        XtraMessageBox.Show(Messages.InvalidDataAttention);
                        return;
                    }
                }

                // حساب إجمالي المدفوع من الخزن
                decimal totalSafePaid = 0;
                foreach (DataGridViewRow row in dgMoneySafes.Rows)
                {
                    if (row.Cells["Paid"].Value != null &&
                        decimal.TryParse(row.Cells["Paid"].Value.ToString(), out decimal safePaid))
                    {
                        totalSafePaid += safePaid;
                    }
                }

                // التحقق من أن مجموع النقدي + الخزن = الإجمالي
                if (cash + totalSafePaid != total)
                {
                    XtraMessageBox.Show(Messages.ErrorInData);
                    return;
                }

                // ✅ النقدي دائماً 0 لو من cbPaymentMethods2
                CashPaid = isFromPaymentMethods2 ? 0 : cash;
                safes = new List<BillSafesDTO>();

                // إضافة الخزن اللي مدفوعة فقط
                foreach (DataGridViewRow row in dgMoneySafes.Rows)
                {
                    if (row.Cells["Paid"].Value != null &&
                        decimal.TryParse(row.Cells["Paid"].Value.ToString(), out decimal val) &&
                        val > 0)
                    {
                        string safeId = row.Cells["Id"].Value?.ToString();
                        if (!string.IsNullOrEmpty(safeId))
                        {
                            safes.Add(new BillSafesDTO()
                            {
                                SafeId = safeId,
                                Value = val
                            });
                        }
                    }
                }

                this.Close();
            }
            catch
            {
                XtraMessageBox.Show(Messages.ErrorInData);
            }
        }

        private void dgMoneySafes_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgMoneySafes.Columns[e.ColumnIndex].Name != "Paid")
                return;

            RecalculateCash();
        }

        private void dgMoneySafes_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgMoneySafes.IsCurrentCellDirty)
            {
                dgMoneySafes.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void RecalculateCash()
        {
            if (!decimal.TryParse(lblFinal.Text, out decimal total))
                return;

            // ✅ لو من cbPaymentMethods2 - النقدي دائماً 0
            if (isFromPaymentMethods2)
            {
                txtCash.Text = "0";
                return;
            }

            decimal totalSafePaid = 0;

            foreach (DataGridViewRow row in dgMoneySafes.Rows)
            {
                if (row.Cells["Paid"].Value != null &&
                    decimal.TryParse(row.Cells["Paid"].Value.ToString(), out decimal val))
                {
                    totalSafePaid += val;
                }
            }

            decimal cash = total - totalSafePaid;

            if (cash < 0)
                cash = 0;

            txtCash.Text = cash.ToString("0.##");
        }



    }
}
