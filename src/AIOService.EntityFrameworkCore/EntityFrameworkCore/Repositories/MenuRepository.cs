using Abp.EntityFrameworkCore;
using AIOService.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.EntityFrameworkCore.Repositories
{
    public class MenuRepository : AbpZeroTemplateRepositoryBase<Entities.AioMenu, string>, IMenuRepository
    {
        public MenuRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
    }
}
