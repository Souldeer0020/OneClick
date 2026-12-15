using OneClickBusiness.Business;
using OneClickWebAndApi.Filters;
using System;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class ProfitController : BaseApiController
    {
        private readonly ProfitBusiness _profitBusiness;

        public ProfitController(ProfitBusiness profitBusiness)
        {
            _profitBusiness = profitBusiness;
        }

        [BranchPermissionFilter(287)]
        [Route("api/profit/combined"), HttpGet]
        public async Task<IHttpActionResult> Get(DateTime startDate, DateTime endDate, int? branchId = null)
        {

            var result = await _profitBusiness.GetDailyProfitAsync(startDate, endDate, branchId);
            return Ok(result);

        }


    }
}

