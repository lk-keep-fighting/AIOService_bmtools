using AIOService.Entities;
using AIOService.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;
using Abp.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Data.SqlClient;
using System.Linq;
using System.Collections;
using MySql.Data.MySqlClient;
using AIOService.Dto;

namespace AIOService.EntityFrameworkCore.Repositories
{
    public class FormRepository : AbpZeroTemplateRepositoryBase<Form, string>, IFormRepository
    {

        public static Dictionary<string, Form> formCache;
        public static Dictionary<string, FormField> fieldCache;
        Abp.Domain.Repositories.IRepository<FormOperate, long> _formOperateRepository;
        Abp.Domain.Repositories.IRepository<FormField, string> _formFieldRepository;
        static FormRepository()
        {
            formCache = new Dictionary<string, Form>();
            fieldCache = new Dictionary<string, FormField>();
        }
        FormDataRepository _dataRepository;
        IDbContextProvider<AIOServiceDbContext> _dbContextProvider;
        public FormRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider,
            FormDataRepository dataRepository,
            Abp.Domain.Repositories.IRepository<FormOperate, long> formOperateRepository,
            Abp.Domain.Repositories.IRepository<FormField, string> formFieldRepository) : base(dbContextProvider)
        {
            _dataRepository = dataRepository;
            _dbContextProvider = dbContextProvider;
            _formOperateRepository = formOperateRepository;
            _formFieldRepository = formFieldRepository;
        }
        public List<JObject> GetTables(string connectionId = null)
        {
            if (connectionId == null)//临时使用，跨服务器分库，需要取连接字符串切换数据源
                connectionId = Context.Database.GetDbConnection().Database;
            else
            {
                if (!AIOServiceConsts.ConnStrings.ContainsKey(connectionId))
                {
                    var list = Context.FormConnection.ToList();
                    if (list.Count > 0)
                    {
                        list.ForEach(i =>
                        {
                            if (!AIOServiceConsts.ConnStrings.ContainsKey(i.Id))
                            {
                                AIOServiceConsts.CacheConnString(i.Id, i.ConnectionString);
                            }
                        });
                    }
                }
            }
            string Sql = "select table_name as name from information_schema.tables where table_schema = '" + connectionId + "'";
            //string Sql = "SELECT name FROM sys.objects WHERE type='U'";
            return JGetAllBase(Sql, connectionId);
        }

        public List<JObject> GetTableFields(string FormId)
        {
            var form = Context.Form.Find(FormId);
            string tName = form?.TableName;
            var connectionId = string.IsNullOrWhiteSpace(form.ConnectionId) ? Context.Database.GetDbConnection().Database : form.ConnectionId;//临时使用，跨服务器分库，需要取连接字符串切换数据源
            // var Sql = " select column_name as name from information_schema.columns where table_schema = '" + connectionId + "' and table_name = '" + tName + "'";
            var Sql = "select column_name as dataIndex,COLUMN_COMMENT as name,if(IS_NULLABLE='YES','false','true') as isRequired,if(COLUMN_KEY='UNI','true','false') as isUnique,if(COLUMN_KEY='PRI','true','false') as isPrimaryKey,COLUMN_TYPE as sqlType,DATA_TYPE as storeType,CHARACTER_MAXIMUM_LENGTH as storeLength  from information_schema.columns where table_schema = '" + connectionId + "' and table_name = '" + tName + "'";
            return JGetAllBase(Sql, connectionId, false, false);
        }
        public List<JObject> GetTableColumns(string tableName, string connectionId)
        {
            var conId = string.IsNullOrWhiteSpace(connectionId) ? Context.Database.GetDbConnection().Database : connectionId;//临时使用，跨服务器分库，需要取连接字符串切换数据源
            var Sql = "select column_name as dataIndex,COLUMN_COMMENT as name,if(IS_NULLABLE='YES','false','true') as isRequired,if(COLUMN_KEY='UNI','true','false') as isUnique,if(COLUMN_KEY='PRI','true','false') as isPrimaryKey,COLUMN_TYPE as sqlType,DATA_TYPE as storeType,CHARACTER_MAXIMUM_LENGTH as storeLength  from information_schema.columns where table_schema = '" + connectionId + "' and table_name = '" + tableName + "'";
            return JGetAllBase(Sql, connectionId, false, false);
        }
        /// <summary>
        /// 新建表
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        public bool CreateTable(string TableName, int? TenantId, string connectionId)
        {
            //mssql:string strSqlValue = string.Format("CREATE TABLE [dbo].[{0}]( _id varchar(36) primary key NOT NULL,CreationTime datetime null,CreatorUserId bigint null,DeletionTime datetime null,DeleterUserId bigint null,IsDeleted  bit  null,ModificationTime datetime null,ModifierUserId bigint null)", TableName);
            var tName = string.IsNullOrWhiteSpace(connectionId) ? TableName : string.Format("`{0}`.`{1}`", connectionId, TableName);
            string strSqlValue = string.Format(@"CREATE TABLE {0}( _id varchar(36) NOT NULL,
            create_time datetime null,
            create_user bigint null,
            deleted_time datetime null,
            deleted_user bigint null,
            is_active  tinyint(1)  null,
            is_deleted  tinyint(1)  null,
            update_time datetime null,
            update_user bigint null,
            primary key (_id))", tName);
            ExecuteSql(strSqlValue);
            return true;
        }
        public bool CreateEmptyTableWithPrimaryKey(string TableName, string primaryKey, int? TenantId, string connectionId)
        {
            var tName = string.IsNullOrWhiteSpace(connectionId) ? TableName : string.Format("`{0}`.`{1}`", connectionId, TableName);
            string strSqlValue = string.Format(@"CREATE TABLE {0}( {1} varchar(36) NOT NULL,
            primary key ({1}))", tName, primaryKey);
            ExecuteSql(strSqlValue);
            return true;
        }
        /// <summary>
        /// 映射表添加默认字段
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>                                                                                                                            
        //         public bool CreateMappingTableClm(string TableName, int? TenantId)
        //         {
        //             string[] fields = new string[] { "CreationTime", "CreatorUserId", "DeletionTime", "DeleterUserId", "IsDeleted", "ModificationTime", "ModifierUserId" };
        //             string FieldNames = "'CreationTime','CreatorUserId','DeletionTime','DeleterUserId','IsDeleted','ModificationTime','ModifierUserId'";
        //             string strSqlValue = string.Format(@"DECLARE @t TABLE
        //     (
        //       ClmName VARCHAR(50) ,
        //       ClmType VARCHAR(50)
        //     )
        // INSERT  INTO @t
        //         ( ClmName, ClmType )
        // VALUES  ( 'CreationTime', -- ClmName - varchar(50)
        //           'datetime'  -- ClmType - varchar(50)
        //           )
        // INSERT  INTO @t
        //         ( ClmName, ClmType )
        // VALUES  ( 'CreatorUserId', -- ClmName - varchar(50)
        //           'bigint'  -- ClmType - varchar(50)
        //           )
        // INSERT  INTO @t
        //         ( ClmName, ClmType )
        // VALUES  ( 'DeletionTime', -- ClmName - varchar(50)
        //           'datetime'  -- ClmType - varchar(50)
        //           )
        // INSERT  INTO @t
        //         ( ClmName, ClmType )
        // VALUES  ( 'DeleterUserId', -- ClmName - varchar(50)
        //           'bigint'  -- ClmType - varchar(50)
        //           )
        // INSERT  INTO @t
        //         ( ClmName, ClmType )
        // VALUES  ( 'IsDeleted', -- ClmName - varchar(50)
        //           'bit'  -- ClmType - varchar(50)
        //           )
        // INSERT  INTO @t
        //         ( ClmName ,
        //           ClmType
        //         )
        // VALUES  ( 'ModificationTime' , -- ClmName - varchar(50)
        //           'datetime'  -- ClmType - varchar(50)
        //         )
        // INSERT  INTO @t
        //         ( ClmName, ClmType )
        // VALUES  ( 'ModifierUserId', -- ClmName - varchar(50)
        //           'bigint'  -- ClmType - varchar(50)
        //           )
        // DECLARE @Index INT ,
        //     @ClmName VARCHAR(50) ,
        //     @ClmType VARCHAR(50) ,
        //     @SQL VARCHAR(200)
        // SET @Index = 1;

        // WHILE @Index > 0
        //     BEGIN
        //         SELECT TOP 1
        //                 @ClmName = ClmName ,
        //                 @ClmType = ClmType
        //         FROM    @t 
        //         SELECT  COUNT(1)
        //         FROM    syscolumns
        //         WHERE   name = @ClmName
        //                 AND id = OBJECT_ID('{0}')
        //         IF ( SELECT COUNT(1)
        //              FROM   syscolumns
        //              WHERE  name = @ClmName
        //                     AND id = OBJECT_ID('{0}')
        //            ) = 0
        //             BEGIN
        //               SET @SQL=' alter table {0} add ['+@ClmName+'] '+@ClmType+' null '
        //               EXEC (@SQL);
        //             END
        //         DELETE  @t
        //         WHERE   ClmName = @ClmName;
        //         SELECT TOP 1
        //                 @Index = COUNT(ClmName)
        //         FROM    @t;
        //     END", TableName);
        //             ExecuteSql(strSqlValue, TenantId);
        //             return true;
        //         }
        //         /// <summary>
        /// 新建表
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        public string CreateTableTemp(string TableName, string Fileds)
        {
            // string strSqlValue = string.Format("CREATE TABLE [dbo].[{0}]( _id varchar(36) primary key NOT NULL,TenantId int null,CreationTime datetime null,CreatorUserId bigint null,DeletionTime datetime null,DeleterUserId bigint null,IsDeleted  bit  null,ModificationTime datetime null,ModifierUserId bigint null " + Fileds+")", TableName);
            string strSqlValue = string.Format("CREATE TABLE [{0}]( " + Fileds + ")", TableName);
            return strSqlValue;
        }
        /// <summary>
        /// 判断表是否已存在
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <returns>判断结果返回bool值</returns>
        public bool IsTableExist(string tableName, string connectionId = null)
        {
            var dbname = string.IsNullOrWhiteSpace(connectionId) ? Context.Database.GetDbConnection().Database : connectionId;
            string Sql = "select table_name as name from information_schema.tables where table_schema = '" + dbname + "' and table_name='" + tableName + "'";
            //string Sql = "SELECT name FROM sys.objects WHERE type='U'";
            return JGetAllBase(Sql, connectionId).Count > 0;
            // string strSqlValue = string.Format("select ObjectProperty(Object_ID( '[{0}]'),'IsUserTable')", tableName);// 1||null
            // if (string.IsNullOrEmpty(JGetSingle(strSqlValue, TenantId).ToString()))
            //     return false;
            // return true;
        }
        /// <summary>
        /// 判断表中数据
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="strWhere">条件</param>
        /// <returns></returns>
        public bool IsTableFieldValue(string tableName, string strWhere, int? TenantId, string connectionId)
        {
            var tName = string.IsNullOrWhiteSpace(connectionId) ? tableName : string.Format("`{0}`.`{1}`", connectionId, tableName);

            string strSqlValue = string.Format(" select * from {0}  ", tName);
            strSqlValue += (string.IsNullOrEmpty(strWhere ?? "")) ? "" : " WHERE " + strWhere;
            return JGetAllBase(strSqlValue, connectionId).Count > 0;
            // return JGetAll(strSqlValue, TenantId).Count > 0;
        }

        /// <summary>
        /// 获取表中数据
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="strWhere">条件</param>
        /// <returns></returns>
        [Obsolete]
        public JObject GetFormDataList(string tableName, string strWhere, int? TenantId)
        {
            string strSqlValue = string.Format(" select top 1 * from {0}  ", tableName);
            strSqlValue += (string.IsNullOrEmpty(strWhere ?? "")) ? "" : " WHERE " + strWhere;
            return JGet(strSqlValue, TenantId);
        }
        /// <summary>
        /// 获取FormField,某字段配置的值
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="FieldId">字段ID</param>
        /// <param name="PartValue">筛选值</param>
        /// <param name="TenantId">租户</param>
        /// <returns></returns>
        public object GetFormFieldRulePart(string FormId, string FieldId, string PartValue, int? TenantId, int Index)
        {
            #region MyRegion
            // sqlServer
            //            string strSqlValue = @"DECLARE @Index INT 
            //SELECT @Index =`Index` FROM AioFormFieldRulePart WHERE FormId = '" + FormId + @"' and FieldId = '" + FieldId + @"' and PartValue = '" + PartValue + @"'
            //IF(@Index IS NULL)
            //BEGIN
            //   SET @Index = 1;
            //            INSERT INTO AioFormFieldRulePart(Id, FormId, FieldId, PartValue,`Index`, TenantId)
            //   VALUES('" + Guid.NewGuid().ToString() + "', '" + FormId + @"', '" + FieldId + @"', '" + PartValue + @"', 1, '" + TenantId + @"')
            //END
            //ELSE
            //BEGIN
            //   SET @Index = @Index + 1;
            //   IF(LEN(@Index)>'" + Index + @"') SET @Index='-1'
            //   ELSE
            //            UPDATE AioFormFieldRulePart SET`Index` = @Index WHERE FormId = '" + FormId + @"' and FieldId = '" + FieldId + @"' and PartValue = '" + PartValue + @"'
            //END
            //SELECT @Index `Index`";

            #endregion

            string resultStr = string.Empty;
            AIOServiceDbContext db = this.Context;
            var query = db.FormFieldRulePart.FirstOrDefault(x => x.FormId.Equals(FormId) && x.FieldId.Equals(FieldId) && x.PartValue.Equals(PartValue));
            if (query != null)
            {
                query.Index++;
                //索引总长度判断
                if (query.Index.ToString().Length > Index)
                {
                    query.Index = -1;
                }
                db.FormFieldRulePart.Update(query);
                resultStr = query.Index.ToString();
            }
            else
            {
                resultStr = "1";
                db.FormFieldRulePart.Add(new FormFieldRulePart() { Index = 1, FormId = FormId, FieldId = FieldId, PartValue = PartValue });
            }
            db.SaveChanges();
            return resultStr;

            #region MyRegion
            // Mysql

            string strSqlValue = @" SET @Index=0; 
SELECT @Index :=`Index` FROM AioFormFieldRulePart WHERE FormId = '" + FormId + @"' and FieldId = '" + FieldId + @"' and PartValue = '" + PartValue + @"';
IF(@Index IS NULL)
BEGIN
   SET @Index = 1;
            INSERT INTO AioFormFieldRulePart(Id, FormId, FieldId, PartValue,`Index`, TenantId)
   VALUES('" + Guid.NewGuid().ToString() + "', '" + FormId + @"', '" + FieldId + @"', '" + PartValue + @"', 1, '" + TenantId + @"')
END
ELSE
BEGIN
   SET @Index = @Index + 1;
   IF(LEN(@Index)>'" + Index + @"') SET @Index='-1'
   ELSE
            UPDATE AioFormFieldRulePart SET `Index` = @Index WHERE FormId = '" + FormId + @"' and FieldId = '" + FieldId + @"' and PartValue = '" + PartValue + @"'
END
SELECT @Index `Index`";
            return ExecuteScalarSql(strSqlValue);

            #endregion

        }

        /// <summary>
        /// 判断列是否在表中已存在
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="columnName">列名</param>
        /// <returns>判断结果返回bool值</returns>
        public bool IsColumnExist(string tableName, string columnName, string connectionId = null)
        {
            var dbname = string.IsNullOrWhiteSpace(connectionId) ? Context.Database.GetDbConnection().Database : connectionId;
            string Sql = " select column_name from information_schema.columns where table_schema = '" + dbname + "' and table_name = '" + tableName + "' and column_name='" + columnName + "'";
            return JGetAllBase(Sql, connectionId).Count > 0;
            //mssql
            // string strSqlValue = string.Format("select count(1) from syscolumns where name='{0}' and id=object_id('[dbo].[{1}]')", columnName, tableName); // 0||1
            // if (int.Parse(JGetSingle(strSqlValue, TenantId).ToString()) == 0)
            //     return false;
            // return true;
        }
        /// <summary>
        /// 表字段添加
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="columnName">新增列名</param>
        /// <param name="dataLength">字段类型长度，默认100</param>
        /// <param name="TypeId">列名类型</param>
        /// <returns>执行结果返回bool值</returns>
        public bool AddColumn(string tableName, string columnName, int? dataLength, string SqlType, string TypeId, int? TenantId, string connectionId = null)
        {
            string TypeName = "";
            if (string.IsNullOrEmpty(SqlType))
            {
                switch ((TypeId ?? "").ToLower())
                {
                    case "time":
                        TypeName = "datetime";
                        break;
                    case "date":
                        TypeName = "datetime";
                        break;
                    default:
                        if (dataLength == null || dataLength == 0) // dataLength = 100;
                            TypeName = "varchar(500)";
                        else
                            TypeName = "varchar(" + dataLength + ")"; //TypeName = "varchar(500)";
                        break;
                }
            }
            else
            {
                TypeName = SqlType;
            }
            //同服务器跨库新建
            var tName = string.IsNullOrWhiteSpace(connectionId) ? tableName : string.Format("`{0}`.`{1}`", connectionId, tableName);
            string strSqlValue = string.Format("alter table {0} add column `{1}` {2}  null ", tName, columnName, TypeName);
            ExecuteSql(strSqlValue, connectionId);
            return true;
            //if (ExecuteSql(strSqlValue) > 0)
            //    return true;
            //return false;
        }

        public bool ReNameColumn(string tableName, string oldName, string newName, string connectionId = null)
        {
            // string updateSql = string.Format("EXEC  sp_rename   '{0}.{1}' , '{2}'", tableName, oldName, newName);
            string updateSql = string.Format("ALTER TABLE {0} CHANGE {1} {2} varchar(500);", tableName, oldName, newName);
            ExecuteSql(updateSql, connectionId);
            return true;
        }

        public bool DeleteColumn(string tableName, string columnName, string connectionId = null)
        {
            string deleteSql = string.Format("ALTER TABLE `{0}` DROP COLUMN {1}", tableName, columnName);
            ExecuteSql(deleteSql, connectionId);
            return true;
        }

        public bool DeleteRow(string tableName, string primaryKay, string strWhere, string connectionId = null)
        {
            //同服务器跨库新建
            var tName = string.IsNullOrWhiteSpace(connectionId) ? tableName : string.Format("`{0}`.`{1}`", connectionId, tableName);
            var deleteSql = string.Format("delete from {0} where {1} in ({2})", tName, primaryKay, strWhere);
            ExecuteSql(deleteSql, connectionId);
            return true;
        }
        public bool ModifyRow(string tableName, string MySqlParameters, string FieldName, string FieldValue, string connectionId = null)
        {
            //同服务器跨库新建
            var tName = string.IsNullOrWhiteSpace(connectionId) ? tableName : string.Format("`{0}`.`{1}`", connectionId, tableName);
            var ModifySql = string.Format("Update {0} set {1} where {2} in ({3})", tName, MySqlParameters, FieldName, FieldValue);
            ExecuteSql(ModifySql, connectionId);
            return true;
        }
        /// <summary>
        /// 更新数据库
        /// </summary>
        /// <param name="SQL">SQL语句</param>
        /// <returns></returns>
        // public bool ExecuteStrSql(string SQL, )
        // {
        //     var ModifySql = SQL;
        //     return ExecuteSql(ModifySql, TenantId) > 0;
        // }

        /// <summary>
        /// 判断存储过程或表是否存在
        /// </summary>
        /// <param name="ProcName">存储过程名称</param>
        /// <returns>判断结果返回bool值</returns>
        public bool IsProcNameExist(string ProcName, int? TenantId, string connectionId = null)
        {
            //return false;
            //ProcName = string.IsNullOrWhiteSpace(connectionId) ? ProcName : string.Format("`{0}`.`{1}`", connectionId, ProcName);
            //string strSqlValue = string.Format("select COUNT(id) from dbo.sysobjects where id = object_id(N'{0}')", ProcName);// 1||null sqlserver

            string strSqlValue = string.Format(" SELECT Count(*) FROM `information_schema`.`ROUTINES` where specific_name = '{0}' and routine_schema = '{1}' ", ProcName, connectionId);// 1||null mysqk

            object obj = JGetSingle(strSqlValue, connectionId);
            if (obj == null || obj.ToString().Trim() == "0")
                return false;
            return true;
        }
        /// <summary>
        /// 创建操作存储过程（按钮）
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public object CreateOperate(string ProcName, Dictionary<string, object> keyValuePairs, int? TenantId, string connectionId = null)
        {
            string sqlType = "mysql";
            string strSqlValue = "";
            ProcName = string.IsNullOrWhiteSpace(connectionId) ? ProcName : string.Format("`{0}`.`{1}`", connectionId, ProcName);
            switch (sqlType)
            {
                case "mysql":
                    if (keyValuePairs != null && keyValuePairs.Count > 0)
                    {
                        strSqlValue = string.Format(@" CREATE PROCEDURE " + ProcName + @"(
                                                                                       IN FormId varchar(36), -- 表单操作ID
                                                                                       IN SetPrimaryKey VARCHAR(1000), -- 操作数据ID字符串集合，以逗号分隔
                                                                                       IN OperateId INT, -- 当前操作Id
                                                                                       IN OperateName VARCHAR(50), -- 当前操作名称
                                                                                       IN UserId INT, -- 当前操作用户ID
                                                                                       IN TenantId INT,-- 当前用户所在班组ID
                                                                                       OUT Code VARCHAR(20),-- 执行结果状态码
                                                                                       OUT Msg  VARCHAR(500),-- 执行结果返回消息"

                                                                                       );
                        foreach (var de in keyValuePairs)
                        {
                            strSqlValue += ("\r\n                                                                                       IN " + de.Key) + "  varchar(500),";
                        }
                        strSqlValue = strSqlValue.Substring(0, strSqlValue.Length - 1);
                        strSqlValue += @")
                                             BEGIN
                                                            SET Code = 1;
                                                            SET Msg = '存储过程[" + ProcName + @"]已创建，请完善业务！';
                                             END";
                    }
                    else
                    {
                        strSqlValue = string.Format(@" CREATE PROCEDURE " + ProcName + @"(
                                                                                       IN FormId varchar(36), -- 表单操作ID
                                                                                       IN SetPrimaryKey VARCHAR(1000), -- 操作数据ID字符串集合，以逗号分隔
                                                                                       IN OperateId INT, -- 当前操作Id
                                                                                       IN OperateName VARCHAR(50), -- 当前操作名称
                                                                                       IN UserId INT, -- 当前操作用户ID
                                                                                       IN TenantId INT,-- 当前用户所在班组ID
                                                                                       OUT Code VARCHAR(20),-- 执行结果状态码
                                                                                       OUT Msg  VARCHAR(500)-- 执行结果返回消息
                                                                         )
                                                                         BEGIN
                                                                                    SET Code = 1;
                                                                                    SET Msg = '存储过程[" + ProcName + @"]已创建，请完善业务！';
                                                                         END
                                                                         ");
                    }


                    break;
                default: // sqlserver
                    if (keyValuePairs != null && keyValuePairs.Count > 0)
                    {
                        strSqlValue = string.Format(@" CREATE PROCEDURE " + ProcName + @"
   @FormId varchar(36), --表单操作ID
   @SetPrimaryKey VARCHAR(1000), --操作数据ID字符串集合，以逗号分隔
   @OperateId INT, --当前操作Id
   @OperateName VARCHAR(50), --当前操作名称
   @UserId INT, --当前操作用户ID
   @TenantId INT,--当前用户所在班组ID
   @Code VARCHAR(20) OUTPUT,
   @Msg  VARCHAR(500) OUTPUT,");
                        foreach (var de in keyValuePairs)
                        {
                            strSqlValue += ("@" + de.Key) + "  varchar(500),";
                        }
                        strSqlValue = strSqlValue.Substring(0, strSqlValue.Length - 1);
                        strSqlValue += @"AS
 BEGIN
            SET @Code = 1;
                SET @Msg = '存储过程[" + ProcName + @"]已创建，请完善业务！';
                SELECT @Code Code, @Msg Msg
 END";
                    }
                    else
                    {
                        strSqlValue = string.Format(@" CREATE PROCEDURE " + ProcName + @"
   @FormId varchar(36), --表单操作ID
   @SetPrimaryKey VARCHAR(1000), --操作数据ID字符串集合，以逗号分隔
   @OperateId INT, --当前操作Id
   @OperateName VARCHAR(50), --当前操作名称
   @UserId INT, --当前操作用户ID
   @TenantId INT,--当前用户所在班组ID
   @Code VARCHAR(20) OUTPUT,
   @Msg  VARCHAR(500) OUTPUT
 AS
 BEGIN
            SET @Code = 1;
            SET @Msg = '存储过程[" + ProcName + @"]已创建，请完善业务！';
            SELECT @Code Code, @Msg Msg
 END
 ");
                    }
                    break;
            }
            return ExecuteScalarSql(strSqlValue, connectionId);
        }
        /// <summary>
        /// 创建操作存储过程（按钮）
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public object CreateForms(string ProcName, string connectionId = null)
        {
            string strSqlValue = string.Format(@" CREATE PROCEDURE " + ProcName + @"
   @FormId varchar(36), --表单操作ID
   @InputStr varchar(500), --模糊查询条件
   @UserVisIds varchar(300), --用户标签ID，多个以逗号分隔
   @SetPrimaryKey VARCHAR(1000), --操作数据ID字符串集合，以逗号分隔
   @PageNumber INT,   --页面编码
   @PageSize INT,  --页面规格
   @OperateId INT, --当前操作Id
   @OperateName VARCHAR(50), --当前操作名称
   @UserId INT, --当前操作用户ID
   @TenantId INT, --当前用户所在班组ID
   @Count INT OUTPUT  --分页时，返回总数
   AS
   BEGIN
            SELECT '存储过程[" + ProcName + @"]已创建，请完善查询！' Msg
   END
 ");
            return ExecuteScalarSql(strSqlValue, connectionId);
        }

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
        public JObject Operate(string ProcName, string FormId, string SetPrimaryKey, string OperateId, string OperateName, long UserId, int TenantId, Dictionary<string, object> keyValuePairs, string connectionId = null)
        {

            ProcName = string.IsNullOrWhiteSpace(connectionId) ? ProcName : string.Format("`{0}`.`{1}`", connectionId, ProcName);
            List<MySqlParameter> listPara = new List<MySqlParameter>();
            listPara.Add(new MySqlParameter("@FormId", FormId));
            listPara.Add(new MySqlParameter("@SetPrimaryKey", SetPrimaryKey));
            listPara.Add(new MySqlParameter("@OperateId", OperateId));
            listPara.Add(new MySqlParameter("@OperateName", OperateName));
            listPara.Add(new MySqlParameter("@UserId", UserId));
            listPara.Add(new MySqlParameter("@TenantId", TenantId));
            listPara.Add(new MySqlParameter("@Code", MySqlDbType.VarChar, 20));
            listPara.Add(new MySqlParameter("@Msg", MySqlDbType.VarChar, 500));

            var formOperate = _formOperateRepository.Get(int.Parse(OperateId));
            if (!string.IsNullOrEmpty(formOperate.ParsFormId))
            {
                var formFields = _formFieldRepository.GetAllList(x => formOperate.ParsFieldIds.Contains(x.Id));
                if (keyValuePairs != null && keyValuePairs.Count > 0)
                {
                    if (keyValuePairs.Count == formFields.Count)// 判断传递过来的参数是否等于配置存储过程时候的参数
                    {
                        foreach (var de in keyValuePairs)
                        {
                            listPara.Add(new MySqlParameter(("@" + de.Key), (de.Value ?? "").ToString()));
                        }
                    }
                    else
                    {
                        foreach (var Fields in formFields)
                        {
                            string _key = "_" + Fields.DataIndex;
                            //listPara.Add(new MySqlParameter(("@" + de.Key), (de.Value ?? "").ToString()));
                            if (keyValuePairs.Where(x => x.Key == "_" + Fields.DataIndex).ToList().Count == 0)// 添加缺少的默认参数值
                            {
                                listPara.Add(new MySqlParameter("@" + _key, ""));
                            }
                            else
                            {
                                listPara.Add(new MySqlParameter("@" + _key, (keyValuePairs[_key] ?? "").ToString()));
                            }

                        }

                    }
                }
            }
            MySqlParameter[] pars = listPara.ToArray();
            pars[6].Direction = System.Data.ParameterDirection.Output;
            pars[6].Value = "";
            pars[7].Direction = System.Data.ParameterDirection.Output;
            pars[7].Value = "";
            List<JObject> list = new List<JObject>();
            JObject obj = new JObject();
            try
            {
                JGetAll(ProcName, System.Data.CommandType.StoredProcedure, pars, TenantId);
                obj.Add("Code", (pars[6].Value ?? "").ToString().Trim());
                obj.Add("Msg", (pars[7].Value ?? "").ToString().Trim());
            }
            catch (Exception ex)
            {
                obj.Add("Code", "-1");
                obj.Add("Msg", ex.Message);//请检查，是否参数不一致，追加的参数以@_参数名命名
            }
            list.Add(obj);
            if (list != null && list.Count > 0)
            {
                return list[0];
            }
            else return null;
        }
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
        /// <param name="DataSum">数据总数</param>
        /// <returns></returns>
        public List<JObject> FormProcSelect(string ProcName, string FormId, string SetPrimaryKey, string UserVisIds, string InputStr, int PageNumber, int PageSize, int OperateId, string OperateName, long UserId, int? TenantId, out int DataSum)
        {
            DataSum = 0;
            MySqlParameter[] pars = new MySqlParameter[] {
                new MySqlParameter("@SetPrimaryKey",SetPrimaryKey),
                new MySqlParameter("@UserVisIds",UserVisIds),
                new MySqlParameter("@InputStr",InputStr),
                new MySqlParameter("@PageNumber",PageNumber),
                new MySqlParameter("@PageSize",PageSize),
                new MySqlParameter("@OperateId",OperateId),
                new MySqlParameter("@OperateName",OperateName),
                new MySqlParameter("@UserId",UserId),
                new MySqlParameter("@TenantId",TenantId),
                new MySqlParameter("@FormId",FormId),
                new MySqlParameter("@Count",System.Data.SqlDbType.Int),
            };
            pars[10].Direction = System.Data.ParameterDirection.Output;
            pars[10].Value = 0;
            JObject OutPut;
            List<JObject> list = JGetAll(ProcName, System.Data.CommandType.StoredProcedure, pars, TenantId, out OutPut);
            if (OutPut != null && OutPut.Count > 0) int.TryParse((OutPut.Property("@Count").Value ?? "").ToString(), out DataSum);
            if (list != null)
            {
                return list;
            }
            else return null;
        }
        /// <summary>
        /// 公共存储过程
        /// </summary>
        /// <param name="ProdName">存储过程名</param>
        /// <param name="paras">参数</param>
        /// <returns></returns>
        public JObject StoredProcedure(string ProdName, Dictionary<string, object> Para, int? TenantId)
        {
            MySqlParameter[] parameter = null;

            if (Para != null)
            {
                parameter = new MySqlParameter[Para.Count];
                MySqlParameter sql = null; int i = 0;
                foreach (var item in Para)
                {
                    sql = new MySqlParameter();
                    sql.ParameterName = item.Key;
                    sql.Value = item.Value == null || item.Value == "null" ? DBNull.Value : item.Value;
                    sql.IsNullable = true;
                    parameter[i] = sql;
                    parameter[i].ParameterName = item.Key;
                    //parameter[i].Value = item.Value;
                    //  parameter.SetValue(sql);
                    i++;
                }
            }
            List<JObject> list = JGetAll(ProdName, System.Data.CommandType.StoredProcedure, parameter, TenantId);
            if (list != null && list.Count > 0)
            {
                return list[0];
            }
            else return null;
        }
        //
        /// <summary>
        /// 查询表单编辑权限
        /// </summary>
        /// <param name="tableName">表单名</param>
        /// <param name="UserId">操作用户</param>
        /// <param name="UserTeams">用户所在用户权限组</param>
        public bool FormAuthorityMethod(long UserId, string FormID, List<int> roleIds)
        {
            AIOServiceDbContext db = this.Context;

            var q = from a in db.FormUserRole
                    where (a.UserId == UserId || roleIds.Contains(a.RoleId.Value) && a.Type == 1)
                    select a;
            if (q.FirstOrDefault() == null)
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// 检查表单是否被关联
        /// </summary>
        /// <param name="FormId">表单Id</param>
        /// <returns>true：被关联  false：未被关联</returns>
        public bool FormRelaTable(string FormId)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
                var qry = (from a in db.FormField.Where(i => !string.IsNullOrEmpty(i.RelaFormId) && i.RelaFormId == FormId)
                           join
    b in db.Form on a.FormId equals b.Id
                           where !b.IsDeleted && b.Id != FormId
                           select new
                           {
                               b.Id,
                               b.CategoryId,
                               b.IsDeleted,
                               b.ManagementGroup,
                               b.ManagementUsers,
                               b.Memo,
                               b.Name,
                               b.OrderNo,
                               b.PrimaryKey,
                               b.TableName,
                               b.TypeId,
                               b.VisibleGroup,
                               b.VisibleUsers
                           }).FirstOrDefault();    //取第一个

                if (qry != null && !string.IsNullOrEmpty(qry.Id)) return true;
                else return false;
            }
            catch (Exception ex)
            {
                return true;
            }
        }
        /// <summary>
        /// 获取表单所关联的表单，手动映射优先级高于自动关联
        /// </summary>
        /// <param name="FormId"></param>
        /// <returns></returns>
        public List<FormRelaTableDto> QryFormRelaTable(string FormId, int? TenantId, long? UserId, List<int> rolds)
        {
            List<FormRelaTableDto> list = new List<FormRelaTableDto>();
            List<string> l = new List<string>();
            try
            {
                AIOServiceDbContext db = this.Context;
                List<string> realTableType = new List<string>() { "F0", "F1" };
                //查找关联关系（通过FormForeignKeys配置的关系）
                /*
                 * 此方式，以A表和B表为案例，在数据库中配置这两种表的关系，那么在平台点击A表的某行，展示B表时，前台将A表的主键，主键对应的value,A表的FormId，
                 * 关联类型，和B表的FormId传入后台，后台根据关联类型判断，根据A表的FormID和B表的FormId查找关系，找出两表之间关联的字段，并根据A表的主键和主键Value
                 * 查找数据，将数据和查找出的关系做B表展现数据的条件。（注意一定传A表的主键值和主键的字段名（防止主键的字段名不在FormFields的表中，固传主键字段名））
                 * 这种方式如果A表联合主键和没有主键，此方式存在有问题。
                 */
                var FormForeignKey = (from a in db.FormForeignKey
                                      join b in db.Form on a.ForeignFormId equals b.Id
                                      join ur in db.FormUserRole on b.Id equals ur.FormId
                                      where a.FormId == FormId && b.IsDeleted == false && realTableType.Contains(b.TypeId)
                                      && (ur.UserId == UserId || rolds.Contains(ur.RoleId.Value))
                                      select new
                                      {
                                          a.ForeignKey,
                                          b.Id,
                                          b.Name,
                                          RelaTableId = a.FieldId,
                                          a.OrderNo,
                                          b.VisibleGroup,
                                          b.VisibleUsers,
                                          b.ManagementGroup,
                                          b.ManagementUsers,

                                      }).Distinct().ToList();


                FormForeignKey.ForEach(i =>
                {
                    if (list.Where(item => item.FormId == i.Id).ToList().Count > 0)  //防止被同一个表关联多次
                    {
                        list.Where(item => item.FormId == i.Id).ToList()[0].RelaFormFieldId.Add(i.RelaTableId);
                    }
                    else
                    {
                        l.Add(i.Id);
                        list.Add(new FormRelaTableDto()
                        {
                            ForeignKey = i.ForeignKey,
                            FormId = i.Id,
                            FormName = i.Name,
                            OrderNo = i.OrderNo,
                            Type = 2,
                            RelaFormFieldId = new List<string>() { i.RelaTableId }
                        });
                    }
                });
                if (list.Count > 0)
                {
                    return list;
                }
                //通过正常添加字段方式关联，如果二者都存在，按配置(FormForeignKeys配置的关系)为准
                /*
                 * 正常方式
                 */
                var qry = (from a in db.Form.Where(i => !l.Contains(i.Id))
                           join b in db.FormField on a.Id equals b.FormId
                           join ur in db.FormUserRole on a.Id equals ur.FormId
                           where b.RelaFormId == FormId && a.IsDeleted == false && b.IsDeleted == false && b.RelaType == "1" && realTableType.Contains(a.TypeId)
                           && (ur.UserId == UserId || rolds.Contains(ur.RoleId.Value))
                           select new
                           {
                               a.Id,
                               a.Name,
                               RelaFormFieldId = b.Id,
                               FieldOrderNo = b.OrderNo,
                               a.OrderNo,
                               a.VisibleGroup,
                               a.VisibleUsers,
                               a.ManagementGroup,
                               a.ManagementUsers
                           }).Distinct().ToList().OrderBy(i => i.FieldOrderNo).ToList();

                qry.ForEach(i =>
                {
                    var dto = list.FirstOrDefault(item => item.FormId == i.Id);
                    if (dto != null)  //防止被同一个表关联多次
                    {
                        dto.RelaFormFieldId.Add(i.RelaFormFieldId);
                    }
                    else
                    {
                        list.Add(new FormRelaTableDto()
                        {
                            FormId = i.Id,
                            FormName = i.Name,
                            OrderNo = i.OrderNo,
                            Type = 1,
                            RelaFormFieldId = new List<string>() { i.RelaFormFieldId }
                        });
                    }
                });

            }
            catch (Exception ex)
            {
                return new List<FormRelaTableDto>();
            }

            return list.OrderBy(i => i.OrderNo).ToList();
        }


        /// <summary>
        ///  获取表单在用总数
        /// </summary>
        /// <returns></returns>
        public int FormsTotal(int? TenantId)
        {
            try
            {
                string sql = "SELECT COUNT(id) total FROM Form WHERE IsDeleted=0";
                object obj = ExecuteScalarSql(sql);
                int total = 0;
                if (int.TryParse((obj ?? "").ToString(), out total)) return total;
                else return -1;
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// 获取租户在用总数
        /// </summary>
        /// <returns></returns>
        public int TenantsTotal(int? TenantId)
        {
            try
            {
                string sql = "SELECT COUNT(id) total FROM AbpTenants WHERE IsDeleted=0";
                object obj = ExecuteScalarSql(sql);
                int total = 0;
                if (int.TryParse((obj ?? "").ToString(), out total)) return total;
                else return -1;
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// 检测数据库是否连接成功
        /// </summary>
        /// <returns></returns>
        public bool CheckDataBaseConnString(string ConnStr)
        {
            return CheckDataBaseConn(ConnStr);
        }
        /// <summary>
        /// 注册租户，创建新库时，需创建固定函数
        /// </summary>
        /// <param name="ConnStr">数据库链接</param>
        /// <returns></returns>
        public bool CreateFunction(string ConnStr)
        {
            try
            {
                string sql = @"
IF NOT EXISTS(SELECT *
                FROM    dbo.sysobjects
                WHERE   id = OBJECT_ID(N'[dbo].[Func_SplitStrToTable]')
                        AND xtype IN(N'FN', N'IF', N'TF'))
    BEGIN
        DECLARE @SQL varchar(500);
                SET @SQL = ' CREATE FUNCTION [dbo].[Func_SplitStrToTable]
                    (
                      @str VARCHAR(8000), --需要分隔的字符串
        
                      @separator VARCHAR(10)--分隔符
                    )
    RETURNS @tableName TABLE(SqlValue VARCHAR(100))
        AS--该函数用于把一个用逗号分隔的多个数据字符串变成一个表的一列，例如字符串''1,2,3,4,5'' 将转换成一个表

           BEGIN


                SET @str = @str + @separator;

            DECLARE @insertStr VARCHAR(100); --截取后的第一个字符串


                DECLARE @newstr VARCHAR(8000); --截取第一个字符串后剩余的字符串


                SET @insertStr = LEFT(@str, CHARINDEX(@separator, @str) - 1);

            SET @newstr = STUFF(@str, 1, CHARINDEX(@separator, @str), '''');

            INSERT @tableName
                VALUES(@insertStr);

            WHILE(LEN(@newstr) > 0)
                    BEGIN

                        SET @insertStr = LEFT(@newstr,
                                              CHARINDEX(@separator, @newstr)
                                              - 1);

            INSERT @tableName
                        VALUES(@insertStr);

            SET @newstr = STUFF(@newstr, 1,
                                CHARINDEX(@separator, @newstr), '''');

            END;

            RETURN;

            END; ';
        EXEC(@SQL);
            END;

            ";
                ExecuteScalarSqlByConnStr(sql, ConnStr);
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 根据Id查询表单，不根据状态筛选
        /// </summary>
        /// <param name="Id">FormId</param>
        /// <returns></returns>
        public Form GetFormIgnoreFilter(string Id)
        {
            try
            {
                if (formCache.ContainsKey(Id)) return formCache[Id];
                AIOServiceDbContext db = this.Context;
                return db.Form.IgnoreQueryFilters().Where(i => i.Id == Id && (i.IsDeleted == true || i.IsDeleted == false)).FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 根据Id查询表单，不根据状态筛选
        /// </summary>
        /// <param name="Id">FormId</param>
        /// <returns></returns>
        public Form GetFormAndFieldsIgnoreFilter(string Id)
        {

            AIOServiceDbContext db = this.Context;
            Form form;
            if (formCache.ContainsKey(Id)) form = formCache[Id];
            else form = db.Form.IgnoreQueryFilters().Where(i => i.Id == Id && (i.IsDeleted == true || i.IsDeleted == false)).FirstOrDefault();
            if (form != null)
                form.FormFields = db.FormField.IgnoreQueryFilters().Where(i => i.FormId == Id && i.IsDeleted == false).ToList();
            return form;
        }

        public FormField GetFieldIgnoreFilter(string Id)
        {
            try
            {
                if (fieldCache.ContainsKey(Id)) return fieldCache[Id];
                AIOServiceDbContext db = this.Context;
                return db.FormField.IgnoreQueryFilters().FirstOrDefault(i => i.Id == Id);
            }
            catch
            {
                return null;
            }
        }
        public List<FormField> GetFieldsByFormIdIgnoreFilter(string formId)
        {
            try
            {
                return this.Context.FormField.IgnoreQueryFilters().Where(i => i.FormId == formId && i.IsDeleted == false).ToList();
            }
            catch
            {
                return null;
            }
        }
        public List<FormField> GetFieldsIgnoreFilter(List<string> fieldIds)
        {
            return this.Context.FormField.IgnoreQueryFilters().Where(i => fieldIds.Contains(i.Id)).ToList();
        }

        public int CopyForm(string oldTable, string newTable, string type)
        {
            switch (type)
            {
                case "new":
                    var sqln = string.Format("CREATE TABLE {1} LIKE {0} ;", oldTable, newTable);
                    return Context.Database.ExecuteSqlCommand(sqln);
                    break;
                case "copy":
                    var sqlc = string.Format("CREATE TABLE {1} SELECT * FROM {0} ;", oldTable, newTable);
                    return Context.Database.ExecuteSqlCommand(sqlc);
                    break;
                default:
                    return 0;
            }
        }
    }
}
