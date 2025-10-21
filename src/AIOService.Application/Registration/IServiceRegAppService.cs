using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Registration
{
   public interface IServiceRegAppService
    {
        ///<summary>
        /// 服务注册解析
        /// </summary>
        /// <param name="ExpDay">注册有效天数</param>
        /// <param name="TenantTotal">返回在用租户总数</param>
        /// <param name="FormTotal">返回在用表单总数</param>
        /// <param name="Msg">返回的消息。返回-1:表示注册不通过，>0表示到期天数，>0 msg为空值</param>
        /// <returns>false:表示注册过期或无效，>true:注册表有效</returns>
        bool ServiceRegAnalysis(out int ExpDay, out int TenantTotal, out int FormTotal, out string Msg);
        /// <summary>
        /// 获取机器码
        /// </summary>
        /// <returns></returns>
        string GetMainHardDiskId();
        /// <summary>
        /// 获取注册码
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        string ObtainGenerateRegCode(ObtainRegCodeDto input);
        /// <summary>
        /// 注册
        /// </summary>
        /// <returns></returns>
        bool ServiceRegister(RegCodeDto input);
        /// <summary>
        /// 获取CPU编号
        /// </summary>
        /// <returns></returns>
        string GetCpuID();
    }
}
