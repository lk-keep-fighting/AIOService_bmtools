using System;
using Abp.Domain.Repositories;
using Abp.UI;
using AIOService.Authorization.Users;
using AIOService.Entities;

namespace AIOService.Authorization
{
    public class FormAuthManager
    {
        UserManager _userManager;
        IRepository<FormUserRole, long> _formUserRoleRepo;
        IRepository<FormOperateUserRole, long> _operateUserRoleRepo;
        public FormAuthManager(UserManager userManager,
             IRepository<FormUserRole, long> formUserRoleRepo,
             IRepository<FormOperateUserRole,long> operateUserRoleRepo
            )
        {
            _userManager = userManager;
            _formUserRoleRepo = formUserRoleRepo;
            _operateUserRoleRepo = operateUserRoleRepo;
        }
        /// <summary>
        /// 是否为表单管理员
        /// </summary>
        /// <returns></returns>
        public bool IsFormManager(string formId)
        {
            var rec = _formUserRoleRepo.FirstOrDefault(i => i.FormId == formId && i.Type == 1//type=1管理员
              && (i.UserId == _userManager.CurUserId || _userManager.CurUserRoleIds.Contains(i.RoleId.Value)));
            if (rec == null)
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// 业务是否可操作，是否有操作权限
        /// </summary>
        /// <returns></returns>
        public bool isCanOperate(long operateId)
        {
            var rec = _operateUserRoleRepo.FirstOrDefault(i => i.OperateId == operateId
              && (i.UserId == _userManager.CurUserId || _userManager.CurUserRoleIds.Contains(i.RoleId.Value)));
            if (rec == null)
            {
                return false;
            }
            return true;
        }
    }
}
