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
    public class VendorsDiscountController : BaseApiController
    {
        private readonly VendorBusiness _vendorBusiness;
        private readonly SessionBusiness _sessionBusiness;

        public VendorsDiscountController(VendorBusiness vendorBusiness, SessionBusiness sessionBusiness)
        {
            _vendorBusiness = vendorBusiness;
            _sessionBusiness = sessionBusiness;
        }

        [BranchPermissionFilter(227)]
        [Route("api/vendor/discounts"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] VendorDiscountsSM sm)
        {
            var result = await _vendorBusiness.GetVendorDiscounts(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(228)]
        [Route("api/vendor/discounts"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] VendorDiscountDTO dto)
        {
            var sessionId = await _sessionBusiness.GetCurrentSessionId();

            dto.No = await _vendorBusiness.GetVendorNoAsync();
            dto.SessionId = sessionId;
            dto.BranchId = dto.BranchId;
            dto.UserId = CurrentUser.UserId;
            var result = await _vendorBusiness.SaveVendorDiscountAsync(dto);

            if (result != null)
                return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
            else
                return Ok(ApiResponse<object>.Ok(Messages.ErrorWhileSaving));
        }

        [BranchPermissionFilter(228)]
        [Route("api/vendor/discounts/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] VendorDiscountDTO dto)
        {
            var sessionId = await _sessionBusiness.GetCurrentSessionId();

            dto.Id = id;
            dto.SessionId = sessionId;
            dto.BranchId = dto.BranchId;
            dto.UserId = CurrentUser.UserId;
            await _vendorBusiness.SaveVendorDiscountAsync(dto);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }

        [ApiPermissionFilter(229)]
        [Route("api/vendor/discounts/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _vendorBusiness.DeleteVendorDiscountAsync(id, CurrentUser.UserId);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

    }
}

