namespace OneClickBusiness.VM
{
    public class ProductSaleScreenVM 
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string UnitId { get; set; }
        public decimal Price { get; set; }
        public int? PartsCount { get; set; }
        public bool? SpicyNormalPopUp { get; set; }
        public bool? HasAdditions { get; set; }
    }
}
