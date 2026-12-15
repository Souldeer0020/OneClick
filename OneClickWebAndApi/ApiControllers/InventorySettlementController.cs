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
    [RoutePrefix("api/inventory-settlement")]
    [SessionKeyFilter]
    public class InventorySettlementController : BaseApiController
    {
        private readonly InventorySettlementBusiness _inventorySettlementBusiness;
        private readonly InventoryBusiness _inventoryBusiness;

        public InventorySettlementController(InventorySettlementBusiness inventorySettlementBusiness, InventoryBusiness inventoryBusiness)
        {
            _inventorySettlementBusiness = inventorySettlementBusiness;
            _inventoryBusiness = inventoryBusiness;
        }

        [BranchPermissionFilter(20)]
        [HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] InventorySettlementSM sm)
        {
            var result = await _inventorySettlementBusiness.GetInventorySettlement(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(92)]
        [HttpPost]
        public async Task<IHttpActionResult> Post(InventoryAdjustmentDto dto)
        {
            var no = await _inventorySettlementBusiness.GetNoAsync();
            if (dto.ExternalNumber == 0)
                dto.ExternalNumber = no;
            dto.Number = no;
            var result = await _inventoryBusiness.AddInventoryAdjustmentAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }

        [ApiPermissionFilter(88)]
        [HttpDelete, Route("{id}")]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _inventoryBusiness.DeleteInventoryAdjustmentAsync(id);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(110)]
        [Route("report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] DateNumberSM sm, string branchId, string storeId = null, int? langIndex = 0)
        {
            sm = sm ?? new DateNumberSM();

            var data = _inventorySettlementBusiness.GetInventorySettlementReport(
                sm.FromNum,
                sm.ToNum,
                sm.FromDate,
                sm.ToDate,
                branchId,
                storeId,
                langIndex.Value);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK
                );

            return Ok(path);
        }

        [ApiPermissionFilter(110)]
        [Route("{id}/report"), HttpGet]
        public IHttpActionResult PrepareInventoryDetailsReport(string id, string storeId)
        {
            var rows = _inventoryBusiness.GetInventoryDetails(id);
            var data = _inventoryBusiness.GetInventoryDetailsReport(
                rows,
                storeId);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                null,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                data.Pairs,
                data.DataTable);

            return Ok(path);
        }

        [ApiPermissionFilter(110)]
        [Route("component-report"), HttpGet]
        public IHttpActionResult PrepareComponentReport(int branchId, string categoryId = null, string storeId = null, int? langIndex = 0)
        {
            var data = _inventorySettlementBusiness.GetInventorySettlementComponentReport(
                categoryId,
                branchId,
                storeId,
                langIndex.Value);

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

        [ApiPermissionFilter(110)]
        [Route("item-report"), HttpGet]
        public IHttpActionResult PrepareItemReport(int branchId, string categoryId = null, string storeId = null, int? langIndex = 0)
        {
            var data = _inventorySettlementBusiness.GetInventorySettlementItemReport(
                categoryId,
                branchId,
                storeId,
                langIndex.Value);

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

