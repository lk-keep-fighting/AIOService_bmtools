using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.UI;
using AIOService.Authorization.Users;
using AIOService.Base;
using AIOService.Core.Dto;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.IRepositories;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AIOService.Core.FormEngine
{
    /// <summary>
    /// 字段值管理器
    /// </summary>
    public class FieldValueMgr : AIOServiceCoreModule
    {
        IRepository<FormField, string> _formFieldRepo;
        DataFilter _dataFilter;

        public FieldValueMgr(
                IRepository<FormField, string> formFieldRepo,
                DataFilter dataFilter)
        {
            _formFieldRepo = formFieldRepo;
            _dataFilter = dataFilter;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldId"></param>
        /// <param name="qryStr"></param>
        /// <param name="relaFilters"></param>
        /// <param name="mergeColumn">是否合并列为name</param>
        /// <returns></returns>
        public PagedResultDto<JObject> GetOptions(string fieldId, string qryStr, List<FilterInput> relaFilters, bool mergeColumn = true)
        {
            // 获得当前字段的信息
            var field = _formFieldRepo.Get(fieldId);
            QueryBuilderInput input = new QueryBuilderInput();
            input.FormId = field.RelaFormId;
            input.PageSize = 0;
            if (string.IsNullOrEmpty(input.FormId)) return new PagedResultDto<JObject>(0, new List<JObject>());
            if (field.Type.ToLower() == "qryselect")// 下拉查询限制查询数量
            {
                input.PageNumber = 1;
                input.PageSize = field.RelaPageSize.HasValue ? field.RelaPageSize.Value : 10;
            }
            List<string> dataIndexOfNameFields = new List<string>();
            if (!string.IsNullOrEmpty(field.RelaNameFieldIds))
            {
                var nameFieldsIds = field.RelaNameFieldIds.Split(',');
                dataIndexOfNameFields = _formFieldRepo.GetAllList(i => nameFieldsIds.Contains(i.Id)).Select(i => i.DataIndex).ToList();
                foreach (var item in dataIndexOfNameFields)
                {
                    input.Select.Add(new SelectColumnInput() { DataIndex = item });
                }
                if (!string.IsNullOrEmpty(qryStr))
                {
                    List<FilterInput> filter = new List<FilterInput>();
                    var qryValues = qryStr.Split(" ").Where(i => !string.IsNullOrWhiteSpace(i)).ToList();
                    foreach (var item in qryValues)
                    {
                        dataIndexOfNameFields.ForEach(x =>
                                          {
                                              filter.Add(new FilterInput() { Type = "or", DataIndex = x, Values = new List<string>() { item } });
                                          });
                    }
                    input.Filters.Add(new FilterInput() { Type = "and", SubFilters = filter });
                }
                // 添加whereSql 的筛选处理
                if (!string.IsNullOrEmpty(field.WhereSql))
                {
                    List<FilterInput> filter = JsonConvert.DeserializeObject<List<FilterInput>>(field.WhereSql);

                    input.Filters.Add(new FilterInput() { Type = "and", SubFilters = filter });
                }
                // 添加级联查询条件
                if (relaFilters != null)
                {
                    input.Filters.Add(new FilterInput() { Type = "and", SubFilters = relaFilters });
                }
            }
            var list = _dataFilter.Filter(input);
            // 判断总条数
            if (list.TotalCount > 0)
            {

                // 处理后的列
                List<JObject> newList = new List<JObject>();
                if (field.Type == "subList") { mergeColumn = false; }
                if (mergeColumn)
                {
                    list.Items.ToList().ForEach(x =>
                                 {

                                     if (mergeColumn)
                                     {
                                         string name = "";
                                         // 下拉列表  显示的字段名称
                                         dataIndexOfNameFields.ForEach(idx => name += x[idx] + "/");
                                         string json = JsonConvert.SerializeObject(new { id = x["_id"], name = name.TrimEnd('/') });
                                         JObject jObject = JObject.Parse(json);
                                         newList.Add(jObject);
                                     }
                                     else
                                     {
                                         JObject jObject = new JObject();
                                         // 下拉列表  显示的字段名称
                                         dataIndexOfNameFields.ForEach(idx => jObject.Add(idx, x[idx]));
                                         newList.Add(jObject);
                                     }
                                 });
                }
                else
                {
                    newList = list.Items.ToList();
                }

                return new PagedResultDto<JObject>(list.TotalCount, newList);
            }
            return list;
        }
    }
}
