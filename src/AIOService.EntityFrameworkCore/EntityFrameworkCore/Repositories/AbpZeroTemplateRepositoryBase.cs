using Abp.Domain.Entities;
using Abp.EntityFrameworkCore;
using Abp.EntityFrameworkCore.Repositories;
using AIOService.Entities;
using AIOService.IRepositories;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace AIOService.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Base class for custom repositories of the application.
    /// </summary>
    /// <typeparam name="TEntity">Entity type</typeparam>
    /// <typeparam name="TPrimaryKey">Primary key type of the entity</typeparam>
    public abstract class AbpZeroTemplateRepositoryBase<TEntity, TPrimaryKey> : EfCoreRepositoryBase<AIOServiceDbContext, TEntity, TPrimaryKey>
        where TEntity : class, IEntity<TPrimaryKey>
    {

        protected AbpZeroTemplateRepositoryBase(IDbContextProvider<AIOServiceDbContext> dbContextProvider)
            : base(dbContextProvider)
        {

        }
        /// <summary>
        /// 获取一个值
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public object JGetSingle(string sql, string connectionId = null)
        {
            object ret = null;
            using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString(connectionId)))
            {
                conn.Open();
                var cmd = conn.CreateCommand();

                cmd.CommandText = sql;
                MySqlTransaction tran = conn.BeginTransaction();
                cmd.Transaction = tran;
                using (var dataReader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
                {
                    while (dataReader.Read())
                    {
                        for (int i = 0; i < dataReader.FieldCount; i++)
                        {
                            Type type = dataReader.GetFieldType(i);
                            //string strKey = dataReader.GetName(i);
                            //string strValue = dataReader[i].ToString();
                            ret = dataReader[i].ToString();
                            break;
                        }
                    }
                    dataReader.Dispose();
                }
            }
            return ret;
        }
        public JObject JGet(string sql, int? TenantId)
        {
            return JGetBase(sql, TenantId?.ToString());
        }
        /// <summary>
        /// 获取json格式的实体
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public JObject JGetBase(string sql, string connectionId)
        {
            JObject obj = new JObject();
            var connStr = AIOServiceConsts.GetConnString(connectionId);

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                {
                    conn.Open();
                }
                var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                // MySqlTransaction tran = conn.BeginTransaction();
                cmd.Transaction = conn.BeginTransaction();
                cmd.CommandTimeout = 3600;
                using (var dataReader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
                {
                    while (dataReader.Read())
                    {
                        for (int i = 0; i < dataReader.FieldCount; i++)
                        {
                            Type type = dataReader.GetFieldType(i);
                            string strKey = dataReader.GetName(i);
                            string strValue = dataReader[i].ToString();
                            obj.Add(strKey, strValue);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            return obj;
        }
        /// <summary>
        /// 获取一条数据,key值为列名
        /// </summary>
        /// <param name="sql">The SQL.</param>
        /// <param name="TenantId">The tenant identifier.</param>
        /// <returns>JObject.</returns>
        public Dictionary<string, string> GetOneRow(string sql, string connectionId = null)
        {
            Dictionary<string, string> obj = new Dictionary<string, string>();

            using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString(connectionId)))
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                {
                    conn.Open();
                }
                var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                // MySqlTransaction tran = conn.BeginTransaction();
                cmd.Transaction = conn.BeginTransaction();
                cmd.CommandTimeout = 3600;
                using (var dataReader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
                {
                    while (dataReader.Read())
                    {
                        for (int i = 0; i < dataReader.FieldCount; i++)
                        {
                            Type type = dataReader.GetFieldType(i);
                            string strKey = dataReader.GetName(i);
                            string strValue = dataReader[i].ToString();
                            obj.Add(strKey, strValue);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            return obj;
        }

        public List<JObject> JGetAll(string sql, int? TenantId, bool isKeyToLower = true, bool isValueToString = true)
        {
            return JGetAllBase(sql, TenantId?.ToString(), isKeyToLower, isValueToString);
        }
        /// <summary>
        /// 获取json格式的实体列表
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public List<JObject> JGetAllBase(string sql, string connectionId, bool isKeyToLower = true, bool isValueToString = true)
        {
            var list = new List<JObject>();
            var connStr = AIOServiceConsts.GetConnString(connectionId);
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                cmd.CommandTimeout = 3600;
                using (var dataReader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
                {
                    while (dataReader.Read())
                    {
                        var node = new JObject();
                        for (int i = 0; i < dataReader.FieldCount; i++)
                        {
                            Type type = dataReader.GetFieldType(i);
                            string strKey = isKeyToLower ? dataReader.GetName(i).ToLower() : dataReader.GetName(i);
                            if (isValueToString)
                            {
                                node.Add(strKey, dataReader[i].ToString());
                            }
                            else
                            {
                                if (dataReader[i] != null)
                                {
                                    switch (dataReader[i].ToString())
                                    {
                                        case "true":
                                            node.Add(strKey, true);
                                            break;
                                        case "false":
                                            node.Add(strKey, false);
                                            break;
                                        default:
                                            node.Add(strKey, JToken.FromObject(dataReader[i]));
                                            break;
                                    }
                                }
                                else
                                    node.Add(strKey, JToken.FromObject(dataReader[i]));
                            }

                        }
                        list.Add(node);
                    }
                    dataReader.Dispose();
                }
            }
            return list;
        }
        /// <summary>
        /// 获取json格式的实体列表
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public List<JObject> JGetAll(string sql, System.Data.CommandType cmdType, MySqlParameter[] para, int? TenantId)
        {
            var list = new List<JObject>();
            using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString((TenantId == null ? null : TenantId.ToString()))))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                if (cmdType == null) cmd.CommandType = System.Data.CommandType.Text;
                else
                    cmd.CommandType = cmdType;
                cmd.CommandTimeout = 3600;
                if (para != null && para.Length > 0)
                {
                    cmd.Parameters.AddRange(para);
                }

                using (var dataReader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
                {
                    //cmd.Transaction.Commit();
                    while (dataReader.Read())
                    {
                        var node = new JObject();
                        for (int i = 0; i < dataReader.FieldCount; i++)
                        {
                            Type type = dataReader.GetFieldType(i);
                            string strKey = dataReader.GetName(i);
                            node.Add(strKey, dataReader[i].ToString());

                        }
                        list.Add(node);
                    }
                    dataReader.Dispose();
                    //cmd.Parameters.Clear();
                }
                return list;
            }

        }

        /// <summary>
        /// 获取json格式的实体列表,查询默认数据库数据，牵涉多租户多数据库，如果查询不是主数据库数据，则异常
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public List<JObject> JGetAll(string sql, System.Data.CommandType cmdType, MySqlParameter[] para)
        {
            var list = new List<JObject>();
            using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.ConnectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                if (cmdType == null) cmd.CommandType = System.Data.CommandType.Text;
                else
                    cmd.CommandType = cmdType;
                cmd.CommandTimeout = 3600;
                if (para != null && para.Length > 0)
                {
                    cmd.Parameters.AddRange(para);
                }

                using (var dataReader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
                {
                    //cmd.Transaction.Commit();
                    while (dataReader.Read())
                    {
                        var node = new JObject();
                        for (int i = 0; i < dataReader.FieldCount; i++)
                        {
                            Type type = dataReader.GetFieldType(i);
                            string strKey = dataReader.GetName(i);
                            node.Add(strKey, dataReader[i].ToString());

                        }
                        list.Add(node);
                    }
                    dataReader.Dispose();
                    cmd.Parameters.Clear();
                }
                return list;
            }

        }
        /// <summary>
        /// 获取json格式的实体列表
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public List<JObject> JGetAll(string sql, System.Data.CommandType cmdType, MySqlParameter[] para, int? TenantId, out JObject jObject)
        {
            var list = new List<JObject>();
            jObject = new JObject();
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString((TenantId == null ? null : TenantId.ToString()))))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                if (cmdType == null) cmd.CommandType = System.Data.CommandType.Text;
                else
                    cmd.CommandType = cmdType;
                cmd.CommandTimeout = 3600;
                cmd.Parameters.Clear();
                if (para != null && para.Length > 0)
                {

                    int index = 0;
                    foreach (MySqlParameter p in para)
                    {
                        if (p.Direction == System.Data.ParameterDirection.Output)
                        {
                            keyValuePairs.Add(p.ParameterName, index.ToString());
                        }
                        index++;
                    }
                    cmd.Parameters.AddRange(para);
                }

                using (var dataReader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
                {
                    //cmd.Transaction.Commit();
                    while (dataReader.Read())
                    {
                        var node = new JObject();
                        for (int i = 0; i < dataReader.FieldCount; i++)
                        {
                            Type type = dataReader.GetFieldType(i);
                            string strKey = dataReader.GetName(i);
                            node.Add(strKey.ToLower(), dataReader[i].ToString());

                        }
                        list.Add(node);
                    }

                    dataReader.Dispose();
                    if (para != null && keyValuePairs != null && keyValuePairs.Count > 0)
                    {
                        int KeyIndex = 0;
                        foreach (var item in keyValuePairs)
                        {
                            int.TryParse(item.Value, out KeyIndex);
                            jObject.Add(item.Key, (para[KeyIndex].Value ?? "").ToString());
                        }
                    }
                    //cmd.Parameters.Clear();   //注释，不然无法获取output值
                }
                return list;
            }

        }
        public int ExecuteSql(string sql, string connectionId = null)
        {
            int rowEffect = 0;
            using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString(connectionId)))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                MySqlTransaction tran = conn.BeginTransaction();
                cmd.Transaction = tran;
                rowEffect = cmd.ExecuteNonQuery();
                cmd.Transaction.Commit();
            }
            return rowEffect;
        }
        public object ExecuteScalarSql(string sql, string connectionId = null)
        {
            object rowEffect;
            using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString(connectionId)))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                MySqlTransaction tran = conn.BeginTransaction();
                cmd.Transaction = tran;
                rowEffect = cmd.ExecuteScalar();
                cmd.Transaction.Commit();
            }
            return rowEffect;
        }
        /// <summary>
        /// 执行多条SQL语句，实现数据库事务。
        /// </summary>
        /// <param name="SQLStringList">多条SQL语句</param>		
        public int ExecuteSqlTran(List<String> SQLStringList, string connectionId = null)
        {
            using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString(connectionId)))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = conn;
                MySqlTransaction tx = conn.BeginTransaction();
                cmd.Transaction = tx;
                try
                {
                    int count = 0;
                    for (int n = 0; n < SQLStringList.Count; n++)
                    {
                        string strsql = SQLStringList[n];
                        if (strsql.Trim().Length > 1)
                        {
                            cmd.CommandText = strsql;
                            count += cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                    return count;
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw ex;
                    return 0;
                }
            }
        }
        /// <summary>
        /// 传递sql查询语句和需要执行的库链接
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="connStr"></param>
        /// <returns></returns>
        public object ExecuteScalarSqlByConnStr(string sql, string connStr)
        {
            object rowEffect;
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                MySqlTransaction tran = conn.BeginTransaction();
                cmd.Transaction = tran;
                rowEffect = cmd.ExecuteScalar();
                cmd.Transaction.Commit();
            }
            return rowEffect;
        }
        /// <summary>
        /// 检测数据库连接是否成功
        /// </summary>
        /// <returns></returns>
        public bool CheckDataBaseConn(string ConnStr)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnStr))
                {
                    if (conn.State == System.Data.ConnectionState.Closed)
                        conn.Open();
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
        public static JObject ReadProcContent(string sql, int? TenantId)
        {
            string strValue = "";
            var node = new JObject();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString((TenantId == null ? null : TenantId.ToString()))))
                {
                    conn.Open();
                    var cmd = conn.CreateCommand();
                    cmd.CommandText = sql;
                    MySqlTransaction tran = conn.BeginTransaction();
                    cmd.Transaction = tran;

                    using (var dataReader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
                    {
                        while (dataReader.Read())
                        {
                            for (int i = 0; i < dataReader.FieldCount; i++)
                            {
                                strValue += dataReader[i].ToString();
                            }
                        }
                        dataReader.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                node.Add("err", ex.Message);
                return node;
            }
            node.Add("text", (JToken)strValue);
            return node;
        }
        //add your common methods for all repositories
    }

    /// <summary>
    /// Base class for custom repositories of the application.
    /// This is a shortcut of <see cref="AbpZeroTemplateRepositoryBase{TEntity,TPrimaryKey}"/> for <see cref="int"/> primary key.
    /// </summary>
    /// <typeparam name="TEntity">Entity type</typeparam>
    public abstract class AbpZeroTemplateRepositoryBase<TEntity> : AbpZeroTemplateRepositoryBase<TEntity, int>
        where TEntity : class, IEntity<int>
    {
        protected AbpZeroTemplateRepositoryBase(IDbContextProvider<AIOServiceDbContext> dbContextProvider)
            : base(dbContextProvider)
        {

        }

        //do not add any method here, add to the class above (since this inherits it)!!!
    }
}
