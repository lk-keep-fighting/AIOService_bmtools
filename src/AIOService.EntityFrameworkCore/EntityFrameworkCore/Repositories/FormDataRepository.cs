using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore;
using AIOService.Entities;
using AIOService.IRepositories;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Data.SqlClient;
using System.Data.Common;
using System.Data;
using AIOService.Dto;
using AIOService.Authorization.Users;
using System.Collections;
using Abp.Authorization.Users;
using MySql.Data.MySqlClient;
using AIOService.Dto.SqlDto;

namespace AIOService.EntityFrameworkCore.Repositories
{
    public class FormDataRepository : AbpZeroTemplateRepositoryBase<Form, string>, IRepositories.IFormDataRepository
    {
        public FormDataRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public int ExecuteSql(string sql, int? TenantId)
        {
            int rowEffect = 0;
            using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString((TenantId == null ? null : TenantId.ToString()))))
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
            //return this.Context.Database.ExecuteSqlCommand(sql);
        }
        /// <summary>
        /// SqlBulkCopy批量添加数据
        /// sql中有四种插入方式：1、逐条插入 (效率慢) 2、拼接SQL(插入有限制，一次最多1000条，分段插入，比1快) 3、使用TVPs(表值参数)插入数据(比2快)  4、使用SqlBulk(比3快) 
        /// </summary>
        /// <param name="dt">数据表</param>
        /// <param name="TableName">表名</param>
        /// <param name="list">表列属性集合</param>
        /// <param name="Msg">返回的异常消息</param>
        /// <returns></returns>
        public bool ExecuteSqlBulkCopyTran(DataTable dt, string TableName, List<JObject> list, int? TenantId, out string Msg)
        {
            //-------sqlserver---
            //    Msg = ""; string ColumnName = ""; JToken jc; ArrayList removeColumns = new ArrayList();
            //    using (MySqlConnection conn = new MySqlConnection(AIOServiceConsts.GetConnString(TenantId == null ? null : TenantId.ToString())))
            //    {
            //        conn.Open();
            //        using (MySqlTransaction tran = conn.BeginTransaction())  //开启事物
            //        {
            //            using (SqlBulkCopy sqlBulk = new SqlBulkCopy(conn, SqlBulkCopyOptions.CheckConstraints, tran))
            //            {
            //                sqlBulk.DestinationTableName = "[" + TableName + "]";   //代表要插入数据的表名
            //                //var list = TableSysColumns(TableName, "");   //根据表名，获取表中的所有列和列类型，判断是否存在自增长列
            //                foreach (DataColumn dc in dt.Columns)
            //                {
            //                    var obj = list.Where(i => i.Property("name").Value.ToString().ToLower() == dc.ColumnName.ToLower());
            //                    if (obj != null)
            //                    {
            //                        System.Collections.IEnumerator enumerator = obj.GetEnumerator();
            //                        if (enumerator.MoveNext())
            //                        {
            //                            jc = (JToken)enumerator.Current;
            //                            if (jc is JObject)
            //                            {
            //                                JProperty curNode = (JProperty)jc.First;
            //                                while (curNode != null)
            //                                {
            //                                    if (curNode.Name != "name" && curNode.Name != "colstat") { curNode = (JProperty)curNode.Next; continue; }
            //                                    if (curNode != null && curNode.Name == "name")
            //                                        ColumnName = curNode.Value.ToString();
            //                                    else if (curNode != null && curNode.Name == "colstat")
            //                                    {
            //                                        //说明自增长列
            //                                        if (curNode.Value.ToString() == "1" || curNode.Value.ToString() == "4")
            //                                        {
            //                                            ColumnName = "";
            //                                            removeColumns.Add(dc.ColumnName);
            //                                            //dt.Columns.Remove(dc.ColumnName);
            //                                            break;
            //                                        }
            //                                    }
            //                                    curNode = (JProperty)curNode.Next;
            //                                }
            //                            }
            //                        }
            //                    }
            //                    if (!string.IsNullOrEmpty(ColumnName))
            //                        sqlBulk.ColumnMappings.Add("[" + ColumnName + "]", "[" + ColumnName + "]");  //将table中的列与数据库表这的列一一对应，大小写敏感
            //                    //else dt.Columns.Remove(dc.ColumnName);   //列不存在表中，删除
            //                }
            //                foreach (string column in removeColumns) dt.Columns.Remove(column);
            //                try
            //                {
            //                    sqlBulk.WriteToServer(dt);   //插入很快，3667条数据用毫秒计算。
            //                    tran.Commit();
            //                    sqlBulk.Close();
            //                    conn.Close();
            //                    conn.Dispose();
            //                    GC.Collect();
            //                    return true;
            //                }
            //                catch (Exception ex)
            //                {
            //                    tran.Rollback();
            //                    Msg = ex.Message;
            //                    sqlBulk.Close();
            //                    conn.Close();
            //                    conn.Dispose();
            //                    GC.Collect();
            //                    return false;
            //                }
            //            }
            //        }
            //    }
            Msg = "未实现方法";
            return false;
        }

        //List<FormData> IFormDataRepository.FromSql(string sql)
        //{
        //    return Context.FormDatas.FromSql(sql).ToList();
        //}
        List<JObject> IFormDataRepository.GetDatasFromSql(string sql, int? TenantId)
        {
            return JGetAll(sql, TenantId);
        }
        /// <summary>
        /// 执行多条SQL语句，实现数据库事务。
        /// </summary>
        /// <param name="SQLStringList">多条SQL语句</param>		
        // public int ExecuteSql(List<String> SQLStringList, int? TenantId)
        // {
        //     return ExecuteSqlTran(SQLStringList, TenantId);
        // }
        /// <summary>
        /// 判断是否有数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="PrimaryKey">字段名</param>
        /// <param name="Id">字段值</param>
        /// <param name="UserId">添加用户ID</param>
        /// <param name="UserId">添加用户ID</param>
        /// <returns></returns>
        public List<JObject> GetPermissionData(string TableName, string PrimaryKey, string Id, string UserId, int? TenantId)
        {
            string SQL = " SELECT * FROM  " + TableName + "  WHERE  " + PrimaryKey + "  IN (" + Id + ") AND CreatorUserId='" + UserId + "' ";
            return JGetAll(SQL, TenantId);
        }
        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="DisColumns">显示的列名</param>
        /// <param name="strWhere">条件</param>
        /// <returns></returns>
        public List<JObject> GetPermissionData(string TableName, string DisColumns, string strWhere, int? TenantId)
        {
            string SQL = " SELECT  " + ((DisColumns ?? "") == "" ? "*" : DisColumns) + " FROM  " + TableName + "  WHERE  " + strWhere;
            return JGetAll(SQL, TenantId);
        }
        /// <summary>
        /// 判断是否有数据
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="strWhere">条件</param>
        /// <returns></returns>
        public List<JObject> GetPermissionData(string TableName, string strWhere, int? TenantId)
        {
            string SQL = " SELECT * FROM  " + TableName + "  ";
            if (!string.IsNullOrEmpty(strWhere)) SQL += "  WHERE  " + strWhere;
            return JGetAll(SQL, TenantId);
        }
        /// <summary>
        /// 判断字段类型
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="FieldName"> 字段名</param>
        /// <returns></returns>
        public JObject Table_FieldNameByType(string TableName, string FieldName, int? TenantId)
        {
            string SQL = " SELECT COLUMN_NAME,DATA_TYPE,IS_NULLABLE,CHARACTER_MAXIMUM_LENGTH from information_schema.columns where TABLE_NAME='" + TableName + "' AND COLUMN_NAME='" + FieldName + "' ";
            return JGet(SQL, TenantId);
        }
        /// <summary>
        /// 判断字段是否自增长
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="FieldName"> 字段名</param>
        /// <returns></returns>
        public SqlColumnDto syscolumns(string TableName, string FieldName, int? TenantId, string connectionId)
        {
            //colstat=1||4  不用增加值
            //string SQL = @"  select b.name AS columType,a.colstat,a.name,a.prec from syscolumns a
            //    JOIN sysTypes b ON a.xtype = b.xusertype where a.id = object_id('" + TableName + "')  AND a.name='" + FieldName + "'  ";
            string SQL = @" SELECT  DATA_TYPE,EXTRA  FROM information_schema.columns WHERE TABLE_SCHEMA ='" + connectionId + @"'
                            AND table_name = '" + TableName + "' AND column_name = '" + FieldName + "'";
            Dictionary<string, string> obj = GetOneRow(SQL, connectionId);
            SqlColumnDto sqlColumnDto = new SqlColumnDto();
            foreach (var item in obj)
            {
                if (item.Key.ToLower() == "DATA_TYPE".ToLower())
                {
                    if (item.Value.ToLower().Contains("char"))
                    {
                        sqlColumnDto.SqlType = SqlColumnDtoSqlType.sqlString;
                    }
                    if (item.Value.ToLower().Contains("bool"))
                    {
                        sqlColumnDto.SqlType = SqlColumnDtoSqlType.sqlBool;
                    }
                    if (item.Value.ToLower().Contains("date"))
                    {
                        sqlColumnDto.SqlType = SqlColumnDtoSqlType.sqlDate;
                    }
                    if (item.Value.ToLower().Contains("int"))
                    {
                        sqlColumnDto.SqlType = SqlColumnDtoSqlType.sqlInt;
                    }
                }
                if (item.Key.ToLower() == "EXTRA".ToLower())
                {
                    if (item.Value.ToLower().Equals("auto_increment"))
                    {
                        sqlColumnDto.IsAid = true;
                    }
                    else
                    {
                        sqlColumnDto.IsAid = !true;
                    }
                }
                sqlColumnDto.Name = FieldName;
            }
            return sqlColumnDto;
        }
        /// <summary>
        /// 获取所有列名
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="FieldName"> 字段名</param>
        /// <returns></returns>
        public List<JObject> TableSysColumns(string TableName, string FieldName, int? TenantId)
        {
            // sqlserver
            // string SQL = @"  select b.name AS columType,a.colstat,a.name,a.prec from syscolumns a
            //     JOIN sysTypes b ON a.xtype = b.xusertype where a.id = object_id('" + TableName + "')   ";
            // if (!string.IsNullOrEmpty(FieldName)) SQL += "  AND a.name='" + FieldName + "'  ";
            // return JGetAll(SQL, TenantId);

            string mysql = string.Format("select DATA_TYPE AS columType,0 as colstat,COLUMN_NAME as name,CHARACTER_MAXIMUM_LENGTH as prec from information_schema.COLUMNS where table_name = '{0}';", TableName);
            // string SQL = @"  select b.name AS columType,a.colstat,a.name,a.prec from syscolumns a
            //     JOIN sysTypes b ON a.xtype = b.xusertype where a.id = object_id('" + TableName + "')   ";
            if (!string.IsNullOrEmpty(FieldName)) mysql += "  AND COLUMN_NAME='" + FieldName + "'  ";
            return JGetAll(mysql, TenantId);

        }
        /// <summary>
        /// 查询表中字段
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="FieldNames">字段名，支持多个，传"字段1","字段2"格式</param>
        /// <returns></returns>
        public List<JObject> syscolumnsField(string tableName, string FieldNames, int? TenantId, string connectionId = "")
        {
            if (string.IsNullOrEmpty(connectionId))
            {
                connectionId = Context.Database.GetDbConnection().Database;
            }
            string SQL = " select column_name as name from information_schema.columns where table_schema = '" + connectionId + "' and table_name = '" + tableName + "'";
            if (!string.IsNullOrEmpty(FieldNames))
            {
                SQL += " and column_name in (" + FieldNames + ") ";
            }
            return JGetAll(SQL, TenantId);
        }
        /// <summary>
        /// 根据用户组获取已分配或未分配的用户
        /// </summary>
        /// <param name="TeamId">用户组</param>
        /// <param name="TenantId">租户</param>
        /// <returns></returns>
        public List<UsersAllotRoleInputDto> GetTeamUsersList(int TeamId, int? TenantId)
        {
            List<UsersAllotRoleInputDto> list = new List<UsersAllotRoleInputDto>();
            try
            {
                AIOServiceDbContext db = this.Context;
                var q = from a in db.Users
                        join b in db.UserRoles.Where(i => i.RoleId == TeamId) on a.Id equals b.UserId into c
                        from g in c.DefaultIfEmpty()
                        where a.TenantId == TenantId && a.IsDeleted == false
                        select new
                        {
                            UserId = a.Id,
                            a.Surname,
                            a.EmailAddress,
                            IsTrue = g == null ? false : true
                        };
                q.Distinct().ToList().ForEach(i =>
                {
                    list.Add(new UsersAllotRoleInputDto()
                    {
                        UserId = i.UserId,
                        UserName = i.Surname,
                        EmailAddress = i.EmailAddress,
                        IsTeam = i.IsTrue
                    });
                });
            }
            catch
            {
            }
            return list;
        }
        /// <summary>
        /// 批量解除用户和用户组关系
        /// </summary>
        /// <param name="TeamId">用户组Id</param>
        /// <param name="userIds">用户Id</param>
        /// <param name="TenantId">租户</param>
        /// <returns></returns>
        public bool TeamUnbindUsers(int TeamId, List<long> userIds, int? TenantId)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
                db.UserRoles.RemoveRange(db.UserRoles.Where(i => i.RoleId == TeamId && userIds.Contains(i.UserId) && i.TenantId == TenantId));
                if (db.SaveChanges() > 0)
                {
                    // db.Database.CommitTransaction();
                    return true;
                }
                else
                { //db.Database.CommitTransaction();
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 批量绑定用户与用户组关系
        /// </summary>
        /// <param name="list">用户组，用户关系实体</param>
        /// <returns></returns>
        public bool TeamBatchBindingUsers(List<UserRole> list)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
                db.UserRoles.AddRange(list);
                if (db.SaveChanges() > 0)
                {
                    // db.Database.CommitTransaction();
                    return true;
                }
                else
                { //db.Database.CommitTransaction();
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 加载用户
        /// </summary>
        /// <param name="InputStr"></param>
        /// <returns></returns>
        public List<UserListDto> GetUserALL(int? TenantId, string InputStr)
        {
            List<UserListDto> l = new List<UserListDto>();
            try
            {

                AIOServiceDbContext db = this.Context;
                if (!string.IsNullOrEmpty(InputStr))
                {
                    var q = from a in db.Users
                            where a.IsDeleted == false && a.TenantId == TenantId && (a.Name.Contains(InputStr) || a.UserName.Contains(InputStr))
                            orderby a.Name
                            orderby a.IsActive descending
                            select a;
                    q.ToList().ForEach(i =>
                    {
                        l.Add(
                            new UserListDto()
                            {
                                Id = i.Id,
                                UserName = i.UserName,
                                Name = i.Name,
                                Surname = i.Surname,
                                ActiveName = i.IsActive == false ? "否" : "是",
                                IsActive = i.IsActive
                            }
                            );
                    });
                }
                else
                {
                    var q = from a in db.Users
                            where a.IsDeleted == false && a.TenantId == TenantId
                            orderby a.Name
                            orderby a.IsActive descending
                            select a;
                    q.ToList().ForEach(i =>
                    {
                        l.Add(
                            new UserListDto()
                            {
                                Id = i.Id,
                                UserName = i.UserName,
                                Name = i.Name,
                                Surname = i.Surname,
                                ActiveName = i.IsActive == false ? "否" : "是",
                                IsActive = i.IsActive
                            }
                            );
                    });
                }
                return l;
            }
            catch
            {
                return l;
            }
        }
        /// <summary>
        /// 用户禁用
        /// </summary>
        /// <param name="UserId">用户ID</param>
        /// <returns></returns>
        public bool ModifyUserIsActive(User user)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
                db.Users.Update(user);
                if (db.SaveChanges() > 0) return true;
                else return false;
            }
            catch (Exception ex)
            {
                return false;
            }
            return false;
        }
        /// <summary>
        /// 查询表单关联字段
        /// </summary>
        /// <param name="l"></param>
        /// <param name="formId"></param>
        /// <returns></returns>
        public FormDto GetFormRela(List<string> l, string formId)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
                FormDto forms = new FormDto();
                var query = from a in db.Form
                            join b in db.FormField on a.Id equals b.FormId
                            where a.Id == formId && l.Contains(b.Id) && !a.IsDeleted && !b.IsDeleted
                            select new
                            {
                                a.TableName,
                                a.PrimaryKey,
                                b.Id,
                                b.DataIndex,
                                b.IsReadOnly,
                                b.RelaNameFieldIds,
                                b.RelaFieldId,
                                b.FormId,
                                b.Height,
                                b.RelaFormId,
                                b.Name,
                                b.RelaType
                            };
                if (forms.Fields == null) forms.Fields = new List<FormFieldDto>();
                query.ToList().ForEach(i =>
                {
                    forms.TableName = i.TableName;
                    forms.PrimaryKey = i.PrimaryKey;
                    forms.Fields.Add(new FormFieldDto()
                    {
                        Id = i.Id,
                        DataIndex = i.DataIndex,
                        IsReadOnly = i.IsReadOnly ?? false,
                        RelaNameFieldIds = i.RelaNameFieldIds,
                        RelaFieldId = i.RelaFieldId,
                        FormId = i.FormId,
                        Height = i.Height,
                        RelaFormId = i.RelaFormId,
                        Name = i.Name,
                        RelaType = i.RelaType
                    });
                });
                return forms;
            }
            catch
            {
                return null;
            }
        }
        /// <summary>
        /// 查询表单关联字段
        /// </summary>
        /// <param name="l"></param>
        /// <param name="formId"></param>
        /// <returns></returns>
        public List<JObject> GetFormRelaSql(FormRelaEditDto input, int? TenantId)
        {
            try
            {
                string sql = @"SELECT b.TableName,b.PrimaryKey,a.Id,a.Name,a.DataType,a.DataIndex,
a.RelaTable,a.RelaFieldId,a.NameSql,(SELECT TOP 1 RelaTable FROM dbo.FormField WHERE Id= '" + input.RelaFieldId + "' AND FormId = '" + input.FormId + @"') as FormRelaTable  FROM dbo.FormField a INNER JOIN
dbo.Form b ON a.FormId = b.Id
 WHERE b.Id ='" + input.FormId + "' AND a.RelaFieldId = '" + input.RelaFieldId + "' AND a.IsDeleted = '0'";
                return JGetAll(sql, TenantId);
            }
            catch
            {
                return null;
            }
        }
        /// <summary>
        /// 表单编辑获取关联信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public JObject QryRelaField(FormRelaEditDto input, int? TenantId)
        {
            string SQL = "";
            string LeftSql = "";
            string ColumnsName = "";
            JObject jobject = new JObject();
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            List<JObject> formField = GetFormRelaSql(input, TenantId);
            if (formField != null && formField.Count() > 0)
            {
                var RelaTable = formField.First().Property("formrelatable").Value.ToString();
                List<string> l = new List<string>();
                foreach (var ff in formField)
                {
                    foreach (var str in ff.Property("namesql").Value.ToString().Split(','))
                        if (!string.IsNullOrEmpty(str)) l.Add(str);
                }
                FormDto forms = GetFormRela(l, RelaTable);
                for (var i = 0; i < forms.Fields.Count; i++)
                {
                    if (!string.IsNullOrEmpty(SQL)) SQL += ",";
                    if (forms.Fields[i].RelaType == "2")  //关联字段显示
                    {
                        if (string.IsNullOrEmpty(forms.Fields[i].RelaNameFieldIds) || string.IsNullOrEmpty(forms.Fields[i].RelaFieldId)) continue;
                        List<JObject> ll = JGetAll(@" SELECT b.TableName,b.PrimaryKey,a.Id,a.Name,a.DataType,a.DataIndex,
                         a.RelaTable, a.RelaFieldId, a.NameSql,(SELECT TOP 1 DataIndex FROM dbo.FormField WHERE Id='" + forms.Fields[i].RelaFieldId + "' AND FormId='" + RelaTable + @"') RelaDataIndex  FROM dbo.FormField a INNER JOIN
                        dbo.Form b ON a.FormId = b.Id
                         WHERE b.Id IN ( SELECT top 1 RelaTable FROM dbo.FormField WHERE Id='" + forms.Fields[i].RelaFieldId + "' AND FormId='" + RelaTable + "')  AND a.Id IN(" + "'" + forms.Fields[i].RelaNameFieldIds.Replace(",", "','") + "'" + ") AND a.IsDeleted = '0'", TenantId);
                        if (ll.Count == 0) continue;
                        ColumnsName = "";
                        foreach (JObject j in ll)
                        {
                            if (!string.IsNullOrEmpty(ColumnsName)) ColumnsName += "/";
                            if (keyValuePairs.Keys.Contains(ll[0].Property("tablename").Value.ToString()))  //判断表是否被关联
                                ColumnsName += keyValuePairs[ll[0].Property("tablename").Value.ToString()] + "." + j.Property("dataindex").Value.ToString();
                            else
                                ColumnsName += "relaD" + forms.Fields[i].DataIndex + "." + j.Property("dataindex").Value.ToString();
                        }
                        SQL += ColumnsName + " as " + forms.Fields[i].DataIndex;
                        if (!keyValuePairs.Keys.Contains(ll[0].Property("tablename").Value.ToString()))  //判断表是否被关联
                        {
                            LeftSql += " LEFT JOIN  " + ll[0].Property("tablename").Value.ToString() + "  relaD" + forms.Fields[i].DataIndex + "" + "  ON  relaD" + forms.Fields[i].DataIndex + "." + ll[0].Property("primarykey").Value.ToString() + "=a." + ll[0].Property("reladataindex").Value.ToString();
                            keyValuePairs.Add(ll[0].Property("tablename").Value.ToString(), "  relaD" + forms.Fields[i].DataIndex);
                        }
                    }
                    else if (forms.Fields[i].RelaType == "1")  //关联列表查询
                    {
                        if (string.IsNullOrEmpty(forms.Fields[i].RelaFormId) || string.IsNullOrEmpty(forms.Fields[i].RelaNameFieldIds)) continue;
                        List<JObject> ll = JGetAll(@" SELECT b.TableName,b.PrimaryKey,a.Id,a.Name,a.DataType,a.DataIndex,
                         a.RelaTable, a.RelaFieldId, a.NameSql FROM dbo.FormField a INNER JOIN
                        dbo.Form b ON a.FormId = b.Id
                         WHERE b.Id = '" + forms.Fields[i].RelaFormId + "' AND a.Id IN(" + "'" + forms.Fields[i].RelaNameFieldIds.Replace(",", "','") + "'" + ") AND a.IsDeleted = '0'", TenantId);
                        if (ll.Count == 0) continue;
                        ColumnsName = "";
                        foreach (JObject j in ll)
                        {
                            if (!string.IsNullOrEmpty(ColumnsName)) ColumnsName += "/";
                            if (keyValuePairs.Keys.Contains(ll[0].Property("tablename").Value.ToString())) //判断表是否被关联
                                ColumnsName += keyValuePairs[ll[0].Property("tablename").Value.ToString()] + "." + j.Property("dataindex").Value.ToString();
                            else
                                ColumnsName += "relaD" + forms.Fields[i].DataIndex + "." + j.Property("dataindex").Value.ToString();
                        }
                        SQL += ColumnsName + " as " + forms.Fields[i].DataIndex;
                        if (!keyValuePairs.Keys.Contains(ll[0].Property("tablename").Value.ToString())) //判断表是否被关联
                        {
                            LeftSql += " LEFT JOIN  " + ll[0].Property("tablename").Value.ToString() + "  relaD" + forms.Fields[i].DataIndex + "" + "  ON  relaD" + forms.Fields[i].DataIndex + "." + ll[0].Property("primarykey").Value.ToString() + "=a." + forms.Fields[i].DataIndex;
                            keyValuePairs.Add(ll[0].Property("tablename").Value.ToString(), "  relaD" + forms.Fields[i].DataIndex);
                        }
                    }
                    else
                        SQL += "a." + forms.Fields[i].DataIndex;
                }
                //拼接SQL获取数据
                SQL = " select " + SQL + "  from  [" + forms.TableName + "] a ";
                SQL += LeftSql;  //关联表
                SQL += "  where  a." + forms.PrimaryKey + " ='" + input.RelaFieldValue + "'";
                List<JObject> LjObjects = JGetAll(SQL, TenantId);  //获取数据
                string values = "";
                if (LjObjects != null && LjObjects.Count > 0)
                {
                    for (var i = 0; i < formField.Count; i++)   //根据数据，返回列表数据
                    {
                        values = "";
                        foreach (var str in formField[i].Property("namesql").Value.ToString().Split(','))
                        {
                            var ff = forms.Fields.Where(g => g.Id == str).ToList();
                            if (ff.Count == 0) continue;
                            var obj = LjObjects.Where(k => k.ContainsKey(ff[0].DataIndex)).ToList();
                            if (obj == null || obj.Count == 0) continue;
                            if (!string.IsNullOrEmpty(values)) values += "/";
                            values += obj.First().Property(ff[0].DataIndex).Value;
                        }
                        jobject.Add(formField[i].Property("dataindex").Value.ToString(), values);
                    }
                }
            }
            return jobject;
        }

        /// <summary>
        /// 动态添加数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="sqlColumns">列名</param>
        /// <param name="sqlValues">值</param>
        /// <returns></returns>
        public bool CreateForm(string TableName, StringBuilder sqlColumns, StringBuilder sqlValues, int? TenantId, string connectionId, out string sqlStr)
        {
            var tName = string.IsNullOrWhiteSpace(connectionId) ? TableName : string.Format("`{0}`.`{1}`", connectionId, TableName);
            string insertSql = sqlStr = string.Format("insert into {0}({1}) values({2})", tName, sqlColumns.ToString(), sqlValues.ToString());

            return ExecuteSql(insertSql, connectionId) > 0 ? true : false;
        }
        /// <summary>
        /// 创建sql
        /// </summary>
        /// <param name="TableName"></param>
        /// <param name="sqlColumns"></param>
        /// <param name="sqlValues"></param>
        /// <param name="TenantId"></param>
        /// <param name="connectionId"></param>
        /// <returns></returns>
        public string BuildInsertSql(string TableName, StringBuilder sqlColumns, StringBuilder sqlValues, string connectionId)
        {
            var tName = string.IsNullOrWhiteSpace(connectionId) ? TableName : string.Format("`{0}`.`{1}`", connectionId, TableName);
            return string.Format("insert into {0}({1}) values({2})", tName, sqlColumns.ToString(), sqlValues.ToString());
        }
        /// <summary>
        /// 动态添加数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="sqlColumns">更改数据列表和值</param>
        /// <param name="primaryKay">主键</param>
        /// <param name="_id">主键值</param>
        /// <returns></returns>
        public bool UpdatgeForm(string TableName, StringBuilder strUpdateSql, string primaryKay, string _id, int? TenantId, string connectionId)
        {
            var tName = string.IsNullOrWhiteSpace(connectionId) ? TableName : string.Format("`{0}`.`{1}`", connectionId, TableName);
            var updateSql = string.Format("update {0} set {1} where `{2}`='{3}'", tName, strUpdateSql, primaryKay, _id);
            return ExecuteSql(updateSql, connectionId) > 0 ? true : false;
        }
        /// <summary>
        /// 动态添加数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="sqlColumns">更改数据列表和值</param>
        /// <param name="primaryKay">主键</param>
        /// <param name="_id">主键值</param>
        /// <returns></returns>
        public int ApiUpdatgeForm(string TableName, StringBuilder strUpdateSql, string primaryKay, string _id, int? TenantId, string connectionId)
        {
            var tName = string.IsNullOrWhiteSpace(connectionId) ? TableName : string.Format("`{0}`.`{1}`", connectionId, TableName);
            var updateSql = string.Format("update {0} set {1} where `{2}` IN ({3})", tName, strUpdateSql, primaryKay, _id);
            return ExecuteSql(updateSql, connectionId);
        }
        /// <summary>
        /// 动态添加数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="sqlColumns">列名</param>
        /// <param name="sqlValues">值</param>
        /// <returns></returns>
        public int ApiCreateData(string TableName, string sqlColumns, string sqlValues, int? TenantId)
        {
            string insertSql = string.Format("insert into `{0}`({1}) values({2})", TableName, sqlColumns, sqlValues);

            return ExecuteSql(insertSql, TenantId);
        }
        /// <summary>
        /// 动态添加数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="sqlColumns">更改数据列表和值</param>
        /// <param name="strWhere">更新条件</param>
        /// <returns></returns>
        public int ApiUpdatgeForm(string TableName, StringBuilder strUpdateSql, StringBuilder strWhere, int? TenantId)
        {
            var updateSql = string.Format("update `{0}` set {1} where {2} ", TableName, strUpdateSql, strWhere);
            return ExecuteSql(updateSql, TenantId);
        }
        /// <summary>
        /// 动态删除数据
        /// </summary>
        /// <param name="TableName">表名</param>
        /// <param name="strWhere">条件</param>
        /// <returns></returns>
        public int ApiDeleteForm(string TableName, string strWhere, int? TenantId)
        {
            var deleteSql = string.Format(" delete `{0}` where {1} ", TableName, strWhere);
            return ExecuteSql(deleteSql, TenantId);
        }
        /// <summary>
        /// 批量添加或更新
        /// </summary>
        /// <param name="AddFields"></param>
        /// <param name="ModifyFields"></param>
        /// <returns></returns>
        public bool BatchAddModify(List<Entities.FormField> AddFields, List<Entities.FormField> ModifyFields)
        {
            AIOServiceDbContext db = this.Context;
            if (AddFields != null && AddFields.Count > 0)
                db.FormField.AddRange(AddFields);
            if (ModifyFields != null && ModifyFields.Count > 0)
            {
                db.FormField.UpdateRange(ModifyFields);
            }
            if (db.SaveChanges() > 0) return true;
            else return false;
        }
        /// <summary>
        /// 更新Form
        /// </summary>
        /// <param name="f"></param>
        /// <returns></returns>
        public bool BatdchFormModify(Entities.Form f)
        {
            AIOServiceDbContext db = this.Context;
            var ff = db.Form.IgnoreQueryFilters().Where(i => i.Id == f.Id).FirstOrDefault();
            if (ff != null)
            {
                ff.IsDeleted = false;
                ff.ManagementGroup = f.ManagementGroup;
                ff.ManagementUsers = f.ManagementUsers;
                if (db.SaveChanges() > 0) return true;
                else return false;
            }
            return false;
        }
    }
}