using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.WebDTO;
using OneClickWebApi.Data.ImportantFunctions;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class EmployeePaymentsController : BaseApiController
    {
        private readonly EmployeesBusiness _employeesBusiness;
        private readonly SessionBusiness _sessionBusiness;

        public EmployeePaymentsController(EmployeesBusiness employeesBusiness, SessionBusiness sessionBusiness)
        {
            _employeesBusiness = employeesBusiness;
            _sessionBusiness = sessionBusiness;
        }

        [BranchPermissionFilter(105)]
        [Route("api/employee/payments"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] AdvanceSM sm)
        {
            var result = await _employeesBusiness.GetEmployeesPayments(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(106)]
        [Route("api/employee/payments"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] EmployeePaymentWebDto dto)
        {
            string sessionId = await _sessionBusiness.GetCurrentSessionId();
            int no = await _employeesBusiness.GetEmployeePaymentNoAsync();
            var businessDto = new EmployeePaymentDto
            {
                No = no,
                EmployeeId = dto.EmployeeId,
                Value = dto.Value,
                Notes = dto.Notes,
                Date = dto.Date,
                SessionId = sessionId,
                safes = dto.Safes,
                BranchId = dto.BranchId
            };
            var result = await _employeesBusiness.AddEditEmployeePaymentAsync(businessDto, false);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(106)]
        [Route("api/employee/payments/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit([FromBody] EmployeePaymentWebDto dto, string id)
        {
            var businessDto = new EmployeePaymentDto
            {
                ID = id,
                EmployeeId = dto.EmployeeId,
                Value = dto.Value,
                Notes = dto.Notes,
                Date = dto.Date,
                safes = dto.Safes,
                BranchId = dto.BranchId
            };
            var result = await _employeesBusiness.AddEditEmployeePaymentAsync(businessDto, true);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(230)]
        [Route("api/employee/payments/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {

            var result = await _employeesBusiness.DeleteEmployeePaymentAsync(id);

            return result
                     ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                     : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }

        [ApiPermissionFilter(110)]
        [Route("api/EmployeePayments/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] DateSM sm, string employeeId = null, string userId = null, int? langIndex = 0)
        {
            sm = sm ?? new DateSM();

            var data = _employeesBusiness.GetEmployeesPaymentsReport(
                sm.FromDate,
                sm.ToDate,
                employeeId,
                userId,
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

