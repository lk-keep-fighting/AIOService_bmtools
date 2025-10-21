using Abp.Domain.Repositories;
using AIOService.Dto;
using AIOService.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.IRepositories
{
    public interface IFormRepository : IRepository<AIOService.Entities.Form, string>, IRepositoryBase
    {
        bool IsTableExist(string tableName, string connectionId = null);
        bool IsColumnExist(string tableName, string columnName, string connectionId = null);
        List<JObject> GetTables(string connectionId);
        List<JObject> GetTableFields(string FormId);
        /// <summary>
        /// 获取表字段
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="connectionId"></param>
        /// <param name="TenantId"></param>
        /// <returns></returns>
        List<JObject> GetTableColumns(string tableName, string connectionId = null);
        bool CreateTable(string TableName, int? TenantId, string connectionId = null);
        /// <summary>
        /// 创建指定主键的表
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="primaryKey"></param>
        /// <param name="TenantId"></param>
        /// <param name="connectionId"></param>
        /// <returns></returns>
        bool CreateEmptyTableWithPrimaryKey(string TableName, string primaryKey, int? TenantId, string connectionId);
        /// <summary>
        /// 表字段添加
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="columnName">新增列名</param>
        /// <param name="dataLength">字段类型长度</param>
        /// <param name="TypeId">列名类型</param>
        /// <returns>执行结果返回bool值</returns>
        bool AddColumn(string tableName, string columnName, int? dataLength, string SqlType, string TypeId, int? TenantId, string connectionId);
        bool ReNameColumn(string tableName, string oldName, string newName, string connectionId = null);
        bool DeleteColumn(string tableName, string columnName, string connectionId = null);
        bool DeleteRow(string tableName, string primaryKay, string strWhere, string connectionId = null);
        bool ModifyRow(string tableName, string MySqlParameters, string FieldName, string FieldValue, string connectionId = null);
        /// <summary>
        /// 判断存储过程是否存在
        /// </summary>
        bool IsProcNameExist(string ProcName, int? TenantId, string connectionId = null);
        /// <summary>
        /// 创建操作存储过程
        /// </summary>
        /// <param name="ProcName"></param>
        /// <param name="keyValuePairs">追加额外参数,参数类型 nvarchar(max)</param>
        /// <returns></returns>
        object CreateOperate(string ProcName, Dictionary<string, object> keyValuePairs, int? TenantId, string connectionId = null);
        /// <summary>
        /// 创建操作存储过程（按钮）
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        object CreateForms(string ProcName, string connectionId = null);
        /// <summary>
        /// 业务操作存储过程
        /// </summary>
        /// <param name="ProcName">存储过程名称</param>
        /// <param name="FormId">表单ID</param>
        /// <param name="SetPrimaryKey">操作数据ID字符串集合，以逗号分隔</param>
        /// <param name="OperateId">操作Id</param>
        /// <param name="OperateName">操作名称</param>
        /// <param name="UserId">当前操作用户ID</param>
        /// <param name="TenantId">当前操作用户所在用户组ID</param>
        /// <param name="keyValuePairs">操作按钮，额外追加参数</param>
        /// <returns></returns>
        JObject Operate(string ProcName, string FormId, string SetPrimaryKey, string OperateId, string OperateName, long UserId, int TenantId, Dictionary<string, object> keyValuePairs, string connectionId = null);
        /// <summary>
        /// 表存储过程查询
        /// </summary>
        /// <param name="ProcName">存储过程名称</param>
        /// <param name="FormId">表单ID</param>
        /// <param name="SetPrimaryKey">操作数据ID字符串集合，以逗号分隔</param>
        /// <param name="UserVisIds">用户标签ID，多个以逗号分隔</param>
        /// <param name="InputStr">模糊查询条件</param>
        /// <param name="PageNumber">页编码</param>
        /// <param name="PageSize">页规格</param>
        /// <param name="OperateId">操作ID</param>
        /// <param name="OperateName">操作名</param>
        /// <param name="UserId">操作用户</param>
        /// <param name="TenantId">当前租户</param>
        /// <returns></returns>
        List<JObject> FormProcSelect(string ProcName, string FormId, string SetPrimaryKey, string UserVisIds, string InputStr, int PageNumber, int PageSize, int OperateId, string OperateName, long UserId, int? TenantId, out int DataSum);
        /// <summary>
        /// 公共存储过程
        /// </summary>
        /// <param name="ProdName">存储过程名</param>
        /// <param name="paras">参数</param>
        /// <returns></returns>
        JObject StoredProcedure(string ProdName, Dictionary<string, object> Para, int? TenantId);
        /// <summary>
        /// 更新数据库
        /// </summary>
        /// <param name="SQL">SQL语句</param>
        /// <returns></returns>
        // bool ExecuteStrSql(string SQL, int? TenantId);

        bool FormAuthorityMethod(long UserId, string TableName, List<int> roleIds);
        /// <summary>
        /// 新建表
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        string CreateTableTemp(string TableName, string Fileds);
        /// <summary>
        /// 判断表中数据
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="strWhere">条件</param>
        /// <returns></returns>
        //bool IsTableFieldValue(string tableName, string strWhere, int? TenantId);
        bool IsTableFieldValue(string tableName, string strWhere, int? TenantId, string connectionId);
        /// <summary>
        /// 获取表中数据
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="strWhere">条件</param>
        /// <returns></returns>
        JObject GetFormDataList(string tableName, string strWhere, int? TenantId);
        /// <summary>
        /// 映射表添加默认字段
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        // bool CreateMappingTableClm(string TableName, int? TenantId);
        /// <summary>
        /// 获取FormField,某字段配置的值
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="FieldId">字段ID</param>
        /// <param name="PartValue">筛选值</param>
        /// <param name="TenantId">租户</param>
        /// <returns></returns>
        object GetFormFieldRulePart(string FormId, string FieldId, string PartValue, int? TenantId, int index);
        /// <summary>
        /// 检查表单是否被关联 true：被关联  false：未被关联
        /// </summary>
        /// <param name="FormId">表单Id</param>
        /// <returns>true：被关联  false：未被关联</returns>
        bool FormRelaTable(string FormId);
        /// <summary>
        /// 获取表单总数
        /// </summary>
        /// <returns></returns>
        int FormsTotal(int? TenantId);
        /// <summary>
        /// 获取租户在用总数
        /// </summary>
        /// <returns></returns>
        int TenantsTotal(int? TenantId);
        /// <summary>
        /// 检测数据库是否连接成功
        /// </summary>
        /// <returns></returns>
        bool CheckDataBaseConnString(string ConnStr);
        /// <summary>
        /// 注册租户，创建新库时，需创建固定函数
        /// </summary>
        /// <param name="ConnStr">数据库链接</param>
        /// <returns></returns>
        bool CreateFunction(string ConnStr);
        /// <summary>
        /// 根据Id查询表单，不会根据租户、删除状态筛选
        /// </summary>
        /// <param name="Id">FormId</param>
        /// <returns></returns>
        Form GetFormIgnoreFilter(string Id);
        /// <summary>
        /// 根据Id查询表单和表单字段，不会根据租户、删除状态筛选
        /// </summary>
        /// <param name="Id">FormId</param>
        /// <returns></returns>
        Form GetFormAndFieldsIgnoreFilter(string Id);
        /// <summary>
        /// 根据Id查询表单字段，不会根据租户、删除状态筛选
        /// </summary>
        /// <param name="Id">FormId</param>
        /// <returns></returns>
        FormField GetFieldIgnoreFilter(string Id);
        /// <summary>
        /// 根据formId查询表单字段，不会根据租户、删除状态筛选
        /// </summary>
        /// <param name="formId">formId</param>
        /// <returns></returns>
        List<FormField> GetFieldsByFormIdIgnoreFilter(string formId);
        /// <summary>
        /// 根据fieldIds查询表单字段，不会根据租户、删除状态筛选
        /// </summary>
        /// <param name="fieldIds">fieldIds</param>
        /// <returns></returns>
        List<FormField> GetFieldsIgnoreFilter(List<string> fieldIds);

        /// <summary>
        /// 复制表
        /// type:
        /// map-映射表,只是新增表单和字段，但还是指向同一个物理表；
        /// new-新建表，使用相同的表结构
        /// copy-复制表格结构以及数据
        /// </summary>
        /// <param name="input"></param>
        int CopyForm(string oldTable, string newTable, string type);
        /// <summary>
        /// 查询所有关联表单
        /// </summary>
        /// <param name="FormId"></param>
        /// <param name="TenantId"></param>
        /// <param name="UserId"></param>
        /// <param name="rolds"></param>
        /// <returns></returns>
        List<FormRelaTableDto> QryFormRelaTable(string FormId, int? TenantId, long? UserId, List<int> rolds);
    }
}
