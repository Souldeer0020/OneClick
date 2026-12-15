using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OneClickBusiness.DTOS
{
    public class ManufactoringDTO
    {
        public string Id { get; set; }
        public int BranchId { get; set; }
        public DateTime ManufactoringDate { get; set; }
        [Required]
        public string EmployeeId { get; set; }
        public string StoreId { get; set; }
        public List<ManufactoringUsedDTO> UsedComponents { get; set; } = new List<ManufactoringUsedDTO>();
        public List<ManufactoringProducedDTO> ProducedComponents { get; set; } = new List<ManufactoringProducedDTO>();
    }

    public class ManufactoringUsedDTO
    {
        public string ComponentId { get; set; }
        public string UnitId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Cost { get; set; }
        public decimal TotalCost { get; set; }
    }

    public class ManufactoringProducedDTO
    {
        public string ComponentId { get; set; }
        public string UnitId { get; set; }
        public decimal Quantity { get; set; }
        public decimal TotalCost { get; set; }
    }

}
