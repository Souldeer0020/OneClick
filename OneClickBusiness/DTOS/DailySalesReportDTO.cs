using System.Collections.Generic;
using System.Data;

namespace OneClickBusiness.DTOS
{
    public class DailySalesReportDTO
    {
        public DataTable Items { get; set; }

        public string ReportName { get; set; }
        public string ReportTitle { get; set; }

        public Dictionary<string, object> Pairs { get; set; }
    }

}
