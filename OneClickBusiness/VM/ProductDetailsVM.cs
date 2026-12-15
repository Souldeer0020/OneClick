using OneClickBusiness.DTOS;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class ProductDetailsVM
    {

        public string Id { get; set; }
        public int? No { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public decimal? PriceList { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? MinQuantity { get; set; }
        public int? PointsCount { get; set; }
        public string CategoryId { get; set; }
        public string UnitId { get; set; }
        public int ?StockTypeIndex { get; set; }
        public int? PartsCount { get; set; }
        public bool? SpicyNormalPopUp { get; set; }
        public bool? IsNotVisible { get; set; }
        public string Notes { get; set; }
        public bool IsMinCharge { get; set; }
        public decimal? MinChargePrice2 { get; set; }
        public decimal? MinChargePrice3 { get; set; }
        public string ImageLocation { get; set; }
        public string ParentId { get; set; }
        public string ParentName { get; set; }

        // Grids
        public List<ProductComponentVM> Components { get; set; } = new List<ProductComponentVM>();
        public List<ProductAdditionVM> Additions { get; set; } = new List<ProductAdditionVM>();
        public List<OpenBalanceVM> OpenBalances { get; set; } = new List<OpenBalanceVM>();

    }
    public class ProductComponentVM
    {
        public string ComponentId { get; set; }
        public string ComponentName { get; set; }
        public string UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal? Quantity { get; set; }
    }

    public class ProductAdditionVM
    {
        public string AdditionId { get; set; }
        public string AdditionName { get; set; }
    }

    public class OpenBalanceVM
    {
        public string StoreId { get; set; }
        public string StoreName { get; set; }
        public decimal? Quantity { get; set; }
    }

    public class MainAdditionProduct 
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Price { get; set; }
        public List<SubAdditionProduct> SubAddition { get; set; }
    }
    public class SubAdditionProduct
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Price { get; set; }
    }
}
