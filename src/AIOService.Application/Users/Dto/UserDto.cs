using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Authorization.Users;

namespace AIOService.Users.Dto
{
    [AutoMapFrom(typeof(User))]
    public class UserDto : EntityDto<long>
    {
        public string Name { get; set; }

        public string Surname { get; set; }

        public string UserName { get; set; }

        public string FullName { get; set; }

        public string EmailAddress { get; set; }

        public bool IsEmailConfirmed { get; set; }

        public string PhoneNumber { get; set; }

        public DateTime? LastLoginTime { get; set; }

        public bool IsActive { get; set; }
        public string ActiveName { get { return IsActive ? "是" : "否"; } }

        public DateTime CreationTime { get; set; }

        public string EmployeeId { get; set; }
        /// <summary>
        /// 用户所在组织机构列表
        /// </summary>
        public List<Abp.Organizations.OrganizationUnit> OrganizationUnitList { get; set; }
      
        /// <summary>
        /// 用户所拥有的角色
        /// </summary>
        public List<Authorization.Roles.Role> RoleList { get; set; }

        public int? TenantId { get; set; }
    }
}