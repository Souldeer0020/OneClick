using System;
using System.Collections.Generic;
using System.Data;

namespace OneClickBusiness.DTOS
{
    public class InventoryAdjustmentDto
    {
        public string Id { get; set; } // في حالة التعديل مستقبلاً
        public int Number { get; set; }
        public int ExternalNumber { get; set; }
        public DateTime RealDate { get; set; }
        public string BranchManager { get; set; }
        public string StoreManager { get; set; }
        public string StoreId { get; set; }
        public string Witness1 { get; set; }
        public string Witness2 { get; set; }
        public List<InventoryItemDto> Items { get; set; }
    }

    public class InventoryItemDto
    {
        public string ProductId { get; set; }
        public string ComponentId { get; set; }
        public decimal CurrentBalance { get; set; }
        public decimal RealBalance { get; set; }
        public decimal Increase { get; set; }
        public decimal Decrease { get; set; }
        public string UnitId { get; set; }
    }

    public class InventoryDetailsRowDTO
    {
        public int RowNo { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public decimal Balance { get; set; }
        public decimal ActualBalance { get; set; }
        public decimal Increase { get; set; }
        public decimal Decrease { get; set; }
        public string Type { get; set; }
        public string UnitName { get; set; }
    }
}
