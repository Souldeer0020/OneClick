using OneClickWebAndApi.Filters;
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new MvcBusinessExceptionFilterAttribute());
            filters.Add(new SubscriptionFilter());
        }
    }
}
