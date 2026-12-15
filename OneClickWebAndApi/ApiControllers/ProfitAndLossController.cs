using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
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
    public class ProfitAndLossController : BaseApiController
    {
        private readonly ProfitAndLossBusiness _profitAndLossBusiness;

        public ProfitAndLossController(ProfitAndLossBusiness profitAndLossBusiness)
        {
            _profitAndLossBusiness = profitAndLossBusiness;
        }

        [BranchPermissionFilter(51)]
        [Route("api/ProfitAndLoss"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] ProfitAndLossSM sm)
        {
            try
            {
                var result = await _profitAndLossBusiness.GetProfitAndLoss(sm);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // تقدر تغيّر الرسالة أو ترجع StatusCode مختلف حسب نوع الغلط
             return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.InternalServerError, 500));
            }
        }
     

    }
}

