using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Entities
{
    public class ProcResult : Entity<string>
    {
        /// <summary>
        /// 提示消息
        /// </summary>
        public string Msg { get; set; }
    }
}
