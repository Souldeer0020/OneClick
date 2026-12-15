using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class EmployeeAttendancesController : BaseApiController
    {
        private readonly EmployeesBusiness _employeesBusiness;
        private readonly SessionBusiness _sessionBusiness;

        public EmployeeAttendancesController(EmployeesBusiness employeesBusiness, SessionBusiness sessionBusiness)
        {
            _employeesBusiness = employeesBusiness;
            _sessionBusiness = sessionBusiness;
        }

        [BranchPermissionFilter(285)]
        [Route("api/employee/attendances"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] AttendanceSM sm)
        {
            var result = await _employeesBusiness.GetAttendances(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(118)]
        [Route("api/employee/attendances"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] AttendanceDTO dto)
        {

            int no = await _employeesBusiness.GetEmployeeAttendanceNoAsync();

            dto.No = no;
            dto.BranchId = dto.BranchId;
            var result = await _employeesBusiness.AddEditAttendanceAsync(null, dto);

            if (result != null)
                return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
            else
                return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(118)]
        [Route("api/employee/attendances/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit([FromBody] AttendanceDTO dto, string id)
        {

            dto.Id = id;
            dto.BranchId = dto.BranchId;
            var result = await _employeesBusiness.AddEditAttendanceAsync(id, dto);

            if (result is null)
                return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

        }

        [ApiPermissionFilter(119)]
        [Route("api/employee/attendances/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {

            var result = await _employeesBusiness.DeleteAttendanceAsync(id);

            if (result)
                return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
            else
                return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));


        }
        [ApiPermissionFilter(110)]
        [Route("api/employee/attendances/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] DateSM sm, string employeeId = null, string userId = null, int? langIndex = 0)
        {
            sm = sm ?? new DateSM();

            var data = _employeesBusiness.GetEmployeeAttendanceReport(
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

        [ApiPermissionFilter(110)]
        [Route("api/employee/attendances/{id}/report"), HttpGet]
        public IHttpActionResult PrepareBoonReport(string id)
        {

            var data = _employeesBusiness.GetAttendanceBoon(id);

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