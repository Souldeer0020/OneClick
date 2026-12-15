using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class MonthlyReportController : BaseApiController
    {
        private readonly MonthlyReportBusiness _monthlyReportBusiness;

        public MonthlyReportController(MonthlyReportBusiness monthlyReportBusiness)
        {
            _monthlyReportBusiness = monthlyReportBusiness;
        }

        [BranchPermissionFilter(288)]
        [Route("api/monthly-report"), HttpGet]
        public async Task<IHttpActionResult> Get(DateTime startDate, DateTime endDate, int? branchId = null)
        {
            try
            {
                var result = await _monthlyReportBusiness.GetMonthlyReportAsync(startDate, endDate, branchId);
                return Ok(result);
            }
            catch 
            {
                return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.InternalServerError, 500));
            }
        }
    }
}

