using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using AIOService.Authorization.Users;
using AIOService.Dto;
using AIOService.Dto.SqlDto;
using AIOService.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace AIOService.IRepositories
{
    public interface IFormDataRepository : IRepositoryBase
    {
        //List<FormData> FromSql(string sql);
        List<JObject> GetDatasFromSql(string sql, int? TenantId);
        /// <summary>
        /// 通过sql语句查询，返回受影响行数
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        // int ExecuteSql(string sql, int? TenantId = null);
        // /// <summary>
        // /// 事务批量执行sql，返回受影响行数
        // /// </summary>
        // /// <param name="SQLStringList"></param>
        // /// <param name="TenantId"></param>
        // /// <returns></returns>
        // int ExecuteSql(List<String> SQLStringList, int? TenantId = null);
        /// <summary>
        /// 判断是否有数据
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="PrimaryKey"></param>
        /// <param name="Id"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        List<JObject> GetPermissionData(string TableName, string PrimaryKey, string Id, string UserId, int? TenantId);
        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="DisColumns">显示的列名</param>
        /// <param name="strWhere">条件</param>
        /// <returns></returns>
        List<JObject> GetPermissionData(string TableName, string DisColumns, string strWhere, int? TenantId);
        /// <summary>
        /// 根据用户组获取已分配或未分配的用户
        /// </summary>
        /// <param name="TeamId">用户组</param>
        /// <param name="TenantId">租户</param>
        /// <returns></returns>
        List<UsersAllotRoleInputDto> GetTeamUsersList(int TeamId, int? TenantId);
        /// <summary>
        /// 批量解除用户和用户组关系
        /// </summary>
        /// <param name="TeamId">用户组Id</param>
        /// <param name="userIds">用户Id</param>
        /// <param name="TenantId">租户</param>
        /// <returns></returns>
        bool TeamUnbindUsers(int TeamId, List<long> userIds, int? TenantId);
        /// <summary>
        /// 批量绑定用户与用户组关系
        /// </summary>
        /// <param name="list">用户组，用户关系实体</param>
        /// <returns></returns>
        bool TeamBatchBindingUsers(List<UserRole> list);
        /// <summary>
        /// 获取关联表的Tab->{ID,名称,关联Id}
        /// </summary>
        /// <param name="FormId"></param>
        /// <returns></returns>
        // List<FormRelaTableDto> QryFormDataRelaTable(string FormId, int? TenantId, long? UserId, List<int> roleIds);
        /// <summary>
        /// 加载用户
        /// </summary>
        /// <param name="InputStr"></param>
        /// <returns></returns>
        List<UserListDto> GetUserALL(int? TenantId, string InputStr);
        /// <summary>
        /// 用户禁用
        /// </summary>
        /// <param name="UserId">用户ID</param>
        /// <returns></returns>
        bool ModifyUserIsActive(User user);
        /// <summary>
        /// 判断字段类型
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="FieldName"> 字段名</param>
        /// <returns></returns>
        JObject Table_FieldNameByType(string TableName, string FieldName, int? TenantId);
        /// <summary>
        /// 判断字段是否自增长
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="FieldName"> 字段名</param>
        /// <returns></returns>
        SqlColumnDto syscolumns(string TableName, string FieldName, int? TenantId, string connectionId);
        /// <summary>
        /// 查询表中字段
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="FieldNames">字段名，支持多个，传"字段1","字段2"格式</param>
        /// <returns></returns>
        List<JObject> syscolumnsField(string tableName, string FieldNames, int? TenantId, string connectionId = "");
        /// <summary>
        /// 查询表单关联字段
        /// </summary>
        /// <param name="l"></param>
        /// <param name="formId"></param>
        /// <returns></returns>
        FormDto GetFormRela(List<string> l, string formId);
        /// <summary>
        /// 查询表单关联字段
        /// </summary>
        /// <param name="l"></param>
        /// <param name="formId"></param>
        /// <returns></returns>
        List<JObject> GetFormRelaSql(FormRelaEditDto input, int? TenantId);
        /// <summary>
        /// 判断是否有数据
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="strWhere">条件</param>
        /// <returns></returns>
        List<JObject> GetPermissionData(string TableName, string strWhere, int? TenantId);
        /// <summary>
        /// 表单编辑获取关联信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        JObject QryRelaField(FormRelaEditDto input, int? TenantId);
        /// <summary>
        /// 动态添加数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="sqlColumns">列名</param>
        /// <param name="sqlValues">值</param>
        /// <returns></returns>
        bool CreateForm(string TableName, StringBuilder sqlColumns, StringBuilder sqlValues, int? TenantId, string connectionId, out string sqlStr);
        /// <summary>
        /// 生成插入sql
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="sqlColumns"></param>
        /// <param name="sqlValues"></param>
        /// <param name="connectionId"></param>
        /// <returns></returns>
        string BuildInsertSql(string TableName, StringBuilder sqlColumns, StringBuilder sqlValues, string connectionId);
        /// <summary>
        /// 动态添加数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="sqlColumns">列名</param>
        /// <param name="sqlValues">值</param>
        /// <returns></returns>
        int ApiCreateData(string TableName, string sqlColumns, string sqlValues, int? TenantId);
        /// <summary>
        /// 动态添加数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="sqlColumns">更改数据列表和值</param>
        /// <param name="primaryKay">主键</param>
        /// <param name="_id">主键值</param>
        /// <returns></returns>
        bool UpdatgeForm(string TableName, StringBuilder strUpdateSql, string primaryKay, string _id, int? TenantId, string connectionId);
        /// <summary>
        /// 动态添加数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="sqlColumns">更改数据列表和值</param>
        /// <param name="primaryKay">主键</param>
        /// <param name="_id">主键值</param>
        /// <returns></returns>
        int ApiUpdatgeForm(string TableName, StringBuilder strUpdateSql, string primaryKay, string _id, int? TenantId, string connectionId);
        /// <summary>
        /// SqlBulkCopy批量添加数据
        /// </summary>
        /// <param name="dt">数据表</param>
        /// <param name="TableName">表名</param>
        /// <param name="list">实际表所有列属性集合</param>
        /// <param name="Msg">返回的异常消息</param>
        /// <returns></returns>
        bool ExecuteSqlBulkCopyTran(DataTable dt, string TableName, List<JObject> list, int? TenantId, out string Msg);
        /// <summary>
        /// 获取所有列名
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="FieldName"> 字段名</param>
        /// <returns></returns>
        List<JObject> TableSysColumns(string TableName, string FieldName, int? TenantId);
        /// <summary>
        /// 动态添加数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="sqlColumns">更改数据列表和值</param>
        /// <param name="strWhere">更新条件</param>
        /// <returns></returns>
        int ApiUpdatgeForm(string TableName, StringBuilder strUpdateSql, StringBuilder strWhere, int? TenantId);
        /// <summary>
        /// 动态删除数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="strWhere">条件</param>
        /// <returns></returns>
        int ApiDeleteForm(string TableName, string strWhere, int? TenantId);
        /// <summary>
        /// 批量添加或更新
        /// </summary>
        /// <param name="AddFields"></param>
        /// <param name="ModifyFields"></param>
        /// <returns></returns>
        bool BatchAddModify(List<Entities.FormField> AddFields, List<Entities.FormField> ModifyFields);
        /// <summary>
        /// 更新Form
        /// </summary>
        /// <param name="f"></param>
        /// <returns></returns>
        bool BatdchFormModify(Entities.Form f);
    }
}
