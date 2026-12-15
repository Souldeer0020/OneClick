using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.ReportMaker;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class DeliveryAccountsController : BaseApiController
    {
        private readonly DeliveryAccountBusiness _deliveryAccountBusiness;
        private readonly ReportFunctions _reportFunctions;

        public DeliveryAccountsController(DeliveryAccountBusiness deliveryAccountBusiness, ReportFunctions reportFunctions )
        {
            _deliveryAccountBusiness = deliveryAccountBusiness;
            _reportFunctions = reportFunctions;
        }

        [BranchPermissionFilter(4)]
        [Route("api/DeliveryAccounts"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] DeliveryAccountsSM sm)
        {
            if (!ModelState.IsValid) 
            {
                return Ok(ApiResponse<object>.Fail(Messages.DataRequired, 400));

            }
            var result = await _deliveryAccountBusiness.GetDeliveryAccountsAsync(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(273)]
        [Route("api/DeliveryAccounts/Collect/{billId}"), HttpPost]
        public async Task<IHttpActionResult> Collect(string billId, bool isDeliveryTakeCost = false)
        {

            var result = await _deliveryAccountBusiness.CollectSelectedBill(billId, isDeliveryTakeCost);

            if (result)
                return Ok(ApiResponse<object>.Ok(Messages.CollectionCompleted));
            else
                return Ok(ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }
       
        [ApiPermissionFilter(274)]
        [Route("api/DeliveryAccounts/CollectAll"), HttpPost]
        public async Task<IHttpActionResult> CollectAllBills(string deliveryId, bool isDeliveryTakeCost = false)
        {

            var result = await _deliveryAccountBusiness.CollectAllBills(deliveryId, isDeliveryTakeCost);

            if (result)
                return Ok(ApiResponse<object>.Ok(Messages.CollectionCompleted));
            else
                return Ok(ApiResponse<object>.Fail(Messages.ErrorWhileSaving,500));

        }

        [ApiPermissionFilter(275)]
        [Route("api/DeliveryAccounts/Cancel/{billId}"), HttpPost]
        public async Task<IHttpActionResult> CancelBillsCollection(string billId)
        {

            var result = await _deliveryAccountBusiness.CancelBillsCollection(billId);

            if (result)
                return Ok(ApiResponse<object>.Ok(Messages.CollectionCancelled));
            else
                return Ok(ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }
       
        [ApiPermissionFilter(110)]
        [Route("api/DeliveryAccounts/{deliveryId}/report"), HttpGet]
        public async Task<IHttpActionResult> PrepareReport([FromUri] DateSM sm, string deliveryId,string sessionId = null)
        {
            var data = await _reportFunctions.DeliveryAccountReport(deliveryId, sm,sessionId);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                data.Pairs);

            return Ok(path);
        }

    }
}

