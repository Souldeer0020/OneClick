using System;
using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class AddMortalDto
    {
        public int? ExternalNumber { get; set; }

        public DateTime? RealDate { get; set; }

        public string StoreId { get; set; }
        public int? BranchId { get; set; }

        public string BranchManager { get; set; }
        public string StoreManager { get; set; }

        public string Witness1 { get; set; }
        public string Witness2 { get; set; }

        public List<AddMortalItemDto> Items { get; set; }
    }

    public class AddMortalItemDto
    {
        public string ProductId { get; set; }
        public string ComponentId { get; set; }

        public string UnitId { get; set; }

        public decimal CurrentBalance { get; set; }
        public decimal MortalCount { get; set; }

        public decimal ItemPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public decimal LastBalance { get; set; }
    }
}
