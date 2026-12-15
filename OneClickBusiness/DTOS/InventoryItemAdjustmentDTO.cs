using OneClickBusiness.Common.Enums;

namespace OneClickBusiness.DTOS
{
    public class InventoryItemAdjustmentDTO
    {
        public string Id { get; set; }
        public InventoryItemType Type { get; set; }   // صنف / خامة
        public decimal CurrentBalance { get; set; }
        public decimal RealBalance { get; set; }
        public decimal Increase { get; set; }
        public decimal Decrease { get; set; }
    }
}
