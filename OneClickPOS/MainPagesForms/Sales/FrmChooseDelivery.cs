using OneClickBusiness.Business;
using OneClickPOS.ReportMaker;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using System.Linq;
using System.Threading.Tasks;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmChooseDelivery : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        string _OrderId = null;
        bool PrintBill;
        string locale = Program.currentBranch.Locale;

        public FrmChooseDelivery(string OrderId, bool printBill)
        {
            PrintBill = printBill;
            this._OrderId = OrderId;

            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            cmbDeliver.DisplayMember = "Name";
            cmbDeliver.ValueMember = "Id";
            cmbDeliver.DataSource = dropDownBusiness.LoadDeliveryMen(true);

            #endregion

            if (locale == "سعودي")
            {
                this.Text = "تحديد سائق التوصيل";
                label1.Text = "تحديد سائق التوصيل";
            }
            else
            {
                this.Text = Messages.SelectDelivery;
                label1.Text = Messages.SelectDelivery;
            }

            this.Load += (s, e) => LoadExistingDeliveryMan();

            // ✅ منع الإغلاق بـ X بدون تأكيد
            this.FormClosing += FrmChooseDelivery_FormClosing;
        }

        #region Methods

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

        private void LoadExistingDeliveryMan()
        {
            try
            {
                var bill = uow.db.tbl_SaleBills.FirstOrDefault(x => x.Id == _OrderId);

                if (bill != null && bill.DeliveryManId != null)
                {
                    for (int i = 0; i < cmbDeliver.Items.Count; i++)
                    {
                        dynamic item = cmbDeliver.Items[i];
                        if (item.Id != null && item.Id.ToString() == bill.DeliveryManId.ToString())
                        {
                            cmbDeliver.SelectedIndex = i;
                            return;
                        }
                    }
                }

                cmbDeliver.SelectedIndex = -1;
            }
            catch
            {
                cmbDeliver.SelectedIndex = -1;
            }
        }

        // ✅ حدث الإغلاق - لو ضغط X يرجع Cancel
        private void FrmChooseDelivery_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.None)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        #endregion

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (Program.Session_Id == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.MustOpenShiftFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbDeliver.SelectedValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(locale == "مصري" ? "قم باختيار طيار" : Messages.SelectDeliveryDriver, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var bus = CreateBillBusiness();

                var updatedOrder = await bus.AssignDeliveryToOrderAsync(
                    _OrderId,
                    cmbDeliver.SelectedValue.ToString(),
                    Program.Session_Id,
                    Program.Casher_Id
                );

                if (updatedOrder != null && updatedOrder.EMenuBillId != null && Program.EMenuToken != null)
                {
                    var orderSer = new Data.EMenuData.OrderServices();
                    await orderSer.DeliverOrder(updatedOrder.EMenuBillId.Value);
                }

                if (PrintBill && updatedOrder != null)
                {
                    this.Hide();
                    ReportFunctions.printSaleBill2(updatedOrder);
                }

                // ✅ نجاح العملية
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DataConflictTryAgain, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        private void FrmChooseDelivery_Load(object sender, EventArgs e)
        {

        }
    }
}