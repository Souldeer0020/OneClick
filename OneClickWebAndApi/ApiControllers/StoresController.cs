using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class StoresController : BaseApiController
    {
        private readonly StoreBusiness _storeBusiness;

        public StoresController(StoreBusiness storeBusiness)
        {
            _storeBusiness = storeBusiness;
        }

        [Route("api/Stores"), HttpGet]
        public async Task<IHttpActionResult> Post()
        {
            var result = await _storeBusiness.GetAllStores();

            return Ok(result);
        }

        [Route("api/Stores"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] StoreDTO dto)
        {
            await _storeBusiness.AddEditStoreAsync(dto, false);

            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [Route("api/Stores/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] StoreDTO dto)
        {
            dto.Id = id;
            await _storeBusiness.AddEditStoreAsync(dto, true);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }

        [Route("api/Stores/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _storeBusiness.DeleteStoreAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }
    }
}

