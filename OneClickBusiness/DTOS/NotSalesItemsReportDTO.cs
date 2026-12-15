namespace OneClickBusiness.DTOS
{
    public class NotSalesItemsReportDTO
    {
        public string Id { get; set; }

        public string Barcode { get; set; }

        public string ItemName { get; set; }

        public string UnitName { get; set; }

        public decimal? PriceList { get; set; }

        public decimal CurrentBalance { get; set; }
    }
}
