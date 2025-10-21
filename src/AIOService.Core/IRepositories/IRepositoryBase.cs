using System;
using System.Collections.Generic;
using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Newtonsoft.Json.Linq;

namespace AIOService.IRepositories
{
    public interface IRepositoryBase
    {
        /// <summary>
        /// 获取一个值
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        object JGetSingle(string sql, string connectionId = null);
        /// <summary>
        /// 获取json格式的实体
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        JObject JGet(string sql, int? TenantId);
        JObject JGetBase(string sql, string dbConnectionId);
        /// <summary>
        /// 获取一条数据,key值为列名
        /// </summary>
        /// <param name="sql">The SQL.</param>
        /// <param name="TenantId">The tenant identifier.</param>
        /// <returns>JObject.</returns>
        Dictionary<string, string> GetOneRow(string sql, string connectionId = null);
        /// <summary>
        /// 获取json格式的实体列表
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        List<JObject> JGetAll(string sql, int? TenantId, bool isKeyToLower = true, bool isValueToString = true);
        /// <summary>
        /// 通过数据库连接查询数据
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="dbConnectionId"></param>
        /// <param name="isKeyToLower"></param>
        /// <param name="isValueToString"></param>
        /// <returns></returns>
        List<JObject> JGetAllBase(string sql, string dbConnectionId, bool isKeyToLower = true, bool isValueToString = true);
        int ExecuteSql(string sql, string connectionId = null);
        object ExecuteScalarSql(string sql, string connectionId = null);
        // /// <summary>
        // /// 事务批量执行sql，返回受影响行数
        // /// </summary>
        // /// <param name="SQLStringList"></param>
        // /// <param name="TenantId"></param>
        // /// <returns></returns>
        // int ExecuteSql(List<String> SQLStringList, int? TenantId = null);
        /// <summary>
        /// 执行多条SQL语句，实现数据库事务。
        /// </summary>
        /// <param name="SQLStringList">多条SQL语句</param>		
        int ExecuteSqlTran(List<String> SQLStringList, string connectionId = null);
        /// <summary>
        /// 防止多租户多数据库情况，此查询主数据库信息。根据数据库配置文件配置的连接字符串查询数据，不支持租户已配置其它数据库，并且此获取从数据库数据
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        // object ExecuteScalarSql(string sql);
        /// <summary>
        /// 传递sql查询语句和需要执行的库链接
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="connStr"></param>
        /// <returns></returns>
        // object ExecuteScalarSql(string sql, string connStr);
        /// <summary>
        /// 检测数据库连接是否成功
        /// </summary>
        /// <returns></returns>
        bool CheckDataBaseConn(string ConnStr);
    }
}
