using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms.Dto
{
   public class SessionUserInputDto
    {
        public long? UserId { get; set; }
        public string UserName { get; set; }
        public int? TenantId { get; set; }
        public string TenantName { get; set; }
    }
}
