using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using Abp.UI;
using AIOService.Authorization;
using AIOService.Authorization.Users;
using AIOService.Base;
using AIOService.BusinessModelStore.BusinessModels;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.IRepositories;
using AutoMapper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AIOService.Core.FormEngine
{
    /// <summary>
    /// 数据筛选器，输入筛选条件与数据编号，可得到筛选后的数据集或数量
    /// 可用于数据筛选查询及数据鉴权，传入数据编号与筛选条件（权限筛选）后数据条数为0则无权限，得到的结果集为符合权限的数据
    /// </summary>
    public class DataFilter : AIOServiceCoreModule
    {
        IFormRepository _formRepo;
        IRepository<FormField, string> _formFieldRepo;
        IFormDataRepository _formDataRepo;
        FormMgr _formMgr;
        IFormVisibilityRepository _formVisRepo;
        IFormUserRoleRepository _teamUsers;
        IDbHelperRepository _dbHelperRepo;
        public DataFilter(
             IDbHelperRepository dbHelperRepo,
            IFormRepository formRepo,
           IRepository<FormField, string> formFieldRepo,
            IFormDataRepository formDataRepo,
               FormMgr formMgr,
                IFormVisibilityRepository formVisRepo,
                IFormUserRoleRepository teamUsers
               )
        {
            _dbHelperRepo = dbHelperRepo;
            _formRepo = formRepo;
            _formFieldRepo = formFieldRepo;
            _formDataRepo = formDataRepo;
            _formMgr = formMgr;
            _formVisRepo = formVisRepo;
            _teamUsers = teamUsers;
        }
        SqlBuilder GetASqlBuilderInstance()
        {
            return new SqlBuilder(_dbHelperRepo, _formVisRepo, _teamUsers, _formMgr);
        }

        /// <summary>
        /// 查询显示列
        /// </summary>
        /// <param name="formId"></param>
        /// <returns></returns>
        public List<FormFieldDto> QueryDisplayField(string formId)
        {
            SqlBuilder _sqlBuilder = GetASqlBuilderInstance();
            return _sqlBuilder.GetDisplayFields(formId);
        }

        /// <summary>
        /// 筛选数据，不分页
        /// 若在ids中传入数据编号则会作为条件追加，可用于判断数据是否符合筛选条件
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public List<JObject> FilterData(DataFilterDto input, AuthInfoDto auth)
        {
            SqlBuilder _sqlBuilder = GetASqlBuilderInstance();
            var sqlDto = _sqlBuilder.BuildSql(input.FormId, input.Ids, input.VisIds, input.ColumnList, input.Filters, auth);
            try
            {
                var list = _formDataRepo.GetDatasFromSql(sqlDto.selectSql.ToString(), auth.TenantId);
                return new List<JObject>(list);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(901, "获取全量数据出错！" + ex.Message, string.Format("拼接语句如下：" + sqlDto.selectSql.ToString()));
            }
        }
        /// <summary>
        /// 获取筛选后的数据行数
        /// 若在ids中传入数据编号则会作为条件追加，可用于判断数据是否符合筛选条件，从而进行权限管理，用于数据鉴权
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public int CountFilterData(DataFilterDto input, AuthInfoDto auth)
        {
            SqlBuilder _sqlBuilder = GetASqlBuilderInstance();
            var sqlDto = _sqlBuilder.BuildSql(input.FormId, input.Ids, input.VisIds, input.ColumnList, input.Filters, auth);
            try
            {
                int count = _sqlBuilder.GetDataCount(sqlDto, auth.TenantId);
                return count;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(901, "查询数量出错！" + ex.Message, string.Format("拼接语句如下：" + sqlDto.selectSql.ToString()));
            }
        }
        /// <summary>
        /// 获取筛选后的数据行数
        /// 若在ids中传入数据编号则会作为条件追加，可用于判断数据是否符合筛选条件，从而进行权限管理，用于数据鉴权
        /// </summary>
        /// <param name="input"></param>
        /// <param name="auth"></param>
        /// <returns></returns>
        public int CountData(QryFormDataInput input, AuthInfoDto auth)
        {
            SqlBuilder _sqlBuilder = GetASqlBuilderInstance();
            var sqlDto = _sqlBuilder.BuildSql(input.FormId, input.Ids, input.VisIds, input.ColumnList, input.Filters, auth, input.ShowFieldIds, input.GroupFieldIds);
            try
            {
                int count = _sqlBuilder.GetDataCount(sqlDto, auth.TenantId);
                return count;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(901, "查询数量出错！" + ex.Message, string.Format("拼接语句如下：" + sqlDto.selectSql.ToString()));
            }
        }
        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="input"></param>
        /// <param name="userId"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        public PagedResultWithStatisticsDto<JObject> Query(QryFormDataInput input, AuthInfoDto auth)
        {
            SqlBuilder _sqlBuilder = GetASqlBuilderInstance();
            var form = _formMgr.GetForm(input.FormId);
            if (form.TypeId.ToLower() == FormType.f4)  //存储过程返回查询
            {
                string UserVisIds = string.Empty;
                string InputStr = string.Empty;
                if (input.VisIds != null)
                {
                    foreach (int vId in input.VisIds)
                        UserVisIds += vId + ",";
                    if (!string.IsNullOrEmpty(UserVisIds)) UserVisIds = UserVisIds.Substring(0, UserVisIds.Length - 1);
                }
                if (input.InputStr != null)
                {
                    foreach (var str in input.InputStr)
                        InputStr += str + "§";
                    if (!string.IsNullOrEmpty(InputStr)) InputStr = InputStr.Substring(0, InputStr.Length - 1);
                }
                else///微信端查询，默认把第一列作为筛选条件，当存储过程查询时，把获取到的查询条件传到存储过程自定义处理
                {
                    if (input.ColumnList != null && input.ColumnList.Count > 0 && input.ColumnList[0].Value.Count > 0) { InputStr = input.ColumnList[0].Value[0]; }
                }
                int DataSum = 0;
                var list = _formRepo.FormProcSelect(form.TableName.Trim(), input.FormId, input.Ids == null ? "" : input.Ids[0] ?? "", UserVisIds, InputStr, input.PageNumber, input.PageSize, 0, "查询", auth.UserId, auth.TenantId.Value, out DataSum);
                return new PagedResultWithStatisticsDto<JObject>(DataSum, list);
            }
            else
            {
                var sqlDto = _sqlBuilder.BuildSql(input.FormId, input.Ids, input.VisIds, input.ColumnList, input.Filters, auth, input.ShowFieldIds, input.GroupFieldIds, input.EachFieldMethod);
                try
                {
                    sqlDto = _sqlBuilder.BuildCountSql(sqlDto);
                    int count = _sqlBuilder.GetDataCount(sqlDto, auth.TenantId);
                    sqlDto = _sqlBuilder.BuildPageSql(sqlDto, input.VisIds, input.FormId, input.ColumnList, count, input.PageSize, input.PageNumber, auth);
                    var list = input.IsReturnItems ? _dbHelperRepo.JGetAllBase(sqlDto.selectSql.ToString(), form.ConnectionId) : null;
                    var formFields = _formMgr.GetFieldsByFormId(input.FormId);


                    PagedResultWithStatisticsDto<JObject> pagedResultWithStatisticsDto = new PagedResultWithStatisticsDto<JObject>(count, list);
                    //数字列  统计 处理
                    List<FormFieldDto> countField = new List<FormFieldDto>();
                    ///特殊字段类型补充数据
                    foreach (var field in formFields)
                    {
                        if (input.IsReturnDetail)
                        {
                            switch (field.Type)
                            {
                                case "sublist":
                                    //if (input.Ids != null && input.Ids.Count > 0)//指定id查询时才返回子列表，防止大量查询时效率过低
                                    //{

                                    QryFormDataInput dto1 = new QryFormDataInput();
                                    dto1.FormId = field.RelaFormId;
                                    dto1.ColumnList = new List<QryColumn>();
                                    var relaTableKey = "_id";//默认为主表的主键
                                    if (!string.IsNullOrEmpty(field.SubFormFieldId))
                                    {
                                        relaTableKey = _formFieldRepo.FirstOrDefault(field.SubFormFieldId)?.DataIndex;
                                    }
                                    for (int i = 0; i < list.Count; i++)
                                    {
                                        dto1.ColumnList.Clear();
                                        dto1.PageNumber = 1;
                                        dto1.PageSize = 2000;
                                        if (field.RelaPageSize.HasValue) dto1.PageSize = field.RelaPageSize.Value;
                                        dto1.ColumnList.Add(new QryColumn() { Id = field.RelaFieldId, QryType = FilterTypes.Id, Value = new List<string>() { list[i][relaTableKey].ToString() } });
                                        var sublist = Query(dto1, auth);
                                        var jobj = new JObject();
                                        list[i].Add(field.DataIndex, new JArray(sublist.Items));
                                    }
                                    //}
                                    break;
                                case "tags":
                                    DataFilterDto tagDto = new DataFilterDto();
                                    tagDto.FormId = field.RelaFormId;
                                    tagDto.ColumnList = new List<QryColumn>();
                                    for (int i = 0; i < list.Count; i++)
                                    {
                                        var ids = new List<string>();
                                        ids.Add(list[i]["_id"].ToString());
                                        tagDto.ColumnList.Add(new QryColumn() { Id = field.RelaFieldId, QryType = FilterTypes.Id, Value = ids });
                                        var sublist = FilterData(tagDto, auth);
                                        var jobj = new JObject();
                                        list[i].Add(field.DataIndex, new JArray(sublist));
                                    }
                                    break;
                                case "subCnt":
                                    DataFilterDto dto2 = new DataFilterDto();
                                    dto2.FormId = field.RelaFormId;
                                    for (int i = 0; i < list.Count; i++)
                                    {
                                        var ids = new List<string>();
                                        ids.Add(list[i]["_id"].ToString());
                                        dto2.ColumnList = new List<QryColumn>();
                                        dto2.ColumnList.Add(new QryColumn() { Id = field.RelaFieldId, QryType = FilterTypes.Id, Value = ids });
                                        var subcnt = CountFilterData(dto2, auth);
                                        var jobj = new JObject();
                                        list[i].Add(field.DataIndex, subcnt);
                                    }
                                    break;
                                default:
                                    break;
                            }

                        }

                        //若指定了查询列，则从查询列中找到数字列进行统计
                        if (input.ShowFieldIds != null && input.ShowFieldIds.Count > 0 && field.DataType == 20)
                        {
                            if (input.ShowFieldIds.Exists(i => i == field.Id))
                                countField.Add(field);
                        }
                        else
                        {
                            if (field.DataType == 20)
                            {
                                countField.Add(field);
                            }
                        }
                    }
                    if (countField.Count > 0)
                    {
                        if (input.ReturnIndexes.Contains("sum"))
                            pagedResultWithStatisticsDto.Sum = _sqlBuilder.GetStatisticTypeSql(SqlBuilder.StatisticType.Sum, sqlDto, countField, auth.TenantId);
                        if (input.ReturnIndexes.Contains("avg"))
                            pagedResultWithStatisticsDto.Avg = _sqlBuilder.GetStatisticTypeSql(SqlBuilder.StatisticType.Avg, sqlDto, countField, auth.TenantId);
                        if (input.ReturnIndexes.Contains("max"))
                            pagedResultWithStatisticsDto.Max = _sqlBuilder.GetStatisticTypeSql(SqlBuilder.StatisticType.Max, sqlDto, countField, auth.TenantId);
                        if (input.ReturnIndexes.Contains("min"))
                            pagedResultWithStatisticsDto.Min = _sqlBuilder.GetStatisticTypeSql(SqlBuilder.StatisticType.Min, sqlDto, countField, auth.TenantId);
                    }
                    if (input.IsReturnFields)
                    {
                        pagedResultWithStatisticsDto.Fields = sqlDto.newFields.OrderBy(i => i.Row).OrderBy(i => i.X).OrderBy(i => i.Y).ToList();
                    }
                    //return new PagedResultDto<JObject>(count, list);
                    return pagedResultWithStatisticsDto;
                }
                catch (Exception ex)
                {
                    throw new UserFriendlyException(901, "数据查询错误！" + ex.ToString() + string.Format("拼接语句如下：" + sqlDto.selectSql.ToString() + ex.StackTrace));
                }
            }
        }

        public SqlBuilderDto DebugQuery(QryFormDataInput input, AuthInfoDto auth)
        {
            SqlBuilder _sqlBuilder = GetASqlBuilderInstance();
            var form = _formRepo.GetFormIgnoreFilter(input.FormId);

            var sqlDto = _sqlBuilder.BuildSql(input.FormId, input.Ids, input.VisIds, input.ColumnList, input.Filters, auth, input.ShowFieldIds, input.GroupFieldIds, input.EachFieldMethod);
            try
            {
                int count = _sqlBuilder.GetDataCount(sqlDto, auth.TenantId);
                sqlDto = _sqlBuilder.BuildPageSql(sqlDto, input.VisIds, input.FormId, input.ColumnList, count, input.PageSize, input.PageNumber, auth);
                // var formFields = _formRepo.GetFieldsByFormIdIgnoreFilter(input.FormId);
                return sqlDto;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(901, "数据查询错误！" + ex.ToString() + string.Format("拼接语句如下：" + sqlDto.selectSql.ToString() + ex.StackTrace));
            }
        }


        /// <summary>
        /// 查询数据同时返回列头
        /// </summary>
        /// <param name="input"></param>
        /// <param name="userId"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        public PagedDataWithFieldDto QueryAndReturnField(QryFormDataInput input, AuthInfoDto auth)
        {
            var form = _formRepo.GetAllIncluding(i => i.FormFields, i => i.ConnectionEntity).FirstOrDefault(i => i.Id == input.FormId);
            SqlBuilder _sqlBuilder = GetASqlBuilderInstance();
            if (form.TypeId.ToLower() == FormType.f4)  //存储过程返回查询
            {
                form.FormFields = form.FormFields.OrderBy(i => i.Row).ToList();
                string UserVisIds = string.Empty;
                string InputStr = string.Empty;
                if (input.VisIds != null)
                {
                    foreach (int vId in input.VisIds)
                        UserVisIds += vId + ",";
                    if (!string.IsNullOrEmpty(UserVisIds)) UserVisIds = UserVisIds.Substring(0, UserVisIds.Length - 1);
                }
                if (input.InputStr != null)
                {
                    foreach (var str in input.InputStr)
                        InputStr += str + "§";
                    if (!string.IsNullOrEmpty(InputStr)) InputStr = InputStr.Substring(0, InputStr.Length - 1);
                }
                int DataSum = 0;
                var list = _formRepo.FormProcSelect(form.TableName.Trim(), input.FormId, (input.Ids == null || input.Ids.Count == 0) ? "" : input.Ids[0], UserVisIds, InputStr, input.PageNumber, input.PageSize, 0, "查询", auth.UserId, auth.TenantId, out DataSum);
                return new PagedDataWithFieldDto() { Fields = AutoMapper.Mapper.Map<List<FormFieldDto>>(form.FormFields.OrderBy(i => i.Row).OrderBy(i => i.X).OrderBy(i => i.Y)), Datas = new PagedResultDto<JObject>(DataSum, list) };
            }
            else
            {
                var sqlDto = _sqlBuilder.BuildSql(input.FormId, input.Ids, input.VisIds, input.ColumnList, input.Filters, auth);
                try
                {
                    int count = 0;
                    List<JObject> list = null;
                    if (sqlDto.IsOk)
                    {
                        sqlDto = _sqlBuilder.BuildPageSql(sqlDto, input.VisIds, input.FormId, input.ColumnList, count, input.PageSize, input.PageNumber, auth);
                        if (input.Ids != null && input.Ids.Count > 0 && (!string.IsNullOrEmpty(input.Ids[0])) && sqlDto.selectSql.Length > 7)// 根据id检索数据，id必须有值才会检索数据，否则只返回列信息
                        {
                            list = _dbHelperRepo.JGetAllBase(sqlDto.selectSql.ToString(), form.ConnectionId, false, false);
                            count = _sqlBuilder.GetDataCount(sqlDto, auth.TenantId);
                        }
                    }

                    return new PagedDataWithFieldDto() { Fields = sqlDto.form.Fields.OrderBy(i => i.Row).OrderBy(i => i.X).OrderBy(i => i.Y).ToList(), Datas = new PagedResultDto<JObject>(count, list) };
                }
                catch (Exception ex)
                {
                    throw new UserFriendlyException(901, "数据查询错误！" + ex.Message, string.Format("拼接语句如下：" + sqlDto.selectSql.ToString()));
                }
            }

        }
        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="input"></param>
        /// <param name="userId"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        // [Obsolete("之前的查询，已不使用，作废")]
        // public JObject Query2(QueryBuilderInput input)
        // {
        //     JObject resultJson = new JObject();
        //     var debug = input.Debug;
        //     var form = _formRepo.GetFormIgnoreFilter(input.FormId);
        //     var sqlDto = _queryBuilder.Init(input);
        //     try
        //     {
        //         var selectSql = _queryBuilder.BuildPageSql(input.PageNumber, input.PageSize);
        //         QueryDebugDto debugDto = new QueryDebugDto(selectSql);
        //         if (input.Indexes != null && input.Indexes.Count > 0)
        //         {
        //             sqlDto.indexesSql = _queryBuilder.GetIndexesSql(input.Indexes);
        //             debugDto.IndexesSql = sqlDto.indexesSql;
        //         }
        //         if (debug != "sql-only")
        //         {
        //             int count = _queryBuilder.GetDataCount();
        //             resultJson.Add("totalCount", JToken.FromObject(count));
        //             var list = _formDataRepo.JGetAll(selectSql, null, false, false);
        //             foreach (var field in sqlDto.form.Fields)
        //             {
        //                 switch (field.Type)
        //                 {
        //                     case "json":
        //                         for (int i = 0; i < list.Count; i++)
        //                         {
        //                             var jsonStr = list[i][field.DataIndex].ToString();
        //                             // if (jsonStr.StartsWith("["))
        //                             // var JArray = new JArray(JsonConvert.DeserializeObject(jsonStr));
        //                             if (!string.IsNullOrEmpty(jsonStr))
        //                             {
        //                                 try
        //                                 {
        //                                     var obj = JsonConvert.DeserializeObject(jsonStr);
        //                                     if (obj != null)
        //                                     {
        //                                         list[i].SelectToken(field.DataIndex).Parent.Remove();
        //                                         if (obj.GetType().ToString() == "Newtonsoft.Json.Linq.JArray")
        //                                         {
        //                                             list[i].Add(field.DataIndex, JArray.FromObject(obj));
        //                                         }
        //                                         else
        //                                         {
        //                                             list[i].Add(field.DataIndex, JObject.FromObject(obj));
        //                                         }
        //                                     }
        //                                 }
        //                                 catch (Exception e)
        //                                 {
        //                                     Console.WriteLine("无法转换json字符串");
        //                                     Console.WriteLine(jsonStr);
        //                                 }
        //                             }
        //                         }
        //                         break;
        //                     default:
        //                         break;
        //                         //     case "sublist":
        //                         //         //if (input.Ids != null && input.Ids.Count > 0)//指定id查询时才返回子列表，防止大量查询时效率过低
        //                         //         //{
        //                         //         QryFormDataInput dto1 = new QryFormDataInput();
        //                         //         dto1.FormId = field.RelaTable;
        //                         //         dto1.ColumnList = new List<QryColumn>();
        //                         //         var relaTableKey = "_id";//默认为主表的主键
        //                         //         if (!string.IsNullOrEmpty(field.RelaTableFieldId))
        //                         //         {
        //                         //             relaTableKey = _formFieldRepo.FirstOrDefault(field.RelaTableFieldId)?.DataIndex;
        //                         //         }
        //                         //         for (int i = 0; i < list.Count; i++)
        //                         //         {
        //                         //             dto1.ColumnList.Clear();
        //                         //             dto1.PageNumber = 1;
        //                         //             dto1.PageSize = 2000;
        //                         //             if (field.RelaPageSize.HasValue) dto1.PageSize = field.RelaPageSize.Value;
        //                         //             dto1.ColumnList.Add(new QryColumn() { Id = field.RelaFieldId, QryType = FilterTypes.Id, Value = new List<string>() { list[i][relaTableKey].ToString() } });
        //                         //             var sublist = Query(dto1, auth);
        //                         //             var jobj = new JObject();
        //                         //             list[i].Add(field.DataIndex, new JArray(sublist.Items));
        //                         //         }
        //                         //         //}
        //                         //         break;
        //                         // }
        //                 }
        //             }
        //             resultJson.Add("items", JArray.FromObject(list));
        //             if (!string.IsNullOrEmpty(sqlDto.indexesSql))
        //             {
        //                 var Indexes = _formDataRepo.JGet(sqlDto.indexesSql, null);
        //                 resultJson.Add("indexes", JToken.FromObject(Indexes));
        //             }

        //         }

        //         if (!string.IsNullOrEmpty(debug))
        //             resultJson.Add("debug", JToken.FromObject(debugDto));
        //         return resultJson;
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new UserFriendlyException(901, "数据查询错误！" + ex.ToString() + string.Format("拼接语句如下：" + sqlDto.selectSql.ToString() + ex.StackTrace));
        //     }
        // }

        /// <summary>
        /// 最新的标准数据筛选器
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public QueryResultDto<JObject> Filter(QueryBuilderInput input)
        {
            QueryBuilder _queryBuilder = new QueryBuilder(_formMgr);

            QueryResultDto<JObject> result = new QueryResultDto<JObject>();
            var debug = input.Debug;
            // var form = _formMgr.GetFormAndFields(input.FormId);
            // var form = _formRepo.GetFormIgnoreFilter(input.FormId);
            var sqlDto = _queryBuilder.Init(input);
            try
            {
                var selectSql = _queryBuilder.BuildPageSql(input.PageNumber, input.PageSize);
                QueryDebugDto debugDto = new QueryDebugDto(selectSql);
                if (input.Indexes != null && input.Indexes.Count > 0)
                {
                    sqlDto.indexesSql = _queryBuilder.GetIndexesSql(input.Indexes);
                    debugDto.IndexesSql = sqlDto.indexesSql;
                }
                if (debug != "sql-only")
                {
                    int count = _queryBuilder.GetDataCount();
                    result.TotalCount = count;
                    var list = _dbHelperRepo.JGetAllBase(selectSql, sqlDto.form.ConnectionId, false, false);
                    foreach (var field in sqlDto.form.Fields)
                    {
                        switch (field.Type)
                        {
                            case "json":
                                for (int i = 0; i < list.Count; i++)
                                {
                                    var json = list[i][field.DataIndex];
                                    // if (jsonStr.StartsWith("["))
                                    // var JArray = new JArray(JsonConvert.DeserializeObject(jsonStr));
                                    if (json != null && !string.IsNullOrEmpty(json.ToString()))
                                    {
                                        try
                                        {
                                            var obj = JsonConvert.DeserializeObject(json.ToString());
                                            if (obj != null)
                                            {
                                                list[i].SelectToken(field.DataIndex).Parent.Remove();
                                                if (obj.GetType().ToString() == "Newtonsoft.Json.Linq.JArray")
                                                {
                                                    list[i].Add(field.DataIndex, JArray.FromObject(obj));
                                                }
                                                else
                                                {
                                                    list[i].Add(field.DataIndex, JObject.FromObject(obj));
                                                }
                                            }
                                        }
                                        catch (Exception e)
                                        {
                                            Console.WriteLine("无法转换json字符串");
                                        }
                                    }
                                }
                                break;
                            case "subList":
                                //if (input.Ids != null && input.Ids.Count > 0)//指定id查询时才返回子列表，防止大量查询时效率过低
                                //{
                                QueryBuilderInput subFormQueryInput = new QueryBuilderInput();
                                subFormQueryInput.FormId = field.SubFormId;
                                subFormQueryInput.Filters = new List<FilterInput>();
                                var subFormField = _formFieldRepo.FirstOrDefault(field.SubFormFieldId);
                                for (int i = 0; i < list.Count; i++)
                                {
                                    try
                                    {
                                        subFormQueryInput.Filters.Add(new FilterInput()
                                        {
                                            DataIndex = subFormField.DataIndex,
                                            Method = "=",
                                            Values = new List<string>()
                                            {
                                                 list[i]["_id"].ToString()
                                            }
                                        });
                                        // subFormQueryInput.Filters = JsonConvert.DeserializeObject<List<FilterInput>>(field.SubFormDataFilter);
                                        var sublist = Filter(subFormQueryInput);
                                        list[i].Add(field.DataIndex, new JArray(sublist.Items));
                                    }
                                    catch (Exception ex)
                                    {
                                        // list[i].Add(field.DataIndex, new JArray(new List<string>() { ex.ToString() }));
                                        list[i].Add(field.DataIndex, new JArray());
                                    }
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    result.Items = list;
                    if (!string.IsNullOrEmpty(sqlDto.indexesSql))
                    {
                        var Indexes = _formDataRepo.JGetBase(sqlDto.indexesSql, sqlDto.form.ConnectionId);
                        result.Indexes = Indexes;
                    }
                }

                if (!string.IsNullOrEmpty(debug))
                    result.Debug = debugDto;
                return result;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(901, "数据查询错误！" + ex.ToString() + string.Format("拼接语句如下：" + sqlDto.selectSql.ToString() + ex.StackTrace));
            }
        }



        public PagedResultDto<JObject> GetSyncData(QryFormDataInput input, AuthInfoDto auth)
        {
            SqlBuilder _sqlBuilder = GetASqlBuilderInstance();
            var sqlDto = _sqlBuilder.BuildSyncSql(input.FormId, input.ColumnList, input.PageSize, input.Filters, auth);
            try
            {
                var list = _formDataRepo.GetDatasFromSql(sqlDto.selectSql.ToString(), auth.TenantId);
                return new PagedResultDto<JObject>(input.PageSize, list);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(901, "同步错误！" + ex.Message, string.Format("sql语句如下：" + sqlDto.selectSql.ToString()));
            }
        }
    }
}
