using System;
using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class InventoryAdjustmentDTO
    {
        public int Number { get; set; }
        public int InventoryNumber { get; set; }
        public DateTime Date { get; set; }
        public string BranchManager { get; set; }
        public string StoreManager { get; set; }
        public string StoreId { get; set; }
        public string Witness1 { get; set; }
        public string Witness2 { get; set; }

        public List<InventoryItemAdjustmentDTO> Items { get; set; }
    }
}
