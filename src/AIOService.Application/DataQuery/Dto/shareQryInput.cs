using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.DataQuery
{
   public class ShareQryInput
    {
        /// <summary>
        /// 租户Id
        /// </summary>
        public int? TenantId { get; set; }
        /// <summary>
        /// AioDataShare表主键Id
        /// </summary>
        public string Id { get; set; }
    }
}
