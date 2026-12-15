using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.SearchModel;
using System.Threading.Tasks;
using System.Web.Http;
using OneClickBusiness.Base;
using System.Security.Claims;
using OneClickWebApi.Data.ImportantFunctions;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.Filters;
using OneClickData.Services;
using OneClickBusiness.ReportMaker;
using System.Net;

namespace OneClickWebAndApi.ApiControllers
{
    [SessionKeyFilter]
    [Auth.JwtAuthentication]
    public class AccountsController : BaseApiController
    {
        private readonly AccountsBusiness _accountsBusiness;
        private readonly ReportFunctions _reportFunctions;

        public AccountsController(AccountsBusiness accountsBusiness, ReportFunctions reportFunctions)
        {
            _accountsBusiness = accountsBusiness;
            _reportFunctions = reportFunctions;
        }

        [BranchPermissionFilter(5)]
        [Route("api/Accounts/Captain"), HttpGet]
        public async Task<IHttpActionResult> GetCaptainAccounts([FromUri] PaginationDTO dto, [FromUri] CaptainAccountsSM sm)
        {
            if (!ModelState.IsValid)
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Fail(Messages.DataRequired, 400));

            var result = await _accountsBusiness.GetCaptainAccountsAsync(dto, sm);
            return Ok(result);
        }
      
        [ApiPermissionFilter(110)]
        [Route("api/Accounts/Captain/{captainId}/report"), HttpGet]
        public async Task<IHttpActionResult> PrepareReport(string captainId, string sessionId, int langIndex = 0)
        {
            var data = await _reportFunctions.PrintCaptainAccountReport(captainId, sessionId,langIndex);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                data.Pairs);

            return Ok(path);
        }

        [BranchPermissionFilter(53)]
        [Route("api/Accounts/Dues"), HttpGet]
        public IHttpActionResult GetDues([FromUri] PaginationDTO dto, [FromUri] NumberSm sm)
        {

            var result = _accountsBusiness.GetDues(dto, sm);
            return Ok(result);
        }
        [BranchPermissionFilter(52)]
        [Route("api/Accounts/Debts"), HttpGet]
        public IHttpActionResult GetDebts([FromUri] PaginationDTO dto, [FromUri] NumberSm sm)
        {

            var result = _accountsBusiness.GetDebts(dto, sm);
            return Ok(result);
        }


    }
}

