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
    public class ClientsDiscountController : BaseApiController
    {
        private readonly ClientsBusiness _clientsBusiness;
        private readonly SessionBusiness _sessionBusiness;

        public ClientsDiscountController(ClientsBusiness clientsBusiness, SessionBusiness sessionBusiness)
        {
            _clientsBusiness = clientsBusiness;
            _sessionBusiness = sessionBusiness;
        }


        [BranchPermissionFilter(227)]
        [Route("api/client/discounts"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] ClientsDiscountsSM sm)
        {
            var result = await _clientsBusiness.GetClientsDiscounts(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(228)]
        [Route("api/client/discounts"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] ClientDiscountDTO dto)
        {
            var sessionId = await _sessionBusiness.GetCurrentSessionId();

            dto.No = await _clientsBusiness.GetPaymentNoAsync();
            dto.SessionId = sessionId;
            dto.BranchId = dto.BranchId;
            dto.UserId = CurrentUser.UserId;
            var result = await _clientsBusiness.SaveClientDiscountAsync(dto);

            if (result != null)
                return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
            else
                return Ok(ApiResponse<object>.Ok(Messages.ErrorWhileSaving));
        }

        [BranchPermissionFilter(228)]
        [Route("api/client/discounts/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] ClientDiscountDTO dto)
        {
            var sessionId = await _sessionBusiness.GetCurrentSessionId();

            dto.Id = id;
            dto.SessionId = sessionId;
            dto.BranchId = dto.BranchId;
            dto.UserId = CurrentUser.UserId;
            await _clientsBusiness.SaveClientDiscountAsync(dto);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }

        [ApiPermissionFilter(229)]
        [Route("api/client/discounts/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _clientsBusiness.DeleteClientDiscountAsync(id, CurrentUser.UserId);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

    }
}

