using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class TablesStatusVM
    {
        public bool? SessionIsOpen { get; set; }   // أو استخدم نوع Status الحقيقي إذا لم يكن bool
        public List<TablesDashboardVM> Tables { get; set; }
    }

}
