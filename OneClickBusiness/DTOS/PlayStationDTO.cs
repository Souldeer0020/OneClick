using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class RoomDTO
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string Name { get; set; }
        public int BranchId { get; set; }
    }

    public class DeviceDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RoomId { get; set; }
        public int BranchId { get; set; }
    }


}
