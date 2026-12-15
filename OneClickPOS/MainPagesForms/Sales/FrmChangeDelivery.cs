using System.Data.Entity.Infrastructure;
using OneClickBusiness.Business;
using OneClickPOS.ReportMaker;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmChangeDelivery : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        string _OrderId = null;
       
        public FrmChangeDelivery(string OrderId)
        {
            this._OrderId = OrderId;

            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load Dropdowns

            cmbFromDeliver.DisplayMember = "Name";
            cmbFromDeliver.ValueMember = "Id";
            cmbFromDeliver.DataSource = dropDownBusiness.LoadDeliveryMen();
            
            cmbToDeliver.DisplayMember = "Name";
            cmbToDeliver.ValueMember = "Id";
            cmbToDeliver.DataSource = dropDownBusiness.LoadDeliveryMen(true);

            #endregion

            var order = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == _OrderId);
            try
            {
                cmbFromDeliver.SelectedValue = order.DeliveryManId;
            }
            catch { }
        }

        private void FrmChangeDelivery_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_SaleBills", "شاشة تغير الديلفري", "فتح", "فتح شاشة تغير الديلفري", null, null, null);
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

        #endregion

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbToDeliver.SelectedValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectDeliveryDriver, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var business = CreateBillBusiness();

                await business.ChangeDeliveryAsync(_OrderId, cmbToDeliver.SelectedValue.ToString());

                this.Close();
            }
            catch (DbUpdateConcurrencyException)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DataConflictTryAgain, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private async void btnSaveAndPrint_Click(object sender, EventArgs e)
        {
            if (cmbToDeliver.SelectedValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectDeliveryDriver, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var business = CreateBillBusiness();

                await business.ChangeDeliveryAsync(_OrderId, cmbToDeliver.SelectedValue.ToString());

                var order = business.GetSaleBillById(_OrderId);

                ReportFunctions.printSaleBill2(order);

                this.Close();
            }
            catch (DbUpdateConcurrencyException)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DataConflictTryAgain, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        #endregion

    }
}
