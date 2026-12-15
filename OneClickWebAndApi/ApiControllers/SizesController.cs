using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class SizesController : BaseApiController
    {
        private readonly SizeBusiness _sizeBusiness;

        public SizesController(SizeBusiness sizeBusiness)
        {
            _sizeBusiness = sizeBusiness;
        }

        [ApiPermissionFilter(250)]
        [Route("api/Sizes"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto)
        {
            var result = await _sizeBusiness.GetAllAsync(dto);
            return Ok(result);
        }

        [ApiPermissionFilter(251)]
        [Route("api/Sizes"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] SizesDTO dto)
        {
            var result = await _sizeBusiness.AddEditSizeAsync(dto);

            return result != null
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(251)]
        [Route("api/Sizes/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] SizesDTO dto)
        {
            dto.Id = id;
            var result = await _sizeBusiness.AddEditSizeAsync(dto);

            return result != null
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(252)]
        [Route("api/Sizes/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _sizeBusiness.DeleteSizeAsync(id);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

    }

}

