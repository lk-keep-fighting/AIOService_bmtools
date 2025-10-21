using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    /// <summary>
    /// 表单操作按钮
    /// </summary>
    [Table("AioOperLog")]
    public class OperLog:Entity<string>
    {
        [MaxLength(36)]
        public override string Id { get; set; }             //GUID
        public int TenantId { get; set; }         //租户
        public long? Uid { get; set; }           //用户
        [MaxLength(36)]
        public string FormId { get; set; }       //表单Id
        public string Describe { get; set; }    //描述
        public DateTime AddTime { get; set; }   //时间
    }
}
