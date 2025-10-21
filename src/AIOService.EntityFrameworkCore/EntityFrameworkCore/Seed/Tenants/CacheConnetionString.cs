using System.Linq;
using Microsoft.EntityFrameworkCore;
using Abp.MultiTenancy;
using AIOService.Editions;
using AIOService.MultiTenancy;

namespace AIOService.EntityFrameworkCore.Seed.Tenants
{
    public class CacheConnetionString
    {
        private readonly AIOServiceDbContext _context;

        public CacheConnetionString(AIOServiceDbContext context)
        {
            _context = context;
        }

        public void Create()
        {
            var l = _context.FormConnection.ToList();
            foreach (var item in l)
            {
                AIOServiceConsts.CacheConnString(item.Id, item.ConnectionString);
            }
        }
    }
}
