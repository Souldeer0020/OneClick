using OneClickBusiness.Common.Enums;
using System;
using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class StockTransferDto
    {
        public string Id { get; set; } // فارغ لو إضافة جديدة
        public int No { get; set; } // رقم أمر التحويل
        public DateTime Date { get; set; } // تاريخ التحويل
        public string Notes { get; set; } // ملاحظات

        public string StoreFromId { get; set; } // المخزن المرسل منه
        public string StoreToId { get; set; }   // المخزن المستقبل

        public List<StockTransferItemDto> Items { get; set; } = new List<StockTransferItemDto>();
    }

    public class StockTransferItemDto
    {
        public string ItemName { get; set; }  
        public string Barcode { get; set; }  
        public string Type { get; set; } // "صنف" أو "خامة"
        public string ItemId { get; set; } // Id الصنف لو Type == "صنف"
        public string ComponentId { get; set; } // Id الخامه لو Type == "خامة"
        public decimal Quantity { get; set; } // الكمية المحولة
        public string UnitId { get; set; } // الوحدة
    }
}
