using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class InventoryTransfersController : BaseApiController
    {
        private readonly InventoryTransferBusiness _inventoryTransferBusiness;
        private readonly StoreBusiness _storeBusiness;

        public InventoryTransfersController(InventoryTransferBusiness inventoryTransferBusiness, StoreBusiness storeBusiness)
        {
            _inventoryTransferBusiness = inventoryTransferBusiness;
            _storeBusiness = storeBusiness;
        }

        [BranchPermissionFilter(23)]
        [Route("api/inventory/transfers"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] StoreTransferSM sm)
        {
            var result = await _inventoryTransferBusiness.GetStoreTransfers(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(87)]
        [Route("api/inventory/transfers/{id}"), HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {
            var result = await _inventoryTransferBusiness.GetStockTransferByIdAsync(id);
            return Ok(result);
        }

        [ApiPermissionFilter(87)]
        [Route("api/inventory/transfers"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] StockTransferDto dto)
        {
            var no = await _inventoryTransferBusiness.GetMaxNo();
            dto.No = no;
          
            foreach (var item in dto.Items)
            {
                var type = !string.IsNullOrWhiteSpace(item.ItemId)
                    ? "صنف"
                    : "خامة";

                item.Type = type;
            }

            var result = await _storeBusiness.AddEditStockTransferAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(87)]
        [Route("api/inventory/transfers/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit([FromBody] StockTransferDto dto, string id)
        {
            dto.Id = id;
            var result = await _storeBusiness.AddEditStockTransferAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(270)]
        [Route("api/inventory/transfers/{id}"), HttpDelete]  
        public async Task<IHttpActionResult> Delete(string id)
        {

            var result = await _inventoryTransferBusiness.DeleteStockTransferAsync(id);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));


        }
      
        [ApiPermissionFilter(110)]
        [Route("api/inventory/transfers/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] DateSM sm, string transferId = null, int langIndex = 0)
        {
            sm = sm ?? new DateSM();

            var data = _storeBusiness.GetTransferStoreReport(sm.FromDate, sm.ToDate, transferId, langIndex);


            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                null,
                null);

            return Ok(path);
        }
    }

}

