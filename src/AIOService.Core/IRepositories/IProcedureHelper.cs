using Abp.Domain.Repositories;
using AIOService.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AIOService.IRepositories
{
    public interface IProcedureHelper : IRepository
    {
        Task<ProcResult> RunProcAsync(string procName);
        ///// <summary>
        ///// 获取控件数据源
        ///// </summary>
        ///// <param name="procName"></param>
        ///// <param name="formFieldId"></param>
        ///// <param name="qryStr"></param>
        ///// <returns></returns>
        //List<Data> GetComponentSrc(string procName, int formFieldId, string qryStr);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="BarCode"></param>
        /// <returns></returns>
        JObject Proc_SystemInformationTraceability(string BarCode);
    }
}
