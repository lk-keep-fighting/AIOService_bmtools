using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;
using Abp.EntityFrameworkCore;
using AIOService.Entities;
using System.Data.SqlClient;
using System.Collections;
using MySql.Data.MySqlClient;

namespace AIOService.EntityFrameworkCore.Repositories
{
    public class DbHelperRepository : AbpZeroTemplateRepositoryBase<Form, string>, IRepositories.IDbHelperRepository
    {
        public DbHelperRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
        /// <summary>
        /// 执行数据库操作
        /// </summary>
        /// <param name="varSqlList">执行sql脚本</param>
        /// <param name="connString">数据库连接</param>
        /// <param name="errMsg">执行失败直接回滚并返回错误消息</param>
        /// <returns></returns>
        public bool ExecuteCommand(ArrayList varSqlList, string connString, out string errMsg)
        {
            errMsg = "";
            MySqlConnection MyConnection = new MySqlConnection(connString);
            MyConnection.Open();
            MySqlTransaction varTrans = MyConnection.BeginTransaction();
            MySqlCommand command = new MySqlCommand();
            command.Connection = MyConnection;
            command.Transaction = varTrans;
            try
            {
                foreach (string varcommandText in varSqlList)
                {
                    command.CommandText = varcommandText;
                    command.ExecuteNonQuery();
                }
                varTrans.Commit();
            }
            catch (Exception ex)
            {
                errMsg = ex.Message;
                varTrans.Rollback();
                return false;
            }
            finally
            {
                MyConnection.Close();
            }
            return true;
        }
    }
}
