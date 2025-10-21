using System.Collections.Generic;

namespace AIOService.Authorization
{
    public class AuthInfoDto
    {
        /// <summary>
        /// 当前用户编号
        /// </summary>
        /// <value></value>
        public long UserId { get; set; }
        /// <summary>
        /// 当前客户的角色编号数组
        /// </summary>
        /// <value></value>
        public List<int> RoleIds { get; set; }
        /// <summary>
        /// 租户编号
        /// </summary>
        /// <value></value>
        public int? TenantId { get; set; }
        /// <summary>
        /// 当前登入的公司
        /// </summary>
        /// <value></value>
        public string LoginInCompanyId { get; set; }
        /// <summary>
        /// 所属组织机构
        /// </summary>
        /// <value></value>
        public List<string> Organizations { get; set; }
    }
}