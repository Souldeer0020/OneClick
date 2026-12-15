using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebApi.Data.ImportantFunctions;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class DevicesController : BaseApiController
    {
        private readonly PlayStatyionBusiness _playStatyionBusiness;
        private readonly SessionBusiness _sessionBusiness;

        public DevicesController(PlayStatyionBusiness playStatyionBusiness, SessionBusiness sessionBusiness)
        {
            _playStatyionBusiness = playStatyionBusiness;
            _sessionBusiness = sessionBusiness;
        }


        [Route("api/devices"), HttpGet]
        public async Task<IHttpActionResult> Get(int branchId)
        {
            var result = await _playStatyionBusiness.GetDevicesAsync(branchId);
            return Ok(result);
        }

        [BranchPermissionFilter(281)]
        [Route("api/devices"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] DeviceDTO dto)
        {
            dto.Id = null;
            dto.BranchId = dto.BranchId;

            var result = await _playStatyionBusiness.AddEditDeviceAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(281)]
        [Route("api/devices/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] DeviceDTO dto)
        {
            dto.Id = id;
            dto.BranchId = dto.BranchId;

            var result = await _playStatyionBusiness.AddEditDeviceAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(282)]
        [Route("api/devices/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _playStatyionBusiness.DeleteDeviceAsync(id);

            return result
                   ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                   : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileDeleting, 500));
        }

        [Route("api/devices/{id}/finish-bill"), HttpPost]
        public async Task<IHttpActionResult> FinishBill(string id)
        {

            var sessionId = await _sessionBusiness.GetCurrentSessionId();
            var result = await _playStatyionBusiness.FinishBillAsync(id, sessionId);

            return result != null
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.InvoiceClosedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(283)]
        [Route("api/devices/{id}/bill")]
        [HttpGet]
        public async Task<IHttpActionResult> GetCurrentActiveBillByDevice(string id)
        {
            var bill = await _playStatyionBusiness.GetCurrentActiveBillByDeviceAsync(id);

            if (bill == null)
                return Content(HttpStatusCode.NotFound, ApiResponse<object>.Fail(Messages.ItemNotFound, 404));

            var response = new ActiveDeviceBillResponse
            {
                BillId = bill.Id,
                BillNo = bill.Count,
                RoomId = bill.RoomId,
                DeviceId = bill.DeviceId,
                Date = bill.Date,
                Total = bill.Total ?? 0,
                Final = bill.FinalValue ?? 0,

                Items = bill.tbl_sale_bill_transactions
                    .Where(t => t.IsDeleted != true)
                    .OrderBy(t => t.No)
                    .Select(t => new ActiveDeviceBillItemVM
                    {
                        TransactionId = t.Id,
                        RelatedTransactionId = t.RelatedTransactionId,
                        IsDevice = t.Product_Id != null,
                        ItemId = t.Product_Id ?? t.ComponentId,
                        ItemName = t.tbl_product?.Name ?? t.tbl_component?.Name,
                        Quantity = t.Quantity ?? 0,
                        UnitId = t.UnitId,
                        UnitName = t.tbl_units?.Name,
                        UnitPrice = t.UnitPrice ?? 0,
                        Total = t.TotalPrice ?? 0
                    })
                    .ToList()
            };

            return Ok(response);
        }


    }

}

