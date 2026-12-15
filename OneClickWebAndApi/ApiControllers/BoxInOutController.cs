using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebApi.Data.ImportantFunctions;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class BoxInOutController : BaseApiController
    {
        private readonly BoxInOutBusiness _boxInOutBusiness;

        public BoxInOutController(BoxInOutBusiness boxInOutBusiness)
        {
            _boxInOutBusiness = boxInOutBusiness;
        }

        [ApiPermissionFilter(45)]
        [Route("api/BoxInOut"), HttpGet]
        public async Task<IHttpActionResult> GetBoxInOut([FromUri] PaginationDTO dto, [FromUri] BoxInOuSM sm)
        {

            var result = await _boxInOutBusiness.GetBoxInOut(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(46)]
        [Route("api/BoxInOut"), HttpPost]
        public async Task<IHttpActionResult> BoxInOut([FromBody] BoxInOutDTO dto)
        {
            await _boxInOutBusiness.AddBoxInOut(dto);

            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [ApiPermissionFilter(47)]
        [Route("api/BoxInOut/{id}"), HttpDelete]
        public async Task<IHttpActionResult> DeleteBoxInOut(string id)
        {
            await _boxInOutBusiness.DeleteBoxInOutAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

        [ApiPermissionFilter(110)]
        [Route("api/BoxInOut/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] DateNumberSM sm, int? langIndex = 0)
        {
            var data = _boxInOutBusiness.GetBoxInOutReport(
                sm,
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

