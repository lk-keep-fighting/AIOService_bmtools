using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Authorization.Users;
using Abp.AutoMapper;
using AIOService.Authorization.Users;
using Abp.Application.Services.Dto;

namespace AIOService.Users.Dto
{
    [AutoMap(typeof(User))]
    public class CreateUserInput : EntityDto<long>
    {
        /// <summary>
        /// µÇÂ½ÓÃ»§Ãû
        /// </summary>
        [Required]
        [StringLength(AbpUserBase.MaxUserNameLength)]
        public string UserName { get; set; }
        /// <summary>
        /// ÐÕÃû
        /// </summary>
        [Required]
        [StringLength(User.MaxNameLength)]
        public string Name { get; set; }

        //[Required]
        [StringLength(User.MaxSurnameLength)]
        public string Surname { get; set; }
        /// <summary>
        /// µÇÂ½ÓÊÏä
        /// </summary>
        //[Required]
        [EmailAddress]
        [StringLength(AbpUserBase.MaxEmailAddressLength)]
        public string EmailAddress { get; set; }

        [Required]
        [StringLength(User.MaxPlainPasswordLength)]
        [DisableAuditing]
        public string Password { get; set; }

        public bool IsActive { get; set; }

        public string ExecId { get; set; }
    }
}