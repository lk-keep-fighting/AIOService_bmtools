using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Base
{
    public class BaseFullAuditedEntity : FullAuditedEntity
    {
        public int DlcId { get; set; }
    }
}
