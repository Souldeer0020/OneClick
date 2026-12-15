using System.Collections.Generic;
using OneClickPOS.MainPagesForms;
using OneClickBusiness.Business;
using OneClickPOS.ReportMaker;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System.Drawing;
using System.Data;
using System.Linq;
using System.IO;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.PlayStation
{
    public partial class FrmRoomsViewer : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        tbl_SaleBills ChangedTableBill = null;
        tbl_SaleBills SelectedTableBill = null;
        string imagePath = Directory.GetCurrentDirectory() + "/Images/";
        bool fromSaleScreen = false;
        public string selectedOrderId = null;
        public string selectedTableId = null;
        public string selectedTableCategoryId = null;
        public string _billId = null;

        public FrmRoomsViewer(bool fromSaleScreen = false)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            pnlDeviceOptions.BackColor = ImportantFunctions.color;
            PnlPersonCount.BackColor = ImportantFunctions.color;
            pnlChangTable.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;
            this.fromSaleScreen = fromSaleScreen;
            
            if (Program.currentBranch.Id != 0)
            {
                int BranchId = (Program.currentBranch.Id);
                cmbTableCategories.DisplayMember = "Name";
                cmbTableCategories.ValueMember = "Id";
                cmbTableCategories.DataSource = uow.db.Rooms.Where(p => p.BranchId == BranchId && p.IsDeleted != true).OrderBy(p => p.No).Select(x => new { x.Id, x.Name }).ToList();
            }
            else
            {
                cmbTableCategories.DataSource = null;
                cmbTableCategories.SelectedIndex = -1;
            }

            if(uow.db.Rooms.Where(p => p.BranchId == Program.currentBranch.Id && p.IsDeleted != true).Count() > 0)
            cmbTableCategories.SelectedIndex = 0;

            var CategoryId = (cmbTableCategories.SelectedValue?.ToString());
            int TableCount = uow.db.RoomDevices.Where(p=>p.RoomId == CategoryId).Count();
            lblAllTables.Text = TableCount.ToString();
            int AvailableTableCount = uow.db.RoomDevices.Where(p => p.RoomId == CategoryId).Where(p => true == !uow.db.tbl_SaleBills.Where(q => q.IsDeleted != true && q.is_refund != true && q.IsDone != true).Any(q => q.DeviceId == p.Id)).Count();
            lblAvailable.Text = AvailableTableCount.ToString();
            int UnAvailableTableCount = uow.db.RoomDevices.Where(p => p.RoomId == CategoryId).Where(p => false == !uow.db.tbl_SaleBills.Where(q => q.IsDeleted != true && q.is_refund != true && q.IsDone != true).Any(q => q.DeviceId == p.Id)).Count();
            lblUnAvailable.Text = UnAvailableTableCount.ToString();
        }

        private void frmTablesViewer_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_Tables", "عارض الطاولات", "فتح", "فتح شاشة عارض الطاولات", null, null, null);
        }

        #region Methods

        public async Task GetCurrent()
        {
            #region Clear Panel

            var panels = flowLayoutPanel1.Controls.OfType<Panel>().Where(p => p.Visible).ToList();

            flowLayoutPanel1.Visible = false;

            foreach (var item in panels)
            {
                flowLayoutPanel1.Controls.Remove(item);
                item.Dispose();
            }

            #endregion

            string categoryId = cmbTableCategories.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(categoryId))
                return;

            var bus = CreatePlayStatyionBusiness();

            var devices = await bus.GetRoomDevicesViewerAsync(categoryId, Program.currentBranch.Id);

            #region Template

            var pnlTableTemplate = flowLayoutPanel1.Controls.OfType<Panel>().FirstOrDefault(p => p.Tag?.ToString().Contains("Table") == true);

            if (pnlTableTemplate == null)
                return;

            #endregion

            foreach (var item in devices)
            {
                Panel mainPanel = new Panel
                {
                    AccessibleName = item.DeviceId,
                    Size = pnlTableTemplate.Size,
                    Font = pnlTableTemplate.Font,
                    BackColor = item.HasActiveBill ? Color.Orange : pnlTableTemplate.BackColor,
                    Visible = true
                };

                #region Header

                var pnlHeaderTemplate = pnlTableTemplate.Controls.OfType<Panel>().FirstOrDefault(p => p.Tag?.ToString().Contains("pnlheader") == true);

                if (pnlHeaderTemplate != null)
                {
                    Panel pnlHeaderNew = new Panel
                    {
                        Dock = pnlHeaderTemplate.Dock,
                        Size = pnlHeaderTemplate.Size,
                        Font = pnlHeaderTemplate.Font,
                        Tag = pnlHeaderTemplate.Tag,
                        BackColor = pnlHeaderTemplate.BackColor
                    };

                    var lblTableNameTemplate =pnlHeaderTemplate.Controls.OfType<Label>().FirstOrDefault(p => p.Tag?.ToString().Contains("lblTableNo") == true);

                    if (lblTableNameTemplate != null)
                    {
                        Label lblTableNameNew = new Label
                        {
                            Dock = lblTableNameTemplate.Dock,
                            Font = lblTableNameTemplate.Font,
                            TextAlign = lblTableNameTemplate.TextAlign,
                            Tag = lblTableNameTemplate.Tag,
                            ForeColor = lblTableNameTemplate.ForeColor,
                            BackColor = lblTableNameTemplate.BackColor,
                            Text = $" [{item.DeviceNo}] " + $"{(string.IsNullOrEmpty(item.DeviceName) ? "" : " - " + item.DeviceName)}"
                        };

                        pnlHeaderNew.Controls.Add(lblTableNameNew);
                    }

                    mainPanel.Controls.Add(pnlHeaderNew);
                }

                #endregion

                #region Bill Status

                var lblBillStatusTemplate =pnlTableTemplate.Controls.OfType<Label>().FirstOrDefault(p => p.Tag?.ToString().Contains("status") == true);

                Label lblBillStatusNew = new Label
                {
                    Location = lblBillStatusTemplate?.Location ?? new Point(0, 0),
                    Font = lblBillStatusTemplate?.Font ?? this.Font,
                    Size = lblBillStatusTemplate?.Size ?? new Size(50, 20),
                    Text = lblBillStatusTemplate?.Text ?? "",
                    Tag = lblBillStatusTemplate?.Tag,
                    Visible = item.Printed
                };

                mainPanel.Controls.Add(lblBillStatusNew);

                #endregion

                #region Time

                var lblBillTimeTemplate =pnlTableTemplate.Controls.OfType<Label>().FirstOrDefault(p => p.Tag?.ToString().Contains("time") == true);

                Label lblBillTimeNew = new Label
                {
                    Location = lblBillTimeTemplate?.Location ?? new Point(0, 0),
                    Font = lblBillTimeTemplate?.Font ?? this.Font,
                    Size = lblBillTimeTemplate?.Size ?? new Size(50, 20),
                    Text = item.HasActiveBill ? $" {item.Minutes} : {item.Hours} " : "",
                    Tag = lblBillTimeTemplate?.Tag,
                    Visible = true
                };

                mainPanel.Controls.Add(lblBillTimeNew);

                #endregion

                #region Image

                var picTemplate = pnlTableTemplate.Controls.OfType<PictureBox>().FirstOrDefault(p => p.Tag?.ToString().Contains("TableImage") == true);

                Image tableImage = OneClickPOS.Properties.Resources.icons8_playstation_100__1_;

                if (!string.IsNullOrEmpty(item.ImagePath))
                {
                    string fullPath = Path.Combine(imagePath, item.ImagePath);

                    if (File.Exists(fullPath))
                    {
                        using (var stream = new MemoryStream(File.ReadAllBytes(fullPath)))
                        {
                            tableImage = Image.FromStream(stream);
                        }
                    }
                }

                PictureBox picNew = new PictureBox
                {
                    Location = picTemplate?.Location ?? new Point(0, 0),
                    Size = picTemplate?.Size ?? new Size(50, 50),
                    SizeMode = picTemplate?.SizeMode ?? PictureBoxSizeMode.StretchImage,
                    Image = tableImage,
                    Tag = picTemplate?.Tag,
                    Visible = true
                };

                mainPanel.Controls.Add(picNew);

                #endregion

                #region Buttons

                var btnTakeTemplate = pnlTableTemplate.Controls.OfType<Button>().FirstOrDefault(p => p.Tag?.ToString().Contains("TakeOrder") == true);

                if (btnTakeTemplate != null)
                {
                    Button btnTake = new Button
                    {
                        Size = btnTakeTemplate.Size,
                        Location = btnTakeTemplate.Location,
                        BackColor =  item.HasActiveBill ? Color.Black : Color.Beige,
                        ForeColor = item.HasActiveBill ? Color.White : Color.Black,
                        Font = btnTakeTemplate.Font,
                        Text = item.HasActiveBill ? "تعديل" : "Start",
                        Image = btnTakeTemplate.Image,
                        TextAlign = btnTakeTemplate.TextAlign,
                        ImageAlign = btnTakeTemplate.ImageAlign,
                        FlatStyle = btnTakeTemplate.FlatStyle,
                        Tag = btnTakeTemplate.Tag
                    };

                    btnTake.FlatAppearance.BorderColor = btnTakeTemplate.FlatAppearance.BorderColor;
                    btnTake.FlatAppearance.BorderSize = btnTakeTemplate.FlatAppearance.BorderSize;
                    btnTake.Click += btnStart_Click;
                    mainPanel.Controls.Add(btnTake);
                }

                var btnOptionTemplate = pnlTableTemplate.Controls.OfType<Button>().FirstOrDefault(p => p.Tag?.ToString().Contains("option") == true);

                if (btnOptionTemplate != null)
                {
                    Button btnOption = new Button
                    {
                        Size = btnOptionTemplate.Size,
                        Location = btnOptionTemplate.Location,
                        BackColor = btnOptionTemplate.BackColor,
                        ForeColor = btnOptionTemplate.ForeColor,
                        Font = btnOptionTemplate.Font,
                        Text = btnOptionTemplate.Text,
                        Image = btnOptionTemplate.Image,
                        TextAlign = btnOptionTemplate.TextAlign,
                        ImageAlign = btnOptionTemplate.ImageAlign,
                        FlatStyle = btnOptionTemplate.FlatStyle,
                        Enabled = item.HasActiveBill,
                        Tag = btnOptionTemplate.Tag
                    };

                    btnOption.FlatAppearance.BorderColor = btnOptionTemplate.FlatAppearance.BorderColor;
                    btnOption.FlatAppearance.BorderSize = btnOptionTemplate.FlatAppearance.BorderSize;
                    btnOption.Click += btnEdit_Click;
                    mainPanel.Controls.Add(btnOption);
                }

                #endregion

                flowLayoutPanel1.Controls.Add(mainPanel);
            }

            flowLayoutPanel1.Visible = true;
        }

        private PlayStatyionBusiness CreatePlayStatyionBusiness()
        {
            return new PlayStatyionBusiness(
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

        private async void btnSetting_Click(object sender, EventArgs e)
        {
           await GetCurrent();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            var btnMakeOrder = sender as Button;
            if (btnMakeOrder == null) return;

            string Id = btnMakeOrder?.Parent?.AccessibleName?.ToString();
            if (string.IsNullOrEmpty(Id)) return;

            if (fromSaleScreen)
            {
                selectedTableCategoryId = cmbTableCategories.SelectedValue?.ToString();
                selectedTableId = Id;
                this.Close();
                return;
            }

            // استخدام _billId مباشرة مع null check
            var bus = CreatePlayStatyionBusiness();

            var bill = await bus.GetCurrentActiveBillByDeviceAsync(Id);

            _billId = bill?.Id;

            FrmPSSaleScreen f = new FrmPSSaleScreen(Id, _billId, null, cmbTableCategories.SelectedValue?.ToString());
            f.ShowDialog();

            // إعادة تحميل الطاولات بعد إغلاق الشاشة
            await GetCurrent();

            // تنظيف _billId بعد الانتهاء
            _billId = null;
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            pnlDeviceOptions.Visible = false;

            var control = (Control)sender;

            string deviceId = control.Parent.AccessibleName;

            if (string.IsNullOrEmpty(deviceId))
                return;

            var bus = CreatePlayStatyionBusiness();

            var bill = await bus.GetCurrentActiveBillByDeviceAsync(deviceId);

            if (bill == null)
                return;

            var device = (await bus.GetRoomDevicesViewerAsync(cmbTableCategories.SelectedValue.ToString(), Program.currentBranch.Id)).FirstOrDefault(p => p.DeviceId == deviceId);

            if (device == null)
                return;

            label38.Text = $" [{device.DeviceNo}] " + $"{(string.IsNullOrEmpty(device.DeviceName) ? "" : " - " + device.DeviceName)}";

            pnlDeviceOptions.Tag = deviceId;

            pnlDeviceOptions.Visible = true;
        }

        private async void btnSavePersonCount_Click(object sender, EventArgs e)
        {
            if (SelectedTableBill == null)
                return;

            try
            {
                var bus = CreatePlayStatyionBusiness();

                bool result = await bus.UpdateBillPersonsCountAsync(SelectedTableBill.Id, Convert.ToInt32(numPersonCount.Value));

                if (result)
                {
                    PnlPersonCount.Visible = false;
                    SelectedTableBill = null;
                    await GetCurrent();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"{Messages.ErrorOccurred}\n" + ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClosePersonCountPanel_Click(object sender, EventArgs e)
        {
            PnlPersonCount.Visible = false;
            SelectedTableBill = null;
        }

        private async void btnSaveChangeDevice_Click(object sender, EventArgs e)
        {
            if (ChangedTableBill == null)
                return;

            if (cmbTables.SelectedValue == null)
            {
                XtraMessageBox.Show(
                    Messages.selectNewDevice,
                    Messages.Warning,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                var bus = CreatePlayStatyionBusiness();

                bool result = await bus.ChangeBillDeviceAsync(ChangedTableBill.Id, cmbTables.SelectedValue.ToString());

                if (result)
                {
                    pnlDeviceOptions.Visible = false;
                    pnlChangTable.Visible = false;
                    ChangedTableBill = null;
                    await GetCurrent();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"{Messages.ErrorOccurred}\n" + ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    
        private void btnCloseDeviceNoPanel_Click(object sender, EventArgs e)
        {
            pnlChangTable.Visible = false;
            ChangedTableBill = null;
        }

        private async void btnAddNewItemToBill_Click(object sender, EventArgs e)
        {
            // إضافة صنف جديد للفاتورة
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            string TableId = pnlDeviceOptions.Tag.ToString();

            var bus = CreatePlayStatyionBusiness();

            var bill = await bus.GetCurrentActiveBillByDeviceAsync(TableId);

            if (bill == null)
                return;

            var CurrentFromOrderId = bill.Id;
            if (fromSaleScreen)
            {
                selectedOrderId = CurrentFromOrderId;
                this.Close();
            }
            else
            {

                new FrmPSSaleScreen(TableId, CurrentFromOrderId).ShowDialog();
                await GetCurrent();
                pnlDeviceOptions.Visible = false;
            }
        }

        private async void btnChangeDevice_Click(object sender, EventArgs e)
        {
            // تغير الطاولة
            if (pnlChangTable.Visible == false)
            {
                var btnMoveOrder = (Button)sender;
                string Id = pnlDeviceOptions.Tag.ToString();

                var bus = CreatePlayStatyionBusiness();

                ChangedTableBill = await bus.GetCurrentActiveBillByDeviceAsync(Id);

                pnlChangTable.Visible = true;
            }
        }

        private async void btnPrintChequeWithoutFinshOrder_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (pnlDeviceOptions.Tag == null)
                return;

            string tableId = pnlDeviceOptions.Tag.ToString();

            try
            {
                var bus = CreatePlayStatyionBusiness();

                var bill = await bus.SetBillPrintedAsync(tableId);

                if (bill != null)
                {
                    pnlDeviceOptions.Visible = false;
                    await GetCurrent();
                    ReportFunctions.printSaleBill2(bill);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"{Messages.ErrorOccurred}\n" + ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnAddChequeToOtherTable_Click(object sender, EventArgs e)
        {
            // نقل حساب الطاولة الي طاولة اخري
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            string Id = pnlDeviceOptions.Tag.ToString();
            pnlDeviceOptions.Visible = false;

            frmMoveOrderFromTableToOther f = new frmMoveOrderFromTableToOther(Id);
            f.ShowDialog();

           await GetCurrent();
        }

        private async void btnSplitCheque_Click(object sender, EventArgs e)
        {
            // تقسيم الفاتورة
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            string TableId = pnlDeviceOptions.Tag.ToString();

            var bus = CreatePlayStatyionBusiness();

            var bill = await bus.GetCurrentActiveBillByDeviceAsync(TableId);

            if (bill == null)
                return;

            var CurrentFromOrderId = bill.Id;
            pnlDeviceOptions.Visible = false;

            new frmSplitSaleBill(CurrentFromOrderId).ShowDialog();

            await GetCurrent();
        }

        private async void btnPrintChequeWithFinshOrder_Click(object sender, EventArgs e)
        {
            if (pnlDeviceOptions.Tag == null)
                return;

            if (Program.Session_Id == null)
            {
                XtraMessageBox.Show(
                    Messages.MustOpenShiftFirst,
                    Messages.Warning,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string deviceId = pnlDeviceOptions.Tag.ToString();

            try
            {
                var bus = CreatePlayStatyionBusiness();

                var bill = await bus.FinishBillAsync(deviceId, Program.Session_Id);

                if (bill != null)
                {
                    ReportFunctions.printSaleBill2(bill);
                    pnlDeviceOptions.Visible = false;
                    await GetCurrent();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"{Messages.ErrorOccurred}\n" + ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnEnterPersonCountOnDevice_Click(object sender, EventArgs e)
        {
            if (PnlPersonCount.Visible == false)
            {
                string _selectedtable = pnlDeviceOptions.Tag.ToString();

                var bus = CreatePlayStatyionBusiness();

                SelectedTableBill =  await bus.GetCurrentActiveBillByDeviceAsync(_selectedtable);

                if (SelectedTableBill == null)
                    return;

                PnlPersonCount.Visible = true;

                numPersonCount.Value = SelectedTableBill.PersonsCount ?? 0;
            }
        }

        private void btnCloseDeviceOptionsPanel_Click(object sender, EventArgs e)
        {
            pnlDeviceOptions.Visible = false;
            PnlPersonCount.Visible = false;
        }

        #endregion

        #region Events

        private void pnlDeviceOptions_VisibleChanged(object sender, EventArgs e)
        {
            if (((Panel)sender).Visible == true)
            {
                List<string> BusyTableList = uow.db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone != true && p.DeviceId != null).Select(p => p.DeviceId).ToList();
                if (!BusyTableList.Contains(pnlDeviceOptions.Tag.ToString()))
                {
                    btnAddChequeToOtherTable.Enabled = false;
                }
                else
                {
                    btnAddChequeToOtherTable.Enabled = true;
                }
            }
        }

        private async void panel20_VisibleChanged(object sender, EventArgs e)
        {
            if (((Panel)sender).Visible == true)
            {
                string categoryId = cmbTableCategories.SelectedValue?.ToString();

                if (string.IsNullOrEmpty(categoryId))
                    return;

                var bus = CreatePlayStatyionBusiness();

                var devices = await bus.GetAvailableDevicesAsync(categoryId);

                cmbTables.DataSource = devices;
                cmbTables.ValueMember = "Id";
                cmbTables.DisplayMember = "Name";
            }
            else
            {
                ChangedTableBill = null;
            }
        }

        private async void cmbTableCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTableCategories.SelectedValue == null)
                return;

            string categoryId = cmbTableCategories.SelectedValue.ToString();

            var bus = CreatePlayStatyionBusiness();

            // Statistics

            var stats = await bus.GetRoomStatisticsAsync(categoryId, Program.currentBranch.Id);

            lblAllTables.Text = stats.AllDevices.ToString();
            lblAvailable.Text = stats.AvailableDevices.ToString();
            lblUnAvailable.Text = stats.BusyDevices.ToString();
            
            // Load Devices

            await GetCurrent();
            
            // Available Devices

            var availableDevices = await bus.GetAvailableDevicesAsync(categoryId);

            cmbTables.DataSource = availableDevices;
            cmbTables.ValueMember = "Id";
            cmbTables.DisplayMember = "Name";
        }

        #endregion

        private void pnlDeviceOptions_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
