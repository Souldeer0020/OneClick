using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class TablesController : BaseApiController
    {
        private readonly TableBusiness _tableBusiness;

        public TablesController(TableBusiness tableBusiness)
        {
            _tableBusiness = tableBusiness;
        }

        [BranchPermissionFilter(81)]
        [Route("api/Tables"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] TableSM sm)
        {
            var result = await _tableBusiness.GetAllAsync(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(82)]
        [Route("api/Tables"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] TableDTO dto)
        {
            int maxNo = await _tableBusiness.GetMaxNo(dto.BranchId, dto.TableCategoryId);
            dto.No = maxNo;
            await _tableBusiness.AddEditTableAsync(dto, false);

            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [BranchPermissionFilter(82)]
        [Route("api/Tables/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] TableDTO dto)
        {
            dto.Id = id;
            await _tableBusiness.AddEditTableAsync(dto, true);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

        }

        [ApiPermissionFilter(83)]
        [Route("api/Tables/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _tableBusiness.DeleteTableAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

    }

}

