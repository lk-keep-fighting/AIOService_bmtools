using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using AIOService.MultiTenancy;
using Abp.Runtime.Session;
using Abp.IdentityFramework;
using AIOService.Authorization.Users;
using Microsoft.AspNetCore.Identity;
using Abp.UI;
using Abp;
using AIOService.IRepositories;
using System.Collections.Generic;
using System.Linq;
using AIOService.Authorization;

namespace AIOService
{
    /// <summary>
    /// Derive your application services from this class.
    /// </summary>
    public abstract class AIOServiceAppServiceBase : ApplicationService
    {
        public TenantManager TenantManager { get; set; }

        public UserManager UserManager { get; set; }

        protected AIOServiceAppServiceBase()
        {
            LocalizationSourceName = AIOServiceConsts.LocalizationSourceName;
        }

        /// <summary>
        /// 获取当前用户编号
        /// </summary>
        /// <value></value>
        public long CurUserId { get { return AbpSession.UserId.HasValue ? AbpSession.UserId.Value : 0; } }
        /// <summary>
        /// 获取当前用户所有的角色编号列表
        /// </summary>
        /// <returns></returns>
        public List<int> CurUserRoleIds { get { return UserManager.CurUserRoleIds; } }

        public AuthInfoDto CurUserAuthInfo { get { return UserManager.GetCurUserAuthInfo(); } }

        protected virtual Task<User> GetCurrentUserAsync()
        {
            var user = UserManager.FindByIdAsync(AbpSession.GetUserId().ToString());
            if (user == null)
            {
                throw new Exception("There is no current user!");
            }

            return user;
        }

        protected virtual Task<Tenant> GetCurrentTenantAsync()
        {
            return TenantManager.GetByIdAsync(AbpSession.GetTenantId());
        }

        protected virtual void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
        /// <summary>
        /// 获取用户信息（父类实现）
        /// </summary>
        /// <returns></returns>
        protected UserIdentifier GetUserIdentifier()
        {
            var uid = UserManager.AbpSession.UserId.HasValue ? UserManager.AbpSession.UserId.Value : -1;
            if (uid == -1)
                throw new UserFriendlyException("用户未登录！");
            return new UserIdentifier(AbpSession.TenantId, uid);
        }
    }
}