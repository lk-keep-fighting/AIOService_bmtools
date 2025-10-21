using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.UI;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.Forms.Dto;
using AIOService.IRepositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms
{
    // [Abp.Authorization.AbpAuthorize]
    public class FormVisibilityAppService : AIOServiceAppServiceBase, IFormVisibilityAppService
    {
        IFormRepository _formRepo;
        IRepository<FormVisibility, long> _formVis;
        IRepository<FormVisibilityDetail, long> _formVisDetailRep;
        IFormVisibilityRepository _formVisRepo;
        IFormUserRoleRepository _teamUsers;

        IRepository<FormVisibilityUserRole, long> _formVisUserRoleRepo;
        int? TenantId; long? UserId = 0;
        public FormVisibilityAppService(IFormRepository formRepo,
            IRepository<FormVisibility, long> formVis,
            IFormVisibilityRepository formVisRepo,
            IRepository<FormVisibilityDetail, long> formVisDetailRep,
            IFormUserRoleRepository teamUsers,
        IRepository<FormVisibilityUserRole, long> formVisUserRoleRepo
            )
        {
            _formRepo = formRepo;
            _formVis = formVis;
            _formVisRepo = formVisRepo;
            _formVisDetailRep = formVisDetailRep;
            _teamUsers = teamUsers;
            _formVisUserRoleRepo = formVisUserRoleRepo;
        }
        /// <summary>
        /// 表单列，行可见范围. 主表，明细批量添加。明细不传值d，则只添加主表
        /// </summary>
        /// <param name="input">主表，明细</param>
        /// <returns>true,false</returns>
        [HttpPost]
        public bool CreateList(FormVisibilityDto input)
        {
            if (input == null || string.IsNullOrEmpty(input.Name) || string.IsNullOrEmpty(input.FormId))
            {
                throw new UserFriendlyException(string.Format("未获取到参数值！"));
            }
            UserId = AbpSession.UserId;
            TenantId = AbpSession.TenantId;
            string JonVisUser = "";
            string JonVisGroup = "";
            if (input.TypeId == 2) { JonVisUser += "" + (AbpSession.UserId ?? 0) + ","; }    //用户标签
            if (input.VisibleUsers != null)
            {
                foreach (var value in input.VisibleUsers)
                {
                    if (string.IsNullOrEmpty(value)) continue;
                    JonVisUser += "" + value + ",";
                }
            }
            if (!string.IsNullOrEmpty(JonVisUser))
            {
                JonVisUser = JonVisUser.Substring(0, JonVisUser.Length - 1);
            }
            if (input.VisibleGroup != null)
            {
                foreach (var value in input.VisibleGroup)
                {
                    if (string.IsNullOrEmpty(value)) continue;
                    JonVisGroup += "" + value + ",";
                }
                if (!string.IsNullOrEmpty(JonVisGroup))
                {
                    JonVisGroup = JonVisGroup.Substring(0, JonVisGroup.Length - 1);
                }
            }
            Entities.FormVisibility formVisibility = new FormVisibility();
            formVisibility.FormId = input.FormId;
            formVisibility.Name = input.Name;
            formVisibility.VisibleGroup = JonVisGroup;
            formVisibility.VisibleUsers = JonVisUser;
            formVisibility.CreationTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            formVisibility.CreatorUserId = AbpSession.UserId ?? 0;
            formVisibility.IsDefault = input.IsDefault;
            formVisibility.OrderNo = input.OrderNo;
            formVisibility.TypeId = input.TypeId; //1:系统标签  2:用户标签
            formVisibility.FormVisibilityDetails = ObjectMapper.Map<List<Entities.FormVisibilityDetail>>(input.FormVisibilityDetailDto);

            var userIds = new List<long>();
            foreach (string item in input.VisibleUsers)
            {
                if (string.IsNullOrEmpty(item))
                {
                    continue;
                }
                userIds.Add(long.Parse(item));
            }
            //userIds.Add(AbpSession.UserId.Value);
            var rolesIds = new List<int>();
            foreach (string item in input.VisibleGroup)
            {
                if (string.IsNullOrEmpty(item))
                {
                    continue;
                }
                rolesIds.Add(int.Parse(item));
            }
            if (input.TypeId == 2)// 用户标签/数据标签,默认添加当前登陆的用户
            {
                if (userIds.Count == 0) userIds.Add(AbpSession.UserId.Value);
                else
                {
                    if (userIds.Contains(AbpSession.UserId.Value))
                    {
                        userIds.Add(AbpSession.UserId.Value);
                    }
                }
            }
            _formVisRepo.Create(formVisibility, userIds, rolesIds);
            return true;
        }
        /// <summary>
        /// 批量添加明细
        /// </summary>
        /// <param name="input">明细</param>
        /// <returns>true,false</returns>
        // public bool CreateDetails(List<FormVisibilityDetailDto> input)
        // {
        //     if (input != null && input.Count > 0)
        //     {
        //         throw new UserFriendlyException(string.Format("未获取到参数值!"));
        //     }
        //     var result = _formVisRepo.CreateDetalist(ObjectMapper.Map<List<Entities.FormVisibilityDetail>>(input), AbpSession.TenantId);
        //     if (!result)
        //     {
        //         throw new UserFriendlyException(string.Format("添加失败！"));
        //     }
        //     return true;
        // }
        /// <summary>
        /// 表单列，行可见范围；主表，明细批量更新。明细不传值，则只添加主表
        /// </summary>
        /// <param name="input">主表,明细</param>
        /// <returns></returns>
        public bool ModifyList(FormVisibilityDto input)
        {
            try
            {
                if (input == null || string.IsNullOrEmpty(input.Name) || input.Id <= 0 || string.IsNullOrEmpty(input.FormId))
                {
                    throw new UserFriendlyException(string.Format("未获取到参数值！"));
                }
                UserId = AbpSession.UserId;
                TenantId = AbpSession.TenantId;
                string JonVisUser = "";
                string JonVisGroup = "";
                ArrayList arrayList = new ArrayList(); ;
                if (input.TypeId == 2) { JonVisUser += "" + (AbpSession.UserId ?? 0) + ","; }   //用户标签
                if (input.VisibleUsers != null)
                {
                    foreach (var value in input.VisibleUsers)
                    {
                        if (string.IsNullOrEmpty(value)) continue;
                        if (arrayList.IndexOf(value) > -1) continue;
                        JonVisUser += "" + value + ",";
                        arrayList.Add(value);
                    }
                }
                if (!string.IsNullOrEmpty(JonVisUser))
                {
                    JonVisUser = JonVisUser.Substring(0, JonVisUser.Length - 1);
                }
                if (input.VisibleGroup != null)
                {
                    arrayList = new ArrayList();
                    foreach (var value in input.VisibleGroup)
                    {
                        if (string.IsNullOrEmpty(value)) continue;
                        if (arrayList.IndexOf(value) > -1) continue;
                        JonVisGroup += "" + value + ",";
                        arrayList.Add(value);
                    }
                    if (!string.IsNullOrEmpty(JonVisGroup))
                    {
                        JonVisGroup = JonVisGroup.Substring(0, JonVisGroup.Length - 1);
                    }
                }
                Entities.FormVisibility formVisibility = new FormVisibility
                {
                    Id = input.Id,
                    FormId = input.FormId,
                    Name = input.Name,
                    VisibleGroup = JonVisGroup,
                    VisibleUsers = JonVisUser,
                    IsDefault = input.IsDefault,
                    OrderNo = input.OrderNo,
                    TypeId = input.TypeId,
                    FormVisibilityDetails = ObjectMapper.Map<List<Entities.FormVisibilityDetail>>(input.FormVisibilityDetailDto)
                };

                #region  新的数据权限控制   20200714
                //删除旧的权限
                _formVisUserRoleRepo.Delete(x => x.FormVisibilityId == input.Id);

                //管理员组数据添加
                foreach (var item in input.VisibleGroup)
                {
                    if (string.IsNullOrEmpty(item))
                    {
                        continue;
                    }
                    _formVisUserRoleRepo.Insert(new FormVisibilityUserRole { FormVisibilityId = input.Id, RoleId = Convert.ToInt32(item) });
                }

                //可见 人员数据添加
                foreach (var item in input.VisibleUsers)
                {
                    if (string.IsNullOrEmpty(item))
                    {
                        continue;
                    }
                    _formVisUserRoleRepo.Insert(new FormVisibilityUserRole { FormVisibilityId = input.Id, UserId = Convert.ToInt32(item) });
                }

                #endregion

                return _formVisRepo.ModifyList(formVisibility, AbpSession.TenantId);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.Message + ex.StackTrace);
                return false;
            }
        }
        /// <summary>
        /// 批量删除主单+明细
        /// </summary>
        /// <param name="input">主表，主键ID集合</param>
        /// <returns>true,fasle</returns>
        [HttpPost]
        public void Delete(List<long> IdLists)
        {
            if (IdLists == null || IdLists.Count == 0)
            {
                throw new UserFriendlyException(string.Format("未接收的参数值！"));
            }
            if (!_formVisRepo.Delete(IdLists))
            {
                throw new UserFriendlyException(string.Format("删除失败！"));
            }
            //return true;
        }
        /// <summary>
        /// 根据FormId获取表单相关行，列数据权限
        /// 根据FieldId，Filter，TypeId分组，返回明细集合。前提是明细ID，FormVisibilityId无值
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="UserTeams">当前登录用户所在的组</param>
        /// <returns></returns>
        public List<Entities.FormVisibilityDetail> QryList(GetFormDataByFormIdInput input)
        {
            UserId = AbpSession.UserId ?? 0;
            return _formVisRepo.QryList(input.FormId, (UserId ?? 0).ToString(), CurUserRoleIds);
        }

        /// <summary>
        /// 根据FormId获取表单相关行，列数据权限
        /// 返回主表+明细集合
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <returns></returns>
        public List<Entities.FormVisibility> QryALLByFormIdList(GetFormDataByFormIdInput input)
        {
            UserId = AbpSession.UserId ?? 0;
            var a = _formVisRepo.QryALLByFormIdList(input.FormId, (UserId ?? 0).ToString(), CurUserRoleIds);
            return a;
        }

        /// <summary>
        /// 根据Id获取表单相关行，列数据权限
        /// 返回主表+明细集合
        /// </summary>
        /// <param name="Id">主键ID</param>
        /// <returns></returns>
        public List<Entities.FormVisibility> QryALLByIdList(EntityDto<long> input)
        {
            return _formVisRepo.QryALLByIdList(input.Id, CurUserId, CurUserRoleIds);
        }
        /// <summary>
        /// 获取单个明细
        /// </summary>
        /// <param name="input">明细ID</param>
        /// <returns>FormVisibilityDetail类</returns>
        public Entities.FormVisibilityDetail QryFormVisDetail(EntityDto<long> input)
        {
            return _formVisDetailRep.FirstOrDefault(input.Id);
        }
        /// <summary>
        /// 批量删除明细
        /// </summary>
        /// <param name="IdLists">明细主键集合</param>
        /// <returns>true,false</returns>
        [HttpPost]
        public void DeleteDetails(List<long> IdLists)
        {
            if (IdLists == null || IdLists.Count == 0)
            {
                throw new UserFriendlyException(string.Format("未接收的参数值！"));
            }
            //IdLists
            if (!_formVisRepo.DeleteDetails(IdLists))
            {
                throw new UserFriendlyException(string.Format("批量删除失败！"));
            }
            //  return true;
        }
        /// <summary>
        /// 修改明细
        /// </summary>
        /// <param name="input">明细主键</param>
        public void ModifyDetail(FormVisibilityDetailDto input)
        {
            if (!_formVisRepo.ModifyDetail(ObjectMapper.Map<Entities.FormVisibilityDetail>(input)))
            {
                throw new UserFriendlyException(string.Format("更新失败！"));
            }
        }
        /// <summary>
        /// 根据FormId获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="UserTeams">当前登录用户所在的组</param>
        /// <returns>Json格式字符串</returns>
        // public string QryALLByFormIdToJson(GetFormDataByFormIdInput input)
        // {
        //     Authorization.Users.UserManager.UserTeams = _teamUsers.GetTeamUserByTeamIds(AbpSession.TenantId, (AbpSession.UserId ?? 0));
        //     return _formVisRepo.QryALLByFormIdToJson(input.FormId, (AbpSession.UserId ?? 0).ToString(), Authorization.Users.UserManager.UserTeams);
        // }
        /// <summary>
        /// 根据Id获取表单相关行，列数据权限
        /// </summary>
        /// <param name="Id">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="UserTeams">当前登录用户所在的组</param>
        /// <returns>Json格式字符串</returns>
        public string QryALLByIdToJson(EntityDto<int> input)
        {
            return _formVisRepo.QryALLByIdToJson(input.Id, (AbpSession.UserId ?? 0).ToString(), CurUserRoleIds);
        }
        /// <summary>
        /// 获取标签
        /// </summary>
        /// <param name="TypeId">标签类型  1：系统标签  2：用户标签</param>
        /// <returns></returns>
        public List<FormVisibility> QryALL(QueryFormVisInput input)
        {
            return _formVisRepo.QryALLList(input.FormId, input.TypeId, (AbpSession.UserId ?? 0), CurUserRoleIds);
        }


        /// <summary>
        /// 获取系统标签
        /// </summary>
        /// <returns></returns>
        public List<FormVisibility> QrySysTags(string formId)
        {
            return _formVisRepo.QryALLList(formId, 1, (AbpSession.UserId ?? 0), CurUserRoleIds);
        }
        /// <summary>
        /// 获取用户自定义标签
        /// </summary>
        /// <returns></returns>
        public List<FormVisibility> QryUserTags(string formId)
        {
            return _formVisRepo.QryALLList(formId, 0, (AbpSession.UserId ?? 0), CurUserRoleIds);
        }

        public List<FormVisibilityDetail> QrySysTagDetail(string formId)
        {
            return _formVisRepo.QryVisbilityDetail(1, formId, (AbpSession.UserId ?? 0), CurUserRoleIds, AbpSession.TenantId);

        }
    }
}
