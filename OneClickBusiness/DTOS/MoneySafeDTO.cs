using System;
using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class MoneySafeDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int BranchId { get; set; }
        public int No { get; set; }
        public bool IsVisa { get; set; }
        public bool IsDefault { get; set; }
        public bool IsVisible { get; set; }
        public decimal OpenBalance { get; set; }
    }

    public class SafeStatementFilterDTO
    {
        public string SafeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Search { get; set; }
    }

    public class SafeSettlementRowDTO
    {
        public string SafeId { get; set; }
        public string SafeName { get; set; }
        public decimal Balance { get; set; }
        public decimal RealBalance { get; set; }
        public decimal Increase { get; set; }
        public decimal Decrease { get; set; }
    }
    
    public class SafeAccountRowDTO
    {
        public string Id { get; set; }
        public DateTime Date { get; set; }
        public string OperationNo { get; set; }
        public string Statement { get; set; }

        public decimal Depit { get; set; }
        public decimal Credit { get; set; }

        public decimal Balance { get; set; }
    }

    public class SafeStatementDTO   
    {
        public List<SafeAccountRowDTO> Rows { get; set; } = new List<SafeAccountRowDTO>();

        public string CompanyName { get; set; }
        public string BranchAddress { get; set; }
        public string BranchMobile { get; set; }
        public string ImageUrl { get; set; }

        public string SafeName { get; set; }

        public string StartDate { get; set; }
        public string EndDate { get; set; }

        public decimal TotalDepits { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal FinalBalance { get; set; }
    }

    
        /// <summary>
        /// DTO لتحديث خزائف نقطة البيع
        /// </summary>
        public class CashierMachineSafesDTO
        {
            public int MachineId { get; set; }
            public string DefaultMainSafeId { get; set; }
            public string DefaultInstaSafeId { get; set; }
            public string DefaultVodafoneCashSafeId { get; set; }
        }

        /// <summary>
        /// DTO لعرض بيانات نقطة البيع
        /// </summary>
        public class CashierMachineDTO
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string DefaultMainSafeId { get; set; }
            public string DefaultInstaSafeId { get; set; }
            public string DefaultVodafoneCashSafeId { get; set; }
        }

        /// <summary>
        /// DTO لعرض بيانات الخزينة (إذا لم يكن موجوداً)
        /// </summary>
        public class MoneySafeListItemDTO
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public bool? IsVisa { get; set; }
            public bool? IsDefault { get; set; }
        }
    
}
