using Abp.MultiTenancy;
using AIOService.Authorization.Users;
using System.ComponentModel.DataAnnotations;

namespace AIOService.MultiTenancy
{
    public class Tenant : AbpTenant<User>
    {
        public Tenant()
        {            
        }

        public Tenant(string tenancyName, string name)
            : base(tenancyName, name)
        {
        }
        [MaxLength(500)]
        public string IconFile { get; set; }
    }
}
