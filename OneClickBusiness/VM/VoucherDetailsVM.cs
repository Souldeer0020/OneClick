using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class VoucherDetailsVM
    {
        public StockPermissionsVM Data { get; set; }
        public List<ViewDetails> Details { get; set; }
    }
    public class StockPermissionsVM
    {
        public string Date { get; set; }
        public string Time { get; set; }
        public int No { get; set; }           
        public string Type { get; set; }         
        public string Customer { get; set; }     
    }

    public class ViewDetails
    {
        public string Barcode { get; set; }
        public string ProductName { get; set; }
        public double? StockIn { get; set; }
        public double? StockOut { get; set; }
    }

}