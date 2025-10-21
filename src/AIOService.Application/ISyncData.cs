using AIOService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService
{
    public interface ISyncData<T>
    {
        SyncDataResultDto<T> SyncData(SyncDataInput input);
    }
}
