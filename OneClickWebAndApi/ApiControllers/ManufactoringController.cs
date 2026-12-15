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
    public class ManufactoringController : BaseApiController
    {
        private readonly ManufactoringBusiness _manufactoringBusiness;

        public ManufactoringController(ManufactoringBusiness manufactoringBusiness)
        {
            _manufactoringBusiness = manufactoringBusiness;
        }

        [ApiPermissionFilter(267)]
        [Route("api/Manufactoring"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto)
        {
            var result = await _manufactoringBusiness.GetAllAsync(dto);
            return Ok(result);
        }

        [ApiPermissionFilter(267)]
        [Route("api/Manufactoring/{id}"), HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {
            var result = await _manufactoringBusiness.GetManufactoringByIdAsync(id);
            return Ok(result);
        }

        [BranchPermissionFilter(268)]
        [Route("api/Manufactoring"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] ManufactoringDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Ok(Messages.DataRequired));
            }
            var result = await _manufactoringBusiness.AddEditManufactoringAsync(dto);

            return result != null
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(268)]
        [Route("api/Manufactoring/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] ManufactoringDTO dto)
        {
            dto.Id = id;
            var result = await _manufactoringBusiness.AddEditManufactoringAsync(dto);
            return result != null
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(269)]
        [Route("api/Manufactoring/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _manufactoringBusiness.DeleteManufactoringAsync(id);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

    }

}

