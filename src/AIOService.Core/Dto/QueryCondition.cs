using System;
using System.ComponentModel.DataAnnotations.Schema;
using AIOService.Entities;

namespace AIOService.Dto
{
    public class QueryCondition
    {
        public QueryCondition()
        {
        }
        public string FieldId { get; set; }
        [ForeignKey("FieldId")]
        public FormField FieldEntity { get; set; }

    }
}
