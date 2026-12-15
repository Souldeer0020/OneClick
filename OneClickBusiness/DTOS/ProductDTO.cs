using System;
using System.Collections.Generic;
using System.Drawing;


namespace OneClickBusiness.DTOS
{
    public class ProductDTO
    {
        public string Id { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public decimal PriceList { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal MinQuantity { get; set; }
        public int PointsCount { get; set; }
        public string CategoryId { get; set; }
        public string UnitId { get; set; }
        public int StockTypeIndex { get; set; }
        public int PartsCount { get; set; }
        public bool SpicyNormalPopUp { get; set; }
        public bool IsNotVisible { get; set; }
        public string Notes { get; set; }
        public bool IsMinCharge { get; set; }
        public decimal MinChargePrice2 { get; set; }
        public decimal MinChargePrice3 { get; set; }
        public Image ProductImage { get; set; }
        public string ImageLocation { get; set; }

        // Grids
        public List<ProductComponentDTO> Components { get; set; } = new List<ProductComponentDTO>();
        public List<ProductAdditionDTO> Additions { get; set; } = new List<ProductAdditionDTO>();
        public List<OpenBalanceDTO> OpenBalances { get; set; } = new List<OpenBalanceDTO>();
    }

    public class ProductComponentDTO
    {
        public string Id { get; set; }
        public string ComponentId { get; set; }
        public string UnitId { get; set; }
        public decimal Quantity { get; set; }
    }

    public class ProductAdditionDTO
    {
        public string Id { get; set; }
        public string AdditionId { get; set; }
    }

    public class OpenBalanceDTO
    {
        public string StoreId { get; set; }
        public decimal Quantity { get; set; }
    }

}
