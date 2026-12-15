using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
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
    public class EmployeeIncentivesController : BaseApiController
    {
        private readonly EmployeesBusiness _employeesBusiness;
        private readonly SessionBusiness _sessionBusiness;

        public EmployeeIncentivesController(EmployeesBusiness employeesBusiness, SessionBusiness sessionBusiness)
        {
            _employeesBusiness = employeesBusiness;
            _sessionBusiness = sessionBusiness;
        }

        [BranchPermissionFilter(107)]
        [Route("api/employee/incentives"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] PrizesPunishmentSM sm)
        {
            var result = await _employeesBusiness.GetAllEmployeesPrizesPunishmentAsync(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(108)]
        [Route("api/employee/incentives"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] PrizePunishmentDto dto)
        {
            var result = await _employeesBusiness.AddEditPrizePunishmentAsync(dto, false);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
            
        }

        [BranchPermissionFilter(108)]
        [Route("api/employee/incentives/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit([FromBody] PrizePunishmentDto dto, string id)
        {

            dto.Id = id;
            var result = await _employeesBusiness.AddEditPrizePunishmentAsync(dto, true);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }

        [ApiPermissionFilter(120)]
        [Route("api/employee/incentives/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {

            var result = await _employeesBusiness.DeletePrizePunishmentAsync(id);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }
        [ApiPermissionFilter(110)]
        [Route("api/EmployeeIncentives/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] DateNumberSM sm, string employeeId = null, string userId = null, int? langIndex = 0)
        {
            sm = sm ?? new DateNumberSM();

            var data = _employeesBusiness.GetPrizesPunishmentsReport(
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
                CurrentUser.SysK,
                data.Pairs);

            return Ok(path);
        }
    }
}