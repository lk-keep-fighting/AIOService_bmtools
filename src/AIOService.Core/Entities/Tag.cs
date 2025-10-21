using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    [Table("AioTag")]
    public class Tag : Entity<string>,  IPassivable
    {
        [MaxLength(20)]
        public override string Id { get => base.Id; set => base.Id = value; }
        public string Name { get; set; }
        [MaxLength(20)]
        public string PId { get; set; }
        public bool IsActive { get; set; }
    }
}
