using System;

namespace OneClickBusiness.VM
{
    public class AssetVM
    {
        public string Id { get; set; }
        public string AssetCode { get; set; }
        public string AssetName { get; set; }
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime ServiceStartDate { get; set; }
        public decimal PurchaseCost { get; set; }
        public decimal AdditionalCosts { get; set; }
        public decimal TotalCost { get; set; }
        public decimal SalvageValue { get; set; }
        public decimal DepreciationRate { get; set; }
        public int LifeMonths { get; set; }
        public decimal AccumulatedDepreciation { get; set; }
        public decimal NetBookValue { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public string Notes { get; set; }
        public string SafeId { get; set; }
    }

    public class AssetSummaryVM
    {
        public decimal TotalAssetsCost { get; set; }
        public decimal TotalAccumulatedDepreciation { get; set; }
        public decimal TotalNetBookValue { get; set; }
    }
}

namespace OneClickBusiness.SearchModel
{
    public class AssetSM
    {
        public string CategoryId { get; set; }
        public int? BranchId { get; set; }
        public int? Status { get; set; }
        public DateTime? FromPurchaseDate { get; set; }
        public DateTime? ToPurchaseDate { get; set; }
    }
}