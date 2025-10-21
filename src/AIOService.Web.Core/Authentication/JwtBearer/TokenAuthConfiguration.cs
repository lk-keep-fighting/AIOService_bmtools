using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.Tokens;

namespace AIOService.Authentication.JwtBearer
{
    public class TokenAuthConfiguration
    {
        public TokenAuthConfiguration()
        {
            AppendDataMap = new Dictionary<string, string>();
        }
        public SymmetricSecurityKey SecurityKey { get; set; }

        public string Issuer { get; set; }

        public string Audience { get; set; }

        public SigningCredentials SigningCredentials { get; set; }

        public TimeSpan Expiration { get; set; }
        /// <summary>
        /// JWT nbf配置，默认为当前时间，偏移量为0，用于解决授权服务器与验证服务器存在时间差问题
        /// </summary>
        /// <value></value>
        public TimeSpan NotBefore_offset { get; set; }
        /// <summary>
        /// Token追加信息配置，key为追加的key，value为数据源列名
        /// </summary>
        /// <value></value>
        public Dictionary<string, string> AppendDataMap { get; set; }
    }
}
