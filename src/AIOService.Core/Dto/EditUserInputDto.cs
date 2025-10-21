using Abp.Auditing;
using Abp.Authorization.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AIOService.Dto
{
   public class EditUserInputDto
    {
        public long Id { get; set; }
        /// <summary>
        /// 登陆用户名
        /// </summary>
        [Required]
        //[StringLength(AbpUserBase.MaxUserNameLength)]
        public string UserName { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        [Required]
       // [StringLength(User.MaxNameLength)]
        public string Name { get; set; }

        //[Required]
       // [StringLength(User.MaxSurnameLength)]
        public string Surname { get; set; }
        /// <summary>
        /// 登陆邮箱
        /// </summary>
        //[Required]
        [EmailAddress]
        [StringLength(AbpUserBase.MaxEmailAddressLength)]
        public string EmailAddress { get; set; }
        public string NormalizedEmailAddress { get; set; }
        [Required]
        //[StringLength(User.MaxPlainPasswordLength)]
        [DisableAuditing]
        public string Password { get; set; }

       // public bool IsActive { get; set; }

       // public string ExecId { get; set; }

        public long? UserId { get; set; }
    }
}
