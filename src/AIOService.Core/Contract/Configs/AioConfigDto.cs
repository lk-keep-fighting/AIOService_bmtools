using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Abp.Domain.Entities;

namespace AIOService.ConfigStore.Configs
{
    [AutoMap(typeof(AioConfig))]
    public class AioConfigDto : EntityDto<string>
    {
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
