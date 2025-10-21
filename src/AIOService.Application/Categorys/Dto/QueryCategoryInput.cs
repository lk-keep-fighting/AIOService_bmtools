using AIOService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Categorys.Dto
{
   public class QueryCategoryInput: QueryInput 
    {
        public string Id { get; set; }
        public string PId { get; set;}
        public int? TenantId { get; set; }
    }
}
