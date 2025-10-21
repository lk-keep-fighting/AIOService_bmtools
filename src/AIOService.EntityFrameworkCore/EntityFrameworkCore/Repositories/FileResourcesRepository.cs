using Abp.EntityFrameworkCore;
using AIOService.Entities;
using AIOService.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.EntityFrameworkCore.Repositories
{
   public class FileResourcesRepository : AbpZeroTemplateRepositoryBase<FileResource, string>, IFileResourcesRepository
    {
        public FileResourcesRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
    }
}
