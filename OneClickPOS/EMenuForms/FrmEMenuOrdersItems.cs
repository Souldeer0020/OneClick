using Extension;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickData.Extentions;
using OneClickPOS.Data;
using OneClickPOS.Data.EMenuData.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.EMenuForms
{
    public partial class FrmEMenuOrdersItems : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        OrderServices orderSer = new OrderServices();
        Data.EMenuData.Business.OrdersBusiness orderBus;
       

        Order order;
        List<OrderItem> items;
        string storeId;

        public FrmEMenuOrdersItems(Order order, string storeId)
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            this.order = order;
            this.storeId = storeId;
            orderBus = new Data.EMenuData.Business.OrdersBusiness(uow);
            LoadOrderItems();
        }

        private async void LoadOrderItems()
        {
            lblBillNo.Text = order.rowNo.ToString();
            lblClient.Text = order.fullName;
            lblBillTime.Text = order.orderDate.ToString("yyyy/MM/dd  hh:mm aa");
            lblClientPhone1.Text = order.mobile;
            lblClientPhone2.Text = order.mobile2;
            lblFinal.Text = (order.orderTotal).removeZerosToStr();

            if (order.orderTypeId == 1) // في حالة الدليفري
            {
                lblGovernment.Text = order.government_Ar;
                lblCity.Text = order.city_Ar;
                lblAddress.Text = order.address;
                lblOrderType.Text = Messages.Delivery;
            }
            else if (order.orderTypeId == 2) // حالة السيارة
            {
                label6.Text = Messages.CarType;
                lblGovernment.Text = order.carType;

                label9.Text = Messages.CarColor;
                lblCity.Text = order.carColor;

                lblAddress.Visible = label3.Visible = false;
                lblOrderType.Text = Messages.ByCar;
            }
            else if (order.orderTypeId == 3) // حالة التيك اوي
            {
                lblGovernment.Visible = label6.Visible = false;
                lblCity.Visible = label9.Visible = false;
                lblAddress.Visible = label3.Visible = false;
                lblOrderType.Text = Messages.Takeaway;
            }
            else if (order.orderTypeId == 4) // في حالة الصالة
            {
                label6.Text = Messages.TableNumber;
                lblGovernment.Text = order.tableNumber;

                lblCity.Visible = label9.Visible = false;
                lblAddress.Visible = label3.Visible = false;
                lblOrderType.Text = Messages.Hall;
            }


            items = (await orderSer.GetOrderItems(order.id) as List<OrderItem>) ?? new List<OrderItem>();
            dataGridView1.Rows.Clear();
            foreach (var item in items)
            {
                dataGridView1.Rows.Add(item.id, item.itemId, items.IndexOf(item) + 1, item.name, item.quantity, item.price, item.total);
            }

            if (order != null)
            {
                if (order.orderStatusId == 1)
                {
                    btnReceive.Visible = true;
                    btnCancel.Visible = true;
                    btnDeliver.Visible = false;
                    btnComplete.Visible = false;
                }
                else if (order.orderStatusId == 2)
                {
                    btnReceive.Visible = false;
                    btnCancel.Visible = false;
                    btnDeliver.Visible = true;
                    btnComplete.Visible = true;
                }
                else if (order.orderStatusId == 3)
                {
                    btnReceive.Visible = false;
                    btnCancel.Visible = false;
                    btnDeliver.Visible = false;
                    btnComplete.Visible = true;
                }
                else if (order.orderStatusId == 5 || order.orderStatusId == 4)
                {
                    btnReceive.Visible = false;
                    btnCancel.Visible = false;
                    btnDeliver.Visible = false;
                    btnComplete.Visible = false;
                }
                flowLayoutPanel1.Width = flowLayoutPanel1.Controls.OfType<Button>().Where(p => p.Visible == true).Count() * 170;
                flowLayoutPanel1.Location =new System.Drawing.Point((this.Width / 2) - (flowLayoutPanel1.Width / 2), flowLayoutPanel1.Location.Y);
            }
        }

        private async void btnReceive_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                picLoading.Visible = true;
                flowLayoutPanel1.Visible = false;
                int id = Convert.ToInt32(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[Id.Name].Value);
                if (order != null)
                {
                    decimal? cost = null;
                    string tableId = null;
                    string captinId = null;
                    List<OrderItem> items = (await orderSer.GetOrderItems(order.id) as List<OrderItem>) ?? new List<OrderItem>();
                    if (order.orderTypeId == 1)
                    {
                        var frm = new FrmDeliveryCost();
                        frm.ShowDialog();
                        cost = frm.deliveryCost;
                        frm.Dispose();
                    }
                    else if (order.orderTypeId == 4)
                    {
                        var frm = new FrmCompleteSalaOrder();
                        frm.ShowDialog();
                        tableId = frm.TableId;
                        captinId = frm.CaptinId;
                        frm.Dispose();
                    }

                    if (order.orderTypeId == 1 && cost <= 0)
                        return;

                    if (order.orderStatusId == 4 && (tableId == null || captinId == null))
                        return;

                    bool done = await orderBus.ReceiveOrderAsync(order, items, cost, storeId, tableId, captinId);
                }
                picLoading.Visible = false;
                flowLayoutPanel1.Visible = true;
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoOrderSelectedToViewDetails);
            }
        }

        private async void btnCancel_Click(object sender, EventArgs e)
        {
            if (order != null)
            {
                var frm = new FrmRefuseOrderReason();
                frm.ShowDialog();
                if (!string.IsNullOrEmpty(frm.reason))
                {
                    picLoading.Visible = true;
                    flowLayoutPanel1.Visible = false;
                    bool done = await orderBus.CancelOrder(order.id, frm.reason);
                    if (done)
                    {
                        this.Close();
                    }
                    picLoading.Visible = false;
                    flowLayoutPanel1.Visible = true;
                }
            }
        }

        private async void btnDeliver_Click(object sender, EventArgs e)
        {
            if (order != null)
            {
                picLoading.Visible = true;
                flowLayoutPanel1.Visible = false;
                bool done = await orderBus.DeliverOrder(order.id);
                if (done)
                {
                    this.Close();
                }
                picLoading.Visible = false;
                flowLayoutPanel1.Visible = true;
            }
        }

        private async void btnComplete_Click(object sender, EventArgs e)
        {
            if (order != null)
            {
                picLoading.Visible = true;
                flowLayoutPanel1.Visible = false;
                bool done = await orderBus.CompleteOrder(order.id);
                if (done)
                {
                    this.Close();
                }
                picLoading.Visible = false;
                flowLayoutPanel1.Visible = true;
            }
        }
        
    }
}
