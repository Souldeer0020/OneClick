using OneClickBusiness.DTOS;
using System;
using System.Collections.Generic;

namespace OneClickWebAndApi.WebDTO
{
    public class EmployeeAdvanceWebDTO
    {
        public int BranchId { get; set; }
        public string EmployeeId { get; set; }
        public decimal Value { get; set; }
        public string Notes { get; set; }
        public DateTime Date { get; set; }
        public DateTime DueDate { get; set; }
        public List<SafesDTO> Safes { get; set; }
    }
}
