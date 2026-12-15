using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OneClickWebAndApi.Models.ViewModels
{
    public class PagesList<T> where T : class
    {
        public int PageIndex { get; set; }
        public int PagesCount { get; set; }
        public int PageSize { get; set; }
        public int PageWidth { get; set; }

        public IEnumerable<T> DataList { get; set; }

    }
}