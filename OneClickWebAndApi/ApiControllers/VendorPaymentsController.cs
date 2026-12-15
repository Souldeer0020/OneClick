using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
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
    public class VendorPaymentsController : BaseApiController
    {
        private readonly VendorBusiness _vendorBusiness;
        private readonly ClientsBusiness _clientsBusiness;
        private readonly SessionBusiness _sessionBusiness;

        public VendorPaymentsController(VendorBusiness vendorBusiness, ClientsBusiness clientsBusiness, SessionBusiness sessionBusiness)
        {
            _vendorBusiness = vendorBusiness;
            _clientsBusiness = clientsBusiness;
            _sessionBusiness = sessionBusiness;
        }

        [ApiPermissionFilter(28)]
        [Route("api/vendor/payments"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] PaymentCustomersSM sm)
        {
            var result = await _vendorBusiness.GetPaymentVendors(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(29)]
        [Route("api/vendor/payments"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] VendorPaymentDTO dto)
        {
            string sessionId = await _sessionBusiness.GetCurrentSessionId();
            if (string.IsNullOrEmpty(sessionId))
                return Ok(ApiResponse<object>.Fail(Messages.ShiftMustBeOpened, 400));
           
            dto.CreatedUserId = CurrentUser.UserId;
            dto.BranchId = CurrentUser.BranchId;
            dto.SessionId = sessionId;
          
            await _vendorBusiness.AddEditVendorPaymentAsync(dto, false);

            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [ApiPermissionFilter(216)]
        [Route("api/vendor/payments/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] VendorPaymentDTO dto)
        {
            dto.Id = id;
            await _vendorBusiness.AddEditVendorPaymentAsync(dto, true);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }

        [ApiPermissionFilter(30)]
        [Route("api/vendor/payments/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _vendorBusiness.DeleteVendorPaymentAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

        [ApiPermissionFilter(110)]
        [Route("api/vendor/payments-report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] SuppliersPaymentsSM sm, int langIndex = 0)
        {
            sm = sm ?? new SuppliersPaymentsSM();

            var data = _vendorBusiness.GetSuppliersPaymentsReport(sm);
            string reportName = "SuppliersPaymentsReport_AR.rpt";
            string reportTitle = "تقرير سداد الموردين";

            if (langIndex == 1)
            {
                reportName = "SuppliersPaymentsReport_EN.rpt";
                reportTitle = "payment Suppliers Report";
            }


            var path = ReportService.GeneratePdf(
                reportName,
                null,
                reportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                null,
                data.Rows);

            return Ok(path);
        }
    }


}

