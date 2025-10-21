using Abp.Runtime.Session;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace AIOService.Extensions
{
    /// <summary>
    /// 通过扩展方法来对AbpSession进行扩展
    /// </summary>
    public static class AbpSessionExtension2
    {
        //public static string GetUserTeams(this IAbpSession session)
        //{
        //    Type t= session.GetType();//Abp.AspNetCore.Runtime.Session.AspNetCorePrincipalAccessor
        //    return GetClaimValue(ClaimTypes.UserData);
        //}

        //private static string GetClaimValue(string claimType)
        //{
        //    var claimsPrincipal = DefaultPrincipalAccessor.Instance.Principal;
        //   //var p=  Abp.AspNetCore.Runtime.Session.AspNetCorePrincipalAccessor
        //    var claim = claimsPrincipal?.Claims.FirstOrDefault(c => c.Type == claimType);
        //    if (string.IsNullOrEmpty(claim?.Value))
        //        return null;

        //    return claim.Value;
        //}
    }
}