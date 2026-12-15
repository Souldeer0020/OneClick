using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickWebAndApi.Auth;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [JwtAuthentication]
    [SessionKeyFilter]
    public class DeliveryAreaCostsController : BaseApiController
    {
        private readonly DeliveryAreaCostsBusiness _deliveryAreaCostsBusiness;

        public DeliveryAreaCostsController(DeliveryAreaCostsBusiness deliveryAreaCostsBusiness)
        {
            _deliveryAreaCostsBusiness = deliveryAreaCostsBusiness;
        }

        [ApiPermissionFilter(253)]
        [Route("api/DeliveryAreaCosts"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto)
        {
            var result = await _deliveryAreaCostsBusiness.GetAllAsync(dto);
            return Ok(result);
        }

        [ApiPermissionFilter(254)]
        [Route("api/DeliveryAreaCosts"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] DeliveryAreaCostDTO dto)
        {
            var isSuccess = await _deliveryAreaCostsBusiness.AddEditDeliveryAreaAsync(dto);

            if (isSuccess)
                return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(254)]
        [Route("api/DeliveryAreaCosts/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] DeliveryAreaCostDTO dto)
        {
            dto.Id = id;
            var isSuccess = await _deliveryAreaCostsBusiness.AddEditDeliveryAreaAsync(dto);

            if (isSuccess)
                return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(255)]
        [Route("api/DeliveryAreaCosts/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var isSuccess = await _deliveryAreaCostsBusiness.DeleteDeliveryAreaAsync(id);

            if (isSuccess)
                return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

    }

}

