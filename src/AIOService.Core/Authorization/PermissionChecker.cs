using Abp.Authorization;
using AIOService.Authorization.Roles;
using AIOService.Authorization.Users;

namespace AIOService.Authorization
{
    public class PermissionChecker : PermissionChecker<Role, User>
    {
        public PermissionChecker(UserManager userManager)
            : base(userManager)
        {
        }
    }
}
