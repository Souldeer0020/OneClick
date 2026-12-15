using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Net;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class UsersController : BaseApiController
    {
        private readonly UserBusiness _userBusiness;
        private readonly PermissionBusiness _permissionBusiness;

        public UsersController(UserBusiness userBusiness, PermissionBusiness permissionBusiness)
        {
            _userBusiness = userBusiness;
            _permissionBusiness = permissionBusiness;
        }

        [ApiPermissionFilter(70)]
        [Route("api/Users"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto)
        {

            var result = await _userBusiness.GetAllAsync(dto);
            return Ok(result);
        }

        [ApiPermissionFilter(72)]
        [Route("api/Users"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] UserDTO dto)
        {
            await _userBusiness.AddEditUserAsync(dto);

            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [ApiPermissionFilter(72)]
        [Route("api/Users/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] UserDTO dto)
        {
            await _userBusiness.AddEditUserAsync(dto, id);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

        }

        [ApiPermissionFilter(73)]
        [Route("api/Users/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _userBusiness.DeleteUserAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

        [ApiPermissionFilter(246)]
        [Route("api/Users/{id}/Admin"), HttpPost]
        public async Task<IHttpActionResult> GrantAdmin(string id)
        {
            await _userBusiness.GrantAdmin(id);

            return Ok(ApiResponse<UnitVM>.Ok(Messages.UserAssignedAsAdminSuccessfully));
        }
       
        [ApiPermissionFilter(246)]
        [Route("api/Users/{id}/Admin"), HttpDelete]
        public async Task<IHttpActionResult> RevokeAdmin(string id)
        {
            await _userBusiness.RevokeAdmin(id);

            return Ok(ApiResponse<object>.Ok(Messages.UserUnassignedAsAdmin));
        }
      
        [ApiPermissionFilter(73)]
        [Route("api/Users/{id}/Access"), HttpPost]
        public async Task<IHttpActionResult> GrantAccess(string id)
        {
            await _userBusiness.GrantAccess(id);

            return Ok(ApiResponse<object>.Ok(Messages.UserAccessEnabledSuccessfully));
        }
       
        [ApiPermissionFilter(73)]
        [Route("api/Users/{id}/Access"), HttpDelete]
        public async Task<IHttpActionResult> RevokeAccess(string id)
        {
            await _userBusiness.RevokeAccess(id);

            return Ok(ApiResponse<object>.Ok(Messages.UserAccessDisabledSuccessfully));
        }

        [ApiPermissionFilter(71)]
        [Route("api/Users/{userId}/Permissions"), HttpGet]
        public async Task<IHttpActionResult> GetAllUserPermissions(string userId)
        {
            var result = await _userBusiness.GetUserPermissionGroups(userId);
            return Ok(result);
        }
        [Route("api/Users/CurrentPermissions"), HttpGet]
        public async Task<IHttpActionResult> CurrentPermissions()
        {
            if (CurrentUser.IsAdmin)
                return Ok(new
                {
                    IsAdmin = true,
                    Permission = new List<int>()
                });
            var permissions = await _permissionBusiness.CurrentPermissionsAsync();

            return Ok(new
            {
                IsAdmin = false,
                Permission = permissions
            });
        }
        [ApiPermissionFilter(71)]
        [Route("api/Users/{userId}/Permissions"), HttpPost]
        public async Task<IHttpActionResult> AssignPermissions(List<UserPermissionDto> dto, string userId)
        {
            await _userBusiness.AssignUserPermissionsAsync(dto, userId);

            return Ok(ApiResponse<object>.Ok(Messages.PermissionsAssignedSuccessfully));
        }
        [ApiPermissionFilter(245)]
        [Route("api/Users/{userId}/ChangeCommandsPassword"), HttpPost]
        public async Task<IHttpActionResult> ChangeCommandsPassword(CommandPasswordDTO dto, string userId)
        {
            var result = await _userBusiness.ChangeCommandsPasswordAsync(userId, dto);
            if (result)
                return Ok(ApiResponse<object>.Ok(Messages.PermissionsAssignedSuccessfully));
            else
                return  Content(HttpStatusCode.BadRequest, ApiResponse<object>.Fail(Messages.SomethingWentWrong, 400));

        }
    }


}

