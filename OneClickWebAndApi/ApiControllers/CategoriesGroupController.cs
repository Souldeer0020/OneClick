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
    public class CategoriesGroupController : BaseApiController
    {
        private readonly CategoryGroupBusiness _categoriesGroupBusiness;

        public CategoriesGroupController(CategoryGroupBusiness categoriesGroupBusiness)
        {
            _categoriesGroupBusiness = categoriesGroupBusiness;
        }

        [ApiPermissionFilter(239)]
        [Route("api/CategoriesGroup"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto)
        {

            var result = await _categoriesGroupBusiness.GetAllAsync(dto);
            return Ok(result);
        }

        [ApiPermissionFilter(239)]
        [Route("api/CategoriesGroup/{id}"), HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {
            var result = await _categoriesGroupBusiness.GetByIdAsync(id);
            return Ok(result);
        }
        
        [ApiPermissionFilter(240)]
        [Route("api/CategoriesGroup"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] CategoriesGroupDTO dto)
        {
            var isSuccess = await _categoriesGroupBusiness.AddEditAsync(dto);

            if (isSuccess)
                return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }

        [ApiPermissionFilter(240)]
        [Route("api/CategoriesGroup/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] CategoriesGroupDTO dto)
        {

            var isSuccess = await _categoriesGroupBusiness.AddEditAsync(dto, id);

            if (isSuccess)
                return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(241)]
        [Route("api/CategoriesGroup/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var isSuccess = await _categoriesGroupBusiness.DeleteAsync(id);
            if (isSuccess)
                return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileDeleting, 500));

        }

    }

}

