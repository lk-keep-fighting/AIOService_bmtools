using Abp.Application.Services;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms
{
   public interface IFormSyncAppService: IApplicationService
    {
        /// <summary>
        /// 同步数据
        /// </summary>
        /// <param name="jObject">{msgId:"唯一标识",formId:"表单Id",timeStamp:"时间戳"}</param>
        /// <returns>{msg:"",formId:"",timeStamp:"",result:{数据对象}}</returns>
        JObject IncrementalSync(JObject input);
    }
}
