using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
    public class SyncDataResultDto<T>
    {
        public SyncDataResultDto()
        {
            LastModifyTime = DateTime.MinValue;
        }
        public List<T> DataList { get; set; }
        public DateTime LastModifyTime { get; set; }
    }
}
