using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickPOS.Data.EMenuData.Models
{
    public class MyOrdersRoot
    {
        public List<Order> items { get; set; }
        public int itemsCount { get; set; }
    }

    public class Order
    {
        public int id { get; set; }
        public int rowNo { get; set; }
        public int userId { get; set; }
        public string fullName { get; set; }
        public int orderTypeId { get; set; }
        public string email { get; set; }
        public int menuId { get; set; }
        public int clientMenuUserId { get; set; }
        public string menuSerial { get; set; }
        public string clientName { get; set; }
        public string clientName_En { get; set; }
        public string serial { get; set; }
        public string logoURL { get; set; }
        public decimal orderTotal { get; set; }
        public DateTime orderDate { get; set; }
        public string mobile { get; set; }
        public string mobile2 { get; set; }
        public int? addressId { get; set; }
        public int? governmentId { get; set; }
        public string government_Ar { get; set; }
        public string government_En { get; set; }
        public int? cityId { get; set; }
        public string city_Ar { get; set; }
        public string city_En { get; set; }
        public string address { get; set; }
        public bool? isRecieved { get; set; }
        public bool? isCompleted { get; set; }
        public string refuseReason { get; set; }
        public bool? isDelivery { get; set; }
        public bool? isCancel { get; set; }
        public int orderStatusId { get; set; }
        public string orderStatusName_Ar { get; set; }
        public string orderStatusName_En { get; set; }
        public string serialOrder { get; set; }
        public DateTime currentStatusTime { get; set; }
        public string carColor { get; set; }
        public string carType { get; set; }
        public string carNo { get; set; }
        public string tableNumber { get; set; }
        public decimal? deliveryService { get; set; }
    }
}
