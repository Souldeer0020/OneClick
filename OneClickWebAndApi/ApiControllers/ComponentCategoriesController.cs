using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class ComponentCategoriesController : BaseApiController
    {
        private readonly ComponentCategoryBusiness _componentCategoryBusiness;

        public ComponentCategoriesController(ComponentCategoryBusiness componentCategoryBusiness)
        {
            _componentCategoryBusiness = componentCategoryBusiness;
        }

        [ApiPermissionFilter(242)]
        [Route("api/ComponentCategories"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto)
        {

            var result = await _componentCategoryBusiness.GetAllAsync(dto);
            return Ok(result);
        }

        [ApiPermissionFilter(243)]
        [Route("api/ComponentCategories"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] ComponentCategoryDTO dto)
        {
            await _componentCategoryBusiness.AddEditAsync(dto);

            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [ApiPermissionFilter(243)]
        [Route("api/ComponentCategories/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] ComponentCategoryDTO dto)
        {
            await _componentCategoryBusiness.AddEditAsync(dto, id);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

        }

        [ApiPermissionFilter(244)]
        [Route("api/ComponentCategories/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _componentCategoryBusiness.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }


    }

}

