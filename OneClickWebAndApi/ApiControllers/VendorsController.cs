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
    public class VendorsController : BaseApiController
    {
        private readonly VendorBusiness _vendorBusiness;
        private readonly ClientsBusiness _clientsBusiness;

        public VendorsController(VendorBusiness vendorBusiness, ClientsBusiness clientsBusiness)
        {
            _vendorBusiness = vendorBusiness;
            _clientsBusiness = clientsBusiness;
        }

        [BranchPermissionFilter(27)]
        [Route("api/Vendors"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] VendorSM sm)
        {
            var result = await _vendorBusiness.GetAllAsync(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(26)]
        [Route("api/Vendors"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] VendorDTO dto)
        {
            dto.BranchId = dto.BranchId;
            dto.VendorNo = await _clientsBusiness.GetClientNoAsync();
            var result = await _vendorBusiness.AddEditVendorAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(26)]
        [Route("api/Vendors/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] VendorDTO dto)
        {
            dto.Id = id;
            var result = await _vendorBusiness.AddEditVendorAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(43)]
        [Route("api/Vendors/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _vendorBusiness.DeleteVendorAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

        [Route("api/vendors/{id}/credits"), HttpGet]
        public async Task<decimal> GetSupplierCredits(string id)
        {
            return await _vendorBusiness.GetSupplierCredits(id);
        }

        [BranchPermissionFilter(110)]
        [Route("api/vendor/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] NumberSm sm, int langIndex = 0)
        {
            sm = sm ?? new NumberSm();
            var model = new VendorSM { FromNum = sm.FromNum, ToNum = sm.ToNum };

            var data = _vendorBusiness.GetSuppliersReport(model);
            string reportName = "Suppliers_AR.rpt";
            string reportTitle = "تقرير الموردين";

            if (langIndex == 1)
            {
                reportName = "Suppliers_EN.rpt";
                reportTitle = "Suppliers Report";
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

