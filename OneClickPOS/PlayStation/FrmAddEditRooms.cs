using OneClickBusiness.Business;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.PlayStation
{
    public partial class FrmAddEditRooms : DevExpress.XtraEditors.XtraForm
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        string _RoomId = null;
        string _DeviceId = null;

        public FrmAddEditRooms()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            btn.HeaderText = Messages.devicePhoto;
            btn.Text = Messages.viewPhoto + "+";
            btn.Name = "button";

            btn.UseColumnTextForButtonValue = true;
            dgDeviceDetails.Columns.Add(btn);

            #region Load DropDowns

            cmbRooms.DisplayMember = "Name";
            cmbRooms.ValueMember = "Id";
            cmbRooms.DataSource = dropDownBusiness.LoadRooms(Program.currentBranch.Id);

            #endregion
        }

        private async void FrmAddEditRooms_Load(object sender, EventArgs e)
        {
            Clear();
            await LoadData();
        }

        #region Buttons

        private void btnAddRooms_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            pnlActionsRooms.Visible = false;
            pnlSaveRooms.Visible = true;
            txtRoomName.Enabled = true;
            txtDeviceName.Enabled = false;
            cmbRooms.Enabled = false;
            pnlActionDevices.Visible = true;
            this.ActiveControl = txtRoomName;
        }

        private async void btnEditRooms_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgRoomDetails.CurrentRow == null)
                return;

            _RoomId = dgRoomDetails.CurrentRow.Cells[dgId.Name].Value?.ToString();

            if (string.IsNullOrEmpty(_RoomId))
            {
                XtraMessageBox.Show(
                    Messages.SelectRowFirst,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var bus = CreatePlayStatyionBusiness();

            var room = await bus.GetRoomByIdAsync(_RoomId);

            if (room == null)
                return;

            txtRoomName.Text = room.Name;

            txtRoomName.Enabled = true;

            pnlSaveRooms.Visible = true;
            pnlActionsRooms.Visible = false;
        }

        private async void btnDeleteRoom_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (XtraMessageBox.Show(
                Messages.ConfirmDeleteHall,
                Messages.Warning,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (dgRoomDetails.CurrentRow == null)
            {
                XtraMessageBox.Show(
                    Messages.SelectRowFirst,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string roomId = dgRoomDetails.CurrentRow.Cells[dgId.Name].Value?.ToString();

            if (string.IsNullOrEmpty(roomId))
            {
                XtraMessageBox.Show(
                    Messages.SelectRowFirst,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                var bus = CreatePlayStatyionBusiness();

                bool result = await bus.DeleteRoomAsync(roomId);

                if (result)
                {
                    XtraMessageBox.Show(
                        Messages.HallDeletedSuccess,
                        Messages.Success,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Clear();

                    await LoadData();
                }
            }
            catch (Exception ex)
            {
                if (ex.Message == "ROOM_HAS_DEVICES")
                {
                    XtraMessageBox.Show(
                        Messages.HallCantBeDeleted,
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    XtraMessageBox.Show(
                        $"{Messages.ServerError}:\n" + ex.Message,
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private async void btnSaveRooms_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomName.Text))
            {
                XtraMessageBox.Show(
                    Messages.enterHallName,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var dto = new RoomDTO
            {
                Id = _RoomId,
                Name = txtRoomName.Text.Trim(),
                BranchId = Program.currentBranch.Id
            };

            try
            {
                var bus = CreatePlayStatyionBusiness();
                bool result = await bus.AddEditRoomAsync(dto);

                if (result)
                {
                    XtraMessageBox.Show(
                        Messages.SavedSuccessfully,
                        Messages.Success,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Clear();

                    await LoadData();

                    pnlActionsRooms.Visible = true;
                    pnlSaveRooms.Visible = false;

                    txtRoomName.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                if (ex.Message == "ROOM_NAME_EXISTS")
                {
                    XtraMessageBox.Show(
                        Messages.HallNameAlreadyExists,
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                XtraMessageBox.Show(
                    string.Format(Messages.GeneralError, ex.Message),
                       Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnCancelRooms_Click(object sender, EventArgs e)
        {
            Clear();

            await LoadData();

            pnlActionsRooms.Visible = true;
            pnlSaveRooms.Visible = false;
            txtRoomName.Enabled = false;
        }

        private void btnAddDevice_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            pnlActionDevices.Visible = false;
            pnlSaveDevices.Visible = true;
            txtDeviceName.Enabled = true;
            pnlActionsRooms.Visible = true;
            cmbRooms.Enabled = true;

            this.ActiveControl = txtDeviceName;
        }

        private async void btnEditDevice_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgDeviceDetails.CurrentRow == null)
                return;

            _DeviceId = dgDeviceDetails.CurrentRow.Cells[dgDeviceId.Name].Value?.ToString();

            if (string.IsNullOrEmpty(_DeviceId))
            {
                XtraMessageBox.Show(
                    Messages.SelectRow,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var bus = CreatePlayStatyionBusiness();

            var device = await bus.GetDeviceByIdAsync(_DeviceId);

            if (device == null)
                return;

            txtDeviceName.Text = device.Name;

            cmbRooms.SelectedValue = device.RoomId;

            txtDeviceName.Enabled = true;
            cmbRooms.Enabled = true;

            pnlSaveDevices.Visible = true;
            pnlActionDevices.Visible = false;
        }

        private async void btnDeleteDevice_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (XtraMessageBox.Show(
                Messages.ConfirmDeleteDevice,
                Messages.Warning,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (dgDeviceDetails.CurrentRow == null)
            {
                XtraMessageBox.Show(
                    Messages.SelectRow,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string deviceId = dgDeviceDetails.CurrentRow.Cells[dgDeviceId.Name].Value?.ToString();

            if (string.IsNullOrEmpty(deviceId))
            {
                XtraMessageBox.Show(
                    Messages.SelectRow,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                var bus = CreatePlayStatyionBusiness();

                bool result = await bus.DeleteDeviceAsync(deviceId);

                if (result)
                {
                    XtraMessageBox.Show(
                        Messages.DeletedSuccessfully,
                        Messages.Success,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Clear();

                    await LoadData();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"{Messages.DeleteError}:\n" + ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnSaveDevices_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                XtraMessageBox.Show(Messages.EnterDeviceName,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (cmbRooms.SelectedValue == null)
            {
                XtraMessageBox.Show(Messages.SelectHall,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var dto = new DeviceDTO
            {
                Id = _DeviceId,
                Name = txtDeviceName.Text.Trim(),
                RoomId = cmbRooms.SelectedValue.ToString(),
                BranchId = Program.currentBranch.Id
            };

            try
            {
                var bus = CreatePlayStatyionBusiness();

                bool result = await bus.AddEditDeviceAsync(dto);

                if (result)
                {
                    XtraMessageBox.Show(Messages.SavedSuccessfully,
                        Messages.Success,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Clear();
                    await LoadData();
                    pnlActionDevices.Visible = true;
                    pnlSaveDevices.Visible = false;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"{Messages.ErrorOccurred}\n" + ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnCancelDevices_Click(object sender, EventArgs e)
        {
            Clear();
            await LoadData();

            pnlActionDevices.Visible = true;
            pnlSaveDevices.Visible = false;
            txtDeviceName.Enabled = false;
            cmbRooms.Enabled = false;
        }

        #endregion

        #region Methods

        void Clear()
        {
            txtDeviceName.Text = txtRoomName.Text = "";
            btnDeleteDevices.Enabled = false;
            btnDeleteRooms.Enabled = false;
            _RoomId = null;
            _DeviceId = null;

            txtDeviceName.Enabled = txtRoomName.Enabled = cmbRooms.Enabled = false;
        }

        async Task LoadData()
        {
            var bus = CreatePlayStatyionBusiness();

            dgRoomDetails.AutoGenerateColumns = false;
            dgDeviceDetails.AutoGenerateColumns = false;

            dgRoomDetails.DataSource = await bus.GetRoomsAsync(Program.currentBranch.Id);
            dgDeviceDetails.DataSource = await bus.GetDevicesAsync(Program.currentBranch.Id);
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

        #region DataGridView

        private async void dgDeviceDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                if (dgDeviceDetails.CurrentRow == null)
                    return;

                string deviceId = dgDeviceDetails.CurrentRow.Cells[dgDeviceId.Name].Value?.ToString();

                if (string.IsNullOrEmpty(deviceId))
                    return;

                var bus = CreatePlayStatyionBusiness();

                bool exists = await bus.DeviceExistsAsync(deviceId);

                if (exists)
                {
                    new FrmImageAdd(deviceId).Show();
                }
            }
        }

        #endregion

        private void gunaShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgRoomDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}