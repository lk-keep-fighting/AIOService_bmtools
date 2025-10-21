using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Identity;

namespace AIOService.Controllers
{
    public abstract class AIOServiceControllerBase: AbpController
    {
       // public new IAbpSessionExtension AbpSession { get; set; }

        protected AIOServiceControllerBase()
        {
            LocalizationSourceName = AIOServiceConsts.LocalizationSourceName;
           // AbpSession=(IAbpSessionExtension) NullAbpSession.Instance;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
