using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System;
using System.Collections.Generic;
using System.Data.Entity;        // ← ضروري لـ ToListAsync و MaxAsync و FirstOrDefaultAsync
using System.Linq;
using System.Threading.Tasks;    // ← ضروري للـ Task
using System.Windows.Forms;
using OneClickPOS.Data;
using OneClickPOS.Sales;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using OneClickBusiness.DTOS;
using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Sync;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmChoosePaymentMethod : DevExpress.XtraEditors.XtraForm
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private ImportantFunctions d;
        private MoneySafeTransacionsBusiness moneyTrxBus;

        private string _billId { get; set; }
        private tbl_SaleBills _bill { get; set; }
        private bool _isLoading = false; // متغير لمنع تشغيل الأحداث أثناء تحميل البيانات
        private bool _isSaving = false;  // متغير لمنع الضغط المتكرر على زر الحفظ

        // متغيرات النتيجة التي ستعود لشاشة FinishOrder
        public List<BillSafesDTO> ResultSafes { get; set; }
        public bool ResultUseMoneySafe { get; set; }
        public string ResultTreasuryId { get; set; }
        public decimal ResultCashPaid { get; set; }
        public decimal ResultVisaPaid { get; set; }
        public bool ResultIsVisa { get; set; }
        public bool ResultIsCash { get; set; }
        public bool ResultIsCashVisa { get; set; }
        public bool ResultIsMethodsOfPayment { get; set; }
        public int ResultPaymentTypeId { get; set; } = 1; // 1 نقدي، 2 آجل
        public decimal ResultBillPaid { get; set; }
        public decimal ResultBillRest { get; set; }

        public FrmChoosePaymentMethod(string billId)
        {
            InitializeComponent();
            _billId = billId;

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            moneyTrxBus = new MoneySafeTransacionsBusiness(uow);

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            rdbNakdy.CheckedChanged += RdbNakdy_CheckedChanged;
            cbPaymentMethods2.CheckedChanged += CbPaymentMethods2_CheckedChanged;
            this.FormClosing += FrmChoosePaymentMethod_FormClosing;
        }

        private async void FrmChoosePaymentMethod_Load(object sender, EventArgs e)
        {
            _isLoading = true; // بدء التحميل
            try
            {
                d.MoneySafes(ref cmbMoneySafe);

                if (cmbMoneySafe.Items.Count > 0)
                    cmbMoneySafe.SelectedIndex = 0;

                if (Program.currentBranch.MustUseMoneySafeForTrx == true)
                {
                    cmbMoneySafe.Enabled = false;
                    cbUseMoneySafe.Enabled = false;
                    cbUseMoneySafe.Checked = true;
                    if (cmbMoneySafe.Items.Count > 0)
                        cmbMoneySafe.SelectedIndex = 0;
                    cmbMoneySafe.DropDownStyle = ComboBoxStyle.DropDownList;
                }

                await LoadBillDataAsync();

                // تشغيل دالة النقدي لتقفل المدفوع وتساوي الإجمالي افتراضياً
                RdbNakdy_CheckedChanged(null, null);
            }
            finally
            {
                _isLoading = false; // انتهاء التحميل
            }
        }

        private async Task LoadBillDataAsync()
        {
            // تحويل الـ FirstOrDefault إلى FirstOrDefaultAsync
            _bill = await uow.db.tbl_SaleBills.FirstOrDefaultAsync(p => p.Id == _billId);
            if (_bill != null)
            {
                txtFinals.Text = (_bill.FinalValue ?? 0).ToString("0.00");
                txtPaids.Text = (_bill.Paid ?? 0).ToString("0.00");

                // 1. تحديد نقدي أو آجل
                if (_bill.paymentTypeId == 2)
                {
                    rdbAagel.Checked = true;
                    txtPaids.ReadOnly = false;
                }
                else
                {
                    rdbNakdy.Checked = true;
                    txtPaids.ReadOnly = true;
                }

                // 2. جلب حركات الخزائن للفاتورة لتحديد الخزنة المسجلة مسبقاً (تحويل لـ ToListAsync)
                var safeTrxs = await uow.db.tbl_MoneySafeTrxs
                    .Where(p => p.BillId == _bill.Id && p.IsDeleted != true)
                    .ToListAsync();

                if (safeTrxs.Count > 1)
                {
                    cbPaymentMethods2.Checked = true;
                    ResultSafes = safeTrxs.Select(p => new BillSafesDTO { SafeId = p.SafeId, Value = p.MoneyIn ?? 0 }).ToList();
                    ResultIsMethodsOfPayment = true;
                }
                else if (safeTrxs.Count == 1)
                {
                    var safeTrx = safeTrxs.First();
                    cbUseMoneySafe.Checked = true;
                    cmbMoneySafe.SelectedValue = safeTrx.SafeId;

                    if (safeTrx.SafeId == Program.Machine?.DefaultMainSafeId)
                        rdbMainSafe.Checked = true;
                    else if (safeTrx.SafeId == Program.Machine?.DefaultInstaSafeId)
                        rdbInsta.Checked = true;
                    else if (safeTrx.SafeId == Program.Machine?.DefaultVodafoneCashSafeId)
                        rdbVodaCash.Checked = true;
                    else
                        rdbMainSafe_CheckedChanged(null, null);
                }
                else
                {
                    rdbMainSafe.Checked = true;
                }
            }
        }

        private void FrmChoosePaymentMethod_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.None)
                this.DialogResult = DialogResult.Cancel;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void RdbNakdy_CheckedChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;

            if (rdbNakdy.Checked)
            {
                txtPaids.ReadOnly = true;
                txtPaids.Text = txtFinals.Text; // النقدي = الإجمالي
            }
            else if (rdbAagel.Checked)
            {
                txtPaids.ReadOnly = false; // فتح الحقل ليتمكن من كتابة 50 بدل 100
                txtPaids.Focus();
            }
        }

        private void CbPaymentMethods2_CheckedChanged(object sender, EventArgs e)
        {



        }

        private void SetSafeFromRadio(RadioButton rdb, string safeId)
        {
            if (Program.currentBranch.MustUseMoneySafeForTrx == true && rdb.Checked == true)
            {
                cmbMoneySafe.SelectedValue = safeId;
                cmbMoneySafe.Enabled = false;
            }
        }

        private void rdbMainSafe_CheckedChanged(object sender, EventArgs e)
            => SetSafeFromRadio(rdbMainSafe, Program.Machine?.DefaultMainSafeId);

        private void rdbInstaSafe_CheckedChanged(object sender, EventArgs e)
            => SetSafeFromRadio(rdbInsta, Program.Machine?.DefaultInstaSafeId);

        private void rdbVodafoneCashSafe_CheckedChanged(object sender, EventArgs e)
            => SetSafeFromRadio(rdbVodaCash, Program.Machine?.DefaultVodafoneCashSafeId);

        private void cbPaymentMethods_CheckedChanged(object sender, EventArgs e)
        {
            if (cbPaymentMethods2.Checked)
            {
                cbUseMoneySafe.Checked = false;
            }
            else
            {
                if ((Program.currentBranch.MustUseMoneySafeForTrx ?? false) == true)
                {
                    cbUseMoneySafe.Checked = true;
                }
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            // منع الضغط المتكرر على الزر
            if (_isSaving) return;

            if (_bill == null) { this.DialogResult = DialogResult.Cancel; this.Close(); return; }

            _isSaving = true;
            btnSave.Enabled = false;

            DbContextTransaction transaction = null;
            try
            {
                decimal finalValue = _bill.FinalValue ?? 0;
                var serverChanges = new List<ServerChangeDTO>();

                if (cbUseMoneySafe.Checked && cmbMoneySafe.SelectedValue == null)
                {
                    MessageBox.Show(Messages.SelectSafe, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPaids.Text, out decimal paidValue))
                {
                    MessageBox.Show(Messages.EnterValidPaidAmount, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // بدء المعاملة (Transaction)
                transaction = uow.db.Database.BeginTransaction();

                // ==========================================
                // 1. تحديد نوع الدفع وقيمة المدفوع
                // ==========================================

                if (cbPaymentMethods2.Checked)
                {
                    using (var frmMultiSafe = new frmPaymentMethodsNew(_bill.FinalValue ?? 0, _bill.Id, false, true))
                    {
                        frmMultiSafe.ShowDialog();

                        if (frmMultiSafe.safes != null && frmMultiSafe.safes.Count > 0)
                        {
                            // استلام الخزائن المختارة
                            ResultSafes = frmMultiSafe.safes;
                            ResultCashPaid = frmMultiSafe.CashPaid ?? 0;
                            ResultIsMethodsOfPayment = true;
                            ResultUseMoneySafe = false;

                            // ✅ إظهار إجمالي المبلغ المدفوع في الخزائن بدلاً من إغلاق الشاشة
                            txtPaids.Text = ResultSafes.Sum(p => p.Value).ToString("0.00");
                            txtPaids.ReadOnly = true;

                            // التأكد من أن النقدي (Cash) غير مفعّل لتفادي التداخل
                            cbUseMoneySafe.Checked = false;
                        }
                        else
                        {
                            // لو لم يختر أي خزنة، إلغاء التحديد
                            cbPaymentMethods2.Checked = false;
                            txtPaids.ReadOnly = false;
                        }
                    }
                }
                else
                {
                    // إعادة الحالة إذا تم إلغاء التحديد
                    ResultSafes = null;
                    ResultIsMethodsOfPayment = false;
                    RdbNakdy_CheckedChanged(null, null); // إعادة ضبط حقل المدفوع
                }


                if (rdbNakdy.Checked)
                {
                    ResultPaymentTypeId = 1; // نقدي
                    if (ResultIsMethodsOfPayment && ResultSafes != null && ResultSafes.Count > 0)
                    {
                        paidValue = ResultSafes.Sum(p => p.Value);
                    }
                    else
                    {
                        paidValue = finalValue;
                    }
                    ResultBillPaid = paidValue;
                    ResultBillRest = finalValue - paidValue;
                }
                else // الآجل
                {
                    ResultPaymentTypeId = 2; // آجل
                    if (ResultIsMethodsOfPayment && ResultSafes != null && ResultSafes.Count > 0)
                    {
                        paidValue = ResultSafes.Sum(p => p.Value);
                    }
                    ResultBillPaid = paidValue;
                    ResultBillRest = finalValue - paidValue;
                }

                // ==========================================
                // 2. جلب الخزائن القديمة (لو "أكثر من خزنة" ولم يتم تعديلها)
                // ==========================================
                if (cbPaymentMethods2.Checked && (ResultSafes == null || ResultSafes.Count == 0))
                {
                    ResultSafes = await uow.db.tbl_MoneySafeTrxs
                        .Where(p => p.BillId == _bill.Id && p.IsDeleted != true)
                        .Select(p => new BillSafesDTO { SafeId = p.SafeId, Value = p.MoneyIn ?? 0 })
                        .ToListAsync();
                    ResultIsMethodsOfPayment = true;
                    ResultUseMoneySafe = false;
                    ResultCashPaid = 0;
                }

                // ==========================================
                // 3. مسح الخزائن القديمة دائماً قبل الحفظ
                // ==========================================
                var oldSafes = await uow.db.tbl_MoneySafeTrxs
                    .Where(p => p.IsDeleted != true && p.BillId == _bill.Id)
                    .ToListAsync();

                foreach (var trx in oldSafes)
                {
                    trx.IsPermanentlyDeleted = true;
                    trx.IsDeleted = true;
                    trx.LastModifiedDate = DateTime.Now;
                    trx.LastActionUserId = Program.CurrentUser.Id;

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_MoneySafeTrxs",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });
                }

                // ==========================================
                // 4. جلب اسم العميل
                // ==========================================
                string clientName = "نقدي";
                if (_bill.Client_Id != null)
                {
                    clientName = await uow.db.tbl_clients
                        .Where(c => c.Id == _bill.Client_Id)
                        .Select(c => c.client_name)
                        .FirstOrDefaultAsync();
                }
                string safeNotes = $"سداد الفاتورة رقم {_bill.Count} الخاصة بالعميل {clientName} من الخزينة مباشرة";

                // ==========================================
                // 5. تجهيز قائمة الخزائن الجديدة للحفظ
                // ==========================================
                if (cbUseMoneySafe.Checked && cmbMoneySafe.SelectedValue != null)
                {
                    // حالة الخزنة الواحدة: نقرأها من الـ ComboBox
                    ResultUseMoneySafe = true;
                    ResultTreasuryId = cmbMoneySafe.SelectedValue.ToString();

                    ResultSafes = new List<BillSafesDTO>
                    {
                        new BillSafesDTO { SafeId = ResultTreasuryId, Value = paidValue }
                    };
                }
                else if (cbPaymentMethods2.Checked && ResultIsMethodsOfPayment && ResultSafes != null && ResultSafes.Count > 0)
                {
                    // حالة أكثر من خزنة: القائمة جاهزة من frmPaymentMethodsNew
                    ResultUseMoneySafe = true;
                }
                else if (!ResultIsMethodsOfPayment)
                {
                    // حالة النقدي العادي (بدون خزائن)
                    ResultUseMoneySafe = false;
                    ResultCashPaid = paidValue;
                    ResultIsCash = true;
                }

                // ==========================================
                // 6. حفظ الخزائن الجديدة
                // ==========================================
                if (ResultUseMoneySafe && ResultSafes != null && ResultSafes.Count > 0)
                {
                    foreach (var safe in ResultSafes)
                    {
                        if (safe.Value > 0)
                        {
                            await moneyTrxBus.AddMoneySafeTransactionBillAsync(
                                uow.db,
                                null,
                                new MoneySafesTrxsBillDto()
                                {
                                    BillId = _bill.Id,
                                    CasherMachineId = Program.Machine.Id,
                                    SafeId = safe.SafeId,
                                    ConstraintId = "1",
                                    Date = DateTime.Now,
                                    MoneyIn = safe.Value,
                                    MoneyOut = 0,
                                    Notes = safeNotes,
                                    SessionId = Program.Session_Id,
                                    UserId = Program.CurrentUser.Id
                                },
                                serverChanges);
                        }
                    }
                }

                // ==========================================
                // 7. الحفظ وتأكيد المعاملة
                // ==========================================
                await uow.db.SaveChangesAsync();
                transaction.Commit();

                foreach (var sc in serverChanges)
                    ServerChanges.SaveServerChanges(sc);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                // التراجع عن المعاملة في حالة الخطأ
                try
                {
                    transaction?.Rollback();
                }
                catch { /* تجاهل */ }

                MessageBox.Show(string.Format(Messages.ErrorSavingPaymentMethod, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                transaction?.Dispose();
                _isSaving = false;
                btnSave.Enabled = true;
            }
        }

        private void panelTotals_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}