using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Base
{
   public class LogType
    {
        /// <summary>
        /// 系统异常
        /// </summary>
        public const int lt900 = 900;
        /// <summary>
        /// 业务操作报错
        /// </summary>
        public const int lt901 = 901;
        /// <summary>
        /// 第三方服务异常
        /// </summary>
        public const int lt902 = 902;
        /// <summary>
        ///服务调用日志（含Json输入参数、返回结果）
        /// </summary>
        public const int lt100 = 100;
    }
}
