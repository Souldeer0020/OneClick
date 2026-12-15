namespace OneClickData.ModelsMenue
{
    public class StockPermissionInfoDto
    {
        public string StockPermissionId { get; set;}
        public string ComponentId { get; set;}
        public string ItemId { get; set;}
        public string TransactionId { get; set;}
        public string UnitId { get; set;}
        public decimal InQuantity { get; set;}
        public decimal OutQuantity { get; set;}
        public int No {get; set;}
        public string UserId { get; set; }
    }
}
