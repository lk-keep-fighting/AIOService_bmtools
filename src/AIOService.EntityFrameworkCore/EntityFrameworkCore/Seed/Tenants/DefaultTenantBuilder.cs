using System.Linq;
using Microsoft.EntityFrameworkCore;
using Abp.MultiTenancy;
using AIOService.Editions;
using AIOService.MultiTenancy;

namespace AIOService.EntityFrameworkCore.Seed.Tenants
{
    public class DefaultTenantBuilder
    {
        private readonly AIOServiceDbContext _context;

        public DefaultTenantBuilder(AIOServiceDbContext context)
        {
            _context = context;
        }

        public void Create()
        {
            CreateDefaultTenant();
        }

        private void CreateDefaultTenant()
        {
            // Default tenant

            var defaultTenant = _context.Tenants.IgnoreQueryFilters().FirstOrDefault(t => t.TenancyName == AbpTenantBase.DefaultTenantName);
            if (defaultTenant == null)
            {
                defaultTenant = new Tenant(AbpTenantBase.DefaultTenantName, AbpTenantBase.DefaultTenantName);

                var defaultEdition = _context.Editions.IgnoreQueryFilters().FirstOrDefault(e => e.Name == EditionManager.DefaultEditionName);
                if (defaultEdition != null)
                {
                    defaultTenant.EditionId = defaultEdition.Id;
                }

                _context.Tenants.Add(defaultTenant);
                // 添加默认分类
                // _context.Categorys.Add(new Entities.Category() { Id = "_d1", Name = "默认分类", PId = "Form", TenantId = 1, OrderNo = 1, IconFile = "book" });
                // _context.FormConnection.Add(new Entities.FormConnection() { Id = _context.Database.GetDbConnection().Database, Server = "localhost", DbType = 1 });
                _context.SaveChanges();
            }
        }
    }
}
