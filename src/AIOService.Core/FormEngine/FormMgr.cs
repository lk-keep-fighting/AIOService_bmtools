using System;
using System.Collections.Generic;
using System.Linq;
using Abp.Domain.Repositories;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.IRepositories;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.EntityFrameworkCore;
using AIOService.Authorization;
using AutoMapper;

namespace AIOService.Core.FormEngine
{
    public class FormMgr : AIOServiceCoreModule
    {
        IFormRepository _formRepo;
        IRepository<FormField, string> _formFieldRepo;

        public FormMgr(IFormRepository formRepo,
           IRepository<FormField, string> formFieldRepo
           )
        {
            _formRepo = formRepo;
            _formFieldRepo = formFieldRepo;
        }
        public IFormRepository FormRepo { get { return _formRepo; } }
        public IRepository<FormField, string> FormFieldRepo { get { return _formFieldRepo; } }
        public FormDto GetForm(string formId)
        {
            var form = _formRepo.FirstOrDefault(i => i.Id == formId);
            if (form == null)
            {
                return null;
                // throw new Exception(string.Format("表单{0}不存在", formId));
            }
            var dto = Mapper.Map<FormDto>(form);
            return dto;
        }
        public FormFieldDto GetField(string fieldId)
        {
            var field = _formFieldRepo.FirstOrDefault(i => i.Id == fieldId);
            if (field == null)
            {
                return null;
                // throw new Exception(string.Format("字段{0}不存在", fieldId));
            }
            var dto = Mapper.Map<FormFieldDto>(field);
            return dto;
        }
        public List<FormFieldDto> GetFields(List<string> ids)
        {
            var fields = _formFieldRepo.GetAllList(i => ids.Contains(i.Id));
            return Mapper.Map<List<FormFieldDto>>(fields);
        }
        /// <summary>
        /// 通过formId获取完整form对象，包含fields
        /// </summary>
        /// <param name="formId"></param>
        /// <returns></returns>
        public FormDto GetFormAndFields(string formId)
        {
            var dto = GetForm(formId);
            var fields = _formFieldRepo.GetAllList(i => i.FormId == formId);
            dto.Fields = Mapper.Map<List<FormFieldDto>>(fields);
            return dto;
        }
        public List<FormFieldDto> GetFieldsByFormId(string formId)
        {
            var fields = _formFieldRepo.GetAllList(i => i.FormId == formId);
            return Mapper.Map<List<FormFieldDto>>(fields);
        }
        /// <summary>
        /// 复制表单，复制主表、字段、权限
        /// </summary>
        /// <param name="formId"></param>
        public void CopyForm(CopyFormInput input)
        {
            try
            {

                var formId = input.FormId;
                var sourceForm = _formRepo.GetAllIncluding(f => f.FormFields, f => f.FormUserRoles).Where(i => i.Id == formId).FirstOrDefault();
                var sourceFormJson = JsonConvert.SerializeObject(sourceForm);
                var targetForm = JsonConvert.DeserializeObject<Form>(sourceFormJson);
                var newFormId = Guid.NewGuid().ToString();
                targetForm.Id = newFormId;
                targetForm.Name = string.IsNullOrEmpty(input.NewName) ? targetForm.Name += input.Type : input.NewName;
                targetForm.CategoryId = input.CategoryId ?? sourceForm.CategoryId;
                Dictionary<string, string> fieldOldxNewId = new Dictionary<string, string>();
                foreach (var item in targetForm.FormFields)
                {
                    item.FormId = newFormId;
                    item.InheritFieldId = item.Id;
                    var newFieldId = Guid.NewGuid().ToString();
                    fieldOldxNewId.Add(item.Id.ToString(), newFieldId);//保存老的和对应新的filedId，用于关联字段替换
                    item.Id = newFieldId;
                    if (item.RelaFormId == formId)
                    {
                        item.RelaFormEntity = null;
                        item.RelaFormId = newFormId;
                    }//关联自己的字段，替换formid
                }
                foreach (var item in fieldOldxNewId.Keys)
                {
                    foreach (var f in targetForm.FormFields)
                    {
                        if (f.RelaFieldId == item)//关联展示所关联的列替换为新编号
                        {
                            f.RelaField = null;
                            f.RelaFieldId = fieldOldxNewId[item];
                        }
                        if (f.RelaFormFieldId == item)
                        {
                            f.RelaFormFieldId = fieldOldxNewId[item];
                        }
                        if (f.RelaFilters != null && f.RelaFilters.Length > 0)//级联筛选的字段编号替换为新编号
                        {
                            f.RelaFilters = f.RelaFilters.Replace(item, fieldOldxNewId[item]);
                        }
                    }
                }
                List<FormUserRole> newUserRole = new List<FormUserRole>();
                foreach (var item in targetForm.FormUserRoles)
                {
                    newUserRole.Add(new FormUserRole() { RoleId = item.RoleId, UserId = item.UserId, FormId = newFormId, Type = item.Type });
                }
                targetForm.FormUserRoles = newUserRole;
                var newTableName = string.IsNullOrEmpty(sourceForm.TableName) ? targetForm.Id : sourceForm.TableName;
                if (input.Type == "new" || input.Type == "copy") newTableName += "_" + new Random().Next(999);
                if (input.Type == "map") targetForm.TypeId = "F1";
                else if (input.Type == "dto") targetForm.TypeId = "dto";
                targetForm.TableName = newTableName;
                targetForm.InheritFormId = input.FormId;
                _formRepo.Insert(targetForm);
                _formRepo.CopyForm(sourceForm.TableName, newTableName, input.Type);
            }
            catch (Exception ex)
            {
                throw new Abp.UI.UserFriendlyException(ex.ToString());
            }
        }
        // public void CreateFormFromQuery(QryFormDataInput input, AuthInfoDto auth)
        // {
        //     var sqlDto = _sqlBuilder.BuildSql(input.FormId, input.Ids, input.VisIds, input.ColumnList, input.Filters, auth, input.ShowFieldIds, input.GroupFieldIds, input.EachFieldMethod);
        //     Form form = new Form();
        //     form = AutoMapper.Mapper.Map<Form>(sqlDto.form);
        //     form.Id = Guid.NewGuid().ToString();
        //     form.Name = form.Name + "-查询视图";
        //     form.ViewSource = sqlDto.selectSql.ToString();
        //     form.ViewType = "1";
        //     form.TypeId = "F1";
        //     var fields = form.FormFields.Where(f => input.ShowFieldIds.Contains(f.Id)).ToList();
        //     fields.ForEach(f =>
        //     {
        //         f.Id = Guid.NewGuid().ToString();
        //         if (f.Type == "showRelay")
        //         {
        //             f.RelaFieldId = "";
        //             f.Type = "qrySelect";
        //         }
        //         f.DefaultValue = "";//清空默认值
        //     });
        //     form.FormOperates = null;
        //     form.FormFields = fields;
        // }
    }
}
