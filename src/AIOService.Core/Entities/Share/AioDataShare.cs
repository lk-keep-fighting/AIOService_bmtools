using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AIOService.Entities
{
    public class AioDataShare : Entity<string>
    {
        public override string Id { get; set; }
        /// <summary>
        /// 表单Id
        /// </summary>
        [MaxLength(36)]
        public string FormId { get; set; }
        /// <summary>
        /// 关联外键
        /// </summary>
        /// [MaxLength(300)]
        [MaxLength(300)]
        public string RelaFormIds { get; set; }

        public int? TenantId { get; set; }
        /// <summary>
        /// 筛选
        /// </summary>
        public string Filters { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DataIds { get; set; }
        /// <summary>
        /// 查询top多少行记录
        /// </summary>
        public int TopRow { get; set; }    //10000
        public long CreatorUserId { get; set; }
        public DateTime? CreationTime { get; set; }
        public long? ModifierUserId { get; set; }
        public DateTime? ModificationTime { get; set; }
    }
}
