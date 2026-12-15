namespace OneClickBusiness.VM
{
    public class ItemDropDownVM
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Barcode { get; set; }
        public bool IsItem { get; set; } // true = Product | false = Component
    }
}
