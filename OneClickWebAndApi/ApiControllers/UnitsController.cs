using OneClickBusiness.Base;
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
    public class UnitsController : BaseApiController
    {
        private readonly UnitBusiness _unitBusiness;

        public UnitsController(UnitBusiness unitBusiness)
        {
            _unitBusiness = unitBusiness;
        }

        //[ApiPermissionFilter(67)]
        //[Route("api/Units"), HttpGet]
        //public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto)
        //{
        //    var result = await _unitBusiness.GetAllAsync(dto);
        //    return Ok(result);
        //}

        [ApiPermissionFilter(67)]
        [Route("api/Units/{id}"), HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {
            var result = await _unitBusiness.GetByIdAsync(id);
            return Ok(result);
        }

        [ApiPermissionFilter(68)]
        [Route("api/Units"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] UnitDTO dto)
        {
            var result = await _unitBusiness.AddEditUnitAsync(dto);
            return Ok(ApiResponse<UnitVM>.Ok(Messages.AddedSuccessfully));
        }

        [ApiPermissionFilter(68)]
        [Route("api/Units/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, UnitDTO dto)
        {
            await _unitBusiness.AddEditUnitAsync(dto, id);
            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }

        [ApiPermissionFilter(69)]
        [Route("api/Units/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _unitBusiness.DeleteUnitAsync(id);
            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }
    }
}