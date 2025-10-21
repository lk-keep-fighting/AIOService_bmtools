using System;
using System.Linq;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using AIOService.Entities;

namespace AIOService.Application.Forms
{
    /// <summary>
    /// 表单分布的数据库连接管理
    /// </summary>
    // [AbpAuthorize]
    public class FormConnectionAppService : AIOServiceAppServiceBase, IFormConnectionAppService
    {
        IRepository<FormConnection, string> _formConnectionRepo;
        public FormConnectionAppService(IRepository<FormConnection, string> formConnectionRepo)
        {
            _formConnectionRepo = formConnectionRepo;
        }
        /// <summary>
        /// 获取所有连接
        /// </summary>
        /// <returns></returns>
        public PagedResultDto<FormConnection> GetAll()
        {
            var list = _formConnectionRepo.GetAll().ToList();
            return new PagedResultDto<FormConnection>(list.Count, list);
        }
    }
}
