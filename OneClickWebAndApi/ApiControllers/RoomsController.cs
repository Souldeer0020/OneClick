using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class RoomsController : BaseApiController
    {
        private readonly PlayStatyionBusiness _playStatyionBusiness;

        public RoomsController(PlayStatyionBusiness playStatyionBusiness)
        {
            _playStatyionBusiness = playStatyionBusiness;
        }

        [BranchAccessFilter]
        [Route("api/rooms"), HttpGet]
        public async Task<IHttpActionResult> Get(int branchId)
        {
            var result = await _playStatyionBusiness.GetRoomsAsync(branchId);
            return Ok(result);
        }

        [BranchPermissionFilter(279)]
        [Route("api/rooms"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] RoomDTO dto)
        {
            dto.Id = null;
            dto.BranchId = CurrentUser.BranchId;

            var result = await _playStatyionBusiness.AddEditRoomAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(279)]
        [Route("api/rooms/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] RoomDTO dto)
        {
            dto.Id = id;
            dto.BranchId = CurrentUser.BranchId;

            var result = await _playStatyionBusiness.AddEditRoomAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(280)]
        [Route("api/rooms/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _playStatyionBusiness.DeleteRoomAsync(id);
         
            return result
                   ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                   : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileDeleting, 500));
        }

        [Route("api/rooms/{id}/devices"), HttpGet]
        public async Task<IHttpActionResult> GetRoomDevices(string id)
        {
            var result = await _playStatyionBusiness.GetRoomDevicesViewerAsync(id, CurrentUser.BranchId);
            return Ok(result);
        }

        [Route("api/rooms/{id}/devices/available"), HttpGet]
        public async Task<IHttpActionResult> GetAvailableDevices(string id)
        {
            var result = await _playStatyionBusiness.GetAvailableDevicesAsync(id);
            return Ok(result);
        }
        [Route("api/rooms/{id}/statistics"), HttpGet]
        public async Task<IHttpActionResult> GetRoomStatistics(string id)
        {
            var result = await _playStatyionBusiness.GetRoomStatisticsAsync (id, CurrentUser.BranchId);
            return Ok(result);
        }
    }

}

