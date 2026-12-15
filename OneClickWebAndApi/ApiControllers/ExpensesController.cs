using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebApi.Data.ImportantFunctions;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class ExpensesController : BaseApiController
    {
        private readonly ExpensesBusiness _expensesBusiness;
        private readonly SessionBusiness _sessionBusiness;

        public ExpensesController(ExpensesBusiness expensesBusiness, SessionBusiness sessionBusiness)
        {
            _expensesBusiness = expensesBusiness;
            _sessionBusiness = sessionBusiness;
        }

        [BranchPermissionFilter(9)]
        [Route("api/Expenses"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] ExpencesSM sm)
        {
            var result = await _expensesBusiness.GetAllAsync(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(8)]
        [Route("api/Expenses"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] ExpenceDTO dto)
        {
            string sessionId = await _sessionBusiness.GetCurrentSessionId();

            dto.No = await _expensesBusiness.GetNoAsync();
            dto.Session_Id = sessionId;
            dto.Casher_Id = CurrentUser.UserId;
            var result = await _expensesBusiness.AddEditExpencesAsync(dto, false);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(8)]
        [Route("api/Expenses/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] ExpenceDTO dto)
        {
            dto.Id = id;
            var result = await _expensesBusiness.AddEditExpencesAsync(dto, true);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(44)]
        [Route("api/Expenses/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _expensesBusiness.DeleteExpenceAsync(id);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(110)]
        [Route("api/Expenses/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] DateNumberSM sm, string sideId = null, int? langIndex = 0)
        {
            sm = sm ?? new DateNumberSM();

            var data = _expensesBusiness.GetExpencesReport(
                sm.FromNum,
                sm.ToNum,
                sm.FromDate,
                sm.ToDate,
                sideId,
                langIndex.Value);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK
                );

            return Ok(path);
        }

        [ApiPermissionFilter(110)]
        [Route("api/Expenses/small-report"), HttpGet]
        public IHttpActionResult PrepareSmallReport([FromUri] DateNumberSM sm, string sideId = null, int? langIndex = 0)
        {
            sm = sm ?? new DateNumberSM();

            var data = _expensesBusiness.GetExpencesSmallReport(
                sm.FromNum,
                sm.ToNum,
                sm.FromDate,
                sm.ToDate,
                sideId,
                langIndex.Value);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK
                );

            return Ok(path);
        }
    }

}

