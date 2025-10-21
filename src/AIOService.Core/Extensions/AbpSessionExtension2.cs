using Abp.Runtime.Session;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading;

namespace AIOService.Extensions
{
    /// <summary>
    /// 通过扩展方法来对AbpSession进行扩展
    /// </summary>
    public static class AbpSessionExtension2
    {
        public static string GetUserTeams(this IAbpSession session)
        {
            return GetClaimValue(ClaimTypes.UserData);
        }

        private static string GetClaimValue(string claimType)
        {
            var claimsPrincipal1 = Thread.CurrentPrincipal as ClaimsPrincipal;

            var claimsPrincipal =DefaultPrincipalAccessor.Instance.Principal;
            var p = Abp.AspNetCore.Runtime.Session.AspNetCorePrincipalAccessor.Instance.Principal;
           
            //PrincipalAccessor.Principal?.Claims.FirstOrDefault(c => c.Type == "");

            var claim = claimsPrincipal?.Claims.FirstOrDefault(c => c.Type == claimType);
            if (string.IsNullOrEmpty(claim?.Value))
                return null;

            return claim.Value;
        }
    }
}