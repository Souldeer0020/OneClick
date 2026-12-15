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
using System;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class EmployeeSalariesController : BaseApiController
    {
        private readonly EmployeesBusiness _employeesBusiness;
        private readonly SessionBusiness _sessionBusiness;


        public EmployeeSalariesController(EmployeesBusiness employeesBusiness, SessionBusiness sessionBusiness)
        {
            _employeesBusiness = employeesBusiness;
            _sessionBusiness = sessionBusiness;
        }

        [BranchPermissionFilter(114)]
        [Route("api/employee/salaries"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] SalarySM sm)
        {
            if (sm == null)
                sm = new SalarySM();

            if (sm.Month != null || sm.Year != null)
            {
                string sessionId = await _sessionBusiness.GetCurrentSessionId();

                await _employeesBusiness.GenerateSalariesAsync(sm.Month ?? DateTime.Now.Month, sm.Year ?? DateTime.Now.Year, sessionId);
            }
            sm.Month += 1;
            var result = await _employeesBusiness.GetEmployeeSalaries(dto, sm);
            return Ok(result);
        }
        [Route("api/employee/salaries/{id}"), HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {
            string sessionId = await _sessionBusiness.GetCurrentSessionId();

            var result = await _employeesBusiness.GetSalaryFullDetails(id);
            return Ok(result);
        }

        [BranchPermissionFilter(115)]
        [Route("api/employee/salaries"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] GiveSalaryDto dto)
        {
            var result = await _employeesBusiness.GiveSalaryAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        //[ApiPermissionFilter(25)]
        //[Route("api/employee/salaries/{id}"), HttpPut]
        //public async Task<IHttpActionResult> Edit([FromBody] SalaryDTO dto, string id)
        //{
        //    string sessionId = await _sessionBusiness.GetCurrentSessionId();

        //    var result = await _employeesBusiness.AddOrUpdateSalaryAsync(
        //        id, dto.EmployeeId, dto.DueDate, dto.ReceveDate, dto.StandardValue, dto.ExtraValue,
        //        dto.DiscountValue, dto.NetSalary, dto.ReceveValue, dto.SalaryTypeId, dto.Month, dto.Year, sessionId);

        //    return result != null
        //        ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
        //        : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        //}

        [Route("api/employee/salaries/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {

            var result = await _employeesBusiness.DeleteSalaryAsync(id);

            return result 
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(110)]
        [Route("api/employee-salaries/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] DateNumberSM sm, string employeeId = null, string userId = null, int? langIndex = 0)
        {
            sm = sm ?? new DateNumberSM();

            var data = _employeesBusiness.GetSalariesReport(
                sm.FromNum,
                sm.ToNum,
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