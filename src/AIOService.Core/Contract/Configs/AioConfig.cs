using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.ConfigStore.Configs
{
    /// <summary>
    /// 系统配置表
    /// 保留字段login-page指定自定义登录pageId
    /// </summary>
    [Table("AioConfig")]
    public class AioConfig : Entity<string>
    {
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }
        [StringLength(50)]
        public string Name { get; set; }
        [StringLength(100)]
        public string Value { get; set; }
        /// <summary>
        /// 应用环境，dev、test、prod
        /// </summary>
        /// <value></value>
        public string Env { get; set; }
        /// <summary>
        /// 配置备注
        /// </summary>
        /// <value></value>
        [StringLength(2000)]
        public string Memo { get; set; }
    }
}
