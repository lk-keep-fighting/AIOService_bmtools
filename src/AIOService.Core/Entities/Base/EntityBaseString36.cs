using System;
using System.ComponentModel.DataAnnotations;
using Abp.Domain.Entities;

namespace AIOService.Entities
{
    /// <summary>
    /// 主键为string 36位的实体父类
    /// </summary>
    public class EntityBaseString36 : Entity<string>
    {
        public EntityBaseString36()
        {
        }
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }
    }
}
