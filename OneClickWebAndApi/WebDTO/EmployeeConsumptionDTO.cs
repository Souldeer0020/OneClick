using OneClickBusiness.DTOS;
using System.Collections.Generic;

namespace OneClickWebAndApi.WebDTO
{
    public class EmployeeConsumptionWebDTO
    {
        public int BranchId { get; set; }
        public string EmployeeId { get; set; }
        public string Notes { get; set; }
        public string StoreId { get; set; } // Store من DTO
        public List<EmployeeConsumptionDetailWebDTO> Details { get; set; }
    }
    public class EmployeeConsumptionDetailWebDTO
    {
        public string Id { get; set; } // ProductId أو ComponentId
        public decimal Quantity { get; set; }
        public string UnitId { get; set; }
        public decimal Price { get; set; }
        public bool IsItem { get; set; }

    }

}
