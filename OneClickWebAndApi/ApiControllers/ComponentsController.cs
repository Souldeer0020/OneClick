using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Helpers;
using OneClickWebAndApi.Responses;
using OneClickWebApi.Data.ImportantFunctions;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class ComponentsController : BaseApiController
    {
        private readonly ComponentBusiness _componentBusiness;

        public ComponentsController(ComponentBusiness componentBusiness)
        {
            _componentBusiness = componentBusiness;
        }

        [ApiPermissionFilter(61)]
        [Route("api/Components"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] ComponentSM sm)
        {

            var result = await _componentBusiness.GetAllAsync(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(62)]
        [Route("api/Components"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] ComponentDTO dto)
        {
            await _componentBusiness.AddEditComponentAsync(dto);

            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [ApiPermissionFilter(62)]
        [Route("api/Components/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] ComponentDTO dto)
        {
            await _componentBusiness.AddEditComponentAsync(dto, id);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

        }

        [ApiPermissionFilter(63)]
        [Route("api/Components/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _componentBusiness.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

        [ApiPermissionFilter(110)]
        [Route("api/Components/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] NumberSm sm, int? langIndex = 0)
        {
            sm = sm ?? new NumberSm();

            var data = _componentBusiness.GetComponentReport(
                sm.FromNum,
                sm.ToNum,
                langIndex.Value);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK);

            return Ok(path);
        }
    }

}

