using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.IRepositories
{
   public interface IOperLogRepository
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        bool Create(OperLog input);
    }
}
