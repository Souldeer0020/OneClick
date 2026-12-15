using OneClickBusiness.Business;
using OneClickBusiness.Common.Enums;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class InventoryVoucherController : BaseApiController
    {
        private readonly InventoryVoucherBusiness _inventoryVoucherBusiness;
        private readonly PermissionBusiness _permissionBusiness;

        public InventoryVoucherController(InventoryVoucherBusiness inventoryVoucherBusiness, PermissionBusiness permissionBusiness)
        {
            _inventoryVoucherBusiness = inventoryVoucherBusiness;
            _permissionBusiness = permissionBusiness;
        }

        [BranchAccessFilter]
        [Route("api/inventory/vouchers"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] VoucherSM sm)
        {
            if (!CurrentUser.IsAdmin)
            {
                if (sm.Type == VoucherType.Exchange)
                {
                    //  صرف
                    int exchangePermissionId = 21;

                    var hasRefundPermission = await _permissionBusiness.HasPermissionAsync(exchangePermissionId);
                    if (!hasRefundPermission)
                        return Content(HttpStatusCode.Forbidden, ApiResponse<object>.Fail(Messages.PermissionDenied, 400));
                }
                else
                {  
                    //  استلام
                    int receiptPermissionId = 22;

                    var hasRefundPermission = await _permissionBusiness.HasPermissionAsync(receiptPermissionId);
                    if (!hasRefundPermission)
                        return Content(HttpStatusCode.Forbidden, ApiResponse<object>.Fail(Messages.PermissionDenied, 400));
                }
            }

            var result = await _inventoryVoucherBusiness.GetVouchers(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(122)]
        [Route("api/inventory/vouchers/{id}"), HttpGet]
        public async Task<IHttpActionResult> GetVoucherDetails(string id)
        {
            var result = await _inventoryVoucherBusiness.GetVoucherDetails(id);
            return Ok(result);
        }
    }

}

