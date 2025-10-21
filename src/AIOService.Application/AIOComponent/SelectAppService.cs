using Abp.Application.Services.Dto;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.Core.FormEngine;
using AIOService.IRepositories;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AIOService.AIOComponent
{
    public class SelectAppService : AIOServiceAppServiceBase
    {
        ISelectRepository _selectRepo;
        IFormUserRoleRepository _teamUsers;
        // IFormFieldRepository _formFieldRep;
        FormMgr _formMgr;
        DataFilter _dataFilter;
        public SelectAppService(ISelectRepository selectRepo,
            IFormUserRoleRepository teamUsers,
                  //   IFormFieldRepository formFieldRep,
                  FormMgr formMgr,
                  DataFilter df)
        {
            _selectRepo = selectRepo;
            _teamUsers = teamUsers;
            // _formFieldRep = formFieldRep;
            _formMgr = formMgr;
            _dataFilter = df;
        }
        /// <summary>
        /// 根据fieldId判断获取哪些数据
        /// </summary>
        /// <param name="fieldId"></param>
        /// <param name="qryStr"> 当前查询值</param>
        /// <param name="useType"> 用户类型</param>
        /// <returns></returns>
        public PagedResultDto<JObject> GetSrc(string fieldId, string qryStr, string useType, string filters, bool mergeColumn = true)
        {
            // 获得当前字段的信息
            var formField = _formMgr.GetField(fieldId);
            if (string.IsNullOrEmpty(formField.RelaFormId)) return new PagedResultDto<JObject>(0, new List<JObject>());
            // 关联表的全部列数据
            var formFields = _formMgr.GetFieldsByFormId(formField.RelaFormId);
            List<string> showFieldIds = new List<string>();
            if (!string.IsNullOrEmpty(formField.RelaNameFieldIds))
                showFieldIds = new List<string>(formField.RelaNameFieldIds.Split(','));
            QryFormDataInput input = new QryFormDataInput() { FormId = formField.RelaFormId };
            if (formField.Type.ToLower() == "qryselect")// 下拉查询限制查询数量
            {
                input.PageNumber = 1;
                input.PageSize = 10;
                if (formField.RelaPageSize.HasValue) input.PageSize = formField.RelaPageSize.Value;
            }
            if (showFieldIds.Count > 0)
            {
                // 设置需要展示的字段
                // input.ShowFieldIds = new List<string>(formField.NameSql.Split(','));
                // input.ShowFieldIds = showFieldIds;//之前的写法，出入需要显示的列，但因为级联筛选的缺陷，只有显示列才会去判断级联筛选条件，所有需要手动追加所有的外键列
                input.ShowFieldIds = showFieldIds.ToList();
                var relaFieldIds = formFields.FindAll(i => (!showFieldIds.Contains(i.Id)) && i.RelaType == "1").Select(i => i.Id).ToList();
                input.ShowFieldIds.AddRange(relaFieldIds);//关联的字段如果未显示，也要加上
                if (!string.IsNullOrEmpty(qryStr))
                {
                    var qryValues = qryStr.Split(" ").Where(i => !string.IsNullOrWhiteSpace(i)).ToList();
                    List<FilterDto> filterList = new List<FilterDto>();
                    foreach (var item in qryValues)
                    {
                        List<QryColumn> qryColumns = new List<QryColumn>();
                        showFieldIds.ForEach(x =>
                        {
                            qryColumns.Add(new QryColumn { Id = x, Value = new List<string>() { item } });
                        });
                        FilterDto filterDto = new FilterDto { Type = "or", ColumnList = qryColumns };
                        filterList.Add(filterDto);
                    }

                    input.Filters = filterList;
                }
                // 添加whereSql 的筛选处理
                if (!string.IsNullOrEmpty(formField.WhereSql))
                {
                    List<QryColumn> qryColumns = JsonConvert.DeserializeObject<List<QryColumn>>(formField.WhereSql);
                    if (input.Filters == null)
                    {
                        input.Filters = new List<FilterDto>();
                    }
                    input.Filters.Add(new FilterDto { ColumnList = qryColumns });
                }
                // 添加级联查询条件
                if (!string.IsNullOrEmpty(filters))
                {
                    if (input.Filters == null)
                    {
                        input.Filters = new List<FilterDto>();
                    }
                    List<QryColumn> filterDtos = JsonConvert.DeserializeObject<List<QryColumn>>(filters);

                    input.Filters.Add(new FilterDto { ColumnList = filterDtos });
                }

            }
            input.IsReturnDetail = false;
            input.IsReturnFields = false;
            var list = _dataFilter.Query(input, CurUserAuthInfo);

            // 判断总条数
            if (list.TotalCount > 0)
            {
                if (formField.Type == "subList") mergeColumn = false;
                if (mergeColumn)
                {
                    // 获得展示列的实体信息
                    var showFieldsNoOrder = formFields.Where(x => showFieldIds.Contains(x.Id)).ToList();
                    var showFields = new List<FormFieldDto>();
                    showFieldIds.ForEach(i =>
                    {
                        var sf = showFieldsNoOrder.FirstOrDefault(f => f.Id == i);
                        if (sf == null)
                        {
                            throw new Exception($"{formField.Name}加载失败，列编号：{i}不存在！");
                        }
                        showFields.Add(sf);
                    });
                    // 处理后的列
                    List<JObject> newList = new List<JObject>();
                    list.Items.ToList().ForEach(x =>
                    {
                        string name = "";
                        // 下拉列表  显示的字段名称
                        showFields.ForEach(cX => name += x[cX.DataIndex] + "/");
                        string json = JsonConvert.SerializeObject(new { id = x["_id"], name = name.TrimEnd('/') });
                        JObject jObject = JObject.Parse(json);
                        newList.Add(jObject);
                    });
                    return new PagedResultDto<JObject>(list.TotalCount, newList);
                }
                else
                {
                    return new PagedResultDto<JObject>(list.TotalCount, list.Items);
                }
            }
            return list;
        }

        public PagedResultDto<JObject> GetSrcByQueryBuilder(string fieldId, string qryStr, string useType, string relaFilters)
        {
            // 获得当前字段的信息
            var field = _formMgr.GetField(fieldId);
            // 关联表的全部列数据
            var formFields = _formMgr.GetFieldsByFormId(field.RelaFormId);
            QueryBuilderInput input = new QueryBuilderInput();
            input.FormId = field.RelaFormId;
            if (field.Type.ToLower() == "qryselect")// 下拉查询限制查询数量
            {
                input.PageNumber = 1;
                input.PageSize = 10;
            }
            List<string> nameDataIndexes = new List<string>();
            if (!string.IsNullOrEmpty(field.RelaNameFieldIds))
            {
                var nameFieldsIds = field.RelaNameFieldIds.Split(',');
                nameDataIndexes = _formMgr.FormFieldRepo.GetAllList(i => nameFieldsIds.Contains(i.Id)).Select(i => i.DataIndex).ToList();
                foreach (var item in nameDataIndexes)
                {
                    input.Select.Add(new SelectColumnInput() { DataIndex = item });
                }
                if (!string.IsNullOrEmpty(qryStr))
                {
                    qryStr = qryStr.Trim();
                    nameDataIndexes.ForEach(x =>
                    {
                        List<string> Values = new List<string>();
                        Values.Add(qryStr);
                        input.Filters.Add(new FilterInput() { DataIndex = x, Values = Values });
                    });
                }
                // 添加whereSql 的筛选处理
                if (!string.IsNullOrEmpty(field.WhereSql))
                {
                    List<FilterInput> filter = JsonConvert.DeserializeObject<List<FilterInput>>(field.WhereSql);

                    input.Filters.Add(new FilterInput() { Type = "and", SubFilters = filter });
                }
                // 添加级联查询条件
                if (!string.IsNullOrEmpty(relaFilters))
                {
                    List<FilterInput> filter = JsonConvert.DeserializeObject<List<FilterInput>>(relaFilters);

                    input.Filters.Add(new FilterInput() { Type = "and", SubFilters = filter });
                }

            }
            var list = _dataFilter.Filter(input);



            // 判断总条数
            if (list.TotalCount > 0)
            {

                // 处理后的列
                List<JObject> newList = new List<JObject>();
                list.Items.ToList().ForEach(x =>
                {
                    // 下拉列表  显示的字段名称
                    string name = "";
                    nameDataIndexes.ForEach(dataIndex => name += x[dataIndex] + "/");
                    string json = JsonConvert.SerializeObject(new { id = x["_id"], name = name.TrimEnd('/') });
                    JObject jObject = JObject.Parse(json);
                    newList.Add(jObject);
                });
                return new PagedResultDto<JObject>(list.TotalCount, newList);
            }
            return list;
        }
    }
}
