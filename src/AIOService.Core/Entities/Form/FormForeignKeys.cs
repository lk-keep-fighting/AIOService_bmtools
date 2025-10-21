using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    /// <summary>
    /// 表单外键关联关系表
    /// </summary>
    [Table("AioFormForeignKey")]
    public class FormForeignKey : Entity<string>
    {
        [StringLength(36)]
        public override string Id { get; set; }      //主键
        [StringLength(36)]
        public string ForeignFormId { get; set; }    //被关联外键表单Id
        [StringLength(36)]
        public string ForeignKey { get; set; }       //被关联的外键Id

        [StringLength(36)]
        public string FormId { get; set; }           //主表单Id
        [StringLength(36)]
        public string FieldId { get; set; }          //主表单字段Id

        public int? TenantId { get; set; }           //租户
        public int OrderNo { get; set; }           //关联表配置暂时顺序
    }
}
