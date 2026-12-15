using OneClickBusiness.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.VM
{
    public class ManufactoringVM
    {
        [Display(Name = "Serial", ResourceType = typeof(Messages), AutoGenerateField = false)]
        public string Id { get; set; }

        [Display(Name = "Serial", ResourceType = typeof(Messages))]
        public int No { get; set; }

        [Display(Name = "ManufacturingDate", ResourceType = typeof(Messages))]
        public DateTime? DateTime { get; set; }

        [Display(Name = "EmployeeName", ResourceType = typeof(Messages))]
        public string EmployeeName { get; set; }

        [Display(Name = "BranchName", ResourceType = typeof(Messages))]
        public string BranchName { get; set; }

        [Display(Name = "CashierName", ResourceType = typeof(Messages))]

        public string UserName { get; set; }

        [Display(AutoGenerateField = false)]
        public string BranchId { get; set; }

        [Display(AutoGenerateField = false)]
        public string EmployeeId { get; set; }

        [Display(AutoGenerateField = false)]
        public string StoreId { get; set; }
        public List<ManufactoringComponentVM> UsedComponents { get; set; } = new List<ManufactoringComponentVM>();
        public List<ManufactoringComponentVM> ProducedComponents { get; set; } = new List<ManufactoringComponentVM>();

    }
    public class ManufactoringComponentVM
    {
        public string ComponentId { get; set; }
        public string ComponentName { get; set; }
        public string UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal Quantity { get; set; }
        public decimal Cost { get; set; }
        public decimal TotalCost { get; set; }
    }

}
