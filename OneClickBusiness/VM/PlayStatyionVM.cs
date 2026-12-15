namespace OneClickBusiness.VM
{
    public class DeviceView
    {
        public string Id { get; set; }
        public int No { get; set; }
        public string Name { get; set; }
        public string RoomId { get; set; }
        public string RoomName { get; set; }
    }

    public class RoomViewerVM
    {
        public string DeviceId { get; set; }
        public int DeviceNo { get; set; }
        public string DeviceName { get; set; }
        public string RoomId { get; set; }
        public string RoomName { get; set; }
        public string BillId { get; set; }
        public bool HasActiveBill { get; set; }
        public bool Printed { get; set; }
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public string ImagePath { get; set; }
    }

    public class RoomStatisticsVM
    {
        public int AllDevices { get; set; }
        public int AvailableDevices { get; set; }
        public int BusyDevices { get; set; }
    }

    public class AvailableDeviceVM
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
}
