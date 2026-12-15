using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class HallsController : BaseApiController
    {
        private readonly TableCategoriesBusiness _tableCategoriesBusiness;

        public HallsController(TableCategoriesBusiness tableCategoriesBusiness)
        {
            _tableCategoriesBusiness = tableCategoriesBusiness;
        }

        [BranchPermissionFilter(247)]
        [Route("api/Halls"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, int? branchId=null)
        {
            var result = await _tableCategoriesBusiness.GetAllAsync(dto, branchId);
            return Ok(result);
        }

        [BranchPermissionFilter(248)]
        [Route("api/Halls"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] TablesCategoryDTO dto)
        {
            var result = await _tableCategoriesBusiness.AddEditTablesCategoryAsync(dto, false);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(248)]
        [Route("api/Halls/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] TablesCategoryDTO dto)
        {
            dto.Id = id;
            var result = await _tableCategoriesBusiness.AddEditTablesCategoryAsync(dto, true);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(249)]
        [Route("api/Halls/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _tableCategoriesBusiness.DeleteAsync(id);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

    }
}

