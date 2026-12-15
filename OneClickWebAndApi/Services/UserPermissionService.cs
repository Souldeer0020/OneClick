using OneClickData.Models;
using OneClickWebAndApi.Models;
using OneClickWebAndApi.Services.Interfaces;
using System.Configuration;
using System.Data.Entity;
using System.Threading;
using System.Threading.Tasks;

namespace OneClickWebAndApi.Services
{
    public class UserPermissionService : IUserPermissionService
    {
        private readonly Entities _db;

        public UserPermissionService()
        {
            _db = new Entities(
                ConfigurationManager.ConnectionStrings["Entities"].ConnectionString);
        }

        public async Task<bool> HasPermissionAsync(CurrentUserInfo user, int permissionId, CancellationToken cancellationToken)
        {
            if (user.IsAdmin)
                return true;

            return await _db.UsersPermissions.AnyAsync(x =>
                x.UserId == user.UserId &&
                x.SysK == user.SysK &&
                x.PermissionID == permissionId &&
                x.IsDeleted != true, cancellationToken);
        }
    }
}