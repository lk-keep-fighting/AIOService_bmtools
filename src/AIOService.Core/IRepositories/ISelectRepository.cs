using Abp.Domain.Repositories;
using AIOService.Dto;
using AIOService.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.IRepositories
{
    public interface ISelectRepository : IRepository
    {
        List<JObject> GetSrc(string formFieldId, string qryStr, int? TenantId, long? UserId, List<int> roleIds);
        /// <summary>
        /// 模板体验，获取列表数据
        /// </summary>
        /// <param name="formFieldId"></param>
        /// <param name="qryStr"></param>
        /// <param name="TenantId"></param>
        /// <returns></returns>
        List<JObject> GetAIOSrc(string formFieldId, string qryStr, int? TenantId, long? UserId);
        //List<Data> GetSrcByLabel(string label, string qryStr, long uid);
        /// <summary>
        /// 更改用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        bool UpdateUser(EditUserInputDto input, int? TenantId);
        List<JObject> GetFormDataSrc(string formFieldId, string qryStr, int? TenantId, long? UserId, List<int> roleIds);
    }
}
