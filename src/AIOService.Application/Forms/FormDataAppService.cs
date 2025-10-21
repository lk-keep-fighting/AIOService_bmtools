using System;
using System.Collections.Generic;
using System.Text;
using Abp.Application.Services.Dto;
using AIOService.Forms.Dto;
using Abp.Domain.Repositories;
using AIOService.Entities;
using System.Linq;
using Abp.UI;
using AIOService.IRepositories;
using Newtonsoft.Json.Linq;
using AIOService.Utilities;
using Abp.Domain.Uow;
using AIOService.Dto;
using System.Collections;
using Abp.Notifications;
using AIOService.Notification;
using System.Threading.Tasks;
using AIOService.Notification.Dto;
using Abp;
using Newtonsoft.Json;
using AIOService.Base;
using Abp.Authorization;
using AIOService.Authorization;
using Microsoft.EntityFrameworkCore.Internal;
using AIOService.Core.Dto;
using AIOService.Core.FormEngine;

namespace AIOService.Forms
{
    /// <summary>
    /// 表单数据服务
    /// </summary>
    // [AbpAuthorize]
    public class FormDataAppService : AIOServiceAppServiceBase, IFormDataAppService
    {
        IFormRepository _formRepo;
        IRepository<FormField, string> _formFieldRepo;
        IFormDataRepository _formDataRepo;
        ISelectRepository _selectRepository;
        IFormOperateRepository _formOperateRepository;
        IFormUserRoleRepository _teamUsers;
        IRepository<AIOLog> _aioLogRepo;

        IRepository<FormOperateStep, long> _formOperateStepRepo;
        IRepository<FormOperateParameter, long> _formOperateParameterRepo;
        IRepository<FormOperateDataShare, long> _formOperateDataShareRepo;

        IFormAppService _formService;
        IFormFieldAppService _formFieldSevice;
        IFormVisibilityAppService _formVisibilityAppService;
        INotificationSubscriptionManager _notificationSubscriptionManager;
        INotificationAppService _notificationAppService;
        IFormSyncAppService _formSynchroAppService;
        IFormViewAppService _formViewApp;
        IDataFilterAppService _dataFilterApp;

        FormAuthManager _formAuthManager;
        WorkflowBuilder _workflowBuilder;
        DataCrud _dataCrud;
        FormCrud _formCrud;
        string UserId = string.Empty;
        public FormDataAppService(
            IFormRepository formRepo,
            IRepository<FormField, string> formFieldRepo,
            IRepository<FormOperateStep, long> formOperateStepRepo,
            IRepository<FormOperateParameter, long> formOperateParameterRepo,
            IRepository<FormOperateDataShare, long> formOperateDataShareRepo,
            IFormDataRepository formDataRepo,
            IFormAppService formService,
            IFormFieldAppService formFieldSevice,
            IFormVisibilityAppService formVisibilityAppService,
            ISelectRepository selectRepository,
            INotificationSubscriptionManager notificationSubscriptionManager,
             INotificationAppService notificationAppService,
             IFormOperateRepository formOperateRepository,
             IFormSyncAppService formSynchroAppService,
             IFormImportAppService formImportRepo,
             IFormViewAppService formViewApp,
             IFormUserRoleRepository teamUsers,
             IDataFilterAppService dataFilterApp,
             IRepository<AIOLog> aioLogRepo,
             FormAuthManager formAuthManager,
              WorkflowBuilder workflowBuilder,
               DataCrud dataCrud,
               FormCrud formCrud
            )
        {
            _formRepo = formRepo;
            _formFieldRepo = formFieldRepo;
            _formOperateStepRepo = formOperateStepRepo;
            _formOperateParameterRepo = formOperateParameterRepo;
            _formOperateDataShareRepo = formOperateDataShareRepo;

            _formDataRepo = formDataRepo;
            _formService = formService;
            _formFieldSevice = formFieldSevice;
            _formVisibilityAppService = formVisibilityAppService;
            _selectRepository = selectRepository;
            _notificationSubscriptionManager = notificationSubscriptionManager;
            _notificationAppService = notificationAppService;
            _formOperateRepository = formOperateRepository;
            _formSynchroAppService = formSynchroAppService;
            _formViewApp = formViewApp;
            _teamUsers = teamUsers;
            _dataFilterApp = dataFilterApp;
            _aioLogRepo = aioLogRepo;
            _formAuthManager = formAuthManager;
            _workflowBuilder = workflowBuilder;
            _dataCrud = dataCrud;
            _formCrud = formCrud;
        }

        /// <summary>
        /// 添加表单数据，遇到时间戳列占不管
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [UnitOfWork(false)]
        public string Create2(FormOperateInput input)
        {
            Form form = null;
            StringBuilder sqlColumns = new StringBuilder();
            StringBuilder sqlValues = new StringBuilder();

            // 执行的sql 语句
            string sqlStr = string.Empty;
            try
            {
                if (AbpSession.UserId == null)
                {
                    throw new UserFriendlyException(string.Format("登录信息失效，请重新登录！"));
                }
                string[] fixedField = { "create_time", "update_time", "create_user", "update_user", "is_deleted", "is_active" };
                JProperty curNode = (JProperty)input.Para.First;

                string primaryKay = "_id";
                string primaryValue = "";
                string formId = string.Empty;
                bool IsHavePrimaryKay = false;
                bool IsOnly = false;
                string strWhere = string.Empty;
                List<FormField> formFields = null;
                Dictionary<string, object> keyValuePairs = new Dictionary<string, object>();
                while (curNode != null)
                {
                    if (curNode.Name == null) { curNode = (JProperty)curNode.Next; continue; }
                    if (form == null && string.IsNullOrEmpty(formId) && (curNode.Name.ToLower() == "_formid" || curNode.Name.ToLower() == "formid"))
                    {
                        formId = (string)curNode.Value;
                        form = _formRepo.Get(formId);
                        if (form != null && (form.TypeId.ToLower() == FormType.f3 || form.TypeId.ToLower() == FormType.f4))
                            throw new UserFriendlyException(string.Format("当前表单类型不支持此操作，请检查此表单设计功能！"));
                        formFields = _formFieldRepo.GetAllList(i => i.FormId == formId);
                        primaryKay = string.IsNullOrEmpty(form.PrimaryKey) ? primaryKay : form.PrimaryKey;
                    }
                    else
                    {
                        if ((form.TypeId ?? "").ToLower() == FormType.f0)   //定义表，固定的字段从前端中已传入并且值为空，则重复赋值
                        {
                            if (fixedField.Contains(curNode.Name.ToLower()))
                            {
                                if (string.IsNullOrEmpty((curNode.Value ?? "").ToString())) { curNode = (JProperty)curNode.Next; continue; }
                            }
                        }
                        if (formFields != null)
                        {
                            //获取配置的值
                            var ff = formFields.FirstOrDefault(i => i.DataIndex.ToLower() == curNode.Name.ToLower());
                            if (ff == null) { curNode = (JProperty)curNode.Next; continue; }
                            //关联显示字段不添加
                            //if (ff.RelaType.Trim() == "2") { curNode = (JProperty)curNode.Next; continue; }    //关联显示字段不添加
                            if (!ff.IsColumn) { curNode = (JProperty)curNode.Next; continue; }    //关联显示字段不添加
                            if (!string.IsNullOrEmpty(ff.Formatter) && string.IsNullOrEmpty((curNode.Value ?? "").ToString()))
                            {
                                string PartValue = FieldPartStr(ff, formFields, input.Para, AbpSession.TenantId);
                                //if(string.IsNullOrEmpty(PartValue)) throw new UserFriendlyException(string.Format("获取自增长值失败，请检查配置以及服务是否最新版本！"));
                                keyValuePairs.Add(curNode.Name.ToLower(), PartValue);
                                sqlColumns.Append(",`" + curNode.Name + "`");
                                sqlValues.Append(",'" + PartValue + "'");
                                if (curNode.Name.ToLower() == primaryKay.ToLower())
                                {
                                    IsHavePrimaryKay = true;
                                    primaryValue = PartValue;
                                    IsOnly = true;
                                }
                                curNode = (JProperty)curNode.Next;
                                continue;
                            }
                            keyValuePairs.Add(curNode.Name.ToLower(), curNode.Value);
                            sqlColumns.Append(",`" + curNode.Name + "`");
                            if (curNode.Name.ToLower() == primaryKay.ToLower())
                            {
                                IsHavePrimaryKay = true;
                                primaryValue = (curNode.Value ?? "").ToString();
                                IsOnly = true;
                                curNode.Value = string.IsNullOrEmpty(curNode.Value.ToString()) ? Guid.NewGuid().ToString() : curNode.Value;
                            }
                            curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("'", "\"") : curNode.Value;   //替换特殊字符, 'sql识别字符
                            curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("{", "{{") : curNode.Value;   //替换特殊字符,{ Format识别字符
                            curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("}", "}}") : curNode.Value;   //替换特殊字符,} Format识别字符
                            if (ff.Type == "num" || ff.Type == "bool")
                                sqlValues.Append("," + curNode.Value);
                            else
                                sqlValues.Append(",'" + curNode.Value + "'");
                        }
                    }
                    curNode = (JProperty)curNode.Next;
                }


                //检测是否存在字段值唯一
                // var FieldUniques = _formFieldRepo.GetAllList(k => k.isUnique != null && k.isUnique && k.FormId == formId).ToList();   //查找字段是否唯一值
                var FieldUniques = formFields.Where(k => (k.isUnique ?? false) == true && k.FormId == formId).ToList();   //查找字段是否唯一值
                if (FieldUniques != null && FieldUniques.Count > 0)
                {
                    foreach (var fu in FieldUniques)
                    {
                        strWhere = fu.DataIndex + "='" + keyValuePairs[fu.DataIndex.ToLower()] + "' AND is_deleted<>1";
                        List<JObject> jObjects = _formDataRepo.GetPermissionData(form.TableName, strWhere, AbpSession.TenantId);
                        if (jObjects != null && jObjects.Count > 0)
                        {
                            throw new UserFriendlyException(string.Format(fu.Name + "`" + keyValuePairs[fu.DataIndex.ToLower()] + "]已存在，请检查重新输入！", form.TableName));
                        }
                        else continue;
                    }
                }
                if (!IsHavePrimaryKay)
                {
                    if ((form.TypeId ?? "").ToLower() == FormType.f1)   //说明是映射表
                    {
                        var jObject = _formDataRepo.syscolumns(form.TableName, primaryKay, AbpSession.TenantId, form.ConnectionId);
                        if (jObject != null)
                        {
                            //说明不是自增长和计算列
                            if (!jObject.IsAid)
                            {
                                if (jObject.SqlType == AIOService.Dto.SqlDto.SqlColumnDtoSqlType.sqlInt)
                                {
                                    sqlColumns.Append(",`" + primaryKay + "`");
                                    sqlValues.Append(",'" + DateTime.Now.ToString("yyMMddHHmmssfff") + "'");
                                }
                                else
                                {
                                    IsOnly = true;
                                    sqlColumns.Append(",`" + primaryKay + "`");
                                    sqlValues.Append(",'" + Guid.NewGuid().ToString() + "'");
                                }
                            }
                        }
                        else
                        {
                            throw new UserFriendlyException(string.Format("获取表【{0}】主键失败！", form.TableName));
                        }
                    }
                    else
                    {
                        IsOnly = true;
                        sqlColumns.Append(",`" + primaryKay + "`");
                        sqlValues.Append(",'" + Guid.NewGuid().ToString() + "'");
                    }
                }
                if (IsOnly && !string.IsNullOrEmpty(primaryValue))
                {
                    var OnlyKey = _formRepo.IsTableFieldValue(form.TableName, " " + primaryKay + "='" + primaryValue + "'", AbpSession.TenantId, form.ConnectionId);
                    if (OnlyKey)
                    {
                        var Primary = _formFieldRepo.FirstOrDefault(i => i.DataIndex == primaryKay && !i.IsDeleted && i.FormId == formId);
                        if (Primary != null) throw new UserFriendlyException(string.Format(Primary.Name + "[" + primaryValue + "]已存在，请重新录入信息！"));
                        else throw new UserFriendlyException(string.Format("主键值[" + primaryValue + "]重复，请重新录入信息！"));
                    }
                }
                string[] DataIndexList = sqlColumns.ToString().ToLower().Split(',');
                //获取默认字段，赋默认值
                var DefaultValue = _formFieldRepo.GetAll().Where(i => i.FormId == formId && i.IsColumn && i.DefaultValue != null && i.DefaultValue != "" && !DataIndexList.Contains("`" + i.DataIndex.ToLower() + "`"));
                DefaultValue.ToList().ForEach(i =>
                {
                    sqlColumns.Append(",`" + i.DataIndex + "`");
                    switch (i.Type)
                    {
                        case "num":
                        case "bool":
                            sqlValues.Append("," + i.DefaultValue + "");
                            break;
                        default:
                            sqlValues.Append(",'" + i.DefaultValue + "'");
                            break;
                    }
                });

                if ((form.TypeId ?? "").ToLower() == FormType.f0 || (form.TypeId ?? "").ToLower() == FormType.f1)//只有自定义表才有如下默认字段
                {
                    //防止自定义表映射 fixedField
                    //List<JObject> list = _formDataRepo.syscolumnsField(form.TableName, "'modifieruserid','modificationtime','creatoruserid','creationtime','isdeleted','tenantid'", AbpSession.TenantId);
                    List<JObject> list = _formDataRepo.syscolumnsField(form.TableName, "'create_time', 'update_time', 'create_user', 'update_user', 'is_deleted', 'is_active'", AbpSession.TenantId, form.ConnectionId);
                    if (list != null && list.Count > 0)
                    {
                        if (!sqlColumns.ToString().ToLower().Contains("create_user") && list.Where(i => i["name"].ToString().ToLower().Contains("create_user")).FirstOrDefault() != null) { sqlColumns.Append(",`create_user`"); sqlValues.Append("," + AbpSession.UserId); }
                        if (!sqlColumns.ToString().ToLower().Contains("update_user") && list.Where(i => i["name"].ToString().ToLower().Contains("update_user")).FirstOrDefault() != null) { sqlColumns.Append(",`update_user`"); sqlValues.Append("," + AbpSession.UserId); }
                        if (!sqlColumns.ToString().ToLower().Contains("create_time") && list.Where(i => i["name"].ToString().ToLower().Contains("create_time")).FirstOrDefault() != null) { sqlColumns.Append(",`create_time`"); sqlValues.Append(",'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "'"); }
                        if (!sqlColumns.ToString().ToLower().Contains("update_time") && list.Where(i => i["name"].ToString().ToLower().Contains("update_time")).FirstOrDefault() != null) { sqlColumns.Append(",`update_time`"); sqlValues.Append(",'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "'"); }
                        if (!sqlColumns.ToString().ToLower().Contains("is_deleted") && list.Where(i => i["name"].ToString().ToLower().Contains("is_deleted")).FirstOrDefault() != null) { sqlColumns.Append(",`is_deleted`"); sqlValues.Append(",0"); }
                        if (!sqlColumns.ToString().ToLower().Contains("is_active") && list.Where(i => i["name"].ToString().ToLower().Contains("is_active")).FirstOrDefault() != null) { sqlColumns.Append(",`is_active`"); sqlValues.Append(",1"); }
                    }
                }
                bool result = false;
                result = _formDataRepo.CreateForm(form.TableName, sqlColumns.Remove(0, 1), sqlValues.Remove(0, 1), AbpSession.TenantId, form.ConnectionId, out sqlStr);
                if (result && input != null && input.Inform != null)
                {
                    if (_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), _notificationAppService.GetFollowNotificationName(formId)))
                    {
                        curNode = (JProperty)input.Inform.First;
                        string NotInform = form.Name + "新增一条数据，列表为：【";
                        while (curNode != null)
                        {
                            if (curNode.Name.ToLower() == "formid")
                            {
                                curNode = (JProperty)curNode.Next;
                                continue;
                            }
                            if (curNode.Name.ToLower() == primaryKay) NotInform += "数据标识:" + curNode.Value + ";";
                            else NotInform += curNode.Name + ":" + curNode.Value + ";";
                            curNode = (JProperty)curNode.Next;
                        }
                        NotInform += "】 添加时间" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                        _notificationAppService.Publish_DataChanged(new Notification.Dto.FollowDataChangedNotificationData(formId, form.Name, "添加", "，" + input.Para.ToString() + "", "")).Wait();
                    }
                }
                // _workflowBuilder.DoWorkFlow();
                return primaryValue;

            }
            catch (Exception ex)
            {
                //throw new UserFriendlyException("添加出错!" + ex.ToString() + string.Format("\r\nSql：" + insert into [{0}]({1}) values({2})", form?.TableName, sqlColumns, sqlValues));
                throw new UserFriendlyException("添加出错!" + ex.Message, ex.ToString() + "\r\nSql：" + sqlStr);
            }
        }

        /// <summary>
        //  自定义添加，实时添加表单数据，遇到时间戳列占不管
        //   *-------Formatter配置格式  关联的类FieldRulePart-------------
        //   [
        //     {
        //         "PartType":"dt",
        //         "OrderNo":"1",
        //         "FieldId":"",
        //         "PartValue":"yyMMdd"
        //     },
        //     {
        //         "PartType":"SerNo",
        //         "OrderNo":"3",
        //         "FieldId":"",
        //         "PartValue":"5"
        //     },
        //     {
        //         "PartType":"ff",
        //         "OrderNo":"2",
        //         "FieldId":"ab58f013-26cd-4803-b7d3-9985eafbb77e",
        //         "PartValue":""
        //     }
        //     ]
        // -------------------------------------------------------------*/
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public string Create3(FormOperateInput input)
        {
            List<SubListDto> sublist = new List<SubListDto>();//关联明细数据
            List<TagsDto> tagsList = new List<TagsDto>();//关联明细数据

            // 执行的sql 语句
            string sqlStr = string.Empty;

            try
            {
                if (AbpSession.UserId == null)
                {
                    throw new UserFriendlyException(string.Format("登录信息失效，请重新登录！"));
                }
                string[] fixedField = { "create_time", "update_time", "create_user", "update_user", "is_deleted", "is_active" };
                JProperty curNode = (JProperty)input.Para.First;
                StringBuilder sqlColumns = new StringBuilder();
                StringBuilder sqlValues = new StringBuilder();
                string primaryValue = "";
                string formId = input.FormId;
                Form form = _formRepo.FirstOrDefault(formId);
                List<FormField> formFields = _formFieldRepo.GetAllList(i => i.FormId == formId);
                string primaryKay = string.IsNullOrEmpty(form.PrimaryKey) ? "_id" : form.PrimaryKey;
                if (form != null && (form.TypeId.ToLower() == FormType.f3 || form.TypeId.ToLower() == FormType.f4))
                    throw new UserFriendlyException(string.Format("当前表单类型不支持此操作，请检查此表单设计功能！"));
                bool IsHavePrimaryKay = false;
                bool IsOnly = false;
                string strWhere = string.Empty;
                Dictionary<string, object> keyValuePairs = new Dictionary<string, object>();
                while (curNode != null)
                {
                    if (curNode.Name == null || curNode.Name.ToLower() == "_formid") { curNode = (JProperty)curNode.Next; continue; }

                    if ((form.TypeId ?? "").ToLower() == FormType.f0)   //定义表，固定的字段从前端中已传入并且值为空，则重复赋值
                    {
                        if (fixedField.Contains(curNode.Name.ToLower()))
                        {
                            if (string.IsNullOrEmpty((curNode.Value ?? "").ToString())) { curNode = (JProperty)curNode.Next; continue; }
                        }
                    }
                    if (formFields != null)
                    {
                        //获取配置的值
                        var ff = formFields.FirstOrDefault(i => i.DataIndex.ToLower() == curNode.Name.ToLower());
                        if (ff == null) { curNode = (JProperty)curNode.Next; continue; }
                        if (ff != null && !ff.IsColumn) { curNode = (JProperty)curNode.Next; continue; }    //关联显示字段不添加
                        //if (ff != null && ff.RelaType.Trim() == "2") { curNode = (JProperty)curNode.Next; continue; }    //关联显示字段不添加

                        if (ff.Type.Trim() == "sublist")
                        {
                            if (curNode.HasValues)
                            {
                                if (!string.IsNullOrEmpty(curNode.Value.ToString()))
                                {
                                    sublist.Add(new SubListDto() { SubFormId = ff.RelaFormId, SubDatas = (JArray)curNode.Value, RelaFieldId = ff.RelaFieldId });
                                }
                                else
                                {
                                    sublist.Add(new SubListDto() { SubFormId = ff.RelaFormId, SubDatas = new JArray() { }, RelaFieldId = ff.RelaFieldId });
                                }
                            }

                            curNode = (JProperty)curNode.Next; continue;
                        }    //关联显示字段不添加
                        else if (ff.Type.Trim() == "tags")
                        {
                            if (curNode.HasValues)
                            {
                                tagsList.Add(new TagsDto()
                                {
                                    TagFormId = ff.RelaFormId,
                                    TagIds = JsonConvert.DeserializeObject<List<string>>(curNode.Value.ToString()),
                                    DataFieldId = ff.RelaFieldId,
                                    TagFieldId = ff.RelaKeys
                                });
                            }
                            curNode = (JProperty)curNode.Next; continue;
                        }


                        if (!string.IsNullOrEmpty(ff.Formatter) && string.IsNullOrEmpty((curNode.Value ?? "").ToString()))
                        {
                            string PartValue = FieldPartStr(ff, formFields, input.Para, AbpSession.TenantId);
                            //if(string.IsNullOrEmpty(PartValue)) throw new UserFriendlyException(string.Format("获取自增长值失败，请检查配置以及服务是否最新版本！"));
                            keyValuePairs.Add(curNode.Name.ToLower(), PartValue);
                            sqlColumns.Append(",`" + curNode.Name + "`");
                            sqlValues.Append(",'" + PartValue + "'");
                            if (curNode.Name.ToLower() == primaryKay.ToLower())
                            {
                                IsHavePrimaryKay = true;
                                primaryValue = PartValue;
                                IsOnly = true;
                            }
                            curNode = (JProperty)curNode.Next;
                            continue;
                        }

                        keyValuePairs.Add(curNode.Name.ToLower(), curNode.Value);
                        sqlColumns.Append(",`" + curNode.Name + "`");
                        if (curNode.Name.ToLower() == primaryKay.ToLower())
                        {
                            IsHavePrimaryKay = true;
                            IsOnly = true;
                            curNode.Value = string.IsNullOrEmpty(curNode.Value.ToString()) ? Guid.NewGuid().ToString() : curNode.Value;
                            primaryValue = (curNode.Value ?? "").ToString();
                        }
                        curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("'", "\"") : curNode.Value;   //替换特殊字符, 'sql识别字符
                        curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("{", "{{") : curNode.Value;   //替换特殊字符,{ Format识别字符
                        curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("}", "}}") : curNode.Value;   //替换特殊字符,} Format识别字符
                        sqlValues.Append(",'" + curNode.Value + "'");
                        curNode = (JProperty)curNode.Next;
                    }
                }

                //检测是否存在字段值唯一
                // var FieldUniques = _formFieldRepo.GetAllList(k => k.isUnique != null && k.isUnique && k.FormId == formId).ToList();   //查找字段是否唯一值
                var FieldUniques = formFields.Where(k => (k.isUnique ?? false) == true && k.FormId == formId).ToList();   //查找字段是否唯一值
                if (FieldUniques != null && FieldUniques.Count > 0)
                {
                    foreach (var fu in FieldUniques)
                    {
                        strWhere = fu.DataIndex + "='" + keyValuePairs[fu.DataIndex.ToLower()] + "' AND IsDeleted<>1";
                        List<JObject> jObjects = _formDataRepo.GetPermissionData(form.TableName, strWhere, AbpSession.TenantId);
                        if (jObjects != null && jObjects.Count > 0)
                        {
                            throw new UserFriendlyException(string.Format(fu.Name + "`" + keyValuePairs[fu.DataIndex.ToLower()] + "]已存在，请检查重新输入！", form.TableName));
                        }
                        else continue;
                    }
                }
                if (!IsHavePrimaryKay)
                {
                    if ((form.TypeId ?? "").ToLower() == FormType.f1)   //说明是映射表
                    {
                        var jObject = _formDataRepo.syscolumns(form.TableName, primaryKay, AbpSession.TenantId, form.ConnectionId);
                        if (jObject != null)
                        {
                            //说明不是自增长和计算列
                            if (!jObject.IsAid)
                            {
                                if ((jObject.SqlType == AIOService.Dto.SqlDto.SqlColumnDtoSqlType.sqlInt))
                                {
                                    primaryValue = DateTime.Now.ToString("yyMMddHHmmssfff");
                                    sqlColumns.Append(",`" + primaryKay + "`");
                                    sqlValues.Append(",'" + primaryValue + "'");
                                }
                                else
                                {
                                    IsOnly = true;
                                    primaryValue = Guid.NewGuid().ToString();
                                    sqlColumns.Append(",`" + primaryKay + "`");
                                    sqlValues.Append(",'" + primaryValue + "'");
                                }
                            }
                        }
                        else
                        {
                            throw new UserFriendlyException(string.Format("获取表【{0}】主键失败！", form.TableName));
                        }
                    }
                    else
                    {
                        primaryValue = Guid.NewGuid().ToString();
                        IsOnly = true;
                        sqlColumns.Append(",`" + primaryKay + "`");
                        sqlValues.Append(",'" + primaryValue + "'");
                    }
                }
                if (IsOnly && !string.IsNullOrEmpty(primaryValue))
                {
                    var OnlyKey = _formRepo.IsTableFieldValue(form.TableName, " " + primaryKay + "='" + primaryValue + "'", AbpSession.TenantId, form.ConnectionId);
                    if (OnlyKey)
                    {
                        var Primary = _formFieldRepo.FirstOrDefault(i => i.DataIndex == primaryKay && !i.IsDeleted && i.FormId == formId);
                        if (Primary != null) throw new UserFriendlyException(string.Format(Primary.Name + "`" + primaryValue + "]已存在，请重新录入信息！"));
                        else throw new UserFriendlyException(string.Format("主键值[" + primaryValue + "]重复，请重新录入信息！"));
                    }
                }
                string[] DataIndexList = sqlColumns.ToString().Split(',');
                //获取默认字段，赋默认值
                var DefaultValue = _formFieldRepo.GetAll().Where(i => i.FormId == formId && i.DefaultValue != null && i.DefaultValue != "" && !DataIndexList.Contains("`" + i.DataIndex + "`"));
                DefaultValue.ToList().ForEach(i =>
                {
                    sqlColumns.Append(",`" + i.DataIndex + "`");
                    sqlValues.Append(",'" + i.DefaultValue + "'");
                });

                if ((form.TypeId ?? "").ToLower() == FormType.f0 || (form.TypeId ?? "").ToLower() == FormType.f1)//只有自定义表才有如下默认字段
                {
                    //防止自定义表映射
                    List<JObject> list = _formDataRepo.syscolumnsField(form.TableName, "'create_time', 'update_time', 'create_user', 'update_user', 'is_deleted', 'is_active'", AbpSession.TenantId, form.ConnectionId);
                    if (list != null && list.Count > 0)
                    {
                        if (!sqlColumns.ToString().ToLower().Contains("create_user") && list.Where(i => i["name"].ToString().ToLower().Contains("create_user")).FirstOrDefault() != null) { sqlColumns.Append(",`create_user`"); sqlValues.Append("," + AbpSession.UserId); }
                        if (!sqlColumns.ToString().ToLower().Contains("update_user") && list.Where(i => i["name"].ToString().ToLower().Contains("update_user")).FirstOrDefault() != null) { sqlColumns.Append(",`update_user`"); sqlValues.Append("," + AbpSession.UserId); }
                        if (!sqlColumns.ToString().ToLower().Contains("create_time") && list.Where(i => i["name"].ToString().ToLower().Contains("create_time")).FirstOrDefault() != null) { sqlColumns.Append(",`create_time`"); sqlValues.Append(",'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "'"); }
                        if (!sqlColumns.ToString().ToLower().Contains("update_time") && list.Where(i => i["name"].ToString().ToLower().Contains("update_time")).FirstOrDefault() != null) { sqlColumns.Append(",`update_time`"); sqlValues.Append(",'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "'"); }
                        if (!sqlColumns.ToString().ToLower().Contains("is_deleted") && list.Where(i => i["name"].ToString().ToLower().Contains("is_deleted")).FirstOrDefault() != null) { sqlColumns.Append(",`is_deleted`"); sqlValues.Append(",0"); }
                        if (!sqlColumns.ToString().ToLower().Contains("is_active") && list.Where(i => i["name"].ToString().ToLower().Contains("is_active")).FirstOrDefault() != null) { sqlColumns.Append(",`is_active`"); sqlValues.Append(",1"); }
                    }
                }
                bool result = false;

                result = _formDataRepo.CreateForm(form.TableName, sqlColumns.Remove(0, 1), sqlValues.Remove(0, 1), AbpSession.TenantId, form.ConnectionId, out sqlStr);
                //添加明细数据
                foreach (var sub in sublist)
                {
                    var relaField = _formFieldRepo.FirstOrDefault(i => i.Id == sub.RelaFieldId);
                    foreach (JObject item in sub.SubDatas)
                    {
                        if (!item.ContainsKey(relaField.DataIndex))//不包含主外键关系，自动添加
                        { item.Add(relaField.DataIndex, primaryValue); }
                        Create3(new FormOperateInput() { FormId = sub.SubFormId, Para = item });
                    }

                }
                //添加标签数据
                foreach (var tags in tagsList)
                {
                    var dataField = _formFieldRepo.FirstOrDefault(i => i.Id == tags.DataFieldId);
                    var tagField = _formFieldRepo.FirstOrDefault(i => i.Id == tags.TagFieldId);
                    var tagForm = _formRepo.Get(tags.TagFormId);
                    //先删除数据，再添加标签
                    _formDataRepo.ApiDeleteForm(tagForm.TableName, string.Format("{0}='{1}'", dataField.DataIndex, primaryValue), AbpSession.TenantId);
                    foreach (var item in tags.TagIds)
                    {
                        _formDataRepo.ApiCreateData(tagForm.TableName,
                            string.Format("_Id,{0},{1}", dataField.DataIndex, tagField.DataIndex),
                            string.Format("'" + Guid.NewGuid().ToString() + "','{0}','{1}'", primaryValue, item), AbpSession.TenantId);
                    }
                }


                if (result && input != null && input.Inform != null)
                {
                    if (_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), _notificationAppService.GetFollowNotificationName(formId)))
                    {
                        curNode = (JProperty)input.Inform.First;
                        string NotInform = form.Name + "新增一条数据，列表为：【";
                        while (curNode != null)
                        {
                            if (curNode.Name.ToLower() == "formid")
                            {
                                curNode = (JProperty)curNode.Next;
                                continue;
                            }
                            if (curNode.Name.ToLower() == primaryKay) NotInform += "数据标识:" + curNode.Value + ";";
                            else NotInform += curNode.Name + ":" + curNode.Value + ";";
                            curNode = (JProperty)curNode.Next;
                        }
                        NotInform += "】 添加时间" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                        _notificationAppService.Publish_DataChanged(new Notification.Dto.FollowDataChangedNotificationData(formId, form.Name, "添加", "，" + input.Para.ToString() + "", "")).Wait();
                    }
                    return primaryValue;
                }
                else
                {
                    return primaryValue;
                }
            }
            catch (Exception ex)
            {
                //throw new UserFriendlyException(ex.Message, ex.StackTrace);
                //  throw new UserFriendlyException("添加语句出错,详细请查看AIOLog日志！", string.Format("拼接语句如下：" + "insert into [{0}]({1}) values({2})", form.TableName, sqlColumns, sqlValues));
                throw new UserFriendlyException("添加出错！" + ex.Message, ex.ToString() + string.Format("拼接语句如下：" + sqlStr));
            }
        }


        /// <summary>
        /// 批量创建数据，内部循环调用Create4，公用FormId
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public List<string> BatchCreate(BatchCreateInput input)
        {
            List<string> primaryValueList = _formCrud.BatchCreate(input);
            return primaryValueList;
        }
        /// <summary>
        /// 批量为多个表单同时创建数据
        /// </summary>
        /// <param name="inputs"></param>
        /// <returns></returns>
        // public List<string> BatchCreateForMultiForm(List<OperateInput4> inputs)
        // {
        //     List<string> primaryValueList = _dataCrud.BatchCreateForMultiForm(inputs);
        //     return primaryValueList;
        // }

        /// <summary>
        /// 批量删除表单的数据
        /// </summary>
        /// <param name="input">至少包含【formid】及【_id】两个参数</param>
        /// <returns></returns>
        public bool BatchDelete(JObject input)
        {
            if (AbpSession.UserId == null)
            {
                throw new UserFriendlyException(string.Format("登录信息失效，请重新登录！"));
            }

            JProperty curNode = (JProperty)input.First;
            Form form = null;
            string formId = string.Empty;
            List<JToken> _idList = new List<JToken>();
            string primaryKay = "_id";
            while (curNode != null)
            {
                if (curNode.Name.ToLower() == "formid")
                {
                    formId = (string)curNode.Value;
                    form = _formRepo.Get(formId);
                    if (form != null && (form.TypeId.ToLower() == FormType.f3 || form.TypeId.ToLower() == FormType.f4))
                        throw new UserFriendlyException(string.Format("当前表单类型不支持此操作，请检查此表单设计功能！"));
                }
                else if (curNode.Name.ToLower() == primaryKay)
                {
                    _idList = curNode.Value.ToList();
                }
                curNode = (JProperty)curNode.Next;
            }
            if (string.IsNullOrEmpty(formId) || _idList.Count() <= 0)
            {
                string err = "数据删除请求异常，缺少必要参数！";
                err += string.IsNullOrEmpty(formId) ? "" : " 【formId】";
                err += _idList.Count() == 0 ? "" : " 【_id】";
                throw new UserFriendlyException(err);
            }
            // !!!临时关闭编辑、删除操作权限判断，后期要根据是否分配操作权限来判断，虽然前端做了判断，但不安全
            // if (!_formAuthManager.IsFormManager(formId))
            //     throw new UserFriendlyException("非管理员无法进行批量删除操作");

            if (!_formRepo.IsTableExist(form.TableName, form.ConnectionId))
            {
                throw new UserFriendlyException(string.Format("数据删除失败，表【{0}】不存在！", form.TableName));
            }
            //if (form.TypeId.ToLower() == "f1")
            //{
            primaryKay = string.IsNullOrEmpty(form.PrimaryKey) ? primaryKay : form.PrimaryKey;
            //}

            if (!_formRepo.IsColumnExist(form.TableName, primaryKay, form.ConnectionId))
            {
                throw new UserFriendlyException(string.Format("数据删除失败，表【{0}】中不存在主键列名【{1}】！", form.TableName, primaryKay));
            }
            string strIdList = Tools.listToString(_idList, ",");

            bool result = false;
            try
            {
                result = _formRepo.DeleteRow(form.TableName, primaryKay, strIdList, form.ConnectionId);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("删除语句出错,详细请查看AIOLog日志！" + ex.Message);
                //throw new UserFriendlyException("删除语句出错,详细请查看AIOLog日志！", string.Format("拼接语句如下：" + " delete {0} where {1} in ({2})", form.TableName, primaryKay, strIdList));
            }
            if (result)
            {
                //是否订阅表单
                if (_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), _notificationAppService.GetFollowNotificationName(formId)))
                {
                    if (_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), _notificationAppService.GetFollowNotificationName(formId)))
                    {
                        _notificationAppService.Publish_DataChanged(new Notification.Dto.FollowDataChangedNotificationData(formId, form.Name, "批量删除", ",已删除【" + _idList.Count + "】条数据", "")).Wait();
                    }
                }
                else
                {
                    foreach (var item in _idList)
                    {
                        //是否订阅表单中某条数据
                        if (_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), _notificationAppService.GetFollowNotificationName(formId, item.ToString())))
                        {
                            _notificationAppService.Publish_DataChanged(new Notification.Dto.FollowDataChangedNotificationData(formId, form.Name, "批量删除", ",订阅的数据已被删除,主键【" + item.ToString() + "】", "", item.ToString())).Wait();
                        }
                    }
                }
                return true;
            }
            else return false;
        }

        /// <summary>
        /// 更新自定义表单的数据
        /// </summary>
        /// <param name="input">必要参数：formid、_id 以及需要更新的列</param>
        /// <returns></returns>
        public bool Update2(FormOperateInput input)
        {
            List<TagsDto> tagsList = new List<TagsDto>();//关联标签

            if (AbpSession.UserId == null)
            {
                throw new UserFriendlyException(string.Format("登录信息失效，请重新登录！"));
            }
            JProperty curNode = (JProperty)input.Para.First;
            StringBuilder strUpdateSql = new StringBuilder();
            Dictionary<string, string> dic = new Dictionary<string, string>();
            Form form = null;
            string formId = string.Empty;
            string _id = "";
            string id = "", key = "";
            string primaryKey = "_id";
            List<FormField> formFields = null;
            Dictionary<string, object> keyValuePairs = new Dictionary<string, object>();
            while (curNode != null)
            {
                if (form == null && (curNode.Name.ToLower() == "_formid" || curNode.Name.ToLower() == "formid"))
                {
                    formId = (string)curNode.Value;
                    form = _formRepo.Get(formId);
                    if (form != null && (form.TypeId.ToLower() == FormType.f3 || form.TypeId.ToLower() == FormType.f4))
                        throw new UserFriendlyException(string.Format("当前表单类型不支持此操作，请检查此表单设计功能！"));
                    formFields = _formFieldRepo.GetAllList(i => i.FormId == formId);
                    // key = form.PrimaryKey;
                }
                else if (curNode.Name.ToLower() == "_id" || curNode.Name.ToLower() == "_dataid")
                {
                    _id = (string)curNode.Value;
                }
                else
                {
                    if (formFields != null)
                    {
                        var ff = formFields.FirstOrDefault(i => i.DataIndex.ToLower() == curNode.Name.ToLower());
                        if (ff != null)
                        {
                            if (!ff.IsColumn) { curNode = (JProperty)curNode.Next; continue; }; //关联字段
                            if (ff.Type.Trim() == "subcnt")
                            {
                                if (curNode.HasValues)
                                {
                                    tagsList.Add(new TagsDto()
                                    {
                                        TagFormId = ff.RelaFormId,
                                        TagIds = JsonConvert.DeserializeObject<List<string>>(curNode.Value.ToString()),
                                        DataFieldId = ff.RelaFieldId,
                                        TagFieldId = ff.RelaKeys
                                    });
                                }

                                curNode = (JProperty)curNode.Next; continue;
                            }
                            //非系统字段 追加
                            if (ff.DataType < 100)
                            {
                                curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("'", "\"") : curNode.Value;   //替换特殊字符, 'sql识别字符
                                curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("{", "{{") : curNode.Value;   //替换特殊字符,{ Format识别字符
                                curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("}", "}}") : curNode.Value;   //替换特殊字符,} Format识别字符
                                if (ff.Type == "num" || ff.Type == "bool") strUpdateSql.Append(",`" + curNode.Name + "`=" + curNode.Value);
                                else strUpdateSql.Append(",`" + curNode.Name + "`='" + curNode.Value + "'");
                            }
                        }
                    }


                }
                //if (curNode.Name.ToLower() == key) id = (string)curNode.Value;  //获取最原先ID值，确保ID值不可更改
                curNode = (JProperty)curNode.Next;
            }
            if (string.IsNullOrEmpty(formId) || string.IsNullOrEmpty(_id))   // _id == "0"
            {
                string err = "数据更新请求异常，缺少必要参数！";
                err += string.IsNullOrEmpty(formId) ? "" : " 【formId】不能为空 ";
                err += _id == "0" ? "" : " 【_id】不能为空 ";
                throw new UserFriendlyException(err);
            }
            if (!id.Equals(_id) && key != "" && key != null)  //映射主键，值不可随意更改，防止其它表引用
            {
                var l = _formFieldRepo.GetAll().Where(g => g.FormId == formId && g.DataIndex.ToLower() == key.ToLower()).ToList();
                if (l != null && l.Count > 0)
                    throw new UserFriendlyException(l[0].Name + "`值]为数据唯一标识，不可更改！");
                else throw new UserFriendlyException("数据唯一标识列，[值]不可更改！");
            }
            //if (form.TypeId.ToLower() == FormType.f1) 
            //{
            primaryKey = string.IsNullOrEmpty(form.PrimaryKey) ? primaryKey : form.PrimaryKey;
            //}
            if (!_formRepo.IsTableExist(form.TableName, form.ConnectionId))
            {
                throw new UserFriendlyException(string.Format("操作请求异常，表【{0}】不存在！", form.TableName));
            }
            if (!_formRepo.IsColumnExist(form.TableName, primaryKey, form.ConnectionId))
            {
                throw new UserFriendlyException(string.Format("操作请求异常，表【{0}】中不存在主键列名【{1}】！", form.TableName, primaryKey));
            }
            // !!!临时关闭编辑、删除操作权限判断，后期要根据是否分配操作权限来判断，虽然前端做了判断，但不安全
            // if (!_formAuthManager.IsFormManager(formId))
            //     throw new UserFriendlyException("非管理员无法进行默认编辑操作，请配置业务按钮，选择自定义编辑！");

            List<JObject> list = _formDataRepo.syscolumnsField(form.TableName, "'update_time','update_user'", AbpSession.TenantId, form.ConnectionId);
            if (list != null && list.Count > 0)
            {
                if (list.Where(i => i["name"].ToString().ToLower().Contains("update_user")).FirstOrDefault() != null) { strUpdateSql.Append(string.Format(",update_user='{0}'", AbpSession.UserId)); }
                if (list.Where(i => i["name"].ToString().ToLower().Contains("update_time")).FirstOrDefault() != null) { strUpdateSql.Append(string.Format(",update_time='{0}'", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))); }
            }


            bool result = false;
            var uptsql = strUpdateSql.Remove(0, 1);
            try
            {
                result = _formDataRepo.UpdatgeForm(form.TableName, uptsql, primaryKey, _id, AbpSession.TenantId, form.ConnectionId);

                foreach (var tags in tagsList)
                {
                    var dataField = _formFieldRepo.FirstOrDefault(i => i.Id == tags.DataFieldId);
                    var tagField = _formFieldRepo.FirstOrDefault(i => i.Id == tags.TagFieldId);
                    var tagForm = _formRepo.Get(tags.TagFormId);
                    //先删除数据，再添加标签
                    _formDataRepo.ApiDeleteForm(tagForm.TableName, string.Format("{0}='{1}'", dataField.DataIndex, primaryKey), AbpSession.TenantId);
                    foreach (var item in tags.TagIds)
                    {
                        _formDataRepo.ApiCreateData(tagForm.TableName,
                            string.Format("{0},{1}", dataField.DataIndex, tagField.DataIndex),
                            string.Format("'{0}','{1}'", primaryKey, item), AbpSession.TenantId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("编辑出错！" + ex.Message, ex.ToString() + string.Format("拼接语句如下：" + " update `{0}` set {1} where `{2}`= '{3}'", form.TableName, uptsql, primaryKey, _id));
            }
            if (result && input != null && input.Inform != null)
            {
                //是否订阅表单
                if (_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), _notificationAppService.GetFollowNotificationName(formId)))
                {
                    curNode = (JProperty)input.Inform.First;
                    string NotInform = form.Name + "更新一条数据，列表为：【";
                    while (curNode != null)
                    {
                        if (curNode.Name.ToLower() == "formid")
                        {
                            curNode = (JProperty)curNode.Next;
                            continue;
                        }
                        if (curNode.Name.ToLower() == primaryKey) NotInform += "数据标识:" + curNode.Value + ";";
                        else NotInform += curNode.Name + ":" + curNode.Value + ";";
                        curNode = (JProperty)curNode.Next;
                    }
                    NotInform += "】 更新时间" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    _notificationAppService.Publish_DataChanged(new Notification.Dto.FollowDataChangedNotificationData(formId, form.Name, "编辑", "，" + NotInform + "", "")).Wait();
                }
                else
                {
                    //是否订阅表单中某条数据
                    if (_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), _notificationAppService.GetFollowNotificationName(formId, _id)))
                    {
                        curNode = (JProperty)input.Inform.First;
                        string NotInform = "数据标识为【" + _id + "】,";
                        while (curNode != null)
                        {
                            if (curNode.Name.ToLower() == "formid" || curNode.Name.ToLower() == primaryKey)
                            {
                                curNode = (JProperty)curNode.Next;
                                continue;
                            }
                            else NotInform += curNode.Name + "更改为【" + curNode.Value + "】";
                            curNode = (JProperty)curNode.Next;
                        }
                        NotInform += "】 更新时间" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                        _notificationAppService.Publish_DataChanged(new Notification.Dto.FollowDataChangedNotificationData(formId, form.Name, "修改", "，" + NotInform + "", input.Inform.ToString(), _id)).Wait();
                    }
                }
                return true;
            }
            else return false;
        }

        /// <summary>
        /// 更新自定义表单的数据
        /// </summary>
        /// <param name="input">必要参数：formid、_id 以及需要更新的列</param>
        /// <returns></returns>
        public bool Update3(FormOperateInput input)
        {
            List<TagsDto> tagsList = new List<TagsDto>();//关联标签
            if (AbpSession.UserId == null)
            {
                throw new UserFriendlyException(string.Format("登录信息失效，请重新登录！"));
            }
            if (string.IsNullOrEmpty(input.FormId))   // _id == "0"
            {
                throw new UserFriendlyException("【formId】不能为空 ");
            }
            JProperty curNode = (JProperty)input.Para.First;
            StringBuilder strUpdateSql = new StringBuilder();
            Dictionary<string, string> dic = new Dictionary<string, string>();
            string formId = input.FormId;
            Form form = _formRepo.FirstOrDefault(i => i.Id == formId);
            if (form == null) throw new UserFriendlyException("未找到对应的表单，formId:" + formId);
            if ((form.TypeId.ToLower() == FormType.f3 || form.TypeId.ToLower() == FormType.f4))
                throw new UserFriendlyException(string.Format("当前表单类型不支持此操作，请检查此表单设计功能！"));
            List<FormField> formFields = _formFieldRepo.GetAllList(i => i.FormId == formId);

            string _id = "";
            string id = "", key = "";
            string primaryKey = "_id";
            Dictionary<string, object> keyValuePairs = new Dictionary<string, object>();
            while (curNode != null)
            {
                //  是不是主键字段
                if (curNode.Name.ToLower() == "_dataid")
                {
                    List<string> ids = new List<string>();


                    if (curNode.Value.ToString().Contains('[') && curNode.Value.ToString().Contains(']'))
                    {
                        ids = JsonConvert.DeserializeObject<List<string>>(curNode.Value.ToString());
                    }
                    else
                    {
                        ids.Add(curNode.Value.ToString());
                    }



                    ids.ForEach(x => _id += "'" + x + "',");
                    _id = _id.TrimEnd(',');

                }
                else
                {
                    if (formFields != null)
                    {
                        var ff = formFields.FirstOrDefault(i => i.DataIndex.ToLower() == curNode.Name.ToLower());
                        if (ff != null) // 需要更新的字段
                        {
                            if (!ff.IsColumn) { curNode = (JProperty)curNode.Next; continue; }; //是否是数据列
                            if (ff.Type.Trim() == "tags")
                            {
                                if (curNode.HasValues)
                                {
                                    tagsList.Add(new TagsDto()
                                    {
                                        TagFormId = ff.RelaFormId,
                                        TagIds = JsonConvert.DeserializeObject<List<string>>(curNode.Value.ToString()),
                                        DataFieldId = ff.RelaFieldId,
                                        TagFieldId = ff.RelaKeys
                                    });
                                }
                                curNode = (JProperty)curNode.Next; continue;
                            }
                            //非系统字段 追加
                            if (ff.DataType < 100)
                            {
                                curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("'", "\"") : curNode.Value;   //替换特殊字符, 'sql识别字符
                                curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("{", "{{") : curNode.Value;   //替换特殊字符,{ Format识别字符
                                curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("}", "}}") : curNode.Value;   //替换特殊字符,} Format识别字符
                                strUpdateSql.Append(",`" + curNode.Name + "`='" + curNode.Value + "'");
                            }
                        }
                    }
                    //curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("'", "\"") : curNode.Value;   //替换特殊字符, 'sql识别字符
                    //curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("{", "{{") : curNode.Value;   //替换特殊字符,{ Format识别字符
                    //curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("}", "}}") : curNode.Value;   //替换特殊字符,} Format识别字符
                    //strUpdateSql.Append(",`" + curNode.Name + "`='" + curNode.Value + "'");
                }
                //if (curNode.Name.ToLower() == key) id = (string)curNode.Value;  //获取最原先ID值，确保ID值不可更改
                curNode = (JProperty)curNode.Next;
            }
            if (string.IsNullOrEmpty(formId) || string.IsNullOrEmpty(_id))   // _id == "0"
            {
                string err = "数据更新请求异常，缺少必要参数！";
                err += string.IsNullOrEmpty(formId) ? "" : " 【formId】不能为空 ";
                err += _id == "0" ? "" : " 【_id】不能为空 ";
                throw new UserFriendlyException(err);
            }
            if (!id.Equals(_id) && key != "" && key != null)  //映射主键，值不可随意更改，防止其它表引用
            {
                var l = _formFieldRepo.GetAll().Where(g => g.FormId == formId && g.DataIndex.ToLower() == key.ToLower()).ToList();
                if (l != null && l.Count > 0)
                    throw new UserFriendlyException(l[0].Name + "`值]为数据唯一标识，不可更改！");
                else throw new UserFriendlyException("数据唯一标识列，[值]不可更改！");
            }
            //if (form.TypeId.ToLower() == FormType.f1) 
            //{
            primaryKey = string.IsNullOrEmpty(form.PrimaryKey) ? primaryKey : form.PrimaryKey;
            //}
            if (!_formRepo.IsTableExist(form.TableName, form.ConnectionId))
            {
                throw new UserFriendlyException(string.Format("操作请求异常，表【{0}】不存在！", form.TableName));
            }
            if (!_formRepo.IsColumnExist(form.TableName, primaryKey, form.ConnectionId))
            {
                throw new UserFriendlyException(string.Format("操作请求异常，表【{0}】中不存在主键列名【{1}】！", form.TableName, primaryKey));
            }

            List<JObject> list = _formDataRepo.syscolumnsField(form.TableName, "'update_time','update_user'", AbpSession.TenantId, form.ConnectionId);
            if (list != null && list.Count > 0)
            {
                if (list.Where(i => i["name"].ToString().ToLower().Contains("update_time")).FirstOrDefault() != null) { if (strUpdateSql.Length > 0) strUpdateSql.Append(string.Format(",update_user='{0}'", AbpSession.UserId)); }
                if (list.Where(i => i["name"].ToString().ToLower().Contains("update_user")).FirstOrDefault() != null) { if (strUpdateSql.Length > 0) strUpdateSql.Append(string.Format(",update_time='{0}'", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))); }
            }
            // 添加 系统字段的数据更新
            //if (strUpdateSql.Length > 0) strUpdateSql.Append(string.Format(",update_user={0},update_time='{1}'", AbpSession.UserId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
            bool result = false;
            var uptsql = strUpdateSql.Remove(0, 1);
            try
            {
                //result = _formDataRepo.UpdatgeForm(form.TableName, uptsql, primaryKey, _id, AbpSession.TenantId, form.ConnectionId);
                result = _formDataRepo.ApiUpdatgeForm(form.TableName, uptsql, primaryKey, _id, AbpSession.TenantId, form.ConnectionId) > 0;
                if (!result) throw new Exception("更新失败");
                foreach (var tags in tagsList)
                {
                    var dataField = _formFieldRepo.FirstOrDefault(i => i.Id == tags.DataFieldId);
                    var tagField = _formFieldRepo.FirstOrDefault(i => i.Id == tags.TagFieldId);
                    var tagForm = _formRepo.Get(tags.TagFormId);
                    //先删除数据，再添加标签
                    _formDataRepo.ApiDeleteForm(tagForm.TableName, string.Format("{0}='{1}'", dataField.DataIndex, _id), AbpSession.TenantId);
                    foreach (var item in tags.TagIds)
                    {
                        _formDataRepo.ApiCreateData(tagForm.TableName,
                            string.Format("_Id,{0},{1}", dataField.DataIndex, tagField.DataIndex),
                            string.Format("'" + Guid.NewGuid().ToString() + "','{0}','{1}'", _id, item), AbpSession.TenantId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("编辑出错!" + ex.Message, ex.ToString() + string.Format("拼接语句如下：" + " update `{0}` set {1} where `{2}`= '{3}'", form.TableName, uptsql, primaryKey, _id));
            }
            if (result && input != null && input.Inform != null)
            {
                //是否订阅表单
                if (_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), _notificationAppService.GetFollowNotificationName(formId)))
                {
                    curNode = (JProperty)input.Inform.First;
                    string NotInform = form.Name + "更新一条数据，列表为：【";
                    while (curNode != null)
                    {
                        if (curNode.Name.ToLower() == "formid")
                        {
                            curNode = (JProperty)curNode.Next;
                            continue;
                        }
                        if (curNode.Name.ToLower() == primaryKey) NotInform += "数据标识:" + curNode.Value + ";";
                        else NotInform += curNode.Name + ":" + curNode.Value + ";";
                        curNode = (JProperty)curNode.Next;
                    }
                    NotInform += "】 更新时间" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    _notificationAppService.Publish_DataChanged(new Notification.Dto.FollowDataChangedNotificationData(formId, form.Name, "编辑", "，" + NotInform + "", "")).Wait();
                }
                else
                {
                    //是否订阅表单中某条数据
                    if (_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), _notificationAppService.GetFollowNotificationName(formId, _id)))
                    {
                        curNode = (JProperty)input.Inform.First;
                        string NotInform = "数据标识为【" + _id + "】,";
                        while (curNode != null)
                        {
                            if (curNode.Name.ToLower() == "formid" || curNode.Name.ToLower() == primaryKey)
                            {
                                curNode = (JProperty)curNode.Next;
                                continue;
                            }
                            else NotInform += curNode.Name + "更改为【" + curNode.Value + "】";
                            curNode = (JProperty)curNode.Next;
                        }
                        NotInform += "】 更新时间" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                        _notificationAppService.Publish_DataChanged(new Notification.Dto.FollowDataChangedNotificationData(formId, form.Name, "修改", "，" + NotInform + "", input.Inform.ToString(), _id)).Wait();
                    }
                }
                return true;
            }
            else return false;
        }


        /// <summary>
        /// 按钮操作总入口
        /// </summary>
        [Obsolete("计划作废，切换到FormOperate/Operate，逻辑归到工作流，.core项目中")]
        public OperateResultDto Operate(OperateInput input)
        {
            OperateResultDto dto = new OperateResultDto { Code = "-1" };
            var inputJson = JsonConvert.SerializeObject(input);

            // 共享数据的 数据字典
            Dictionary<string, string> dataShare = new Dictionary<string, string>();
            var operStepList = _formOperateStepRepo.GetAllList(i => i.PId == input._operateId && i.IsDeleted == false).OrderBy(i => i.OrderNo).ToList();
            if (operStepList.Count > 0)
            {
                foreach (var item in operStepList)
                {

                    input._operateId = item.OperateId;
                    OperateInput input2 = JsonConvert.DeserializeObject<OperateInput>(inputJson);
                    input2._operateId = item.OperateId;
                    dto = OperateStep(input2, ref dataShare);
                }
            }
            else
            {
                dto = OperateStep(input, ref dataShare);
            }
            return dto;
        }

        /// <summary>
        /// 按钮操作分步骤执行
        /// </summary>
        /// <param name="input"></param>
        /// <param name="dataShare"></param>
        /// <returns></returns>
        [Obsolete("计划作废，主入口Operate已迁移到FormOperate/Operate，逻辑归到工作流，.core项目中")]
        private OperateResultDto OperateStep(OperateInput input, ref Dictionary<string, string> dataShare)
        {
            #region 参数表单的参数 共享化 获得占位符的入参列表
            {
                List<FormOperateDataShare> formOperateDataShare_in = _formOperateDataShareRepo.GetAllList(x => x.OperateId == input._operateId && x.Type == "2");
                foreach (var item in formOperateDataShare_in)
                {
                    //JObject json = input._pars;
                    JObject json = JObject.Parse(JsonConvert.SerializeObject(input));
                    string key = "#." + item.Id + "." + item.OperateId;
                    string value = "";
                    JToken jToken = json.SelectToken(item.ValuePath);
                    if (jToken != null)
                    {
                        value = jToken.Value<string>();
                        dataShare.Add(key, value);
                    }
                }
            }
            #endregion

            //添加日志  MsgLog
            if (string.IsNullOrEmpty(input._formId)) throw new UserFriendlyException(LogType.lt901, "缺少参数FormId");

            Form _form = _formRepo.FirstOrDefault(input._formId);
            if (_form == null || string.IsNullOrEmpty(_form.Id)) throw new UserFriendlyException("缺少参数FormId");

            var FormOper = _formOperateRepository.FirstOrDefault(i => i.Id == input._operateId);

            if (FormOper == null) throw new UserFriendlyException("未检测此【" + input._operateName + "】相关信息！");

            // ！！！临时关闭操作权限判断，后期要根据是否分配操作权限来判断，虽然前端做了判断，但不安全
            // if (!_formAuthManager.isCanOperate(input._operateId)) throw new UserFriendlyException("您无此操作权限！");

            if (string.IsNullOrEmpty(FormOper.TypeId)) throw new UserFriendlyException("此【" + input._operateName + "】类型无法识别！");

            if (input._pars == null) input._pars = new JObject();
            //input._pars.Add("_formId", input._formId);   /*  _formId 是主表的  formId 是参数表单 */
            string[] strPara = { "_formId", "_userId", "_tenantId", "_dataId", "_id" };
            switch (FormOper.DataIndex ?? 0)
            {
                case -1:   //子步骤不判断有效性
                    break;
                case 0:   //无参
                    break;
                case 1:  //单行

                    if ((input._dataId == null || input._dataId.Count == 0 || input._dataId.Count > 1)) throw new UserFriendlyException("请选择一条数据！");

                    input._pars.Add("_dataId", input._dataId[0]);
                    break;
                case 2:  //多行

                    if (input._dataId == null || input._dataId.Count == 0) throw new UserFriendlyException("请至少选择一条数据！");

                    JArray jArray = new JArray();
                    foreach (string value in input._dataId)
                    {
                        jArray.Add(value);
                    }
                    input._pars.Add("_dataId", jArray);  //数组
                    break;
                default:
                    throw new UserFriendlyException("按钮DataIndex值无法识别！");
            }
            OperateResultDto dto = new OperateResultDto();

            //获取合法数据筛选条件，判断是否具有数据操作权限
            if (!string.IsNullOrWhiteSpace(FormOper.DataFilter))
            {
                List<FilterConfig> filterconfigs = JsonConvert.DeserializeObject<List<FilterConfig>>(FormOper.DataFilter);

                foreach (var config in filterconfigs)
                {
                    var filterDto = new QryFormDataInput() { Ids = input._dataId, FormId = input._formId, ColumnList = config.Filters, GroupFieldIds = config.GroupFieldIds };
                    var filterCnt = _dataFilterApp.CountData(filterDto);
                    if ((config.Type == "0" && filterCnt != input._dataId.Count) || (config.Type == "1" && filterCnt != 1))
                    {
                        throw new UserFriendlyException(config.ErrorMsg);
                        // dto.Code = "-1"; dto.Msg = new JObject(); dto.Msg.Add("Msg", config.ErrorMsg);
                        // dto.msgId = input._msgId;
                        // return dto;
                    }
                }
            }

            //if (input._dataId != null && input._dataId.Count > 0) {  input._pars.Add("_dataId", input._dataId[0]); }
            var user = UserManager.GetUserByIdAsync(AbpSession.UserId.Value).Result;

            // 获得api 的  入参列表 有入参表数据  从共享数据获取  否则使用默认方式
            List<FormOperateParameter> formOperateParameters = _formOperateParameterRepo.GetAllList(x => x.OperateId == FormOper.Id).OrderBy(x => x.OrderNum).ToList();

            // 判断出参的结果值 是否有需要共享的结构化数据
            List<FormOperateDataShare> formOperateDataShare = _formOperateDataShareRepo.GetAllList(x => x.OperateId == input._operateId && x.Type == "1");
            // 工作流配置不为空
            if (!string.IsNullOrEmpty(FormOper.Workflow)) return _workflowBuilder.Operate(input);
            switch (FormOper.TypeId)
            {

                #region PROC
                case "proc": //调用存储过程
                    input._pars.Add("_userId", AbpSession.UserId);
                    input._pars.Add("_tenantId", AbpSession.TenantId);
                    string SetPrimaryKey = string.Empty;
                    if (input._dataId != null)
                    {
                        foreach (var value in input._dataId)
                        {
                            if (!string.IsNullOrEmpty(value) && value != "0")
                                SetPrimaryKey += "" + value + ",";
                        }
                    }
                    if (!string.IsNullOrEmpty(SetPrimaryKey))
                    {
                        SetPrimaryKey = SetPrimaryKey.Substring(0, SetPrimaryKey.Length - 1);
                    }
                    string ProcName = string.IsNullOrEmpty(FormOper.ApiAddress) ? ("Operate_" + input._operateId.ToString()) : FormOper.ApiAddress;
                    Dictionary<string, object> iPars = new Dictionary<string, object>(); //定义额外参数，存储过程参数命名:@_参数名
                    if (input._pars != null && input._pars.Count > 0)
                    {
                        JProperty keyPara = (JProperty)input._pars.First;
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
                    if (!_formRepo.IsProcNameExist(ProcName, AbpSession.TenantId, _form.ConnectionId)) //
                    {
                        _formRepo.CreateOperate(ProcName, iPars, AbpSession.TenantId, _form.ConnectionId);
                    }

                    var obj = _formRepo.Operate(ProcName, input._formId, SetPrimaryKey, input._operateId.ToString(), input._operateName, Convert.ToInt32(AbpSession.UserId == null ? 0 : AbpSession.UserId), (AbpSession.TenantId ?? 0), iPars, _form.ConnectionId);
                    if (obj == null || obj.Count == 0)
                    {
                        throw new UserFriendlyException("获取存储过程业务错误！");
                    }
                    if (obj.ContainsKey("Code")) { dto.Code = obj["Code"].ToString(); }
                    if (obj.ContainsKey("Msg")) { if (dto.Msg == null) dto.Msg = new JObject(); dto.Msg.Add("Msg", obj["Msg"].ToString()); }

                    try
                    {
                        if (dto.Code == "-1")
                        {
                            //_operLogRepo.Create(new OperLog()
                            //{
                            //    Id = Guid.NewGuid().ToString(),
                            //    FormId = input._formId,
                            //    TenantId = AbpSession.TenantId ?? 0,
                            //    Uid = AbpSession.UserId ?? 0,
                            //    AidTime=DateTime.Now,
                            //    Describe = DateTime.Now + "时间段," + (user.UserName ?? "用户") + "触发了【" + input._operateName + "】按钮，返回结果：Code:-1,Msg:" + obj["Msg"].ToString()
                            //});
                            throw new UserFriendlyException(obj["Msg"].ToString());
                        }
                        else
                        {
                            // 判断返回的结果值 是否有需要共享的结构化数据
                            //List<FormOperateDataShare> formOperateDataShare = _formOperateDataShareRepo.GetAllList(x => x.OperateId == input._operateId && x.Type == "1");
                            if (formOperateDataShare.Count > 0)
                            {
                                Form formEntity = _formRepo.Get(input._formId);
                                // 获得主键实体
                                List<FormField> formFields = _formFieldRepo.GetAllList(x => x.FormId == formEntity.Id && x.DataIndex == formEntity.PrimaryKey);
                                if (formFields.Count > 0)
                                {
                                    string key_field = formFields[0].Id;
                                    QryFormDataInput qryFormDataInput = new QryFormDataInput
                                    {
                                        FormId = input._formId
                                    };
                                    QryColumn qryColumn = new QryColumn
                                    {
                                        Id = key_field,
                                        QryType = FilterTypes.Id
                                    };
                                    List<string> Values = new List<string> { input._pars["_dataId"].Value<string>() };
                                    qryColumn.Value = Values;

                                    List<QryColumn> qryColumns = new List<QryColumn> { qryColumn };
                                    qryFormDataInput.ColumnList = qryColumns;
                                    var data = _dataFilterApp.Query(qryFormDataInput);

                                    dto = new OperateResultDto() { Code = "1", Msg = new JObject() };
                                    // 返回改条记录行数据
                                    dto.Msg.Add("Msg", JObject.Parse(JsonConvert.SerializeObject(data)));
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new UserFriendlyException(ex.Message);
                    }
                    if (dto != null && !string.IsNullOrEmpty(dto.Code))
                    {
                        if (input._dataId != null && input._dataId.Count > 0)
                        {
                            if (_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), _notificationAppService.GetFollowNotificationName(_form.Id)))
                            {
                                _notificationAppService.Publish_DataChanged(new Notification.Dto.FollowDataChangedNotificationData(_form.Id, _form.Name, input._operateName, "，分别传递主键值【" + SetPrimaryKey + "】", "")).Wait();
                            }
                            else
                            {
                                foreach (var value in input._dataId)
                                {
                                    if (_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), _notificationAppService.GetFollowNotificationName(_form.Id, value)))
                                    {
                                        _notificationAppService.Publish_DataChanged(new Notification.Dto.FollowDataChangedNotificationData(_form.Id, _form.Name, input._operateName, "，传递的主键值【" + value + "】", "", value)).Wait();
                                    }
                                }
                            }
                        }
                        else
                        {
                            //是否订阅表单
                            if (_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), _notificationAppService.GetFollowNotificationName(_form.Id)))
                            {
                                _notificationAppService.Publish_DataChanged(new Notification.Dto.FollowDataChangedNotificationData(_form.Id, _form.Name, input._operateName, "", ""));
                            }
                        }
                    }

                    break;
                #endregion

                #region API
                case "api":  //调用api     
                    input._pars.Add("_userId", AbpSession.UserId);
                    input._pars.Add("_tenantId", AbpSession.TenantId);
                    if (formOperateParameters.Count > 0)  // 判断是否通过参数表单入参
                    {
                        dto = APIMethodNew(FormOper, formOperateParameters, dataShare);
                    }
                    else
                    {
                        dto = APIMethod(input, _form, FormOper);
                    }

                    break;
                #endregion

                #region APIADD
                case "apiAdd":   /* _formid->表单Id,_userid->当前登录用户,_tenantid->当前登录租户； 是固定列,其它传入的列必须与当前表列名相同*/
                    string pryKey = "";
                    // 返回的结果dto
                    dto = new OperateResultDto() { Code = "1", Msg = new JObject() };

                    if (formOperateParameters.Count > 0)  // 判断是否通过参数表单入参
                    {
                        JObject jObject = GetApiParam(formOperateParameters, dataShare);
                        string json = jObject.ToString();
                        FormOperateInput _formOperInputDto = JsonConvert.DeserializeObject<FormOperateInput>(json);
                        pryKey = Create3(_formOperInputDto);
                    }
                    else
                    {
                        pryKey = Create3(new FormOperateInput() { FormId = input._formId, Para = input._pars });
                    }

                    if (formOperateDataShare.Count > 0)
                    {
                        // 指定获得主键值
                        dto.Msg.Add("_dataId", pryKey);
                    }
                    else
                    {
                        dto.Msg.Add("Msg", "添加成功！主键为:" + pryKey);
                    }
                    break;
                case "apiAdd-old":   /* _formid->表单Id,_userid->当前登录用户,_tenantid->当前登录租户； 是固定列,其它传入的列必须与当前表列名相同*/
                    Create3(new FormOperateInput() { FormId = input._formId, Para = input._pars });
                    var res = new OperateResultDto() { Code = "1", Msg = new JObject() };
                    res.Msg.Add("Msg", "添加成功！");
                    return res;
                    if (dto == null) dto = new OperateResultDto();
                    if (input._pars == null)
                    {
                        dto.Code = "-1";
                        dto.msgId = input._msgId;
                        if (dto.Msg == null)
                            dto.Msg = new JObject() { };
                        dto.Msg.Add("Msg", "请传入表单参数！");
                        return dto;
                    }
                    if (string.IsNullOrEmpty(FormOper.ApiAddress))
                    {
                        dto.Code = "-1";
                        dto.msgId = input._msgId;
                        if (dto.Msg == null)
                            dto.Msg = new JObject() { };
                        dto.Msg.Add("Msg", "请维护服务请求地址，方法名后台自动追加！");
                        return dto;
                    }
                    // FormOper.ApiAddress += "/apiAdd";
                    dto = APIMethod(input, _form, FormOper);
                    break;
                #endregion

                #region APIEDIT 根据ID批量更新
                case "apiEdit":
                    bool bl = false; //  自定义更新是否成功
                    if (formOperateParameters.Count > 0)  // 判断是否通过参数表单入参
                    {
                        JObject jObject = GetApiParam(formOperateParameters, dataShare);

                        string json = jObject.ToString();
                        FormOperateInput _formOperInputDto = JsonConvert.DeserializeObject<FormOperateInput>(json);

                        bl = Update3(_formOperInputDto);
                    }
                    else
                    {
                        bl = Update3(new FormOperateInput() { FormId = input._formId, Para = input._pars });
                    }
                    //if (!bl)
                    //{
                    //    dto = new OperateResultDto() { Code = "-1", Msg = new JObject() };
                    //    dto.Msg.Add("Msg", "ApiEdit操作失败!!！");
                    //}

                    // 判断返回的结果值 是否有需要共享的结构化数据
                    //List<FormOperateDataShare> formOperateDataShare = _formOperateDataShareRepo.GetAllList(x => x.OperateId == input._operateId && x.Type == "1");
                    if (formOperateDataShare.Count > 0)
                    {
                        Form formEntity = _formRepo.Get(input._formId);
                        // 获得主键实体
                        List<FormField> formFields = _formFieldRepo.GetAllList(x => x.FormId == formEntity.Id && x.DataIndex == formEntity.PrimaryKey);
                        if (formFields.Count > 0)
                        {
                            string key_field = formFields[0].Id;
                            QryFormDataInput qryFormDataInput = new QryFormDataInput
                            {
                                FormId = input._formId
                            };
                            QryColumn qryColumn = new QryColumn
                            {
                                Id = key_field,
                                QryType = FilterTypes.Id
                            };
                            List<string> Values = new List<string>
                            {
                                input._pars["_dataId"][0].Value<string>()
                            };
                            qryColumn.Value = Values;

                            List<QryColumn> qryColumns = new List<QryColumn>
                            {
                                qryColumn
                            };
                            qryFormDataInput.ColumnList = qryColumns;
                            var data = _dataFilterApp.Query(qryFormDataInput);

                            dto = new OperateResultDto() { Code = "1", Msg = new JObject() };
                            // 返回改条记录行数据
                            //dto.Msg = data.Items[0];
                            dto.Msg.Add("Msg", JObject.Parse(JsonConvert.SerializeObject(data)));

                            //_aioLogRepo.InsertAsync(new AIOLog() { Msg = "1_dataFilterApp.Query调用", Detail = dto.Msg.ToString(), LogType = LogType.lt900 });
                        }
                    }
                    else
                    {
                        dto = new OperateResultDto() { Code = "1", Msg = new JObject() };
                        dto.Msg.Add("Msg", "修改成功！");
                    }
                    break;
                case "apiEdit-旧版本保留":
                    Update3(new FormOperateInput() { FormId = input._formId, Para = input._pars });
                    var res2 = new OperateResultDto() { Code = "1", Msg = new JObject() };
                    res2.Msg.Add("Msg", "修改成功！");
                    return res2;
                    // apiEdit(input._pars);
                    if (dto == null) dto = new OperateResultDto();
                    if (input._pars == null)
                    {
                        dto.Code = "-1";
                        dto.msgId = input._msgId;
                        if (dto.Msg == null)
                            dto.Msg = new JObject() { };
                        dto.Msg.Add("Msg", "请传入表单参数！");
                        return dto;
                    }
                    if (string.IsNullOrEmpty(FormOper.ApiAddress))
                    {
                        dto.Code = "-1";
                        dto.msgId = input._msgId;
                        if (dto.Msg == null)
                            dto.Msg = new JObject() { };
                        dto.Msg.Add("Msg", "请维护服务请求地址，方法名后台自动追加！");
                        return dto;
                    }
                    // FormOper.ApiAddress += "/apiEdit";
                    dto = APIMethod(input, _form, FormOper);
                    break;
                #endregion

                #region APIDELETE 根据任意条件删除。(自定表，支持逻辑删除，映射表批量删除)
                case "apiDelete":  /* _formid->表单Id,_userid->当前登录用户,_tenantid->当前登录租户； 是固定列,其它传入的列必须与当前表列名相同*/
                    if (dto == null) dto = new OperateResultDto();
                    if (input._pars == null)
                    {
                        dto.Code = "-1";
                        dto.msgId = input._msgId;
                        if (dto.Msg == null)
                            dto.Msg = new JObject() { };
                        dto.Msg.Add("Msg", "请传入表单参数！");
                        return dto;
                    }
                    if (string.IsNullOrEmpty(FormOper.ApiAddress))
                    {
                        dto.Code = "-1";
                        dto.msgId = input._msgId;
                        if (dto.Msg == null)
                            dto.Msg = new JObject() { };
                        dto.Msg.Add("Msg", "请维护服务请求地址，方法名后台自动追加！");
                        return dto;
                    }
                    // FormOper.ApiAddress += "/apiDelete";
                    dto = APIMethod(input, _form, FormOper);
                    break;
                #endregion

                #region checkOperate
                case "checkOperate":

                    JObject jObject_checkOperate = GetApiParam(formOperateParameters, dataShare);
                    string httpCode = "";
                    string errMsg = "";
                    string detail = "";
                    if (jObject_checkOperate.HasValues)
                    {
                        JToken First = jObject_checkOperate.First;
                        string path = First.Path;
                        httpCode = jObject_checkOperate.SelectToken(path).Value<string>();

                        JToken Sec = First.Next;
                        if (Sec.HasValues)
                        {
                            path = Sec.Path;
                            errMsg = jObject_checkOperate.SelectToken(path).Value<string>();
                            JToken Third = Sec.Next;
                            if (Third.HasValues)
                            {
                                path = Third.Path;
                                detail = jObject_checkOperate.SelectToken(path).Value<string>();
                            }
                            else
                            {
                                detail = "";
                            }
                        }
                        dto = CheckOperate(httpCode, errMsg, detail);
                    }

                    break;
                    #endregion




            }

            #region 共享化 api返回的数据源gion
            {
                try
                {
                    //List<FormOperateDataShare> formOperateDataShare = _formOperateDataShareRepo.GetAllList(x => x.OperateId == input._operateId && x.Type == "1");
                    foreach (var item in formOperateDataShare)
                    {
                        JObject json = dto.Msg;
                        string key = "@." + item.Id + "." + item.OperateId;
                        string value = "";
                        JToken jToken = json.SelectToken(item.ValuePath);
                        if (jToken != null)
                        {
                            value = jToken.Value<string>();
                            dataShare.Add(key, value);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new UserFriendlyException(LogType.lt902, ex.Message, input._operateName + "--操作添加共享数据源");
                }
            }
            #endregion

            return dto;
        }


        /// <summary>
        /// 判断api执行是否 成功
        /// </summary>
        /// <param name="httpCode">api状态码</param>
        /// <param name="errMsg">错误信息</param>
        /// <param name="detail">错误信息</param>
        public OperateResultDto CheckOperate(string httpCode, string errMsg, string detail)
        {
            OperateResultDto dto = new OperateResultDto();

            if (httpCode != "200")
            {
                throw new UserFriendlyException(LogType.lt902, errMsg, detail);
            }
            else
            {

                dto = new OperateResultDto() { Code = "1", Msg = new JObject() };
                dto.Msg.Add("Msg", "操作成功！");
            }
            return dto;
        }

        /// <summary>
        /// 异步调用Api，完成后发出消息
        /// </summary>
        /// <param name="FormId">表单FormId</param>
        /// <param name="FormName">表单名称</param>
        /// <param name="DataIds">数据集合Id</param>
        /// <param name="OperateName">按钮名称</param>
        /// <param name="ApiAddress">执行的API地址</param>
        /// <param name="postData">参数</param>
        /// <returns></returns>
        private async Task<string> OperHttpPostAsync(string FormId, string FormName, List<string> DataIds, string OperateName, string ApiAddress, string postData, UserIdentifier[] userIdentifiers, string UserName)
        {
            var result = "";
            OperateResultDto dto = new OperateResultDto();
            JProperty curNode = null;
            try
            {
                result = await HttpHelper.HttpPostAsync(ApiAddress, postData, null, "application/json", 5000, Encoding.UTF8);
                if (!string.IsNullOrEmpty(result))
                {
                    try
                    {
                        JObject j = JObject.Parse(result);
                        if (j != null) curNode = (JProperty)j.First;

                        if (curNode != null)
                        {
                            int index = 0;
                            string ErrorMsg = "";
                            while (curNode != null && index < 3)   //错误消息分两种，一种是error,还有一种是result
                            {
                                if (curNode.Name.ToLower() != "result" && curNode.Name.ToLower() != "success" && curNode.Name.ToLower() != "error") { curNode = (JProperty)curNode.Next; continue; }
                                if (curNode.Name.ToLower() == "result") { if (curNode.Value != null && !string.IsNullOrEmpty(curNode.Value.ToString())) { try { dto.Msg = (JObject)curNode.Value; } catch { dto.Msg = new JObject(); dto.Msg.Add("Msg", curNode.Value.ToString()); } } }
                                if (curNode.Name.ToLower() == "success") dto.Code = curNode.Value.ToString().ToLower().Trim() == "true" ? "1" : "-1";
                                if (curNode.Name.ToLower() == "error" && !string.IsNullOrEmpty((curNode.Value == null ? "" : curNode.Value.ToString())))
                                {
                                    JObject errorJ = JObject.Parse(curNode.Value.ToString());
                                    JProperty errorJprop = (JProperty)errorJ.First;
                                    while (errorJprop != null)
                                    {
                                        if (errorJprop.Name.ToLower() != "message") { errorJprop = (JProperty)errorJprop.Next; continue; }
                                        ErrorMsg = (errorJprop.Value == null ? "" : errorJprop.Value.ToString());
                                        errorJprop = null;
                                        break;
                                    }
                                }
                                curNode = (JProperty)curNode.Next;
                                index++;
                            }
                            if (dto.Code == "-1")
                            {
                                dto.Msg = (dto.Msg == null || dto.Msg.Count == 0 ? (JObject)ErrorMsg : dto.Msg);
                                if (dto.Msg == null || dto.Msg.Count == 0)
                                {
                                    if (!string.IsNullOrEmpty(ErrorMsg))
                                    {
                                        if (dto.Msg == null) { dto.Msg = new JObject(); dto.Msg.Add("Msg", ErrorMsg); }
                                    }
                                }
                                if (dto.Msg == null || dto.Msg.Count == 0)
                                {
                                    if (dto.Msg == null) { dto.Msg = new JObject(); dto.Msg.Add("Msg", "获取信息失败，请检查！"); }
                                }
                            }
                            else if (dto.Code == "1" && dto.Msg == null)
                            {

                            }
                        }
                    }
                    catch
                    {
                        dto.Code = "-1";
                        if (dto.Msg == null) dto.Msg = new JObject(); dto.Msg.Add("Msg", result);
                    }
                    if (string.IsNullOrEmpty(dto.Code))
                    {
                        dto.Code = "-1";
                        if (dto.Msg == null)
                        {
                            dto.Msg = new JObject();
                            dto.Msg.Add("Msg", "获取信息失败，请检查！");
                        }
                    }
                    if (!string.IsNullOrEmpty(dto.Code) && dto.Msg == null)    //表示服务未报错并且未获取到服务返回结果
                    {
                        dto.Msg = new JObject();
                        dto.Msg.Add("Msg", "服务已执行成功！");
                    }
                }
                else
                {
                    dto.Code = "1";
                    if (dto.Msg == null)
                    {
                        dto.Msg = new JObject();
                        dto.Msg.Add("Msg", "服务已执行，未返回结果！");
                    }
                }
            }
            catch (Exception ex)
            {
                dto.Code = "-1";
                dto.Msg = new JObject();
                dto.Msg.Add("Msg", ex.Message);
            }
            //消息通知，无需判断表单是否订阅
            //new FollowDataChangedNotificationData(FormId, FormName, OperateName, "", "，该操作执行异步API地址【"+ApiAddress+"】，执行参数【"+postData+"】。"+DateTime.Now+"时间段返回的结果：是否成功(是)，消息（无）") { }
            //_notificationAppService.Publish_DataChanged(new FollowDataChangedNotificationData(FormId, FormName, OperateName, "", "，该操作执行异步API地址【" + ApiAddress + "】，执行参数【" + postData + "】。" + DateTime.Now + "时间段返回的结果：是否成功(是)，消息（无）") { });
            _notificationAppService.Publish_OperateFinished(new OperateFinishedNotificationData(FormId, FormName, OperateName, DataIds, dto.Code, dto.Msg) { }, userIdentifiers, UserName).Wait();
            return result;
        }


        #region 添加时，格式配置
        /// <summary>
        /// 获取配置后的字段值
        /// JSON格式：[{"PartType":"dt","OrderNo":"1","FieldId":"","PartValue":"yyMMdd"},{"PartType":"SerNo","OrderNo":"3","FieldId":"","PartValue":"5"},{"PartType":"ff","OrderNo":"2","FieldId":"ab58f013-26cd-4803-b7d3-9985eafbb77e","PartValue":""}]
        /// </summary>
        /// <param name="formField">字段属性</param>
        /// <param name="formFieldList">字段属性</param>
        /// <param name="obj">传入的值</param>
        /// <returns></returns>
        public string FieldPartStr(FormField formField, List<FormField> formFieldList, JObject obj, int? TenantId)
        {
            string PartValue = string.Empty;
            int index = 0;
            bool IsSerNo = false;
            try
            {
                List<FieldRulePart> fieldRules = JsonConvert.DeserializeObject<List<FieldRulePart>>(formField.Formatter);
                if (fieldRules != null && fieldRules.Count > 0)
                {
                    var frList = fieldRules.OrderBy(i => i.OrderNo).ToList();
                    if (frList != null && frList.Count > 0)
                    {
                        foreach (FieldRulePart frp in frList)
                        {
                            switch (frp.PartType)
                            {
                                case PartType.dt:  //日期
                                    if (string.IsNullOrEmpty(frp.PartValue)) PartValue += DateTime.Now.ToString("yyyyMMdd");
                                    else
                                        PartValue += DateTime.Now.ToString(frp.PartValue);
                                    break;
                                case PartType.dv:  //固定值
                                    PartValue += frp.PartValue ?? "";
                                    break;
                                case PartType.serNo://查询数据库，不足补0
                                    int.TryParse(frp.PartValue, out index);
                                    if (index > 0)
                                        IsSerNo = true;
                                    PartValue += "▲▼";
                                    break;
                                case PartType.ff: //字段拼接值
                                    if (!string.IsNullOrEmpty(frp.FieldId))
                                    {
                                        var ff = formFieldList.FirstOrDefault(i => i.Id == frp.FieldId);
                                        if (ff == null)
                                        {
                                            throw new UserFriendlyException(LogType.lt901, "`" + formField.Name + "]字段，默认值配置系统无法识别，请检查！", ("字段ID:" + formField.Id));
                                        }
                                        var curNode = obj.Property(ff.DataIndex.ToLower());
                                        // JProperty curNode = (JProperty)obj.First;
                                        if (curNode != null)
                                        {
                                            if (ff.RelaType == "0" || ff.RelaType == "1")   //不是关联字段
                                            {
                                                if ((ff.Type == "time" || ff.Type == "date"))
                                                {
                                                    if (string.IsNullOrEmpty(frp.PartValue)) PartValue += (curNode.Value ?? "").ToString();
                                                    else
                                                    {
                                                        if (string.IsNullOrEmpty((curNode.Value ?? "").ToString())) PartValue += DateTime.Now.ToString(frp.PartValue);
                                                        else PartValue += DateTime.Parse((curNode.Value ?? "").ToString()).ToString(frp.PartValue);
                                                    }
                                                }
                                                else PartValue += (curNode.Value ?? "").ToString();
                                            }
                                            //else if (ff.RelaType == "1")   //关联字段
                                            //{
                                            //    if (string.IsNullOrEmpty(ff.NameSql)) continue;
                                            //    var relaTable = _formRepo.FirstOrDefault(ff.RelaTable);
                                            //    if (relaTable == null) continue;
                                            //    string[] RelaFieldList = ff.NameSql.Split(',');
                                            //    var relaFields = _formFieldRepo.GetAllList(i => RelaFieldList.Contains(i.Id));
                                            //    string sqlField = "";
                                            //    foreach (FormField f in relaFields)
                                            //    {
                                            //        if (string.IsNullOrEmpty(f.DataIndex)) continue;
                                            //        sqlField += f.DataIndex + ",";
                                            //    }
                                            //    if (!string.IsNullOrEmpty(sqlField))
                                            //    {
                                            //        sqlField = sqlField.Substring(0, sqlField.Length - 1);
                                            //    }
                                            //    List<JObject> jObjects = _formDataRepo.GetPermissionData(relaTable.TableName, sqlField, " " + ((relaTable.PrimaryKey ?? "")==""?"_id": relaTable.PrimaryKey) + "='" + curNode.Value + "'  ",TenantId);   //AND ISNULL(IsDeleted,'0')<>'1'
                                            //    if (jObjects != null && jObjects.Count > 0)
                                            //    {
                                            //        JObject jObject = jObjects[0];
                                            //        foreach (string f in RelaFieldList)
                                            //        {
                                            //            var r = relaFields.FirstOrDefault(i => i.Id == f);
                                            //            if (r != null && !string.IsNullOrEmpty(r.Id))
                                            //            {
                                            //                JProperty p = jObject.Property(r.DataIndex);
                                            //                if (p != null && !string.IsNullOrEmpty((p.Value ?? "").ToString()))
                                            //                {
                                            //                    if ((r.Type == "time" || r.Type == "date"))
                                            //                    {
                                            //                        if (string.IsNullOrEmpty((p.Value ?? "").ToString())) continue;
                                            //                        else
                                            //                        {
                                            //                            PartValue += DateTime.Parse((p.Value ?? "").ToString()).ToString(frp.PartValue);
                                            //                        }
                                            //                    }
                                            //                    else PartValue += (p.Value ?? "").ToString();
                                            //                }
                                            //            }
                                            //        }
                                            //    }
                                            //}
                                            else if (ff.RelaType == "2")  //关联显示字段
                                            {
                                                var RelaFieldId = formFieldList.FirstOrDefault(i => i.Id == ff.RelaFieldId);
                                                if (RelaFieldId != null && !string.IsNullOrEmpty(RelaFieldId.Id))
                                                {
                                                    if (string.IsNullOrEmpty(ff.RelaNameFieldIds)) continue;
                                                    var relaTable = _formRepo.FirstOrDefault(RelaFieldId.RelaFormId);
                                                    if (relaTable == null) continue;
                                                    string[] RelaFieldList = ff.RelaNameFieldIds.Split(',');
                                                    var relaFields = _formFieldRepo.GetAllList(i => RelaFieldList.Contains(i.Id));
                                                    string sqlField = "";
                                                    foreach (FormField f in relaFields)
                                                    {
                                                        if (string.IsNullOrEmpty(f.DataIndex)) continue;
                                                        sqlField += f.DataIndex + ",";
                                                    }
                                                    if (!string.IsNullOrEmpty(sqlField))
                                                    {
                                                        sqlField = sqlField.Substring(0, sqlField.Length - 1);
                                                    }
                                                    var PrimaryKeyValue = obj.Property(RelaFieldId.DataIndex.ToLower()).Value;
                                                    List<JObject> jObjects = _formDataRepo.GetPermissionData(relaTable.TableName, sqlField, " " + relaTable.PrimaryKey + "='" + (PrimaryKeyValue ?? "").ToString() + "'  ", TenantId);  //AND ISNULL(IsDeleted,'')<>'1'
                                                    if (jObjects != null && jObjects.Count > 0)
                                                    {
                                                        JObject jObject = jObjects[0];
                                                        foreach (string f in RelaFieldList)
                                                        {
                                                            var r = relaFields.FirstOrDefault(i => i.Id == f);
                                                            if (r != null && !string.IsNullOrEmpty(r.Id))
                                                            {
                                                                JProperty p = jObject.Property(r.DataIndex);
                                                                if (p != null && !string.IsNullOrEmpty((p.Value ?? "").ToString()))
                                                                {
                                                                    if ((r.Type == "time" || r.Type == "date"))
                                                                    {
                                                                        if (string.IsNullOrEmpty((p.Value ?? "").ToString())) continue;
                                                                        else
                                                                        {
                                                                            PartValue += DateTime.Parse((p.Value ?? "").ToString()).ToString(frp.PartValue);
                                                                        }
                                                                    }
                                                                    else PartValue += (p.Value ?? "").ToString();
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                //curNode = (JProperty)curNode.Next;
                                                break;
                                            }
                                            // else { curNode = (JProperty)curNode.Next; continue; }
                                        }
                                    }
                                    break;
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(PartValue) && IsSerNo)    //有递增序号的时候才与数据库交互
                {
                    string strPartValue = PartValue.Replace("▲▼", "");
                    if (!string.IsNullOrEmpty(strPartValue))
                    {
                        object jObject = _formRepo.GetFormFieldRulePart(formField.FormId, formField.Id, strPartValue, AbpSession.TenantId, index);
                        if (jObject != null)
                        {

                            int PartIndex = 0;
                            int.TryParse((jObject ?? "").ToString(), out PartIndex);
                            // if (index > 0 && PartIndex.ToString().Length > index)
                            if (PartIndex == -1)
                            {
                                throw new UserFriendlyException(LogType.lt901, "`" + formField.Name + "]序号递增已达最大值，已超[" + index + "]位数值！", ("字段ID:" + formField.Id));
                            }
                            if (index > 0)
                            {
                                string str = "";
                                for (int i = 0; i < (index - PartIndex.ToString().Length); i++)
                                {
                                    str += "0";
                                }
                                str = str + PartIndex.ToString();
                                return PartValue.Replace("▲▼", str);
                            }
                            else return PartValue.Replace("▲▼", PartIndex.ToString());
                        }
                        else return "";
                    }
                }
                else return PartValue;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(LogType.lt901, "自增序号配置异常：" + ex.Message);
            }
            return "";
        }

        /// <summary>
        /// 获取配置后的字段值
        /// JSON格式：[{"PartType":"dt","OrderNo":"1","FieldId":"","PartValue":"yyMMdd"},{"PartType":"SerNo","OrderNo":"3","FieldId":"","PartValue":"5"},{"PartType":"ff","OrderNo":"2","FieldId":"ab58f013-26cd-4803-b7d3-9985eafbb77e","PartValue":""}]
        /// </summary>
        /// <param name="formField">字段属性</param>
        /// <param name="formFieldList">字段属性</param>
        /// <param name="obj">传入的值</param>
        /// <returns></returns>
        #endregion

        private OperateResultDto APIMethod(OperateInput input, Form _form, FormOperate FormOper)
        {
            string postData = "", Message = "", apiAddress = "";

            OperateResultDto dto = new OperateResultDto();
            if (input._pars != null)
            {
                if (!string.IsNullOrEmpty(FormOper.Parameters))
                {
                    try
                    {
                        JObject Parameters = JObject.Parse(FormOper.Parameters);
                        input._pars = Tools.JSON_SeleteNode(input._pars, Parameters);   //
                        if (input._pars == null)
                        {
                            //_operlogrepo.create(new operlog()
                            //{
                            //    id = guid.newguid().tostring(),
                            //    formid = input._formid,
                            //    tenantid = abpsession.tenantid ?? 0,
                            //    uid = abpsession.userid ?? 0,
                            //    aidtime = datetime.now,
                            //    describe = datetime.now + "时间段," + (user.username ?? "用户") + "触发了【" + input._operatename + "】按钮，返回提示：传递的参数错误,不符合json格式！"
                            //});
                            //dto.code = "-1";
                            //dto.msg = new jobject();
                            //dto.msgid = input._msgid;
                            //dto.msg.add("msg", "按钮配置转换参数错误,不符合json格式！");
                            throw new UserFriendlyException(LogType.lt901, "按钮参数配置错误,不符合Json格式！", "字段表Parameters参数替换有误,传参:" + input.ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        //_operLogRepo.Create(new OperLog()
                        //{
                        //    Id = Guid.NewGuid().ToString(),
                        //    FormId = input._formId,
                        //    TenantId = AbpSession.TenantId ?? 0,
                        //    Uid = AbpSession.UserId ?? 0,
                        //    AidTime=DateTime.Now,
                        //    Describe = DateTime.Now + "时间段," + (user.UserName ?? "用户") + "触发了【" + input._operateName + "】按钮，返回提示：参数配置错误,不符合Json格式！"
                        //});
                        //    dto.Code = "-1";
                        //dto.Msg = new JObject();
                        //dto.msgId = input._msgId;
                        //dto.Msg.Add("Msg", "按钮配置转换参数错误,不符合Json格式！");
                        throw new UserFriendlyException(LogType.lt901, "按钮参数配置错误,不符合Json格式！", "字段表Parameters参数替换有误,传参:" + input.ToString());
                    }
                }
                // postData = "{Para:" + input._pars.ToString() + "}";   //转换成js格式
                postData = input._pars.ToString();   //转换成js格式,如果参数对象包含对象，此传参有问题
            }
            switch (FormOper.TypeId.ToLower())
            {
                case "apiadd":
                    apiAddress = FormOper.ApiAddress + "/RpcApiAdd";
                    break;
                case "apiedit":
                    apiAddress = FormOper.ApiAddress + "/RpcApiEdit";
                    break;
                case "apidelete":
                    apiAddress = FormOper.ApiAddress + "/RpcApiDelete";
                    break;
                default:
                    apiAddress = FormOper.ApiAddress;    //api 会传两个参数 第一个:_formId：当前表单  formId：参数表单。这样导致导入会出现问题，导入的功能其中一个参数是FormId,但是值是_formId参数的，如果配置参数转换，则会出现多个FormId
                    break;
            }

            if (!(FormOper.IsAsync ?? false))   //是否异步（否）
            {
                try
                {
                    var res = HttpHelper.HttpPost(apiAddress, postData, null, "application/json", 5000, Encoding.UTF8);
                    Message = res.Response;
                }
                catch (Exception ex)
                {
                    var user = UserManager.GetUserByIdAsync(AbpSession.UserId.Value).Result;
                    //_operLogRepo.Create(new OperLog()
                    //{
                    //    Id = Guid.NewGuid().ToString(),
                    //    FormId = input._formId,
                    //    TenantId = AbpSession.TenantId ?? 0,
                    //    Uid = AbpSession.UserId ?? 0,
                    //    AidTime=DateTime.Now,
                    //    Describe = DateTime.Now + "时间段," + (user.UserName ?? "用户") + "触发了【" + input._operateName + "】按钮，执行异常：" + ex.Message
                    //});
                    //dto.Code = "-1";
                    //dto.Msg = new JObject();
                    //dto.msgId = input._msgId;
                    //dto.Msg.Add("Msg", ex.Message);
                    throw new UserFriendlyException(LogType.lt902, ex.Message, "传参:" + input.ToString());
                }
                JProperty curNode = null;
                if (!string.IsNullOrEmpty(Message))
                {
                    try
                    {
                        JObject j = JObject.Parse(Message);
                        if (j != null) curNode = (JProperty)j.First;
                    }
                    catch
                    {
                        dto.Code = "-1";
                        dto.msgId = input._msgId;
                        dto.Msg = new JObject();
                        dto.Msg.Add("Msg", Message);
                        return dto;
                    }
                }
                if (curNode != null)
                {
                    int index = 0;
                    string ErrorMsg = "";
                    while (curNode != null && index < 3)   //错误消息分两种，一种是error,还有一种是result
                    {
                        if (curNode.Name.ToLower() != "result" && curNode.Name.ToLower() != "success" && curNode.Name.ToLower() != "error") { curNode = (JProperty)curNode.Next; continue; }
                        if (curNode.Name.ToLower() == "result") { if (curNode.Value != null && !string.IsNullOrEmpty(curNode.Value.ToString())) { try { dto.Msg = (JObject)curNode.Value; } catch { dto.Msg = new JObject(); dto.Msg.Add("Msg", curNode.Value.ToString()); } } }
                        if (curNode.Name.ToLower() == "success") dto.Code = curNode.Value.ToString().ToLower().Trim() == "true" ? "1" : "-1";
                        if (curNode.Name.ToLower() == "error" && !string.IsNullOrEmpty((curNode.Value == null ? "" : curNode.Value.ToString())))
                        {
                            JObject errorJ = JObject.Parse(curNode.Value.ToString());
                            JProperty errorJprop = (JProperty)errorJ.First;
                            while (errorJprop != null)
                            {
                                if (errorJprop.Name.ToLower() != "message") { errorJprop = (JProperty)errorJprop.Next; continue; }
                                ErrorMsg = (errorJprop.Value == null ? "" : errorJprop.Value.ToString());
                                errorJprop = null;
                                break;
                            }
                        }
                        curNode = (JProperty)curNode.Next;
                        index++;
                    }

                    if (dto.Code == "-1")
                    {
                        if (dto.Msg == null || dto.Msg.Count == 0)
                        {
                            if (dto.Msg == null) dto.Msg = new JObject();
                            if (!string.IsNullOrEmpty(ErrorMsg))
                            {
                                dto.Msg.Add("Msg", ErrorMsg);
                            }
                        }
                        if (dto.Msg == null || dto.Msg.Count == 0)
                        {
                            if (dto.Msg == null) dto.Msg = new JObject();
                            dto.Msg.Add("Msg", "获取信息失败，请检查！");
                            //throw new UserFriendlyException("获取信息失败，请检查！");
                        }
                    }
                    dto.msgId = input._msgId;
                }
                if (string.IsNullOrEmpty(dto.Code))
                {
                    dto.Code = "-1";
                    dto.msgId = input._msgId;
                    dto.Msg = new JObject();
                    dto.Msg.Add("Msg", "获取信息失败，请检查！");
                    //throw new UserFriendlyException("获取信息失败，请检查！");
                }
            }
            else //是否异步（是）
            {
                try
                {
                    UserIdentifier[] userIdentifiers = new UserIdentifier[] {
                            new UserIdentifier (AbpSession.TenantId,AbpSession.UserId ?? 0)
                           };
                    var user = UserManager.GetUserByIdAsync(AbpSession.UserId.Value).Result;
                    OperHttpPostAsync(_form.Id, _form.Name, input._dataId, input._operateName, apiAddress, postData, userIdentifiers, user.Name);
                    dto.Code = "1";
                    if (dto.Msg == null) { dto.Msg = new JObject(); }
                    dto.Msg.Add("Msg", "服务已执行，请留意消息提醒！");
                    dto.msgId = input._msgId;
                    //_notificationAppService.Publish_OperateFinished(new OperateFinishedNotificationData(input.FormId, null, dto.Code, dto.Msg) { }).Wait();
                }
                catch (Exception ex)
                {
                    //var user = UserManager.GetUserByIdAsync(AbpSession.UserId.Value).Result;
                    //_operLogRepo.Create(new OperLog()
                    //{
                    //    Id = Guid.NewGuid().ToString(),
                    //    FormId = input._formId,
                    //    TenantId = AbpSession.TenantId ?? 0,
                    //    Uid = AbpSession.UserId ?? 0,
                    //    AidTime=DateTime.Now,
                    //    Describe = DateTime.Now + "时间段," + (user.UserName ?? "用户") + "触发了【" + input._operateName + "】按钮，执行异常：" + ex.Message
                    //});
                    //dto.Code = "-1";
                    //dto.msgId = input._msgId;
                    //dto.Msg = new JObject();
                    //dto.Msg.Add("Msg",ex.Message);
                    throw new UserFriendlyException(LogType.lt902, ex.Message, "传参:" + input.ToString());
                }
                //_operLogRepo.Create(new OperLog()
                //{
                //    Id = Guid.NewGuid().ToString(),
                //    FormId = input._formId,
                //    TenantId = AbpSession.TenantId ?? 0,
                //    Uid = AbpSession.UserId ?? 0,
                //    AidTime=DateTime.Now,
                //    Describe = DateTime.Now + "时间段," + (user.UserName ?? "用户") + "触发了【" + input._operateName + "】按钮，返回结果：" + Message
                //});
            }
            return dto;
        }

        private OperateResultDto APIMethodNew(FormOperate FormOper, List<FormOperateParameter> formOperateParameters, Dictionary<string, string> dataShare)
        {
            string postData, Message, apiAddress;
            // 获得api 的  入参列表
            //List<FormOperateParameter> formOperateParameters = _formOperateParameterRepo.GetAllList(x => x.OperateId == FormOper.Id).OrderBy(x => x.OrderNum).ToList();
            //JObject jObject = new JObject();  // 入参jobject
            JObject jObject = GetApiParam(formOperateParameters, dataShare);

            postData = jObject.ToString();

            OperateResultDto dto = new OperateResultDto();
            switch (FormOper.TypeId.ToLower())
            {
                case "apiadd":
                    apiAddress = FormOper.ApiAddress + "/RpcApiAdd";
                    break;
                case "apiedit":
                    apiAddress = FormOper.ApiAddress + "/RpcApiEdit";
                    break;
                case "apidelete":
                    apiAddress = FormOper.ApiAddress + "/RpcApiDelete";
                    break;
                default:
                    apiAddress = FormOper.ApiAddress;
                    break;
            }

            // 添加分布api调用前  日志记录
            _aioLogRepo.Insert(new AIOLog { Msg = "opearate为" + FormOper.Id + ",按钮api调用记录地址为:" + apiAddress, LogType = 1000, Detail = "参数为:" + postData });
            var httpResult = HttpHelper.HttpPost(apiAddress, postData, null, "application/json", 5000, Encoding.UTF8);
            Message = httpResult.Response;
            // 添加分布api调用后  日志记录
            _aioLogRepo.Insert(new AIOLog { Msg = "opearate为" + FormOper.Id + ",按钮api调用记录地址为:" + apiAddress, LogType = 1000, Detail = "返回结果为:" + Message });
            dto.Code = "webApi";
            dto.msgId = Guid.NewGuid().ToString();
            dto.Msg = new JObject
                {
                    { "Msg", JObject.Parse(Message) }
                };
            return dto;

        }

        /// <summary>
        /// api入参参数表单 值转换
        /// </summary>
        /// <param name="formOperateParameters">入参参数</param>
        /// <param name="dataShare">共享数据字典</param>
        /// <returns></returns>
        public JObject GetApiParam(List<FormOperateParameter> formOperateParameters, Dictionary<string, string> dataShare)
        {
            JObject jObject = new JObject();  // 入参jobject

            foreach (FormOperateParameter item in formOperateParameters)
            {
                string key = item.ApiParameter.ToString();
                // 替换系统变量值
                string newVal = TransferSystemField(item.Value);
                switch (item.ParameterType)
                {
                    case "10":  // 常量 字段
                        jObject.Add(key, newVal);
                        break;

                    #region "20":   // 占位符-全字
                    case "20":
                        if (dataShare.Keys.Contains(newVal))
                        {
                            newVal = dataShare[newVal];
                        }
                        jObject.Add(key, newVal);
                        break;
                    #endregion

                    #region //21 占位符-部分-字符串为json对象
                    case "21":
                        foreach (var _key in dataShare.Keys)
                        {
                            if (newVal.Contains(_key))
                            {
                                newVal = newVal.Replace(_key, dataShare[_key]);
                            }
                        }
                        jObject.Add(key, JObject.Parse(newVal));
                        break;
                    #endregion

                    #region //22 占位符-部分-字符串为json数组
                    case "22":
                        foreach (var _key in dataShare.Keys)
                        {
                            if (newVal.Contains(_key))
                            {
                                newVal = newVal.Replace(_key, dataShare[_key]);
                            }
                        }
                        jObject.Add(key, JArray.Parse(newVal));
                        break;
                    #endregion

                    #region //23 占位符-部分-字符串为json 属性
                    case "23":
                        foreach (var _key in dataShare.Keys)
                        {
                            if (newVal.Contains(_key))
                            {
                                newVal = item.Value.Replace(_key, dataShare[_key]);
                            }
                        }
                        jObject.Add(key, JToken.Parse(newVal));
                        break;
                    #endregion

                    #region //30 占位符-部分-非字符串为json
                    case "30":
                        foreach (var _key in dataShare.Keys)
                        {
                            if (newVal.Contains(_key))
                            {
                                newVal = newVal.Replace(_key, dataShare[_key]);
                            }
                        }
                        jObject.Add(key, newVal);
                        break;
                    #endregion

                    default:
                        break;
                }
            }

            return jObject;
        }

        /// <summary>
        /// api参数中，系统字段转换对应的系统值
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string TransferSystemField(string str)
        {
            if (str != null && str.Contains("@TIME@"))
            {
                str = str.Replace("@TIME@", DateTime.Now.ToString());
            }
            if (str != null && str.Contains("@DATE@"))
            {
                str = str.Replace("@DATE@", DateTime.Now.ToString("yyyy-MM-dd"));
            }
            return str;
        }

        [Obsolete("使用FormViewAppService中QryPagedFormDatas方法")]
        public PagedResultDto<JObject> GetFormDataById(QryFormDataByIdInput input)
        {
            //QryFormDataInput qryFormDataInputs = new QryFormDataInput();
            //qryFormDataInputs.FormId = input.FormId;
            //qryFormDataInputs.PageNumber = 1;
            //qryFormDataInputs.PageSize = 1;
            //qryFormDataInputs._id = input._id;
            //return _formViewApp.QryPagedFormDatas(qryFormDataInputs);
            QryFormDataInput qryFormDataInput = new QryFormDataInput { FormId = input.FormId, _id = input._id, QryType = QryType.根据_id查询 };
            FormDto formDto = CheckQryFormDataInput(qryFormDataInput);
            var strSql = GetFormDataSqlByIdNoRela(qryFormDataInput, formDto);
            var list = _formDataRepo.GetDatasFromSql(strSql, AbpSession.TenantId);
            return new PagedResultDto<JObject>(list.Count(), ObjectMapper.Map<List<JObject>>(list));
        }

        [Obsolete("使用FormViewAppService中QryPagedFormDatas方法")]
        private string GetFormDataSqlByIdNoRela(QryFormDataInput input, FormDto _form)
        {
            var list = _formFieldRepo.GetAll().Where(p => p.FormId == input.FormId).ToList();

            string strPrimaryKey = string.IsNullOrEmpty(_form.PrimaryKey) ? "_id" : _form.PrimaryKey.ToLower();
            StringBuilder whereSql = new StringBuilder();
            StringBuilder selectSql = new StringBuilder(string.Format(" select "));
            StringBuilder JoinSql = new StringBuilder();
            string strJoinField = "", selectJoinSql = "";
            selectSql.Append(string.Format(" d.`{0}` as _id,", strPrimaryKey));

            whereSql.Append(string.Format(" where d.`{0}`='{1}' ", strPrimaryKey, input._id));

            foreach (var item in list)
            {
                selectJoinSql = "";
                //if (item.RelaType == "2" || item.RelaType == "3") continue;  //关联显示
                if (!item.IsColumn) continue;  //关联显示
                                               //关联显示，实际表中不存在此字段，只做显示，不存储实际值
                if (item.RelaType == "1")
                {
                    selectSql.Append(string.Format("d.`{0}`,", item.DataIndex));
                    var relaTable = list.Where(i => i.RelaFieldId == item.Id && i.RelaType == "2").ToList();  //关联显示字段
                    if (relaTable != null && relaTable.Count > 0)
                    {
                        var formRela = _formRepo.FirstOrDefault(i => i.Id == item.RelaFormId);   //表
                        continue;//不加载关联展示字段
                        var formRelaField = _formFieldRepo.GetAll().Where(i => i.FormId == item.RelaFormId).ToList();
                        foreach (var relaT in relaTable)
                        {
                            string[] relaNameSql = relaT.RelaNameFieldIds.Split(",");
                            var relaFieldList = formRelaField.Where(i => relaNameSql.Contains(i.Id)).ToList();
                            if (relaFieldList != null && relaFieldList.Count > 0)
                            {
                                strJoinField = "";
                                foreach (var ff in relaNameSql)
                                {
                                    var field = relaFieldList.FirstOrDefault(i => i.Id == ff);
                                    if (field != null)
                                    {
                                        if (field.Type == "date")
                                            strJoinField += string.Format("CONVERT(VARCHAR(10),[{0}`,120)+'/'+", field.DataIndex);
                                        else if (field.Type == "time")
                                            strJoinField += string.Format(" CONVERT(VARCHAR(19),[{0}`,120)+'/'+", field.DataIndex);
                                        else if (field.Type == "num")
                                            strJoinField += string.Format("CAST(ISNULL([{0}`,'0') AS NVARCHAR(max))+'/'+", field.DataIndex);
                                        else strJoinField += string.Format("CAST(ISNULL([{0}`,'') AS NVARCHAR(max))+'/'+", field.DataIndex);
                                    }
                                }
                                if (!string.IsNullOrEmpty(strJoinField))
                                {
                                    strJoinField = strJoinField.Remove(strJoinField.Length - 5, 5);
                                    selectJoinSql += (string.Format("{0} as [{1}`,", strJoinField, relaT.DataIndex));
                                    selectSql.Append(string.Format("{0}.[{1}] {2},", (formRela.TableName + "_" + item.DataIndex), relaT.DataIndex, relaT.DataIndex));
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(selectJoinSql))
                        {
                            string key = string.IsNullOrEmpty(formRela.PrimaryKey) ? "_id" : formRela.PrimaryKey;
                            selectJoinSql += (string.Format("{0} ", key));
                            JoinSql.Append(string.Format(" left join ( select {0} from {1} ) {2} on {3}.[{4}]=d.[{5}] ", selectJoinSql, formRela.TableName, (formRela.TableName + "_" + item.DataIndex), (formRela.TableName + "_" + item.DataIndex), key, (string.IsNullOrEmpty(_form.PrimaryKey) ? "_id" : _form.PrimaryKey)));
                        }
                    }
                }
                else
                {
                    string strColumnName = string.Empty;
                    if (item.DataIndex.ToLower() != "_id")
                    {
                        selectSql.Append(string.Format("d.`{0}`,", item.DataIndex));
                    }
                    // strColumnName = string.Format("d.[{0}`", item.DataIndex);
                }
            }

            selectSql.Remove(selectSql.Length - 1, 1);

            selectSql.Append(" from " + _form.SqlTableName + " as d ");
            selectSql.Append(JoinSql.ToString());

            selectSql.Append(whereSql.ToString());

            //selectSql.Append("  AND (d.IsDeletedted = '0' or d.IsDeleted is null) ");
            //判断表中是否有租户字段TenantId，有；则根据租户筛选
            //if (_iFormRepo.IsColumnExist(_form.TableName, "TenantId", AbpSession.TenantId)) selectSql.Append("  AND d.TenantId=' " + AbpSession.TenantId + "'  ");
            // string sql = "";
            // selectSql.Append(GetColumnFilter(input, list,ref sql,new ArrayList()));
            return selectSql.ToString();
        }
        [Obsolete("使用FormViewAppService中QryPagedFormDatas方法")]
        private int GetDataCount(string selectSql, int? TenantId)
        {
            selectSql = selectSql.ToLower();
            var temp = selectSql.Split(new string[] { "from" }, StringSplitOptions.RemoveEmptyEntries);
            string countSql = "select Count(1) as count from " + temp[1];
            var result = _formDataRepo.GetDatasFromSql(countSql, TenantId);
            int count = Int32.Parse(result[0]["count"].ToString());
            return count;
        }
        [Obsolete("使用FormViewAppService中QryPagedFormDatas方法")]
        private string GetDataSql(QryFormDataInput input, FormDto _form, string selectSql)
        {
            var list = _form.Fields;
            string strSql = "select  _id ";
            foreach (var item in list)
            {
                if (item.DataIndex.ToLower() != "_id")
                {
                    strSql += ",`" + item.DataIndex + "`";
                }
            }
            strSql += " from (" + selectSql;
            strSql += "  ) as TempTable where 1 = 1 ";
            if (input.PageNumber > 0)
            {
                int RownumberStart = input.PageSize * (input.PageNumber - 1) + 1;
                int RowNumberEnd = input.PageSize * input.PageNumber;
                strSql += " and RowNumber between " + RownumberStart + " and " + RowNumberEnd;
            }
            return strSql;
        }

        /// <summary>
        /// 添加FormData表单数据
        /// </summary>
        /// <param name="input">
        /// FormId:必要字段
        /// _id:自定义主键则为必要字段,否则可为空
        /// FormData:表单数据json字符串
        /// </param>
        /// <returns></returns>
        [Obsolete("重构未使用")]
        public void CreatFormData(FormDataEditInput input)
        {
            // 数据库执行sql
            string sqlStr = string.Empty;
            JProperty curNode = (JProperty)input.FormData.First;
            var form = _formRepo.FirstOrDefault(i => i.IsDeleted == true && i.Id == input.FormId);
            QueryFormDataInput queryFormDataInput = new QueryFormDataInput() { FormId = input.FormId };
            List<FormFieldDto> formFields = _formFieldSevice.GetFormFieldByFormId(queryFormDataInput).Items.ToList();
            StringBuilder sqlColumns = new StringBuilder();
            StringBuilder sqlValues = new StringBuilder();
            while (curNode != null)
            {
                sqlColumns.Append("," + curNode.Name);
                sqlValues.Append(",'" + curNode.Value + "'");

                curNode = (JProperty)curNode.Next;
            }
            _formDataRepo.CreateForm(form.TableName, sqlColumns.Remove(0, 1), sqlValues.Remove(0, 1), AbpSession.TenantId, form.ConnectionId, out sqlStr);
        }
        [Obsolete("使用FormViewAppService中QryPagedFormDatas方法")]
        private string GetColumnFilter(QryFormDataInput input, List<FormField> list, ref string Sql, ArrayList arrayList)
        {
            Dictionary<string, DictionaryEntry> keyValuePairs = new Dictionary<string, DictionaryEntry>();
            StringBuilder columnFilter = new StringBuilder();
            List<FormVisibilityDetail> formVisibilityDetails = _formVisibilityAppService.QryList(new GetFormDataByFormIdInput() { FormId = input.FormId });
            formVisibilityDetails = formVisibilityDetails.Where(i => i.TypeId != "90").ToList();
            string strWhere = "", FID = string.Empty;
            if (formVisibilityDetails != null && formVisibilityDetails.Count() > 0)
            {
                foreach (var item in formVisibilityDetails)
                {
                    if (string.IsNullOrEmpty(item.FieldId)) continue;
                    var filterList = (item.Filter ?? "").Split(',').ToList();
                    List<string> filterNewList = new List<string>();
                    foreach (var str in filterList)
                    {
                        filterNewList.Add("'" + str + "'");
                    }
                    string filter = string.Join(",", filterNewList);
                    var formField = list.FirstOrDefault(i => i.Id == item.FieldId);
                    if (formField == null) continue;
                    string strColumnName = string.Empty;
                    if (string.IsNullOrEmpty(formField.RelaFormId))
                    {
                        strColumnName = "d." + formField.DataIndex;
                    }
                    else
                    {
                        var colunmIndexs = formField.RelaNameFieldIds.Split(',').ToList();
                        //List<FormVisibilityDetail> visibilityDetails = _formVisibilityAppService.QryList(new GetFormDataByFormIdInput() { FormId = formField.RelaTable });
                        int count = colunmIndexs.Count();
                        for (int i = 0; i < count; i++)
                        {
                            var entity = _formFieldRepo.Get(colunmIndexs[i]);
                            if (i == 0)
                                strColumnName = string.Format("CAST([relaD{0}].[{1}] AS VARCHAR)", formField.DataIndex, entity.DataIndex);
                            else
                                strColumnName += string.Format(" +'/'+ CAST([relaD{0}].[{1}] AS VARCHAR)", formField.DataIndex, entity.DataIndex);
                        }
                    }
                    if (item.TypeId == "正向筛选")
                    {
                        columnFilter.Append(string.Format(" and {0} in ({1}) ", strColumnName, filter));
                    }
                    else if (item.TypeId == "反向筛选")
                    {
                        columnFilter.Append(string.Format(" and {0} not in ({1}) ", strColumnName, filter));
                    }
                }
            }
            if (arrayList != null && arrayList.Count > 0)
            {
                FID = "";
                #region
                var k = list.Where(g => g.RelaFormId != null && g.RelaFormId != "").ToList();
                foreach (FormField ff in k)
                {
                    if (string.IsNullOrEmpty(ff.RelaFormId)) continue;
                    List<FormVisibilityDetail> visibilityDetails = _formVisibilityAppService.QryList(new GetFormDataByFormIdInput() { FormId = ff.RelaFormId });
                    visibilityDetails = visibilityDetails.Where(i => i.TypeId != "隐藏列").ToList();
                    if (visibilityDetails != null && visibilityDetails.Count > 0)
                    {
                        foreach (FormVisibilityDetail fv in visibilityDetails)
                        {
                            if (string.IsNullOrEmpty(fv.FieldId)) continue;
                            FormField entity = null;
                            try
                            {
                                entity = _formFieldRepo.Get(fv.FieldId);
                            }
                            catch
                            {
                                continue;
                            }
                            // if (!string.IsNullOrEmpty(entity.RelaTable)) continue;
                            if (!string.IsNullOrEmpty(entity.RelaFormId))
                            {
                                string strColumnName = string.Empty;
                                foreach (string n in entity.RelaNameFieldIds.Split(','))
                                {
                                    var ent = _formFieldRepo.Get(n);
                                    FID = ent.FormId;
                                    if (string.IsNullOrEmpty(strColumnName))
                                        strColumnName = string.Format("CAST([rela{2}_{0}].[{1}] AS VARCHAR)", entity.DataIndex, ent.DataIndex, ff.DataIndex);
                                    else
                                        strColumnName += string.Format(" +'/'+ CAST([rela{2}_{0}].[{1}] AS VARCHAR)", entity.DataIndex, ent.DataIndex, ff.DataIndex);
                                }
                                if (fv.TypeId == "正向筛选")
                                {
                                    if (entity.Type == "date") columnFilter.Append(string.Format(" and {0} IN ({1}) ", strColumnName, ("'" + fv.Filter.Replace(",", "','") + "'")));
                                    else
                                        columnFilter.Append(string.Format("  and {0} IN ({1}) ", strColumnName, ("'" + fv.Filter.Replace(",", "','") + "'")));
                                }
                                if (fv.TypeId == "反向筛选")
                                {
                                    if (entity.Type == "date") columnFilter.Append(string.Format(" and {0} NOT IN ({1}) ", strColumnName, ("'" + fv.Filter.Replace(",", "','") + "'")));
                                    else
                                        columnFilter.Append(string.Format("  and {0} NOT IN ({1}) ", strColumnName, ("'" + fv.Filter.Replace(",", "','") + "'")));
                                }
                                if (arrayList.IndexOf(entity.Id) == -1)
                                {
                                    arrayList.Add(entity.Id);
                                    var f = _formRepo.GetAll().Where(g => g.Id == FID).ToList();
                                    if (f != null && f.Count > 0) Sql += string.Format(" left join  [{0}]  [rela{2}_{1}] ON [relaD{2}].{1}=[rela{2}_{1}].{3}  ", f[0].TableName, entity.DataIndex, ff.DataIndex, f[0].PrimaryKey);
                                }
                            }
                            else
                            {
                                if (fv.TypeId == "正向筛选")
                                {
                                    if (entity.Type == "date") columnFilter.Append(string.Format(" and CONVERT(VARCHAR(10),[relaD{0}].[{1}`,120) IN ({2}) ", ff.DataIndex, entity.DataIndex, ("'" + fv.Filter.Replace(",", "','") + "'")));
                                    else
                                        columnFilter.Append(string.Format(" and CAST([relaD{0}].[{1}] AS VARCHAR) IN ({2}) ", ff.DataIndex, entity.DataIndex, ("'" + fv.Filter.Replace(",", "','") + "'")));
                                }
                                if (fv.TypeId == "反向筛选")
                                {
                                    if (entity.Type == "date") columnFilter.Append(string.Format(" and CONVERT(VARCHAR(10),[relaD{0}].[{1}`,120) NOT IN ({2}) ", ff.DataIndex, entity.DataIndex, ("'" + fv.Filter.Replace(",", "','") + "'")));
                                    else
                                        columnFilter.Append(string.Format(" and CAST([relaD{0}].[{1}] AS VARCHAR) NOT IN ({2}) ", ff.DataIndex, entity.DataIndex, ("'" + fv.Filter.Replace(",", "','") + "'")));
                                }
                            }
                        }
                    }
                }
            }
            #endregion
            return columnFilter.ToString();
        }
        [Obsolete("使用FormViewAppService中QryPagedFormDatas方法")]
        private FormDto CheckQryFormDataInput(QryFormDataInput input)
        {
            if (string.IsNullOrEmpty(input.FormId))
                throw new UserFriendlyException("缺少参数FormId");
            var _form = _formService.Get(new EntityDto<string> { Id = input.FormId });
            if (_form == null || string.IsNullOrEmpty(_form.Id))
                throw new UserFriendlyException("查询表单不存在，请刷新后重新请求！");
            if (_form.TypeId.ToLower() == FormType.f3 || _form.TypeId.ToLower() == FormType.f4)
                throw new UserFriendlyException("表单[" + _form.Name + "]类型不支持此查询功能，请检查此表单设计功能！");
            var list = _formFieldRepo.GetAll().Where(p => p.FormId == input.FormId);
            if (list == null || list.Count() <= 0)
                throw new UserFriendlyException("该表单无相应表单信息！");

            if (input.QryType == QryType.根据_id查询 && string.IsNullOrEmpty(input._id))
            {
                throw new UserFriendlyException("缺少参数_id");
            }

            if (input.QryType == QryType.根据参数查询)
            {
                if (input.ColumnList == null || input.ColumnList.Count() <= 0)
                {
                    throw new UserFriendlyException("缺少参数ColumnList");
                }
                else
                {
                    foreach (var item in input.ColumnList)
                    {
                        if (list.FirstOrDefault(p => p.Id == item.Id) == null)
                        {
                            throw new UserFriendlyException(string.Format("参数ColumnList异常，{0}列{1}在表单中不存", item.Id, item.Value));
                        }
                    }
                }
            }
            return ObjectMapper.Map<FormDto>(_form);

        }

        /// <summary>
        /// 获取表单的sql关联查询语句
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>     
        [Obsolete("使用FormViewAppService中QryPagedFormDatas方法")]
        private string GetFormDataRelaQuerySql(QueryRelaDataInput input)
        {
            var list = _formFieldRepo.GetAll().Where(i => i.FormId == input.FormId).ToList();
            var form = _formService.Get(new EntityDto<string> { Id = input.FormId });
            string PrimaryKey = string.IsNullOrEmpty(form.PrimaryKey) ? "_id" : form.PrimaryKey;
            StringBuilder selectSql = new StringBuilder();
            StringBuilder joinSql = new StringBuilder();
            StringBuilder whereSql = new StringBuilder();
            foreach (var item in list)
            {
                if (item.Type.ToLower().Contains("select"))
                {
                    if (!string.IsNullOrEmpty(item.RelaFormId))
                    {
                        var tableDetail = _formRepo.Get(item.RelaFormId);
                        string strTableName = tableDetail.TableName;
                        string strPrimaryKey = string.IsNullOrEmpty(tableDetail.PrimaryKey) ? "_id" : tableDetail.PrimaryKey;
                        var colunmIndexs = item.RelaNameFieldIds.Split(',').ToList();
                        int count = colunmIndexs.Count();
                        string strColumn = "";
                        for (int i = 0; i < count; i++)
                        {
                            var entity = _formFieldRepo.Get(colunmIndexs[i]);
                            if (i == 0)
                            {
                                strColumn = string.Format("relaD{0}.{1}", item.DataIndex, entity.DataIndex);
                            }
                            else
                            {
                                strColumn += string.Format(" +'/'+ relaD{0}.{1}", item.DataIndex, entity.DataIndex);
                            }
                        }
                        selectSql.Append(string.Format("{0} as {1},", strColumn, item.DataIndex));
                        //selectSql.Append("'{ key:' +" + "convert(varchar,relaD" + item.DataIndex + "._id)" + "+',value:'+" + strColumn + "+'}'  as " + item.DataIndex + ",");
                        joinSql.AppendLine(string.Format(" left Join {0} relaD{1} on relaD{1}.{2}=d.{1} ", strTableName, item.DataIndex, strPrimaryKey));
                    }
                }
                else
                {
                    if (item.DataIndex.ToLower() != PrimaryKey.ToLower())
                    {
                        selectSql.Append(string.Format("d.[{0}`,", item.DataIndex));
                    }
                }
            }
            if (selectSql.Length > 0)
            {
                selectSql.Remove(selectSql.Length - 1, 1);

                StringBuilder sql = new StringBuilder("select d._id,");
                if (form.TypeId.ToLower() == "f1")
                {
                    string key = form.PrimaryKey;
                    sql = new StringBuilder("select d." + key + "  ,"); //sql = new StringBuilder("select d." + key + " as _id ,");
                }
                sql.Append(selectSql.ToString());
                sql.Append(" from " + form.TableName + " d ");
                if (joinSql.Length > 0)
                {
                    sql.Append(joinSql.Remove(joinSql.Length - 2, 2).ToString());
                }
                if (!string.IsNullOrEmpty(input._id))
                {
                    if (string.IsNullOrEmpty(form.PrimaryKey))
                    {
                        sql.Append(string.Format(" where d._id='{0}' ", input._id));
                    }
                    else
                    {
                        sql.Append(string.Format(" where d.{0}='{1}' ", form.PrimaryKey, input._id));
                    }
                }
                else if (input.ColumnList.Count() > 0)
                {
                    for (int i = 0; i < input.ColumnList.Count(); i++)
                    {
                        if (i == 0)
                            sql.Append(string.Format("where d.{0}='{1}' ", input.ColumnList[i].DataIndex, input.ColumnList[i].Value));
                        else
                            sql.Append(string.Format("and d.{0}='{1}' ", input.ColumnList[i].DataIndex, input.ColumnList[i].Value));
                    }
                }
                return sql.ToString();
            }
            else
            {
                throw new UserFriendlyException("生成查询sql异常");
            }
        }
        /// <summary>
        /// 上传下载数据（前提表要在forms表中存在）
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Obsolete("重构未使用")]
        public bool CreateOrUpdate(JObject input)
        {
            // 数据库执行sql
            string sqlStr = string.Empty;
            try
            {
                if (input == null) throw new UserFriendlyException("未检测到信息！");
                string[] isdelete = { "isdeleted" };   //此字段数据不上传
                string[] addList = { "creatoruserid", "creationtime" };   //添加
                string[] modifyList = { "modifieruserid", "modificationtime" };//编辑
                                                                               // string[] PrimaryKeys = { "_id", "id" }; //可能存在其中一个是主键
                string formId = "_formid"; string fid = "";
                string primaryKey = "", primaryValue = "", tableName = "";
                Form form = null;
                StringBuilder SqlCoumns = new StringBuilder();   //列名
                StringBuilder SqlValues = new StringBuilder();   //列值
                StringBuilder SqlModify = new StringBuilder();   //编辑脚本
                JProperty curNode = (JProperty)input.First;
                while (curNode != null)
                {
                    if (curNode.Name == null) { curNode = (JProperty)curNode.Next; continue; }
                    //表单Id
                    if (curNode.Name.ToLower() == formId)
                    {
                        fid = curNode.Value.ToString();
                        form = _formRepo.FirstOrDefault(i => i.Id == fid);
                        if (form == null) throw new UserFriendlyException("未检测到表单相关信息！");
                        tableName = form.TableName;
                        primaryKey = !string.IsNullOrEmpty(form.PrimaryKey) ? form.PrimaryKey.ToLower() : "_id";
                        curNode = (JProperty)curNode.Next;
                        continue;
                    }
                    //判断不存在列
                    if (isdelete.Contains(curNode.Name.ToLower())) { curNode = (JProperty)curNode.Next; continue; }
                    //判断固定列
                    if (addList.Contains(curNode.Name.ToLower()) || modifyList.Contains(curNode.Name.ToLower())) { curNode = (JProperty)curNode.Next; continue; }
                    //判断主键
                    if (primaryKey.Contains(curNode.Name.ToLower()) && !string.IsNullOrEmpty(primaryKey)) { primaryValue = curNode.Value.ToString(); curNode = (JProperty)curNode.Next; continue; }
                    SqlCoumns.Append("`" + curNode.Name + "`,");   //添加
                    SqlValues.Append("'" + curNode.Value + "',");  //添加
                    SqlModify.Append("`" + curNode.Name + "`='" + curNode.Value + "',");  //编辑
                    curNode = (JProperty)curNode.Next;
                }
                string strWhere = "  " + primaryKey + "='" + primaryValue + "'";
                //获取表中数据
                JObject data = _formRepo.GetFormDataList(tableName, strWhere, AbpSession.TenantId);
                //更新
                if (data != null && data.Count > 0)
                {
                    List<JObject> list = _formDataRepo.syscolumnsField(tableName, "'modifieruserid','modificationtime'", AbpSession.TenantId);
                    if (list != null && list.Count > 0)
                    {
                        if (list.Where(i => i["name"].ToString().ToLower().Contains("modifieruserid")).FirstOrDefault() != null) { SqlModify.Append("`ModifierUserId]=" + AbpSession.UserId + ","); }
                        if (list.Where(i => i["name"].ToString().ToLower().Contains("modificationtime")).FirstOrDefault() != null) { SqlModify.Append("`ModificationTime]='" + DateTime.Now + "',"); }
                    }
                    _formDataRepo.UpdatgeForm(tableName, SqlModify.Remove(SqlModify.Length - 1, 1), primaryKey, primaryValue, AbpSession.TenantId, form.ConnectionId);
                }
                else   //添加
                {
                    //防止自定义表映射
                    List<JObject> list = _formDataRepo.syscolumnsField(tableName, "'modifieruserid','modificationtime','creatoruserid','creationtime','isdeleted'", AbpSession.TenantId);
                    if (list != null && list.Count > 0)
                    {
                        if (list.Where(i => i["name"].ToString().ToLower().Contains("isdeleted")).FirstOrDefault() != null) { SqlCoumns.Append("`isdeleted`,"); SqlValues.Append("0,"); }
                        if (list.Where(i => i["name"].ToString().ToLower().Contains("creatoruserid")).FirstOrDefault() != null) { SqlCoumns.Append("`CreatorUserId`,"); SqlValues.Append(AbpSession.UserId + ","); }
                        if (list.Where(i => i["name"].ToString().ToLower().Contains("creationtime")).FirstOrDefault() != null) { SqlCoumns.Append("`CreationTime`,"); SqlValues.Append("'" + DateTime.Now + "',"); }
                        if (list.Where(i => i["name"].ToString().ToLower().Contains("modifieruserid")).FirstOrDefault() != null) { SqlCoumns.Append("`ModifierUserId`,"); SqlValues.Append(AbpSession.UserId + ","); }
                        if (list.Where(i => i["name"].ToString().ToLower().Contains("modificationtime")).FirstOrDefault() != null) { SqlCoumns.Append("`ModificationTime`,"); SqlValues.Append("'" + DateTime.Now + "',"); }
                    }
                    //判断主键是否重复添加
                    if (!SqlCoumns.ToString().ToLower().Split(',').Contains("`" + primaryKey + "`"))
                    {
                        SqlCoumns.Append("`" + primaryKey + "`,"); SqlValues.Append("'" + primaryValue + "',");
                    }
                    _formDataRepo.CreateForm(tableName, SqlCoumns.Remove(SqlCoumns.Length - 1, 1), SqlValues.Remove(SqlValues.Length - 1, 1), AbpSession.TenantId, form.ConnectionId, out sqlStr);
                }
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("上传图表配置异常：" + ex.Message);
            }
            return true;
        }
        /// <summary>
        /// 查询关联信息
        /// </summary>
        /// <param name="input">{formid:'',_id:'',condition[fieldid:'',type:'']}</param>
        /// <returns></returns>
        [Obsolete("重构未使用")]
        public List<RelaDataDto> QryRelaData(QueryRelaDataInput input)
        {
            List<RelaDataDto> relaDataList = new List<RelaDataDto>();
            string formid = input.FormId;
            string _id = input._id;
            string primKey = "";
            RelaDataDto relaData = null;
            QueryRelaDataInput queryRelaDataInput = null;
            Form _form = _formRepo.FirstOrDefault(formid); //_formRepo.Get(formid);
            if (_form != null)
            {
                primKey = string.IsNullOrEmpty(_form.PrimaryKey) ? "_id" : _form.PrimaryKey;
                foreach (var item in input.ColumnList)
                {
                    queryRelaDataInput = new QueryRelaDataInput();

                    if (item.RelaType == "我所关联")  //点击某列，出现树形结构
                    {
                        relaData = new RelaDataDto();
                        relaData.type = item.RelaType;
                        FormField formFieldSource = _formFieldRepo.FirstOrDefault(item.Id);
                        if (formFieldSource != null && formFieldSource.RelaType.Trim() == "2") formFieldSource = _formFieldRepo.FirstOrDefault(formFieldSource.RelaFieldId);
                        if (formFieldSource != null)
                        {
                            relaData.FormId = formFieldSource.RelaFormId;
                            relaData.Form = _formRepo.FirstOrDefault(relaData.FormId);
                            if (relaData.Form != null)
                            {
                                var columnValue = _formDataRepo.GetPermissionData(_form.TableName, formFieldSource.DataIndex, primKey + "='" + _id + "'", AbpSession.TenantId);
                                if (columnValue != null && columnValue.Count > 0)
                                {
                                    relaData._id = columnValue.FirstOrDefault()[formFieldSource.DataIndex].ToString();
                                    QueryFormDataInput queryFormDataInput = new QueryFormDataInput() { FormId = relaData.FormId };
                                    relaData.FormField = _formFieldSevice.QryAll(new FormFieldsTableDto() { FormId = relaData.FormId });  //FormId = input.FormId
                                    queryRelaDataInput.FormId = relaData.FormId;
                                    queryRelaDataInput._id = relaData._id;
                                    relaData.FormData = QryFormData(queryRelaDataInput, AbpSession.TenantId);
                                    relaDataList.Add(relaData);
                                }
                            }
                        }

                    }
                    else if (item.RelaType == "与我相关")  //点击某行，出现与我相关的表
                    {
                        var formFieldList = _formFieldRepo.GetAll().Where(p => p.RelaFormId == formid.ToString()).ToList();
                        foreach (var formField in formFieldList)
                        {
                            relaData = new RelaDataDto();
                            relaData.type = item.RelaType;
                            relaData.FormId = formField.FormId;
                            var a = _formRepo.FirstOrDefault(relaData.FormId);//_formRepo.Get(relaData.FormId);
                            if (a != null)
                            {
                                relaData.Form = a;
                                QueryFormDataInput queryFormDataInput = new QueryFormDataInput() { FormId = relaData.FormId };
                                relaData.FormField = _formFieldSevice.QryAll(new FormFieldsTableDto() { FormId = input.FormId });

                                queryRelaDataInput.FormId = relaData.FormId;
                                Column column = new Column();
                                column.DataIndex = formField.DataIndex;
                                column.Value = _id.ToString();
                                Column[] columnList = { column };
                                queryRelaDataInput.ColumnList = columnList;
                                relaData.FormData = QryFormData(queryRelaDataInput, AbpSession.TenantId);
                                relaDataList.Add(relaData);
                            }
                        }
                    }
                }
            }
            return relaDataList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Obsolete("重构未使用")]
        public RelaDataDto QryData(QueryRelaDataInput input, int? TenantId)
        {
            RelaDataDto relaData = new RelaDataDto();

            relaData.FormId = input.FormId;
            relaData._id = input._id;
            relaData.Form = _formRepo.Get(input.FormId);
            relaData.FormField = _formFieldSevice.QryAll(new FormFieldsTableDto() { FormId = input.FormId });
            relaData.FormData = QryFormData(input, TenantId);

            return relaData;
        }
        [Obsolete("重构未使用")]
        public string FieldsPartObj(JObject formField, List<JObject> formFieldList, JObject obj, int? TenantId)
        {
            string PartValue = string.Empty;
            int index = 0;
            bool IsSerNo = false;
            try
            {
                List<FieldRulePart> fieldRules = JsonConvert.DeserializeObject<List<FieldRulePart>>(formField["formatter"].ToString());
                if (fieldRules != null && fieldRules.Count > 0)
                {
                    var frList = fieldRules.OrderBy(i => i.OrderNo).ToList();
                    if (frList != null && frList.Count > 0)
                    {
                        foreach (FieldRulePart frp in frList)
                        {
                            switch (frp.PartType)
                            {
                                case PartType.dt:  //日期
                                    if (string.IsNullOrEmpty(frp.PartValue)) PartValue += DateTime.Now.ToString("yyyyMMdd");
                                    else
                                        PartValue += DateTime.Now.ToString(frp.PartValue);
                                    break;
                                case PartType.dv:  //固定值
                                    PartValue += frp.PartValue ?? "";
                                    break;
                                case PartType.serNo://查询数据库，不足补0
                                    int.TryParse(frp.PartValue, out index);
                                    if (index > 0)
                                        IsSerNo = true;
                                    PartValue += "▲▼";
                                    break;
                                case PartType.ff: //字段拼接值
                                    if (!string.IsNullOrEmpty(frp.FieldId))
                                    {
                                        var ff = formFieldList.FirstOrDefault(i => i["id"].ToString() == frp.FieldId);
                                        if (ff == null)
                                        {
                                            throw new UserFriendlyException(LogType.lt901, "`" + formField["name"].ToString() + "]字段，默认值配置系统无法识别，请检查！", ("字段ID:" + formField["id"].ToString()));
                                        }
                                        var curNode = obj.Property(ff["dataindex"].ToString().ToLower());
                                        // JProperty curNode = (JProperty)obj.First;
                                        if (curNode != null)
                                        {
                                            if (ff["relatype"].ToString() == "0" || ff["relatype"].ToString() == "1")   //不是关联字段
                                            {
                                                if ((ff["type"].ToString() == "time" || ff["type"].ToString() == "date"))
                                                {
                                                    if (string.IsNullOrEmpty(frp.PartValue)) PartValue += (curNode.Value ?? "").ToString();
                                                    else
                                                    {
                                                        if (string.IsNullOrEmpty((curNode.Value ?? "").ToString())) PartValue += DateTime.Now.ToString(frp.PartValue);
                                                        else PartValue += DateTime.Parse((curNode.Value ?? "").ToString()).ToString(frp.PartValue);
                                                    }
                                                }
                                                else PartValue += (curNode.Value ?? "").ToString();
                                            }
                                            //else if (ff["relatype"].ToString() == "1")   //关联字段
                                            //{
                                            //    if (string.IsNullOrEmpty(ff["namesql"].ToString())) continue;
                                            //    var relaTable = _formDataRepo.GetPermissionData("forms", "", " ID='" + ff["relatable"].ToString() + "' and IsDeleted='0' ",TenantId);
                                            //    if (relaTable == null || relaTable.Count==0) continue;
                                            //    string[] RelaFieldList = ff["namesql"].ToString().Split(',');
                                            //    var relaFields=_formDataRepo.GetPermissionData("FormFields", "", " Id IN ('" + ff["namesql"].ToString().Replace(",","','") + "') and IsDeleted='0' ",TenantId);
                                            //    //var relaFields = _formFieldRepo.GetAllList(i => RelaFieldList.Contains(i.Id));
                                            //    string sqlField = "";
                                            //    foreach (JObject f in relaFields)
                                            //    {
                                            //        if (string.IsNullOrEmpty(f["dataindex"].ToString())) continue;
                                            //        sqlField += f["dataindex"].ToString() + ",";
                                            //    }
                                            //    if (!string.IsNullOrEmpty(sqlField))
                                            //    {
                                            //        sqlField = sqlField.Substring(0, sqlField.Length - 1);
                                            //    }
                                            //    List<JObject> jObjects = _formDataRepo.GetPermissionData(relaTable[0]["tablename"].ToString(), sqlField, " " + ((relaTable[0]["primarykey"].ToString() ?? "") == "" ? "_id" : relaTable[0]["primarykey"].ToString()) + "='" + curNode.Value + "'  ",TenantId);   //AND ISNULL(IsDeleted,'0')<>'1'
                                            //    if (jObjects != null && jObjects.Count > 0)
                                            //    {
                                            //        JObject jObject = jObjects[0];
                                            //        foreach (string f in RelaFieldList)
                                            //        {
                                            //            var r = relaFields.FirstOrDefault(i => i["id"].ToString() == f);
                                            //            if (r != null && !string.IsNullOrEmpty(r["id"].ToString()))
                                            //            {
                                            //                JProperty p = jObject.Property(r["dataindex"].ToString());
                                            //                if (p != null && !string.IsNullOrEmpty((p.Value ?? "").ToString()))
                                            //                {
                                            //                    if ((r["type"].ToString() == "time" || r["type"].ToString() == "date"))
                                            //                    {
                                            //                        if (string.IsNullOrEmpty((p.Value ?? "").ToString())) continue;
                                            //                        else
                                            //                        {
                                            //                            PartValue += DateTime.Parse((p.Value ?? "").ToString()).ToString(frp.PartValue);
                                            //                        }
                                            //                    }
                                            //                    else PartValue += (p.Value ?? "").ToString();
                                            //                }
                                            //            }
                                            //        }
                                            //    }
                                            //}
                                            else if (ff["relatype"].ToString() == "2")  //关联显示字段
                                            {
                                                var RelaFieldId = formFieldList.FirstOrDefault(i => i["id"].ToString() == ff["relafieldid"].ToString());
                                                if (RelaFieldId != null && !string.IsNullOrEmpty(RelaFieldId["id"].ToString()))
                                                {
                                                    if (string.IsNullOrEmpty(ff["namesql"].ToString())) continue;
                                                    var relaTable = _formDataRepo.GetPermissionData("forms", "", " ID='" + ff["relatable"].ToString() + "' and IsDeleted='0' ", TenantId);
                                                    if (relaTable == null || relaTable.Count == 0) continue;
                                                    string[] RelaFieldList = ff["namesql"].ToString().Split(',');
                                                    var relaFields = _formDataRepo.GetPermissionData("FormFields", "", " Id IN ('" + ff["namesql"].ToString().Replace(",", "','") + "') and IsDeleted='0' ", TenantId);
                                                    //var relaFields = _formFieldRepo.GetAllList(i => RelaFieldList.Contains(i.Id));
                                                    string sqlField = "";
                                                    foreach (JObject f in relaFields)
                                                    {
                                                        if (string.IsNullOrEmpty(f["dataindex"].ToString())) continue;
                                                        sqlField += f["dataindex"].ToString() + ",";
                                                    }
                                                    if (!string.IsNullOrEmpty(sqlField))
                                                    {
                                                        sqlField = sqlField.Substring(0, sqlField.Length - 1);
                                                    }
                                                    var PrimaryKeyValue = obj.Property(RelaFieldId["dataindex"].ToString().ToLower()).Value;
                                                    List<JObject> jObjects = _formDataRepo.GetPermissionData(relaTable[0]["tablename"].ToString(), sqlField, " " + relaTable[0]["primarykey"].ToString() + "='" + (PrimaryKeyValue ?? "").ToString() + "'  ", TenantId);  //AND ISNULL(IsDeleted,'')<>'1'
                                                    if (jObjects != null && jObjects.Count > 0)
                                                    {
                                                        JObject jObject = jObjects[0];
                                                        foreach (string f in RelaFieldList)
                                                        {
                                                            var r = relaFields.FirstOrDefault(i => i["id"].ToString() == f);
                                                            if (r != null && !string.IsNullOrEmpty(r["id"].ToString()))
                                                            {
                                                                JProperty p = jObject.Property(r["dataindex"].ToString());
                                                                if (p != null && !string.IsNullOrEmpty((p.Value ?? "").ToString()))
                                                                {
                                                                    if ((r["type"].ToString() == "time" || r["type"].ToString() == "date"))
                                                                    {
                                                                        if (string.IsNullOrEmpty((p.Value ?? "").ToString())) continue;
                                                                        else
                                                                        {
                                                                            PartValue += DateTime.Parse((p.Value ?? "").ToString()).ToString(frp.PartValue);
                                                                        }
                                                                    }
                                                                    else PartValue += (p.Value ?? "").ToString();
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                //curNode = (JProperty)curNode.Next;
                                                break;
                                            }
                                            // else { curNode = (JProperty)curNode.Next; continue; }
                                        }
                                    }
                                    break;
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(PartValue) && IsSerNo)    //有递增序号的时候才与数据库交互
                {
                    string strPartValue = PartValue.Replace("▲▼", "");
                    if (!string.IsNullOrEmpty(strPartValue))
                    {
                        object jObject = _formRepo.GetFormFieldRulePart(formField["formid"].ToString(), formField["id"].ToString(), strPartValue, AbpSession.TenantId, index);
                        if (jObject != null)
                        {

                            int PartIndex = 0;
                            int.TryParse((jObject ?? "").ToString(), out PartIndex);
                            //if (index > 0 && PartIndex.ToString().Length > index)
                            if (PartIndex == -1)
                            {
                                throw new UserFriendlyException(LogType.lt901, "`" + formField["name"].ToString() + "]序号递增已达最大值，已超[" + index + "]位数值！", ("字段ID:" + formField["id"].ToString()));
                            }
                            if (index > 0)
                            {
                                string str = "";
                                for (int i = 0; i < (index - PartIndex.ToString().Length); i++)
                                {
                                    str += "0";
                                }
                                str = str + PartIndex.ToString();
                                return PartValue.Replace("▲▼", str);
                            }
                            else return PartValue.Replace("▲▼", PartIndex.ToString());
                        }
                        else return "";
                    }
                }
                else return PartValue;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(LogType.lt901, "自增序号配置异常：" + ex.Message);
            }
            return "";
        }

        [Obsolete("重构未使用")]
        public PagedResultDto<JObject> QryFormData(QueryRelaDataInput input, int? TenantId)
        {
            if (string.IsNullOrEmpty(input.FormId))
            {
                throw new UserFriendlyException("缺少参数FormId");
            }
            var sql = GetFormDataRelaQuerySql(input);
            var list = _formDataRepo.GetDatasFromSql(sql, TenantId);
            return new PagedResultDto<JObject>(list.Count, ObjectMapper.Map<List<JObject>>(list));
        }
        [Obsolete("重构未使用")]
        public OperateWithRightDto OperateWithRight(OperateInput input)
        {
            //添加日志  MsgLog
            if (string.IsNullOrEmpty(input._formId))
            {
                throw new UserFriendlyException(LogType.lt901, "缺少参数FormId");
            }
            Form _form = _formRepo.FirstOrDefault(input._formId);
            if (_form == null || string.IsNullOrEmpty(_form.Id))
            {
                throw new UserFriendlyException("缺少参数FormId");
            }
            var FormOper = _formOperateRepository.FirstOrDefault(i => i.Id == input._operateId);
            if (FormOper == null)
            {
                throw new UserFriendlyException("未检测此【" + input._operateName + "】相关信息！");
            }
            //if (!_formAuthManager.isCanOperate(input._operateId))
            //    throw new UserFriendlyException("您无此操作权限！");

            if (string.IsNullOrEmpty(FormOper.TypeId))
            {
                throw new UserFriendlyException("此【" + input._operateName + "】类型无法识别！");
            }
            if (input._pars == null) input._pars = new JObject();
            //input._pars.Add("_formId", input._formId);   /*  _formId 是主表的  formId 是参数表单 */
            string[] strPara = { "_formId", "_userId", "_tenantId", "_dataId", "_id" };
            switch (FormOper.DataIndex ?? 0)
            {
                case 0:   //无参
                    break;
                case 1:  //单行
                    if ((input._dataId == null || input._dataId.Count == 0 || input._dataId.Count > 1))
                        throw new UserFriendlyException("请选择一条数据！");
                    input._pars.Add("_dataId", input._dataId[0]);
                    break;
                case 2:  //多行
                    if (input._dataId == null || input._dataId.Count == 0)
                        throw new UserFriendlyException("请至少选择一条数据！");
                    JArray jArray = new JArray();
                    foreach (string value in input._dataId)
                    {
                        jArray.Add(value);
                    }
                    input._pars.Add("_dataId", jArray);  //数组
                    break;
                default:
                    throw new UserFriendlyException("按钮DataIndex值无法识别！");
                    break;
            }
            OperateWithRightDto dto = new OperateWithRightDto()
            {
                Status = true
            };
            //获取合法数据筛选条件，判断是否具有数据操作权限
            if (!string.IsNullOrWhiteSpace(FormOper.DataFilter))
            {
                List<FilterConfig> filterconfigs = JsonConvert.DeserializeObject<List<FilterConfig>>(FormOper.DataFilter);
                foreach (var config in filterconfigs)
                {
                    var filterDto = new DataFilterDto() { Ids = input._dataId, FormId = input._formId, ColumnList = config.Filters };
                    var filterCnt = _dataFilterApp.CountFilterData(filterDto);
                    if (filterCnt != input._dataId.Count)
                    {
                        dto.Status = false;
                        dto.Msg = new JObject();
                        dto.Msg.Add("Msg", config.ErrorMsg);
                        dto.msgId = input._msgId;
                        return dto;
                    }
                }
            }
            return dto;
        }

        /// <summary>
        /// 同步消息
        /// </summary>
        /// <param name="FormId">表单FormId</param>
        /// <param name="FormName">表单名称</param>
        /// <param name="DataIds">数据集合Id</param>
        /// <param name="OperateName">按钮名称</param>
        /// <param name="ApiAddress">执行的API地址</param>
        /// <param name="postData">参数</param>
        /// <returns></returns>
        [Obsolete("重构未使用")]
        public async Task<string> OperHttpGetAsync(string FormId, string FormName, List<string> DataIds, string OperateName, string ApiAddress, string postData, UserIdentifier[] userIdentifiers, string UserName)
        {
            var result = "";
            OperateResultDto dto = new OperateResultDto();
            JProperty curNode = null;
            try
            {
                //result = await HttpHelper.HttpGetAsync(ApiAddress, postData, null, "application/json", 5000, Encoding.UTF8);
                if (!string.IsNullOrEmpty(result))
                {
                    try
                    {
                        JObject j = JObject.Parse(result);
                        if (j != null) curNode = (JProperty)j.First;

                        if (curNode != null)
                        {
                            int index = 0;
                            string ErrorMsg = "";
                            while (curNode != null && index < 3)   //错误消息分两种，一种是error,还有一种是result
                            {
                                if (curNode.Name.ToLower() != "result" && curNode.Name.ToLower() != "success" && curNode.Name.ToLower() != "error") { curNode = (JProperty)curNode.Next; continue; }
                                if (curNode.Name.ToLower() == "result") { if (curNode.Value != null && !string.IsNullOrEmpty(curNode.Value.ToString())) { try { dto.Msg = (JObject)curNode.Value; } catch { dto.Msg = new JObject(); dto.Msg.Add("Msg", curNode.Value.ToString()); } } }
                                if (curNode.Name.ToLower() == "success") dto.Code = curNode.Value.ToString().ToLower().Trim() == "true" ? "1" : "-1";
                                if (curNode.Name.ToLower() == "error" && !string.IsNullOrEmpty((curNode.Value == null ? "" : curNode.Value.ToString())))
                                {
                                    JObject errorJ = JObject.Parse(curNode.Value.ToString());
                                    JProperty errorJprop = (JProperty)errorJ.First;
                                    while (errorJprop != null)
                                    {
                                        if (errorJprop.Name.ToLower() != "message") { errorJprop = (JProperty)errorJprop.Next; continue; }
                                        ErrorMsg = (errorJprop.Value == null ? "" : errorJprop.Value.ToString());
                                        errorJprop = null;
                                        break;
                                    }
                                }
                                curNode = (JProperty)curNode.Next;
                                index++;
                            }
                            if (dto.Code == "-1")
                            {
                                dto.Msg = (dto.Msg == null || dto.Msg.Count == 0 ? (JObject)ErrorMsg : dto.Msg);
                                if (dto.Msg == null || dto.Msg.Count == 0)
                                {
                                    if (!string.IsNullOrEmpty(ErrorMsg))
                                    {
                                        if (dto.Msg == null) { dto.Msg = new JObject(); dto.Msg.Add("Msg", ErrorMsg); }
                                    }
                                }
                                if (dto.Msg == null || dto.Msg.Count == 0)
                                {
                                    if (dto.Msg == null) { dto.Msg = new JObject(); dto.Msg.Add("Msg", "获取信息失败，请检查！"); }
                                }
                            }
                            else if (dto.Code == "1" && dto.Msg == null)
                            {

                            }
                        }
                    }
                    catch
                    {
                        dto.Code = "-1";
                        if (dto.Msg == null) dto.Msg = new JObject(); dto.Msg.Add("Msg", result);
                    }
                    if (string.IsNullOrEmpty(dto.Code))
                    {
                        dto.Code = "-1";
                        if (dto.Msg == null)
                        {
                            dto.Msg = new JObject();
                            dto.Msg.Add("Msg", "获取信息失败，请检查！");
                        }
                    }
                    if (!string.IsNullOrEmpty(dto.Code) && dto.Msg == null)    //表示服务未报错并且未获取到服务返回结果
                    {
                        dto.Msg = new JObject();
                        dto.Msg.Add("Msg", "服务已执行成功！");
                    }
                }
                else
                {
                    dto.Code = "1";
                    if (dto.Msg == null)
                    {
                        dto.Msg = new JObject();
                        dto.Msg.Add("Msg", "服务已执行，未返回结果！");
                    }
                }
            }
            catch (Exception ex)
            {
                dto.Code = "-1";
                dto.Msg = new JObject();
                dto.Msg.Add("Msg", ex.Message);
            }
            //消息通知，无需判断表单是否订阅
            //new FollowDataChangedNotificationData(FormId, FormName, OperateName, "", "，该操作执行异步API地址【"+ApiAddress+"】，执行参数【"+postData+"】。"+DateTime.Now+"时间段返回的结果：是否成功(是)，消息（无）") { }
            //_notificationAppService.Publish_DataChanged(new FollowDataChangedNotificationData(FormId, FormName, OperateName, "", "，该操作执行异步API地址【" + ApiAddress + "】，执行参数【" + postData + "】。" + DateTime.Now + "时间段返回的结果：是否成功(是)，消息（无）") { });
            // _notificationAppService.Publish_OperateFinished(new OperateFinishedNotificationData(FormId, FormName, OperateName, DataIds, dto.Code, dto.Msg) { }, userIdentifiers, UserName).Wait();
            return result;
        }

        /// <summary>
        /// 获取关联表的Tab->{ID,名称,关联Id}
        /// </summary>
        /// <param name="FormId">主表ID</param>
        /// <returns></returns>
        [Obsolete("使用Form/QryFormRelations")]
        public List<FormRelaTableDto> QryFormDataRelaTable(string FormId)
        {
            return null;
            // return _formDataRepo.QryFormDataRelaTable(FormId, AbpSession.TenantId, CurUserId, CurUserRoleIds);
        }

        #region 废弃的
        //[Obsolete("使用Create2或CreatFormData为自定义表添加数据")]
        //public FormDataDto Create(FormDataDto input)
        //{
        //    input.Id = Guid.NewGuid().ToString();
        //    var res = _formDataRepo.Insert(ObjectMapper.Map<FormData>(input));
        //    return ObjectMapper.Map<FormDataDto>(res);
        //}
        /// <summary>
        /// 表单编辑获取关联信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Obsolete("重构未使用")]
        public JObject QryRelaField(FormRelaEditDto input, int? TenantId)
        {
            if (input == null || string.IsNullOrEmpty(input.FormId) || string.IsNullOrEmpty(input.RelaFieldId) || string.IsNullOrEmpty(input.RelaFieldValue))
            {
                throw new UserFriendlyException("参数有误！");
            }
            return _formDataRepo.QryRelaField(input, TenantId);
        }

        public void Delete(EntityDto<string> input)
        {
            throw new NotImplementedException();
        }

        public FormDataDto Get(EntityDto<string> input)
        {
            throw new NotImplementedException();
        }
        #endregion

        //       /// <summary>
        //       /// 通过api方式添加数据
        //       /// </summary>
        //       /// <param name="input">formid(添加数据的表单Id),_userId(用户),_tenantid(租户) 必须参数</param>
        //       /// <returns></returns>
        //       public string RpcApiAdd(JObject input)
        //       {
        //           try
        //           {
        //               if (input == null) { throw new UserFriendlyException(string.Format("请提供固定_formid,_userid,_tenantid以及表数据添加参数！")); }
        //               long _userId = 0; int? tenId = 0;
        //               string[] fixedField = { "creatoruserid", "creationtime", "modifieruserid", "modificationtime" };
        //               JProperty curNode = null;
        //               StringBuilder sqlColumns = new StringBuilder();
        //               StringBuilder sqlValues = new StringBuilder();
        //               JObject form = null; string formId = string.Empty; string primaryKay = "_id"; string[] ManagementGroup = new string[] { }, ManagementUsers = new string[] { };
        //               List<JObject> formFields = null;
        //               JObject j = (JObject)JsonConvert.DeserializeObject(input.ToString().ToLower());
        //               if (j != null && j.ContainsKey("_userid"))
        //               {
        //                   curNode = j.Property("_userid");
        //                   long.TryParse((curNode.Value ?? "").ToString(), out _userId);
        //                   if (_userId <= 0) { throw new UserFriendlyException(string.Format("未获取到登录信息！")); }
        //               }
        //               if (j != null && j.ContainsKey("_tenantid"))
        //               {
        //                   curNode = j.Property("_tenantid");
        //                   if ((curNode.Value ?? "").ToString().ToLower() == "null")
        //                   {
        //                       tenId = null;
        //                   }
        //                   else tenId = Convert.ToInt32(curNode.Value.ToString());
        //               }
        //               if (j != null && j.ContainsKey("_formid"))
        //               {
        //                   curNode = j.Property("_formid");
        //                   formId = (string)curNode.Value;
        //                   var Form = _formDataRepo.GetPermissionData("forms", "", " ID='" + formId + "' and IsDeleted='0' ", tenId);
        //                   //form = _iFormRepo.FirstOrDefault(formId);
        //                   if (Form == null || Form.Count <= 0) throw new UserFriendlyException(string.Format("未获取此表单相关信息，确定_formid值为[" + formId + "]?"));
        //                   form = Form[0];
        //                   if (form != null && (form["typeid"].ToString().ToLower() == FormType.f3 || form["typeid"].ToString().ToLower() == FormType.f4))
        //                       throw new UserFriendlyException(string.Format("当前表单类型不支持此操作，请检查此表单设计功能！"));
        //                   if (!string.IsNullOrEmpty(form["managementgroup"].ToString()))
        //                       ManagementGroup = form["managementgroup"].ToString().Split(',');
        //                   if (!string.IsNullOrEmpty(form["managementusers"].ToString()))
        //                       ManagementUsers = form["managementusers"].ToString().Split(',');
        //                   formFields = _formDataRepo.GetPermissionData("FormFields", "", " FormId='" + formId + "' and IsDeleted='0' ", tenId);
        //                   primaryKay = string.IsNullOrEmpty(form["primarykey"].ToString()) ? primaryKay : form["primarykey"].ToString();
        //               }
        //               else
        //               {
        //                   throw new UserFriendlyException(string.Format("请提供_formid参数和值！"));
        //               }
        //               string primaryValue = "";

        //               bool IsHavePrimaryKay = false;
        //               bool IsOnly = false;
        //               string strWhere = string.Empty;

        //               Dictionary<string, object> keyValuePairs = new Dictionary<string, object>();
        //               curNode = (JProperty)input.First;
        //               while (curNode != null)
        //               {
        //                   if (curNode.Name == null || curNode.Name.ToLower() == "_userid" || curNode.Name.ToLower() == "_tenantid")
        //                   {
        //                       //if (curNode.Name.ToLower() == "_userid")
        //                       //{
        //                       //    long.TryParse((curNode.Value ?? "").ToString(), out _userId);
        //                       //    if (_userId <= 0) { throw new UserFriendlyException(string.Format("未获取到登录信息！")); break; }
        //                       //}
        //                       //else
        //                       //{
        //                       //    if ((curNode.Value ?? "").ToString().ToLower() == "null")
        //                       //    {
        //                       //        tenId = null;
        //                       //    }
        //                       //    else tenId = Convert.ToInt32(curNode.Value.ToString());

        //                       //}
        //                       curNode = (JProperty)curNode.Next; continue;
        //                   }
        //                   if (curNode.Name.ToLower() == "_formid")
        //                   {
        //                       //formId = (string)curNode.Value;
        //                       //var Form = _formDataRepo.GetPermissionData("forms", "", " ID='" + formId + "' and IsDeleted='0' ");
        //                       ////form = _iFormRepo.FirstOrDefault(formId);
        //                       //if (Form == null || Form.Count <= 0) throw new UserFriendlyException(string.Format("未获取此表单相关信息！"));
        //                       //form = Form[0];
        //                       //formFields = _formDataRepo.GetPermissionData("FormFields", "", " FormId='" + formId + "' and IsDeleted='0' ");
        //                       //primaryKay = string.IsNullOrEmpty(form["primarykey"].ToString()) ? primaryKay : form["primarykey"].ToString();
        //                       curNode = (JProperty)curNode.Next; continue;
        //                   }
        //                   else
        //                   {

        //                       if (form != null && (form["typeid"].ToString() ?? "").ToLower() == FormType.f0)   //定义表，固定的字段从前端中已传入并且值为空，则重复赋值
        //                       {
        //                           if (fixedField.Contains(curNode.Name.ToLower()))
        //                           {
        //                               if (string.IsNullOrEmpty((curNode.Value ?? "").ToString())) { curNode = (JProperty)curNode.Next; continue; }
        //                           }
        //                       }
        //                       if (formFields != null)
        //                       {
        //                           //获取配置的值
        //                           var ff = formFields.FirstOrDefault(i => i["dataindex"].ToString().ToLower() == curNode.Name.ToLower());
        //                           if (ff != null && ff["relatype"].ToString().Trim() == "2") { curNode = (JProperty)curNode.Next; continue; }    //关联显示字段不添加
        //                           /*Formatter配置格式  关联的类FieldRulePart
        //                             [
        // {
        //    "PartType":"dt",
        //    "OrderNo":"1",
        //    "FieldId":"",
        //    "PartValue":"yyMMdd"
        // },
        //  {
        //    "PartType":"SerNo",
        //    "OrderNo":"3",
        //    "FieldId":"",
        //    "PartValue":"5"
        // },
        // {
        //    "PartType":"ff",
        //    "OrderNo":"2",
        //    "FieldId":"ab58f013-26cd-4803-b7d3-9985eafbb77e",
        //    "PartValue":""
        // }
        //]
        // */
        //                           if (ff != null && !string.IsNullOrEmpty(ff["formatter"].ToString()) && string.IsNullOrEmpty((curNode.Value ?? "").ToString()))
        //                           {
        //                               string PartValue = FieldsPartObj(ff, formFields, input, tenId);
        //                               //if(string.IsNullOrEmpty(PartValue)) throw new UserFriendlyException(string.Format("获取自增长值失败，请检查配置以及服务是否最新版本！"));
        //                               keyValuePairs.Add(curNode.Name.ToLower(), PartValue);
        //                               sqlColumns.Append(",`" + curNode.Name + "`");
        //                               sqlValues.Append(",'" + PartValue + "'");
        //                               if (curNode.Name.ToLower() == primaryKay.ToLower())
        //                               {
        //                                   IsHavePrimaryKay = true;
        //                                   primaryValue = PartValue;
        //                                   IsOnly = true;
        //                               }
        //                               curNode = (JProperty)curNode.Next;
        //                               continue;
        //                           }
        //                       }
        //                       keyValuePairs.Add(curNode.Name.ToLower(), curNode.Value);
        //                       sqlColumns.Append(",`" + curNode.Name + "`");
        //                       if (curNode.Name.ToLower() == primaryKay.ToLower())
        //                       {
        //                           IsHavePrimaryKay = true;
        //                           primaryValue = (curNode.Value ?? "").ToString();
        //                           IsOnly = true;
        //                           curNode.Value = string.IsNullOrEmpty(curNode.Value.ToString()) ? Guid.NewGuid().ToString() : curNode.Value;
        //                       }
        //                       curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("'", "\"") : curNode.Value;   //替换特殊字符, 'sql识别字符
        //                       curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("{", "{{") : curNode.Value;   //替换特殊字符,{ Format识别字符
        //                       curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("}", "}}") : curNode.Value;   //替换特殊字符,} Format识别字符
        //                       sqlValues.Append(",'" + curNode.Value + "'");
        //                   }
        //                   curNode = (JProperty)curNode.Next;
        //               }
        //               //if (_userId <= 0) { throw new UserFriendlyException(string.Format("未获取到登录信息！")); }
        //               //检测操作权限
        //               var teamUser = _formDataRepo.GetPermissionData("TeamUsers", "TeamId", " UId='" + _userId + "' and TenantId='" + tenId + "' ", tenId);
        //               string TeamId = "";
        //               foreach (var obj in teamUser)
        //               {
        //                   if (string.IsNullOrEmpty(TeamId)) TeamId = obj["teamid"].ToString();
        //                   else
        //                       TeamId += "," + obj["teamid"].ToString();
        //               }
        //               if (!string.IsNullOrEmpty(TeamId))
        //               {
        //                   Authorization.Users.UserManager.UserTeams = TeamId.Split(",");
        //               }
        //               else Authorization.Users.UserManager.UserTeams = new string[] { };
        //               ManagementAuthorityMethod(form["id"].ToString(), ManagementUsers, ManagementGroup, _userId.ToString(), Authorization.Users.UserManager.UserTeams, false);

        //               //检测是否存在字段值唯一
        //               // var FieldUniques = _formFieldRepo.GetAllList(k => k.isUnique != null && k.isUnique && k.FormId == formId).ToList();   //查找字段是否唯一值

        //               if (!IsHavePrimaryKay)
        //               {
        //                   if ((form["typeid"].ToString() ?? "").ToLower() == FormType.f1)   //说明是映射表
        //                   {
        //                       JObject jObject = _formDataRepo.syscolumns(form["tablename"].ToString(), primaryKay, tenId);
        //                       if (jObject != null)
        //                       {
        //                           //说明不是自增长和计算列
        //                           if ((jObject.Property("colstat").Value ?? "").ToString() != "1" && (jObject.Property("colstat").Value ?? "").ToString() != "4")
        //                           {
        //                               if ((jObject.Property("columType").Value ?? "").ToString().ToLower() == "int")
        //                               {
        //                                   sqlColumns.Append(",`" + primaryKay + "`");
        //                                   sqlValues.Append(",'" + DateTime.Now.ToString("yyMMddHHmmssfff") + "'");
        //                               }
        //                               else
        //                               {
        //                                   IsOnly = true;
        //                                   sqlColumns.Append(",`" + primaryKay + "`");
        //                                   sqlValues.Append(",'" + Guid.NewGuid().ToString() + "'");
        //                               }
        //                           }
        //                       }
        //                       else
        //                       {
        //                           throw new UserFriendlyException(string.Format("获取表【{0}】主键失败！", form["tablename"].ToString()));
        //                       }
        //                   }
        //                   else
        //                   {
        //                       IsOnly = true;
        //                       sqlColumns.Append(",`" + primaryKay + "`");
        //                       sqlValues.Append(",'" + Guid.NewGuid().ToString() + "'");
        //                   }
        //               }
        //               if (IsOnly && !string.IsNullOrEmpty(primaryValue))
        //               {
        //                   var OnlyKey = _formRepo.IsTableFieldValue(form["tablename"].ToString(), " " + primaryKay + "='" + primaryValue + "'", tenId);
        //                   if (OnlyKey)
        //                   {
        //                       var Primary = _formFieldRepo.FirstOrDefault(i => i.DataIndex == primaryKay && !i.IsDeleted && i.FormId == formId);
        //                       if (Primary != null) throw new UserFriendlyException(string.Format(Primary.Name + "`" + primaryValue + "]已存在，请重新录入信息！"));
        //                       else throw new UserFriendlyException(string.Format("主键值[" + primaryValue + "]重复，请重新录入信息！"));
        //                   }
        //               }
        //               string[] DataIndexList = sqlColumns.ToString().Split(',');

        //               var DefaultValue = _formDataRepo.GetPermissionData("FormFields", "", " FormId='" + formId + "' and DefaultValue IS NOT NULL AND DefaultValue<>'' AND DataIndex NOT IN ('" + sqlColumns.ToString().Replace(",", "','") + "')   and IsDeleted='0' ", tenId);
        //               if (DefaultValue != null && DefaultValue.Count > 0)
        //               {
        //                   DefaultValue.ToList().ForEach(i =>
        //                   {
        //                       sqlColumns.Append(",`" + i["dataindex"].ToString() + "`");
        //                       sqlValues.Append(",'" + i["defaultvalue"].ToString() + "'");
        //                       keyValuePairs.Add(i["dataindex"].ToString(), i["defaultvalue"].ToString());
        //                   });
        //               }
        //               if (form != null)//只有自定义表才有如下默认字段
        //               {
        //                   //防止自定义表映射
        //                   List<JObject> list = _formDataRepo.syscolumnsField(form["tablename"].ToString(), "'modifieruserid','modificationtime','creatoruserid','creationtime','isdeleted'", tenId);
        //                   if (list != null && list.Count > 0)
        //                   {

        //                       if (!sqlColumns.ToString().ToLower().Split(',').Contains("`creatoruserid`") && list.Where(i => i["name"].ToString().ToLower().Contains("creatoruserid")).FirstOrDefault() != null) { sqlColumns.Append(",[CreatorUserId`"); sqlValues.Append(",'" + _userId + "'"); }
        //                       if (!sqlColumns.ToString().ToLower().Split(',').Contains("`modifieruserid`") && list.Where(i => i["name"].ToString().ToLower().Contains("modifieruserid")).FirstOrDefault() != null) { sqlColumns.Append(",[ModifierUserId`"); sqlValues.Append(",'" + _userId + "'"); }
        //                       if (!sqlColumns.ToString().ToLower().Split(',').Contains("`creationtime`") && list.Where(i => i["name"].ToString().ToLower().Contains("creationtime")).FirstOrDefault() != null) { sqlColumns.Append(",[CreationTime`"); sqlValues.Append(",'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "'"); }
        //                       if (!sqlColumns.ToString().ToLower().Split(',').Contains("`modificationtime`") && list.Where(i => i["name"].ToString().ToLower().Contains("modificationtime")).FirstOrDefault() != null) { sqlColumns.Append(",[ModificationTime`"); sqlValues.Append(",'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "'"); }
        //                       if (!sqlColumns.ToString().ToLower().Split(',').Contains("`isdeleted`") && list.Where(i => i["name"].ToString().ToLower().Contains("isdeleted")).FirstOrDefault() != null) { sqlColumns.Append(",[IsDeleted`"); sqlValues.Append(",'false'"); }
        //                   }
        //               }
        //               var FieldUniques = formFields.Where(k => k["isunique"].ToString() != null && k["isunique"].ToString() == "1" && k["formid"].ToString() == formId).ToList();   //查找字段是否唯一值
        //               if (FieldUniques != null && FieldUniques.Count > 0)
        //               {
        //                   foreach (var fu in FieldUniques)
        //                   {
        //                       strWhere = fu["dataindex"].ToString() + "='" + keyValuePairs[fu["dataindex"].ToString().ToLower()] + "' AND IsDeleted<>'1'";
        //                       List<JObject> jObjects = _formDataRepo.GetPermissionData(form["tablename"].ToString(), strWhere, tenId);
        //                       if (jObjects != null && jObjects.Count > 0)
        //                       {
        //                           throw new UserFriendlyException(string.Format(fu["name"].ToString() + "`" + keyValuePairs[fu["dataindex"].ToString().ToLower()] + "]已存在，请检查重新输入！", form["tablename"].ToString()));
        //                       }
        //                       else continue;
        //                   }
        //               }
        //               bool result = false;
        //               try
        //               {
        //                   result = _formDataRepo.CreateForm(form["tablename"].ToString(), sqlColumns.Remove(0, 1), sqlValues.Remove(0, 1), tenId);
        //                   if (result)
        //                   {
        //                       return "表单[" + form["name"].ToString() + "]成功添加1条数据！";
        //                   }
        //                   else return "表单[" + form["name"].ToString() + "]添加失败！";
        //               }
        //               catch (Exception ex)   //添加AIOLog日志，并提示
        //               {
        //                   throw new UserFriendlyException("添加语句出错,详细请查看AIOLog日志！", string.Format("拼接语句如下：" + "insert into [{0}]({1}) values({2})", form["tablename"].ToString(), sqlColumns.Remove(0, 1), sqlValues.Remove(0, 1)));
        //               }
        //           }
        //           catch (Exception ex)
        //           {
        //               UserFriendlyException userFriendlyException = (UserFriendlyException)ex;
        //               throw new UserFriendlyException(ex.Message, userFriendlyException.Details ?? "");
        //               //throw new UserFriendlyException(ex.Message ?? "", string.Format("apiAdd添加方法异常！"));
        //           }
        //       }

        ///// <summary>
        ///// 通过api方式编辑数据
        ///// </summary>
        ///// <param name="input">formid(添加数据的表单Id),_id(参数Id值),_userId(用户),_tenantid(租户)</param>
        ///// <returns></returns>
        //public string RpcApiEdit(JObject input)
        //{

        //    if (input == null) { throw new UserFriendlyException(string.Format("请提供固定_formid,_userid,_tenantid,_dataid以及表数据编辑参数！")); }
        //    try
        //    {
        //        long _userId = 0; int? tenId = 0;
        //        JProperty curNode = null;
        //        StringBuilder strUpdateSql = new StringBuilder();
        //        Dictionary<string, string> dic = new Dictionary<string, string>();
        //        JObject form = null;
        //        string formId = string.Empty;
        //        string _id = "";
        //        string id = "", key = "";
        //        string primaryKay = "_id";
        //        string[] PrimaryId = null;
        //        List<JObject> formFields = null;
        //        string[] ManagementUsers = new string[] { }, ManagementGroup = new string[] { };
        //        Dictionary<string, object> keyValuePairs = new Dictionary<string, object>();
        //        JObject j = (JObject)JsonConvert.DeserializeObject(input.ToString().ToLower());
        //        if (j != null && j.ContainsKey("_userid"))
        //        {
        //            curNode = j.Property("_userid");
        //            long.TryParse((curNode.Value ?? "").ToString(), out _userId);
        //            if (_userId <= 0) { throw new UserFriendlyException(string.Format("未获取到登录信息！")); }
        //        }
        //        if (j != null && j.ContainsKey("_tenantid"))
        //        {
        //            curNode = j.Property("_tenantid");
        //            if ((curNode.Value ?? "").ToString().ToLower() == "null")
        //            {
        //                tenId = null;
        //            }
        //            else tenId = Convert.ToInt32(curNode.Value.ToString());
        //        }
        //        if (j != null && j.ContainsKey("_formid"))
        //        {
        //            curNode = j.Property("_formid");
        //            formId = (string)curNode.Value;
        //            var Form = _formDataRepo.GetPermissionData("forms", "", " ID='" + formId + "' and IsDeleted='0' ", tenId);
        //            //form = _iFormRepo.FirstOrDefault(formId);
        //            if (Form == null || Form.Count <= 0) throw new UserFriendlyException(string.Format("未获取此表单相关信息，确定_formid值为[" + formId + "]?"));
        //            form = Form[0];
        //            if (form != null && (form["typeid"].ToString().ToLower() == FormType.f3 || form["typeid"].ToString().ToLower() == FormType.f4))
        //                throw new UserFriendlyException(string.Format("当前表单类型不支持此操作，请检查此表单设计功能！"));
        //            if (!string.IsNullOrEmpty(form["managementusers"].ToString()))
        //                ManagementUsers = form["managementusers"].ToString().Split(',');
        //            if (!string.IsNullOrEmpty(form["managementgroup"].ToString()))
        //                ManagementGroup = form["managementgroup"].ToString().Split(',');
        //            formFields = _formDataRepo.GetPermissionData("FormFields", "", " FormId='" + formId + "' and IsDeleted='0' ", tenId);
        //            primaryKay = string.IsNullOrEmpty(form["primarykey"].ToString()) ? primaryKay : form["primarykey"].ToString();
        //        }
        //        else
        //        {
        //            throw new UserFriendlyException(string.Format("请提供_formid参数和值！"));
        //        }
        //        curNode = (JProperty)input.First;
        //        while (curNode != null)
        //        {
        //            if (curNode.Name.ToLower() == "_userid" || curNode.Name.ToLower() == "_tenantid")
        //            {
        //                //if (curNode.Name.ToLower() == "_userid")
        //                //{
        //                //    long.TryParse((curNode.Value ?? "").ToString(), out _userId);
        //                //    if (_userId <= 0) { throw new UserFriendlyException(string.Format("未获取到登录信息！")); break; }
        //                //}
        //                //else
        //                //{
        //                //    if ((curNode.Value ?? "").ToString().ToLower() == "null")
        //                //    {
        //                //        tenId = null;
        //                //    }
        //                //    else tenId = Convert.ToInt32(curNode.Value.ToString());

        //                //}
        //                curNode = (JProperty)curNode.Next;
        //                continue;
        //            }
        //            if (curNode.Name.ToLower() == "_formid")
        //            {
        //                //formId = (string)curNode.Value;
        //                //var Form = _formDataRepo.GetPermissionData("forms", "tablename,primarykey,typeid", " ID='" + formId + "' and IsDeleted='0' ");
        //                ////form = _iFormRepo.FirstOrDefault(formId);
        //                //if (Form == null || Form.Count <= 0) throw new UserFriendlyException(string.Format("未获取此表单相关信息！"));
        //                //form = Form[0];
        //                //formFields = _formDataRepo.GetPermissionData("FormFields", "", " FormId='" + formId + "' and IsDeleted='0' ");
        //                curNode = (JProperty)curNode.Next;
        //                continue;
        //            }
        //            else if (curNode.Name.ToLower() == "_dataid")
        //            {
        //                if ((curNode.Value ?? "").ToString().Trim().StartsWith("`") && (curNode.Value ?? "").ToString().Trim().EndsWith("`"))
        //                {
        //                    PrimaryId = JsonConvert.DeserializeObject<string[]>(curNode.Value.ToString());
        //                }
        //                else PrimaryId = (curNode.Value ?? "").ToString().Trim().Split(',');
        //            }
        //            else
        //            {
        //                if (formFields != null)
        //                {
        //                    var ff = formFields.FirstOrDefault(i => i["dataindex"].ToString().ToLower() == curNode.Name.ToLower());

        //                    if (ff != null && ff["relatype"].ToString().Trim() == "2") { curNode = (JProperty)curNode.Next; continue; }; //关联字段
        //                }
        //                curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("'", "\"") : curNode.Value;   //替换特殊字符, 'sql识别字符
        //                curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("{", "{{") : curNode.Value;   //替换特殊字符,{ Format识别字符
        //                curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("}", "}}") : curNode.Value;   //替换特殊字符,} Format识别字符
        //                strUpdateSql.Append(",`" + curNode.Name + "`='" + curNode.Value + "'");
        //            }
        //            keyValuePairs.Add(curNode.Name.ToLower(), curNode.Value);
        //            //if (curNode.Name.ToLower() == key) id = (string)curNode.Value;  //获取最原先ID值，确保ID值不可更改
        //            curNode = (JProperty)curNode.Next;
        //        }
        //        //if (_userId <= 0) { throw new UserFriendlyException(string.Format("未获取到登录信息！")); }
        //        if (form == null || form.Count <= 0)
        //        {
        //            throw new UserFriendlyException(string.Format("未获取到相关表单信息！"));
        //        }
        //        if (PrimaryId != null && PrimaryId.Length > 0)
        //        {
        //            foreach (string str in PrimaryId)
        //            {
        //                _id += ",'" + str + "'";
        //            }
        //            if (!string.IsNullOrEmpty(_id)) _id = _id.Substring(1, _id.Length - 1);
        //        }
        //        if (string.IsNullOrEmpty(formId) || _id == "0" || _id == "")
        //        {
        //            string err = "数据更新请求异常，缺少必要参数！";
        //            err += string.IsNullOrEmpty(formId) ? "" : " 【formId】不能为空 ";
        //            err += _id == "0" ? "" : " 【_id】不能为空 ";
        //            throw new UserFriendlyException(err);
        //        }

        //        if (!id.Equals(_id) && key != "" && key != null)  //映射主键，值不可随意更改，防止其它表引用
        //        {
        //            var l = _formFieldRepo.GetAll().Where(g => g.FormId == formId && g.DataIndex.ToLower() == key.ToLower()).ToList();
        //            if (l != null && l.Count > 0)
        //                throw new UserFriendlyException(l[0].Name + "`值]为数据唯一标识，不可更改！");
        //            else throw new UserFriendlyException("数据唯一标识列，[值]不可更改！");
        //        }
        //        if (form["typeid"].ToString().ToLower() == FormType.f1)
        //        {
        //            primaryKay = form["primarykey"].ToString();
        //        }
        //        if (!_formRepo.IsTableExist(form["tablename"].ToString(), tenId))
        //        {
        //            throw new UserFriendlyException(string.Format("操作请求异常，表【{0}】不存在！", form["tablename"]));
        //        }
        //        if (!_formRepo.IsColumnExist(form["tablename"].ToString(), primaryKay, tenId))
        //        {
        //            throw new UserFriendlyException(string.Format("操作请求异常，表【{0}】中不存在主键列名【{1}】！", form["tablename"].ToString(), primaryKay));
        //        }
        //        #region 获取用户组
        //        var teamUser = _formDataRepo.GetPermissionData("TeamUsers", "TeamId", " UId='" + _userId + "' and TenantId='" + tenId + "' ", tenId);
        //        string TeamId = "";
        //        foreach (var obj in teamUser)
        //        {
        //            if (string.IsNullOrEmpty(TeamId)) TeamId = obj["teamid"].ToString();
        //            else
        //                TeamId += "," + obj["teamid"].ToString();
        //        }
        //        if (!string.IsNullOrEmpty(TeamId))
        //        {
        //            Authorization.Users.UserManager.UserTeams = TeamId.Split(",");
        //        }
        //        else Authorization.Users.UserManager.UserTeams = new string[] { };
        //        #endregion
        //        //检测操作权限
        //        ManagementAuthorityMethod(form["id"].ToString(), ManagementUsers, ManagementGroup, _userId.ToString(), Authorization.Users.UserManager.UserTeams, false);
        //        if (!keyValuePairs.ContainsKey("modifieruserid") || !keyValuePairs.ContainsKey("modificationtime"))
        //        {
        //            //防止自定义表被映射
        //            List<JObject> list = _formDataRepo.syscolumnsField(form["tablename"].ToString(), "'modifieruserid','modificationtime'", tenId);
        //            if (list != null && list.Count > 0)
        //            {
        //                if (strUpdateSql.Length > 0)
        //                {
        //                    if (!keyValuePairs.ContainsKey("modifieruserid"))
        //                    {
        //                        var ModUserField = list.Where(i => i["name"].ToString().ToLower().Contains("modifieruserid")).FirstOrDefault();
        //                        if (ModUserField != null && ModUserField.Count > 0)   //说明没传ModifierUserId参数
        //                            strUpdateSql.Append(string.Format(",[ModifierUserId]='{0}'", _userId));
        //                    }
        //                    if (!keyValuePairs.ContainsKey("modificationtime"))
        //                    {
        //                        var ModTimeField = list.Where(i => i["name"].ToString().ToLower().Contains("modificationtime")).FirstOrDefault();
        //                        if (ModTimeField != null && ModTimeField.Count > 0) //说明没传ModificationTime参数
        //                            strUpdateSql.Append(string.Format(",[ModificationTime]='{0}'", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
        //                    }
        //                }
        //            }
        //        }
        //        int result = 0;
        //        try
        //        {
        //            result = _formDataRepo.ApiUpdatgeForm(form["tablename"].ToString(), strUpdateSql.Remove(0, 1), primaryKay, _id, tenId);
        //            if (result <= 0) return "表单[" + form["name"].ToString() + "]未更新任何数据！";
        //            else return "表单[" + form["name"].ToString() + "]已成功更新(" + result + ")条数据！";
        //        }
        //        catch (Exception ex)
        //        {
        //            throw new UserFriendlyException(ex.Message ?? "", string.Format("拼接语句如下：" + " update[{ 0}] set { 1} where[{ 2 }]= '{3}'", form["tablename"].ToString(), strUpdateSql.Remove(0, 1), primaryKay, _id));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new UserFriendlyException(ex.Message ?? "", string.Format("apiEdit编辑方法异常！"));
        //    }
        //}
        ///// <summary>
        /// 删除
        /// </summary>
        /// <param name="input"></param>
        /// <returns>只支持精准删除，不支持用OR做删除语句</returns>
        //public string RpcApiDelete(JObject input)
        //{
        //    if (input == null) { throw new UserFriendlyException(string.Format("请提供固定_formid,_userid,_tenantid以及表数据删除参数！")); }
        //    long _userId = 0; int? tenId = 0;
        //    JProperty curNode = null;
        //    string formId = string.Empty;
        //    StringBuilder strDeleteSql = new StringBuilder();
        //    JObject form = null;
        //    string MultinomialValue = "";
        //    string[] ManagementUsers = new string[] { }, ManagementGroup = new string[] { };
        //    JObject j = (JObject)JsonConvert.DeserializeObject(input.ToString().ToLower());
        //    if (j != null && j.ContainsKey("_userid"))
        //    {
        //        curNode = j.Property("_userid");
        //        long.TryParse((curNode.Value ?? "").ToString(), out _userId);
        //        if (_userId <= 0) { throw new UserFriendlyException(string.Format("未获取到登录信息！")); }
        //    }
        //    if (j != null && j.ContainsKey("_tenantid"))
        //    {
        //        curNode = j.Property("_tenantid");
        //        if ((curNode.Value ?? "").ToString().ToLower() == "null")
        //        {
        //            tenId = null;
        //        }
        //        else tenId = Convert.ToInt32(curNode.Value.ToString());
        //    }
        //    if (j != null && j.ContainsKey("_formid"))
        //    {
        //        curNode = j.Property("_formid");
        //        formId = (string)curNode.Value;
        //        var Form = _formDataRepo.GetPermissionData("forms", "", " ID='" + formId + "' and IsDeleted='0' ", tenId);
        //        if (Form == null || Form.Count <= 0) throw new UserFriendlyException(string.Format("未获取此表单相关信息，确定_formid值为[" + formId + "]?"));
        //        form = Form[0];
        //        if (form != null && (form["typeid"].ToString().ToLower() == FormType.f3 || form["typeid"].ToString().ToLower() == FormType.f4))
        //            throw new UserFriendlyException(string.Format("当前表单类型不支持此操作，请检查此表单设计功能！"));
        //        if (!string.IsNullOrEmpty(form["managementusers"].ToString()))
        //            ManagementUsers = form["managementusers"].ToString().Split(',');
        //        if (!string.IsNullOrEmpty(form["managementgroup"].ToString()))
        //            ManagementGroup = form["managementgroup"].ToString().Split(',');
        //        //formFields = _formDataRepo.GetPermissionData("FormFields", "", " FormId='" + formId + "' and IsDeleted='0' ");
        //        //primaryKay = string.IsNullOrEmpty(form["primarykey"].ToString()) ? primaryKay : form["primarykey"].ToString();
        //    }
        //    else
        //    {
        //        throw new UserFriendlyException(string.Format("请提供_formid参数和值！"));
        //    }
        //    curNode = (JProperty)input.First;
        //    while (curNode != null)
        //    {
        //        if (curNode.Name.ToLower() == "_userid" || curNode.Name.ToLower() == "_tenantid")
        //        {
        //            //if (curNode.Name.ToLower() == "_userid")
        //            //{
        //            //    long.TryParse((curNode.Value ?? "").ToString(), out _userId);
        //            //    if (_userId <= 0) { throw new UserFriendlyException(string.Format("未获取到登录信息！")); break; }
        //            //}
        //            //else
        //            //{
        //            //    if ((curNode.Value ?? "").ToString().ToLower() == "null")
        //            //    {
        //            //        tenId = null;
        //            //    }
        //            //    else tenId = Convert.ToInt32(curNode.Value.ToString());

        //            //}
        //            curNode = (JProperty)curNode.Next;
        //            continue;
        //        }
        //        if (curNode.Name.ToLower() == "_formid")
        //        {
        //            //formId = (string)curNode.Value;
        //            //form = _formRepo.Get(formId);
        //            curNode = (JProperty)curNode.Next;
        //            continue;
        //        }
        //        else
        //        {
        //            curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("'", "\"") : curNode.Value;   //替换特殊字符, 'sql识别字符
        //            curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("{", "{{") : curNode.Value;   //替换特殊字符,{ Format识别字符
        //            curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("}", "}}") : curNode.Value;   //替换特殊字符,} Format识别字符
        //            MultinomialValue = "";
        //            if ((curNode.Value ?? "").ToString().Trim().StartsWith("`") && (curNode.Value ?? "").ToString().Trim().EndsWith("`"))
        //            {
        //                string[] JsonValue = JsonConvert.DeserializeObject<string[]>(curNode.Value.ToString());
        //                foreach (string value in JsonValue)
        //                {
        //                    MultinomialValue += ",'" + value + "'";
        //                }
        //                if (!string.IsNullOrEmpty(MultinomialValue))
        //                {
        //                    MultinomialValue = MultinomialValue.Substring(1, MultinomialValue.Length - 1);
        //                    if (strDeleteSql.Length == 0) strDeleteSql.Append(" [" + curNode.Name + "] IN (" + curNode.Value + ")");
        //                    else
        //                        strDeleteSql.Append(" AND [" + curNode.Name + "] IN (" + curNode.Value + ")");
        //                }
        //            }
        //            else
        //            {
        //                if (strDeleteSql.Length == 0) strDeleteSql.Append("  [" + curNode.Name + "`='" + curNode.Value + "'");
        //                else
        //                    strDeleteSql.Append(" AND [" + curNode.Name + "`='" + curNode.Value + "'");
        //            }
        //        }
        //        //if (curNode.Name.ToLower() == key) id = (string)curNode.Value;  //获取最原先ID值，确保ID值不可更改
        //        curNode = (JProperty)curNode.Next;
        //    }
        //    //if (_userId <= 0) { throw new UserFriendlyException(string.Format("未获取到登录信息！")); }
        //    if (form == null || string.IsNullOrEmpty(form["id"].ToString()))
        //    {
        //        throw new UserFriendlyException(string.Format("未获取到相关表单信息！"));
        //    }
        //    #region 获取用户组
        //    var teamUser = _formDataRepo.GetPermissionData("TeamUsers", "TeamId", " UId='" + _userId + "' and TenantId='" + tenId + "' ", tenId);
        //    string TeamId = "";
        //    foreach (var obj in teamUser)
        //    {
        //        if (string.IsNullOrEmpty(TeamId)) TeamId = obj["teamid"].ToString();
        //        else
        //            TeamId += "," + obj["teamid"].ToString();
        //    }
        //    if (!string.IsNullOrEmpty(TeamId))
        //    {
        //        Authorization.Users.UserManager.UserTeams = TeamId.Split(",");
        //    }
        //    else Authorization.Users.UserManager.UserTeams = new string[] { };
        //    #endregion
        //    //检测操作权限
        //    ManagementAuthorityMethod(form["id"].ToString(), ManagementUsers, ManagementGroup, _userId.ToString(), Authorization.Users.UserManager.UserTeams, false);         // 防止自定义表被映射
        //    List<JObject> list = _formDataRepo.syscolumnsField(form["tablename"].ToString(), "'IsDeleted','DeletionTime','DeleterUserId'", tenId);
        //    int result = 0;
        //    if (list != null && list.Count > 0)   //
        //    {
        //        var IsDeleted = list.Where(i => i["name"].ToString().ToLower().Contains("isdeleted")).FirstOrDefault();
        //        if (IsDeleted != null && IsDeleted.Count > 0)    //软删除
        //        {
        //            StringBuilder setSql = new StringBuilder();
        //            setSql.Append(" IsDeleted='1' ");
        //            var DeletionTime = list.Where(i => i["name"].ToString().ToLower().Contains("deletiontime")).FirstOrDefault();
        //            if (DeletionTime != null && DeletionTime.Count > 0) setSql.Append(",deletiontime='" + DateTime.Now + "'");
        //            var DeleterUserId = list.Where(i => i["name"].ToString().ToLower().Contains("deleteruserid")).FirstOrDefault();
        //            if (DeleterUserId != null && DeleterUserId.Count > 0) setSql.Append(",deleteruserid='" + _userId + "'");
        //            //删除未（软）删除的数据
        //            if (strDeleteSql.Length == 0) strDeleteSql.Append("  [IsDeleted]='0'");
        //            else strDeleteSql.Append(" AND  [IsDeleted]='0'");
        //            result = _formDataRepo.ApiUpdatgeForm(form["tablename"].ToString(), setSql, strDeleteSql, tenId);
        //            if (result <= 0) return "表单[" + form["name"].ToString() + "]未删除任何数据！";
        //            else return "表单[" + form["name"].ToString() + "]已成功(软)删除(" + result + ")条数据！";
        //        }
        //        else  //真删除
        //        {
        //            result = _formDataRepo.ApiDeleteForm(form["tablename"].ToString(), strDeleteSql.ToString(), tenId);
        //            //增加AIO日志
        //            if (result <= 0) return "表单[" + form["name"].ToString() + "]未更新任何数据！";
        //            else return "表单[" + form["name"].ToString() + "]已成功删除(" + result + ")条数据！";
        //        }
        //    }
        //    else   //真实删除
        //    {
        //        result = _formDataRepo.ApiDeleteForm(form["tablename"].ToString(), strDeleteSql.ToString(), tenId);
        //        //增加AIO日志
        //        if (result <= 0) return "表单[" + form["name"].ToString() + "]未更新任何数据！";
        //        else return "表单[" + form["name"].ToString() + "]已成功删除(" + result + ")条数据！";
        //    }
        //}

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

    public class DataDto
    {
        /// <summary>
        /// 执行的sql
        /// </summary>
        /// <value></value>
        public string Sql { get; set; }
        public Form Form { get; set; }
        /// <summary>
        /// 主键列
        /// </summary>
        /// <value></value>
        public string PrimaryKey { get; set; }
        /// <summary>
        /// 主键值
        /// </summary>
        /// <value></value>
        public string PrimaryValue { get; set; }
        /// <summary>
        /// 关联明细数据
        /// </summary>
        /// <typeparam name="SubListDto"></typeparam>
        /// <returns></returns>
        public List<SubListDto> Sublist = new List<SubListDto>();
        /// <summary>
        /// 关联标签数据
        /// </summary>
        /// <typeparam name="TagsDto"></typeparam>
        /// <returns></returns>
        public List<TagsDto> TagsList = new List<TagsDto>();
    }
    public class SubListDto
    {
        public string SubFormId { get; set; }
        public JArray SubDatas { get; set; }
        /// <summary>
        /// 与主表关联的外键字段编号
        /// </summary>
        /// <value></value>
        public string RelaFieldId { get; set; }
    }

    /// <summary>
    /// 记录数据标签关联表的数据，用于新增和修改
    /// </summary>
    public class TagsDto
    {
        public string TagFormId { get; set; }
        public List<string> TagIds { get; set; }
        /// <summary>
        /// 与主表数据关联的外键字段编号
        /// </summary>
        /// <value></value>
        public string DataFieldId { get; set; }
        /// <summary>
        /// 与标签表关联的外键字段编号
        /// </summary>
        public string TagFieldId { get; set; }
    }

}
