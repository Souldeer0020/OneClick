using static OneClickBusiness.Sync.ServerChanges;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using System.Windows.Forms;
using OneClickData.Models;
using System.Data.Entity;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.VM;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmSplitSaleBill : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;
        tbl_SaleBills oldBill = null;
        tbl_SaleBills newBill = null;

        List<tbl_sale_bill_transactions> oldBillTransactions = null;
        List<tbl_sale_bill_transactions> newBillTransactions = null;

        string oldBillId = null;
        string NewBillId = null;

        public frmSplitSaleBill(string InvoiceId)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            d = new ImportantFunctions(uow);
            
            oldBillId = InvoiceId;
            NewBillId = Guid.NewGuid().ToString();
            btnPrintFirst.Enabled = false;
            btnPrintSecond.Enabled = false;
            btnSplitAgain.Enabled = false;
            ShowData();
        }

        private void frmSplitSaleBill_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_SaleBills", "شاشة تقسيم الفاتورة", "فتح", "فتح شاشة تقسيم الفاتورة", null, null, null);
            if (Program.Session_Id == null)
            {
                this.Close();

            }
        }

        #region Methods

        private void ShowData()
        {
            try
            {
                var bus = CreateBillBusiness();
                var data = bus.ShowData(oldBillId);

                if (data == null)
                    return;

                oldBill = data.OldBill;
                oldBillTransactions = data.OldBillTransactions;
                newBillTransactions = data.NewBillTransactions;

                txtOldDiscountPercentage.Text = data.DiscountPercent.ToString();
                txtNewDiscountPercentage.Text = data.DiscountPercent.ToString();

                txtOldVatPercent.Text = data.VatPercent.ToString();
                txtNewVatPercent.Text = data.VatPercent.ToString();

                txtOldDeliveryService.Text = data.ChargingCost.ToString();
                txtNewDeliveryService.Text = data.ChargingCost.ToString();

                txtOldsalaServicePercent.Text = data.ServicePercent.ToString();
                txtNewsalaServicePercent.Text = data.ServicePercent.ToString();

                calculateOrders();
            }
            catch
            { }
        }

        private void calculateOrders()
        {
            CalculateOldOrder();
            CalculatNewOrder();
        }

        private string FormatGridValue(decimal? value)
        {
            if (!value.HasValue)
                return "";

            return value.Value % 1 == 0
                ? value.Value.ToString("0")
                : value.Value.ToString("0.00");
        }

        private void CalculateOldOrder()
        {
            decimal total = 0;
            decimal additionTotal = 0;

            foreach (var trx in oldBillTransactions.Where(p => p.RelatedTransactionId == null))
            {
                int rowIndex = -1;
                if (dgOldOrder.Rows.Cast<DataGridViewRow>().Any(row => row.Cells[oldTrxId.Name].Value.ToString() == trx.Id))
                {
                    rowIndex = dgOldOrder.Rows.IndexOf(dgOldOrder.Rows.Cast<DataGridViewRow>().FirstOrDefault(row => row.Cells[oldTrxId.Name].Value.ToString() == trx.Id));
                    dgOldOrder.Rows[rowIndex].Cells[oldquantity.Name].Value = FormatGridValue(trx.Quantity);
                    dgOldOrder.Rows[rowIndex].Cells[oldtotal.Name].Value = FormatGridValue(trx.TotalBeforeDiscont);
                    dgOldOrder.Rows[rowIndex].Cells[olddisPercent.Name].Value = FormatGridValue(trx.DiscountPercent);
                    dgOldOrder.Rows[rowIndex].Cells[olddisValue.Name].Value = FormatGridValue(trx.DiscountValue);
                    dgOldOrder.Rows[rowIndex].Cells[oldtotalAfterDis.Name].Value = FormatGridValue(trx.TotalPrice);
                    dgOldOrder.Rows[rowIndex].Cells[oldunitPrice.Name].Value = FormatGridValue(trx.UnitPrice);
                }
                else
                {
                    string unitName = trx.tbl_units?.Name;
                    if (unitName == null)
                    {
                        unitName = uow.db.tbl_units.Find(trx.UnitId, uow.SysK).Name;
                    }
                    dgOldOrder.Rows.Add(trx.Product_Id != null ? trx.Product_Id : trx.ComponentId, trx.Name, trx.Quantity.Value.ToString("G29"), unitName, trx.UnitPrice, trx.TotalBeforeDiscont, trx.DiscountPercent, trx.DiscountValue, trx.TotalPrice, trx.Product_Id != null, trx.UnitId, trx.Id);
                }
            }

            foreach (DataGridViewRow row in dgOldOrder.Rows)
            {
                string trxId = row.Cells[oldTrxId.Name].Value.ToString();
                if (oldBillTransactions.Any(p => p.Id == trxId) == false)
                {
                    dgOldOrder.Rows.Remove(row);
                }
            }
            dgOldOrder.Refresh();

            total = oldBillTransactions.Where(p => p.RelatedTransactionId == null).Sum(p => p.TotalBeforeDiscont) ?? 0;
            additionTotal = oldBillTransactions.Where(p => p.RelatedTransactionId != null).Sum(p => p.TotalBeforeDiscont) ?? 0;

            decimal disPer = Convert.ToDecimal(txtOldDiscountPercentage.Text);
            decimal disVal = (total + additionTotal) * disPer / 100;
            decimal servicePer = Convert.ToDecimal(txtOldsalaServicePercent.Text);
            decimal serviceVal = (total + additionTotal - disVal) * servicePer / 100;
            decimal vatPer = Convert.ToDecimal(txtOldVatPercent.Text);
            decimal vatVal = (total + additionTotal - disVal + serviceVal) * vatPer / 100;

            txtOldItemsTotal.Text = total.ToString("G29");
            txtOldAdditionTotal.Text = additionTotal.ToString("G29");
            txtOldTotal.Text = (total + additionTotal).ToString("G29");
            txtOldDiscountValue.Text = Math.Round(disVal, 2).ToString("G29");
            txtOldSalaServiceValue.Text = Math.Round(serviceVal, 2).ToString("G29");
            txtOldVatValue.Text = Math.Round(vatVal, 2).ToString("G29");
            txtOldFinal.Text = Math.Round((total + additionTotal - disVal + serviceVal + vatVal), 2).ToString("G29");
            txtOldPaid.Text = txtOldFinal.Text;
        }

        private void CalculatNewOrder()
        {
            decimal total = 0;
            decimal additionTotal = 0;

            foreach (var trx in newBillTransactions.Where(p => p.RelatedTransactionId == null))
            {
                int rowIndex = -1;
                if (dgNewOrder.Rows.Cast<DataGridViewRow>().Any(row => row.Cells[newTrxId.Name].Value.ToString() == trx.Id))
                {
                    rowIndex = dgNewOrder.Rows.IndexOf(dgNewOrder.Rows.Cast<DataGridViewRow>().FirstOrDefault(row => row.Cells[newTrxId.Name].Value.ToString() == trx.Id));
                    dgNewOrder.Rows[rowIndex].Cells[newQuantity.Name].Value = FormatGridValue(trx.Quantity);
                    dgNewOrder.Rows[rowIndex].Cells[NewTotal.Name].Value = FormatGridValue(trx.TotalBeforeDiscont);
                    dgNewOrder.Rows[rowIndex].Cells[newDisPer.Name].Value = FormatGridValue(trx.DiscountPercent);
                    dgNewOrder.Rows[rowIndex].Cells[newDisVal.Name].Value = FormatGridValue(trx.DiscountValue);
                    dgNewOrder.Rows[rowIndex].Cells[newTotalAfterDis.Name].Value = FormatGridValue(trx.TotalPrice);
                    dgNewOrder.Rows[rowIndex].Cells[newUnitPrice.Name].Value = FormatGridValue(trx.UnitPrice);
                }
                else
                {
                    string unitName = trx.tbl_units?.Name;
                    if (unitName == null)
                    {
                        unitName = uow.db.tbl_units.Find(trx.UnitId, uow.SysK).Name;
                    }
                    dgNewOrder.Rows.Add(trx.Product_Id != null ? trx.Product_Id : trx.ComponentId, trx.Name, trx.Quantity.Value.ToString("G29"), unitName, trx.UnitPrice, trx.TotalBeforeDiscont, trx.DiscountPercent, trx.DiscountValue, trx.TotalPrice, trx.Product_Id != null, trx.UnitId, trx.Id);
                }
            }

            foreach (DataGridViewRow row in dgNewOrder.Rows)
            {
                string trxId = row.Cells[newTrxId.Name].Value.ToString();
                if (newBillTransactions.Any(p => p.Id == trxId) == false)
                {
                    dgNewOrder.Rows.Remove(row);
                }
            }
            dgNewOrder.Refresh();

            total = newBillTransactions.Where(p => p.RelatedTransactionId == null).Sum(p => p.TotalBeforeDiscont) ?? 0;
            additionTotal = newBillTransactions.Where(p => p.RelatedTransactionId != null).Sum(p => p.TotalBeforeDiscont) ?? 0;

            decimal disPer = Convert.ToDecimal(txtNewDiscountPercentage.Text);
            decimal disVal = (total + additionTotal) * disPer / 100;
            decimal servicePer = Convert.ToDecimal(txtNewsalaServicePercent.Text);
            decimal serviceVal = (total + additionTotal - disVal) * servicePer / 100;
            decimal vatPer = Convert.ToDecimal(txtNewVatPercent.Text);
            decimal vatVal = (total + additionTotal - disVal + serviceVal) * vatPer / 100;

            txtNewItmesTotal.Text = total.ToString("G29");
            txtNewAdditionsTotal.Text = additionTotal.ToString("G29");
            txtNewTotal.Text = (total + additionTotal).ToString("G29");
            txtNewDiscountValue.Text = Math.Round(disVal, 2).ToString("G29");
            txtNewSalaServiceValue.Text = Math.Round(serviceVal, 2).ToString("G29");
            txtNewVatValue.Text = Math.Round(vatVal, 2).ToString("G29");
            txtNewFinal.Text = Math.Round((total + additionTotal - disVal + serviceVal + vatVal), 2).ToString("G29");
            txtNewPaid.Text = txtNewFinal.Text;
        }

        private async Task EditOldBillAsync()
        {
            try
            {
                var model = new EditOldBillVM
                {
                    Total = decimal.Parse(txtOldTotal.Text),
                    DiscountPercent = decimal.Parse(txtOldDiscountPercentage.Text),
                    DiscountValue = decimal.Parse(txtOldDiscountValue.Text),
                    Service = decimal.Parse(txtOldSalaServiceValue.Text),
                    VatPercent = decimal.Parse(txtOldVatPercent.Text),
                    VatValue = decimal.Parse(txtOldVatValue.Text),
                    ChargingCost = decimal.Parse(txtOldDeliveryService.Text)
                };

                await CreateBillBusiness().EditOldBillAsync(
                    oldBillId,
                    oldBillTransactions,
                    model);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        decimal? cashPAid = null, VisaPaid = null;

        private async Task AddNewBillAsync()
        {
            try
            {
                EditNewBillVM model = new EditNewBillVM
                {
                    Total = Math.Round(decimal.Parse(txtNewTotal.Text), 4).removeZeros(),
                    DiscountPercent = Math.Round(decimal.Parse(txtNewDiscountPercentage.Text), 4).removeZeros(),
                    DiscountValue = Math.Round(decimal.Parse(txtNewDiscountValue.Text), 4).removeZeros(),
                    Service = Math.Round(decimal.Parse(txtNewSalaServiceValue.Text), 2).removeZeros(),
                    VatPercent = Math.Round(decimal.Parse(txtNewVatPercent.Text), 4).removeZeros(),
                    VatValue = Math.Round(decimal.Parse(txtNewVatValue.Text), 2).removeZeros(),
                    FinalValue = Math.Round(decimal.Parse(txtNewFinal.Text), 4).removeZeros()
                };

                model.CashPaid = cashPAid ?? 0;
                model.VisaPaid = VisaPaid ?? 0;
                model.IsCash = rdbCash.Checked;
                model.TransferItem = false;
                model.TableId = oldBill.TableId;

                newBill = await CreateBillBusiness().AddNewBillAsync(
                    NewBillId,
                    oldBill,
                    newBillTransactions,
                    model);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
            
        private BillBusiness CreateBillBusiness()
        {
            return new BillBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        #endregion

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // تحقق من وجود أصناف في كل فاتورة
            if (dgOldOrder.Rows.Count == 0 || dgNewOrder.Rows.Count == 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EachInvoiceMustHaveItems);
                return;
            }

            decimal finalAmount = Math.Round(decimal.Parse(txtNewFinal.Text), 4).removeZeros();

            // تحديد طريقة الدفع
            if (rdbCash.Checked)
            {
                cashPAid = finalAmount;
                VisaPaid = 0;
            }
            else if (rdbVisa.Checked)
            {
                cashPAid = 0;
                VisaPaid = finalAmount;
            }
            else if (rbVisaCash.Checked)
            {
                if (finalAmount != 0)
                {
                    var paymentForm = new frmVisaCashPayment(finalAmount);
                    paymentForm.ShowDialog();
                    cashPAid = paymentForm.cash;
                    VisaPaid = paymentForm.visa;

                    if (cashPAid == null || VisaPaid == null)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CheckPaidAmount);
                        cashPAid = null;
                        VisaPaid = null;
                        return;
                    }
                }
            }

            try
            {
                // 1️⃣ تعديل الفاتورة القديمة
                await EditOldBillAsync();  // إذا حولت الدالة لـ async

                // 2️⃣ إنشاء الفاتورة الجديدة
                await AddNewBillAsync();   // إذا حولت الدالة لـ async

                // 3️⃣ تمكين الأزرار وتحديث الواجهة
                btnPrintFirst.Enabled = true;
                btnPrintSecond.Enabled = true;
                btnSplitAgain.Enabled = true;
                dgOldOrder.Enabled = false;
                dgNewOrder.Enabled = false;
                dgOldOrder.Refresh();
                dgNewOrder.Refresh();

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvoiceSplitSuccessfully);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorDuringInvoiceSplit, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        
        private async void btnPrintFirst_Click(object sender, EventArgs e)
        {
            using (var transaction = uow.db.Database.BeginTransaction())
            {
                try
                {
                    // جلب الفاتورة
                    var bill = await uow.db.tbl_SaleBills.FirstOrDefaultAsync(p => p.Id == oldBill.Id && p.SysK == uow.SysK);
                    if (bill == null)
                        return;

                    bool finishAfterPrint = DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.ConfirmFinishOrderAfterPrint,
                        Messages.Confirm,
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) == DialogResult.Yes;

                    // التحقق من الوردية أو صلاحية المدير
                    bool canFinish = bill.Session_Id == Program.Session_Id || Convert.ToBoolean(Program.CurrentUser.Is_Admin);

                    // طباعة الفاتورة أولاً
                    ReportMaker.ReportFunctions.printSaleBill2(bill);

                    // إنهاء الطلب إذا تم التأكيد ولديه صلاحية
                    if (finishAfterPrint && canFinish)
                    {
                        bill.IsDone = true;
                        bill.LastModifiedDate = DateTime.Now;
                        bill.LastActionUserId = Program.CurrentUser.Id;
                        await uow.db.SaveChangesAsync();

                        transaction.Commit();

                        // ServerChanges بعد Commit
                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_SaleBills",
                            keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", bill.Id)
                    },
                            machineId = uow.MachineId,
                            synchronization = uow.sync,
                            pos = uow.pos,
                            SysK = uow.SysK
                        });
                    }
                    else if (finishAfterPrint && !canFinish)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(
                            Messages.CannotFinishOrderWrongSession);
                        transaction.Rollback();
                    }
                    else
                    {
                        transaction.Rollback(); // لا حاجة للتغيير، فقط الطباعة
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        string.Format(Messages.ErrorDuringInvoicePrinting, ex.Message),
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }
        
        private void btnPrintSecond_Click(object sender, EventArgs e)
        {
            var bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == newBill.Id && p.SysK == uow.SysK);
            ReportMaker.ReportFunctions.printSaleBill2(bill);
        }

        private void btnSplitAgain_Click(object sender, EventArgs e)
        {
            VisaPaid = cashPAid = null;
            newBillTransactions = new List<tbl_sale_bill_transactions>();
            NewBillId = Guid.NewGuid().ToString();

            btnPrintFirst.Enabled = false;
            btnPrintSecond.Enabled = false;
            btnSplitAgain.Enabled = false;

            dgOldOrder.Enabled = true;
            dgNewOrder.Enabled = true;

            dgNewOrder.Rows.Clear();
            ShowData();
            CalculatNewOrder();
        }

        #endregion

        #region DataGridView

        private void dgOldOrder_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgOldOrder.CurrentRow.Cells[oldItemId.Name].Value == null)
                return;

            var trxId = dgOldOrder.CurrentRow.Cells[oldTrxId.Name].Value.ToString();

            CreateBillBusiness().MoveItemToNewBill(
                trxId,
                NewBillId,
                oldBillTransactions,
                newBillTransactions,
                Convert.ToDecimal(txtNewDiscountPercentage.Text));

            calculateOrders();
        }

        private void dgNewOrder_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgNewOrder.CurrentRow.Cells[newItemId.Name].Value == null)
                return;

            CreateBillBusiness().MoveItemToOldBill(
                dgNewOrder.CurrentRow.Cells[newTrxId.Name].Value.ToString(),
                oldBillId,
                oldBillTransactions,
                newBillTransactions,
                Convert.ToDecimal(txtOldDiscountPercentage.Text));

            calculateOrders();
        }
        
        #endregion
        
    }
}
