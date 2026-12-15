using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class MoneySafeSettlementController : BaseApiController
    {
        private readonly MoneySafesBusiness _moneySafesBusiness;

        public MoneySafeSettlementController(MoneySafesBusiness moneySafesBusiness)
        {
            _moneySafesBusiness = moneySafesBusiness;
        }

        [ApiPermissionFilter(264)]
        [Route("api/safes/{id}/settlement"),HttpGet]
        public IHttpActionResult Get([FromUri] DateSM sm, string id)
        {

            var result = _moneySafesBusiness.GetSafeStatement(id, sm.FromDate,sm.ToDate);
            return Ok(result);
        }

        [ApiPermissionFilter(264)]
        [Route("api/safes/settlement"), HttpPost]
        public async Task<IHttpActionResult> Post(List<SafeSettlementRowDTO> dto, DateTime? date = null)
        {
            var result = await _moneySafesBusiness.SaveSettlementAsync(dto, date ?? DateTime.Now);
           
            return result
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }

        [ApiPermissionFilter(110)]
        [Route("api/safes/{id}/settlement/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] DateSM sm, string id = null)
        {
            sm = sm ?? new DateSM();

            var data = _moneySafesBusiness.GetSafeStatement(id, sm.FromDate, sm.ToDate);

            string reportName = "SafeStatement.rpt";

            var param = new Dictionary<string, object>
            {
                {"BranchMobile",data.BranchMobile},
                {"BranchAddress",data.BranchAddress},
                {"MoneySafeName",data.SafeName},
                {"StartDate",data.StartDate},
                {"EndDate",data.EndDate},
                {"totalDepits",data.TotalDepits},
                {"TotalCredits",data.TotalCredits},
                {"TotalBalnce",data.FinalBalance}
            };

            var path = ReportService.GeneratePdf(
                reportName,
                null,
                "",
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                param,
                data.Rows);

            return Ok(path);
        }


    }

}

