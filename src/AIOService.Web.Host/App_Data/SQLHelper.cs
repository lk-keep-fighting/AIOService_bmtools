using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace AIOService.Web.Host
{
    public class SQLHelper
    {
        /// <summary>
        /// 执行数据库操作
        /// </summary>
        /// <param name="varSqlList">执行sql脚本</param>
        /// <param name="connString">数据库连接</param>
        /// <param name="errMsg">执行失败直接回滚并返回错误消息</param>
        /// <returns></returns>
        public static bool ExecuteCommand(ArrayList varSqlList, string connString, out string errMsg)
        {
            errMsg = "";
            SqlConnection MyConnection = new SqlConnection(connString);
            MyConnection.Open();
            SqlTransaction varTrans = MyConnection.BeginTransaction();
            SqlCommand command = new SqlCommand();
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
