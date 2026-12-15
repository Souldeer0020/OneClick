namespace OneClickBusiness.VM
{
    public class ProductsPriceSegmentVM
    {
        public string Id { get; set; }
        public string UnitId{ get; set; }
        public string UnitName{ get; set; }
        public decimal Price { get; set; }
        public decimal MinQuantity { get; set; }
        public decimal MaxQuantity { get; set; }
    }

}
