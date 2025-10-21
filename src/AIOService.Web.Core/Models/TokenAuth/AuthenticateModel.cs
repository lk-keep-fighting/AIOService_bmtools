using System.ComponentModel.DataAnnotations;
using Abp.Authorization.Users;
using AIOService.Authorization.Users;

namespace AIOService.Models.TokenAuth
{
    public class AuthenticateModel
    {
        [Required]
        [MaxLength(AbpUserBase.MaxEmailAddressLength)]
        public string UserNameOrEmailAddress { get; set; }

        [Required]
        [MaxLength(User.MaxPlainPasswordLength)]
        public string Password { get; set; }
        /// <summary>
        /// 租户名
        /// </summary>
        public string TenancyName { get; set; }

        public bool RememberClient { get; set; }
        /// <summary>
        /// 门户端token，用于换取后台token
        /// </summary>
        /// <value></value>
        public string WebUserToken { get; set; }
    }
    public class AuthenticateModel2
    {
        public AuthenticateModel2()
        {
            TenancyName = "Default";
        }
        /// <summary>
        /// 租户名
        /// </summary>
        public string TenancyName { get; set; }

        public bool RememberClient { get; set; }
        /// <summary>
        /// 门户端token，用于换取后台token
        /// </summary>
        /// <value></value>
        [Required]
        public string WebUserToken { get; set; }
    }
}
