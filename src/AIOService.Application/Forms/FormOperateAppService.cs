using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.UI;
using AIOService.Forms.Dto;
using System;
using System.Collections.Generic;
using AIOService.Utilities;
using System.Text;
using AIOService.Entities;
using AIOService.IRepositories;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Collections;
using AIOService.Authorization;
using AIOService.Core.Dto;
using AIOService.Core.FormEngine;

namespace AIOService.Forms
{
    // [Abp.Authorization.AbpAuthorize]
    public class FormOperateAppService : AIOServiceAppServiceBase, IFormOperateAppService
    {

        IFormRepository _formRepo;
        IRepository<FormOperate, long> _formOperate;
        IRepository<FormOperateUserRole, long> _formOperateUserRoleRepo;
        IRepository<Form, string> _form;
        IFormOperateRepository _formOperateRep;
        IFormUserRoleRepository _teamUsers;
        FormAuthManager _formAuthManager;
        WorkflowBuilder _workflowBuilder;
        public FormOperateAppService(IFormRepository formRepo,
        IRepository<FormOperate, long> formOperate,
        IRepository<FormOperateUserRole, long> formOperateUserRoleRepo,
        IRepository<Form, string> form, IFormOperateRepository formOperateRep, IFormUserRoleRepository teamUsers,
        FormAuthManager formAuthManager,
        WorkflowBuilder workflowBuilder)
        {
            _formRepo = formRepo;
            _formOperate = formOperate;
            _form = form;
            _formOperateRep = formOperateRep;
            _formOperateUserRoleRepo = formOperateUserRoleRepo;
            _teamUsers = teamUsers;
            _formAuthManager = formAuthManager;
            _workflowBuilder = workflowBuilder;
        }
        public PagedResultDto<FormOperateDto> GetListToManage(string formId)
        {
            if (!_formAuthManager.IsFormManager(formId))
                throw new UserFriendlyException("您无管理此表单按钮的权限！");
            if (string.IsNullOrEmpty(formId))
            {
                throw new UserFriendlyException(string.Format("缺少参数FormId"));
            }

            List<FormOperate> operates = _formOperate.GetAllList(i => i.FormId == formId)
                                                                                       //添加排序
                                                                                       .OrderBy(x => x.OrderNo).ToList();
            return new PagedResultDto<FormOperateDto>(operates.Count, ObjectMapper.Map<List<FormOperateDto>>(operates));
        }


        /// <summary>
        /// 根据表单ID获取按钮
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public PagedResultDto<FormOperateDto> QryFormOperateALL(FormOperateInputDto input)
        {
            if (input == null || string.IsNullOrEmpty(input.FormId))
            {
                throw new UserFriendlyException(string.Format("缺少参数FormId"));
            }
            //获取权限按钮
            List<FormOperate> operates = _formOperateUserRoleRepo.GetAllIncluding(i => i.OperateEntity)
            .Where(i => i.FormId == input.FormId)
            .Where(i => i.UserId == CurUserId || (i.RoleId.HasValue ? CurUserRoleIds.Contains(i.RoleId.Value) : false))
            .Select(i => i.OperateEntity).Distinct().ToList();
            return new PagedResultDto<FormOperateDto>(operates.Count, ObjectMapper.Map<List<FormOperateDto>>(operates));
        }
        /// <summary>
        /// 根据按钮Id，权限检索表单按钮
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public FormOperateDto QryFormOperateById(EntityDto<int> input)
        {
            if (input == null || input.Id <= 0)
            {
                throw new UserFriendlyException("传参数值有误，请输入Id！");
            }
            //根据Id、权限查找数据
            var oper = _formOperateUserRoleRepo.FirstOrDefault(i => i.Id == input.Id && (i.UserId == CurUserId || CurUserRoleIds.Contains(i.RoleId.Value)));
            if (oper == null)
            {
                throw new UserFriendlyException("未查询到操作！");
            }
            return ObjectMapper.Map<FormOperateDto>(oper);
        }
        /// <summary>
        /// 根据表单添加按钮
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public void Create(FormOperateDto input)
        {
            try
            {
                if (input == null) throw new UserFriendlyException("未获取到参数值！");
                if (string.IsNullOrEmpty(input.FormId)) throw new UserFriendlyException("FormId为空值，请检查！");
                if (string.IsNullOrEmpty(input.Name)) throw new UserFriendlyException("名称不能为空！");
                var list = _formOperate.FirstOrDefault(i => i.Name.Equals(input.Name) && i.FormId == input.FormId);
                if (list != null) throw new UserFriendlyException("按钮[" + input.Name + "]已存在，请重新设定！");
                long operId = _formOperate.InsertAndGetId(ObjectMapper.Map<FormOperate>(input));
                //CurrentUnitOfWork.SaveChanges();

                if (string.IsNullOrEmpty(input.VisibleUsers))
                {
                    input.VisibleUsers = CurUserId.ToString();
                }
                else if (!input.VisibleUsers.Split(',').Contains(CurUserId.ToString()))
                {
                    input.VisibleUsers += "," + CurUserId;
                }
                long uid = 0;
                foreach (var item in input.VisibleUsers.Split(","))
                {
                    if (long.TryParse(item, out uid))
                        _formOperateUserRoleRepo.InsertAsync(new FormOperateUserRole() { FormId = input.FormId, OperateId = operId, UserId = uid });
                }
                int roleId;
                foreach (var item in input.VisibleGroup.Split(","))
                {
                    if (int.TryParse(item, out roleId))
                        _formOperateUserRoleRepo.InsertAsync(new FormOperateUserRole() { FormId = input.FormId, OperateId = operId, RoleId = roleId });
                }
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.Message, ex);
            }
            #region zhushi
            //input.TypeId = "E49";
            // var from = _formRepo.GetAll().Where(i => i.Id == input.FormId);
            // if (from == null || from.ToList().Count() == 0)
            // {
            //     throw new UserFriendlyException("此表已被删除，不允许添加按钮！");
            // }
            //if ( input.TypeId!=null && input.TypeId.Equals("proc") && !string.IsNullOrEmpty(input.ApiAddress))
            //{
            //    if (_formRepo.IsProcNameExist(input.ApiAddress)) //N
            //    {
            //        throw new UserFriendlyException("此存储过程["+input.ApiAddress+"]已存在，请重新设定名称！");
            //    }
            //}
            // string ManagementUsers = from.ToList()[0].ManagementUsers;
            // if (string.IsNullOrEmpty(ManagementUsers) || !ManagementUsers.Split(',').Contains(UserId))
            // {
            //     if (string.IsNullOrEmpty(ManagementUsers)) ManagementUsers = UserId;
            //     else ManagementUsers += ("," + UserId);
            // }
            // var rst = _formOperateRep.Create(new FormOperate()
            // {
            //     ApiAddress = (input.ApiAddress ?? ""),
            //     FormId = (input.FormId ?? ""),
            //     Id = input.Id,
            //     IsAsync = input.IsAsync,
            //     IsDeleted = false,
            //     Name = (input.Name ?? ""),
            //     OrderNo = input.OrderNo,
            //     Parameters = (input.Parameters ?? ""),
            //     TypeId = (input.TypeId ?? ""),
            //     VisibleGroup = (input.VisibleGroup ?? ""),
            //     VisibleUsers = (input.VisibleUsers ?? ""),
            //     ParsFormId = (input.ParsFormId ?? ""),
            //     DataIndex = input.DataIndex ?? 0
            // }, ManagementUsers, AbpSession.TenantId);
            //if (input.TypeId != null && input.TypeId.Equals("proc") && !string.IsNullOrEmpty(input.ApiAddress))
            //{
            //    if (_formRepo.IsProcNameExist(input.ApiAddress)) //N
            //    {
            //        throw new UserFriendlyException("此存储过程[" + input.ApiAddress + "]已存在，添加成功！");
            //    }
            //}

            #endregion
        }
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="input"></param>
        public void Update(FormOperateDto input)
        {
            if (!_formAuthManager.IsFormManager(input.FormId))
                throw new UserFriendlyException("您无此表单的维护权限！");
            if (input == null) throw new UserFriendlyException("未获取到参数值！");
            if (input.Id <= 0) throw new UserFriendlyException("未获取到编辑的按钮编号！");
            if (string.IsNullOrEmpty(input.FormId)) throw new UserFriendlyException("FormId为空值，请检查！");
            if (string.IsNullOrEmpty(input.Name)) throw new UserFriendlyException("名称不能为空！");
            var operate = _formOperate.FirstOrDefault(i => i.Name.Equals(input.Name) && i.FormId == input.FormId && i.Id != input.Id);
            if (operate != null) throw new UserFriendlyException("按钮[" + input.Name + "]已存在，请重新设定！");
            var l = _formOperate.FirstOrDefault(i => i.Id == input.Id && i.FormId == input.FormId);
            if (l == null) throw new UserFriendlyException("此[" + input.Name + "]已被删除！");
            //if (!l.TypeId.Equals(input.TypeId) || !l.ApiAddress.Equals(input.ApiAddress))
            //{
            //    throw new UserFriendlyException("不支持更改按钮类型或地址！");
            //}
            var optEntity = ObjectMapper.Map<FormOperate>(input);
            var rst = _formOperate.Update(input.Id, i =>
            {
                i.Id = input.Id;
                i.Name = input.Name;
                i.FormId = input.FormId;
                i.ParsFormId = input.ParsFormId;
                i.ParsFieldIds = input.ParsFieldIds;
                i.Parameters = input.Parameters;
                i.OrderNo = input.OrderNo;
                i.DataIndex = input.DataIndex ?? 0;
                i.VisibleGroup = input.VisibleGroup;
                i.VisibleUsers = input.VisibleUsers;
                i.ApiAddress = input.ApiAddress;
                i.TypeId = input.TypeId;
                i.IsAsync = input.IsAsync;
                i.DataFilter = input.DataFilter;
                i.Workflow = input.Workflow;
            });
            _formOperateUserRoleRepo.Delete(i => i.OperateId == input.Id && i.RoleId == null);
            long uid = 0;
            foreach (var item in input.VisibleUsers.Split(","))
            {
                if (long.TryParse(item, out uid))
                    _formOperateUserRoleRepo.InsertAsync(new FormOperateUserRole() { FormId = input.FormId, OperateId = input.Id, UserId = uid });
            }
            _formOperateUserRoleRepo.Delete(i => i.OperateId == input.Id && i.UserId == null);
            int roleId;
            foreach (var item in input.VisibleGroup.Split(","))
            {
                if (int.TryParse(item, out roleId))
                    _formOperateUserRoleRepo.Insert(new FormOperateUserRole() { FormId = input.FormId, OperateId = input.Id, RoleId = roleId });
            }
        }
        ///// <summary>
        ///// 单删除FormOperate表单按钮信息（逻辑删除）
        ///// </summary>
        ///// <param name="input">表单按钮编号Id</param>
        //public void DeleteFormOperate(EntityDto<string> input)
        //{
        //    _formOperate.Delete(input.Id);
        //}

        /// <summary>
        /// 批量软删除FormField表单字段信息 (数据删除)
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public void BatchDeleteFormOperateBySoft(List<long> input)
        {
            //string JsonValue = string.Empty;
            ////拼接删除条件
            //foreach (var value in input)
            //{
            //    if (value != null && !string.IsNullOrEmpty(value))
            //        JsonValue += "'" + value + "',";
            //}
            //if (!string.IsNullOrEmpty(JsonValue))
            //{
            //    JsonValue = JsonValue.Substring(0, JsonValue.Length - 1);
            //}
            //else
            //{
            //    throw new UserFriendlyException("未获取到参数值！");
            //}
            //if (!_formRepo.DeleteRow("FormOperate", "Id", JsonValue, AbpSession.TenantId))
            //{
            //    throw new UserFriendlyException("删除失败！");
            //}
            foreach (var item in input)
            {
                _formOperate.DeleteAsync(input[0]);
            }
        }
        /// <summary>
        /// 根据按钮ID分配可见用户、可见角色
        /// </summary>
        /// <param name="input"></param>
        public void ModifyButtonJurisdiction(FormOperatesJurisdictionInputDto input)
        {
            if (input == null || input.Id <= 0)
            {
                throw new UserFriendlyException("按钮ID为空值，请检查！");
            }
            if (!_formAuthManager.IsFormManager(input.FormId))
                throw new UserFriendlyException("您无此表单的维护权限！");
            _formOperateUserRoleRepo.Delete(i => i.OperateId == input.Id && i.RoleId == null);
            long uid = 0;
            foreach (var item in input.VisibleUsers)
            {
                if (long.TryParse(item, out uid))
                    _formOperateUserRoleRepo.InsertAsync(new FormOperateUserRole() { FormId = input.FormId, OperateId = input.Id, UserId = uid });
            }
            _formOperateUserRoleRepo.Delete(i => i.OperateId == input.Id && i.UserId == null);
            int roleId;
            foreach (var item in input.VisibleGroup)
            {
                if (int.TryParse(item, out roleId))
                    _formOperateUserRoleRepo.Insert(new FormOperateUserRole() { FormId = input.FormId, OperateId = input.Id, RoleId = roleId });
            }
        }
        /// <summary>
        /// 根据按钮Id，FormId获取用户、角色信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public FormOperatesJurisdictionInputDto QryButtonJurisdiction(FormOperateInputDto input)
        {
            if (input == null || string.IsNullOrEmpty(input.FormId))
            {
                throw new UserFriendlyException(string.Format("缺少参数FormId"));
            }
            var list = _formOperateUserRoleRepo.GetAllIncluding(i => i.OperateEntity).Where(i => i.OperateId == input.Id).ToList();
            FormOperatesJurisdictionInputDto inputDto = new FormOperatesJurisdictionInputDto();
            if (list != null && list.Count > 0)
            {
                inputDto.Id = input.Id;
                inputDto.FormId = input.FormId;
                inputDto.Name = list[0].OperateEntity.Name;
                foreach (var item in list)
                {
                    if (item.RoleId.HasValue)
                        inputDto.VisibleGroup.Add(item.RoleId.Value.ToString());
                    if (item.UserId.HasValue)
                        inputDto.VisibleUsers.Add(item.UserId.Value.ToString());
                }
            }
            return inputDto;
        }
        /// <summary>
        /// 获取配置
        /// </summary>
        /// <returns></returns>
        public WorkflowConfig GetWorkflowConfig(long operateId)
        {
            return _workflowBuilder.GetWorkflowConfig(operateId);
        }

        /// <summary>
        /// 按钮操作总入口
        /// </summary>
        public OperateResultDto Operate(OperateInput input)
        {
            return _workflowBuilder.Operate(input);
        }
    }
}