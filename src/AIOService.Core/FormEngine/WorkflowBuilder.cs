using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Abp.Domain.Repositories;
using Abp.UI;
using AIOService.Authorization;
using AIOService.Authorization.Users;
using AIOService.Base;
using AIOService.Core.Dto;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.Core.FormEngine;
using AIOService.IRepositories;
using AIOService.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using YamlDotNet.Serialization;
namespace AIOService.Core.FormEngine
{
    /// <summary>
    /// 多步骤操作构建器
    /// </summary>
    public class WorkflowBuilder : AIOServiceCoreModule
    {
        IFormRepository _formRepo;
        IFormFieldRepository _formFieldRepo;
        IFormOperateRepository _formOperateRepo;
        IRepository<FormOperateStep, long> _formOperateStepRepo;
        FormAuthManager _authManager;
        UserManager _userManager;
        DataCrud _dataCrud;
        FormCrud _formCrud;
        DataFilter _dataFilter;
        public WorkflowBuilder(IFormRepository formRepo,
            IFormFieldRepository formFieldRepo,
            IFormOperateRepository formOperateRepo,
            IRepository<FormOperateStep, long> formOperateStepRepo,
            Authorization.FormAuthManager authManager,
            UserManager userManager,
            DataCrud dataCrud,
            FormCrud formCrud,
            DataFilter dataFilter)
        {
            _formRepo = formRepo;
            _formFieldRepo = formFieldRepo;
            _formOperateRepo = formOperateRepo;
            _formOperateStepRepo = formOperateStepRepo;
            _authManager = authManager;
            _userManager = userManager;
            _dataCrud = dataCrud;
            _formCrud = formCrud;
            _dataFilter = dataFilter;
        }
        /// <summary>
        /// 获取此操作触发的工作流
        /// </summary>
        /// <param name="operateId"></param>
        /// <returns></returns>
        public WorkflowConfig GetWorkflowConfig(long operateId)
        {
            var deserializer = new YamlDotNet.Serialization.Deserializer();
            var path = Environment.CurrentDirectory + "/test.yml";
            string yml = File.ReadAllText(path);
            var workflowConfig = deserializer.Deserialize<WorkflowConfig>(yml);
            return workflowConfig;
        }
        /// <summary>
        /// 单纯的根据文件执行工作流
        /// </summary>
        /// <param name="workflowConfig"></param>
        /// <param name="pars"></param>
        /// <param name="formId"></param>
        /// <returns></returns>
        protected OperateResultDto DoWorkFlow(WorkflowConfig workflowConfig, JObject pars, string formId, List<string> dataIds)
        {
            OperateResultDto dto = new OperateResultDto { Code = "-1" };
            var wfConfig = workflowConfig;// deserializer.Deserialize<WorkflowConfig>(workflowConfig);
            var form = _formRepo.FirstOrDefault(formId);
            //共享配置中声明的入参-----
            Dictionary<string, string> dataShare = new Dictionary<string, string>();
            dataShare.Add("_pars", JsonConvert.SerializeObject(pars));
            foreach (var item in pars)
            {
                dataShare.Add(item.Key, item.Value.ToString());
            }
            foreach (var item in wfConfig.shareDatas)
            {
                if (item.from == ValueFromEnum.System)
                {
                    switch (Enum.Parse<SystemValueEnum>(item.fromJsonPath))
                    {
                        case SystemValueEnum.DataIds:
                            dataShare.Add(item.name, JsonConvert.SerializeObject(dataIds));
                            break;
                        default:
                            break;
                    }
                }
                else  //除了系统变量，其他入参全部放入共享变量，注意不要与参数表单的参数重名
                {
                    var json = pars.SelectToken(item.fromJsonPath);
                    switch (item.type)
                    {
                        default:
                            dataShare.Add(item.name, json.Value<string>());
                            break;
                    }
                }
            }

            //根据步骤列表，按步骤顺序执行，出错则回滚
            var operStepList = wfConfig.steps;
            foreach (var item in operStepList)
            {
                var inputParametr = item.parameter;
                foreach (var data in dataShare)
                {
                    inputParametr = inputParametr.Replace($"@{data.Key}@", data.Value);
                }
                item.parameter = inputParametr;
                dto = OperateStep(item, form, dataIds, ref dataShare);
            }
            return dto;
        }
        /// <summary>
        /// 操作触发工作流，会判断操作权限
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public OperateResultDto Operate(OperateInput input)
        {
            OperateResultDto dto = new OperateResultDto { Code = "-1" };
            var operate = _formOperateRepo.Get(input._operateId);
            //权限判断-----获取合法数据筛选条件，判断是否具有数据操作权限
            if (!string.IsNullOrWhiteSpace(operate.DataFilter))
            {
                List<FilterConfig> filterconfigs = JsonConvert.DeserializeObject<List<FilterConfig>>(operate.DataFilter);

                foreach (var config in filterconfigs)
                {
                    foreach (var item in config.Filters)
                    {
                        if (item.Value.Count > 0 && item.Value[0].Contains(",")) item.Value = item.Value[0].Split(",").ToList();
                    }
                    var filterDto = new QryFormDataInput() { Ids = input._dataId, FormId = input._formId, ColumnList = config.Filters, GroupFieldIds = config.GroupFieldIds };
                    var filterCnt = _dataFilter.CountData(filterDto, _userManager.CurUserAuthInfo);
                    if (((config.Type == "0" || string.IsNullOrEmpty(config.Type)) && filterCnt != input._dataId.Count) || (config.Type == "1" && filterCnt != 1))
                    {
                        throw new UserFriendlyException(config.ErrorMsg);
                    }
                }
            }
            var deserializer = new YamlDotNet.Serialization.Deserializer();
            if (string.IsNullOrEmpty(operate.Workflow)) operate.Workflow = "";
            var wfConfig = deserializer.Deserialize<WorkflowConfig>(operate.Workflow);
            if (wfConfig == null) wfConfig = new WorkflowConfig();
            // 追加原有的操作作为工作流的第一步，为了操作的处理都收口到工作流统一处理
            var operateToStep = new WorkflowStep()
            {
                id = operate.Id.ToString(),
                type = ConvertOperateTypeToWorkflowStepEnum(operate.TypeId),
                notify = new WorkflowStepNotify() { msg = operate.Name + "成功！" },
                url = operate.ApiAddress,
                contentType = operate.ContentType,
            };
            JObject parsConvertMap = JsonConvert.DeserializeObject<JObject>(operate.Parameters);
            input._pars = Tools.JSON_SeleteNode(input._pars, parsConvertMap);   //
            if (operateToStep.type == WorkflowStepEnum.Api)//api的方式直接推送前端原本传入的参数
            {
                operateToStep.parameter = JsonConvert.SerializeObject(input._pars);
            }
            else
            {
                operateToStep.parameter = JsonConvert.SerializeObject(new OperateInput4() { FormId = input._formId, Pars = input._pars, DataIds = input._dataId });
            }
            wfConfig.steps.Insert(0, operateToStep);

            dto = DoWorkFlow(wfConfig, input._pars, input._formId, input._dataId);
            return dto;
        }
        /// <summary>
        /// 兼容Operate的类型，逐步淘汰
        /// </summary>
        /// <param name="operateTypeId"></param>
        /// <returns></returns>
        protected WorkflowStepEnum ConvertOperateTypeToWorkflowStepEnum(string operateTypeId)
        {
            switch (operateTypeId)
            {
                case "apiAdd":
                    return WorkflowStepEnum.Add;
                case "apiEdit":
                    return WorkflowStepEnum.Edit;
                case "apiDelete":
                    return WorkflowStepEnum.Delete;
                case "proc":
                    return WorkflowStepEnum.Proc;
                case "api":
                    return WorkflowStepEnum.Api;
                default:
                    throw new Exception("未知的操作类型:" + operateTypeId);
            }
        }

        /// <summary>
        /// 按步骤执行
        /// </summary>
        /// <param name="input"></param>
        /// <param name="dataShare"></param>
        /// <returns></returns>
        public OperateResultDto OperateStep(WorkflowStep step, Form form, List<string> dataIds, ref Dictionary<string, string> dataShare)
        {
            OperateResultDto dto = new OperateResultDto();
            JObject resultJson = new JObject();//操作返回的json数据
            JObject _pars = new JObject();
            switch (step.type)
            {
                #region 内置添加
                case WorkflowStepEnum.Add:   /* _formid->表单Id,_userid->当前登录用户,_tenantid->当前登录租户； 是固定列,其它传入的列必须与当前表列名相同*/
                    // 返回的结果dto
                    dto = new OperateResultDto();
                    InsertBuilderInput addInput = JsonConvert.DeserializeObject<InsertBuilderInput>(step.parameter);
                    string primaryKey = _formCrud.Create(addInput);
                    // string primaryKey = _dataCrud.Create4(addInput);
                    if (step.shares != null && step.shares.Count > 0)
                        dataShare.Add(step.shares[0].name, primaryKey);
                    // if (step.shares.Count > 0)
                    // {
                    //     //指定获得主键值
                    //     dto.Msg.Add("_dataId", pryKey);
                    // }
                    // else
                    // {

                    dto.Msg.Add("Msg", step.notify?.msg);
                    // }
                    break;
                #endregion

                #region 内置编辑
                case WorkflowStepEnum.Edit:
                    bool editedOk = false; //  自定义更新是否成功
                    UpdateBuilderInput editInput = JsonConvert.DeserializeObject<UpdateBuilderInput>(step.parameter);
                    editedOk = _formCrud.Update(editInput) > 0;
                    if (editedOk)
                        dto.Msg.Add("Msg", step.notify?.msg);
                    else
                    {
                        dto.Code = "-1";
                        dto.Msg.Add("Msg", "编辑异常");
                    }
                    break;
                #endregion
                case WorkflowStepEnum.Delete:  /* _formid->表单Id,_userid->当前登录用户,_tenantid->当前登录租户； 是固定列,其它传入的列必须与当前表列名相同*/
                    if (dto == null) dto = new OperateResultDto();
                    OperateInput4 deleteInput = JsonConvert.DeserializeObject<OperateInput4>(step.parameter);
                    bool delOk = _dataCrud.BatchDelete4(deleteInput);
                    if (delOk)
                        dto.Msg.Add("Msg", step.notify?.msg);
                    else
                    {
                        dto.Code = "-1";
                        dto.Msg.Add("Msg", "删除异常!");
                    }
                    break;
                case WorkflowStepEnum.Query:
                    QryFormDataInput queryInput = JsonConvert.DeserializeObject<QryFormDataInput>(step.parameter);
                    var data = _dataFilter.Query(queryInput, _userManager.CurUserAuthInfo);
                    dto = new OperateResultDto() { Code = "1", Msg = new JObject() };
                    var jsonSerializerSettings = new JsonSerializerSettings() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
                    resultJson = JObject.Parse(JsonConvert.SerializeObject(data, jsonSerializerSettings));
                    //_aioLogRepo.InsertAsync(new AIOLog() { Msg = "1_dataFilterApp.Query调用", Detail = dto.Msg.ToString(), LogType = LogType.lt900 });
                    break;
                case WorkflowStepEnum.Api:
                    OperateInput4 apiInput = JsonConvert.DeserializeObject<OperateInput4>(step.parameter);

                    var httpResult = HttpHelper.HttpPost(step.url, step.parameter, null, step.contentType, 5000, Encoding.UTF8);
                    dto = new OperateResultDto() { Code = "1", Msg = new JObject() };
                    dto.Code = httpResult.StatusCode == System.Net.HttpStatusCode.OK ? "1" : "-1";
                    dto.Msg.Add("Msg", httpResult.Response);
                    return dto;
                case WorkflowStepEnum.Proc:
                    string[] strPara = { "_formId", "_userId", "_tenantId", "_dataId", "_id" };
                    OperateInput4 procInput = JsonConvert.DeserializeObject<OperateInput4>(step.parameter);
                    // input._pars.Add("_userId", );
                    // input._pars.Add("_tenantId", AbpSession.TenantId);
                    string SetPrimaryKey = string.Empty;
                    if (procInput.DataIds.Count > 0)
                    {
                        foreach (var value in procInput.DataIds)
                        {
                            if (!string.IsNullOrEmpty(value) && value != "0")
                                SetPrimaryKey += "" + value + ",";
                        }
                        SetPrimaryKey = SetPrimaryKey.Substring(0, SetPrimaryKey.Length - 1);
                    }
                    string ProcName = string.IsNullOrEmpty(step.url) ? ("Operate_" + step.id.ToString()) : step.url;
                    Dictionary<string, object> iPars = new Dictionary<string, object>(); //定义额外参数，存储过程参数命名:@_参数名
                    if (procInput.Pars != null && procInput.Pars.Count > 0)
                    {
                        JProperty keyPara = (JProperty)procInput.Pars.First;
                        if (keyPara != null)
                        {
                            while (keyPara != null)
                            {
                                if (keyPara.Value is JObject || keyPara is JObject)
                                {
                                    JEnumerable<JToken> jToken = keyPara.Value.Children();
                                    System.Collections.IEnumerator enumerator = jToken.GetEnumerator();
                                    while (enumerator.MoveNext())
                                    {
                                        JToken jc = (JToken)enumerator.Current;
                                        if (jc is JObject || ((JProperty)jc).Value is JObject)   //解析 以{b:123,c:125} 类的方式JSON
                                        {
                                            //jObject = new JObject();
                                            if (jc is JProperty)
                                            {
                                                //GetJsonValue(((JProperty)jc).Value.Children(), para, ref jObject);  //循环获取下级节点
                                                //jOb.Add(key, jObject);  //添加子节点
                                            }
                                            else
                                            {
                                                JProperty curNode = (JProperty)jc.First;
                                                while (curNode != null)
                                                {
                                                    if (!strPara.Contains(curNode.Name))
                                                    {
                                                        iPars.Add(("_" + curNode.Name), curNode.Value);
                                                    }
                                                    curNode = (JProperty)curNode.Next;
                                                }
                                            }
                                        }
                                    }
                                }
                                else if (keyPara.Value is JArray || keyPara is JArray)
                                {
                                }
                                else
                                {
                                    if (!strPara.Contains(keyPara.Name))
                                        iPars.Add(("_" + keyPara.Name), keyPara.Value);
                                }
                                keyPara = (JProperty)keyPara.Next;
                            }
                        }
                    }

                    // 判断存储过程是否存在
                    if (!_formRepo.IsProcNameExist(ProcName, _userManager.CurTenantId, form.ConnectionId)) //
                    {
                        _formRepo.CreateOperate(ProcName, iPars, _userManager.CurTenantId, form.ConnectionId);
                    }

                    var obj = _formRepo.Operate(ProcName, procInput.FormId, SetPrimaryKey, step.id, step.describe, _userManager.CurUserId, _userManager.CurTenantId.Value, iPars);
                    if (obj == null || obj.Count == 0)
                    {
                        throw new UserFriendlyException("获取存储过程业务错误！");
                    }
                    if (obj.ContainsKey("Code")) { dto.Code = obj["Code"].ToString(); }
                    if (obj.ContainsKey("Msg")) { if (dto.Msg == null) dto.Msg = new JObject(); dto.Msg.Add("Msg", obj["Msg"].ToString()); }

                    break;
            }

            #region 共享参数
            {
                try
                {
                    //List<FormOperateDataShare> formOperateDataShare = _formOperateDataShareRepo.GetAllList(x => x.OperateId == input._operateId && x.Type == "1");
                    if (step.shares != null)
                    {
                        foreach (var item in step.shares)
                        {
                            JObject json = resultJson;
                            string key = item.name;
                            string value = "";
                            if (item.type == ValueTypeEnum.StringList)//数组
                            {
                                List<string> strList = json.SelectTokens(item.jsonPath).Select(t => t.Value<string>()).ToList();
                                if (strList != null)
                                {
                                    value = JsonConvert.SerializeObject(strList);
                                    dataShare.Add(key, value);
                                }
                            }
                            else
                            {
                                JToken jToken = json.SelectToken(item.jsonPath);
                                if (jToken != null)
                                {
                                    value = jToken.Value<string>();
                                    dataShare.Add(key, value);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new UserFriendlyException(LogType.lt902, ex.Message, step.describe + "共享数据报错");
                }
            }
            #endregion

            return dto;
        }



    }


    public class FilterConfig
    {
        /// <summary>
        /// 筛选器类型，1-同源
        /// </summary>
        /// <value></value>
        public string Type { get; set; }
        public List<QryColumn> Filters { get; set; }
        /// <summary>
        /// 分组列
        /// </summary>
        /// <value></value>
        public List<string> GroupFieldIds { get; set; }
        public string ErrorMsg { get; set; }

    }
}
