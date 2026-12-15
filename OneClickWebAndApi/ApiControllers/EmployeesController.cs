using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.WebDTO;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class EmployeesController : BaseApiController
    {
        private readonly EmployeesBusiness _employeesBusiness;

        public EmployeesController(EmployeesBusiness employeesBusiness)
        {
            _employeesBusiness = employeesBusiness;
        }

        [BranchPermissionFilter(102)]
        [Route("api/employees"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, int? branchId = null)
        {
            var result = await _employeesBusiness.GetAllEmployeeAsync(dto, branchId);
            return Ok(result);
        }

        [BranchPermissionFilter(97)]
        [Route("api/employees"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] EmployeeWebDto dto)
        {
            int no = await _employeesBusiness.GetEmployeeNoAsync();

            var businessDto = new EmployeeDto
            {
                BranchId = dto.BranchId,
                EmpName = dto.EmpName,
                IDNumber = dto.IDNumber,
                Address = dto.Address,
                BirthDate = dto.BirthDate,
                BirthPlace = dto.BirthPlace,
                Mobile = dto.Mobile,
                Phone = dto.Phone,
                Religion = dto.Religion,
                SocialState = dto.SocialState,
                WorkHoursPerDay = dto.WorkHoursPerDay,
                Salary_Value = dto.SalaryValue,
                UnAttendDayPrice = dto.UnAttendDayPrice,
                UnAttendHourPrice = dto.UnAttendHourPrice,
                HourOverPrice = dto.HourOverPrice,
                WeeklyVacationCount = dto.WeeklyVacationCount,
                Salary_Type_id = dto.SalaryTypeId,
                No = no,
                Notes = dto.Notes,
                EmployeeImage = string.IsNullOrEmpty(dto.EmployeeImage) ? null : Convert.FromBase64String(dto.EmployeeImage),
                SalaryDayInMonth = dto.SalaryDayInMonth,
                SalaryDayInWeek = dto.SalaryDayInWeek,
                NotActive = dto.NotActive
            };
            var result = await _employeesBusiness.AddEditEmployeeAsync(businessDto, false);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(97)]
        [Route("api/employees/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] EmployeeWebDto dto)
        {
            var businessDto = new EmployeeDto
            {
                ID = id,
                BranchId = dto.BranchId,
                EmpName = dto.EmpName,
                IDNumber = dto.IDNumber,
                Address = dto.Address,
                BirthDate = dto.BirthDate,
                BirthPlace = dto.BirthPlace,
                Mobile = dto.Mobile,
                Phone = dto.Phone,
                Religion = dto.Religion,
                SocialState = dto.SocialState,
                WorkHoursPerDay = dto.WorkHoursPerDay,
                Salary_Value = dto.SalaryValue,
                UnAttendDayPrice = dto.UnAttendDayPrice,
                UnAttendHourPrice = dto.UnAttendHourPrice,
                HourOverPrice = dto.HourOverPrice,
                WeeklyVacationCount = dto.WeeklyVacationCount,
                Salary_Type_id = dto.SalaryTypeId,
                EmployeeImage = string.IsNullOrEmpty(dto.EmployeeImage) ? null : Convert.FromBase64String(dto.EmployeeImage),
                Notes = dto.Notes,
                SalaryDayInMonth = dto.SalaryDayInMonth,
                SalaryDayInWeek = dto.SalaryDayInWeek,
                NotActive = dto.NotActive
            };

            var result = await _employeesBusiness.AddEditEmployeeAsync(businessDto, true);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(98)]
        [Route("api/employees/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id, string reason)
        {
            var dto = new EmployeeDeleteDto
            {
                ID = id,
                Reason = reason
            };
            var result = await _employeesBusiness.DeleteEmployeeAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }

        //[ApiPermissionFilter(110)]
        //[Route("api/employee/{id}/report"), HttpGet]
        //public IHttpActionResult PrepareEmployeeInfoReport(string id = null, int? langIndex = 0)
        //{

        //    var data = _employeesBusiness.GetEmployeeReport(
        //        id,
        //        langIndex.Value,
        //        "");

        //    var path = ReportService.GeneratePdf(
        //        data.ReportName,
        //        data.Query,
        //        data.ReportTitle,
        //        UserId,
        //        UserName,
        //        SysK,
        //        data.Pairs);

        //    return Ok(path);
        //}

        [BranchPermissionFilter(110)]
        [Route("api/employee/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] NumberSm sm, string employeeId = null, int? langIndex = 0)
        {
            sm = sm ?? new NumberSm();

            var data = _employeesBusiness.GetEmployeesReport(
                sm.FromNum,
                sm.ToNum,
                employeeId,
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

        [Route("api/employees/{id}/statement"), HttpGet]
        public async Task<IHttpActionResult> GetEmployeeStatement(string id, DateTime? startDate = null, DateTime? endDate = null)
        {
            var result = await _employeesBusiness.GetEmployeeStatementAsync(id, startDate, endDate);
            return Ok(result);
        }

        [ApiPermissionFilter(110)]
        [Route("api/employee/{id}/statement/report"), HttpGet]
        public IHttpActionResult PrepareEmployeeStatementReport(string id, DateTime? fromDate = null, DateTime? toDate = null, int langIndex = 0)
        {

            var data = _employeesBusiness.GetEmployeeStatementReport(
                id,
                fromDate,
                toDate,
                langIndex);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                data.Pairs
                );

            return Ok(path);
        }

    }
}

