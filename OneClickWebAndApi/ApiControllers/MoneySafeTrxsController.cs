using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class MoneySafeTrxsController : BaseApiController
    {
        private readonly MoneySafeTransacionsBusiness _safesBusiness;

        public MoneySafeTrxsController(MoneySafeTransacionsBusiness safesBusiness)
        {
            _safesBusiness = safesBusiness;
        }

        [ApiPermissionFilter(260)]
        [Route("api/MoneySafesTrxs"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] MoneySafeTRansactionSM sm)
        {

            var result = await _safesBusiness.GetAllAsync(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(260)]
        [Route("api/MoneySafesTrxs/{id}"), HttpGet]
        public IHttpActionResult Get(string id)
        {

            var result = _safesBusiness.GetByID(id);
            return Ok(result);
        }
        [ApiPermissionFilter(261)]
        [Route("api/MoneySafesTrxs"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] MoneySafesTrxsDto dto)
        {
            var result = await _safesBusiness.AddEditMoneySafesTrxsAsync(null, dto);

            return result
            ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(261)]
        [Route("api/MoneySafesTrxs/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] MoneySafesTrxsDto dto)
        {
            var result = await _safesBusiness.AddEditMoneySafesTrxsAsync(id, dto);

            return result
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(262)]
        [Route("api/MoneySafesTrxs/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _safesBusiness.DeleteMoneySafeTransactionAsync(id);

            return result
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }
    }

}

