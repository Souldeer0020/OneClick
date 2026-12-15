using OneClickWebAndApi.Models;
using System.Threading;
using System.Threading.Tasks;

namespace OneClickWebAndApi.Services.Interfaces
{
    public interface IUserPermissionService
    {
        Task<bool> HasPermissionAsync(CurrentUserInfo user, int permissionId, CancellationToken cancellationToken);
    }
}