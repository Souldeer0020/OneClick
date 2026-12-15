using OneClickBusiness.DTOS;
using System;

namespace OneClickBusiness.SearchModel
{
    public class OrderSM
    {
        public string UserId { get; set; }
        public string SessionId { get; set; }
        public string ClientId { get; set; }
        public string DeliveryId { get; set; }
        public string CaptinId { get; set; }
        public Nullable<bool> IsRefund { get; set; }
        public string OrderType { get; set; }
        public Nullable<bool> IsVisa { get; set; }
        public Nullable<DateTime> FromDate { get; set; }
        public Nullable<DateTime> ToDate { get; set; }
    }
}
