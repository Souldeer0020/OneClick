using System;
using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class AssetDTO
    {
        public string Id { get; set; }
        public string AssetCode { get; set; }
        public string AssetName { get; set; }
        public string CategoryId { get; set; }
        public int? BranchId { get; set; }
        public string CustodianEmployeeId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime ServiceStartDate { get; set; }
        public decimal PurchaseCost { get; set; }
        public decimal AdditionalCosts { get; set; }
        public decimal TotalCost { get; set; }
        public decimal SalvageValue { get; set; }
        public decimal DepreciationRate { get; set; }
        public int LifeMonths { get; set; }
        public int DepreciationMethod { get; set; } = 1;
        public int Status { get; set; } = 1;
        public string Notes { get; set; }
        public string Session_Id { get; set; }
        public string CreatedUserId { get; set; }
        public string LastActionUserId { get; set; }

        public List<SafesDTO> safes { get; set; }
    }

    public class AssetCategoryDTO
    {
        public string Id { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public decimal DefaultDepreciationRate { get; set; }
        public int DefaultLifeMonths { get; set; }
        public int DepreciationMethod { get; set; } = 1;
        public string Notes { get; set; }
        public string UserId { get; set; }
    }

    public class AssetDisposalDTO
    {
        public string Id { get; set; }
        public string AssetId { get; set; }
        public DateTime DisposalDate { get; set; }
        public int DisposalType { get; set; }
        public decimal SaleAmount { get; set; }
        public string Notes { get; set; }
        public string SafeId { get; set; }
    }
}