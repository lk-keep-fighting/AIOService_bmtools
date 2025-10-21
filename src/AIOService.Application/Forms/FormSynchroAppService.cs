using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;
using AIOService.IRepositories;
using AutoMapper;
using Abp.UI;
using AIOService.Core.FormEngine;
using AIOService.Dto;
using System.Linq;

namespace AIOService.Forms
{
    public class FormSyncAppService : AIOServiceAppServiceBase, IFormSyncAppService
    {
        IFormViewAppService _formViewAppService;
        IFormRepository _formRepo;
        IFormDataRepository _formData;
        DataFilter _dataFilter;
        IFormFieldRepository _formFieldRepo;
        public FormSyncAppService(IFormViewAppService formViewAppService, IFormRepository formRepo, IFormDataRepository formData,
            IFormFieldRepository formFieldRepo,
            DataFilter dataFilter)
        {
            _formViewAppService = formViewAppService;
            _formRepo = formRepo;
            _formData = formData;
            _dataFilter = dataFilter;
            _formFieldRepo = formFieldRepo;
        }
        /// <summary>
        /// 增量同步(使用此功能，先登录)
        /// </summary>
        /// <param name="jObject">{msgId:"唯一标识",formId:"表单Id",timeStamp:"时间戳"}</param>
        /// <returns>{msg:"",formId:"",timeStamp:"",result:{数据对象}}</returns>
        public JObject IncrementalSync(JObject input)
        {
            JObject result = new JObject();
            if (input == null) throw new UserFriendlyException("未获取到参数信息！");
            JProperty curNode = (JProperty)input.First;
            if (curNode == null) throw new UserFriendlyException("传参有误！");
            if (AbpSession.UserId == null || AbpSession.UserId == 0) throw new UserFriendlyException("未登录！");
            string msgId = "", formId = ""; string timeStamp = null;
            while (curNode != null)
            {
                if (curNode.Name.ToLower() == "msgid") msgId = curNode.Value.ToString();
                if (curNode.Name.ToLower() == "formid") formId = curNode.Value.ToString();
                if (curNode.Name.ToLower() == "timestamp") timeStamp = curNode.Value.ToString();
                curNode = (JProperty)curNode.Next;
            }
            if (string.IsNullOrEmpty(formId)) throw new UserFriendlyException("未获取表单参数值！");  //formId为空
            var form = _formRepo.FirstOrDefault(i => i.Id == formId && !i.IsDeleted);
            if (form == null || string.IsNullOrEmpty(form.Id)) throw new UserFriendlyException("未检测此表单相关信息！");  //formId值不存在
            //var objSysClm = _formData.syscolumns(form.TableName, "_ts", AbpSession.TenantId);
            // var tsField = form.FormFields.FirstOrDefault(i => i.DataIndex == "_ts");
            // if (tsField == null) throw new UserFriendlyException("此表单未开启同步功能，请添加_ts列，类型为timestamp。");     //表示没有开启同步
            QryFormDataInput qryForm = new QryFormDataInput();
            qryForm.FormId = formId;
            qryForm.PageNumber = 1;
            qryForm.PageSize = 2000;
            qryForm.ColumnList = new List<QryColumn>() { new QryColumn() { timeStamp = timeStamp } };
            //qryForm.FormTypes = Base.FormType.f3;   //同步
            //if (timeStamp != null && timeStamp.Length > 0)
            //{
            //    qryForm.ColumnList = new List<AIOService.Dto.QryColumn>() {
            //    new AIOService.Dto.QryColumn(){
            //        timeStamp=timeStamp
            //    }
            //};
            //}
            result.Add("msgId", msgId);
            result.Add("formId", formId);
            result.Add("timeStamp", timeStamp);
            try
            {
                var obj = _dataFilter.GetSyncData(qryForm, CurUserAuthInfo);
                if (obj != null)
                {
                    result.Add("result", JToken.FromObject(obj.Items));
                }
                else
                {
                    throw new UserFriendlyException("获取数据失败！");
                }
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.Message);
            }

            return result;
        }
    }
}
