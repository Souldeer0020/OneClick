using OneClickBusiness.Base;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace OneClickBusiness.Business
{
    public class PermissionBusiness : BaseService
    {

        public PermissionBusiness(UnitOfWork uow) : base(uow) { }

        public async Task<bool> HasPermissionAsync(int permissionId)
        {
            return await Db.UsersPermissions.AnyAsync(p =>
                p.UserId == UserId &&
                p.PermissionID == permissionId &&
                p.SysK == SysK &&
                p.IsDeleted != true
            );
        }

        public async Task<List<int>> CurrentPermissionsAsync()
        {
            var permissions = await Db.UsersPermissions
                .Where(p =>
                    p.UserId == UserId &&
                    p.SysK == SysK &&
                    p.IsDeleted != true)
                .Select(p => p.PermissionID)
                .ToListAsync();

            return permissions;
        }
    }
}
