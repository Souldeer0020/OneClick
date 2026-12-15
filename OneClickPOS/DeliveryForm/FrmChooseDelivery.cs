
using One_Click.ReportMaker;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickData;
using OneClickData.Models;
using OneClickPOS;
using OneClickPOS.Data;
using OneClickPOS.ReportMaker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.DeliveryForm
{
    public partial class FrmChooseDelivery : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        string _OrderId = null;
        bool PrintBill;

        public FrmChooseDelivery(string OrderId ,bool printBill)
        {
            PrintBill = printBill;
            this._OrderId = OrderId;

            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);


            cmbDeliver.DisplayMember = "de_name";
            cmbDeliver.ValueMember = "Id";
            cmbDeliver.DataSource = dropDownBusiness.LoadDeliveryMen();
        }
        

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Program.Session_Id != null)
            {
                if (cmbDeliver.SelectedValue != null)
                {
                    var order = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == _OrderId);
                    order.DeliveryManId = cmbDeliver.SelectedValue.ToString();
                    order.Session_Id = Program.Session_Id;
                    var timespan = DateTime.Now.Subtract(order.Date);
                    if (timespan.Days > 0)
                        order.TableTime = $" {timespan.Hours + (timespan.Days * 24)} : {timespan.Minutes}";
                    else
                        order.TableTime = $" {timespan.Hours} : {timespan.Minutes}";

                    order.Date = DateTime.Now;
                    order.IsDone = true;
                    if (uow.db.SaveChanges() > 0 && PrintBill)
                    {
                        this.Hide();
                        uow.db.SaveChanges();
                        d.InsertIntoLog("tbl_SaleBills", "تحديد الدليفري", "تحديد الدليفري", "تحديد الدليفري رقم" + order.Count, null, null, order.Id);
                        ReportFunctions.printSaleBill2(order);
                        //printSaleBill(order);
                        this.Close();
                    }
                    else
                    {
                        uow.db.SaveChanges();
                        this.Close();
                    }

                    if (order.EMenuBillId != null && Program.EMenuToken != null)
                    {
                        OrderServices orderSer = new OrderServices();
                        orderSer.DeliverOrder(order.EMenuBillId.Value);
                    }
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PleaseSelectDeliveryDriver, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.OpenShiftFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
