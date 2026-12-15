using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.SearchModel;
using OneClickWebAndApi.Filters;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class LogsController : BaseApiController
    {
        private readonly LogBusiness _logBusiness;

        public LogsController(LogBusiness logBusiness)
        {
            _logBusiness = logBusiness;
        }

        [ApiPermissionFilter(54)]
        [Route("api/Logs"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] LogSM sm)
        {
            var result = await _logBusiness.GetAllAsync(dto, sm);
            return Ok(result);
        }

    }

}

