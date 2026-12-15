using OneClickBusiness.Common.Enums;
using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class CreateOrderRequest
    {
        public string StoreId { get; set; }

        public string TableId { get; set; }

        public string CaptinId { get; set; }

        public int PersonCount { get; set; }

        public List<OrderItemRequest> Items { get; set; } = new List<OrderItemRequest>();
    }

    public class OrderItemRequest
    {
        public string TrxId { get; set; }

        public string ItemId { get; set; }

        public string Name { get; set; }

        public decimal Quantity { get; set; }

        public string UnitId { get; set; }

        public decimal UnitPrice { get; set; }

        public string Notes { get; set; }

        public List<OrderAdditionRequest> Additions { get; set; } = new List<OrderAdditionRequest>();
    }
  
    public class OrderAdditionRequest
    {
        public string TrxId { get; set; }

        public string AdditionId { get; set; } // Product Id للإضافة

        public string Name { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }

    }
    public class OrderRequestVM : CreateOrderRequest
    {
        public string Id { get; set; }
        public decimal Total { get; set; }
    }

    public class SplitBillRequestDTO
    {
        public string OriginalBillId { get; set; }
        public string User_Id { get; set; } 
        public List<SplitItemDTO> ItemsToMove { get; set; }
    }

    public class SplitItemDTO
    {
        public string TransactionId { get; set; }
        public decimal QuantityToMove { get; set; }
    }
}
