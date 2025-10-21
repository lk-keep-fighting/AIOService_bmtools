using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using Abp.Authorization.Roles;
using AIOService.Authorization.Roles;

namespace AIOService.Aio.Dto
{
    public class AuthMenuInput
    {
        public AuthMenuInput()
        {
            Type = 2;
        }
        public string AppId { get; set; }

        public List<long> Users { get; set; }

        public List<int> Roles { get; set; }

        /// <summary>
        /// 授权类型，1-管理员，2-可见
        /// </summary>
        /// <value></value>
        public int Type { get; set; }
        /// <summary>
        /// 授权的菜单编号
        /// </summary>
        /// <value></value>
        public List<string> MenuIds { get; set; }

    }
}