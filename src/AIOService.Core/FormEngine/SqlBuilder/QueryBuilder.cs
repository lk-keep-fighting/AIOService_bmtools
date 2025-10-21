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
using AutoMapper.Mappers;
using Newtonsoft.Json.Linq;
using AIOService.Core.FormEngine.Extension;

namespace AIOService.Core.FormEngine
{
    /// <summary>
    /// 查询sql构建器，只关注字段拼接，不关注业务，如用户、视图标签等
    /// 可以支持表的查询
    /// 支持视图模式
    /// 1、对于外键列可引用外键表的其他字段显示；
    /// 支持sql模式
    /// 1、直接执行sql，返回的数据与配置的列需要匹配；
    /// 2、sql作为内嵌表，还会解析field做外键关联查询
    /// </summary>
    public class QueryBuilder
    {
        FormMgr _formMgr;
        QueryBuilderDto sql;
        QueryBuilderInput input;
        public QueryBuilder(
          FormMgr formMgr)
        {
            _formMgr = formMgr;
        }
        /// <summary>
        /// 在总入口buildSql第一行调用，用于自动补全数据
        /// 所有需要的数据都追加在QueryBuilderDto中
        /// </summary>
        void AutoFixInputData()
        {
            if (input.Select.Count == 0)
            {
                //自动补全分组列
                if (input.GroupBy.Count > 0)
                {
                    input.Select = input.GroupBy;
                    // ConvertMappingDataIndex();
                }
                else//若没有分组列，且没有指定列，则全部展示
                {
                    input.Select.AddRange(sql.form.Fields.Select(i => new SelectColumnInput() { DataIndex = i.DataIndex, NickName = i.Mapping }));
                }
            }
            // else if (input.Columns != null && input.Columns.Count > 0)
            // {
            //     // 当查询存在聚合列时，且分组列为空时，则自动追加所有列为分组列
            //     if (input.Columns.Exists(i => !string.IsNullOrEmpty(i.Fn)) && input.GroupBy.Columns.Count == 0)
            //     {
            //         foreach (var item in input.Columns)
            //         {
            //             if (!input.GroupBy.Columns.Exists(i => i.DataIndex == item.DataIndex))
            //                 input.GroupBy.Columns.Add(item);
            //         }
            //     }
            // }
        }
        /// <summary>
        /// 1、拼接sql主入口
        /// </summary>
        /// <param name="formId"></param>
        /// <param name="ids">指定的数据</param>
        /// <param name="visIds">数据标签编号，为传入的限定标签，如当前用户正在使用哪个数据标签展示数据，并在此基础上继续筛选数据</param>
        /// <param name="qryClms"></param>
        /// <param name="filters"></param>
        /// <param name="showFieldIds"></param>
        /// <param name="groupFieldIds">分组条件</param>
        /// <param name="eachFieldMethod">计算列的编号，以及计算函数名称</param>
        /// <returns></returns>
        public QueryBuilderDto Init(QueryBuilderInput _input)
        {
            input = _input;
            sql = new QueryBuilderDto(input);
            var formId = input.FormId.ToLower();
            sql.form = _formMgr.GetFormAndFields(formId);// AutoMapper.Mapper.Map<FormDto>(_formRepo.GetFormAndFieldsIgnoreFilter(formId));
            List<string> BuildFormTypes = new List<string>() { "F0", "F1" };// 可以生成sql的表单类型
            if (!BuildFormTypes.Contains(sql.form.TypeId))
            {
                sql.ColumnNameMappings = sql.form.Fields.Select(f => new ColumnNameMapping() { FieldId = f.Id, RefFieldId = f.RelaFieldId, DataIndex = f.DataIndex }).ToList();
                sql.IsOk = false;
                sql.selectSql.Clear();
                sql.selectSql.Append(sql.form.ViewSource);
                return sql;
            }
            AutoFixInputData();
            var allColumns = sql.form.Fields.Select(i => new SelectColumnInput() { DataIndex = i.DataIndex, NickName = i.Mapping }).ToList();

            // allUsedColumns.AddRange(input.GroupBy.Where(i => !allUsedColumns.Exists(c => c.DataIndex == i.DataIndex)));
            // allUsedColumns.AddRange(input.OrderBy.Select(i => new SelectColumnInput() { DataIndex = i.DataIndex }).Where(i => !allUsedColumns.Exists(c => c.DataIndex == i.DataIndex)));

            //拼接基础select语句
            AnalyzeColumnQueryString(allColumns, sql.form.Fields, null, 1, "d");
            sql.selectSql = new StringBuilder("select ");
            foreach (var item in input.Select)//只显示指定列
            {
                var select = sql.selectBuilder.selectFields.FirstOrDefault(i => i.DataIndex == item.DataIndex || i.NickName == item.NickName);
                sql.selectSql.Append(select.Result);
            }
            sql.selectSql.Remove(sql.selectSql.Length - 1, 1);
            if (sql.IsSelectSqlModel)
            {
                sql.selectSql.Clear();
                sql.joinSql.Clear();
                if (input.GroupBy != null && input.GroupBy.Count > 0)//分组查询，只查询统计列
                {
                    sql.selectSql.Append("select ");
                    foreach (var item in input.GroupBy)
                    {
                        //拼接聚合语句，如sum('d.price'),
                        sql.selectSql.Append(string.Format(" {1}(d.`{0}`) as `{0}`,", item.DataIndex, item.Fn));
                    }
                    foreach (var item in input.GroupBy)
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

            //追加前端传入的查询条件
            sql = BuildWhereSqlByFilters(input.Ids, input.Filters);
            //-----查询语句拼接完成-------//

            //为非_id主键表和_id主键表但未包含在配置的列中的添加默认数据唯一标识_id，用于前端取值
            //要指定展示的列中不包含_id
            //仅对于非group语句追加主键
            //存在聚合函数时同样不追加主键
            if (!sql.IsSelectSqlModel && (input.GroupBy.Count == 0) && !input.IsFnColumnExist)//非selectSql模式下，追加_id,selectSql自己负责所有字段返回
            {
                if (input.Select != null && input.Select.Count > 0 && !input.Select.Exists(x => x.DataIndex == "_id"))
                {
                    sql.selectSql.Append(string.Format(",d.`{0}` as _id", string.IsNullOrWhiteSpace(sql.form.PrimaryKey) ? "_id" : sql.form.PrimaryKey));
                }
                else
                {
                    // 展示全部列   判断全部列中是否有_id 字段名
                    if (!(string.IsNullOrWhiteSpace(sql.form.PrimaryKey) || sql.form.PrimaryKey == "_id") || !input.Select.Exists(x => x.DataIndex == "_id"))
                    {
                        sql.selectSql.Append(string.Format(",d.`{0}` as _id", string.IsNullOrWhiteSpace(sql.form.PrimaryKey) ? "_id" : sql.form.PrimaryKey));
                    }
                }
            }
            sql.selectSql.Append(string.Format(" from {0} as d", sql.form.SqlTableName));
            sql.selectSql.Append(sql.joinSql);
            sql.selectSql.Append(sql.whereSql);
            sql.originSql = sql.selectSql.ToString();
            sql.selectSql.Append(sql.groupByBuilder.Result);
            return sql;
        }
        QueryBuilderDto AnalyzeColumnQueryString(List<SelectColumnInput> allUsedColumns, List<FormFieldDto> fields, FormFieldDto curField, int depth, string joinTableName = null)
        {
            // 多字段拼接用
            // List<ColumnBuilder> mutiNameFields = curField != null ? curField.mutiShowColumns : null;
            foreach (var item in allUsedColumns)
            {
                if (item.DataIndex.ToLower().EndsWith("_key")) continue;
                var field = fields.FindByDataIndexOrMapping(item.DataIndex);//fields.FirstOrDefault(i => i.DataIndex == item.DataIndex);
                var fullClmName = field.DataIndex;
                var clmBuilder = new ColumnBuilder();
                clmBuilder.NickName = item.DataIndex;
                switch (field.RelaType)
                {
                    case "0"://直接显示列
                        fullClmName = getFullColumnName(joinTableName, field.DataIndex);
                        clmBuilder.FullTableName = joinTableName;
                        clmBuilder.DataIndex = field.DataIndex;
                        clmBuilder.Type = field.Type;
                        clmBuilder.DataLength = field.DataLength.HasValue ? field.DataLength.Value : 20;
                        if (curField != null)// && input.Columns.Exists(i => i.DataIndex == curField.DataIndex))//在递归引用时，判断是否为显示列
                        {
                            clmBuilder.Fn = item.Fn;
                            curField.MutiColumnBuilder.ColumnBuilders.Add(clmBuilder);
                            // sql.selectSql.Append(clmBuilder.Result);
                            // sql.selectBuilder.selectFields.Add(clmBuilder);
                        }
                        else
                        {
                            var isSelect = true; //input.Columns.Exists(i => i.DataIndex == field.DataIndex);
                            if (field.Type == "subList") isSelect = false;//subList列无法直接查询，需要查询后，在外部统一追加
                            if (isSelect)
                            {
                                clmBuilder.Fn = item.Fn;
                                // 若查询时未指定NickName，则取这里生成的NickName，否则取传入的NickName

                                clmBuilder.NickName = item.NickName;
                                // if (!string.IsNullOrEmpty(item.Fn) && curField != null && curField.DataIndex == item.NickName) clmBuilder.NickName = item.NickName + "-" + item.Fn;
                                sql.selectSql.Append(clmBuilder.Result);
                                sql.selectBuilder.selectFields.Add(clmBuilder);
                            }
                        }
                        sql.ColumnNameMappings.Add(new ColumnNameMapping(field.Id, field.DataIndex, fullClmName));
                        break;
                    case "1"://外键列，需要关联查询
                        var relaFieldIds = field.RelaNameFieldIds.Split(',').ToList();
                        if (relaFieldIds.Contains(field.Id)) throw new Exception(string.Format("在【{0}】编号[{1}]发现字段【{2}】循环引用自己", sql.form.Name, sql.form.Id, field.Name));
                        var relaFields = _formMgr.GetFields(relaFieldIds);
                        relaFields.Sort((x, y) => relaFieldIds.FindIndex(id => id == x.Id) - relaFieldIds.FindIndex(id => id == y.Id));//按照选择的列顺序显示
                        if (relaFields.Count == 0) break;//关联展示字段被删除，不展示内容
                        var relaForm = _formMgr.GetForm(relaFields[0].FormId);
                        var jointn = string.Format("{0}_{1}", getFullColumnName(joinTableName, field.DataIndex), relaForm.TableName);
                        if (input.GroupBy.Count == 0 && depth == 1 && input.Select.Exists(i => i.DataIndex == field.DataIndex))
                        {
                            sql.selectSql.Append(string.Format("{0} as `{1}_key`,", getFullColumnName(joinTableName, field.DataIndex, true), getFullColumnName(joinTableName, field.DataIndex)));//保留外键显示，用key做后缀
                        }
                        var filedJoinIndex = sql.IsSelectSqlModel ? field.DataIndex + "_key" : field.DataIndex;
                        var joinSql = string.Format(" left join {0} as `{1}` on `{3}`.`{2}`=`{1}`.`{4}` ", relaForm.SqlTableName, jointn, filedJoinIndex, joinTableName, string.IsNullOrWhiteSpace(relaForm.PrimaryKey) ? "_id" : relaForm.PrimaryKey);
                        if (!sql.tableNickNames.ContainsKey(jointn))
                        {
                            sql.joinSql.Append(joinSql);
                            sql.joinSqlDic.Add(joinSql, relaForm.Id);
                            JoinDto jDto = new JoinDto();
                            jDto.MainTable = joinTableName;
                            jDto.MainTableColumn = sql.form.PrimaryKey;
                            jDto.JoinTable = relaForm.SqlTableName;
                            jDto.JointColumn = relaForm.PrimaryKey;
                            sql.JoinDtos.Add(jDto.ToString(), jDto);
                            sql.tableNickNames.Add(jointn, relaForm.Id);
                            sql.foreignTableNickNames.Add(jointn, field.Id);
                        }
                        var relaColumns = relaFields.Select(i => new SelectColumnInput() { DataIndex = i.DataIndex, Fn = item.Fn, NickName = field.DataIndex }).ToList();
                        if (depth > 1)
                            AnalyzeColumnQueryString(relaColumns, relaFields, curField, depth + 1, jointn);
                        else
                            AnalyzeColumnQueryString(relaColumns, relaFields, field, depth + 1, jointn);

                        if (depth == 1)//&& (input.Columns.Exists(i => i.DataIndex == field.DataIndex) || (curField != null && input.Columns.Exists(i => i.DataIndex == curField.DataIndex))))
                        {
                            sql.ColumnNameMappings.Add(new ColumnNameMapping(field.Id, field.DataIndex, fullClmName));
                            field.MutiColumnBuilder.DataIndex = field.DataIndex;
                            field.MutiColumnBuilder.NickName = item.NickName;
                            sql.selectSql.Append(field.MutiColumnBuilder.Result);
                            sql.selectBuilder.selectFields.Add(field.MutiColumnBuilder);
                        }
                        break;
                    case "2"://关联字段，需要关联查询
                        var relaFieldIds2 = field.RelaNameFieldIds.Split(',').ToList();
                        if (relaFieldIds2.Contains(field.Id)) throw new Exception(string.Format("在【{0}】编号[{1}]发现字段【{2}】循环引用自己", sql.form.Name, sql.form.Id, field.Name));
                        var relaFields2 = _formMgr.GetFields(relaFieldIds2);
                        relaFields2.Sort((x, y) => relaFieldIds2.FindIndex(id => id == x.Id) - relaFieldIds2.FindIndex(id => id == y.Id));//按照选择的列顺序显示
                        var relaForm2 = _formMgr.GetForm(relaFields2[0].FormId);
                        var relaField = _formMgr.GetField(field.RelaFieldId);
                        var jointn2 = string.Format("{0}_{1}", getFullColumnName(joinTableName, field.DataIndex), relaForm2.TableName);
                        var joinSql2 = string.Format(" left join {0} as `{1}` on `{3}`.`{2}`=`{1}`.`{4}` ", relaForm2.SqlTableName, jointn2, relaField.DataIndex, joinTableName, string.IsNullOrWhiteSpace(relaForm2.PrimaryKey) ? "_id" : relaForm2.PrimaryKey);
                        if (!sql.tableNickNames.ContainsKey(jointn2))
                        {
                            sql.joinSql.Append(joinSql2);
                            sql.joinSqlDic.Add(jointn2, relaForm2.Id);
                            sql.tableNickNames.Add(jointn2, relaForm2.Id);
                            sql.foreignTableNickNames.Add(jointn2, field.Id);
                        }
                        var relaColumns2 = relaFields2.Select(i => new SelectColumnInput() { DataIndex = i.DataIndex, Fn = item.Fn }).ToList();
                        if (depth > 1)
                            AnalyzeColumnQueryString(relaColumns2, relaFields2, curField, depth + 1, jointn2);
                        else
                            AnalyzeColumnQueryString(relaColumns2, relaFields2, field, depth + 1, jointn2);
                        if (depth == 1)// && (input.Columns.Exists(i => i.DataIndex == field.DataIndex) || (curField != null && input.Columns.Exists(i => i.DataIndex == curField.DataIndex))))
                        {
                            sql.ColumnNameMappings.Add(new ColumnNameMapping(field.Id, field.DataIndex, fullClmName));
                            field.MutiColumnBuilder.DataIndex = field.DataIndex;
                            field.MutiColumnBuilder.NickName = item.NickName;
                            sql.selectSql.Append(field.MutiColumnBuilder.Result);
                            sql.selectBuilder.selectFields.Add(field.MutiColumnBuilder);
                        }
                        break;
                    default:
                        break;
                }
            }
            return sql;
        }
        /// <summary>
        /// 拼接带筛选条件的查询sql
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="formId"></param>
        /// <param name="filters"></param>
        /// <returns></returns>
        QueryBuilderDto BuildWhereSqlByFilters(List<string> ids, List<FilterInput> filters)
        {
            if (filters == null)
            {
                return sql;
            }
            // 拼接普通查询条件
            foreach (var item in filters)
            {
                var result = GetFilterBuilderByInput(item);
                if (result != null)
                    sql.whereSqlBuilder.FilterBuilders.Add(result);
            }
            // 拼接主键条件，and查询，可用于指定id+筛选条件用来判断是否有数据权限
            if (ids != null && ids.Count > 0)
            {
                var result = GetFilterBuilderByIds(sql, ids);
                if (result != null)
                    sql.whereSqlBuilder.FilterBuilders.Add(result);
            }
            return sql;
        }

        FilterBuilder GetFilterBuilderByInput(FilterInput filterInput)
        {
            var formId = input.FormId;
            var builder = new FilterBuilder() { Type = filterInput.Type };
            List<string> KeyList;
            // 如果存在子条件，则解析子条件数组，本级其他属性，除了type不会有值
            if (filterInput.SubFilters != null && filterInput.SubFilters.Count > 0)
            {
                foreach (var item in filterInput.SubFilters)
                {
                    var result = GetFilterBuilderByInput(item);
                    if (result != null)
                        builder.SubFilterBuilder.Add(result);
                }
                return builder;
            }
            StringBuilder whereStr = new StringBuilder();
            var dataIndex = filterInput.DataIndex;
            var isKey = filterInput.IsKey;//外键列是否根据本表字段直接查询
            if (dataIndex.ToLower().EndsWith("_key"))
            {
                isKey = true;
                dataIndex = dataIndex.Substring(0, dataIndex.Length - 4);
            }
            var field = sql.form.Fields.FindByDataIndexOrMapping(dataIndex);//sql.form.Fields.FirstOrDefault(f => f.DataIndex == dataIndex);
            // if (field == null) field = sql.form.Fields.FirstOrDefault(f => f.Mapping == dataIndex);
            if (field == null) { field = AutoMapper.Mapper.Map<FormFieldDto>(_formMgr.FormFieldRepo.FirstOrDefault(f => f.FormId == formId && f.DataIndex == dataIndex)); }
            if (field == null) throw new Exception(string.Format("筛选列【{0}】不存在", dataIndex));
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
            string filedNickName = string.Format(" `d`.`{0}`", field.DataIndex);
            string fieldQuerySql = string.Empty;

            switch (filterInput.Method)
            {
                case "in":
                case "not-in":
                case "like":
                case "not-like":
                case "=":
                case "<>":
                case "btw":
                case "not-btw":
                case ">":
                case ">=":
                case "<":
                case "<=":
                default:
                    if (isKey || field.RelaType == "0" || sql.IsSelectSqlModel)
                    {
                        fieldQuerySql = MethodToSql(filedNickName, filterInput.Method, filterInput.Values, isValueNeedQuote(field.DataType)); ;
                        whereStr.AppendFormat(fieldQuerySql);
                    }
                    else
                    {
                        var relaNameFieldIds = field.RelaNameFieldIds.Split(",");
                        var relaFields = _formMgr.GetFields(relaNameFieldIds.ToList());
                        whereStr.Append("(");
                        foreach (var item in relaFields)
                        {
                            filedNickName = string.Format(" `{0}`.`{1}`", joinTableNickName, item.DataIndex);
                            fieldQuerySql = MethodToSql(filedNickName, filterInput.Method, filterInput.Values, isValueNeedQuote(item.DataType));
                            whereStr.AppendFormat(fieldQuerySql + " or ");
                        }
                        whereStr.Remove(whereStr.Length - 4, 3).Append(")");
                    }
                    break;
            }
            builder.SqlFormatter = new SqlFormatter(whereStr.ToString(), null);
            return builder;

        }

        FilterBuilder GetFilterBuilderByIds(QueryBuilderDto sql, List<string> ids)
        {
            if (ids != null && ids.Count > 0)
            {
                StringBuilder idstr = new StringBuilder();
                foreach (var item in ids)
                {
                    idstr.AppendFormat("'{0}',", item);
                }
                idstr.Remove(idstr.Length - 1, 1);
                SqlFormatter sqlFormatter = new SqlFormatter();
                sqlFormatter.FormatString = " d.{0} in ({1})";
                sqlFormatter.FormatArgs.Add(string.IsNullOrEmpty(sql.form.PrimaryKey) ? "_id" : sql.form.PrimaryKey);
                sqlFormatter.FormatArgs.Add(idstr.ToString());
                return new FilterBuilder() { Type = "and", SqlFormatter = sqlFormatter };
            }
            else return null;
        }
        /// <summary>
        /// 构建统计数据行数的sql，默认Init()不会构建
        /// </summary>
        /// <returns></returns>
        public string BuildCountSql()
        {
            sql.countSql.Clear();
            if (sql.groupByBuilder.groupByInput.Count > 0 || sql.IsSelectSqlModel)///包含group by 语句，获取分组后的数据行数
            {
                var selectSql = sql.selectSql.ToString();
                sql.countSql.Append("select count(*) as cnt from (" + selectSql + ") d");
                return sql.countSql.ToString();
            }
            else
            {
                int index = sql.originSql.IndexOf(" from ");
                sql.countSql.Append("select count(*) as cnt ");
                sql.countSql.Append(sql.originSql.Substring(index));
                return sql.countSql.ToString();
            }
        }
        /// <summary>
        /// 获取数据行数，会自动调用BuildCountSql构建统计sql
        /// </summary>
        /// <returns>数据行数</returns>
        public int GetDataCount()
        {
            //LK整改简化查询语句
            BuildCountSql();
            var result = _formMgr.FormRepo.JGetBase(sql.countSql.ToString(), sql.form.ConnectionId);
            int count = Int32.Parse(result["cnt"].ToString());
            return count;
        }
        /// <summary>
        /// field.dataType:10-文本，20-数字，30-时间，31-日期，100-系统字段，默认追加值，不可编辑
        /// </summary>
        bool isValueNeedQuote(int fieldDataType)
        {
            switch (fieldDataType)
            {
                case 20:
                    return false;
                default:
                    return true;
            }
        }
        string MethodToSql(string dataIndex, string method, List<string> values, bool isValueNeedQuote = true)
        {
            switch (method)
            {
                case "btw":
                case "not-btw":
                    string notBtw = method == "not-btw" ? "not" : "";
                    if (isValueNeedQuote)
                        return string.Format(" {0} {1} between '{2}' and '{3}' ", dataIndex, notBtw, values[0], values[1]);
                    else
                        return string.Format(" {0} {1} between {2} and {3} ", dataIndex, notBtw, values[0], values[1]);
                case "like":
                case "not-like":
                    string notLike = method == "not-like" ? " not " : "";
                    if (isValueNeedQuote)
                    {
                        var likeStr = string.Join("' or '", values);
                        return string.Format(" {0} {1} like '%{2}%' ", dataIndex, notLike, likeStr);
                    }
                    else
                    {
                        var likeStr = string.Join(" or ", values);
                        return string.Format(" {0} {1} like {2} ", dataIndex, notLike, likeStr);
                    }
                case "in":
                case "not-in":
                    string notIn = method == "not-in" ? " not " : "";
                    if (isValueNeedQuote)
                    {
                        var inStr = string.Join("','", values);
                        return string.Format(" {0} {1} in ('{2}')", dataIndex, notIn, inStr);
                    }
                    else
                    {
                        var inStr = string.Join(",", values);
                        return string.Format(" {0} {1} in ({2})", dataIndex, notIn, inStr);
                    }

                case "=":
                case "<>":
                case ">":
                case ">=":
                case "<":
                case "<=":
                default:
                    if (isValueNeedQuote)
                        return string.Format(" {0} {1}'{2}' ", dataIndex, method, values[0]);
                    else
                        return string.Format(" {0} {1}{2} ", dataIndex, method, values[0]);
            }
        }
        /// <summary>
        /// 获取分页sql
        /// </summary>
        /// <param name="currentPage">当前页</param>
        /// <param name="pageSize">页大小，默认10，设置为0时不分页</param>
        /// <returns></returns>
        public string BuildPageSql(int currentPage, int pageSize = 10)
        {
            var FormId = input.FormId;
            var orderClms = input.OrderBy;
            string Key = "";
            if (orderClms == null || orderClms.Count == 0)
            {
                if (input.GroupBy.Count == 0 && !input.IsFnColumnExist && !sql.IsSelectSqlModel)
                {
                    var firstField = sql.selectBuilder.selectFields[0];
                    if (firstField is MutiColumnBuilder)
                    {
                        MutiColumnBuilder mutiField = (MutiColumnBuilder)firstField;
                        ColumnBuilder firstColumn = mutiField.ColumnBuilders[0];// 关联列，只需要对关联的第一列进行排序
                        sql.orderSql.AppendFormat("{0}.{1} {2},", firstColumn.FullTableName, firstColumn.DataIndex, "asc");
                        // foreach (var item in mutiField.ColumnBuilders)
                        // {
                        //     sql.orderSql.AppendFormat("{0}.{1} {2},", item.FullTableName, item.DataIndex, "asc");
                        // }
                    }
                    else
                        sql.orderSql.AppendFormat("{0}.{1} {2},", firstField.FullTableName, firstField.DataIndex, "asc");
                }
            }
            if (orderClms != null && orderClms.Count != 0)
            {
                foreach (var item in orderClms)
                {
                    // var field = sql.form.Fields.FindByDataIndexOrMapping(item.DataIndex);// _formFieldRepo.FirstOrDefault(i => i.FormId == input.FormId && i.DataIndex == item.DataIndex);
                    // if ((field.RelaType ?? "").Trim() != "0" && (field.RelaType ?? "").Trim() != "3")// && sql.foreignKeyRelaClm.Keys.Contains(field.Id))
                    // {
                    //     Key = sql.foreignKeyRelaClm[field.Id][0];
                    // }
                    // else
                    // {
                    //     Key = "d." + field.DataIndex;
                    // }

                    // sql.orderSql.AppendFormat("{0} {1},", Key, item.Desc ? "desc" : "asc");
                    var field = sql.selectBuilder.selectFields.Find(i => i.DataIndex == item.DataIndex);
                    if (field == null) field = sql.selectBuilder.selectFields.Find(i => i.NickName == item.DataIndex);
                    if (field is MutiColumnBuilder)
                    {
                        MutiColumnBuilder mutiField = (MutiColumnBuilder)field;
                        ColumnBuilder firstColumn = mutiField.ColumnBuilders[0];// 关联列，只需要对关联的第一列进行排序
                        sql.orderSql.AppendFormat("{0}.{1} {2},", firstColumn.FullTableName, firstColumn.DataIndex, "asc");
                        // foreach (var mutiItem in mutiField.ColumnBuilders)
                        // {
                        //     sql.orderSql.AppendFormat("{0}.{1} {2},", mutiItem.FullTableName, mutiItem.DataIndex, item.Desc ? "desc" : "asc");
                        // }
                    }
                    else
                        sql.orderSql.AppendFormat("{0}.{1} {2},", field.FullTableName, field.DataIndex, item.Desc ? "desc" : "asc");
                }
            }
            if (sql.orderSql.Length > 0)//拼接过语句
                sql.orderSql.Remove(sql.orderSql.Length - 1, 1);
            //为指定排序列，此处处理自动追加排序列
            // if (sql.orderSql.Length == 0)
            // {
            //     //没有指定聚合列，同时查询列中也没有聚合函数,selectSql模式不会解析列，所以无法通过解析列追加自动排序字段
            //     if (input.GroupBy.Count == 0 && !input.IsFnColumnExist && !sql.IsSelectSqlModel)
            //     {
            //         var firstSelectedField = sql.selectBuilder.selectFields[0];
            //         sql.orderSql.Append($" {firstSelectedField.FullTableName}.`{firstSelectedField.DataIndex}` ");//查询无筛选条件，按照配置的筛选条件
            //     }
            // }
            // else
            // {
            //     sql.orderSql.Remove(sql.orderSql.Length - 1, 1);
            // }
            if (sql.orderSql.Length > 0)
            {
                var lastSql = sql.selectSql.ToString().Remove(0, 6);
                int startNum = pageSize == 0 ? 0 : pageSize * (currentPage - 1) + 1;
                sql.selectSql.Clear();
                if (pageSize != 0)
                    sql.selectSql.AppendFormat(@"select {0} order by {1} limit {2},{3}", lastSql.Remove(0, 1), sql.orderSql.ToString(), startNum - 1, pageSize);
                else
                    sql.selectSql.AppendFormat(@"select {0} order by {1}", lastSql.Remove(0, 1), sql.orderSql.ToString());
            }
            else
            {
                var lastSql = sql.selectSql.ToString().Remove(0, 6);
                int startNum = pageSize == 0 ? 0 : pageSize * (currentPage - 1) + 1;
                sql.selectSql.Clear();
                if (pageSize != 0)
                    sql.selectSql.AppendFormat(@"select {0} limit {1},{2}", lastSql.Remove(0, 1), startNum - 1, pageSize);
                else
                    sql.selectSql.AppendFormat(@"select {0} ", lastSql.Remove(0, 1));
            }
            return sql.selectSql.ToString();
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
        // public QueryBuilderDto BuildSyncSql(string formId, List<QryColumn> qryClms, int pageSize, List<FilterDto> filters)
        // {
        //     QueryBuilderDto sql = new QueryBuilderDto();
        //     sql.form = AutoMapper.Mapper.Map<FormDto>(_formRepo.GetAllIncluding(i => i.FormFields).FirstOrDefault(i => i.Id == formId));
        //     sql.tableNickNames.Add("d", formId);
        //     List<string> StatisticalColumn = new List<string>();
        //     sql = BuildSelectJoinGroupCountSql(sql, sql.form.Id, sql.form.Fields, null, 1, "d");
        //     sql.selectSql.Remove(sql.selectSql.Length - 1, 1);
        //     //----原始sql拼接完成---//

        //     sql = BuildQuerySql(sql, formId, null, qryClms, "and");
        //     foreach (var item in filters)
        //     {
        //         sql = BuildQuerySql(sql, formId, null, item.ColumnList, item.Type);
        //     }

        //     //-----查询语句拼接完成-------//
        //     //为非_id主键表添加默认数据唯一标识_id
        //     if (!(string.IsNullOrEmpty(sql.form.PrimaryKey) || sql.form.PrimaryKey == "_id"))
        //     {
        //         sql.selectSql.Append(string.Format(",d.{0} as _id", sql.form.PrimaryKey));
        //     }
        //     sql.whereSql.AppendFormat(" and d._ts>{0} order by d._ts", string.IsNullOrEmpty(qryClms[0].timeStamp) ? "0" : qryClms[0].timeStamp);
        //     sql.selectSql.Remove(0, 6);
        //     sql.selectSql.Insert(0, string.Format("select top {0} cast(d._ts as UNSIGNED) as `timestamp`,", pageSize));
        //     sql.selectSql.Append(string.Format(" from {0} as d", sql.form.SqlTableName));
        //     sql.selectSql.Append(sql.joinSql);
        //     sql.selectSql.Append(sql.whereSql);

        //     return sql;
        // }
        // /// <summary>
        /// 获取拼接语句中列的全局唯一名,主表列不进行转换，使用原字段名
        /// </summary>
        /// <param name="joinTableName">表别名，当主表为d时不拼接，关联表则拼接生成全局唯一列名</param>
        /// <param name="dataIndex"></param>
        /// <param name="withTableName">是否携带表别名前缀，默认为false.</param>
        /// <returns></returns>
        string getFullColumnName(string joinTableName, string dataIndex, bool withTableName = false)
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

        /// <summary>
        /// 各种统计计算  sum avg min max
        /// </summary>
        /// <param name="statisticType">Type of the statistic.</param>
        /// <param name="sql">The SQL dto.</param>
        /// <param name="fields">The fields.</param>
        /// <param name="TenantId">The tenant identifier.</param>
        /// <returns>JObject.</returns>
        public string GetIndexesSql(List<SelectColumnInput> indexes)
        {
            var fields = sql.form.Fields;
            StringBuilder countSql = new StringBuilder(" select ");
            // 获得原始sql  from后的语句
            int start = sql.originSql.IndexOf(" from ");
            string fromWhereSql = sql.originSql.Substring(start);
            foreach (var idx in indexes)
            {
                var item = fields.Find(i => i.DataIndex == idx.DataIndex);
                // if (item.DataType != 20) continue;//汇总字段，只取数值
                var dataLength = (item.DataLength.HasValue && item.DataLength.Value != 0) ? item.DataLength.ToString() : "20,2";

                //本表字段
                if (item.FormId == sql.form.Id)
                {
                    var t = sql.tableNickNames.Where(x => x.Value == item.FormId).FirstOrDefault();
                    var nickName = string.IsNullOrEmpty(idx.NickName) ? item.DataIndex : idx.NickName;
                    countSql.Append(" " + idx.Fn + "(cast(d.`" + item.DataIndex + "` as DECIMAL(" + dataLength + "))) as `" + nickName + "`,");
                }
                else
                {
                    // 非本表字段  通过计算字段的找到其被关联的字段  作为该字段的别名
                    var asName = sql.ColumnNameMappings.Where(x => x.RefFieldId == item.Id).FirstOrDefault();
                    var nickName = string.IsNullOrEmpty(idx.NickName) ? asName.DataIndex : idx.NickName;
                    var t = sql.tableNickNames.Where(x => x.Value == item.FormId).FirstOrDefault();
                    countSql.Append(" " + idx.Fn + "(cast(" + t.Key + ".`" + item.DataIndex + "` as DECIMAL(" + dataLength + ")) as `" + asName.DataIndex + "`,");
                }
            }

            string sqlstr = countSql.ToString().TrimEnd(',') + fromWhereSql;
            return sqlstr;
            // return _formRepo.JGet(sqlstr, null);
        }

        /// <summary>
        /// Enum StatisticType 统计类型枚举
        /// </summary>
        public enum StatisticType { Sum = 1, Avg = 2, Max = 3, Min = 4 }
    }


}
