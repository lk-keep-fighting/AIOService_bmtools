using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore;
using Abp.EntityFrameworkCore.Repositories;
using MySql.Data.MySqlClient;
using Newtonsoft.Json.Linq;

namespace AIOService.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Base class for custom repositories of the application.
    /// </summary>
    /// <typeparam name="TEntity">Entity type</typeparam>
    /// <typeparam name="TPrimaryKey">Primary key type of the entity</typeparam>
    public abstract class AIOServiceRepositoryBase<TEntity, TPrimaryKey> : EfCoreRepositoryBase<AIOServiceDbContext, TEntity, TPrimaryKey>
        where TEntity : class, IEntity<TPrimaryKey>
    {
        protected AIOServiceRepositoryBase(IDbContextProvider<AIOServiceDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }
        ///// <summary>
        ///// 获取一个值
        ///// </summary>
        ///// <param name="sql"></param>
        ///// <returns></returns>
        //public object JGetSingle(string sql,int? TenantId)
        //{
        //    object ret = null;
        //    using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString((TenantId==null ?null:TenantId.ToString()))))
        //    {
        //        conn.Open();
        //        var cmd = conn.CreateCommand();

        //        cmd.CommandText = sql;
        //        MySqlTransaction tran = conn.BeginTransaction();
        //        cmd.Transaction = tran;
        //        using (var dataReader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
        //        {
        //            while (dataReader.Read())
        //            {
        //                for (int i = 0; i < dataReader.FieldCount; i++)
        //                {
        //                    Type type = dataReader.GetFieldType(i);
        //                    //string strKey = dataReader.GetName(i);
        //                    //string strValue = dataReader[i].ToString();
        //                    ret = dataReader[i].ToString();
        //                    break;
        //                }
        //            }
        //            dataReader.Dispose();
        //        }
        //    }
        //    return ret;
        //}
        ///// <summary>
        ///// 获取json格式的实体
        ///// </summary>
        ///// <param name="sql"></param>
        ///// <returns></returns>
        //public JObject JGet(string sql,int? TenantId)
        //{
        //    JObject obj = new JObject();
        //    using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString((TenantId == null ? null : TenantId.ToString()))))
        //    {
        //        conn.Open();
        //        var cmd = conn.CreateCommand();

        //        cmd.CommandText = sql;
        //        MySqlTransaction tran = conn.BeginTransaction();
        //        cmd.Transaction = tran;
        //        using (var dataReader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
        //        {
        //            while (dataReader.Read())
        //            {
        //                for (int i = 0; i < dataReader.FieldCount; i++)
        //                {
        //                    Type type = dataReader.GetFieldType(i);
        //                    string strKey = dataReader.GetName(i);
        //                    string strValue = dataReader[i].ToString();
        //                    obj.Add(strKey, strValue);
        //                }
        //            }
        //            dataReader.Dispose();
        //        }
        //    }
        //    return obj;
        //}
        ///// <summary>
        ///// 获取json格式的实体列表
        ///// </summary>
        ///// <param name="sql"></param>
        ///// <returns></returns>
        //public List<JObject> JGetAll(string sql,int? TenantId)
        //{
        //    var list = new List<JObject>();
        //    using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString((TenantId == null ? null : TenantId.ToString()))))
        //    {
        //        conn.Open();
        //        var cmd = conn.CreateCommand();
        //        cmd.CommandText = sql;
        //        using (var dataReader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
        //        {
        //            while (dataReader.Read())
        //            {
        //                var node = new JObject();
        //                for (int i = 0; i < dataReader.FieldCount; i++)
        //                {
        //                    Type type = dataReader.GetFieldType(i);
        //                    string strKey = dataReader.GetName(i).ToLower();
        //                    string strValue = dataReader[i].ToString();
        //                    node.Add(strKey, strValue);
        //                }
        //                list.Add(node);
        //            }
        //            dataReader.Dispose();
        //        }
        //    }
        //    return list;
        //}


        ///// <summary>
        ///// 获取json格式的实体列表
        ///// </summary>
        ///// <param name="sql"></param>
        ///// <returns></returns>
        //public List<JObject> JGetAll(string sql, System.Data.CommandType cmdType, MySqlParameter[] para,int? TenantId)
        //{
        //    var list = new List<JObject>();
        //    using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString((TenantId == null ? null : TenantId.ToString()))))
        //    {
        //        conn.Open();
        //        var cmd = conn.CreateCommand();
        //        cmd.CommandText = sql;
        //        if (cmdType == null) cmd.CommandType = System.Data.CommandType.Text;
        //        else
        //            cmd.CommandType = cmdType;
        //        if (para != null && para.Length > 0)
        //        {
        //            cmd.Parameters.AddRange(para);
        //        }

        //        using (var dataReader = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
        //        {
        //            //cmd.Transaction.Commit();
        //            while (dataReader.Read())
        //            {
        //                var node = new JObject();
        //                for (int i = 0; i < dataReader.FieldCount; i++)
        //                {
        //                    Type type = dataReader.GetFieldType(i);
        //                    string strKey = dataReader.GetName(i);
        //                    node.Add(strKey, dataReader[i].ToString());

        //                }
        //                list.Add(node);
        //            }
        //            dataReader.Dispose();
        //            cmd.Parameters.Clear();
        //        }
        //        return list;
        //    }

        //}

        //public int ExecuteSql(string sql,int? TenantId)
        //{
        //    int rowEffect = 0;
        //    using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString((TenantId == null ? null : TenantId.ToString()))))
        //    {
        //        conn.Open();
        //        var cmd = conn.CreateCommand();
        //        cmd.CommandText = sql;
        //        MySqlTransaction tran = conn.BeginTransaction();
        //        cmd.Transaction = tran;
        //        rowEffect = cmd.ExecuteNonQuery();
        //        cmd.Transaction.Commit();
        //    }
        //    return rowEffect;
        //}
        //public object ExecuteScalarSql(string sql,int? TenantId)
        //{
        //    object rowEffect;
        //    using (MySqlConnection conn = new MySqlConnection((TenantId == null ? null : TenantId.ToString())))
        //    {
        //        conn.Open();
        //        var cmd = conn.CreateCommand();
        //        cmd.CommandText = sql;
        //        MySqlTransaction tran = conn.BeginTransaction();
        //        cmd.Transaction = tran;
        //        rowEffect = cmd.ExecuteScalar();
        //        cmd.Transaction.Commit();
        //    }
        //    return rowEffect;
        //}
     
        // Add your common methods for all repositories
    }

    /// <summary>
    /// Base class for custom repositories of the application.
    /// This is a shortcut of <see cref="AIOServiceRepositoryBase{TEntity,TPrimaryKey}"/> for <see cref="int"/> primary key.
    /// </summary>
    /// <typeparam name="TEntity">Entity type</typeparam>
    public abstract class AIOServiceRepositoryBase<TEntity> : AIOServiceRepositoryBase<TEntity, int>, IRepository<TEntity>
        where TEntity : class, IEntity<int>
    {
        protected AIOServiceRepositoryBase(IDbContextProvider<AIOServiceDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        // Do not add any method here, add to the class above (since this inherits it)!!!
    }
}
