using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Responses;
using System.Threading.Tasks;
using System.Web.Http;
using OneClickWebAndApi.Filters;
using System.Net;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class AdditionsController : BaseApiController
    {
        private readonly AdditionsBusiness _additionsBusiness;

        public AdditionsController(AdditionsBusiness additionsBusiness)
        {
            _additionsBusiness = additionsBusiness;
        }
        
        [ApiPermissionFilter(236)]
        [Route("api/Additions"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] bool? isBasic = null)
        {

            var result = await _additionsBusiness.GetAllAsync(dto, isBasic);
            return Ok(result);
        }

        [ApiPermissionFilter(236)]
        [Route("api/Additions/{id}"), HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {
            var result = await _additionsBusiness.GetByIdAsync(id);
            return Ok(result);
        }

        [ApiPermissionFilter(237)]
        [Route("api/Additions"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] AddtionDTO dto)
        {
            var isSuccess = await _additionsBusiness.AddEditAsync(dto);

            if (isSuccess)
                return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(237)]
        [Route("api/Additions/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] AddtionDTO dto)
        {
            dto.Id = id;
            var isSuccess = await _additionsBusiness.AddEditAsync(dto);

            if (isSuccess)
                return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
         
            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(238)]
        [Route("api/Additions/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var isSuccess = await _additionsBusiness.DeleteAsync(id);

            if (isSuccess)
                return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

    }
}
