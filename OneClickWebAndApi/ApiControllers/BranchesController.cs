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
    public class BranchesController : BaseApiController
    {
        private readonly BranchBusiness _branchBusiness;

        public BranchesController(BranchBusiness branchBusiness)
        {
            _branchBusiness = branchBusiness;
        }

        [Route("api/branches"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] BranchDTO dto)
        {

            await _branchBusiness.AddEditBranchAsync(dto, false);

            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [Route("api/branches/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(int id, [FromBody] BranchDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Fail(Messages.DataRequired, 400));
            }
            dto.Id = id;
            await _branchBusiness.AddEditBranchAsync(dto, true);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }

        [Route("api/branches/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(int id)
        {
            await _branchBusiness.DeleteBranchAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }



    }
}

