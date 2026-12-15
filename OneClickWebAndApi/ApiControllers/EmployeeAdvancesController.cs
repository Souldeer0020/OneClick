using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.WebDTO;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class EmployeeAdvancesController : BaseApiController
    {
        private readonly EmployeesBusiness _employeesBusiness;
        private readonly SessionBusiness _sessionBusiness;
        public EmployeeAdvancesController(EmployeesBusiness employeesBusiness, SessionBusiness sessionBusiness)
        {
            _employeesBusiness = employeesBusiness;
            _sessionBusiness = sessionBusiness;
        }

        [BranchPermissionFilter(103)]
        [Route("api/employee/advances"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] AdvanceSM sm)
        {
            var result = await _employeesBusiness.GetEmployeesAdvances(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(104)]
        [Route("api/employee/advances"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] EmployeeAdvanceWebDTO dto)
        {
            int no = await _employeesBusiness.GetEmployeeAdvanceNoAsync();
            string sessionId = await _sessionBusiness.GetCurrentSessionId();
            var businessDto = new EmployeeAdvanceDTO
            {
                No = no,
                EmployeeId = dto.EmployeeId,
                Value = dto.Value,
                BranchId = dto.BranchId,
                Notes = dto.Notes,
                Date = dto.Date,
                DueDate = dto.DueDate,
                UserId = CurrentUser.UserId,
                SessionId = sessionId,
                safes = dto.Safes
            };
            await _employeesBusiness.AddEditEmployeeAdvanceAsync(businessDto);

            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [BranchPermissionFilter(104)]
        [Route("api/employee/advances/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit([FromBody] EmployeeAdvanceWebDTO dto, string id)
        {
            string sessionId = await _sessionBusiness.GetCurrentSessionId();
            var businessDto = new EmployeeAdvanceDTO
            {
                Id = id,
                EmployeeId = dto.EmployeeId,
                Value = dto.Value,
                BranchId = dto.BranchId,
                Notes = dto.Notes,
                Date = dto.Date,
                DueDate = dto.DueDate,
                UserId = CurrentUser.UserId,
                SessionId = sessionId,
                safes = dto.Safes
            };

            await _employeesBusiness.AddEditEmployeeAdvanceAsync(businessDto);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }


        [ApiPermissionFilter(117)]
        [Route("api/employee/advances/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {

            await _employeesBusiness.DeleteEmployeeAdvanceAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

        [ApiPermissionFilter(110)]
        [Route("api/employee/advances/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] DateSM sm, string employeeId = null, int? langIndex = 0)
        {
            sm = sm ?? new DateSM();

            var data = _employeesBusiness.GetEmployeeAdvancesReport(
                sm.FromDate,
                sm.ToDate,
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
    }
}

