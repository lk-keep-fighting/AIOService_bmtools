using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Abp.Domain.Repositories;
using AIOService.Authorization;
using AIOService.Authorization.Users;
using AIOService.Base;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.IRepositories;
using AIOService.VisibilityStore.Visibility;
using AutoMapper.Mappers;
using Newtonsoft.Json.Linq;

namespace AIOService.Core.FormEngine
{
    public class SqlBuilder
    {
        IFormVisibilityRepository _formVisRepo;
        IFormUserRoleRepository _teamUsers;
        IDbHelperRepository _dbHelperRepo;
        FormMgr _formMgr;
        public SqlBuilder(
            IDbHelperRepository deHelperRepo,
               IFormVisibilityRepository formVisRepo,
               IFormUserRoleRepository teamUsers,
               FormMgr formMgr
               )
        {
            _dbHelperRepo = deHelperRepo;
            _formVisRepo = formVisRepo;
            _teamUsers = teamUsers;
            _formMgr = formMgr;
        }
        /// <summary>
        /// 在总入口buildsql第一行调用，用于自动补全数据
        /// 所有需要的数据都追加在SqlBuilderDto中
        /// </summary>
        void autoFixData(SqlBuilderDto sql, string formId, List<string> ids, List<long> visIds, List<QryColumn> qryClms, List<FilterDto> filters, AuthInfoDto auth, List<string> showFieldIds = null, List<string> groupFieldIds = null, Dictionary<string, string> eachFieldMethod = null)
        {
            sql.eachFieldMethod = eachFieldMethod;
            //sql.form.FormFields = sql.form.FormFields.Where(i => i.IsDeleted == false).ToList();
            sql.tableNickNames.Add("d", formId);
            if (showFieldIds == null || showFieldIds.Count == 0)
            {
                showFieldIds = sql.form.Fields.Select(f => f.Id).ToList();
            }
            sql.showFieldIds = showFieldIds;
            if (eachFieldMethod != null && eachFieldMethod.Count > 0)
            {
                sql.eachFieldMethod = eachFieldMethod;
                // 当存在聚合列时，则自动追加聚合列为分组列
                if (eachFieldMethod.Values.First() == "cnt")
                {
                    if (groupFieldIds == null) groupFieldIds = new List<string>();
                    groupFieldIds.AddRange(eachFieldMethod.Select(i => i.Key).ToList());
                }
            }
            //分组数据不为空时，获取分组列
            if (groupFieldIds != null && groupFieldIds.Count > 0)
            {
                sql.groupFields = sql.form.Fields.Where(i => groupFieldIds.Contains(i.Id)).ToList();
            }

        }
        /// <summary>
        /// 1、拼接sql主入口
        /// </summary>
        /// <param name="formId"></param>
        /// <param name="ids">指定的数据</param>
        /// <param name="visIds">数据标签编号，为传入的限定标签，如当前用户正在使用哪个数据标签展示数据，并在此基础上继续筛选数据</param>
        /// <param name="qryClms"></param>
        /// <param name="filters"></param>
        /// <param name="auth"></param>
        /// <param name="showFieldIds"></param>
        /// <param name="groupFieldIds">分组条件</param>
        /// <param name="eachFieldMethod">计算列的编号，以及计算函数名称</param>
        /// <returns></returns>
        public SqlBuilderDto BuildSql(string formId, List<string> ids, List<long> visIds, List<QryColumn> qryClms, List<FilterDto> filters, AuthInfoDto auth, List<string> showFieldIds = null, List<string> groupFieldIds = null, Dictionary<string, string> eachFieldMethod = null)
        {
            SqlBuilderDto sql = new SqlBuilderDto();
            sql.form = AutoMapper.Mapper.Map<FormDto>(_formMgr.GetFormAndFields(formId));
            List<string> BuildFormTypes = new List<string>() { "F0", "F1" };// 可以生成sql的表单类型
            if (!BuildFormTypes.Contains(sql.form.TypeId))
            {
                sql.newFields = AutoMapper.Mapper.Map<List<FormFieldDto>>(sql.form.Fields);
                sql.IsOk = false;
                return sql;
            }
            autoFixData(sql, formId, ids, visIds, qryClms, filters, auth, showFieldIds, groupFieldIds, eachFieldMethod);
            //拼接基础select语句
            sql = BuildBaseSql(sql, sql.form.Id, sql.form.Fields, null, 1, "d", 0, groupFieldIds, eachFieldMethod);
            sql.selectSql.Remove(sql.selectSql.Length - 1, 1);
            if (sql.IsSelectSqlModel)
            {
                sql.selectSql.Clear();
                sql.joinSql.Clear();
                if (sql.eachFieldMethod != null && sql.eachFieldMethod.Keys.Count > 0)//分组查询，只查询统计列
                {
                    sql.selectSql.Append("select ");
                    foreach (var item in sql.eachFieldMethod.Keys)
                    {
                        //拼接聚合语句，如sum('d.price'),
                        sql.selectSql.Append(string.Format(" {1}(d.`{0}`) as `{0}`,", sql.form.Fields.Find(i => i.Id == item).DataIndex, sql.eachFieldMethod[item]));
                    }
                    foreach (var item in sql.groupFields)
                    {
                        //拼接分组字段展示
                        sql.selectSql.Append(string.Format(" d.`{0}`,", item.DataIndex));
                    }
                    sql.selectSql.Remove(sql.selectSql.Length - 1, 1);
                }
                else
                {
                    sql.selectSql.Append("select d.* ");
                }
            }

            //----select语句拼接完成---//
            //拼接可见条件，用于筛选数据，含权限标签对数据的筛选条件
            sql = BuildVisibleSql(sql, formId, visIds, auth);
            //追加前端传入的查询条件
            sql = BuildQuerySql(sql, formId, ids, qryClms, "and", auth);
            if (filters != null)
            {
                foreach (var item in filters)
                {
                    sql = BuildQuerySql(sql, formId, ids, item.ColumnList, item.Type, auth);
                }
            }
            //-----查询语句拼接完成-------//

            //为非_id主键表和_id主键表但未包含在配置的列中的添加默认数据唯一标识_id，用于前端取值
            //要指定展示的列中不包含_id
            //仅对于非group语句追加主键
            if (!sql.IsSelectSqlModel && (groupFieldIds == null || groupFieldIds.Count == 0))//非selectSql模式下，追加_id,selectSql自己负责所有字段返回
            {
                if (showFieldIds != null && showFieldIds.Count > 0 && sql.form.Fields.Where(x => showFieldIds.Contains(x.Id)).Where(x => x.DataIndex == "_id").SingleOrDefault() == null)
                {
                    sql.selectSql.Append(string.Format(",d.`{0}` as _id", string.IsNullOrWhiteSpace(sql.form.PrimaryKey) ? "_id" : sql.form.PrimaryKey));
                }
                else
                {
                    // 展示全部列   判断全部列中是否有_id 字段名
                    if (!(string.IsNullOrWhiteSpace(sql.form.PrimaryKey) || sql.form.PrimaryKey == "_id") || sql.form.Fields.FirstOrDefault(i => i.DataIndex == "_id") == null)
                    {
                        sql.selectSql.Append(string.Format(",d.`{0}` as _id", string.IsNullOrWhiteSpace(sql.form.PrimaryKey) ? "_id" : sql.form.PrimaryKey));
                    }
                }
            }

            // if (countFieldIdDic != null && countFieldIdDic.Count > 0 && countFieldIdDic.Values.First() == "count")
            // {//特殊处理count语句
            //     sql.selectSql.Clear();
            //     sql.selectSql.Append(string.Format("select count(*) from {0} as d", sql.form.SqlTableName));
            // }
            // else
            // {
            sql.selectSql.Append(string.Format(" from {0} as d", sql.form.SqlTableName));
            sql.selectSql.Append(sql.joinSql);
            sql.selectSql.Append(sql.whereSql);
            // else
            // {
            //     var fromIdx = sql.selectSqlLower.LastIndexOf("from");
            //     var whereIdx = sql.selectSqlLower.LastIndexOf("where");
            //     if (whereIdx > -1 && whereIdx > fromIdx)//selectsql包含where语句
            //     {
            //         sql.whereSql.Replace("where", " ");
            //         sql.selectSql.Insert(whereIdx + 5, sql.whereSql + " and ");
            //     }
            //     else
            //     {
            //         var orderIndx = sql.selectSqlLower.LastIndexOf("order by");
            //         if (orderIndx > -1 && orderIndx > fromIdx)
            //         {
            //             sql.selectSql.Insert(orderIndx - 1, " " + sql.whereSql + " ");
            //         }
            //     }
            // }
            // }
            sql.originSql = sql.selectSql.ToString();
            if (sql.groupSql.Length > 0)
            {
                sql.selectSql.Append(" group by " + sql.groupSql.ToString().Substring(0, sql.groupSql.Length - 1));
            }
            // sql = BuildGroupBySql(StatisticType.Sum, sql, showFields);
            return sql;
        }
        /// <summary>
        /// 2、拼接基本的原始数据查询sql，不含任何筛选条件
        /// </summary>
        /// <param name="formId"></param>
        /// <param name="fields">显示列</param>
        /// <param name="type">0-分列显示，1-合并显示</param>
        /// <returns></returns>
        public SqlBuilderDto BuildBaseSql(SqlBuilderDto sql, string formId, List<FormFieldDto> fields, FormFieldDto curField, int depth, string joinTableName = null, int type = 0, List<string> groupFieldIds = null, Dictionary<string, string> countFieldIds = null)
        {
            // if (sql.IsSelectSqlModel) joinTableName = "d";//selectsql模式下，字段全部来自于d表
            //追加关联显示列的原始值显示，即显示关联的外键
            StringBuilder keySql = new StringBuilder();

            // 多字段拼接用
            // string contract_ws_filds = curField != null ? curField.contract_ws_filds : string.Empty;
            foreach (var field in fields)
            {
                //if (!field.IsColumn) continue;
                var newNickName = field.DataIndex;
                switch (field.RelaType)
                {
                    case "0"://直接显示列
                        newNickName = getColumnNickName(joinTableName, field.DataIndex);
                        string tmpClmSql = string.Empty;
                        if (field.DataIndex.ToLower() == "_ts")    //固定时间戳列
                        {
                            tmpClmSql = string.Format("CONVERT(BIGINT,`{0}`.`{1}`) as `{2}`,", joinTableName, field.DataIndexWithLanguage, newNickName);
                        }
                        else
                        {
                            if (type == 0)
                            {
                                if (field.Type == "date")   //短日期类型
                                    tmpClmSql = string.Format("DATE_FORMAT(`{0}`.`{1}`,'%Y-%m-%d') as `{2}`,", joinTableName, field.DataIndexWithLanguage, newNickName);
                                else if (field.Type == "time")
                                    tmpClmSql = string.Format("DATE_FORMAT(`{0}`.`{1}`,'%Y-%m-%d %H:%i:%s') as `{2}`,", joinTableName, field.DataIndexWithLanguage, newNickName);
                                else if (field.Type == "num")
                                {
                                    var dataLength = (field.DataLength.HasValue && field.DataLength.Value != 0) ? field.DataLength.ToString() : "20,2";//数据格式化
                                    if (countFieldIds != null && countFieldIds.ContainsKey(field.Id))//分组统计查询，添加计算符合
                                    {
                                        tmpClmSql = string.Format("{4}(CAST(IFNULL(`{0}`.`{1}`,'0') AS DECIMAL({3}))) as `{2}`,", joinTableName, field.DataIndexWithLanguage, newNickName, dataLength, countFieldIds[field.Id]);
                                    }
                                    else
                                    {
                                        tmpClmSql = string.Format("CAST(IFNULL(`{0}`.`{1}`,'0') AS DECIMAL({3})) as `{2}`,", joinTableName, field.DataIndexWithLanguage, newNickName, dataLength);
                                    }

                                }
                                else if (field.Type == "bool")
                                {
                                    tmpClmSql = string.Format("IF(`{0}`.`{1}`,'true','false') as `{2}`,", joinTableName, field.DataIndexWithLanguage, newNickName);

                                }
                                else tmpClmSql = string.Format("CAST(IFNULL(`{0}`.`{1}`,'') AS char) as `{2}`,", joinTableName, field.DataIndexWithLanguage, newNickName);
                                if (sql.showFieldIds.Contains(field.Id) || (curField != null && sql.showFieldIds.Contains(curField.Id)))///需要显示列时，追加到selectsql中
                                {
                                    if (field.IsColumn)
                                        sql.selectSql.Append(tmpClmSql);
                                    var dto1 = AutoMapper.Mapper.Map<FormFieldDto>(field);
                                    //sql.displayClms.Add(field.DataIndex, string.Format("{0}_{1}", joinTableName, field.DataIndex));
                                    dto1.DataIndex = newNickName;
                                    sql.newFields.Add(dto1);
                                }
                            }
                            else
                            {
                                if (curField.RelaNameFieldIds.Contains(','))
                                {
                                    if (field.Type == "date")   //短日期类型
                                        curField.contract_ws_filds += string.Format(" , DATE_FORMAT(`{0}`.`{1}`,'%Y-%m-%d') ", joinTableName, field.DataIndexWithLanguage);
                                    else if (field.Type == "time")
                                        curField.contract_ws_filds += string.Format(" , DATE_FORMAT(`{0}`.`{1}`,'%Y-%m-%d %H:%i:%s') ", joinTableName, field.DataIndexWithLanguage);
                                    else if (field.Type == "num")
                                        curField.contract_ws_filds += string.Format(" , CAST(IFNULL(`{0}`.`{1}`,'0') AS char) ", joinTableName, field.DataIndexWithLanguage);
                                    else curField.contract_ws_filds += string.Format(" , CAST(IFNULL(`{0}`.`{1}`,'') AS char) ", joinTableName, field.DataIndexWithLanguage);
                                }
                                else
                                {
                                    if (field.Type == "date")   //短日期类型
                                        tmpClmSql = string.Format("DATE_FORMAT(`{0}`.`{1}`,'%Y-%m-%d') +'/'+", joinTableName, field.DataIndexWithLanguage);
                                    else if (field.Type == "time")
                                        tmpClmSql = string.Format("DATE_FORMAT(`{0}`.`{1}`,'%Y-%m-%d %H:%i:%s') +'/'+", joinTableName, field.DataIndexWithLanguage);
                                    else if (field.Type == "num")
                                        tmpClmSql = string.Format("CAST(IFNULL(`{0}`.`{1}`,'0') AS char) +'/'+", joinTableName, field.DataIndexWithLanguage);
                                    else tmpClmSql = string.Format("CAST(IFNULL(`{0}`.`{1}`,'') AS char) +'/'+", joinTableName, field.DataIndexWithLanguage);
                                }

                                if (sql.showFieldIds.Contains(field.Id) || (curField != null && sql.showFieldIds.Contains(curField.Id)))
                                {
                                    sql.selectSql.Append(tmpClmSql);
                                }
                                if (sql.foreignKeyRelaClm.ContainsKey(curField.Id))
                                {
                                    sql.foreignKeyRelaClm[curField.Id].Add(string.Format("`{0}`.`{1}`", joinTableName, field.DataIndexWithLanguage));//查询条件，列名进行别名不需要转换
                                }
                                else
                                {
                                    sql.foreignKeyRelaClm.Add(curField.Id, new List<string>() { string.Format("`{0}`.`{1}`", joinTableName, field.DataIndexWithLanguage) });//查询条件，列名进行别名不需要转换
                                }
                            }
                        }
                        break;
                    case "1"://外键列，需要关联查询
                        if (field.Type == "subList") continue;
                        var relaFieldIds = field.RelaNameFieldIds.Split(',').ToList();
                        if (relaFieldIds.Contains(field.Id)) throw new Exception(string.Format("在【{0}】编号[{1}]发现字段【{2}】循环引用自己", sql.form.Name, sql.form.Id, field.Name));
                        var relaFields = _formMgr.GetFields(relaFieldIds);
                        relaFields.Sort((x, y) => relaFieldIds.FindIndex(id => id == x.Id) - relaFieldIds.FindIndex(id => id == y.Id));//按照选择的列顺序显示
                        if (relaFields.Count == 0) break;//关联展示字段被删除，不展示内容
                        var relaForm = _formMgr.GetForm(relaFields[0].FormId);
                        var jointn = string.Format("{0}_{1}", getColumnNickName(joinTableName, field.DataIndex), relaForm.TableName);
                        if (depth == 1 && sql.showFieldIds.Contains(field.Id))
                        {
                            sql.selectSql.Append(string.Format("{0} as `{1}_key`,", getColumnNickName(joinTableName, field.DataIndex, true), getColumnNickName(joinTableName, field.DataIndex)));//保留外键显示，用key做后缀
                            // if (sql.IsSelectSqlModel)
                            // {
                            //     sql.selectSql.Append(string.Format("{0} as `{1}`,", getColumnNickName(joinTableName, field.DataIndex, true), getColumnNickName(joinTableName, field.DataIndex)));//保留外键显示，用key做后缀
                            // }
                        }
                        var filedJoinIndex = sql.IsSelectSqlModel ? field.DataIndex + "_key" : field.DataIndex;
                        var joinSql = string.Format(" left join {0} as `{1}` on `{3}`.`{2}`=`{1}`.`{4}` ", relaForm.SqlTableName, jointn, filedJoinIndex, joinTableName, string.IsNullOrWhiteSpace(relaForm.PrimaryKey) ? "_id" : relaForm.PrimaryKey);
                        if (!sql.tableNickNames.ContainsKey(jointn))
                        {
                            sql.joinSql.Append(joinSql);
                            sql.joinSqlDic.Add(joinSql, relaForm.Id);
                            sql.tableNickNames.Add(jointn, relaForm.Id);
                            sql.foreignTableNickNames.Add(jointn, field.Id);
                        }
                        if (depth > 1)
                            BuildBaseSql(sql, field.RelaFormId, relaFields, curField, depth + 1, jointn, 1);
                        else
                            BuildBaseSql(sql, field.RelaFormId, relaFields, field, depth + 1, jointn, 1);

                        if (depth == 1 && (sql.showFieldIds.Contains(field.Id) || (curField != null && sql.showFieldIds.Contains(curField.Id))))
                        {
                            // 有拼接关联再关联的列需要拼接时，从contract_ws_filds取组装好的sql
                            if (field.contract_ws_filds != null && field.contract_ws_filds.Trim().Length > 0)
                            {
                                field.contract_ws_filds = " CONCAT_WS('/' " + field.contract_ws_filds + ") ++";
                                sql.selectSql.Append(field.contract_ws_filds);
                            }

                            ///type=1是多字段连接符号，拼接的最后一个去除连接符号
                            if (sql.selectSql[sql.selectSql.Length - 1] == '+')// 普通字段判断
                            {
                                if (sql.selectSql[sql.selectSql.Length - 2] == '+')// mysql 字符串拼接判读
                                {
                                    sql.selectSql.Remove(sql.selectSql.Length - 2, 2);
                                }
                                else
                                {
                                    sql.selectSql.Remove(sql.selectSql.Length - 5, 5);
                                }
                                newNickName = getColumnNickName(joinTableName, field.DataIndex);
                                sql.selectSql.Append(string.Format(" as `{0}`,", newNickName));
                                //sql.displayClms.Add(field.DataIndex, string.Format("{0}_{1}", joinTableName, field.DataIndex));
                            }
                            var dto2 = AutoMapper.Mapper.Map<FormFieldDto>(field);
                            dto2.IsForeignKey = true;
                            dto2.DataIndex = newNickName;
                            sql.newFields.Add(dto2);
                        }
                        break;
                    case "2"://关联字段，需要关联查询
                        var relaFieldIds2 = field.RelaNameFieldIds.Split(',').ToList();
                        var relaFields2 = _formMgr.GetFields(relaFieldIds2);
                        if (relaFieldIds2.Contains(field.Id)) throw new Exception(string.Format("在【{0}】编号[{1}]发现字段【{2}】循环引用自己", sql.form.Name, sql.form.Id, field.Name));
                        relaFields2.Sort((x, y) => relaFieldIds2.FindIndex(id => id == x.Id) - relaFieldIds2.FindIndex(id => id == y.Id));//按照选择的列顺序显示
                        var relaForm2 = _formMgr.GetForm(relaFields2[0].FormId);
                        var relaField = _formMgr.GetField(field.RelaFieldId);
                        var jointn2 = string.Format("{0}_{1}", getColumnNickName(joinTableName, field.DataIndex), relaForm2.TableName);
                        // var filedJoinIndex2 = sql.IsSelectSqlModel ? relaField.DataIndex + "_key" : relaField.DataIndex;
                        var joinSql2 = string.Format(" left join {0} as `{1}` on `{3}`.`{2}`=`{1}`.`{4}` ", relaForm2.SqlTableName, jointn2, relaField.DataIndex, joinTableName, string.IsNullOrWhiteSpace(relaForm2.PrimaryKey) ? "_id" : relaForm2.PrimaryKey);
                        if (!sql.tableNickNames.ContainsKey(jointn2))
                        {
                            sql.joinSql.Append(joinSql2);
                            sql.joinSqlDic.Add(joinSql2, relaForm2.Id);
                            sql.tableNickNames.Add(jointn2, relaForm2.Id);
                            sql.foreignTableNickNames.Add(jointn2, field.Id);
                        }
                        if (depth > 1)
                            BuildBaseSql(sql, field.RelaFormId, relaFields2, curField, depth + 1, jointn2, 1);
                        else
                            BuildBaseSql(sql, field.RelaFormId, relaFields2, field, depth + 1, jointn2, 1);
                        if (depth == 1 && (sql.showFieldIds.Contains(field.Id) || (curField != null && sql.showFieldIds.Contains(curField.Id))))
                        {
                            // 有拼接关联再关联的列需要拼接时，从contract_ws_filds取组装好的sql
                            if (field.contract_ws_filds != null && field.contract_ws_filds.Trim().Length > 0)
                            {
                                field.contract_ws_filds = " CONCAT_WS('/' " + field.contract_ws_filds + ") ++";
                                sql.selectSql.Append(field.contract_ws_filds);
                            }
                            ///type=1是多字段连接符号，拼接的最后一个去除连接符号
                            if (sql.selectSql[sql.selectSql.Length - 1] == '+')// 普通字段判断
                            {
                                if (sql.selectSql[sql.selectSql.Length - 2] == '+')// mysql 字符串拼接判读
                                {
                                    sql.selectSql.Remove(sql.selectSql.Length - 2, 2);
                                }
                                else
                                {
                                    sql.selectSql.Remove(sql.selectSql.Length - 5, 5);
                                }
                                newNickName = getColumnNickName(joinTableName, field.DataIndex);
                                sql.selectSql.Append(string.Format(" as `{0}`,", newNickName));
                                //sql.displayClms.Add(field.DataIndex, string.Format("{0}_{1}", joinTableName, field.DataIndex));
                            }
                            var dto3 = AutoMapper.Mapper.Map<FormFieldDto>(field);
                            dto3.IsForeignKey = true;
                            dto3.DataIndex = newNickName;
                            sql.newFields.Add(dto3);
                        }
                        break;
                    default:
                        break;
                }
                if (groupFieldIds != null && groupFieldIds.Count > 0)
                {
                    if (groupFieldIds.Contains(field.Id))
                        sql.groupSql.Append(string.Format("{0},", newNickName));
                }
            }
            // if (curField != null && curField.NameSql.Contains(','))
            // {
            //     contract_ws_filds = " CONCAT_WS('/' " + contract_ws_filds + ") ++";
            //     sql.selectSql.Append(contract_ws_filds);
            // }
            return sql;
        }

        /// <summary>
        /// 3、拼接可见数据sql
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="formId"></param>
        /// <returns></returns>
        public SqlBuilderDto BuildVisibleSql(SqlBuilderDto sql, string formId, List<long> visIds, AuthInfoDto authInfo)
        {
            //Authorization.Users.UserManager.UserTeams = _teamUsers.GetTeamUserByTeamIds(authInfo.TenantId, authInfo.UserId);
            List<string> formIds = new List<string>();
            foreach (var item in sql.tableNickNames)//查询所有关联的表
            {
                formIds.Add(item.Value);
            }
            var formVisDetails = _formVisRepo.QryVisbility(1, formIds, authInfo.UserId, authInfo.RoleIds);

            if (sql.IsSelectSqlModel)//selectsql模式，需要单独追加数据权限表的join
            {
                var visByForms = formVisDetails.Where(i => i.TypeId != "80" && i.TypeId != "90").Select(i => i.FormId).Distinct();//获取配置了筛选条件的Form
                foreach (var item in visByForms)//当selectSql模式，默认不追加leftjoin，在此处追加
                {
                    // 不同字段关联了同一表，会生成不同的left join 表名
                    var fieldsRelaSameForms = sql.joinSqlDic.Where(f => f.Value == item).ToList();
                    fieldsRelaSameForms.ForEach(formJoinName =>
                    {
                        sql.joinSql.Append(formJoinName.Key);
                    });
                }
            }
            sql = BuildSqlWithVisibleDetail(sql, formVisDetails, authInfo);
            if (visIds != null && visIds.Count > 0)
            {
                var userVisDetail = _formVisRepo.QryFormVisDetailList(visIds, formId, authInfo.UserId, authInfo.RoleIds);
                var visDto = AutoMapper.Mapper.Map<List<VisibilityDetail>>(userVisDetail);//用户配置标签
                return BuildSqlWithVisibleDetail(sql, visDto, authInfo);
            }
            else
            {
                return sql;
            }
        }
        /// <summary>
        /// 4、拼接带筛选条件的查询sql
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="formId"></param>
        /// <param name="qryClms"></param>
        /// <returns></returns>
        public SqlBuilderDto BuildQuerySql(SqlBuilderDto sql, string formId, List<string> ids, List<QryColumn> qryClms, string filterType, AuthInfoDto auth)
        {
            StringBuilder whereStr = new StringBuilder(filterType.Trim().ToLower() == "or" ? " 1=0 " : " 1=1 ");
            if (ids != null && ids.Count > 0)
            {
                StringBuilder idstr = new StringBuilder();
                foreach (var item in ids)
                {
                    idstr.AppendFormat("'{0}',", item);
                }
                idstr.Remove(idstr.Length - 1, 1);
                sql.whereSql.AppendFormat(" and d.{0} in ({1})", string.IsNullOrEmpty(sql.form.PrimaryKey) ? "_id" : sql.form.PrimaryKey, idstr);
            }

            if (qryClms == null)
            {
                return sql;
            }
            // if (sql.IsSelectSqlModel)
            // {
            //     foreach (var item in qryClms)
            //     {
            //         var qryField = sql.form.Fields.First(i => i.Id == item.Id);
            //         var sqlClmName = qryField.DataIndex;
            //         sql.whereSql.Append(filterType + " (");
            //         foreach (var v in item.Value)
            //         {
            //             if (item.QryType == FilterTypes.Id)
            //             {
            //                 if (qryField.RelaType == "1") sqlClmName += "_key";//外键列精准查询，根据约定，列名_key为关联的外键值，列名本身是显示值
            //                 sql.whereSql.AppendFormat(" d.`{0}`{1}'{2}' or ", sqlClmName, item.IsReverse ? "<>" : "=", v);
            //             }
            //             else
            //                 sql.whereSql.AppendFormat(" d.`{0}` {1} '%{2}%' or ", sqlClmName, item.IsReverse ? "not like" : "like", v);
            //         }
            //         sql.whereSql.Remove(sql.whereSql.Length - 4, 3);
            //         sql.whereSql.Append(")");
            //     }
            //     return sql;
            // }
            List<string> KeyList;
            foreach (var item in qryClms)
            {
                ///-----兼容老模糊查询，多条件保存为多行
                var sameFields = qryClms.Where(i => i.Id == item.Id).ToList();
                if (sameFields.Count > 0)
                {
                    for (int i = 1; i < sameFields.Count; i++)
                    {
                        var f = sameFields[i];
                        //if (f.DataType == "Filter" || string.IsNullOrEmpty(f.DataType))
                        //{
                        //    item.Filter += "," + f.Filter;
                        //    f.TypeId = "-1";//作废
                        //}
                        if (f.QryType == FilterTypes.ValueLarge)
                        {
                            item.Value.Insert(0, f.Value[0]);
                            f.QryType = FilterTypes.DoNotUse;//作废
                        }
                        if (f.QryType == FilterTypes.ValueSmall)
                        {
                            item.Value.Add(f.Value[0]);
                            f.QryType = FilterTypes.DoNotUse;//作废
                        }
                    }
                }

                var field = sql.form.Fields.FirstOrDefault(f => f.Id == item.Id);
                if (field == null) { field = _formMgr.GetField(item.Id); }
                if (field == null) continue;
                if (item.LableType == LableType.Sort.ToString())
                {
                    //sql.orderSql.AppendFormat("d.{0} {1},", field.DataIndex, item.Value[0]);
                    continue;
                }
                // 获得所有的关联表
                var joinTable = sql.foreignTableNickNames.FirstOrDefault(i => i.Value == field.Id);
                string joinTableNickName = string.Empty;//查询条件所需的外键别名
                if (joinTable.Key != null && !sql.IsSelectSqlModel)
                {
                    joinTableNickName = joinTable.Key;
                }
                else
                {
                    joinTableNickName = "d";
                }
                string not = item.IsReverse ? "not" : "";
                switch (item.QryType.ToString())
                {
                    case "ValueLike"://前端模糊查询传入值，后期作废
                    case VisibleDetailType.模糊查询:
                        KeyList = new List<string>();
                        if (field.RelaType == "0" || !sql.foreignKeyRelaClm.Keys.Contains(field.Id) || sql.IsSelectSqlModel)//文本直接查询,或者外键没有解析
                            KeyList.Add(joinTableNickName + ".`" + field.DataIndex + "`");
                        else
                            KeyList = sql.foreignKeyRelaClm[field.Id];//外键

                        StringBuilder whereForeignClm = new StringBuilder("(");
                        foreach (var clm in KeyList)
                        {
                            foreach (var v in item.Value)
                            {
                                if (field.DataIndex.ToLower() == "_ts")  //时间戳
                                    whereForeignClm.AppendFormat(" cast({0} as UNSIGNED) {1} like '%{2}%' or", clm, not, v);
                                else
                                    whereForeignClm.AppendFormat(" {0} {1} like '%{2}%' or", clm, not, v);
                            }
                        }
                        whereForeignClm.Remove(whereForeignClm.Length - 2, 2);
                        whereForeignClm.Append(")");
                        whereStr.AppendFormat(filterType + whereForeignClm.ToString());

                        break;
                    case "Id"://老模式精准查询，前端传的为数字1
                    case VisibleDetailType.精准查询:
                        StringBuilder con = new StringBuilder();
                        foreach (var c in item.Value)
                        {
                            if (item.DataType.ToString() == "sys")//系统变量
                            {
                                switch (c.ToLower())
                                {
                                    case "userid":
                                        con.AppendFormat("'{0}',", auth.UserId);
                                        break;
                                    case "companyid":
                                        con.AppendFormat("'{0}',", auth.LoginInCompanyId);
                                        break;
                                }
                            }
                            else
                                con.AppendFormat("'{0}',", c);
                        }
                        con.Remove(con.Length - 1, 1);
                        if (field.RelaType == "2" && !sql.IsSelectSqlModel)//单一关联展示字段精准查询,selectSql模式不关联查询，因为值由sql直接返回
                        {
                            var relaField = _formMgr.GetField(field.RelaNameFieldIds);
                            if (relaField == null) throw new Exception("未查询到关联展示列，目前不支持多级嵌套！");
                            whereStr.AppendFormat(filterType + " `{0}`.`{1}` {2} in ({3}) ", joinTableNickName, relaField.DataIndex, not, con.ToString());
                        }
                        else
                            whereStr.AppendFormat(filterType + " `{0}`.`{1}` {2} in ({3}) ", "d", field.DataIndex, not, con.ToString());
                        break;
                    case "ValueRange"://前端传入值，后期作废
                    case "ValueLarge"://前端传入值，后期作废
                    case "ValueSmall"://前端传入值，后期作废
                    case VisibleDetailType.区间查询:
                    case VisibleDetailType.小于:
                    case VisibleDetailType.大于:
                        var range = item.Value;
                        if (item.DataType == DataTypes.DD)//按天数查询，需要转换为实际的日期
                        {
                            if (range.Count > 0 && range[0] != "null")
                            {
                                range[0] = DateTime.Now.Date.AddDays(-int.Parse(range[0])).ToString("yyyy-MM-dd");
                            }
                            if (range.Count == 2 && range[1] != "null")
                            {
                                range[1] = DateTime.Now.Date.AddDays(int.Parse(range[1])).ToString("yyyy-MM-dd");
                            }
                        }
                        if (range.Count == 2 && range[0] != "null" && range[1] != "null")//区间查询
                        {
                            KeyList = new List<string>();
                            if (field.RelaType == "0" || !sql.foreignKeyRelaClm.Keys.Contains(field.Id) || sql.IsSelectSqlModel)//文本,或外键没有解析到，或selectsql模式不解析外键查询
                                KeyList.Add(joinTableNickName + ".`" + field.DataIndex + "`");
                            else KeyList = sql.foreignKeyRelaClm[field.Id];//关联列，取关联表数据
                            if (field.DataIndex.ToLower() == "_ts")   //时间戳
                                sql.whereSql.AppendFormat(filterType + @" cast({0} as UNSIGNED) {1} between '{2}' and '{3}'", KeyList[0], not, range[0], range[1]);
                            else
                            {
                                whereStr.AppendFormat(filterType + " {0} {1} between '{2}' and '{3}' ", KeyList[0], not, range[0], range[1]);
                            }
                        }
                        else//单边条件查询
                        {
                            KeyList = new List<string>();
                            if (field.RelaType == "0" || !sql.foreignKeyRelaClm.Keys.Contains(field.Id) || sql.IsSelectSqlModel)//文本,或外键没有解析到，或selectsql模式不解析外键查询
                                KeyList.Add(joinTableNickName + ".`" + field.DataIndex + "`");
                            else
                                KeyList = sql.foreignKeyRelaClm[field.Id];//外键

                            if (field.DataIndex.ToLower() == "_ts")   //时间戳
                                whereStr.AppendFormat(filterType + " cast({0} as UNSIGNED){1}'{2}' ", KeyList[0], !string.IsNullOrEmpty(not) || range[0] == "null" ? "<=" : ">=", range[0] == "null" ? range[1] : range[0]);
                            else
                            {
                                whereStr.AppendFormat(string.Format(filterType + " {0}{1}'{2}' ", KeyList[0], !string.IsNullOrEmpty(not) || range[0] == "null" ? "<=" : ">=", range[0] == "null" ? range[1] : range[0]));
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
            sql.whereSql.Append(string.Format(" and ({0}) ", whereStr.ToString()));

            return sql;
        }

        public SqlBuilderDto BuildCountSql(SqlBuilderDto sqlDto)
        {
            sqlDto.countSql.Clear();
            if (sqlDto.groupSql.Length > 0)///包含group by 语句，获取分组后的数据行数
            {
                var selectSql = sqlDto.selectSql.ToString();
                sqlDto.countSql.Append("select count(*) as cnt from (" + selectSql + ") d");
                return sqlDto;
            }
            else
            {
                int index = sqlDto.originSql.IndexOf(" from ");
                sqlDto.countSql.Append("select count(*) as cnt ");
                sqlDto.countSql.Append(sqlDto.originSql.Substring(index));
                return sqlDto;
            }
        }
        /// <summary>
        /// 5、获取数据总量
        /// </summary>
        /// <param name="selectSql"></param>
        /// <param name="isGroup">是否分组</param>
        /// <returns></returns>
        public int GetDataCount(SqlBuilderDto sqlDto, int? TenantId)
        {
            //未增加 multiselect 之前
            //selectSql = selectSql.ToLower();
            //int index = selectSql.IndexOf("from");
            //StringBuilder countSql = new StringBuilder("select count(*) as cnt ");
            //countSql.Append(selectSql.Substring(index));
            //var result = _formRepo.JGet(countSql.ToString());
            //int count = Int32.Parse(result["cnt"].ToString());

            //增加 multiselect 之后
            //selectSql = selectSql.ToLower();
            //int index = selectSql.IndexOf("from");
            //StringBuilder countSql = new StringBuilder(string.Format("select count(*) as cnt from ({0}) as a ", selectSql));
            //var result = _formRepo.JGet(countSql.ToString(), TenantId);
            //int count = Int32.Parse(result["cnt"].ToString());

            //LK整改简化查询语句
            sqlDto = BuildCountSql(sqlDto);
            var result = _dbHelperRepo.JGetBase(sqlDto.countSql.ToString(), sqlDto.form.ConnectionId);
            int count = Int32.Parse(result["cnt"].ToString());
            return count;
        }
        /// <summary>
        /// 6、获取分页sql
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="qryClms"></param>
        /// <param name="count"></param>
        /// <param name="pageSize"></param>
        /// <param name="currentPage"></param>
        /// <returns></returns>
        public SqlBuilderDto BuildPageSql(SqlBuilderDto sql, List<long> VisIds, string FormId, List<QryColumn> qryClms, int count, int pageSize, int currentPage, AuthInfoDto auth)
        {
            if (pageSize == 0)//页大小为0，不分页
            {
                return sql;
            }
            string Key = "", type = "";
            List<string> listType = new List<string>();
            List<int?> TypeId = new List<int?>();
            listType.Add("80");    //排序
            TypeId.Add(1);
            TypeId.Add(2);

            // 先追加默认排序标签
            var visDetail = _formVisRepo.QryFormVisDetailList(VisIds, FormId, TypeId, listType, auth.UserId, auth.RoleIds);
            if (visDetail != null && visDetail.Count > 0)
            {
                for (var i = 0; i < visDetail.Count; i++)
                {
                    var entity = sql.newFields.FirstOrDefault(k => k.Id == visDetail[i].FieldId);
                    if (entity == null)
                    {
                        continue;
                    }
                    if (!sql.IsSelectSqlModel && (entity.RelaType ?? "") != "0") { Key = sql.foreignKeyRelaClm[entity.Id][0]; }
                    else { Key = "d.`" + entity.DataIndex + "`"; };
                    sql.orderSql.Append("" + Key + "" + visDetail[i].Filter + ",");

                }
            }
            // 再追加指定的排序标签
            if (qryClms != null)
            {
                var orderClms = qryClms.Where(i => i.LableType == LableType.Sort.ToString()).OrderBy(i => i.OrderNo).ToList();
                foreach (var item in orderClms)
                {
                    var field = _formMgr.GetField(item.Id);
                    if (!sql.IsSelectSqlModel && (field.RelaType ?? "").Trim() != "0" && (field.RelaType ?? "").Trim() != "3" && sql.foreignKeyRelaClm.Keys.Contains(field.Id))
                    {
                        Key = sql.foreignKeyRelaClm[field.Id][0];
                    }
                    else
                    {
                        Key = "d." + field.DataIndex;
                    }
                    sql.orderSql.AppendFormat("{0} {1},", Key, item.Value[0]);
                }
            }
            //为指定排序列，此处处理自动追加排序列
            if (sql.orderSql.Length == 0)
            {
                //根据字段的排序优先级自动追加,若存在分组字段，则优先按传入分组字段的顺序排序
                var orderField = sql.groupFields.Count > 0 ? sql.groupFields : sql.form.Fields.FindAll(f => f.OrderNo <= 0);
                if (orderField != null && orderField.Count > 0)
                {
                    orderField = orderField.OrderBy(o => o.OrderNo).ToList();
                    foreach (var item in orderField)
                    {
                        sql.orderSql.Append($" d.`{item.DataIndex}`,");//查询无筛选条件，按照配置的筛选条件
                    }
                    sql.orderSql.Remove(sql.orderSql.Length - 1, 1);
                    var orderStr = orderField[0].OrderNo <= -100 ? "Asc" : "Desc";
                    sql.orderSql.Append($" {orderStr} ");
                }
                // if (_formRepo.IsColumnExist(sql.form.TableName, "update_time", auth.TenantId, sql.form.ConnectionId))
                else if (!sql.IsSelectSqlModel && !sql.IsSelectViewModel)//非selectSqlModel才自动追加主键排序
                    sql.orderSql.Append(" d." + (string.IsNullOrEmpty(sql.form.PrimaryKey) ? "_id" : sql.form.PrimaryKey) + " DESC ");
            }
            else
            {
                sql.orderSql.Remove(sql.orderSql.Length - 1, 1);
            }
            var lastSql = sql.selectSql.ToString().Remove(0, 6);
            int startNum = pageSize == 0 ? 0 : pageSize * (currentPage - 1) + 1;

            sql.selectSql.Clear();
            if (sql.eachFieldMethod != null && sql.eachFieldMethod.Count > 0 && sql.eachFieldMethod.Values.First() == "count")
            {//含统计行数，特殊处理，在这里追加一列行数列
                sql.selectSql.AppendFormat(@"select count(*) as _count, {0} order by {1} limit {2},{3}", lastSql.Remove(0, 1), sql.orderSql.ToString(), startNum - 1, pageSize);
            }
            else
            {
                // if (sql.form.ViewType == "3")
                // {
                //     if (sql.form.ViewSource.Contains(" order by "))
                //     {
                //         sql.selectSql.AppendFormat(@"select {0} ,{1} limit {2},{3}", lastSql.Remove(0, 1), sql.orderSql.ToString(), startNum - 1, pageSize);
                //     }
                //     else
                //     {
                if (sql.orderSql.Length > 0)
                    sql.selectSql.AppendFormat(@"select {0} order by {1} limit {2},{3}", lastSql.Remove(0, 1), sql.orderSql.ToString(), startNum - 1, pageSize);
                else
                    sql.selectSql.AppendFormat(@"select {0} limit {1},{2}", lastSql.Remove(0, 1), startNum - 1, pageSize);
                //     }
                // }
                // else
                // {
                //     sql.selectSql.AppendFormat(@"select {0} order by {1} limit {2},{3}", lastSql.Remove(0, 1), sql.orderSql.ToString(), startNum - 1, pageSize);
                // }
            }
            //sql.selectSql.AppendFormat(@"select * from (select row_number()over(order by {0})rownumber, {1}) a where rownumber between {2} and {3}", sql.orderSql.ToString(), lastSql, startNum, startNum + pageSize - 1);
            return sql;
        }
        /// <summary>
        /// 获取表数据同步语句
        /// </summary>
        /// <param name="formId"></param>
        /// <param name="qryClms"></param>
        /// <param name="pageSize"></param>
        /// <param name="userId"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        public SqlBuilderDto BuildSyncSql(string formId, List<QryColumn> qryClms, int pageSize, List<FilterDto> filters, AuthInfoDto auth)
        {
            SqlBuilderDto sql = new SqlBuilderDto();
            sql.form = _formMgr.GetFormAndFields(formId);
            sql.tableNickNames.Add("d", formId);
            List<string> StatisticalColumn = new List<string>();
            sql = BuildBaseSql(sql, sql.form.Id, sql.form.Fields, null, 1, "d");
            sql.selectSql.Remove(sql.selectSql.Length - 1, 1);
            //----原始sql拼接完成---//

            sql = BuildVisibleSql(sql, formId, null, auth);
            //----可见数据sql拼接完成-----//


            sql = BuildQuerySql(sql, formId, null, qryClms, "and", auth);
            foreach (var item in filters)
            {
                sql = BuildQuerySql(sql, formId, null, item.ColumnList, item.Type, auth);
            }

            //-----查询语句拼接完成-------//
            //为非_id主键表添加默认数据唯一标识_id
            if (!(string.IsNullOrEmpty(sql.form.PrimaryKey) || sql.form.PrimaryKey == "_id"))
            {
                sql.selectSql.Append(string.Format(",d.{0} as _id", sql.form.PrimaryKey));
            }
            sql.whereSql.AppendFormat(" and d._ts>{0} order by d._ts", string.IsNullOrEmpty(qryClms[0].timeStamp) ? "0" : qryClms[0].timeStamp);
            sql.selectSql.Remove(0, 6);
            sql.selectSql.Insert(0, string.Format("select top {0} cast(d._ts as UNSIGNED) as `timestamp`,", pageSize));
            sql.selectSql.Append(string.Format(" from {0} as d", sql.form.SqlTableName));
            sql.selectSql.Append(sql.joinSql);
            sql.selectSql.Append(sql.whereSql);

            return sql;
        }
        /// <summary>
        /// 根据数据标签拼接sql
        /// 系统标签与用户标签拼接的公共方法
        /// </summary>
        /// <param name="sql"></param>
        /// <param name=""></param>
        /// <returns></returns>
        SqlBuilderDto BuildSqlWithVisibleDetail(SqlBuilderDto sql, List<VisibilityDetail> visibilityDetailsDto, AuthInfoDto authInfo)
        {
            foreach (var item in visibilityDetailsDto)
            {
                ///-----兼容老模糊查询，多条件保存为多行
                var sameFields = visibilityDetailsDto.Where(i => i.FieldId == item.FieldId && i.Id != item.Id).ToList();
                if (sameFields.Count > 0)
                {
                    foreach (var f in sameFields)
                    {
                        if (f.TypeId == VisibleDetailType.小于 || f.TypeId == VisibleDetailType.区间查询)
                        {
                            item.Filter += "~" + f.Filter;
                            f.TypeId = "-1";//作废
                        }
                        else
                        if (f.TypeId == VisibleDetailType.大于)
                        {
                            item.Filter = f.Filter + "~" + item.Filter;
                            f.TypeId = "-1";//作废
                        }
                        else
                        if (f.DataType == "Filter" || string.IsNullOrEmpty(f.DataType))
                        {
                            item.Filter += "," + f.Filter;
                            f.TypeId = "-1";//作废
                        }
                    }
                }
                //-------兼容结束----------------

                var field = _formMgr.GetField(item.FieldId);

                //if (item.Filter == "desc" || item.Filter == "asc")//排序标签
                //{
                //    sql.orderSql.AppendFormat("d.{0} {1},", field.DataIndex, item.Filter);
                //    continue;
                //}
                var joinTables = sql.tableNickNames.Where(i => i.Value == field.FormId);
                string not = item.IsReverse ? "not" : "";
                switch (item.TypeId)
                {
                    case VisibleDetailType.模糊查询:
                        var conditions = item.Filter.Split(',');
                        foreach (var t in joinTables)
                        {
                            if (field.RelaType != "0" && sql.foreignKeyRelaClm.ContainsKey(field.Id) && !sql.IsSelectSqlModel)//外键
                            {
                                var relaForeignClm = sql.foreignKeyRelaClm[field.Id];
                                StringBuilder whereForeignClm = new StringBuilder("(");
                                foreach (var clm in relaForeignClm)
                                {

                                    foreach (var c in conditions)
                                    {
                                        whereForeignClm.AppendFormat(" {0} {1} like '%{2}%' or", clm, not, c);
                                    }
                                }
                                whereForeignClm.Remove(whereForeignClm.Length - 2, 2);
                                whereForeignClm.Append(")");

                                sql.whereSql.AppendFormat(" and " + whereForeignClm.ToString());
                            }
                            else
                            {
                                StringBuilder whereSql = new StringBuilder();
                                foreach (var c in conditions)
                                {
                                    whereSql.AppendFormat(" `{0}`.`{1}` {2} like '%{3}%' or", t.Key, field.DataIndex, not, c);
                                }
                                whereSql.Remove(whereSql.Length - 2, 2);
                                sql.whereSql.AppendFormat("and ({0})", whereSql.ToString());
                            }
                        }
                        break;
                    case VisibleDetailType.精准查询:
                        //if (item.DataType == "sys")//系统变量
                        //{
                        var conditions2 = item.Filter.Split(',');
                        StringBuilder con2 = new StringBuilder();
                        foreach (var c in conditions2)
                        {
                            var v = c;
                            switch (v)
                            {
                                case "@userid":
                                    v = authInfo.UserId.ToString();
                                    break;
                                case "@companyid":
                                    v = authInfo.LoginInCompanyId.ToString();
                                    break;
                            }
                            con2.AppendFormat("'{0}',", v);
                        }
                        con2.Remove(con2.Length - 1, 1);
                        foreach (var t in joinTables)//可见范围的筛选全部为精准匹配
                        {
                            if (field.DataIndex.ToLower() == "_ts")
                                sql.whereSql.AppendFormat(" and cast(`{0}`.`{1}` as UNSIGNED) {2} in ({3})", t.Key, field.DataIndex, not, con2.ToString());
                            else
                            {
                                //if (!string.IsNullOrEmpty(field.RelaTable) && sql.foreignKeyRelaClm.ContainsKey(field.Id))//外键
                                //{
                                //    var relaForeignClm = sql.foreignKeyRelaClm[field.Id];
                                //}else
                                sql.whereSql.AppendFormat(" and `{0}`.`{1}` {2} in ({3})", t.Key, field.DataIndex, not, con2.ToString());
                            }
                        }
                        //}
                        break;
                    case VisibleDetailType.区间查询:
                    case VisibleDetailType.小于:
                    case VisibleDetailType.大于:
                        var range = item.Filter.Split('~', StringSplitOptions.RemoveEmptyEntries);
                        if (item.DataType == "dd")//按天数查询，需要转换为实际的日期
                        {
                            if (!string.IsNullOrEmpty(range[0]))
                            {
                                range[0] = DateTime.Now.Date.AddDays(-int.Parse(range[0])).ToString("yyyy-MM-dd");
                            }
                            if (!string.IsNullOrEmpty(range[1]))
                            {
                                range[1] = DateTime.Now.Date.AddDays(int.Parse(range[1])).ToString("yyyy-MM-dd");
                            }
                        }
                        if (range.Length == 2 && range[0] != "null" && range[1] != "null")//区间查询
                        {
                            foreach (var t in joinTables)
                            {
                                if (field.DataIndex.ToLower() == "_ts")
                                    sql.whereSql.AppendFormat(" and cast(`{0}`.`{1}` as UNSIGNED) {2} between '{3}' and '{4}'", t.Key, field.DataIndex, not, range[0], range[1]);
                                else
                                    sql.whereSql.AppendFormat(" and `{0}`.`{1}` {2} between '{3}' and '{4}'", t.Key, field.DataIndex, not, range[0], range[1]);
                            }
                        }
                        else//单边条件查询
                        {
                            foreach (var t in joinTables)
                            {
                                if (field.DataIndex.ToLower() == "_ts")
                                    sql.whereSql.AppendFormat(" and cast(`{0}`.`{1}` as UNSIGNED){2}'{3}'", t.Key, field.DataIndex, string.IsNullOrEmpty(not) || range[0] == "null" ? "<=" : ">=", range[0] == "null" ? range[1] : range[0]);
                                else
                                    sql.whereSql.AppendFormat(" and `{0}`.`{1}`{2}'{3}'", t.Key, field.DataIndex, string.IsNullOrEmpty(not) || range[0] == "null" ? "<=" : ">=", range[0] == "null" ? range[1] : range[0]);
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
            return sql;
        }

        /// <summary>
        /// 查询显示列
        /// </summary>
        /// <param name="formId"></param>
        /// <returns></returns>
        public List<FormFieldDto> GetDisplayFields(string formId)
        {
            var fields = _formMgr.GetFieldsByFormId(formId);
            return fields.OrderBy(i => i.Row).ToList();
        }
        /// <summary>
        /// 解析显示列递归函数
        /// </summary>
        /// <param name="clms"></param>
        /// <param name="formId"></param>
        /// <param name="fields"></param>
        /// <param name="curField"></param>
        /// <param name="joinTableName"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private List<FormFieldDto> GetDisplayColumn(List<FormFieldDto> clms, string formId, List<FormFieldDto> fields, FormFieldDto curField, int depth, string joinTableName = null, int type = 0)
        {
            //追加关联显示列的原始值显示，即显示关联的外键
            StringBuilder keySql = new StringBuilder();
            foreach (var field in fields)
            {
                switch (field.RelaType)
                {
                    case "0"://直接显示列
                        if (type == 0)
                        {
                            var dto1 = field;
                            dto1.DataIndex = getColumnNickName(joinTableName, field.DataIndex);
                            clms.Add(dto1);
                        }
                        break;
                    case "1"://外键列，需要关联查询
                        var relaFieldIds = field.RelaNameFieldIds.Split(',').ToList();
                        var relaFields = _formMgr.GetFields(relaFieldIds);
                        var relaForm = _formMgr.GetForm(relaFields[0].FormId);
                        var jointn = string.Format("{0}_{1}_{2}", joinTableName, field.DataIndex, relaForm.TableName);
                        GetDisplayColumn(clms, field.RelaFormId, relaFields, field, depth++, jointn, 1);
                        if (depth == 1)
                        {
                            var dto2 = AutoMapper.Mapper.Map<FormFieldDto>(field);
                            dto2.IsForeignKey = true;
                            dto2.DataIndex = getColumnNickName(joinTableName, field.DataIndex);
                            clms.Add(dto2);
                        }
                        break;
                    case "2"://关联字段，需要关联查询
                        var relaFieldIds2 = field.RelaNameFieldIds.Split(',').ToList();
                        var relaFields2 = _formMgr.GetFields(relaFieldIds2);
                        var relaForm2 = _formMgr.GetForm(relaFields2[0].FormId);
                        var relaField = _formMgr.GetField(field.RelaFieldId);
                        var jointn2 = string.Format("{0}_{1}_{2}", joinTableName, field.DataIndex, relaForm2.TableName);
                        GetDisplayColumn(clms, field.RelaFormId, relaFields2, field, depth++, jointn2, 1);
                        if (depth == 1)
                        {
                            var dto3 = AutoMapper.Mapper.Map<FormFieldDto>(field);
                            dto3.IsForeignKey = true;
                            dto3.DataIndex = getColumnNickName(joinTableName, field.DataIndex);
                            clms.Add(dto3);
                        }
                        break;
                    default:
                        break;
                }
            }
            return clms;
        }

        /// <summary>
        /// 获取拼接语句中列的全局唯一名,主表列不进行转换，使用原字段名
        /// </summary>
        /// <param name="joinTableName">表别名，当主表为d时不拼接，关联表则拼接生成全局唯一列名</param>
        /// <param name="dataIndex"></param>
        /// <param name="withTableName">是否携带表别名前缀，默认为false.</param>
        /// <returns></returns>
        string getColumnNickName(string joinTableName, string dataIndex, bool withTableName = false)
        {
            if (withTableName)
            {
                return string.Format("{0}`{1}{2}`", withTableName ? "`" + joinTableName + "`." : "", joinTableName == "d" ? "" : joinTableName, dataIndex);
            }
            else
            {
                return string.Format("{0}{1}{2}", withTableName ? joinTableName + "." : "", joinTableName == "d" ? "" : joinTableName, dataIndex);
            }
        }


        private SqlBuilderDto BuildGroupBySql(StatisticType statisticType, SqlBuilderDto sqlDto, List<FormFieldDto> showFields)
        {
            // 统计符号 sum avg min max
            string quesryType = statisticType.ToString();

            StringBuilder countSql = new StringBuilder(" select ");
            // 获得原始sql  from后的语句
            int start = sqlDto.originSql.IndexOf(" from ");
            string fromWhereSql = sqlDto.originSql.Substring(start);
            foreach (var item in showFields)
            {
                var dataLength = (item.DataLength.HasValue && item.DataLength.Value != 0) ? item.DataLength.ToString() : "20,2";
                //本表字段
                if (item.FormId == sqlDto.form.Id)
                {
                    var t = sqlDto.tableNickNames.Where(x => x.Value == item.FormId).FirstOrDefault();
                    if (item.DataType == 20)//数值计算字段
                    {
                        countSql.Append(" " + quesryType + "(cast(" + t.Key + ".`" + item.DataIndex + "` as DECIMAL(" + dataLength + "))) as `" + item.DataIndex + "`,");
                    }
                    else
                    {
                        countSql.Append(" " + t.Key + ".`" + item.DataIndex + "` as `" + item.DataIndex + "`,");
                    }
                }
                else//未测试
                {
                    // 非本表字段  通过计算字段的找到其被关联的字段  作为该字段的别名
                    var asName = sqlDto.newFields.Where(x => x.RelaFieldId == item.Id).FirstOrDefault();
                    var t = sqlDto.tableNickNames.Where(x => x.Value == item.FormId).FirstOrDefault();
                    if (item.DataType == 20)
                    {
                        countSql.Append(" " + quesryType + "sum(cast(" + t.Key + ".`" + item.DataIndex + "` as DECIMAL(" + dataLength + ")) as `" + asName + "`,");
                    }
                    else
                    {
                        countSql.Append(" " + t.Key + ".`" + item.DataIndex + "`  as `" + asName + "`,");
                    }
                }
            }
            sqlDto.selectSql.Clear();
            sqlDto.selectSql.Append(countSql.ToString().TrimEnd(',') + fromWhereSql);
            if (sqlDto.groupSql.Length > 0)
            {
                sqlDto.selectSql.Append(" group by " + sqlDto.groupSql.ToString().Substring(0, sqlDto.groupSql.Length - 1));
            }
            return sqlDto;
        }

        /// <summary>
        /// 各种统计计算  sum avg min max
        /// </summary>
        /// <param name="statisticType">Type of the statistic.</param>
        /// <param name="sqlDto">The SQL dto.</param>
        /// <param name="fields">The fields.</param>
        /// <param name="TenantId">The tenant identifier.</param>
        /// <returns>JObject.</returns>
        public JObject GetStatisticTypeSql(StatisticType statisticType, SqlBuilderDto sqlDto, List<FormFieldDto> fields, int? TenantId)
        {
            // 统计符号 sum avg min max
            string quesryType = statisticType.ToString();

            StringBuilder countSql = new StringBuilder(" select ");
            // 获得原始sql  from后的语句
            int start = sqlDto.originSql.IndexOf(" from ");
            string fromWhereSql = sqlDto.originSql.Substring(start);
            foreach (var item in fields)
            {
                if (item.DataType != 20) continue;//汇总字段，只取数值
                var dataLength = (item.DataLength.HasValue && item.DataLength.Value != 0) ? item.DataLength.ToString() : "20,2";
                //本表字段
                if (item.FormId == sqlDto.form.Id)
                {
                    var t = sqlDto.tableNickNames.Where(x => x.Value == item.FormId).FirstOrDefault();
                    countSql.Append(" " + quesryType + "(cast(" + t.Key + ".`" + item.DataIndex + "` as DECIMAL(" + dataLength + "))) as `" + item.DataIndex + "`,");
                }
                else
                {
                    // 非本表字段  通过计算字段的找到其被关联的字段  作为该字段的别名
                    var asName = sqlDto.newFields.Where(x => x.RelaFieldId == item.Id).FirstOrDefault();
                    var t = sqlDto.tableNickNames.Where(x => x.Value == item.FormId).FirstOrDefault();
                    countSql.Append(" " + quesryType + "(cast(" + t.Key + ".`" + item.DataIndex + "` as DECIMAL(" + dataLength + ")) as `" + asName + "`,");
                }
            }

            string sqlstr = countSql.ToString().TrimEnd(',') + fromWhereSql;
            return _dbHelperRepo.JGetBase(sqlstr, sqlDto.form.ConnectionId);
        }

        /// <summary>
        /// Enum StatisticType 统计类型枚举
        /// </summary>
        public enum StatisticType { Sum = 1, Avg = 2, Max = 3, Min = 4 }
    }


}
