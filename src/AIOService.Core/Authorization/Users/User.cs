using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Authorization.Users;
using Abp.Extensions;

namespace AIOService.Authorization.Users
{
    public class User : AbpUser<User>
    {
        public const string DefaultPassword = "123qwe";
        /// <summary>
        /// 当前登录公司编号
        /// </summary>
        /// <value></value>
        public string LoginInCompanyId { get; set; }
        //  public virtual Entities.Company LoginInCompany { get; set; }
        /// <summary>
        /// 所属公司
        /// </summary>
        /// <value></value>
        [ForeignKey("LoginInCompanyId")]
        public Entities.Company LoginInCompanyEntity { get; set; }
        /// <summary>
        /// 员工编号
        /// </summary>
        [MaxLength(36)]
        public string EmployeeId { get; set; }
        /// <summary>
        /// 关联门户用户编号
        /// </summary>
        /// <value></value>
        [MaxLength(36)]
        public string WebUserId { get; set; }
        /// <summary>
        /// 用户所在组织机构列表
        /// </summary>
        public virtual List<UserOrganizationUnit> UserOrganizationUnits { get; set; }
      
        public static string CreateRandomPassword()
        {
            return Guid.NewGuid().ToString("N").Truncate(16);
        }

        public static User CreateTenantAdminUser(int tenantId, string emailAddress)
        {
            var user = new User
            {
                TenantId = tenantId,
                UserName = AdminUserName,
                Name = AdminUserName,
                Surname = AdminUserName,
                EmailAddress = emailAddress
            };

            user.SetNormalizedNames();

            return user;
        }
    }
}
