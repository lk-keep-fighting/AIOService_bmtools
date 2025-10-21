using Abp.Domain.Repositories;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.IRepositories
{
    public interface IFileResourcesRepository : IRepository<FileResource, string>
    {

    }
}
