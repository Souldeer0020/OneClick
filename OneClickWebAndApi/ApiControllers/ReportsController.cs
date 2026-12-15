using OneClickBusiness.Business;
using OneClickBusiness.SearchModel;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class ReportsController : BaseApiController
    {
        private readonly ReportsBusiness _reportsBusiness;

        public ReportsController(ReportsBusiness reportsBusiness)
        {
            _reportsBusiness = reportsBusiness;
        }

        [ApiPermissionFilter(266)]
        [Route("api/reports/income-expenses"), HttpGet]
        public async Task<IHttpActionResult> GetIncomeExpensesSummary([FromUri] DateSM sm)
        {
            var result = await _reportsBusiness.GetIncomeExpensesSummary( sm);
            return Ok(result);
        }
        
        [BranchPermissionFilter(219)]
        [Route("api/reports/top-selling-items"), HttpGet]
        public async Task<IHttpActionResult> GetMostSale([FromUri] MostSaleReportSM sm)
        {
            var result = await _reportsBusiness.GetMostSale(sm);
            return Ok(result);
        }

        [BranchPermissionFilter(219)]
        [Route("api/reports/top-selling-items/rpt"), HttpGet]
        public IHttpActionResult MostSaleReportReport([FromUri] MostSaleReportSM sm)
        {
            var data =  _reportsBusiness.GetMostSaleReport (sm);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                null,
                null,
                data.SqlParameters);

            return Ok(path);
        }

        [BranchPermissionFilter(219)]
        [Route("api/reports/items/not-sales"), HttpGet]
        public async Task<IHttpActionResult> GetNotSalesItems([FromUri] NotSalesItemsReportSM sm)
        {
            var result = await _reportsBusiness.GetNotSalesItems(sm);
            return Ok(result);
        }
        [BranchPermissionFilter(219)]
        [Route("api/reports/not-sales/rpt"), HttpGet]
        public IHttpActionResult GetNotSalesItemsReport([FromUri] NotSalesItemsReportSM sm)
        {
            var data = _reportsBusiness.GetNotSalesItemsReport(sm);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                null,
                null,
                data.SqlParameters);

            return Ok(path);
        }
    }
}

