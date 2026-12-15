using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.WebDTO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [SessionKeyFilter]
    [Auth.JwtAuthentication]
    public class EmployeeConsumptionsController : BaseApiController
    {
        private readonly EmployeesBusiness _employeesBusiness;
        private readonly SessionBusiness _sessionBusiness;


        public EmployeeConsumptionsController(EmployeesBusiness employeesBusiness, SessionBusiness sessionBusiness)
        {
            _employeesBusiness = employeesBusiness;
            _sessionBusiness = sessionBusiness;
        }

        [BranchPermissionFilter(100)]
        [Route("api/employee/consumptions"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] EmployeeConsumptionSM sm)
        {
            var result = await _employeesBusiness.GetAllEmployeesConsumptionAsync(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(100)]
        [Route("api/employee/consumptions/{id}"), HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {
            var result = await _employeesBusiness.GetEmployeeConsumptionByIdAsync(id);
            return Ok(result);
        }

        [BranchPermissionFilter(99)]
        [Route("api/employee/consumptions"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] EmployeeConsumptionWebDTO dto)
        {
            Validate(dto);

            var details = dto.Details
                .Select((item, index) => new EmployeeConsumptionDetailDTO
                {
                    Id = item.Id,
                    RowNo = index + 1,
                    Quantity = item.Quantity,
                    UnitId = item.UnitId,
                    Price = item.Price,
                    IsItem = item.IsItem
                })
                .ToList();

            string sessionId = await _sessionBusiness.GetCurrentSessionId();
            int no = await _employeesBusiness.GetEmployeeConsumptionNoAsync();
            var businessDto = new EmployeeConsumptionDTO
            {
                No = no,
                EmployeeId = dto.EmployeeId,
                Notes = dto.Notes,
                BranchId = dto.BranchId,
                SessionId = sessionId,
                StoreId = dto.StoreId,
                Details = details

            };
            var result = await _employeesBusiness.AddEditEmployeeConsumptionAsync(businessDto, false);

            if (result != null)
                return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
            else
                return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }


        [ApiPermissionFilter(101)]
        [Route("api/employee/consumptions/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _employeesBusiness.DeleteEmployeeConsumptionAsync(id);

            if (result)
                return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
            else
                return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(110)]
        [Route("api/employee/consumptions/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] DateSM sm, string employeeId = null, string userId = null, int? langIndex = 0)
        {
            sm = sm ?? new DateSM();

            var data = _employeesBusiness.GetEmployeeConsumptionsReport(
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
        private void Validate(EmployeeConsumptionWebDTO dto)
        {
            if (dto == null)
                throw new BadRequestException(Messages.InvalidRequestData);

            if (string.IsNullOrWhiteSpace(dto.EmployeeId))
                throw new BadRequestException(Messages.EmployeeIdRequired);

            if (dto.Details == null || !dto.Details.Any())
                throw new BadRequestException(Messages.DetailsRequired);
        }
    }
}