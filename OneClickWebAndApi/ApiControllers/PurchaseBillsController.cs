using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.ReportMaker;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.WebDTO;
using System.Data;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class PurchaseBillsController : BaseApiController
    {
        private readonly BillBusiness _billBusiness;
        private readonly PurchasesBusiness _purchasesBusiness;
        private readonly SessionBusiness _sessionBusiness;
        private readonly CollectionProductsBusiness _collectionProductsBusiness;
        private readonly CollectionComponentsBusiness _collectionComponentsBusiness;
        private readonly PermissionBusiness _permissionBusiness;
        private readonly ReportFunctions _reportFunctions;

        public PurchaseBillsController(BillBusiness billBusiness, PurchasesBusiness purchasesBusiness, SessionBusiness sessionBusiness, CollectionProductsBusiness collectionProductsBusiness, CollectionComponentsBusiness collectionComponentsBusiness, PermissionBusiness permissionBusiness, ReportFunctions reportFunctions)
        {
            _billBusiness = billBusiness;
            _purchasesBusiness = purchasesBusiness;
            _sessionBusiness = sessionBusiness;
            _collectionProductsBusiness = collectionProductsBusiness;
            _collectionComponentsBusiness = collectionComponentsBusiness;
            _permissionBusiness = permissionBusiness;
            _reportFunctions = reportFunctions;
        }

        [BranchPermissionFilter(14)]
        [Route("api/bills/purchases"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] PurchaseBillsSM sm)
        {
            var result = await _billBusiness.GetPurchaseBillsAsync(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(112)]
        [Route("api/bills/purchases/{billId}"), HttpGet]
        public async Task<IHttpActionResult> GetPurchaseBillDetails(string billId)
        {
            var result = await _billBusiness.GetPurchaseBillsDetailsAsync(billId);
            return Ok(result);
        }

        [BranchAccessFilter]
        [Route("api/bills/purchases"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] PurchaseBillWebDto dto)
        {
            if (!CurrentUser.IsAdmin)
            {
                if (dto.IsRefund == true)
                { // المرتجع
                    int refundPermissionId = 12;

                    var hasRefundPermission = await _permissionBusiness.HasPermissionAsync(refundPermissionId);
                    if (!hasRefundPermission)
                        return Ok(ApiResponse<object>.Fail(Messages.PermissionDenied, 403));
                }
                else
                { // البيع
                    int salePermissionId = 11;

                    var hasSalePermission = await _permissionBusiness.HasPermissionAsync(salePermissionId);
                    if (!hasSalePermission)
                        return Ok(ApiResponse<object>.Fail(Messages.PermissionDenied, 403));
                }
            }
            string sessionId = await _sessionBusiness.GetCurrentSessionId();
            int no = await _purchasesBusiness.GetPurchasesMaxNoAsync();
            var transactions = dto.Transactions
                .Select((item, index) => new PurchaseTransactionDto
                {
                    Id = item.Id,
                    RowNo = index + 1,
                    IsItem = item.ItemId != null,
                    ItemId = item.ItemId ?? item.ComponentId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    DiscountPercent = item.DiscountPercent,
                    DiscountValue = item.DiscountValue,
                    TotalPrice = item.TotalPrice,
                    UnitId = item.UnitId,
                    UserId = CurrentUser.UserId,
                }).ToList();

            var businessDto = new PurchaseBillDto
            {
                Id = null,
                Session_Id = sessionId,
                UserId = CurrentUser.UserId,
                Client_Id = dto.SupplierId,
                BranchId = dto.BranchId,
                Store_Id = dto.StoreId,
                TreasuryId = dto.SafeId,
                Total = dto.Total,
                DiscountPercent = dto.DiscountPercent,
                DiscountValue = dto.DiscountValue,
                TotalAfterDiscount = dto.TotalAfterDiscount,
                VatPercent = dto.TaxPercent,
                VatValue = dto.TaxValue,
                TotalAfterVat = dto.TotalAfterTax,
                FinalValue = dto.FinalValue,
                Paid = dto.Paid,
                Rest = dto.Rest,
                ExternalBillNo = dto.ExternalBillNo,
                IsRefund = dto.IsRefund,
                Transactions = transactions,
            };

            var result = await _purchasesBusiness.AddEditPurchaseBillAsync(null, businessDto);

            return result != null
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(112)]
        [Route("api/bills/purchases/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] PurchaseBillWebDto dto)
        {
            string sessionId = await _sessionBusiness.GetCurrentSessionId();
            var transactions = dto.Transactions
                .Select((item, index) => new PurchaseTransactionDto
                {
                    Id = item.Id,
                    RowNo = index,
                    IsItem = item.ItemId != null,
                    ItemId = item.ItemId ?? item.ComponentId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    DiscountPercent = item.DiscountPercent,
                    DiscountValue = item.DiscountValue,
                    TotalPrice = item.TotalPrice,
                    UnitId = item.UnitId,
                    BillId = id,
                    UserId = CurrentUser.UserId,
                }).ToList();

            var businessDto = new PurchaseBillDto
            {
                Id = id,
                BranchId = dto.BranchId,
                Session_Id = sessionId,
                UserId = CurrentUser.UserId,
                Client_Id = dto.SupplierId,
                Store_Id = dto.StoreId,
                Total = dto.Total,
                DiscountPercent = dto.DiscountPercent,
                DiscountValue = dto.DiscountValue,
                TotalAfterDiscount = dto.TotalAfterDiscount,
                VatPercent = dto.TaxPercent,
                VatValue = dto.TaxValue,
                TotalAfterVat = dto.TotalAfterTax,
                FinalValue = dto.FinalValue,
                Paid = dto.Paid,
                Rest = dto.Rest,
                ExternalBillNo = dto.ExternalBillNo,
                IsRefund = dto.IsRefund,
                Transactions = transactions
            };


            var result = await _purchasesBusiness.AddEditPurchaseBillAsync(id, businessDto);

            return result != null
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }

        [ApiPermissionFilter(111)]
        [Route("api/bills/purchases/{billId}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string billId)
        {
            var result = await _purchasesBusiness.DeletePurchaseBillAsync(billId);

            return result
            ? Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
            : Ok(ApiResponse<object>.Fail(Messages.ErrorWhileDeleting, 500));

        }

        [BranchPermissionFilter(15)]
        [Route("api/bills/purchases/products-collection"), HttpGet]
        public async Task<IHttpActionResult> ProductCollection([FromUri] PaginationDTO dto, [FromUri] CollectionPurchaseProductsSM sm)
        {
            var result = await _collectionProductsBusiness.GetCollectionPurchaseProducts(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(110)]
        [Route("api/bills/purchases/products-collection/report"), HttpGet]
        public IHttpActionResult PrepareProductCollectionReport([FromUri] CollectionPurchaseProductsSM sm)
        {
            sm = sm ?? new CollectionPurchaseProductsSM();

            var data = _collectionProductsBusiness.GetPurchaseProductCollectionReport(sm);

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

        [BranchPermissionFilter(16)]
        [Route("api/bills/purchases/components-collection"), HttpGet]
        public async Task<IHttpActionResult> ComponentCollection([FromUri] PaginationDTO dto, [FromUri] CollectionPurchaseComponentsSM sm)
        {
            var result = await _collectionComponentsBusiness.GetCollectionPurchaseComponents(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(110)]
        [Route("api/bills/purchases/components-collection/report"), HttpGet]
        public IHttpActionResult PrepareComponentsCollectionReport([FromUri] CollectionPurchaseComponentsSM sm)
        {
            sm = sm ?? new CollectionPurchaseComponentsSM();
            var data = _collectionComponentsBusiness.GetPurchaseComponentsCollectionReport(sm);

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

        [BranchPermissionFilter(110)]
        [Route("api/bills/purchases/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] PurchaseBillsSM sm, string sessionId = null, int langIndex=0)
        {

            var data = _purchasesBusiness.GetPurchaseBillReport(
                sm,
                sessionId, langIndex);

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
        [Route("api/bills/purchases/{billId}/report"), HttpGet]
        public async Task<IHttpActionResult> PreparePurchaseBillReport(string billId)
        {
            var data = await _reportFunctions.PrintPurchaseBillReport(billId);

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

