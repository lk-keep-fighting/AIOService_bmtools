using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    [Table("AioDataLifeCycle")]
    public class DataLifeCycle : Entity<string>
    {
        [MaxLength(20)]
        public override string Id { get => base.Id; set => base.Id = value; }
        [MaxLength(50), Required]
        public string Name { get; set; }
        [MaxLength(20)]
        public string PId { get; set; }
        [MaxLength(20)]
        public string Memo { get; set; }
    }
}
