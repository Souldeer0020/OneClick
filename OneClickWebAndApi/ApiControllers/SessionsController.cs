using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.ModelsMenue;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;
using static OneClickData.Extentions.DataTableExtensions;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class SessionsController : BaseApiController
    {
        private readonly SessionBusiness _sessionBusiness;
        private readonly AuthBusiness _authBusiness;

        public SessionsController(SessionBusiness sessionBusiness, AuthBusiness authBusiness)
        {
            _sessionBusiness = sessionBusiness;
            _authBusiness = authBusiness;
        }

        [BranchPermissionFilter(80)]
        [Route("api/Sessions"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] SessionSM sm)
        {
            var result = await _sessionBusiness.GetCasherSessions(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(116)]
        [Route("api/Sessions/{id}"), HttpGet]
        public async Task<IHttpActionResult> GetSessionDetails([FromUri] PaginationDTO dto, string id)
        {
            var obj = await _sessionBusiness.GetSessionDetails(id);

            var dataTable = _sessionBusiness.GetSessionDetailsRows(id);
            var rows = DataTableToList<SessionDetailsRowVM>(dataTable);
     
            var totalCounts = rows.Count;

            var pagedRows = rows
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList();

            var paged = PagedResponse<SessionDetailsRowVM, SessionDetailsVM>.Create(
                pagedRows,
                dto.Page,
                dto.PageSize,
                totalCounts,
                obj); return Ok(paged);
        }

        [ApiPermissionFilter(110)]
        [Route("api/bills/sessions/{id}/report"), HttpGet]
        public async Task<IHttpActionResult> PrepareSessionDetailsReport(string id)
        {
            var data = await _sessionBusiness.GetSessionDetailsReportAsync(id);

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

        [Route("api/Sessions/Current"), HttpGet]
        public async Task<IHttpActionResult> GetSessionTotal()
        {
            var sessionId = await _sessionBusiness.GetCurrentSessionId();
            if (string.IsNullOrEmpty(sessionId))

                return Ok(new SessionDetailsResponse());

            var obj = await _sessionBusiness.GetSessionTotalAsync(sessionId, CurrentUser.SysK);
            var result = new SessionDetailsResponse
            {
                SessionId = sessionId,
                OpenBalance = obj.openBalance,
                InMoney = obj.InMoney,
                VisaInMoney = obj.VisaInMoney,
                OutMoney = obj.OutMoney,
                Balance = obj.Balance,
            };
            return Ok(result);
        }

        [Route("api/Sessions/Start"), HttpPost]
        public async Task<IHttpActionResult> Start(decimal preBalance)
        {
            var sessionId = await _sessionBusiness.GetCurrentSessionId();

            if (string.IsNullOrWhiteSpace(sessionId))
            {
                var result = await _sessionBusiness.StartOrGetSessionAsync(preBalance);

                return result!=null
                    ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.ShiftStartedSuccessfully))
                    : Content(HttpStatusCode.BadRequest, ApiResponse<object>.Fail(Messages.ShiftStartedSuccessfully, 400));

            }
            else
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Fail(Messages.SessionAlreadyStarted, 400));
            }
        }

        [Route("api/Sessions/Close"), HttpPost]
        public async Task<IHttpActionResult> Close(decimal casherFinalValue)
        {
            var sessionId = await _sessionBusiness.GetCurrentSessionId();

            SessionDetails s = await _sessionBusiness.GetSessionTotalAsync(sessionId, CurrentUser.SysK);

            var result = await _sessionBusiness.CloseSessionAsync(sessionId, s.Balance, casherFinalValue);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.SessionClosedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(110)]
        [Route("api/Sessions/Recalculate"), HttpPost]
        public async Task<IHttpActionResult> RecalculateFinalBalanceForAllShift()
        {
            var sessionId = await _sessionBusiness.GetCurrentSessionId();

            if (string.IsNullOrWhiteSpace(sessionId))
            {
                return Ok(ApiResponse<object>.Fail(Messages.ShiftMustBeOpened, 400));
            }
            var result = await _sessionBusiness.RecalculateFinalBalanceForAllShift();

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.SessionsUpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(110)]
        [Route("api/Sessions/{id}/OpenBalance"), HttpPut]
        public async Task<IHttpActionResult> UpdateOpeningBalance(string id, decimal newPreBalance, DateTime fromDate, DateTime? toDate = null)
        {
            var sessionId = await _sessionBusiness.GetCurrentSessionId();

            if (string.IsNullOrWhiteSpace(sessionId))
            {
                return Ok(ApiResponse<object>.Fail(Messages.ShiftMustBeOpened, 400));
            }

            var result = await _sessionBusiness.UpdateOpeningBalanceAsync(id, newPreBalance, fromDate, toDate);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(110)]
        [Route("api/Sessions/{id}/FinalValue"), HttpPut]
        public async Task<IHttpActionResult> UpdateCasherFinalValue(string id, decimal casherFinalValue, DateTime fromDate, DateTime? toDate = null)
        {
            var sessionId = await _sessionBusiness.GetCurrentSessionId();

            if (string.IsNullOrWhiteSpace(sessionId))
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Fail(Messages.ShiftMustBeOpened, 400));

            }

            var result = await _sessionBusiness.UpdateCasherFinalValueAsync(id, casherFinalValue, fromDate, toDate);
            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(110)]
        [Route("api/bills/sessions/report"), HttpGet]
        public IHttpActionResult PrepareComponentReport([FromUri] DateNumberSM sm, string userId = null, int? branchId = null, int? langIndex = 0)
        {
            var data = _sessionBusiness.GetSessionReport(sm, userId, langIndex, branchId);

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

        [ApiPermissionFilter(110)]
        [Route("api/bills/sessions/{id}/daily-sales/report"), HttpGet]
        public async Task<IHttpActionResult> PrepareDailySalesReport(string id, int langIndex)
        {
            var data = await _sessionBusiness.GetDailySalesReport(id, langIndex);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                null,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                data.Pairs,
                data.Items);

            return Ok(path);
        }

        [ApiPermissionFilter(110)]
        [Route("api/bills/sessions/{id}/selected/report"), HttpGet]
        public IHttpActionResult PrepareSelectedSessionReport(string id,int langIndex=0)
        {
            var data = _sessionBusiness.GetSelectedSessionReport(id, langIndex);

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

    }

}