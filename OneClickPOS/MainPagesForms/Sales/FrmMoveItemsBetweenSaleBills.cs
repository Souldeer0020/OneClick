using static OneClickBusiness.Sync.ServerChanges;
using System.Collections.Generic;
using OneClickBusiness.Business;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System.Linq;
using System.Data;
using System;
using OneClickPOS.MainPagesForms.Sales;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmMoveItemsBetweenSaleBills : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        tbl_SaleBills oldBill = null;
        tbl_SaleBills newBill = null;
        List<tbl_sale_bill_transactions> oldBillTransactions = null;
        List<tbl_sale_bill_transactions> newBillTransactions = null;
        string oldBillId = null;
        string NewBillId = null;

        public FrmMoveItemsBetweenSaleBills(string firstBillId, string secondBillId)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            this.oldBillId = firstBillId;
            this.NewBillId = secondBillId;
            btnPrintFirst.Enabled = false;
            btnPrintSecond.Enabled = false;
            ShowData();
        }

        private void FrmMoveItemsBetweenSaleBills_Load(object sender, EventArgs e)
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
            // ====== Helper Function ======
            string FormatPercent(decimal? value) => value.HasValue ? Math.Round(value.Value, 2).ToString("G29") : "0";

            string CalculateServicePercent(decimal? service, decimal? totalAfterDiscount)
            {
                if (!service.HasValue || !totalAfterDiscount.HasValue || totalAfterDiscount.Value == 0)
                    return "0";
                decimal percent = (service.Value / totalAfterDiscount.Value) * 100;
                return Math.Round(percent, 2).ToString("G29");
            }

            // ====== عرض بيانات الفاتورة القديمة ======
            oldBill = uow.db.tbl_SaleBills.SingleOrDefault(p => p.Id == oldBillId);
            if (oldBill != null)
            {
                txtOldDiscountPercentage.Text = FormatPercent(oldBill.DiscountPercent);
                txtOldVatPercent.Text = FormatPercent(oldBill.VatPercent);
                txtOldDeliveryService.Text = FormatPercent(oldBill.ChargingCost);
                txtOldsalaServicePercent.Text = CalculateServicePercent(oldBill.Service, oldBill.TotalAfterDiscount);
            }

            // ====== عرض بيانات الفاتورة الجديدة ======
            newBill = uow.db.tbl_SaleBills.SingleOrDefault(p => p.Id == NewBillId);
            if (newBill != null)
            {
                txtNewDiscountPercentage.Text = FormatPercent(newBill.DiscountPercent);
                txtNewVatPercent.Text = FormatPercent(newBill.VatPercent);
                txtNewDeliveryService.Text = FormatPercent(newBill.ChargingCost);
                txtNewsalaServicePercent.Text = CalculateServicePercent(newBill.Service, newBill.TotalAfterDiscount);
            }

            // ====== جلب المعاملات ======
            dgOldOrder.Rows.Clear();
            dgNewOrder.Rows.Clear();

            oldBillTransactions = uow.db.tbl_sale_bill_transactions
                .Where(p => p.IsDeleted != true && p.sale_bill_Id == oldBillId)
                .OrderBy(p => p.No)
                .ToList();

            newBillTransactions = uow.db.tbl_sale_bill_transactions
                .Where(p => p.IsDeleted != true && p.sale_bill_Id == NewBillId)
                .OrderBy(p => p.No)
                .ToList();

            calculateOrders();
        }

        private void calculateOrders()
        {
            CalculateOldOrder();
            CalculatNewOrder();
        }

        private void CalculateOldOrder()
        {
            decimal total = 0;
            decimal additionTotal = 0;
            var units = uow.db.tbl_units.Where(x => x.SysK == uow.SysK).ToDictionary(x => x.Id, x => x.Name);

            foreach (var trx in oldBillTransactions.Where(p => p.RelatedTransactionId == null))
            {
                int rowIndex = -1;
                if (dgOldOrder.Rows.Cast<DataGridViewRow>().Any(row => row.Cells[oldTrxId.Name].Value.ToString() == trx.Id))
                {
                    rowIndex = dgOldOrder.Rows.IndexOf(dgOldOrder.Rows.Cast<DataGridViewRow>().FirstOrDefault(row => row.Cells[oldTrxId.Name].Value.ToString() == trx.Id));
                    dgOldOrder.Rows[rowIndex].Cells[oldquantity.Name].Value = trx.Quantity?.ToString("0.000");
                    dgOldOrder.Rows[rowIndex].Cells[oldunitPrice.Name].Value = trx.UnitPrice?.ToString("0.000");
                    dgOldOrder.Rows[rowIndex].Cells[oldtotal.Name].Value = trx.TotalBeforeDiscont?.ToString("0.000");
                    dgOldOrder.Rows[rowIndex].Cells[olddisPercent.Name].Value = trx.DiscountPercent?.ToString("0.000");
                    dgOldOrder.Rows[rowIndex].Cells[olddisValue.Name].Value = trx.DiscountValue?.ToString("0.000");
                    dgOldOrder.Rows[rowIndex].Cells[oldtotalAfterDis.Name].Value = trx.TotalPrice?.ToString("0.000");
                }
                else
                {
                    string unitName = trx.tbl_units?.Name;

                    if (string.IsNullOrEmpty(unitName))
                    {
                        units.TryGetValue(trx.UnitId, out unitName);
                    }
                    dgOldOrder.Rows.Add(trx.Product_Id != null ? trx.Product_Id : trx.ComponentId, trx.Name, trx.Quantity?.ToString("0.000"), unitName, trx.UnitPrice?.ToString("0.000"), trx.TotalBeforeDiscont?.ToString("0.000"), trx.DiscountPercent?.ToString("0.000"), trx.DiscountValue?.ToString("0.000"), trx.TotalPrice?.ToString("0.000"), trx.Product_Id != null, trx.UnitId, trx.Id);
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
            var units = uow.db.tbl_units.Where(x => x.SysK == uow.SysK).ToDictionary(x => x.Id, x => x.Name);

            foreach (var trx in newBillTransactions.Where(p => p.RelatedTransactionId == null))
            {
                int rowIndex = -1;
                if (dgNewOrder.Rows.Cast<DataGridViewRow>().Any(row => row.Cells[newTrxId.Name].Value.ToString() == trx.Id))
                {
                    rowIndex = dgNewOrder.Rows.IndexOf(dgNewOrder.Rows.Cast<DataGridViewRow>().FirstOrDefault(row => row.Cells[newTrxId.Name].Value.ToString() == trx.Id));
                    dgNewOrder.Rows[rowIndex].Cells[newQuantity.Name].Value = trx.Quantity?.ToString("0.000");
                    dgNewOrder.Rows[rowIndex].Cells[NewTotal.Name].Value = trx.TotalBeforeDiscont?.ToString("0.000");
                    dgNewOrder.Rows[rowIndex].Cells[newDisPer.Name].Value = trx.DiscountPercent?.ToString("0.000");
                    dgNewOrder.Rows[rowIndex].Cells[newDisVal.Name].Value = trx.DiscountValue?.ToString("0.000");
                    dgNewOrder.Rows[rowIndex].Cells[newTotalAfterDis.Name].Value = trx.TotalPrice?.ToString("0.000");
                    dgNewOrder.Rows[rowIndex].Cells[newUnitPrice.Name].Value = trx.UnitPrice?.ToString("0.000");
                }
                else
                {
                    string unitName = trx.tbl_units?.Name;

                    if (string.IsNullOrEmpty(unitName))
                    {
                        units.TryGetValue(trx.UnitId, out unitName);
                    }
                    dgNewOrder.Rows.Add(trx.Product_Id != null ? trx.Product_Id : trx.ComponentId, trx.Name, trx.Quantity?.ToString("0.000"), unitName, trx.UnitPrice?.ToString("0.000"), trx.TotalBeforeDiscont?.ToString("0.000"), trx.DiscountPercent?.ToString("0.000"), trx.DiscountValue?.ToString("0.000"), trx.TotalPrice?.ToString("0.000"), trx.Product_Id != null, trx.UnitId, trx.Id);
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

        #region DataGridView

        private void dgOldOrder_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgOldOrder.CurrentRow?.Cells[oldItemId.Name].Value == null)
                return;

            var dto = new MoveBillItemDto
            {
                SourceBillId = oldBillId,
                DestinationBillId = NewBillId,

                TransactionId = dgOldOrder.CurrentRow.Cells[oldTrxId.Name].Value.ToString(),

                SourceDiscountPercent = Convert.ToDecimal(txtOldDiscountPercentage.Text),
                DestinationDiscountPercent = Convert.ToDecimal(txtNewDiscountPercentage.Text),

                SourceTransactions = oldBillTransactions,
                DestinationTransactions = newBillTransactions
            };

            var additions = oldBillTransactions.Where(x => x.RelatedTransactionId == dto.TransactionId).ToList();

            var billBusiness = CreateBillBusiness();

            if (additions.Any())
            {
                var frm = new FrmSelectBillAdditions
                {
                    ItemName = dgOldOrder.CurrentRow.Cells[oldname.Name].Value.ToString(),
                    Additions = additions
                };

                if (frm.ShowDialog() != DialogResult.OK)
                    return;

                dto.SelectedAdditions = frm.SelectedAdditions
                    .Select(x => new MoveAdditionDto
                    {
                        TransactionId = x.Transaction.Id,
                        Quantity = x.Quantity
                    })
                    .ToList();
            }
            else
            {
                dto.SelectedAdditions = new List<MoveAdditionDto>();
            }

            billBusiness.MoveItemFromOldBill(dto);

            calculateOrders();
        }

        private void dgNewOrder_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgNewOrder.CurrentRow?.Cells[newItemId.Name].Value == null)
                return;

            var dto = new MoveBillItemDto
            {
                SourceBillId = NewBillId,
                DestinationBillId = oldBillId,

                TransactionId = dgNewOrder.CurrentRow.Cells[newTrxId.Name].Value.ToString(),

                SourceDiscountPercent = Convert.ToDecimal(txtNewDiscountPercentage.Text),
                DestinationDiscountPercent = Convert.ToDecimal(txtOldDiscountPercentage.Text),

                SourceTransactions = newBillTransactions,
                DestinationTransactions = oldBillTransactions
            };

            var additions = newBillTransactions.Where(x => x.RelatedTransactionId == dto.TransactionId).ToList();

            var billBusiness = CreateBillBusiness();

            if (additions.Any())
            {
                var frm = new FrmSelectBillAdditions
                {
                    ItemName = dgNewOrder.CurrentRow.Cells[newName.Name].Value.ToString(),
                    Additions = additions
                };

                if (frm.ShowDialog() != DialogResult.OK)
                    return;

                dto.SelectedAdditions = frm.SelectedAdditions
                    .Select(x => new MoveAdditionDto
                    {
                        TransactionId = x.Transaction.Id,
                        Quantity = x.Quantity
                    })
                    .ToList();
            }
            else
            {
                dto.SelectedAdditions = new List<MoveAdditionDto>();
            }
                
            billBusiness.MoveItemFromNewBill(dto);

            calculateOrders();

        }

        #endregion

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (dgOldOrder.Rows.Count == 0 || dgNewOrder.Rows.Count == 0)
            {
                XtraMessageBox.Show(Messages.EachInvoiceMustHaveItems);
                return;
            }

            try
            {
                btnSave.Enabled = false;
                dgOldOrder.Enabled = false;
                dgNewOrder.Enabled = false;

                var oldTotals = new BillTotalsDTO
                {
                    Total = decimal.Parse(txtOldTotal.Text),
                    DiscountPercent = decimal.Parse(txtOldDiscountPercentage.Text),
                    DiscountValue = decimal.Parse(txtOldDiscountValue.Text),
                    ServiceValue = decimal.Parse(txtOldSalaServiceValue.Text),
                    VatPercent = decimal.Parse(txtOldVatPercent.Text),
                    VatValue = decimal.Parse(txtOldVatValue.Text),
                    ChargingCost = decimal.Parse(txtOldDeliveryService.Text)
                };

                var newTotals = new BillTotalsDTO
                {
                    Total = decimal.Parse(txtNewTotal.Text),
                    DiscountPercent = decimal.Parse(txtNewDiscountPercentage.Text),
                    DiscountValue = decimal.Parse(txtNewDiscountValue.Text),
                    ServiceValue = decimal.Parse(txtNewSalaServiceValue.Text),
                    VatPercent = decimal.Parse(txtNewVatPercent.Text),
                    VatValue = decimal.Parse(txtNewVatValue.Text),
                    ChargingCost = decimal.Parse(txtNewDeliveryService.Text)
                };

                var billBusiness = CreateBillBusiness();

                await billBusiness.SaveMovedItemsAsync(
                    oldBillId,
                    oldTotals,
                    oldBillTransactions,
                    NewBillId,
                    newTotals,
                    newBillTransactions,
                    Program.CurrentUser.Id);

                btnPrintFirst.Enabled = true;
                btnPrintSecond.Enabled = true;

                XtraMessageBox.Show(Messages.ItemsMovedSuccessfully);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.ErrorMovingItems, ex.Message));
            }
            finally
            {
                btnSave.Enabled = true;
                dgOldOrder.Enabled = true;
                dgNewOrder.Enabled = true;
            }
        }

        private void btnPrintFirst_Click(object sender, EventArgs e)
        {
            var bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == oldBill.Id);
            if (bill == null)
                return;

            bool endAfterPrint = DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmFinishOrderAfterPrint,
                Messages.Confirm,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes;



            if (endAfterPrint)
            {
                if (bill.Session_Id == Program.Session_Id || Convert.ToBoolean(Program.CurrentUser.Is_Admin))
                {
                    // ====== تحديث بيانات الفاتورة ======
                    bill.IsDone = true;
                    bill.LastModifiedDate = DateTime.Now;
                    bill.LastActionUserId = Program.CurrentUser.Id;

                    uow.db.SaveChanges();

                    // ====== تسجيل ServerChange ======
                    var sc = new ServerChangeDTO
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
                        pos = uow.pos
                    };
                    ServerChanges.SaveServerChanges(sc);
                    // ====== طباعة الفاتورة ======
                    ReportMaker.ReportFunctions.printSaleBill2(bill);
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.CannotFinishOrderWrongSession
                    );
                }
            }
        }

        private void btnPrintSecond_Click(object sender, EventArgs e)
        {
            var bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == newBill.Id);
            if (bill == null)
                return;

            bool endAfterPrint = DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmFinishOrderAfterPrint,
                Messages.Confirm,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes;


            if (endAfterPrint)
            {
                if (bill.Session_Id == Program.Session_Id || Convert.ToBoolean(Program.CurrentUser.Is_Admin))
                {
                    // ====== تحديث البيانات ======
                    bill.IsDone = true;
                    bill.LastModifiedDate = DateTime.Now;
                    bill.LastActionUserId = Program.CurrentUser.Id;

                    uow.db.SaveChanges();

                    // ====== ServerChange باستخدام Id فقط ======
                    var sc = new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos
                    };
                    ServerChanges.SaveServerChanges(sc);

                    // ====== طباعة الفاتورة ======
                    ReportMaker.ReportFunctions.printSaleBill2(bill);

                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.CannotFinishOrderWrongSession
                    );
                }
            }
        }

        private void btnSplitAgain_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

    }
}
