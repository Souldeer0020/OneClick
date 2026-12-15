using OneClickBusiness.Business;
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
    [RoutePrefix("api/mortals")]
    [SessionKeyFilter]
    public class MortalsController : BaseApiController
    {
        private readonly MortalsBusiness _mortalsBusiness;
        public MortalsController(MortalsBusiness mortalsBusiness)
        {
            _mortalsBusiness = mortalsBusiness;
        }

        [BranchPermissionFilter(276)]
        [HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] MortalSM sm)
        {
            var result = await _mortalsBusiness.GetAsync(dto, sm);
            return Ok(result);
        }


        [HttpGet, Route("{id}")]
        public async Task<IHttpActionResult> Get(string id)
        {
            var result = await _mortalsBusiness.GetByIdAsync(id);
            return Ok(result);
        }
        [BranchPermissionFilter(277)]
        [HttpPost]
        public async Task<IHttpActionResult> Post(AddMortalDto dto)
        {
            var result = await _mortalsBusiness.AddMortalAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }

        [ApiPermissionFilter(278)]
        [HttpDelete, Route("{id}")]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _mortalsBusiness.DeleteAsync(id);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        //[Route("report"), HttpGet]
        //public IHttpActionResult PrepareReport([FromUri] DateNumberSM sm, string branchId, string storeId = null, int? langIndex = 0)
        //{
        //    sm = sm ?? new DateNumberSM();

        //    var data = _inventorySettlementBusiness.GetInventorySettlementReport(
        //        sm.FromNum,
        //        sm.ToNum,
        //        sm.FromDate,
        //        sm.ToDate,
        //        branchId,
        //        storeId,
        //        langIndex.Value);

        //    var path = ReportService.GeneratePdf(
        //        data.ReportName,
        //        data.Query,
        //        data.ReportTitle,
        //        UserId,
        //        UserName,
        //        SysK
        //        );

        //    return Ok(path);
        //}

    }

}

