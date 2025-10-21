using System.Collections.Generic;

namespace AIOService.Models.TokenAuth
{
    public class CompanyDto{
        public string Id { get; set; }
        public string Name { get; set; }
        public string TypeId { get; set; }
    }
    public class AuthenticateResultModel
    {
        public string AccessToken { get; set; }

        public string EncryptedAccessToken { get; set; }

        public int ExpireInSeconds { get; set; }

        public long UserId { get; set; }
        /// <summary>
        /// 显示的租户名称
        /// </summary>
        public string TenantDisplayName { get; set; }
        /// <summary>
        /// 所属公司
        /// </summary>
        /// <value></value>
        public List<CompanyDto> Companys { get; set; }
        /// <summary>
        /// 当前登录公司
        /// </summary>
        /// <value></value>
        public CompanyDto LoginInCompany { get; set; }
        /// <summary>
        /// Log
        /// </summary>
        public string IconFile { get; set; }
        /// <summary>
        /// 服务注册剩余有效天数
        /// </summary>
        public int ExpDay { get; set; }  //剩余天数小于等于7，则友情提示有效期剩余多少天，已在使用的租户总数多少，表单总数多少
        /// <summary>
        /// 已在用表单总数
        /// </summary>
        public int FormsTotal { get; set; }
        /// <summary>
        /// 已在用租户总数
        /// </summary>
        public int TenantTotal { get; set; }

        public bool IsReg { get; set; }

        public string MachinCode { get; set; }   //机器码

        public string RegMsg { get; set; }   //注册返回的消息
    }
}
