using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Abp.EntityFrameworkCore;
using AIOService.IRepositories;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
using Abp.UI;
using Newtonsoft.Json.Linq;
using MySql.Data.MySqlClient;

namespace AIOService.EntityFrameworkCore.Repositories
{
    public class ProcedureHelper : AbpZeroTemplateRepositoryBase<ProcResult, string>, IProcedureHelper
    {
        public ProcedureHelper(IDbContextProvider<AIOServiceDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        //public List<Data> GetComponentSrc(string procName, int formFieldId, string qryStr)
        //{
        //    try
        //    {
        //        MySqlParameter[] pars = new MySqlParameter[2]
        //          {
        //        new MySqlParameter("@fieldId",formFieldId),
        //        new MySqlParameter("@qryStr",string.IsNullOrEmpty(qryStr)?"":qryStr)
        //          };
        //        return Context.Set<Data>().FromSql(procName + " @fieldId,@qryStr", pars).ToListAsync().Result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new UserFriendlyException(ex.ToString());
        //    }
        //}

        public async Task<ProcResult> RunProcAsync(string procName)
        {
            return await Context.Set<ProcResult>().FromSql("exec " + procName).FirstOrDefaultAsync();
        }
        /// <summary>
        /// 查询主数据库数据，数据库连接字符串配置文件配置的就是主数据库。牵涉租户已配置从数据库，则此查询从数据库数据则异常
        /// </summary>
        /// <param name="BarCode"></param>
        /// <returns></returns>
        public JObject  Proc_SystemInformationTraceability(string BarCode)
        {
            MySqlParameter[] sqls = new MySqlParameter[] {
                new MySqlParameter("@BarCode",BarCode)
            };
            List<JObject> list= JGetAll("SystemInformationTraceability", System.Data.CommandType.StoredProcedure,sqls);
            if (list != null && list.Count > 0) return list[0];
            else return null;
        }
    }
}
