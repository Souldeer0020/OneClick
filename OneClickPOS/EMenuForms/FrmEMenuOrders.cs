using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using OneClickPOS.Data.EMenuData.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.EMenuForms
{
    public partial class FrmEMenuOrders : Form
    {

        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        Data.EMenuData.Business.OrdersBusiness orderBus;
        OrderServices orderSer = new OrderServices();
    
        
        List<Order> orders;
        string storeId = null;
        public FrmEMenuOrders(string storeId)
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            orderBus = new Data.EMenuData.Business.OrdersBusiness(uow);
            this.storeId = storeId;
            picLoading.BackColor = Color.Transparent;
            cmbOrderStatus.SelectedIndex = 1;
            LoadOrders();
        }

        private async void LoadOrders(int? status = null)
        {
            if (status == null)
                orders = (await orderSer.GetMyOrders(Program.EMenuSerial) as List<Order>) ?? new List<Order>();

            status = cmbOrderStatus.SelectedIndex;
            dataGridView1.Rows.Clear();
            foreach (var item in orders.Where(p => status == null || status == 0 || p.orderStatusId == status).OrderByDescending(p => p.rowNo))
            {
                string type = item.orderTypeId == 3 ? Messages.Takeaway : item.orderTypeId == 1 ? Messages.Delivery : item.orderTypeId == 4 ? Messages.Hall : Messages.ByCar;
                dataGridView1.Rows.Add(item.id, item.rowNo, type, item.orderTotal, item.orderDate.ToString("yyyy-MM-dd"), item.orderDate.ToString("hh:mm tt"), item.fullName, item.address, item.orderStatusName_Ar, item.tableNumber, item.carType, item.carColor, item.carNo, item.orderStatusId);
                if (item.orderStatusId == 2) // الطلبات المستلمة
                {
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.BackColor = Color.Teal;
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.ForeColor = Color.White;
                }
                else if (item.orderStatusId == 5) // الطلبات المرفوضة
                {
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.BackColor = Color.Red;
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.ForeColor = Color.White;
                }
                else if (item.orderStatusId == 3) // الطلبات المسلمة لعامل التوصيل
                {
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 128, 0);
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.ForeColor = Color.White;
                }
                else if (item.orderStatusId == 4) // الطلبات المكتملة
                {
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.BackColor = Color.FromArgb(255, 0, 102, 204);
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.ForeColor = Color.White;
                }
            }

             
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[Id.Name].Value);
                new FrmEMenuOrdersItems(orders.FirstOrDefault(p => p.id == id), storeId).ShowDialog();
                LoadOrders();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoOrderSelectedForDetails);
            }
        }

        private async void btnReceive_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                picLoading.Visible = true;
                flowLayoutPanel1.Visible = false;
                int id = Convert.ToInt32(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[Id.Name].Value);
                Order order = orders.FirstOrDefault(p => p.id == id);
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
                    else if(order.orderTypeId == 4)
                    {
                        var frm = new FrmCompleteSalaOrder();
                        frm.ShowDialog();
                        tableId = frm.TableId;
                        captinId = frm.CaptinId;
                        frm.Dispose();
                    }

                      

                    if (order.orderStatusId == 4 && (tableId == null || captinId == null))
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.TableAndCaptainNotSelected);
                        picLoading.Visible = false;
                        flowLayoutPanel1.Visible = true;
                        return;
                    }

                    bool done = await orderBus.ReceiveOrderAsync(order, items, cost, storeId, tableId, captinId);
                    if (done)
                    {
                        LoadOrders();
                    }

                }
                picLoading.Visible = false;
                flowLayoutPanel1.Visible = true;
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoOrderSelectedForDetails);
            }
        }

        private async void btnCancel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[Id.Name].Value);
                Order order = orders.FirstOrDefault(p => p.id == id);
                if (order != null)
                {
                    picLoading.Visible = true;
                    flowLayoutPanel1.Visible = false;
                    var frm = new FrmRefuseOrderReason();
                    frm.ShowDialog();
                    if (!string.IsNullOrEmpty(frm.reason))
                    {
                        bool done = await orderBus.CancelOrder(order.id, frm.reason);
                        if (done)
                        {
                            LoadOrders();
                        }
                    }
                    picLoading.Visible = false;
                    flowLayoutPanel1.Visible = true;
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoOrderSelectedForDetails);
            }
        }

        private async void btnDeliver_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[Id.Name].Value);
                Order order = orders.FirstOrDefault(p => p.id == id);
                if (order != null)
                {
                    picLoading.Visible = true;
                    flowLayoutPanel1.Visible = false;
                    bool done = await orderBus.DeliverOrder(order.id);
                    if (done)
                    {
                        LoadOrders();
                    }
                    picLoading.Visible = false;
                    flowLayoutPanel1.Visible = true;
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoOrderSelectedForDetails);
            }
        }

        private async void btnComplete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[Id.Name].Value);
                Order order = orders.FirstOrDefault(p => p.id == id);
                if (order != null)
                {
                    picLoading.Visible = true;
                    flowLayoutPanel1.Visible = false;
                    bool done = await orderBus.CompleteOrder(order.id);
                    if (done)
                    {
                        LoadOrders();
                    }
                    picLoading.Visible = false;
                    flowLayoutPanel1.Visible = true;
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoOrderSelectedForDetails);
            }
        }

        private void dataGridView1_CurrentCellChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int statusId = Convert.ToInt32(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[Id.Name].Value);
                if (statusId == 2) // الطلبات المستلمة
                {
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.BackColor = Color.Teal;
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.ForeColor = Color.White;
                }
                else if (statusId == 5) // الطلبات المرفوضة
                {
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.BackColor = Color.Red;
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.ForeColor = Color.White;
                }
                else if (statusId == 3) // الطلبات المسلمة لعامل التوصيل
                {
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 128, 0);
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.ForeColor = Color.White;
                }
                else if (statusId == 4) // الطلبات المكتملة
                {
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.BackColor = Color.FromArgb(255, 0, 102, 204);
                    dataGridView1.Rows[dataGridView1.RowCount - 1].DefaultCellStyle.ForeColor = Color.White;
                }
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[Id.Name].Value);
                Order order = orders.FirstOrDefault(p => p.id == id);
                if (order != null)
                {
                    if (order.orderStatusId == 1)
                    {
                        btnDetails.Visible = true;
                        btnReceive.Visible = true;
                        btnCancel.Visible = true;
                        btnDeliver.Visible = false;
                        btnComplete.Visible = false;
                    }
                    else if (order.orderStatusId == 2)
                    {
                        btnDetails.Visible = true;
                        btnReceive.Visible = false;
                        btnCancel.Visible = false;
                        btnDeliver.Visible = true;
                        btnComplete.Visible = true;
                    }
                    else if (order.orderStatusId == 3)
                    {
                        btnDetails.Visible = true;
                        btnReceive.Visible = false;
                        btnCancel.Visible = false;
                        btnDeliver.Visible = false;
                        btnComplete.Visible = true;
                    }
                    else if (order.orderStatusId == 5 || order.orderStatusId == 4)
                    {
                        btnDetails.Visible = true;
                        btnReceive.Visible = false;
                        btnCancel.Visible = false;
                        btnDeliver.Visible = false;
                        btnComplete.Visible = false;
                    }
                    flowLayoutPanel1.Width = flowLayoutPanel1.Controls.OfType<Button>().Where(p => p.Visible == true).Count() * 170;
                    flowLayoutPanel1.Location = new System.Drawing.Point((this.Width / 2) - (flowLayoutPanel1.Width / 2), flowLayoutPanel1.Location.Y);
                }
            }
        }

        private void cmbOrderStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (orders != null && orders.Count > 0)
            LoadOrders(cmbOrderStatus.SelectedIndex);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }
    }
}
